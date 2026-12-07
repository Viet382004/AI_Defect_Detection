#nullable enable
namespace YOLO_OpenCV_Detection
{
    partial class Form1
    {
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelTop = new System.Windows.Forms.Panel();
            btnLoadModel = new System.Windows.Forms.Button();
            btnOpenImage = new System.Windows.Forms.Button();
            btnOpenVideo = new System.Windows.Forms.Button();
            btnStartCamera = new System.Windows.Forms.Button();
            btnStop = new System.Windows.Forms.Button();
            btnSaveResult = new System.Windows.Forms.Button();
            btnSettings = new System.Windows.Forms.Button();
            panelRight = new System.Windows.Forms.Panel();
            lblConfidence = new System.Windows.Forms.Label();
            lblConfidenceValue = new System.Windows.Forms.Label();
            trackConfidence = new System.Windows.Forms.TrackBar();
            lblNms = new System.Windows.Forms.Label();
            lblNmsValue = new System.Windows.Forms.Label();
            trackNms = new System.Windows.Forms.TrackBar();
            lblDetectionsTitle = new System.Windows.Forms.Label();
            lstDetections = new System.Windows.Forms.ListBox();
            pictureBoxDisplay = new System.Windows.Forms.PictureBox();
            statusStrip1 = new System.Windows.Forms.StatusStrip();
            lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            lblDetectionCount = new System.Windows.Forms.ToolStripStatusLabel();
            lblFpsStatus = new System.Windows.Forms.ToolStripStatusLabel();
            panelTop.SuspendLayout();
            panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(trackConfidence)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(trackNms)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(pictureBoxDisplay)).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();

            // panelTop
            panelTop.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            panelTop.Controls.Add(btnLoadModel);
            panelTop.Controls.Add(btnOpenImage);
            panelTop.Controls.Add(btnOpenVideo);
            panelTop.Controls.Add(btnStartCamera);
            panelTop.Controls.Add(btnStop);
            panelTop.Controls.Add(btnSaveResult);
            panelTop.Controls.Add(btnSettings);
            panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            panelTop.Location = new System.Drawing.Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new System.Drawing.Size(1120, 48);

            // btnLoadModel
            btnLoadModel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLoadModel.ForeColor = System.Drawing.Color.White;
            btnLoadModel.Location = new System.Drawing.Point(12, 9);
            btnLoadModel.Name = "btnLoadModel";
            btnLoadModel.Size = new System.Drawing.Size(130, 30);
            btnLoadModel.Text = "Load Model (.onnx)";
            btnLoadModel.Click += btnLoadModel_Click;

            // btnOpenImage
            btnOpenImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnOpenImage.ForeColor = System.Drawing.Color.White;
            btnOpenImage.Location = new System.Drawing.Point(150, 9);
            btnOpenImage.Name = "btnOpenImage";
            btnOpenImage.Size = new System.Drawing.Size(100, 30);
            btnOpenImage.Text = "Open Image";
            btnOpenImage.Click += btnOpenImage_Click;

            // btnOpenVideo
            btnOpenVideo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnOpenVideo.ForeColor = System.Drawing.Color.White;
            btnOpenVideo.Location = new System.Drawing.Point(258, 9);
            btnOpenVideo.Name = "btnOpenVideo";
            btnOpenVideo.Size = new System.Drawing.Size(100, 30);
            btnOpenVideo.Text = "Open Video";
            btnOpenVideo.Click += btnOpenVideo_Click;

            // btnStartCamera
            btnStartCamera.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnStartCamera.ForeColor = System.Drawing.Color.LightGreen;
            btnStartCamera.Location = new System.Drawing.Point(366, 9);
            btnStartCamera.Name = "btnStartCamera";
            btnStartCamera.Size = new System.Drawing.Size(105, 30);
            btnStartCamera.Text = "Start Webcam";
            btnStartCamera.Click += btnStartCamera_Click;

            // btnStop
            btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnStop.ForeColor = System.Drawing.Color.IndianRed;
            btnStop.Location = new System.Drawing.Point(479, 9);
            btnStop.Name = "btnStop";
            btnStop.Size = new System.Drawing.Size(75, 30);
            btnStop.Text = "Stop";
            btnStop.Click += btnStop_Click;

            // btnSaveResult
            btnSaveResult.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSaveResult.ForeColor = System.Drawing.Color.White;
            btnSaveResult.Location = new System.Drawing.Point(562, 9);
            btnSaveResult.Name = "btnSaveResult";
            btnSaveResult.Size = new System.Drawing.Size(95, 30);
            btnSaveResult.Text = "Save Result";
            btnSaveResult.Click += btnSaveResult_Click;

            // btnSettings
            btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSettings.ForeColor = System.Drawing.Color.White;
            btnSettings.Location = new System.Drawing.Point(665, 9);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new System.Drawing.Size(85, 30);
            btnSettings.Text = "Settings";
            btnSettings.Click += btnSettings_Click;

            // panelRight
            panelRight.BackColor = System.Drawing.Color.FromArgb(37, 37, 38);
            panelRight.Controls.Add(lblConfidence);
            panelRight.Controls.Add(lblConfidenceValue);
            panelRight.Controls.Add(trackConfidence);
            panelRight.Controls.Add(lblNms);
            panelRight.Controls.Add(lblNmsValue);
            panelRight.Controls.Add(trackNms);
            panelRight.Controls.Add(lblDetectionsTitle);
            panelRight.Controls.Add(lstDetections);
            panelRight.Dock = System.Windows.Forms.DockStyle.Right;
            panelRight.Location = new System.Drawing.Point(840, 48);
            panelRight.Name = "panelRight";
            panelRight.Size = new System.Drawing.Size(280, 578);

            // lblConfidence
            lblConfidence.AutoSize = true;
            lblConfidence.ForeColor = System.Drawing.Color.White;
            lblConfidence.Location = new System.Drawing.Point(14, 16);
            lblConfidence.Name = "lblConfidence";
            lblConfidence.Size = new System.Drawing.Size(130, 15);
            lblConfidence.Text = "Confidence Threshold:";

            // lblConfidenceValue
            lblConfidenceValue.AutoSize = true;
            lblConfidenceValue.ForeColor = System.Drawing.Color.DeepSkyBlue;
            lblConfidenceValue.Location = new System.Drawing.Point(225, 16);
            lblConfidenceValue.Name = "lblConfidenceValue";
            lblConfidenceValue.Size = new System.Drawing.Size(35, 15);
            lblConfidenceValue.Text = "0.45";

            // trackConfidence
            trackConfidence.Location = new System.Drawing.Point(14, 36);
            trackConfidence.Maximum = 95;
            trackConfidence.Minimum = 10;
            trackConfidence.Name = "trackConfidence";
            trackConfidence.Size = new System.Drawing.Size(250, 45);
            trackConfidence.TickFrequency = 5;
            trackConfidence.Value = 45;
            trackConfidence.Scroll += trackConfidence_Scroll;

            // lblNms
            lblNms.AutoSize = true;
            lblNms.ForeColor = System.Drawing.Color.White;
            lblNms.Location = new System.Drawing.Point(14, 86);
            lblNms.Name = "lblNms";
            lblNms.Size = new System.Drawing.Size(100, 15);
            lblNms.Text = "NMS Threshold:";

            // lblNmsValue
            lblNmsValue.AutoSize = true;
            lblNmsValue.ForeColor = System.Drawing.Color.DeepSkyBlue;
            lblNmsValue.Location = new System.Drawing.Point(225, 86);
            lblNmsValue.Name = "lblNmsValue";
            lblNmsValue.Size = new System.Drawing.Size(35, 15);
            lblNmsValue.Text = "0.50";

            // trackNms
            trackNms.Location = new System.Drawing.Point(14, 106);
            trackNms.Maximum = 95;
            trackNms.Minimum = 10;
            trackNms.Name = "trackNms";
            trackNms.Size = new System.Drawing.Size(250, 45);
            trackNms.TickFrequency = 5;
            trackNms.Value = 50;
            trackNms.Scroll += trackNms_Scroll;

            // lblDetectionsTitle
            lblDetectionsTitle.AutoSize = true;
            lblDetectionsTitle.ForeColor = System.Drawing.Color.White;
            lblDetectionsTitle.Location = new System.Drawing.Point(14, 158);
            lblDetectionsTitle.Name = "lblDetectionsTitle";
            lblDetectionsTitle.Size = new System.Drawing.Size(105, 15);
            lblDetectionsTitle.Text = "Detected Objects:";

            // lstDetections
            lstDetections.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            lstDetections.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            lstDetections.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            lstDetections.ForeColor = System.Drawing.Color.Gainsboro;
            lstDetections.Location = new System.Drawing.Point(14, 180);
            lstDetections.Name = "lstDetections";
            lstDetections.Size = new System.Drawing.Size(250, 380);

            // pictureBoxDisplay
            pictureBoxDisplay.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            pictureBoxDisplay.Dock = System.Windows.Forms.DockStyle.Fill;
            pictureBoxDisplay.Location = new System.Drawing.Point(0, 48);
            pictureBoxDisplay.Name = "pictureBoxDisplay";
            pictureBoxDisplay.Size = new System.Drawing.Size(840, 578);
            pictureBoxDisplay.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pictureBoxDisplay.TabStop = false;

            // statusStrip1
            statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                lblStatus,
                lblDetectionCount,
                lblFpsStatus
            });
            statusStrip1.Location = new System.Drawing.Point(0, 626);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new System.Drawing.Size(1120, 22);

            // lblStatus
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(950, 17);
            lblStatus.Spring = true;
            lblStatus.Text = "Ready";
            lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // lblDetectionCount
            lblDetectionCount.Name = "lblDetectionCount";
            lblDetectionCount.Size = new System.Drawing.Size(80, 17);
            lblDetectionCount.Text = "Objects: 0";

            // lblFpsStatus
            lblFpsStatus.Name = "lblFpsStatus";
            lblFpsStatus.Size = new System.Drawing.Size(70, 17);
            lblFpsStatus.Text = "FPS: 0.0";

            // Form1
            ClientSize = new System.Drawing.Size(1120, 648);
            Controls.Add(pictureBoxDisplay);
            Controls.Add(panelRight);
            Controls.Add(panelTop);
            Controls.Add(statusStrip1);
            MinimumSize = new System.Drawing.Size(860, 520);
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "YOLO & OpenCV Object Detection";
            panelTop.ResumeLayout(false);
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(trackConfidence)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(trackNms)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(pictureBoxDisplay)).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.ComponentModel.IContainer? components = null;
        private System.Windows.Forms.Panel panelTop = null!;
        private System.Windows.Forms.Button btnLoadModel = null!;
        private System.Windows.Forms.Button btnOpenImage = null!;
        private System.Windows.Forms.Button btnOpenVideo = null!;
        private System.Windows.Forms.Button btnStartCamera = null!;
        private System.Windows.Forms.Button btnStop = null!;
        private System.Windows.Forms.Button btnSaveResult = null!;
        private System.Windows.Forms.Button btnSettings = null!;
        private System.Windows.Forms.Panel panelRight = null!;
        private System.Windows.Forms.Label lblConfidence = null!;
        private System.Windows.Forms.Label lblConfidenceValue = null!;
        private System.Windows.Forms.TrackBar trackConfidence = null!;
        private System.Windows.Forms.Label lblNms = null!;
        private System.Windows.Forms.Label lblNmsValue = null!;
        private System.Windows.Forms.TrackBar trackNms = null!;
        private System.Windows.Forms.Label lblDetectionsTitle = null!;
        private System.Windows.Forms.ListBox lstDetections = null!;
        private System.Windows.Forms.PictureBox pictureBoxDisplay = null!;
        private System.Windows.Forms.StatusStrip statusStrip1 = null!;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus = null!;
        private System.Windows.Forms.ToolStripStatusLabel lblDetectionCount = null!;
        private System.Windows.Forms.ToolStripStatusLabel lblFpsStatus = null!;
    }
}
