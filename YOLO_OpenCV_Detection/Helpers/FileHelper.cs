using System.Windows.Forms;

namespace YOLO_OpenCV_Detection.Helpers
{
    /// <summary>
    /// Common file dialog helpers for models, labels, images, and videos.
    /// </summary>
    public static class FileHelper
    {
        public static string? BrowseOnnxModel()
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Select YOLO ONNX Model",
                Filter = "ONNX Model (*.onnx)|*.onnx|All Files (*.*)|*.*"
            };
            return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
        }

        public static string? BrowseLabelsFile()
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Select Class Labels File",
                Filter = "Label Files (*.names;*.txt)|*.names;*.txt|All Files (*.*)|*.*"
            };
            return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
        }

        public static string? BrowseImageFile()
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Select Image",
                Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp;*.webp)|*.jpg;*.jpeg;*.png;*.bmp;*.webp|All Files (*.*)|*.*"
            };
            return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
        }

        public static string? BrowseVideoFile()
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Select Video",
                Filter = "Video Files (*.mp4;*.avi;*.mkv;*.mov;*.wmv)|*.mp4;*.avi;*.mkv;*.mov;*.wmv|All Files (*.*)|*.*"
            };
            return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
        }

        public static string? SaveImageFile(string defaultName = "detection_result.png")
        {
            using var dialog = new SaveFileDialog
            {
                Title = "Save Detection Result",
                FileName = defaultName,
                Filter = "PNG Image (*.png)|*.png|JPEG Image (*.jpg)|*.jpg"
            };
            return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
        }
    }
}
