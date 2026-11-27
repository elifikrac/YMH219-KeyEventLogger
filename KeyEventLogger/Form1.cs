using System;
using System.Drawing;
using System.Windows.Forms;

namespace KeyEventLogger
{
    public partial class Form1 : Form
    {
        private KeyRecorder recorder;

        public Form1()
        {
            InitializeComponent();
            recorder = new KeyRecorder();
            UpdateStatus();
        }

        // Form aktifken basılan tuş (KeyPreview = true olduğu için
        // TextBox'a yazarken de önce form bu olayı alır).
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            AddRecord("KeyDown", e.KeyCode.ToString());
        }

        // Form aktifken bırakılan tuş
        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            AddRecord("KeyUp", e.KeyCode.ToString());
        }

        private void AddRecord(string eventType, string keyName)
        {
            KeyLogEntry entry = recorder.Add(eventType, keyName);
            if (entry == null)
                return; // kayıt kapalı

            lstLog.Items.Add(entry.ToString());
            lstLog.TopIndex = lstLog.Items.Count - 1; // son kayda kaydır
            lblCount.Text = "Toplam kayıt: " + recorder.Count;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            recorder.Start();
            UpdateStatus();
            txtTest.Focus(); // Space/Enter butona değil deneme alanına gitsin
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            recorder.Stop();
            UpdateStatus();
            txtTest.Focus();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            recorder.Clear();
            lstLog.Items.Clear();
            lblCount.Text = "Toplam kayıt: 0";
            txtTest.Text = "";
            txtTest.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (recorder.Count == 0)
            {
                MessageBox.Show("Kaydedilecek kayıt yok.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string fileName = txtFileName.Text.Trim();
            if (fileName == "")
            {
                MessageBox.Show("Lütfen bir dosya adı girin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!fileName.EndsWith(".txt"))
                fileName = fileName + ".txt";

            try
            {
                string path = LogFileWriter.Save(fileName, recorder);
                MessageBox.Show("Kayıtlar dosyaya kaydedildi:\n" + path, "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dosya kaydedilemedi:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Kayıt durumuna göre göstergeyi ve butonları günceller.
        private void UpdateStatus()
        {
            if (recorder.IsRecording)
            {
                lblStatus.Text = "KAYIT AÇIK";
                lblStatus.BackColor = Color.ForestGreen;
                btnStart.Enabled = false;
                btnStop.Enabled = true;
            }
            else
            {
                lblStatus.Text = "KAYIT KAPALI";
                lblStatus.BackColor = Color.Firebrick;
                btnStart.Enabled = true;
                btnStop.Enabled = false;
            }
        }
    }
}