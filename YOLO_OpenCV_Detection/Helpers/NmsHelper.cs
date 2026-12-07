using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using YOLO_OpenCV_Detection.Models;

namespace YOLO_OpenCV_Detection.Helpers
{
    /// <summary>
    /// Provides Intersection-over-Union (IoU) and Non-Maximum Suppression (NMS) utilities.
    /// </summary>
    public static class NmsHelper
    {
        public static List<DetectionResult> ApplyNms(List<DetectionResult> detections, float nmsThreshold)
        {
            var results = new List<DetectionResult>();
            if (detections == null || detections.Count == 0)
                return results;

            // Group by ClassId so NMS is applied per class
            var grouped = detections.GroupBy(d => d.ClassId);
            foreach (var group in grouped)
            {
                var sorted = group.OrderByDescending(d => d.Confidence).ToList();
                var suppressed = new bool[sorted.Count];

                for (int i = 0; i < sorted.Count; i++)
                {
                    if (suppressed[i])
                        continue;

                    var current = sorted[i];
                    results.Add(current);

                    for (int j = i + 1; j < sorted.Count; j++)
                    {
                        if (suppressed[j])
                            continue;

                        if (CalculateIoU(current.BoundingBox, sorted[j].BoundingBox) > nmsThreshold)
                        {
                            suppressed[j] = true;
                        }
                    }
                }
            }

            return results.OrderByDescending(r => r.Confidence).ToList();
        }

        public static float CalculateIoU(RectangleF a, RectangleF b)
        {
            float x1 = Math.Max(a.Left, b.Left);
            float y1 = Math.Max(a.Top, b.Top);
            float x2 = Math.Min(a.Right, b.Right);
            float y2 = Math.Min(a.Bottom, b.Bottom);

            float interWidth = Math.Max(0, x2 - x1);
            float interHeight = Math.Max(0, y2 - y1);
            float intersection = interWidth * interHeight;

            float union = (a.Width * a.Height) + (b.Width * b.Height) - intersection;
            return union <= 0 ? 0f : intersection / union;
        }
    }
}
