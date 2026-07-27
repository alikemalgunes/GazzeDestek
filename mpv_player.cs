using System;
using System.IO;
using System.Net;
using System.IO.Compression;
using System.Diagnostics;
using System.Windows.Forms;
using System.Drawing;

namespace MPVLauncher
{
    public class Program : Form
    {
        private TextBox txtUrl;
        private Button btnPlay;
        private Label lblStatus;
        
        private static string installDir = @"C:\mpv";
        private static string ytDlpPath = Path.Combine(installDir, "yt-dlp.exe");
        private static string mpvPath = Path.Combine(installDir, "mpv.exe");

        public Program()
        {
            this.Text = "MPV Quick Player";
            this.Size = new Size(450, 180);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lbl = new Label() { Text = "YouTube URL:", Location = new Point(15, 15), AutoSize = true };
            txtUrl = new TextBox() { Location = new Point(15, 35), Width = 400, Text = "https://www.youtube.com/@saeedgaza/videos" };
            txtUrl.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) StartPlayback(); };

            btnPlay = new Button() { Text = "Oynat (Enter)", Location = new Point(150, 70), Width = 130, Height = 30, BackColor = Color.SeaGreen, ForeColor = Color.White };
            btnPlay.Click += (s, e) => StartPlayback();

            lblStatus = new Label() { Text = "Hazır.", Location = new Point(15, 110), AutoSize = true, ForeColor = Color.Gray };

            this.Controls.Add(lbl);
            this.Controls.Add(txtUrl);
            this.Controls.Add(btnPlay);
            this.Controls.Add(lblStatus);
        }

        private async void StartPlayback()
        {
            string url = txtUrl.Text.Trim();
            if (string.IsNullOrEmpty(url)) return;

            btnPlay.Enabled = false;
            lblStatus.Text = "Bileşenler kontrol ediliyor...";

            await System.Threading.Tasks.Task.Run(() => EnsureComponents());

            if (File.Exists(mpvPath))
            {
                lblStatus.Text = "Video başlatılıyor...";
                // C# 5 Uyumlu çalıştırma parametresi
                Process.Start(mpvPath, "\"" + url + "\"");
                lblStatus.Text = "Oynatılıyor!";
            }
            else
            {
                lblStatus.Text = "Hata: MPV kurulamadı.";
            }
            btnPlay.Enabled = true;
        }

        private void EnsureComponents()
        {
            if (!Directory.Exists(installDir)) Directory.CreateDirectory(installDir);

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            using (WebClient client = new WebClient())
            {
                if (!File.Exists(ytDlpPath))
                {
                    Invoke((MethodInvoker)(() => lblStatus.Text = "yt-dlp indiriliyor..."));
                    client.DownloadFile("https://github.com/yt-dlp/yt-dlp/releases/latest/download/yt-dlp.exe", ytDlpPath);
                }

                if (!File.Exists(mpvPath))
                {
                    Invoke((MethodInvoker)(() => lblStatus.Text = "MPV indiriliyor..."));
                    string zipPath = Path.Combine(installDir, "mpv.zip");
                    client.DownloadFile("https://sourceforge.net/projects/mpv-player-windows/files/release/mpv-x86_64-latest.zip/download", zipPath);
                    
                    Invoke((MethodInvoker)(() => lblStatus.Text = "Arşiv çıkarılıyor..."));
                    ZipFile.ExtractToDirectory(zipPath, installDir);
                    if (File.Exists(zipPath)) File.Delete(zipPath);
                }
            }
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new Program());
        }
    }
}