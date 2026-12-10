using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using OpenCvSharp;

namespace YOLO_OpenCV_Detection.Services
{
    /// <summary>
    /// Captures frames from a webcam or video file using OpenCvSharp VideoCapture.
    /// </summary>
    public class OpenCvVideoService : IDisposable
    {
        private VideoCapture? _capture;
        private CancellationTokenSource? _cts;
        private Task? _captureTask;

        public bool IsRunning => _captureTask != null && !_captureTask.IsCompleted;

        public event Action<Mat, double>? FrameCaptured;
        public event Action? PlaybackCompleted;

        public void StartCamera(int cameraIndex = 0)
        {
            Stop();
            _capture = new VideoCapture(cameraIndex, VideoCaptureAPIs.DSHOW);
            if (!_capture.IsOpened())
                _capture = new VideoCapture(cameraIndex);

            if (!_capture.IsOpened())
                throw new InvalidOperationException($"Cannot open camera index {cameraIndex}.");

            StartLoop(isVideoFile: false);
        }

        public void StartVideo(string videoPath)
        {
            Stop();
            _capture = new VideoCapture(videoPath, VideoCaptureAPIs.FFMPEG);
            if (!_capture.IsOpened())
                _capture = new VideoCapture(videoPath);

            if (!_capture.IsOpened())
                throw new InvalidOperationException($"Cannot open video file: {videoPath}");

            StartLoop(isVideoFile: true);
        }

        private void StartLoop(bool isVideoFile)
        {
            _cts = new CancellationTokenSource();
            var token = _cts.Token;

            double targetFps = isVideoFile && _capture != null && _capture.Fps > 0
                ? _capture.Fps
                : 30.0;
            int frameDelayMs = Math.Max(1, (int)(1000.0 / targetFps));

            _captureTask = Task.Run(async () =>
            {
                var sw = new Stopwatch();
                using var frame = new Mat();

                while (!token.IsCancellationRequested && _capture != null)
                {
                    sw.Restart();
                    if (!_capture.Read(frame) || frame.Empty())
                    {
                        if (isVideoFile)
                            PlaybackCompleted?.Invoke();
                        break;
                    }

                    double elapsedSec = Math.Max(sw.Elapsed.TotalSeconds, 0.001);
                    double fps = 1.0 / elapsedSec;

                    using var cloned = frame.Clone();
                    FrameCaptured?.Invoke(cloned, fps);

                    if (isVideoFile)
                    {
                        int remaining = frameDelayMs - (int)sw.ElapsedMilliseconds;
                        if (remaining > 0)
                            await Task.Delay(remaining, token).ConfigureAwait(false);
                    }
                }
            }, token);
        }

        public void Stop()
        {
            _cts?.Cancel();
            try
            {
                _captureTask?.Wait(500);
            }
            catch
            {
                // Ignore task cancellation exceptions on stop
            }

            _cts?.Dispose();
            _cts = null;
            _captureTask = null;

            _capture?.Release();
            _capture?.Dispose();
            _capture = null;
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
