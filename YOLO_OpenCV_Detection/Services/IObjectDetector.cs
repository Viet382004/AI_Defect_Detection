using System;
using System.Collections.Generic;
using OpenCvSharp;
using YOLO_OpenCV_Detection.Models;

namespace YOLO_OpenCV_Detection.Services
{
    /// <summary>
    /// Contract for object detection engines.
    /// </summary>
    public interface IObjectDetector : IDisposable
    {
        bool IsLoaded { get; }
        YoloConfig Config { get; }

        void LoadModel(YoloConfig config);
        List<DetectionResult> Detect(Mat image);
    }
}
