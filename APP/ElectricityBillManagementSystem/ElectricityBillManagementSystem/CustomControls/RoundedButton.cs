using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace ElectricityBillManagementSystem.CustomControls
{
    // custom rounded button with hover effect
    public class RoundedButton : Button
    {
        private int _borderRadius = 20;
        private Color _buttonColor = Color.FromArgb(46, 134, 171);
        private Color _textColor = Color.White;
        private bool _isHovering = false;
        public int BorderRadius { get => _borderRadius; set { _borderRadius = value; Invalidate(); } }
        public Color ButtonColor { get => _buttonColor; set { _buttonColor = value; Invalidate(); } }
        public Color TextColor { get => _textColor; set { _textColor = value; Invalidate(); } }
        public RoundedButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            ForeColor = Color.White;
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Size = new Size(150, 40);
        }
        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent != null ? Parent.BackColor : Color.White);
            Color fillColor = _isHovering
                ? ControlPaint.Light(_buttonColor, 0.2f)
                : _buttonColor;
            using (GraphicsPath path = GetRoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), _borderRadius))
            {
                using (SolidBrush brush = new SolidBrush(fillColor))
                    g.FillPath(brush, path);
            }
            TextRenderer.DrawText(g, Text, Font,
                new Rectangle(0, 0, Width, Height), _textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
        protected override void OnMouseEnter(EventArgs e)
        {
            _isHovering = true;
            Invalidate();
            base.OnMouseEnter(e);
        }
        protected override void OnMouseLeave(EventArgs e)
        {
            _isHovering = false;
            Invalidate();
            base.OnMouseLeave(e);
        }
        private GraphicsPath GetRoundedRect(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
