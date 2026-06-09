using System;
using System.Drawing;
using System.Windows.Forms;
using ElectricityBillManagementSystem.CustomControls;
namespace ElectricityBillManagementSystem.Forms
{
    public class AboutForm : Form
    {
        public AboutForm()
        {
            this.Text = "About"; this.Size = new Size(450, 500);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White; this.MaximizeBox = false;
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 140, BackColor = Color.FromArgb(27, 42, 74) };
            pnlTop.Controls.Add(new Label { Text = "⚡", Font = new Font("Segoe UI", 36f), ForeColor = Color.FromArgb(246, 174, 45), Location = new Point(185, 10), AutoSize = true, BackColor = Color.Transparent });
            pnlTop.Controls.Add(new Label { Text = "Electricity Bill Management", Font = new Font("Segoe UI", 14f, FontStyle.Bold), ForeColor = Color.White, Location = new Point(80, 70), AutoSize = true, BackColor = Color.Transparent });
            pnlTop.Controls.Add(new Label { Text = "& Prediction System", Font = new Font("Segoe UI", 10f), ForeColor = Color.FromArgb(246, 174, 45), Location = new Point(140, 100), AutoSize = true, BackColor = Color.Transparent });
            Label lblVer = new Label { Text = "Version 1.0.0", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), Location = new Point(170, 150), AutoSize = true };
            Label lblDesc = new Label { Text = "A comprehensive electricity bill management system\nwith budget tracking, consumption analysis,\nbill prediction, and PDF report generation.", Font = new Font("Segoe UI", 9f), ForeColor = Color.FromArgb(100, 100, 100), Location = new Point(50, 180), Size = new Size(350, 60), TextAlign = ContentAlignment.MiddleCenter };
            GroupBox grpDev = new GroupBox { Text = "Developer Information", Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), Location = new Point(20, 250), Size = new Size(400, 80), BackColor = Color.White };
            grpDev.Controls.Add(new Label { Text = "BS Gaming and animation - 2nd Semester", Font = new Font("Segoe UI", 9f), AutoSize = true, Location = new Point(15, 25) });
            grpDev.Controls.Add(new Label { Text = "University of Engineering & Technology, Lahore", Font = new Font("Segoe UI", 9f), AutoSize = true, Location = new Point(15, 48) });
            GroupBox grpTech = new GroupBox { Text = "Technologies Used", Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), Location = new Point(20, 340), Size = new Size(400, 70), BackColor = Color.White };
            grpTech.Controls.Add(new Label { Text = "C# .NET Framework 4.8  |  MySQL 8.0  |  Windows Forms  |  iTextSharp", Font = new Font("Segoe UI", 8.5f), ForeColor = Color.FromArgb(80, 80, 80), Location = new Point(15, 28), AutoSize = true });
            var btnOK = new RoundedButton { Text = "OK", Location = new Point(170, 420), Size = new Size(100, 35), ButtonColor = Color.FromArgb(46, 134, 171), Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            btnOK.Click += (s, e) => this.Close();
            this.Controls.AddRange(new Control[] { pnlTop, lblVer, lblDesc, grpDev, grpTech, btnOK });
        }
    }
}
