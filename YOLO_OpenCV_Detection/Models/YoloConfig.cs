namespace YOLO_OpenCV_Detection.Models
{
    /// <summary>
    /// Configuration parameters for loading and running a YOLO ONNX model.
    /// </summary>
    public class YoloConfig
    {
        public string ModelPath { get; set; } = string.Empty;
        public string LabelsPath { get; set; } = "Resources\\coco.names";
        public int InputWidth { get; set; } = 640;
        public int InputHeight { get; set; } = 640;
        public float ConfidenceThreshold { get; set; } = 0.45f;
        public float NmsThreshold { get; set; } = 0.50f;
        public bool UseGpu { get; set; } = false;
    }
}
