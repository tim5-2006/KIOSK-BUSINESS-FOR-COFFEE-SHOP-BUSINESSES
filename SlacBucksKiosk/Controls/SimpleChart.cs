using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public enum ChartKind
    {
        Line,
        Bar
    }

    public class SimpleChart : Control
    {
        private string[] labels = new string[0];
        private double[] values = new double[0];
        private ChartKind kind = ChartKind.Line;
        private string title = "";
        private Color seriesColor = Color.FromArgb(156, 74, 40);
        private string valueFormat = "#,##0";

        public SimpleChart()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.FromArgb(242, 224, 212);
        }

        [DefaultValue(ChartKind.Line)]
        public ChartKind Kind
        {
            get { return kind; }
            set { kind = value; Invalidate(); }
        }

        [DefaultValue("")]
        public string Title
        {
            get { return title; }
            set { title = value ?? ""; Invalidate(); }
        }

        public Color SeriesColor
        {
            get { return seriesColor; }
            set { seriesColor = value; Invalidate(); }
        }

        [DefaultValue("#,##0")]
        public string ValueFormat
        {
            get { return valueFormat; }
            set { valueFormat = value; Invalidate(); }
        }

        public void SetData(string[] newLabels, double[] newValues)
        {
            labels = newLabels ?? new string[0];
            values = newValues ?? new double[0];
            Invalidate();
        }

        private static double NiceStep(double raw)
        {
            if (raw <= 0) return 1;
            double magnitude = Math.Pow(10, Math.Floor(Math.Log10(raw)));
            double n = raw / magnitude;
            double nice = n <= 1 ? 1 : n <= 2 ? 2 : n <= 2.5 ? 2.5 : n <= 5 ? 5 : 10;
            return nice * magnitude;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color ink = Color.FromArgb(38, 22, 12);

            int top = 14;
            if (title.Length > 0)
            {
                using (Font titleFont = new Font("Segoe UI Semibold", 15F))
                {
                    TextRenderer.DrawText(g, title, titleFont, new Point(14, 8), ink);
                }
                top = 50;
            }

            Rectangle plot = new Rectangle(70, top + 12, Width - 70 - 26, Height - top - 12 - 34);
            if (plot.Width < 30 || plot.Height < 30) return;

            double max = 0;
            foreach (double v in values) if (v > max) max = v;
            double step = NiceStep(max / 4);
            double topValue = step * 4;
            while (topValue < max) topValue += step;
            int gridLines = (int)Math.Round(topValue / step);

            using (Font font = new Font("Segoe UI", 9F))
            using (Pen grid = new Pen(Color.FromArgb(60, 59, 32, 16)))
            {
                for (int i = 0; i <= gridLines; i++)
                {
                    float y = plot.Bottom - (float)(i * step / topValue * plot.Height);
                    g.DrawLine(grid, plot.Left, y, plot.Right, y);
                    TextRenderer.DrawText(g, (i * step).ToString(valueFormat), font,
                        new Rectangle(0, (int)y - 9, plot.Left - 8, 18), ink, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                }

                if (values.Length == 0)
                {
                    TextRenderer.DrawText(g, "No data for this period", font, plot, ink,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    return;
                }

                float slot = plot.Width / (float)values.Length;
                PointF[] points = new PointF[values.Length];
                for (int i = 0; i < values.Length; i++)
                {
                    float x = plot.Left + slot * i + slot / 2;
                    float y = plot.Bottom - (float)(values[i] / topValue * plot.Height);
                    points[i] = new PointF(x, y);
                    string label = i < labels.Length ? labels[i] : "";
                    TextRenderer.DrawText(g, label, font, new Rectangle((int)(x - slot / 2), plot.Bottom + 6, (int)slot, 20), ink,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis);
                }

                bool showValues = values.Length <= 16;
                if (kind == ChartKind.Bar)
                {
                    float barWidth = Math.Max(4, slot * 0.55f);
                    using (SolidBrush bar = new SolidBrush(seriesColor))
                    {
                        foreach (PointF p in points)
                        {
                            g.FillRectangle(bar, p.X - barWidth / 2, p.Y, barWidth, plot.Bottom - p.Y);
                        }
                    }
                }
                else
                {
                    using (GraphicsPath area = new GraphicsPath())
                    {
                        if (points.Length > 1) area.AddCurve(points, 0.4f);
                        else area.AddLine(points[0], points[0]);
                        area.AddLine(points[points.Length - 1], new PointF(points[points.Length - 1].X, plot.Bottom));
                        area.AddLine(new PointF(points[0].X, plot.Bottom), points[0]);
                        area.CloseFigure();
                        using (LinearGradientBrush fill = new LinearGradientBrush(plot,
                            Color.FromArgb(170, seriesColor), Color.FromArgb(25, seriesColor), 90f))
                        {
                            g.FillPath(fill, area);
                        }
                    }
                    if (points.Length > 1)
                    {
                        using (Pen line = new Pen(seriesColor, 3f)) g.DrawCurve(line, points, 0.4f);
                    }
                    using (SolidBrush dot = new SolidBrush(Theme.Dark))
                    {
                        foreach (PointF p in points) g.FillEllipse(dot, p.X - 5, p.Y - 5, 10, 10);
                    }
                }

                if (showValues)
                {
                    for (int i = 0; i < points.Length; i++)
                    {
                        if (values[i] <= 0) continue;
                        TextRenderer.DrawText(g, values[i].ToString(valueFormat), font,
                            new Rectangle((int)(points[i].X - slot / 2), (int)points[i].Y - 24, (int)slot, 18), ink,
                            TextFormatFlags.HorizontalCenter);
                    }
                }
            }
        }
    }
}
