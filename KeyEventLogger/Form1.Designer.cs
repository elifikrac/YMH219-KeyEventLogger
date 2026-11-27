namespace KeyEventLogger
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblStatus = new System.Windows.Forms.Label();
            btnStart = new System.Windows.Forms.Button();
            btnStop = new System.Windows.Forms.Button();
            btnClear = new System.Windows.Forms.Button();
            lblInfo = new System.Windows.Forms.Label();
            lblTest = new System.Windows.Forms.Label();
            txtTest = new System.Windows.Forms.TextBox();
            lstLog = new System.Windows.Forms.ListBox();
            lblCount = new System.Windows.Forms.Label();
            lblFileName = new System.Windows.Forms.Label();
            txtFileName = new System.Windows.Forms.TextBox();
            btnSave = new System.Windows.Forms.Button();
            SuspendLayout();
            //
            // lblStatus
            //
            lblStatus.BackColor = System.Drawing.Color.Firebrick;
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblStatus.ForeColor = System.Drawing.Color.White;
            lblStatus.Location = new System.Drawing.Point(12, 12);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(616, 30);
            lblStatus.Text = "KAYIT KAPALI";
            lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnStart
            //
            btnStart.Location = new System.Drawing.Point(12, 52);
            btnStart.Name = "btnStart";
            btnStart.Size = new System.Drawing.Size(100, 32);
            btnStart.TabIndex = 0;
            btnStart.Text = "Başlat";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += new System.EventHandler(btnStart_Click);
            //
            // btnStop
            //
            btnStop.Location = new System.Drawing.Point(118, 52);
            btnStop.Name = "btnStop";
            btnStop.Size = new System.Drawing.Size(100, 32);
            btnStop.TabIndex = 1;
            btnStop.Text = "Durdur";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += new System.EventHandler(btnStop_Click);
            //
            // btnClear
            //
            btnClear.Location = new System.Drawing.Point(224, 52);
            btnClear.Name = "btnClear";
            btnClear.Size = new System.Drawing.Size(100, 32);
            btnClear.TabIndex = 2;
            btnClear.Text = "Temizle";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += new System.EventHandler(btnClear_Click);
            //
            // lblInfo
            //
            lblInfo.AutoSize = true;
            lblInfo.ForeColor = System.Drawing.Color.DimGray;
            lblInfo.Location = new System.Drawing.Point(12, 92);
            lblInfo.Name = "lblInfo";
            lblInfo.Text = "Not: Tuşlar yalnızca bu pencere aktifken kaydedilir.";
            //
            // lblTest
            //
            lblTest.AutoSize = true;
            lblTest.Location = new System.Drawing.Point(12, 116);
            lblTest.Name = "lblTest";
            lblTest.Text = "Deneme alanı (buraya yazabilirsiniz):";
            //
            // txtTest
            //
            txtTest.Location = new System.Drawing.Point(12, 136);
            txtTest.Name = "txtTest";
            txtTest.Size = new System.Drawing.Size(616, 23);
            txtTest.TabIndex = 3;
            //
            // lstLog
            //
            lstLog.Font = new System.Drawing.Font("Consolas", 10F);
            lstLog.FormattingEnabled = true;
            lstLog.IntegralHeight = false;
            lstLog.Location = new System.Drawing.Point(12, 170);
            lstLog.Name = "lstLog";
            lstLog.Size = new System.Drawing.Size(616, 250);
            lstLog.TabIndex = 4;
            lstLog.TabStop = false;
            //
            // lblCount
            //
            lblCount.AutoSize = true;
            lblCount.Location = new System.Drawing.Point(12, 428);
            lblCount.Name = "lblCount";
            lblCount.Text = "Toplam kayıt: 0";
            //
            // lblFileName
            //
            lblFileName.AutoSize = true;
            lblFileName.Location = new System.Drawing.Point(12, 460);
            lblFileName.Name = "lblFileName";
            lblFileName.Text = "Dosya adı:";
            //
            // txtFileName
            //
            txtFileName.Location = new System.Drawing.Point(84, 456);
            txtFileName.Name = "txtFileName";
            txtFileName.Size = new System.Drawing.Size(250, 23);
            txtFileName.TabIndex = 5;
            txtFileName.Text = "tus_kayitlari.txt";
            //
            // btnSave
            //
            btnSave.Location = new System.Drawing.Point(344, 452);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(150, 32);
            btnSave.TabIndex = 6;
            btnSave.Text = ".txt Olarak Kaydet";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += new System.EventHandler(btnSave_Click);
            //
            // Form1
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(640, 496);
            Controls.Add(lblStatus);
            Controls.Add(btnStart);
            Controls.Add(btnStop);
            Controls.Add(btnClear);
            Controls.Add(lblInfo);
            Controls.Add(lblTest);
            Controls.Add(txtTest);
            Controls.Add(lstLog);
            Controls.Add(lblCount);
            Controls.Add(lblFileName);
            Controls.Add(txtFileName);
            Controls.Add(btnSave);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "YMH219 - Key Event Logger (Eğitsel)";
            KeyDown += new System.Windows.Forms.KeyEventHandler(Form1_KeyDown);
            KeyUp += new System.Windows.Forms.KeyEventHandler(Form1_KeyUp);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblTest;
        private System.Windows.Forms.TextBox txtTest;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label lblFileName;
        private System.Windows.Forms.TextBox txtFileName;
        private System.Windows.Forms.Button btnSave;
    }
}