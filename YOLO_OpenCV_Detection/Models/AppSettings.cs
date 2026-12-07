namespace YOLO_OpenCV_Detection.Models
{
    /// <summary>
    /// General application settings for camera, display, and output.
    /// </summary>
    public class AppSettings
    {
        public int CameraIndex { get; set; } = 0;
        public bool ShowFps { get; set; } = true;
        public bool ShowConfidence { get; set; } = true;
        public string OutputDirectory { get; set; } = "Output";
    }
}
