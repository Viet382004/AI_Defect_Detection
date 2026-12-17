using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using OpenCvSharp;
using YOLO_OpenCV_Detection.Forms;
using YOLO_OpenCV_Detection.Helpers;
using YOLO_OpenCV_Detection.Models;
using YOLO_OpenCV_Detection.Services;

namespace YOLO_OpenCV_Detection
{
    public partial class Form1 : Form
    {
        private readonly IObjectDetector _detector = new YoloOnnxDetector();
        private readonly OpenCvVideoService _videoService = new OpenCvVideoService();
        private readonly SimpleObjectTracker _tracker = new SimpleObjectTracker();
        private YoloConfig _yoloConfig = new YoloConfig();
        private AppSettings _appSettings = new AppSettings();

        private Mat? _currentSourceMat;
        private int _isProcessingFrame;

        public Form1()
        {
            InitializeComponent();
            _videoService.FrameCaptured += VideoService_FrameCaptured;
            _videoService.PlaybackCompleted += VideoService_PlaybackCompleted;
            UpdateStatus("Ready. Load an ONNX model to start detecting.");
        }

        private void btnLoadModel_Click(object? sender, EventArgs e)
        {
            var modelPath = FileHelper.BrowseOnnxModel();
            if (string.IsNullOrEmpty(modelPath))
                return;

            _yoloConfig.ModelPath = modelPath;
            LoadYoloModel();
        }

        private void LoadYoloModel()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                _detector.LoadModel(_yoloConfig);
                UpdateStatus($"Model loaded: {System.IO.Path.GetFileName(_yoloConfig.ModelPath)} ({_yoloConfig.InputWidth}x{_yoloConfig.InputHeight})");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load YOLO model:\n{ex.Message}", "Model Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Failed to load model.");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnOpenImage_Click(object? sender, EventArgs e)
        {
            var imagePath = FileHelper.BrowseImageFile();
            if (string.IsNullOrEmpty(imagePath))
                return;

            try
            {
                _videoService.Stop();
                _tracker.Reset();
                _currentSourceMat?.Dispose();

                byte[] imageBytes = System.IO.File.ReadAllBytes(imagePath);
                _currentSourceMat = Cv2.ImDecode(imageBytes, ImreadModes.Color);

                if (_currentSourceMat == null || _currentSourceMat.Empty())
                {
                    MessageBox.Show("Could not read the selected image.", "Image Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                UpdateStatus($"Image: {System.IO.Path.GetFileName(imagePath)} ({_currentSourceMat.Width}x{_currentSourceMat.Height})");
                ProcessAndDisplayFrame(_currentSourceMat, fps: 0);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening/detecting image:\n{ex.Message}", "Image Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus($"Image error: {ex.Message}");
            }
        }

        private void btnOpenVideo_Click(object? sender, EventArgs e)
        {
            var videoPath = FileHelper.BrowseVideoFile();
            if (string.IsNullOrEmpty(videoPath))
                return;

            try
            {
                _tracker.Reset();
                _videoService.StartVideo(videoPath);
                UpdateStatus($"Playing video: {System.IO.Path.GetFileName(videoPath)}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cannot open video:\n{ex.Message}", "Video Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStartCamera_Click(object? sender, EventArgs e)
        {
            try
            {
                _tracker.Reset();
                _videoService.StartCamera(_appSettings.CameraIndex);
                UpdateStatus($"Webcam #{_appSettings.CameraIndex} started.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cannot start webcam:\n{ex.Message}", "Camera Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStop_Click(object? sender, EventArgs e)
        {
            _videoService.Stop();
            _tracker.Reset();
            UpdateStatus("Stopped.");
        }

        private void btnSaveResult_Click(object? sender, EventArgs e)
        {
            if (pictureBoxDisplay.Image == null)
            {
                MessageBox.Show("No image to save.", "Save Result",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var savePath = FileHelper.SaveImageFile();
            if (string.IsNullOrEmpty(savePath))
                return;

            pictureBoxDisplay.Image.Save(savePath);
            UpdateStatus($"Saved result to {System.IO.Path.GetFileName(savePath)}");
        }

        private void btnSettings_Click(object? sender, EventArgs e)
        {
            using var form = new SettingsForm(_yoloConfig, _appSettings);
            if (form.ShowDialog(this) != DialogResult.OK)
                return;

            bool modelChanged = form.YoloConfig.ModelPath != _yoloConfig.ModelPath
                || form.YoloConfig.LabelsPath != _yoloConfig.LabelsPath
                || form.YoloConfig.UseGpu != _yoloConfig.UseGpu;

            _yoloConfig = form.YoloConfig;
            _appSettings = form.AppSettings;

            if (modelChanged && !string.IsNullOrWhiteSpace(_yoloConfig.ModelPath))
            {
                LoadYoloModel();
            }
        }

        private void trackConfidence_Scroll(object? sender, EventArgs e)
        {
            float conf = trackConfidence.Value / 100f;
            _yoloConfig.ConfidenceThreshold = conf;
            lblConfidenceValue.Text = $"{conf:F2}";

            if (!_videoService.IsRunning && _currentSourceMat != null && !_currentSourceMat.Empty())
            {
                ProcessAndDisplayFrame(_currentSourceMat, fps: 0);
            }
        }

        private void trackNms_Scroll(object? sender, EventArgs e)
        {
            float nms = trackNms.Value / 100f;
            _yoloConfig.NmsThreshold = nms;
            lblNmsValue.Text = $"{nms:F2}";

            if (!_videoService.IsRunning && _currentSourceMat != null && !_currentSourceMat.Empty())
            {
                ProcessAndDisplayFrame(_currentSourceMat, fps: 0);
            }
        }

        private void VideoService_FrameCaptured(Mat frame, double fps)
        {
            if (Interlocked.CompareExchange(ref _isProcessingFrame, 1, 0) != 0)
                return;

            var frameCopy = frame.Clone();
            System.Threading.Tasks.Task.Run(() =>
            {
                try
                {
                    var sw = System.Diagnostics.Stopwatch.StartNew();
                    ProcessAndDisplayFrame(frameCopy, fps);
                    sw.Stop();

                    if (_detector.IsLoaded && sw.Elapsed.TotalSeconds > 0 && !IsDisposed)
                    {
                        double detectFps = 1.0 / sw.Elapsed.TotalSeconds;
                        BeginInvoke(new Action(() => lblFpsStatus.Text = $"FPS: {detectFps:F1}"));
                    }
                }
                catch (Exception ex)
                {
                    UpdateStatus($"Detection error: {ex.Message}");
                }
                finally
                {
                    frameCopy.Dispose();
                    Interlocked.Exchange(ref _isProcessingFrame, 0);
                }
            });
        }

        private void VideoService_PlaybackCompleted()
        {
            if (IsDisposed)
                return;

            BeginInvoke(new Action(() => UpdateStatus("Video playback completed.")));
        }

        private void ProcessAndDisplayFrame(Mat frame, double fps)
        {
            if (frame.Empty())
                return;

            List<DetectionResult> detections;
            List<ModelInspectionResult> inspections;
            Mat annotated;

            if (_detector.IsLoaded)
            {
                detections = _detector.Detect(frame);
                detections = _tracker.Update(detections);
                inspections = AssyInspectionService.Evaluate(detections, requiredLabels: 2);
                annotated = ImageHelper.DrawInspectionResults(frame, detections, inspections, _appSettings.ShowConfidence);
            }
            else
            {
                detections = new List<DetectionResult>();
                inspections = new List<ModelInspectionResult>();
                annotated = frame.Clone();
            }

            if (_appSettings.ShowFps && fps > 0)
            {
                ImageHelper.DrawFps(annotated, fps);
            }

            var bitmap = ImageHelper.MatToBitmap(annotated);
            annotated.Dispose();

            if (IsDisposed)
            {
                bitmap.Dispose();
                return;
            }

            void UpdateUi()
            {
                var oldImage = pictureBoxDisplay.Image;
                pictureBoxDisplay.Image = bitmap;
                oldImage?.Dispose();

                lstDetections.BeginUpdate();
                lstDetections.Items.Clear();
                foreach (var insp in inspections)
                {
                    lstDetections.Items.Add(insp.ToString());
                }
                foreach (var det in detections)
                {
                    lstDetections.Items.Add(det.ToString());
                }
                lstDetections.EndUpdate();

                lblDetectionCount.Text = $"Objects: {detections.Count}";
                if (fps > 0)
                    lblFpsStatus.Text = $"FPS: {fps:F1}";
            }

            if (InvokeRequired)
                BeginInvoke(new Action(UpdateUi));
            else
                UpdateUi();
        }

        private void UpdateStatus(string message)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => lblStatus.Text = message));
                return;
            }
            lblStatus.Text = message;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _videoService.Stop();
            _videoService.Dispose();
            _detector.Dispose();
            _currentSourceMat?.Dispose();
            pictureBoxDisplay.Image?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
