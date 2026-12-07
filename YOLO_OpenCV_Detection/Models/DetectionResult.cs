using System.Drawing;

namespace YOLO_OpenCV_Detection.Models
{
    /// <summary>
    /// Represents a single object detection result from YOLO.
    /// </summary>
    public class DetectionResult
    {
        public int ClassId { get; set; }
        public string Label { get; set; } = string.Empty;
        public float Confidence { get; set; }
        public RectangleF BoundingBox { get; set; }

        public override string ToString()
        {
            return $"{Label} ({Confidence:P1}) [{BoundingBox.X:F0}, {BoundingBox.Y:F0}, {BoundingBox.Width:F0}, {BoundingBox.Height:F0}]";
        }
    }
}
