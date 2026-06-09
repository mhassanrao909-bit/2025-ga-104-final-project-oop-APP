using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace ElectricityBillManagementSystem.CustomControls
{
    // custom dashboard card control
    public class DashboardCard : UserControl
    {
        private string _title = "Title";
        private string _value = "0";
        private string _subtitle = "";
        private Color _accentColor = Color.FromArgb(46, 134, 171);
        private Label lblTitle;
        private Label lblValue;
        private Label lblSubtitle;
        public string Title { get => _title; set { _title = value; if (lblTitle != null) lblTitle.Text = value; } }
        public string Value { get => _value; set { _value = value; if (lblValue != null) lblValue.Text = value; } }
        public string Subtitle { get => _subtitle; set { _subtitle = value; if (lblSubtitle != null) lblSubtitle.Text = value; } }
        public Color AccentColor { get => _accentColor; set { _accentColor = value; Invalidate(); } }
        public DashboardCard()
        {
            this.Size = new Size(200, 110);
            this.BackColor = Color.White;
            this.Margin = new Padding(10);
            this.Cursor = Cursors.Hand;
            this.DoubleBuffered = true;
            lblTitle = new Label
            {
                Text = _title,
                Font = new Font("Segoe UI", 9f, FontStyle.Regular),
                ForeColor = Color.FromArgb(127, 140, 141),
                Location = new Point(15, 20),
                AutoSize = true
            };
            lblValue = new Label
            {
                Text = _value,
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(15, 42),
                AutoSize = true
            };
            lblSubtitle = new Label
            {
                Text = _subtitle,
                Font = new Font("Segoe UI", 8f, FontStyle.Regular),
                ForeColor = Color.FromArgb(127, 140, 141),
                Location = new Point(15, 82),
                AutoSize = true
            };
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblValue);
            this.Controls.Add(lblSubtitle);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = GetRoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 8))
            {
                using (SolidBrush brush = new SolidBrush(Color.White))
                    g.FillPath(brush, path);
                using (Pen pen = new Pen(Color.FromArgb(230, 230, 230), 1))
                    g.DrawPath(pen, path);
            }
            using (SolidBrush brush = new SolidBrush(_accentColor))
            {
                g.FillRectangle(brush, new Rectangle(0, 0, Width, 4));
            }
            using (Pen pen = new Pen(Color.FromArgb(20, 0, 0, 0), 1))
            {
                g.DrawLine(pen, 5, Height - 1, Width - 5, Height - 1);
            }
        }
        private GraphicsPath GetRoundedRect(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
