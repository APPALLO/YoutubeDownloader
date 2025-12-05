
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
            pnlTop = new Panel();
            pnlSettings = new Panel();
            pnlLog = new Panel();
            lblLogTitle = new Label();
            pnlTop.SuspendLayout();
            pnlSettings.SuspendLayout();
            pnlLog.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop (URL ve İndir Butonu)
            // 
            pnlTop.BackColor = Color.FromArgb(37, 37, 38);
            pnlTop.Controls.Add(lblUrl);
            pnlTop.Controls.Add(txtUrl);
            pnlTop.Controls.Add(btnDownload);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(800, 80);
            pnlTop.TabIndex = 10;
            pnlTop.Padding = new Padding(20);
            // 
            // lblUrl
            // 
            lblUrl.AutoSize = true;
            lblUrl.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblUrl.ForeColor = Color.FromArgb(241, 241, 241);
            lblUrl.Location = new Point(20, 30);
            lblUrl.Name = "lblUrl";
            lblUrl.Size = new Size(85, 19);
            lblUrl.TabIndex = 0;
            lblUrl.Text = "Video URL:";
            // 
            // txtUrl
            // 
            txtUrl.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtUrl.BackColor = Color.FromArgb(60, 60, 60);
            txtUrl.BorderStyle = BorderStyle.None;
            txtUrl.Font = new Font("Segoe UI", 12F);
            txtUrl.ForeColor = Color.White;
            txtUrl.Location = new Point(110, 28);
            txtUrl.Name = "txtUrl";
            txtUrl.Size = new Size(530, 22);
            txtUrl.TabIndex = 1;
            // 
            // btnDownload
            // 
            btnDownload.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDownload.BackColor = Color.FromArgb(0, 122, 204);
            btnDownload.Cursor = Cursors.Hand;
            btnDownload.FlatAppearance.BorderSize = 0;
            btnDownload.FlatStyle = FlatStyle.Flat;
            btnDownload.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDownload.ForeColor = Color.White;
            btnDownload.Location = new Point(660, 20);
            btnDownload.Name = "btnDownload";
            btnDownload.Size = new Size(120, 40);
            btnDownload.TabIndex = 2;
            btnDownload.Text = "İNDİR";
            btnDownload.UseVisualStyleBackColor = false;
            btnDownload.Click += btnDownload_Click;
            // 
            // pnlSettings (Ayarlar ve Durum)
            // 
            pnlSettings.BackColor = Color.FromArgb(30, 30, 30);
            pnlSettings.Controls.Add(lblPath);
            pnlSettings.Controls.Add(txtPath);
            pnlSettings.Controls.Add(btnSelectPath);
            pnlSettings.Controls.Add(chkAudioOnly);
            pnlSettings.Controls.Add(progressBar);
            pnlSettings.Controls.Add(lblStatus);
            pnlSettings.Dock = DockStyle.Top;
            pnlSettings.Location = new Point(0, 80);
            pnlSettings.Name = "pnlSettings";
            pnlSettings.Size = new Size(800, 140);
            pnlSettings.TabIndex = 11;
            pnlSettings.Padding = new Padding(20);
            // 
            // lblPath
            // 
            lblPath.AutoSize = true;
            lblPath.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblPath.ForeColor = Color.Silver;
            lblPath.Location = new Point(20, 20);
            lblPath.Name = "lblPath";
            lblPath.Size = new Size(60, 15);
            lblPath.TabIndex = 7;
            lblPath.Text = "Kayıt Yeri:";
            // 
            // txtPath
            // 
            txtPath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPath.BackColor = Color.FromArgb(45, 45, 48);
            txtPath.BorderStyle = BorderStyle.FixedSingle;
            txtPath.Font = new Font("Segoe UI", 9F);
            txtPath.ForeColor = Color.Silver;
            txtPath.Location = new Point(110, 17);
            txtPath.Name = "txtPath";
            txtPath.ReadOnly = true;
            txtPath.Size = new Size(530, 23);
            txtPath.TabIndex = 8;
            // 
            // btnSelectPath
            // 
            btnSelectPath.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSelectPath.BackColor = Color.FromArgb(62, 62, 66);
            btnSelectPath.FlatAppearance.BorderSize = 0;
            btnSelectPath.FlatStyle = FlatStyle.Flat;
            btnSelectPath.Font = new Font("Segoe UI", 9F);
            btnSelectPath.ForeColor = Color.White;
            btnSelectPath.Location = new Point(660, 17);
            btnSelectPath.Name = "btnSelectPath";
            btnSelectPath.Size = new Size(120, 23);
            btnSelectPath.TabIndex = 9;
            btnSelectPath.Text = "Gözat...";
            btnSelectPath.UseVisualStyleBackColor = false;
            btnSelectPath.Click += btnSelectPath_Click;
            // 
            // chkAudioOnly
            // 
            chkAudioOnly.AutoSize = true;
            chkAudioOnly.Checked = true;
            chkAudioOnly.CheckState = CheckState.Checked;
            chkAudioOnly.Font = new Font("Segoe UI", 10F);
            chkAudioOnly.ForeColor = Color.White;
            chkAudioOnly.Location = new Point(110, 50);
            chkAudioOnly.Name = "chkAudioOnly";
            chkAudioOnly.Size = new Size(163, 23);
            chkAudioOnly.TabIndex = 5;
            chkAudioOnly.Text = "Sadece Ses İndir (MP3)";
            chkAudioOnly.UseVisualStyleBackColor = true;
            // 
            // progressBar
            // 
            progressBar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            progressBar.Location = new Point(20, 90);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(760, 10);
            progressBar.TabIndex = 3;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F);
            lblStatus.ForeColor = Color.FromArgb(0, 122, 204);
            lblStatus.Location = new Point(20, 110);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(37, 15);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Hazır.";
            // 
            // pnlLog (Log Alanı)
            // 
            pnlLog.BackColor = Color.FromArgb(28, 28, 28);
            pnlLog.Controls.Add(txtLog);
            pnlLog.Controls.Add(lblLogTitle);
            pnlLog.Dock = DockStyle.Fill;
            pnlLog.Location = new Point(0, 220);
            pnlLog.Name = "pnlLog";
            pnlLog.Padding = new Padding(20, 5, 20, 20);
            pnlLog.Size = new Size(800, 280);
            pnlLog.TabIndex = 12;
            // 
            // lblLogTitle
            // 
            lblLogTitle.AutoSize = true;
            lblLogTitle.Dock = DockStyle.Top;
            lblLogTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLogTitle.ForeColor = Color.Gray;
            lblLogTitle.Location = new Point(20, 5);
            lblLogTitle.Name = "lblLogTitle";
            lblLogTitle.Padding = new Padding(0, 0, 0, 5);
            lblLogTitle.Size = new Size(89, 20);
            lblLogTitle.TabIndex = 0;
            lblLogTitle.Text = "İŞLEM KAYDI >";
            // 
            // txtLog
            // 
            txtLog.BackColor = Color.FromArgb(14, 14, 14);
            txtLog.BorderStyle = BorderStyle.None;
            txtLog.Dock = DockStyle.Fill;
            txtLog.Font = new Font("Consolas", 10F);
            txtLog.ForeColor = Color.FromArgb(0, 255, 0);
            txtLog.Location = new Point(20, 25);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(760, 235);
            txtLog.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(28, 28, 28);
            ClientSize = new Size(800, 500);
            Controls.Add(pnlLog);
            Controls.Add(pnlSettings);
            Controls.Add(pnlTop);
            MinimumSize = new Size(600, 400);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Youtube Downloader - Pro Edition";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlSettings.ResumeLayout(false);
            pnlSettings.PerformLayout();
            pnlLog.ResumeLayout(false);
            pnlLog.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private Panel pnlSettings;
        private Panel pnlLog;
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
        private Label lblLogTitle;
    }
}
