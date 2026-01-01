using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SinemaBiletOtomasyonu.Forms
{
    public class WelcomeForm : Form
    {
        private Timer timer;
        private PictureBox pictureBox;

        public WelcomeForm()
        {
            // Form ayarları
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(800, 450);
            this.BackColor = Color.Black;

            pictureBox = new PictureBox();
            pictureBox.Dock = DockStyle.Fill;
            pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;

            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string fileName = "WhatsApp-Video-2025-12-27-at-19.44.29.gif";
            string gifPath = Path.Combine(desktopPath, fileName);

            try
            {
                if (File.Exists(gifPath))
                {
                    // HATA ÇÖZÜMÜ: Stream'i 'using' ile hemen kapatmıyoruz. 
                    // Image.FromFile dosyayı kilitler ama en kararlı yöntemdir.
                    // Eğer dosya kilitlenmesin diyorsanız MemoryStream kullanmalısınız.
                    pictureBox.Image = Image.FromFile(gifPath);
                }
                else
                {
                    this.BackColor = Color.DarkSlateGray;
                    // Alternatif olarak buraya bir Label ekleyip "Yükleniyor..." yazdırabilirsiniz.
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("GIF yükleme hatası: " + ex.Message);
            }

            this.Controls.Add(pictureBox);

            timer = new Timer();
            timer.Interval = 3000;
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                this.DialogResult = DialogResult.OK; // Ana formu tetiklemek için önemli
                this.Close();
            };
            timer.Start();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            // Kaynakları temizle
            if (pictureBox.Image != null)
            {
                pictureBox.Image.Dispose();
            }
            if (timer != null)
            {
                timer.Stop();
                timer.Dispose();
            }
        }
    }
}