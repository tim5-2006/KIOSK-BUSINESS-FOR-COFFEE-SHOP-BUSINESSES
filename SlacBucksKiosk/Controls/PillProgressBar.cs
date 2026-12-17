using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public class PillProgressBar : ProgressBar
    {
        public PillProgressBar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            RoundedPanel holder = Parent as RoundedPanel;
            Color background = holder != null ? holder.FillColor : (Parent != null ? Parent.BackColor : SystemColors.Control);
            using (SolidBrush brush = new SolidBrush(background)) g.FillRectangle(brush, ClientRectangle);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF track = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath path = Icons.Round(track, track.Height / 2))
            using (SolidBrush brush = new SolidBrush(Theme.Cream))
            {
                g.FillPath(brush, path);
            }

            float range = Maximum - Minimum;
            float portion = range <= 0 ? 0 : (Value - Minimum) / range;
            float width = track.Width * portion;
            if (width >= track.Height)
            {
                using (GraphicsPath path = Icons.Round(new RectangleF(track.X, track.Y, width, track.Height), track.Height / 2))
                using (SolidBrush brush = new SolidBrush(Theme.Dark))
                {
                    g.FillPath(brush, path);
                }
            }
        }
    }
}
