using System.Drawing;

namespace YOLO_OpenCV_Detection.Models
{
    /// <summary>
    /// Represents a single object detection result from YOLO, optionally with a persistent TrackId.
    /// </summary>
    public class DetectionResult
    {
        public int TrackId { get; set; }
        public int ClassId { get; set; }
        public string Label { get; set; } = string.Empty;
        public float Confidence { get; set; }
        public RectangleF BoundingBox { get; set; }

        public override string ToString()
        {
            string idPrefix = TrackId > 0 ? $"#{TrackId} " : string.Empty;
            return $"{idPrefix}{Label} ({Confidence:P1}) [{BoundingBox.X:F0}, {BoundingBox.Y:F0}, {BoundingBox.Width:F0}, {BoundingBox.Height:F0}]";
        }
    }
}
