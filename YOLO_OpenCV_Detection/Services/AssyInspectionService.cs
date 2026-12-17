using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using YOLO_OpenCV_Detection.Models;

namespace YOLO_OpenCV_Detection.Services
{
    /// <summary>
    /// Evaluates each detected model against detected labels to determine OK (2+ labels) or NG (< 2 labels).
    /// </summary>
    public static class AssyInspectionService
    {
        public static bool IsModelClass(DetectionResult det)
        {
            return det.Label.Contains("model", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsLabelClass(DetectionResult det)
        {
            return det.Label.Contains("label", StringComparison.OrdinalIgnoreCase)
                || det.Label.Contains("tem", StringComparison.OrdinalIgnoreCase);
        }

        public static List<ModelInspectionResult> Evaluate(
            IReadOnlyList<DetectionResult> detections,
            int requiredLabels = 2,
            float edgeMarginPx = 8f)
        {
            var models = detections.Where(IsModelClass).ToList();
            var labels = detections.Where(IsLabelClass).ToList();

            var results = new List<ModelInspectionResult>();
            var usedLabelIndices = new HashSet<int>();

            foreach (var model in models)
            {
                var expandedBox = new RectangleF(
                    model.BoundingBox.X - edgeMarginPx,
                    model.BoundingBox.Y - edgeMarginPx,
                    model.BoundingBox.Width + edgeMarginPx * 2,
                    model.BoundingBox.Height + edgeMarginPx * 2);

                var attached = new List<DetectionResult>();

                for (int i = 0; i < labels.Count; i++)
                {
                    if (usedLabelIndices.Contains(i))
                        continue;

                    var lbl = labels[i];
                    float cx = lbl.BoundingBox.X + lbl.BoundingBox.Width * 0.5f;
                    float cy = lbl.BoundingBox.Y + lbl.BoundingBox.Height * 0.5f;

                    if (expandedBox.Contains(cx, cy))
                    {
                        attached.Add(lbl);
                        usedLabelIndices.Add(i);
                    }
                }

                results.Add(new ModelInspectionResult
                {
                    Model = model,
                    AttachedLabels = attached,
                    RequiredLabels = requiredLabels
                });
            }

            return results;
        }
    }
}
