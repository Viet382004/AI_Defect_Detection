using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using OpenCvSharp;
using YOLO_OpenCV_Detection.Helpers;
using YOLO_OpenCV_Detection.Models;

namespace YOLO_OpenCV_Detection.Services
{
    /// <summary>
    /// YOLO ONNX inference service supporting YOLOv5, YOLOv8, and YOLOv11 models via ONNX Runtime + OpenCvSharp.
    /// </summary>
    public class YoloOnnxDetector : IObjectDetector
    {
        private InferenceSession? _session;
        private string[] _labels = Array.Empty<string>();
        private string _inputName = "images";

        public bool IsLoaded => _session != null;
        public YoloConfig Config { get; private set; } = new YoloConfig();

        public void LoadModel(YoloConfig config)
        {
            _session?.Dispose();
            _session = null;

            Config = config ?? throw new ArgumentNullException(nameof(config));

            var options = new SessionOptions();
            if (config.UseGpu)
            {
                try
                {
                    options.AppendExecutionProvider_CUDA(0);
                }
                catch
                {
                    // Fallback to CPU if CUDA is unavailable
                }
            }

            _session = new InferenceSession(config.ModelPath, options);
            _inputName = _session.InputMetadata.Keys.First();

            var dims = _session.InputMetadata[_inputName].Dimensions;
            if (dims.Length == 4 && dims[2] > 0 && dims[3] > 0)
            {
                Config.InputHeight = dims[2];
                Config.InputWidth = dims[3];
            }

            _labels = LabelService.LoadLabels(config.LabelsPath);
        }

        public List<DetectionResult> Detect(Mat image)
        {
            if (_session == null)
                throw new InvalidOperationException("YOLO model is not loaded.");

            if (image.Empty())
                return new List<DetectionResult>();

            using var padded = ImageHelper.Letterbox(
                image,
                Config.InputWidth,
                Config.InputHeight,
                out float scale,
                out int padX,
                out int padY);

            var inputTensor = MatToTensor(padded, Config.InputWidth, Config.InputHeight);
            var inputs = new List<NamedOnnxValue>
            {
                NamedOnnxValue.CreateFromTensor(_inputName, inputTensor)
            };

            using var results = _session.Run(inputs);
            var output = results.First().AsTensor<float>();

            var rawDetections = ParseOutput(output, image.Width, image.Height, scale, padX, padY);
            return NmsHelper.ApplyNms(rawDetections, Config.NmsThreshold);
        }

        private static DenseTensor<float> MatToTensor(Mat bgrMat, int width, int height)
        {
            using var rgb = new Mat();
            Cv2.CvtColor(bgrMat, rgb, ColorConversionCodes.BGR2RGB);

            var tensor = new DenseTensor<float>(new[] { 1, 3, height, width });
            var indexer = rgb.GetGenericIndexer<Vec3b>();

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vec3b pixel = indexer[y, x];
                    tensor[0, 0, y, x] = pixel.Item0 / 255.0f;
                    tensor[0, 1, y, x] = pixel.Item1 / 255.0f;
                    tensor[0, 2, y, x] = pixel.Item2 / 255.0f;
                }
            }

            return tensor;
        }

        private List<DetectionResult> ParseOutput(
            Tensor<float> output,
            int origWidth,
            int origHeight,
            float scale,
            int padX,
            int padY)
        {
            var detections = new List<DetectionResult>();
            var dims = output.Dimensions;
            if (dims.Length != 3)
                return detections;

            // YOLOv8/v11 format: [1, 4 + numClasses, numBoxes]
            // YOLOv5 format:     [1, numBoxes, 5 + numClasses]
            bool isYoloV8Format = dims[1] < dims[2];

            if (isYoloV8Format)
            {
                int channels = dims[1];
                int numBoxes = dims[2];
                int numClasses = channels - 4;

                for (int i = 0; i < numBoxes; i++)
                {
                    float maxScore = 0f;
                    int bestClass = -1;

                    for (int c = 0; c < numClasses; c++)
                    {
                        float score = output[0, 4 + c, i];
                        if (score > maxScore)
                        {
                            maxScore = score;
                            bestClass = c;
                        }
                    }

                    if (maxScore < Config.ConfidenceThreshold || bestClass < 0)
                        continue;

                    float cx = output[0, 0, i];
                    float cy = output[0, 1, i];
                    float w = output[0, 2, i];
                    float h = output[0, 3, i];

                    AddDetection(detections, cx, cy, w, h, bestClass, maxScore, origWidth, origHeight, scale, padX, padY);
                }
            }
            else
            {
                int numBoxes = dims[1];
                int channels = dims[2];
                int numClasses = channels - 5;

                for (int i = 0; i < numBoxes; i++)
                {
                    float objConf = output[0, i, 4];
                    if (objConf < Config.ConfidenceThreshold)
                        continue;

                    float maxClassScore = 0f;
                    int bestClass = -1;
                    for (int c = 0; c < numClasses; c++)
                    {
                        float score = output[0, i, 5 + c];
                        if (score > maxClassScore)
                        {
                            maxClassScore = score;
                            bestClass = c;
                        }
                    }

                    float conf = objConf * maxClassScore;
                    if (conf < Config.ConfidenceThreshold || bestClass < 0)
                        continue;

                    float cx = output[0, i, 0];
                    float cy = output[0, i, 1];
                    float w = output[0, i, 2];
                    float h = output[0, i, 3];

                    AddDetection(detections, cx, cy, w, h, bestClass, conf, origWidth, origHeight, scale, padX, padY);
                }
            }

            return detections;
        }

        private void AddDetection(
            List<DetectionResult> detections,
            float cx,
            float cy,
            float w,
            float h,
            int classId,
            float confidence,
            int origWidth,
            int origHeight,
            float scale,
            int padX,
            int padY)
        {
            float x = (cx - w / 2f - padX) / scale;
            float y = (cy - h / 2f - padY) / scale;
            float boxW = w / scale;
            float boxH = h / scale;

            x = Math.Clamp(x, 0, origWidth);
            y = Math.Clamp(y, 0, origHeight);
            boxW = Math.Clamp(boxW, 0, origWidth - x);
            boxH = Math.Clamp(boxH, 0, origHeight - y);

            string label = classId < _labels.Length ? _labels[classId] : $"class_{classId}";

            detections.Add(new DetectionResult
            {
                ClassId = classId,
                Label = label,
                Confidence = confidence,
                BoundingBox = new RectangleF(x, y, boxW, boxH)
            });
        }

        public void Dispose()
        {
            _session?.Dispose();
            _session = null;
        }
    }
}
