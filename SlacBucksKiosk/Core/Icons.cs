using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;

namespace SlacBucksKiosk
{
    public static class Icons
    {
        private static readonly Dictionary<string, Image> productCache = new Dictionary<string, Image>();

        public static GraphicsPath Round(RectangleF r, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            if (d <= 1)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static Graphics Prep(Bitmap bmp)
        {
            Graphics g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            return g;
        }

        private static Pen RoundPen(Color color, float width)
        {
            Pen pen = new Pen(color, width);
            pen.StartCap = LineCap.Round;
            pen.EndCap = LineCap.Round;
            pen.LineJoin = LineJoin.Round;
            return pen;
        }

        public static Bitmap Backdrop(int w, int h)
        {
            Bitmap bmp = new Bitmap(Math.Max(1, w), Math.Max(1, h));
            using (Graphics g = Prep(bmp))
            {
                using (LinearGradientBrush bg = new LinearGradientBrush(new Rectangle(0, 0, bmp.Width, bmp.Height),
                    Color.FromArgb(86, 56, 38), Color.FromArgb(34, 20, 12), 90f))
                {
                    g.FillRectangle(bg, 0, 0, bmp.Width, bmp.Height);
                }
                Random rnd = new Random(11);
                for (int i = 0; i < 40; i++)
                {
                    int r = rnd.Next(18, 75);
                    int x = rnd.Next(bmp.Width);
                    int y = rnd.Next((int)(bmp.Height * 0.8));
                    using (GraphicsPath glow = new GraphicsPath())
                    {
                        glow.AddEllipse(x - r, y - r, r * 2, r * 2);
                        using (PathGradientBrush pb = new PathGradientBrush(glow))
                        {
                            pb.CenterColor = Color.FromArgb(rnd.Next(35, 95), 255, 210, 150);
                            pb.SurroundColors = new[] { Color.FromArgb(0, 255, 210, 150) };
                            g.FillPath(pb, glow);
                        }
                    }
                }
                int tableTop = (int)(bmp.Height * 0.9);
                using (LinearGradientBrush table = new LinearGradientBrush(new Rectangle(0, tableTop, bmp.Width, bmp.Height - tableTop + 1),
                    Color.FromArgb(214, 206, 196), Color.FromArgb(168, 158, 148), 90f))
                {
                    g.FillRectangle(table, 0, tableTop, bmp.Width, bmp.Height - tableTop);
                }
            }
            return bmp;
        }

        public static Bitmap Logo(int size, Color cup, Color coffee)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Prep(bmp))
            using (SolidBrush cupBrush = new SolidBrush(cup))
            using (SolidBrush coffeeBrush = new SolidBrush(coffee))
            using (Pen handle = new Pen(cup, 7f))
            using (Pen steam = RoundPen(cup, 4f))
            {
                g.ScaleTransform(size / 100f, size / 100f);
                g.FillEllipse(cupBrush, 10, 80, 80, 14);
                g.DrawArc(handle, 64, 44, 24, 24, -90, 180);
                using (GraphicsPath body = new GraphicsPath())
                {
                    body.AddArc(18, 4, 60, 80, 0, 180);
                    body.CloseFigure();
                    g.FillPath(cupBrush, body);
                }
                g.FillEllipse(cupBrush, 18, 37, 60, 14);
                g.FillEllipse(coffeeBrush, 22, 39, 52, 10);
                g.FillPolygon(coffeeBrush, new[]
                {
                    new PointF(48, 55), new PointF(57, 58.5f), new PointF(57, 65), new PointF(48, 74), new PointF(39, 65), new PointF(39, 58.5f)
                });
                g.DrawBezier(steam, 40, 30, 35, 24, 45, 20, 40, 13);
                g.DrawBezier(steam, 50, 28, 45, 22, 55, 17, 50, 8);
                g.DrawBezier(steam, 60, 30, 55, 24, 65, 20, 60, 13);
            }
            return bmp;
        }

        public static Bitmap BigCup(int w, int h)
        {
            Bitmap bmp = new Bitmap(w, h);
            int s = Math.Min(w, h);
            using (Graphics g = Prep(bmp))
            {
                g.TranslateTransform((w - s) / 2f, (h - s) / 2f);
                g.ScaleTransform(s / 100f, s / 100f);
                Color white = Color.FromArgb(250, 247, 242);
                using (SolidBrush shadow = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
                    g.FillEllipse(shadow, 6, 76, 90, 18);
                using (SolidBrush saucer = new SolidBrush(Color.FromArgb(244, 238, 230)))
                    g.FillEllipse(saucer, 4, 66, 90, 24);
                using (SolidBrush inner = new SolidBrush(Color.FromArgb(226, 216, 204)))
                    g.FillEllipse(inner, 20, 70, 58, 12);
                using (Pen handle = new Pen(white, 6))
                    g.DrawArc(handle, 68, 32, 22, 26, -80, 170);
                using (GraphicsPath body = new GraphicsPath())
                {
                    body.AddArc(14, -2, 62, 82, 0, 180);
                    body.CloseFigure();
                    using (LinearGradientBrush shade = new LinearGradientBrush(new RectangleF(14, 30, 62, 50), white, Color.FromArgb(214, 204, 192), 0f))
                        g.FillPath(shade, body);
                }
                using (SolidBrush rim = new SolidBrush(white))
                    g.FillEllipse(rim, 14, 31, 62, 16);
                using (SolidBrush coffee = new SolidBrush(Color.FromArgb(150, 95, 55)))
                    g.FillEllipse(coffee, 17, 33, 56, 12);
                using (SolidBrush art = new SolidBrush(Color.FromArgb(236, 216, 186)))
                {
                    g.FillEllipse(art, 35, 35, 20, 8);
                    g.FillEllipse(art, 40, 36.5f, 10, 5);
                }
                using (Pen leaf = new Pen(Color.FromArgb(150, 95, 55), 0.8f))
                {
                    g.DrawLine(leaf, 37, 39, 53, 39);
                }
                float[,] beans = { { 74, 88, 20 }, { 84, 82, -30 }, { 86, 92, 10 }, { 64, 93, -15 } };
                for (int i = 0; i < beans.GetLength(0); i++)
                {
                    GraphicsState state = g.Save();
                    g.TranslateTransform(beans[i, 0], beans[i, 1]);
                    g.RotateTransform(beans[i, 2]);
                    using (SolidBrush bean = new SolidBrush(Color.FromArgb(112, 62, 30)))
                        g.FillEllipse(bean, -6, -4, 12, 8);
                    using (Pen seam = new Pen(Color.FromArgb(60, 30, 14), 1f))
                        g.DrawArc(seam, -5, -2, 10, 4, 180, 180);
                    g.Restore(state);
                }
            }
            return bmp;
        }

        public static Bitmap DineIn(int size)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Prep(bmp))
            using (Pen frame = new Pen(Color.Black, 5))
            using (SolidBrush brown = new SolidBrush(Theme.Dark))
            using (Pen tine = RoundPen(Theme.Dark, 4))
            using (Pen thick = RoundPen(Theme.Dark, 6))
            using (Pen ring = new Pen(Theme.Tan, 2))
            {
                g.ScaleTransform(size / 100f, size / 100f);
                using (GraphicsPath box = Round(new RectangleF(8, 8, 84, 84), 12)) g.DrawPath(frame, box);
                g.FillEllipse(brown, 30, 28, 42, 42);
                g.DrawEllipse(ring, 36, 34, 30, 30);
                g.DrawLine(tine, 16, 18, 16, 34);
                g.DrawLine(tine, 21, 18, 21, 34);
                g.DrawLine(tine, 26, 18, 26, 34);
                g.FillRectangle(brown, 14, 32, 14, 8);
                g.DrawLine(thick, 21, 40, 21, 82);
                g.FillPolygon(brown, new[] { new PointF(76, 18), new PointF(84, 24), new PointF(84, 50), new PointF(76, 50) });
                g.DrawLine(thick, 80, 50, 80, 82);
            }
            return bmp;
        }

        private static void PaperCup(Graphics g, float x, float y, float angle)
        {
            GraphicsState state = g.Save();
            g.TranslateTransform(x, y);
            g.RotateTransform(angle);
            using (SolidBrush body = new SolidBrush(Color.FromArgb(242, 234, 226)))
                g.FillPolygon(body, new[] { new PointF(-13, -20), new PointF(13, -20), new PointF(10, 26), new PointF(-10, 26) });
            using (SolidBrush sleeve = new SolidBrush(Color.FromArgb(122, 102, 88)))
                g.FillPolygon(sleeve, new[] { new PointF(-12.4f, -6), new PointF(12.4f, -6), new PointF(11.2f, 12), new PointF(-11.2f, 12) });
            using (SolidBrush lid = new SolidBrush(Color.FromArgb(72, 60, 54)))
            {
                using (GraphicsPath p = Round(new RectangleF(-16, -28, 32, 9), 3)) g.FillPath(lid, p);
                using (GraphicsPath p = Round(new RectangleF(-11, -33, 22, 7), 3)) g.FillPath(lid, p);
            }
            g.Restore(state);
        }

        public static Bitmap TakeOut(int size)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Prep(bmp))
            {
                g.ScaleTransform(size / 100f, size / 100f);
                PaperCup(g, 66, 44, 10);
                PaperCup(g, 36, 56, -10);
            }
            return bmp;
        }

        public static Bitmap Cash(int size, Color background)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Prep(bmp))
            using (Pen pen = new Pen(Color.Black, 4))
            using (SolidBrush fill = new SolidBrush(background))
            using (Font font = new Font("Segoe UI", 15, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                g.ScaleTransform(size / 100f, size / 100f);
                GraphicsState state = g.Save();
                g.TranslateTransform(54, 48);
                g.RotateTransform(-12);
                g.FillRectangle(fill, -34, -20, 68, 40);
                g.DrawRectangle(pen, -34, -20, 68, 40);
                g.Restore(state);
                g.FillRectangle(fill, 10, 34, 70, 42);
                g.DrawRectangle(pen, 10, 34, 70, 42);
                g.DrawEllipse(pen, 33, 43, 24, 24);
                StringFormat center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(Theme.Peso, font, Brushes.Black, new RectangleF(33, 43, 24, 24), center);
                g.DrawLines(pen, new[] { new PointF(16, 46), new PointF(16, 40), new PointF(22, 40) });
                g.DrawLines(pen, new[] { new PointF(68, 40), new PointF(74, 40), new PointF(74, 46) });
                g.DrawLines(pen, new[] { new PointF(16, 64), new PointF(16, 70), new PointF(22, 70) });
                g.DrawLines(pen, new[] { new PointF(68, 70), new PointF(74, 70), new PointF(74, 64) });
            }
            return bmp;
        }

        public static Bitmap Card(int size, Color background)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Prep(bmp))
            using (Pen pen = new Pen(Color.Black, 4))
            using (SolidBrush black = new SolidBrush(Color.Black))
            using (SolidBrush fill = new SolidBrush(background))
            {
                g.ScaleTransform(size / 100f, size / 100f);
                GraphicsState state = g.Save();
                g.TranslateTransform(56, 40);
                g.RotateTransform(-20);
                using (GraphicsPath back = Round(new RectangleF(-30, -18, 60, 36), 5)) g.FillPath(black, back);
                g.Restore(state);
                using (GraphicsPath front = Round(new RectangleF(16, 38, 66, 42), 5))
                {
                    g.FillPath(fill, front);
                    g.DrawPath(pen, front);
                }
                g.FillRectangle(black, 16, 46, 66, 8);
                g.FillRectangle(black, 24, 62, 20, 3);
                g.FillRectangle(black, 24, 69, 20, 3);
                g.DrawEllipse(pen, 58, 62, 9, 9);
                g.DrawEllipse(pen, 65, 62, 9, 9);
            }
            return bmp;
        }

        public static Bitmap Check(int size)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Prep(bmp))
            using (SolidBrush circle = new SolidBrush(Color.FromArgb(108, 90, 78)))
            using (Pen tick = RoundPen(Color.White, 9))
            {
                g.ScaleTransform(size / 100f, size / 100f);
                g.FillEllipse(circle, 4, 4, 92, 92);
                g.DrawLines(tick, new[] { new PointF(30, 52), new PointF(44, 66), new PointF(71, 37) });
            }
            return bmp;
        }

        public static Bitmap Bag(int size, Color color)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Prep(bmp))
            using (Pen pen = RoundPen(color, 6))
            {
                g.ScaleTransform(size / 100f, size / 100f);
                using (GraphicsPath body = Round(new RectangleF(20, 34, 60, 56), 5)) g.DrawPath(pen, body);
                g.DrawArc(pen, 34, 12, 32, 40, 180, 180);
            }
            return bmp;
        }

        public static Bitmap Trash(int size, Color color)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Prep(bmp))
            using (Pen pen = RoundPen(color, 7))
            using (Pen thin = RoundPen(color, 5))
            {
                g.ScaleTransform(size / 100f, size / 100f);
                g.DrawLine(pen, 20, 26, 80, 26);
                g.DrawLines(thin, new[] { new PointF(40, 25), new PointF(42, 14), new PointF(58, 14), new PointF(60, 25) });
                using (GraphicsPath body = Round(new RectangleF(28, 32, 44, 54), 6)) g.DrawPath(pen, body);
                g.DrawLine(thin, 42, 44, 42, 74);
                g.DrawLine(thin, 58, 44, 58, 74);
            }
            return bmp;
        }

        public static Bitmap Logout(int size, Color color)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Prep(bmp))
            using (Pen pen = RoundPen(color, 8))
            {
                g.ScaleTransform(size / 100f, size / 100f);
                g.DrawLines(pen, new[] { new PointF(38, 14), new PointF(22, 14), new PointF(22, 86), new PointF(38, 86) });
                g.DrawLine(pen, 42, 50, 84, 50);
                g.DrawLines(pen, new[] { new PointF(68, 34), new PointF(84, 50), new PointF(68, 66) });
            }
            return bmp;
        }

        private static void Person(Graphics g, Brush brush, float cx, float cy, float scale)
        {
            g.FillEllipse(brush, cx - 11 * scale, cy - 34 * scale, 22 * scale, 22 * scale);
            g.FillPie(brush, cx - 20 * scale, cy - 8 * scale, 40 * scale, 44 * scale, 180, 180);
        }

        public static Bitmap Users(int size)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Prep(bmp))
            using (SolidBrush back = new SolidBrush(Theme.Dark))
            using (SolidBrush front = new SolidBrush(Color.FromArgb(108, 90, 78)))
            {
                g.ScaleTransform(size / 100f, size / 100f);
                Person(g, back, 26, 62, 0.85f);
                Person(g, back, 74, 62, 0.85f);
                Person(g, front, 50, 70, 1.05f);
            }
            return bmp;
        }

        public static Bitmap AdminUser(int size)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Prep(bmp))
            using (SolidBrush brush = new SolidBrush(Theme.Dark))
            using (Pen tick = RoundPen(Theme.Dark, 7))
            {
                g.ScaleTransform(size / 100f, size / 100f);
                Person(g, brush, 42, 70, 1.15f);
                g.DrawLines(tick, new[] { new PointF(66, 30), new PointF(74, 38), new PointF(90, 20) });
            }
            return bmp;
        }

        public static Bitmap MoneyBag(int size)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Prep(bmp))
            using (SolidBrush brush = new SolidBrush(Theme.Dark))
            using (Pen hand = RoundPen(Theme.Dark, 5))
            using (Font font = new Font("Segoe UI", 26, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                g.ScaleTransform(size / 100f, size / 100f);
                g.FillEllipse(brush, 26, 24, 48, 50);
                g.FillPolygon(brush, new[] { new PointF(38, 8), new PointF(62, 8), new PointF(56, 26), new PointF(44, 26) });
                StringFormat center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(Theme.Peso, font, new SolidBrush(Theme.Cream), new RectangleF(26, 28, 48, 46), center);
                g.DrawLines(hand, new[] { new PointF(10, 80), new PointF(30, 90), new PointF(70, 90), new PointF(90, 78) });
            }
            return bmp;
        }

        public static Bitmap Calendar(int size)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Prep(bmp))
            using (Pen pen = RoundPen(Theme.Dark, 6))
            using (SolidBrush brush = new SolidBrush(Theme.Dark))
            {
                g.ScaleTransform(size / 100f, size / 100f);
                using (GraphicsPath box = Round(new RectangleF(14, 20, 72, 68), 8)) g.DrawPath(pen, box);
                g.FillRectangle(brush, 14, 20, 72, 16);
                g.DrawLine(pen, 32, 10, 32, 24);
                g.DrawLine(pen, 68, 10, 68, 24);
                for (int row = 0; row < 3; row++)
                    for (int col = 0; col < 4; col++)
                        g.FillRectangle(brush, 22 + col * 15, 44 + row * 13, 9, 8);
            }
            return bmp;
        }

        public static Bitmap Growth(int size)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Prep(bmp))
            using (SolidBrush brush = new SolidBrush(Theme.Dark))
            using (Pen pen = RoundPen(Theme.Dark, 6))
            {
                g.ScaleTransform(size / 100f, size / 100f);
                g.FillRectangle(brush, 16, 64, 16, 24);
                g.FillRectangle(brush, 40, 52, 16, 36);
                g.FillRectangle(brush, 64, 36, 16, 52);
                g.DrawLines(pen, new[] { new PointF(12, 50), new PointF(40, 30), new PointF(80, 14) });
                g.FillPolygon(brush, new[] { new PointF(90, 8), new PointF(72, 8), new PointF(84, 24) });
            }
            return bmp;
        }

        public static Bitmap Glyph(char code, int size, Color color)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Font font = new Font("Segoe MDL2 Assets", size * 0.72f, FontStyle.Regular, GraphicsUnit.Pixel))
            {
                if (font.Name != "Segoe MDL2 Assets") return bmp;
                using (Graphics g = Prep(bmp))
                using (SolidBrush brush = new SolidBrush(color))
                {
                    StringFormat center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString(code.ToString(), font, brush, new RectangleF(0, 0, size, size), center);
                }
            }
            return bmp;
        }

        public static void ClearCache()
        {
            productCache.Clear();
        }

        public static string SafeFileName(string name)
        {
            foreach (char c in Path.GetInvalidFileNameChars()) name = name.Replace(c, '_');
            return name;
        }

        public static Image Product(MenuItem item, int size)
        {
            string key = item.Name + "|" + item.Category + "|" + size;
            Image image;
            if (productCache.TryGetValue(key, out image)) return image;
            image = LoadPhoto(item.Name, size) ?? DrawProduct(item.Category, item.Name, size, true);
            productCache[key] = image;
            return image;
        }

        public static Image CategoryIcon(string category, int size)
        {
            return DrawProduct(category, "", size, false);
        }

        private static Image LoadPhoto(string name, int size)
        {
            foreach (string ext in new[] { ".png", ".jpg", ".jpeg" })
            {
                string path = Path.Combine(DataStore.ImageFolder, SafeFileName(name) + ext);
                if (!File.Exists(path)) continue;
                try
                {
                    using (MemoryStream ms = new MemoryStream(File.ReadAllBytes(path)))
                    using (Image source = Image.FromStream(ms))
                    {
                        Bitmap bmp = new Bitmap(size, size);
                        using (Graphics g = Prep(bmp))
                        {
                            g.Clear(Theme.Tile);
                            float scale = Math.Max((float)size / source.Width, (float)size / source.Height);
                            float w = source.Width * scale;
                            float h = source.Height * scale;
                            g.DrawImage(source, (size - w) / 2, (size - h) / 2, w, h);
                        }
                        return bmp;
                    }
                }
                catch (Exception)
                {
                    return null;
                }
            }
            return null;
        }

        private static readonly string[] PhotoExtensions = { ".png", ".jpg", ".jpeg" };

        public static string PhotoPath(string name)
        {
            foreach (string ext in PhotoExtensions)
            {
                string path = Path.Combine(DataStore.ImageFolder, SafeFileName(name) + ext);
                if (File.Exists(path)) return path;
            }
            return null;
        }

        public static Image LoadPreview(string file, int size)
        {
            using (MemoryStream ms = new MemoryStream(File.ReadAllBytes(file)))
            using (Image source = Image.FromStream(ms))
            {
                Bitmap bmp = new Bitmap(size, size);
                using (Graphics g = Prep(bmp))
                {
                    g.Clear(Theme.Tile);
                    float scale = Math.Max((float)size / source.Width, (float)size / source.Height);
                    float w = source.Width * scale;
                    float h = source.Height * scale;
                    g.DrawImage(source, (size - w) / 2, (size - h) / 2, w, h);
                }
                return bmp;
            }
        }

        public static void SavePhoto(string name, string sourceFile)
        {
            const int maxSide = 600;
            Directory.CreateDirectory(DataStore.ImageFolder);
            using (MemoryStream ms = new MemoryStream(File.ReadAllBytes(sourceFile)))
            using (Image source = Image.FromStream(ms))
            {
                float scale = Math.Min(1f, Math.Min((float)maxSide / source.Width, (float)maxSide / source.Height));
                int w = Math.Max(1, (int)Math.Round(source.Width * scale));
                int h = Math.Max(1, (int)Math.Round(source.Height * scale));
                using (Bitmap bmp = new Bitmap(w, h))
                {
                    using (Graphics g = Prep(bmp)) g.DrawImage(source, 0, 0, w, h);
                    DeletePhoto(name);
                    bmp.Save(Path.Combine(DataStore.ImageFolder, SafeFileName(name) + ".png"), System.Drawing.Imaging.ImageFormat.Png);
                }
            }
            ClearCache();
        }

        public static void DeletePhoto(string name)
        {
            foreach (string ext in PhotoExtensions)
            {
                string path = Path.Combine(DataStore.ImageFolder, SafeFileName(name) + ext);
                if (File.Exists(path)) File.Delete(path);
            }
            ClearCache();
        }

        public static void RenamePhoto(string oldName, string newName)
        {
            string oldPath = PhotoPath(oldName);
            if (oldPath == null || string.Equals(SafeFileName(oldName), SafeFileName(newName), StringComparison.OrdinalIgnoreCase)) return;
            DeletePhoto(newName);
            File.Move(oldPath, Path.Combine(DataStore.ImageFolder, SafeFileName(newName) + Path.GetExtension(oldPath)));
            ClearCache();
        }

        private static Color LiquidColor(string name, string category)
        {
            string n = name.ToLower();
            if (n.Contains("matcha")) return Color.FromArgb(124, 172, 82);
            if (n.Contains("strawberr")) return Color.FromArgb(222, 128, 146);
            if (n.Contains("white")) return Color.FromArgb(238, 228, 210);
            if (n.Contains("vanilla")) return Color.FromArgb(242, 234, 218);
            if (n.Contains("chai")) return Color.FromArgb(214, 184, 150);
            if (n.Contains("chocolate") || n.Contains("mocha") || n.Contains("chip")) return Color.FromArgb(98, 58, 36);
            if (n.Contains("caramel")) return Color.FromArgb(198, 140, 82);
            if (n.Contains("americano") || n.Contains("brewed") || n == "espresso") return Color.FromArgb(52, 30, 18);
            if (category == Categories.CreamFrappe) return Color.FromArgb(240, 234, 224);
            return Color.FromArgb(170, 120, 80);
        }

        private static Image DrawProduct(string category, string name, int size, bool tile)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Prep(bmp))
            {
                if (tile) g.Clear(Theme.Tile);
                g.ScaleTransform(size / 100f, size / 100f);
                Color liquid = LiquidColor(name, category);
                switch (category)
                {
                    case Categories.HotDrinks: DrawMug(g, liquid); break;
                    case Categories.IcedDrinks: DrawGlass(g, liquid, true, false, name); break;
                    case Categories.CoffeeFrappe:
                    case Categories.CreamFrappe: DrawGlass(g, liquid, false, true, name); break;
                    case Categories.Pastries: DrawPastry(g); break;
                    case Categories.Sandwiches: DrawSandwich(g); break;
                    case Categories.Cakes: DrawCake(g); break;
                    default: DrawPlus(g, tile); break;
                }
            }
            return bmp;
        }

        private static void Shadow(Graphics g, float x, float y, float w, float h)
        {
            using (SolidBrush shadow = new SolidBrush(Color.FromArgb(70, 0, 0, 0))) g.FillEllipse(shadow, x, y, w, h);
        }

        private static void DrawMug(Graphics g, Color liquid)
        {
            Shadow(g, 22, 82, 58, 9);
            using (Pen handle = new Pen(Color.FromArgb(170, 255, 255, 255), 4)) g.DrawArc(handle, 62, 40, 20, 28, -90, 180);
            using (GraphicsPath glass = Round(new RectangleF(24, 26, 44, 60), 6))
            {
                using (SolidBrush glassFill = new SolidBrush(Color.FromArgb(55, 255, 255, 255))) g.FillPath(glassFill, glass);
                using (GraphicsPath coffee = Round(new RectangleF(27, 42, 38, 41), 5))
                using (SolidBrush coffeeFill = new SolidBrush(liquid)) g.FillPath(coffeeFill, coffee);
                using (SolidBrush foam = new SolidBrush(Color.FromArgb(236, 222, 202))) g.FillRectangle(foam, 27, 38, 38, 8);
                using (Pen outline = new Pen(Color.FromArgb(160, 255, 255, 255), 2)) g.DrawPath(outline, glass);
            }
        }

        private static float GlassLeft(float y) { return 30 + (y - 26) * 6f / 62f; }
        private static float GlassRight(float y) { return 70 - (y - 26) * 6f / 62f; }

        private static void DrawGlass(Graphics g, Color liquid, bool ice, bool whip, string name)
        {
            string n = name.ToLower();
            Shadow(g, 28, 85, 46, 8);
            PointF[] glass = { new PointF(30, 26), new PointF(70, 26), new PointF(64, 88), new PointF(36, 88) };
            using (SolidBrush glassFill = new SolidBrush(Color.FromArgb(50, 255, 255, 255))) g.FillPolygon(glassFill, glass);
            float top = whip ? 30 : 36;
            PointF[] drink = { new PointF(GlassLeft(top) + 2, top), new PointF(GlassRight(top) - 2, top), new PointF(GlassRight(86) - 2, 86), new PointF(GlassLeft(86) + 2, 86) };
            using (SolidBrush drinkFill = new SolidBrush(liquid)) g.FillPolygon(drinkFill, drink);
            if (n.Contains("foam") || n.Contains("cappuccino") || n.Contains("macchiato"))
            {
                using (SolidBrush foam = new SolidBrush(Color.FromArgb(242, 236, 226)))
                    g.FillPolygon(foam, new[] { new PointF(GlassLeft(36) + 2, 36), new PointF(GlassRight(36) - 2, 36), new PointF(GlassRight(48) - 2, 48), new PointF(GlassLeft(48) + 2, 48) });
            }
            if (ice)
            {
                using (SolidBrush cube = new SolidBrush(Color.FromArgb(110, 255, 255, 255)))
                {
                    float[,] cubes = { { 38, 50, 12 }, { 52, 58, -15 }, { 42, 68, 20 }, { 55, 74, -8 } };
                    for (int i = 0; i < cubes.GetLength(0); i++)
                    {
                        GraphicsState state = g.Save();
                        g.TranslateTransform(cubes[i, 0], cubes[i, 1]);
                        g.RotateTransform(cubes[i, 2]);
                        g.FillRectangle(cube, -5, -5, 10, 10);
                        g.Restore(state);
                    }
                }
            }
            if (whip)
            {
                using (SolidBrush cream = new SolidBrush(Color.FromArgb(250, 248, 244)))
                {
                    g.FillEllipse(cream, 30, 16, 40, 20);
                    g.FillEllipse(cream, 37, 8, 26, 16);
                    g.FillEllipse(cream, 45, 3, 10, 10);
                }
                Color drizzle = Color.Empty;
                if (n.Contains("caramel")) drizzle = Color.FromArgb(200, 130, 60);
                else if (n.Contains("mocha") || n.Contains("chip") || n.Contains("chocolate")) drizzle = Color.FromArgb(70, 40, 24);
                if (drizzle != Color.Empty)
                {
                    using (Pen pen = RoundPen(drizzle, 2.2f))
                    {
                        g.DrawBezier(pen, 34, 22, 42, 14, 50, 26, 58, 14);
                        g.DrawBezier(pen, 40, 14, 46, 8, 54, 18, 62, 22);
                    }
                }
            }
            using (Pen outline = new Pen(Color.FromArgb(150, 255, 255, 255), 1.6f)) g.DrawPolygon(outline, glass);
        }

        private static void Plate(Graphics g)
        {
            Shadow(g, 12, 66, 78, 20);
            using (SolidBrush plate = new SolidBrush(Color.FromArgb(244, 242, 238))) g.FillEllipse(plate, 10, 56, 80, 28);
            using (SolidBrush rim = new SolidBrush(Color.FromArgb(222, 220, 214))) g.FillEllipse(rim, 22, 61, 56, 17);
        }

        private static void DrawPastry(Graphics g)
        {
            Plate(g);
            using (SolidBrush dough = new SolidBrush(Color.FromArgb(204, 140, 70))) g.FillEllipse(dough, 24, 38, 52, 32);
            using (SolidBrush top = new SolidBrush(Color.FromArgb(222, 166, 96))) g.FillEllipse(top, 30, 40, 40, 22);
            using (Pen swirl = RoundPen(Color.FromArgb(150, 90, 40), 3)) g.DrawArc(swirl, 38, 44, 24, 14, 200, 280);
            using (Pen icing = RoundPen(Color.FromArgb(250, 246, 238), 2.5f))
                g.DrawLines(icing, new[] { new PointF(32, 50), new PointF(40, 44), new PointF(46, 54), new PointF(54, 44), new PointF(60, 54), new PointF(68, 48) });
        }

        private static void DrawSandwich(Graphics g)
        {
            Plate(g);
            using (SolidBrush crust = new SolidBrush(Color.FromArgb(184, 124, 62)))
            using (SolidBrush bread = new SolidBrush(Color.FromArgb(236, 204, 150)))
            using (Pen lettuce = RoundPen(Color.FromArgb(96, 156, 64), 4))
            using (Pen tomato = RoundPen(Color.FromArgb(206, 72, 52), 3))
            {
                g.FillPolygon(crust, new[] { new PointF(20, 70), new PointF(46, 30), new PointF(56, 72) });
                g.FillPolygon(bread, new[] { new PointF(24, 68), new PointF(46, 36), new PointF(52, 69) });
                g.DrawLine(lettuce, 47, 34, 57, 71);
                g.DrawLine(tomato, 49, 36, 59, 71);
                g.FillPolygon(crust, new[] { new PointF(56, 74), new PointF(66, 34), new PointF(84, 70) });
                g.FillPolygon(bread, new[] { new PointF(60, 71), new PointF(67, 40), new PointF(80, 68) });
            }
        }

        private static void DrawCake(Graphics g)
        {
            Plate(g);
            using (SolidBrush top = new SolidBrush(Color.FromArgb(84, 46, 26)))
            using (SolidBrush front = new SolidBrush(Color.FromArgb(118, 68, 40)))
            using (SolidBrush side = new SolidBrush(Color.FromArgb(150, 94, 58)))
            using (Pen layer = new Pen(Color.FromArgb(238, 220, 196), 3))
            {
                g.FillPolygon(top, new[] { new PointF(24, 52), new PointF(56, 34), new PointF(78, 46), new PointF(46, 64) });
                g.FillPolygon(front, new[] { new PointF(24, 52), new PointF(46, 64), new PointF(46, 82), new PointF(24, 70) });
                g.FillPolygon(side, new[] { new PointF(46, 64), new PointF(78, 46), new PointF(78, 64), new PointF(46, 82) });
                g.DrawLine(layer, 25, 61, 46, 73);
                g.DrawLine(layer, 46, 73, 77, 55);
            }
        }

        private static void DrawPlus(Graphics g, bool tile)
        {
            if (tile)
            {
                using (SolidBrush circle = new SolidBrush(Theme.Cream)) g.FillEllipse(circle, 20, 20, 60, 60);
            }
            using (Pen pen = RoundPen(tile ? Theme.Dark : Theme.Ink, 12))
            {
                g.DrawLine(pen, 50, 32, 50, 68);
                g.DrawLine(pen, 32, 50, 68, 50);
            }
        }
    }
}
