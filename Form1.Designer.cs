namespace YoutubeDownloader
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblUrl = new Label();
            txtUrl = new TextBox();
            btnDownload = new Button();
            progressBar = new ProgressBar();
            lblStatus = new Label();
            chkAudioOnly = new CheckBox();
            txtLog = new TextBox();
            lblPath = new Label();
            txtPath = new TextBox();
            btnSelectPath = new Button();
            SuspendLayout();
            // 
            // lblUrl
            // 
            lblUrl.AutoSize = true;
            lblUrl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUrl.ForeColor = Color.White;
            lblUrl.Location = new Point(12, 15);
            lblUrl.Name = "lblUrl";
            lblUrl.Size = new Size(134, 19);
            lblUrl.TabIndex = 0;
            lblUrl.Text = "Video/Playlist URL:";
            // 
            // txtUrl
            // 
            txtUrl.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtUrl.BackColor = Color.FromArgb(45, 45, 48);
            txtUrl.BorderStyle = BorderStyle.FixedSingle;
            txtUrl.Font = new Font("Segoe UI", 10F);
            txtUrl.ForeColor = Color.White;
            txtUrl.Location = new Point(152, 12);
            txtUrl.Name = "txtUrl";
            txtUrl.Size = new Size(420, 25);
            txtUrl.TabIndex = 1;
            // 
            // btnDownload
            // 
            btnDownload.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDownload.BackColor = Color.FromArgb(0, 122, 204);
            btnDownload.FlatAppearance.BorderSize = 0;
            btnDownload.FlatStyle = FlatStyle.Flat;
            btnDownload.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDownload.ForeColor = Color.White;
            btnDownload.Location = new Point(578, 12);
            btnDownload.Name = "btnDownload";
            btnDownload.Size = new Size(94, 60);
            btnDownload.TabIndex = 2;
            btnDownload.Text = "İNDİR";
            btnDownload.UseVisualStyleBackColor = false;
            btnDownload.Click += btnDownload_Click;
            // 
            // progressBar
            // 
            progressBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            progressBar.Location = new Point(12, 120);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(660, 23);
            progressBar.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F);
            lblStatus.ForeColor = Color.LightGray;
            lblStatus.Location = new Point(12, 146);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(37, 15);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Hazır.";
            // 
            // chkAudioOnly
            // 
            chkAudioOnly.AutoSize = true;
            chkAudioOnly.Checked = true;
            chkAudioOnly.CheckState = CheckState.Checked;
            chkAudioOnly.Font = new Font("Segoe UI", 10F);
            chkAudioOnly.ForeColor = Color.White;
            chkAudioOnly.Location = new Point(152, 47);
            chkAudioOnly.Name = "chkAudioOnly";
            chkAudioOnly.Size = new Size(163, 23);
            chkAudioOnly.TabIndex = 5;
            chkAudioOnly.Text = "Sadece Ses İndir (MP3)";
            chkAudioOnly.UseVisualStyleBackColor = true;
            // 
            // txtLog
            // 
            txtLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtLog.BackColor = Color.FromArgb(30, 30, 30);
            txtLog.BorderStyle = BorderStyle.FixedSingle;
            txtLog.Font = new Font("Consolas", 9F);
            txtLog.ForeColor = Color.Lime;
            txtLog.Location = new Point(12, 170);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(660, 279);
            txtLog.TabIndex = 6;
            // 
            // lblPath
            // 
            lblPath.AutoSize = true;
            lblPath.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPath.ForeColor = Color.White;
            lblPath.Location = new Point(12, 85);
            lblPath.Name = "lblPath";
            lblPath.Size = new Size(79, 19);
            lblPath.TabIndex = 7;
            lblPath.Text = "Kayıt Yeri:";
            // 
            // txtPath
            // 
            txtPath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPath.BackColor = Color.FromArgb(45, 45, 48);
            txtPath.BorderStyle = BorderStyle.FixedSingle;
            txtPath.Font = new Font("Segoe UI", 10F);
            txtPath.ForeColor = Color.White;
            txtPath.Location = new Point(152, 83);
            txtPath.Name = "txtPath";
            txtPath.ReadOnly = true;
            txtPath.Size = new Size(420, 25);
            txtPath.TabIndex = 8;
            // 
            // btnSelectPath
            // 
            btnSelectPath.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSelectPath.BackColor = Color.FromArgb(63, 63, 70);
            btnSelectPath.FlatAppearance.BorderSize = 0;
            btnSelectPath.FlatStyle = FlatStyle.Flat;
            btnSelectPath.Font = new Font("Segoe UI", 9F);
            btnSelectPath.ForeColor = Color.White;
            btnSelectPath.Location = new Point(578, 83);
            btnSelectPath.Name = "btnSelectPath";
            btnSelectPath.Size = new Size(94, 25);
            btnSelectPath.TabIndex = 9;
            btnSelectPath.Text = "Seç...";
            btnSelectPath.UseVisualStyleBackColor = false;
            btnSelectPath.Click += btnSelectPath_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(28, 28, 28);
            ClientSize = new Size(684, 461);
            Controls.Add(btnSelectPath);
            Controls.Add(txtPath);
            Controls.Add(lblPath);
            Controls.Add(txtLog);
            Controls.Add(chkAudioOnly);
            Controls.Add(lblStatus);
            Controls.Add(progressBar);
            Controls.Add(btnDownload);
            Controls.Add(txtUrl);
            Controls.Add(lblUrl);
            MinimumSize = new Size(600, 400);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Youtube Downloader - Bulletproof Edition";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUrl;
        private TextBox txtUrl;
        private Button btnDownload;
        private ProgressBar progressBar;
        private Label lblStatus;
        private CheckBox chkAudioOnly;
        private TextBox txtLog;
        private Label lblPath;
        private TextBox txtPath;
        private Button btnSelectPath;
    }
}
