using System;
using System.Drawing;
using System.Windows.Forms;
namespace ElectricityBillManagementSystem.Forms
{
    // splash screen shown on startup
    public class SplashScreenForm : Form
    {
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblLoading;
        private Label lblVersion;
        private Label lblDeveloper;
        private ProgressBar progressBar;
        private Timer tmrSplash;
        private int _progress = 0;
        public SplashScreenForm()
        {
            InitializeUI();
        }
        private void InitializeUI()
        {
            this.Text = "Loading...";
            this.Size = new Size(600, 400);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(27, 42, 74);
            Label lblIcon = new Label
            {
                Text = "⚡",
                Font = new Font("Segoe UI", 40f),
                ForeColor = Color.FromArgb(246, 174, 45),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            lblIcon.Location = new Point((600 - 70) / 2, 50);
            lblTitle = new Label
            {
                Text = "Electricity Bill Management",
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                BackColor = Color.Transparent
            };
            lblTitle.Location = new Point((600 - 380) / 2, 130);
            lblSubtitle = new Label
            {
                Text = "& Prediction System",
                Font = new Font("Segoe UI", 13f),
                ForeColor = Color.FromArgb(246, 174, 45),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            lblSubtitle.Location = new Point((600 - 195) / 2, 170);
            lblLoading = new Label
            {
                Text = "Loading application...",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(180, 180, 180),
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point((600 - 130) / 2, 280)
            };
            progressBar = new ProgressBar
            {
                Size = new Size(350, 6),
                Location = new Point((600 - 350) / 2, 310),
                Style = ProgressBarStyle.Continuous,
                Minimum = 0,
                Maximum = 100
            };
            lblVersion = new Label
            {
                Text = "Version 1.0.0",
                Font = new Font("Segoe UI", 8f),
                ForeColor = Color.FromArgb(127, 140, 141),
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point((600 - 80) / 2, 335)
            };
            lblDeveloper = new Label
            {
                Text = "BS Computer Science - 2nd Semester | UET Lahore",
                Font = new Font("Segoe UI", 8f),
                ForeColor = Color.FromArgb(100, 100, 120),
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point((600 - 310) / 2, 365)
            };
            this.Controls.AddRange(new Control[] {
                lblIcon, lblTitle, lblSubtitle, lblLoading,
                progressBar, lblVersion, lblDeveloper
            });
            tmrSplash = new Timer { Interval = 40 };
            tmrSplash.Tick += TmrSplash_Tick;
            tmrSplash.Start();
        }
        private void TmrSplash_Tick(object sender, EventArgs e)
        {
            _progress += 2;
            progressBar.Value = Math.Min(_progress, 100);
            if (_progress >= 100)
            {
                tmrSplash.Stop();
                this.Hide();
                LoginForm login = new LoginForm();
                login.FormClosed += (s, args) => this.Close();
                login.Show();
            }
        }
    }
}
