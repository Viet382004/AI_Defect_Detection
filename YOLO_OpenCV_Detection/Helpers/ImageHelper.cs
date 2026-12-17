using System;
using System.Collections.Generic;
using System.Drawing;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using YOLO_OpenCV_Detection.Models;

namespace YOLO_OpenCV_Detection.Helpers
{
    /// <summary>
    /// Image preprocessing, conversion, and annotation helpers using OpenCvSharp.
    /// </summary>
    public static class ImageHelper
    {
        private static readonly Scalar[] Palette =
        {
            new Scalar(56, 56, 255),
            new Scalar(151, 157, 255),
            new Scalar(31, 112, 255),
            new Scalar(29, 178, 255),
            new Scalar(49, 210, 207),
            new Scalar(10, 249, 72),
            new Scalar(23, 204, 146),
            new Scalar(134, 219, 61),
            new Scalar(52, 147, 26),
            new Scalar(187, 212, 0),
            new Scalar(168, 153, 44),
            new Scalar(255, 194, 0),
            new Scalar(147, 69, 52),
            new Scalar(255, 115, 100),
            new Scalar(236, 24, 0)
        };

        /// <summary>
        /// Resizes an image with aspect-ratio-preserving letterboxing (padding with gray 114).
        /// </summary>
        public static Mat Letterbox(
            Mat source,
            int targetWidth,
            int targetHeight,
            out float scale,
            out int padX,
            out int padY)
        {
            int srcW = source.Width;
            int srcH = source.Height;

            scale = Math.Min((float)targetWidth / srcW, (float)targetHeight / srcH);
            int newW = (int)Math.Round(srcW * scale);
            int newH = (int)Math.Round(srcH * scale);

            padX = (targetWidth - newW) / 2;
            padY = (targetHeight - newH) / 2;

            using var resized = new Mat();
            Cv2.Resize(source, resized, new OpenCvSharp.Size(newW, newH), 0, 0, InterpolationFlags.Linear);

            var padded = new Mat(targetHeight, targetWidth, source.Type(), new Scalar(114, 114, 114));
            var roi = new Rect(padX, padY, newW, newH);
            resized.CopyTo(new Mat(padded, roi));

            return padded;
        }

        /// <summary>
        /// Draws detection bounding boxes and labels onto a cloned Mat.
        /// </summary>
        public static Mat DrawDetections(Mat source, IEnumerable<DetectionResult> detections, bool showConfidence = true)
        {
            var output = source.Clone();
            foreach (var det in detections)
            {
                var color = Palette[Math.Abs(det.ClassId) % Palette.Length];
                string idPrefix = det.TrackId > 0 ? $"#{det.TrackId} " : string.Empty;
                string text = showConfidence
                    ? $"{idPrefix}{det.Label} {det.Confidence:P0}"
                    : $"{idPrefix}{det.Label}";

                DrawBoxWithLabel(output, det.BoundingBox, text, color, thickness: 2);
            }

            return output;
        }

        /// <summary>
        /// Draws tracked objects with OK (Green, >= 2 labels) / NG (Red, &lt; 2 labels) status on models.
        /// </summary>
        public static Mat DrawInspectionResults(
            Mat source,
            IEnumerable<DetectionResult> detections,
            IReadOnlyList<ModelInspectionResult> inspections,
            bool showConfidence = true)
        {
            var output = source.Clone();
            var inspectionByModel = new Dictionary<DetectionResult, ModelInspectionResult>();
            foreach (var item in inspections)
            {
                inspectionByModel[item.Model] = item;
            }

            foreach (var det in detections)
            {
                string idPrefix = det.TrackId > 0 ? $"#{det.TrackId} " : string.Empty;

                if (inspectionByModel.TryGetValue(det, out var inspection))
                {
                    Scalar statusColor = inspection.IsOk
                        ? new Scalar(0, 200, 0)   // Green = OK
                        : new Scalar(0, 0, 255);  // Red = NG

                    string text = $"{idPrefix}{det.Label} [{inspection.StatusText} {inspection.AttachedLabels.Count}/{inspection.RequiredLabels}]";
                    DrawBoxWithLabel(output, det.BoundingBox, text, statusColor, thickness: 3);
                }
                else
                {
                    var color = Palette[Math.Abs(det.ClassId) % Palette.Length];
                    string text = showConfidence
                        ? $"{idPrefix}{det.Label} {det.Confidence:P0}"
                        : $"{idPrefix}{det.Label}";
                    DrawBoxWithLabel(output, det.BoundingBox, text, color, thickness: 2);
                }
            }

            return output;
        }

        private static void DrawBoxWithLabel(Mat output, RectangleF box, string text, Scalar color, int thickness)
        {
            var rect = new Rect(
                (int)Math.Max(0, box.X),
                (int)Math.Max(0, box.Y),
                (int)box.Width,
                (int)box.Height);

            Cv2.Rectangle(output, rect, color, thickness);

            var textSize = Cv2.GetTextSize(text, HersheyFonts.HersheySimplex, 0.55, 1, out int baseline);
            int labelY = Math.Max(rect.Y, textSize.Height + 6);

            var bgRect = new Rect(rect.X, labelY - textSize.Height - 6, textSize.Width + 8, textSize.Height + baseline + 4);
            Cv2.Rectangle(output, bgRect, color, -1);
            Cv2.PutText(output, text, new OpenCvSharp.Point(rect.X + 4, labelY - 4),
                HersheyFonts.HersheySimplex, 0.55, Scalar.White, 1, LineTypes.AntiAlias);
        }

        public static void DrawFps(Mat frame, double fps)
        {
            string fpsText = $"FPS: {fps:F1}";
            Cv2.PutText(frame, fpsText, new OpenCvSharp.Point(12, 28),
                HersheyFonts.HersheySimplex, 0.8, Scalar.LimeGreen, 2, LineTypes.AntiAlias);
        }

        public static Bitmap MatToBitmap(Mat mat)
        {
            return BitmapConverter.ToBitmap(mat);
        }
    }
}
