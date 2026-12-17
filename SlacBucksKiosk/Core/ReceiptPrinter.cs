using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;

namespace SlacBucksKiosk
{
    public static class ReceiptPrinter
    {
        private const int Width = 40;

        private static string Center(string text)
        {
            if (text.Length >= Width) return text;
            return new string(' ', (Width - text.Length) / 2) + text;
        }

        private static string Spread(string left, string right)
        {
            int gap = Width - left.Length - right.Length;
            if (gap < 1) return left + " " + right;
            return left + new string(' ', gap) + right;
        }

        private static string Amount(decimal value)
        {
            return "PHP " + value.ToString("#,##0.00");
        }

        public static List<string> BuildLines(Order order)
        {
            string rule = new string('-', Width);
            List<string> lines = new List<string>();
            lines.Add(Center(DataStore.Settings.ShopName.ToUpper()));
            lines.Add(Center(DataStore.Settings.Tagline.Replace("•", "-")));
            lines.Add(rule);
            lines.Add(Spread("Order #" + order.OrderNo, order.DiningType.ToUpper()));
            lines.Add("Date: " + order.Date.ToString("MMM dd, yyyy  hh:mm tt"));
            lines.Add(rule);
            foreach (OrderLine line in order.Lines)
            {
                string name = line.Quantity + " x " + line.DisplayName;
                if (name.Length > Width) name = name.Substring(0, Width);
                lines.Add(name);
                if (line.AddOnNames.Length > 0)
                {
                    string extras = "   + " + line.AddOnNames;
                    if (extras.Length > Width) extras = extras.Substring(0, Width);
                    lines.Add(extras);
                }
                lines.Add(Spread("   @ " + Amount(line.UnitPrice), Amount(line.LineTotal)));
            }
            lines.Add(rule);
            lines.Add(Spread("TOTAL", Amount(order.Total)));
            lines.Add(Spread("Payment", order.PaymentMethod == "Card" ? "Credit/Debit Card" : "Cash"));
            lines.Add(Spread("Status", order.PaymentStatus));
            lines.Add(rule);
            lines.Add(Center("Thank you for choosing"));
            lines.Add(Center(DataStore.Settings.ShopName.ToUpper() + "!"));
            return lines;
        }

        public static void Draw(Graphics g, Rectangle bounds, Order order)
        {
            using (Font font = new Font("Consolas", 9.5F))
            {
                float y = bounds.Top;
                float lineHeight = font.GetHeight(g) + 1;
                foreach (string line in BuildLines(order))
                {
                    g.DrawString(line, font, Brushes.Black, bounds.Left, y);
                    y += lineHeight;
                }
            }
        }
    }
}
