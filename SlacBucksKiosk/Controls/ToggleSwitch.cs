using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public class ToggleSwitch : CheckBox
    {
        public ToggleSwitch()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.Opaque, false);
            BackColor = Color.Transparent;
            AutoSize = false;
            Size = new Size(70, 32);
            Cursor = Cursors.Hand;
        }

        protected override void OnCheckedChanged(EventArgs e)
        {
            Invalidate();
            base.OnCheckedChanged(e);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (!Theme.PaintParentColor(this, e)) base.OnPaintBackground(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color track = Checked ? Theme.Dark : Theme.TanDeep;
            Color knob = Checked ? Theme.TanDeep : Theme.Dark;
            if (!Enabled)
            {
                track = Theme.Blend(track, Color.Gray, 0.5f);
                knob = Theme.Blend(knob, Color.Gray, 0.5f);
            }
            RectangleF area = new RectangleF(1, 1, Width - 3, Height - 3);
            using (GraphicsPath path = Icons.Round(area, area.Height / 2))
            using (SolidBrush brush = new SolidBrush(track))
            {
                g.FillPath(brush, path);
            }
            float size = Height - 11;
            float x = Checked ? Width - size - 7 : 6;
            using (SolidBrush brush = new SolidBrush(knob))
            {
                g.FillEllipse(brush, x, 5, size, size);
            }
        }
    }
}
