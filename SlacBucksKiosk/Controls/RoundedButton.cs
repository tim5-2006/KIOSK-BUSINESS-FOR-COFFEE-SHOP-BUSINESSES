using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public class RoundedButton : Button
    {
        private int radius = 20;
        private Color fillColor = Color.FromArgb(207, 173, 148);
        private Color selectedFillColor = Color.FromArgb(59, 32, 16);
        private Color selectedForeColor = Color.White;
        private Color borderColor = Color.Transparent;
        private int borderWidth;
        private bool selected;
        private bool hovering;
        private bool pressing;

        public RoundedButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.Opaque, false);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.Transparent;
            UseVisualStyleBackColor = false;
            Cursor = Cursors.Hand;
        }

        [DefaultValue(20)]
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

        public Color SelectedFillColor
        {
            get { return selectedFillColor; }
            set { selectedFillColor = value; Invalidate(); }
        }

        public Color SelectedForeColor
        {
            get { return selectedForeColor; }
            set { selectedForeColor = value; Invalidate(); }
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

        [DefaultValue(false)]
        public bool Selected
        {
            get { return selected; }
            set { selected = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            hovering = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hovering = false;
            pressing = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) pressing = true;
            Invalidate();
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            pressing = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        private static bool IsCentered(ContentAlignment align)
        {
            return align == ContentAlignment.TopCenter || align == ContentAlignment.MiddleCenter || align == ContentAlignment.BottomCenter;
        }

        private static TextFormatFlags AlignFlags(ContentAlignment align)
        {
            TextFormatFlags flags = TextFormatFlags.VerticalCenter;
            if (IsCentered(align)) flags |= TextFormatFlags.HorizontalCenter;
            else if (align == ContentAlignment.TopRight || align == ContentAlignment.MiddleRight || align == ContentAlignment.BottomRight) flags |= TextFormatFlags.Right;
            return flags;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (!Theme.PaintParentColor(this, e)) base.OnPaintBackground(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color fill = selected ? selectedFillColor : fillColor;
            Color fore = selected ? selectedForeColor : ForeColor;
            if (!Enabled)
            {
                fill = Theme.Blend(fill, Color.Gray, 0.45f);
                fore = Theme.Blend(fore, Color.Gray, 0.55f);
            }
            else if (pressing) fill = Theme.Blend(fill, Color.Black, 0.15f);
            else if (hovering) fill = Theme.Blend(fill, Color.White, 0.12f);

            RectangleF area = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath path = Icons.Round(area, radius))
            {
                if (fill.A > 0)
                {
                    using (SolidBrush brush = new SolidBrush(fill)) g.FillPath(brush, path);
                }
                if (borderWidth > 0 && borderColor.A > 0)
                {
                    using (Pen pen = new Pen(borderColor, borderWidth)) g.DrawPath(pen, path);
                }
            }

            Rectangle content = new Rectangle(Padding.Left, Padding.Top, Width - Padding.Horizontal, Height - Padding.Vertical);
            TextFormatFlags textFlags = TextFormatFlags.NoPrefix | TextFormatFlags.WordBreak;

            if (Image != null && TextImageRelation == TextImageRelation.ImageAboveText)
            {
                int textHeight = Text.Length == 0 ? 0 : TextRenderer.MeasureText(Text, Font).Height;
                int total = Image.Height + (textHeight > 0 ? textHeight + 8 : 0);
                int top = content.Top + (content.Height - total) / 2;
                g.DrawImage(Image, content.Left + (content.Width - Image.Width) / 2, top, Image.Width, Image.Height);
                if (textHeight > 0)
                {
                    Rectangle textArea = new Rectangle(content.Left, top + Image.Height + 8, content.Width, textHeight);
                    TextRenderer.DrawText(g, Text, Font, textArea, fore, textFlags | TextFormatFlags.HorizontalCenter);
                }
            }
            else if (Image != null)
            {
                int textWidth = Text.Length == 0 ? 0 : TextRenderer.MeasureText(Text, Font).Width;
                int total = Image.Width + (textWidth > 0 ? 10 + textWidth : 0);
                int left = IsCentered(TextAlign) ? content.Left + Math.Max(0, (content.Width - total) / 2) : content.Left;
                g.DrawImage(Image, left, content.Top + (content.Height - Image.Height) / 2, Image.Width, Image.Height);
                Rectangle textArea = new Rectangle(left + Image.Width + 10, content.Top, content.Right - left - Image.Width - 10, content.Height);
                TextRenderer.DrawText(g, Text, Font, textArea, fore, textFlags | TextFormatFlags.VerticalCenter);
            }
            else
            {
                TextRenderer.DrawText(g, Text, Font, content, fore, textFlags | AlignFlags(TextAlign));
            }
        }
    }
}
