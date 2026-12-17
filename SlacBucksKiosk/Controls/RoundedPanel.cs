using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public class RoundedPanel : Panel
    {
        private int radius = 24;
        private Color fillColor = Color.FromArgb(207, 173, 148);
        private Color borderColor = Color.Transparent;
        private int borderWidth;

        public RoundedPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        [DefaultValue(24)]
        public int Radius
        {
            get { return radius; }
            set { radius = value; Invalidate(); }
        }

        public Color FillColor
        {
            get { return fillColor; }
            set { fillColor = value; Invalidate(); }
        }

        public Color BorderColor
        {
            get { return borderColor; }
            set { borderColor = value; Invalidate(); }
        }

        [DefaultValue(0)]
        public int BorderWidth
        {
            get { return borderWidth; }
            set { borderWidth = value; Invalidate(); }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (!Theme.PaintParentColor(this, e)) base.OnPaintBackground(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            float inset = borderWidth / 2f;
            RectangleF area = new RectangleF(inset, inset, Width - 1 - borderWidth, Height - 1 - borderWidth);
            using (GraphicsPath path = Icons.Round(area, radius))
            {
                using (SolidBrush brush = new SolidBrush(fillColor)) e.Graphics.FillPath(brush, path);
                if (borderWidth > 0 && borderColor.A > 0)
                {
                    using (Pen pen = new Pen(borderColor, borderWidth)) e.Graphics.DrawPath(pen, path);
                }
            }
        }
    }
}
