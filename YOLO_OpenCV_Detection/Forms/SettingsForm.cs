using System;
using System.Windows.Forms;
using YOLO_OpenCV_Detection.Helpers;
using YOLO_OpenCV_Detection.Models;

namespace YOLO_OpenCV_Detection.Forms
{
    public partial class SettingsForm : Form
    {
        public YoloConfig YoloConfig { get; private set; }
        public AppSettings AppSettings { get; private set; }

        public SettingsForm(YoloConfig yoloConfig, AppSettings appSettings)
        {
            InitializeComponent();

            YoloConfig = new YoloConfig
            {
                ModelPath = yoloConfig.ModelPath,
                LabelsPath = yoloConfig.LabelsPath,
                InputWidth = yoloConfig.InputWidth,
                InputHeight = yoloConfig.InputHeight,
                ConfidenceThreshold = yoloConfig.ConfidenceThreshold,
                NmsThreshold = yoloConfig.NmsThreshold,
                UseGpu = yoloConfig.UseGpu
            };

            AppSettings = new AppSettings
            {
                CameraIndex = appSettings.CameraIndex,
                ShowFps = appSettings.ShowFps,
                ShowConfidence = appSettings.ShowConfidence,
                OutputDirectory = appSettings.OutputDirectory
            };

            LoadValues();
        }

        private void LoadValues()
        {
            txtModelPath.Text = YoloConfig.ModelPath;
            txtLabelsPath.Text = YoloConfig.LabelsPath;
            numCameraIndex.Value = Math.Clamp(AppSettings.CameraIndex, 0, 10);
            chkUseGpu.Checked = YoloConfig.UseGpu;
            chkShowFps.Checked = AppSettings.ShowFps;
            chkShowConfidence.Checked = AppSettings.ShowConfidence;
        }

        private void btnBrowseModel_Click(object? sender, EventArgs e)
        {
            var path = FileHelper.BrowseOnnxModel();
            if (!string.IsNullOrEmpty(path))
                txtModelPath.Text = path;
        }

        private void btnBrowseLabels_Click(object? sender, EventArgs e)
        {
            var path = FileHelper.BrowseLabelsFile();
            if (!string.IsNullOrEmpty(path))
                txtLabelsPath.Text = path;
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            YoloConfig.ModelPath = txtModelPath.Text.Trim();
            YoloConfig.LabelsPath = txtLabelsPath.Text.Trim();
            YoloConfig.UseGpu = chkUseGpu.Checked;

            AppSettings.CameraIndex = (int)numCameraIndex.Value;
            AppSettings.ShowFps = chkShowFps.Checked;
            AppSettings.ShowConfidence = chkShowConfidence.Checked;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
