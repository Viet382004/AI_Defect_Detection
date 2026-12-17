using System.Collections.Generic;

namespace YOLO_OpenCV_Detection.Models
{
    /// <summary>
    /// Represents the Assy inspection result (OK/NG) for a single tracked model and its attached labels.
    /// </summary>
    public class ModelInspectionResult
    {
        public DetectionResult Model { get; set; } = new DetectionResult();
        public List<DetectionResult> AttachedLabels { get; set; } = new List<DetectionResult>();
        public int RequiredLabels { get; set; } = 2;

        public bool IsOk => AttachedLabels.Count >= RequiredLabels;
        public string StatusText => IsOk ? "OK" : "NG";

        public override string ToString()
        {
            string idText = Model.TrackId > 0 ? $"#{Model.TrackId} " : string.Empty;
            return $"{idText}{Model.Label} -> {StatusText} ({AttachedLabels.Count}/{RequiredLabels} labels)";
        }
    }
}
