#nullable enable
namespace YOLO_OpenCV_Detection.Forms
{
    partial class SettingsForm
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
            lblModelPath = new System.Windows.Forms.Label();
            txtModelPath = new System.Windows.Forms.TextBox();
            btnBrowseModel = new System.Windows.Forms.Button();
            lblLabelsPath = new System.Windows.Forms.Label();
            txtLabelsPath = new System.Windows.Forms.TextBox();
            btnBrowseLabels = new System.Windows.Forms.Button();
            lblCameraIndex = new System.Windows.Forms.Label();
            numCameraIndex = new System.Windows.Forms.NumericUpDown();
            chkUseGpu = new System.Windows.Forms.CheckBox();
            chkShowFps = new System.Windows.Forms.CheckBox();
            chkShowConfidence = new System.Windows.Forms.CheckBox();
            btnSave = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(numCameraIndex)).BeginInit();
            SuspendLayout();

            // lblModelPath
            lblModelPath.AutoSize = true;
            lblModelPath.Location = new System.Drawing.Point(16, 18);
            lblModelPath.Name = "lblModelPath";
            lblModelPath.Size = new System.Drawing.Size(95, 15);
            lblModelPath.Text = "ONNX Model:";

            // txtModelPath
            txtModelPath.Location = new System.Drawing.Point(16, 38);
            txtModelPath.Name = "txtModelPath";
            txtModelPath.Size = new System.Drawing.Size(340, 23);

            // btnBrowseModel
            btnBrowseModel.Location = new System.Drawing.Point(364, 37);
            btnBrowseModel.Name = "btnBrowseModel";
            btnBrowseModel.Size = new System.Drawing.Size(75, 25);
            btnBrowseModel.Text = "Browse...";
            btnBrowseModel.Click += btnBrowseModel_Click;

            // lblLabelsPath
            lblLabelsPath.AutoSize = true;
            lblLabelsPath.Location = new System.Drawing.Point(16, 74);
            lblLabelsPath.Name = "lblLabelsPath";
            lblLabelsPath.Size = new System.Drawing.Size(80, 15);
            lblLabelsPath.Text = "Labels File:";

            // txtLabelsPath
            txtLabelsPath.Location = new System.Drawing.Point(16, 94);
            txtLabelsPath.Name = "txtLabelsPath";
            txtLabelsPath.Size = new System.Drawing.Size(340, 23);

            // btnBrowseLabels
            btnBrowseLabels.Location = new System.Drawing.Point(364, 93);
            btnBrowseLabels.Name = "btnBrowseLabels";
            btnBrowseLabels.Size = new System.Drawing.Size(75, 25);
            btnBrowseLabels.Text = "Browse...";
            btnBrowseLabels.Click += btnBrowseLabels_Click;

            // lblCameraIndex
            lblCameraIndex.AutoSize = true;
            lblCameraIndex.Location = new System.Drawing.Point(16, 134);
            lblCameraIndex.Name = "lblCameraIndex";
            lblCameraIndex.Size = new System.Drawing.Size(85, 15);
            lblCameraIndex.Text = "Camera Index:";

            // numCameraIndex
            numCameraIndex.Location = new System.Drawing.Point(110, 131);
            numCameraIndex.Maximum = 10;
            numCameraIndex.Minimum = 0;
            numCameraIndex.Name = "numCameraIndex";
            numCameraIndex.Size = new System.Drawing.Size(60, 23);

            // chkUseGpu
            chkUseGpu.AutoSize = true;
            chkUseGpu.Location = new System.Drawing.Point(16, 168);
            chkUseGpu.Name = "chkUseGpu";
            chkUseGpu.Size = new System.Drawing.Size(150, 19);
            chkUseGpu.Text = "Use GPU (CUDA)";

            // chkShowFps
            chkShowFps.AutoSize = true;
            chkShowFps.Location = new System.Drawing.Point(16, 195);
            chkShowFps.Name = "chkShowFps";
            chkShowFps.Size = new System.Drawing.Size(120, 19);
            chkShowFps.Text = "Show FPS";

            // chkShowConfidence
            chkShowConfidence.AutoSize = true;
            chkShowConfidence.Location = new System.Drawing.Point(16, 222);
            chkShowConfidence.Name = "chkShowConfidence";
            chkShowConfidence.Size = new System.Drawing.Size(160, 19);
            chkShowConfidence.Text = "Show Confidence Score";

            // btnSave
            btnSave.Location = new System.Drawing.Point(283, 258);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(75, 28);
            btnSave.Text = "Save";
            btnSave.Click += btnSave_Click;

            // btnCancel
            btnCancel.Location = new System.Drawing.Point(364, 258);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(75, 28);
            btnCancel.Text = "Cancel";
            btnCancel.Click += btnCancel_Click;

            // SettingsForm
            AcceptButton = btnSave;
            CancelButton = btnCancel;
            ClientSize = new System.Drawing.Size(456, 302);
            Controls.Add(lblModelPath);
            Controls.Add(txtModelPath);
            Controls.Add(btnBrowseModel);
            Controls.Add(lblLabelsPath);
            Controls.Add(txtLabelsPath);
            Controls.Add(btnBrowseLabels);
            Controls.Add(lblCameraIndex);
            Controls.Add(numCameraIndex);
            Controls.Add(chkUseGpu);
            Controls.Add(chkShowFps);
            Controls.Add(chkShowConfidence);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SettingsForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "YOLO & OpenCV Settings";
            ((System.ComponentModel.ISupportInitialize)(numCameraIndex)).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.ComponentModel.IContainer? components = null;
        private System.Windows.Forms.Label lblModelPath = null!;
        private System.Windows.Forms.TextBox txtModelPath = null!;
        private System.Windows.Forms.Button btnBrowseModel = null!;
        private System.Windows.Forms.Label lblLabelsPath = null!;
        private System.Windows.Forms.TextBox txtLabelsPath = null!;
        private System.Windows.Forms.Button btnBrowseLabels = null!;
        private System.Windows.Forms.Label lblCameraIndex = null!;
        private System.Windows.Forms.NumericUpDown numCameraIndex = null!;
        private System.Windows.Forms.CheckBox chkUseGpu = null!;
        private System.Windows.Forms.CheckBox chkShowFps = null!;
        private System.Windows.Forms.CheckBox chkShowConfidence = null!;
        private System.Windows.Forms.Button btnSave = null!;
        private System.Windows.Forms.Button btnCancel = null!;
    }
}
