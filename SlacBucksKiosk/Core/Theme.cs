using System.Drawing;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public static class Theme
    {
        public static readonly Color Dark = Color.FromArgb(59, 32, 16);
        public static readonly Color Tan = Color.FromArgb(207, 173, 148);
        public static readonly Color TanDeep = Color.FromArgb(196, 156, 122);
        public static readonly Color Cream = Color.FromArgb(242, 224, 212);
        public static readonly Color Ink = Color.FromArgb(38, 22, 12);
        public static readonly Color Muted = Color.FromArgb(110, 88, 76);
        public static readonly Color Tile = Color.FromArgb(3, 59, 51);
        public static readonly Color Good = Color.FromArgb(46, 125, 50);
        public static readonly Color Warn = Color.FromArgb(198, 40, 40);
        public static readonly Color Danger = Color.FromArgb(150, 40, 30);

        public const string Peso = "₱";

        public static string Money(decimal value)
        {
            return Peso + " " + value.ToString("#,##0.00");
        }

        public static string MoneyShort(decimal value)
        {
            return Peso + value.ToString("#,##0");
        }

        public static Color Blend(Color a, Color b, float amount)
        {
            return Color.FromArgb(
                a.A,
                (int)(a.R + (b.R - a.R) * amount),
                (int)(a.G + (b.G - a.G) * amount),
                (int)(a.B + (b.B - a.B) * amount));
        }

        public static bool TryGetParentColor(Control control, out Color color)
        {
            color = Color.Empty;
            Control parent = control.Parent;
            if (parent == null) return false;
            RoundedPanel panel = parent as RoundedPanel;
            if (panel != null) color = panel.FillColor;
            else if (parent is AdminSidebar) color = Dark;
            else if (parent.BackColor.A == 255 && parent.BackgroundImage == null) color = parent.BackColor;
            return color.A == 255;
        }

        public static bool PaintParentColor(Control control, PaintEventArgs e)
        {
            Color color;
            if (!TryGetParentColor(control, out color)) return false;
            e.Graphics.Clear(color);
            return true;
        }

        public static void ApplyBackdrop(Form form)
        {
            form.BackgroundImage = Icons.Backdrop(form.ClientSize.Width, form.ClientSize.Height);
            form.BackgroundImageLayout = ImageLayout.Stretch;
        }

        public static void ApplyBrand(Label shopName, Label tagline)
        {
            if (shopName != null) shopName.Text = DataStore.Settings.ShopName.ToUpper();
            if (tagline != null) tagline.Text = DataStore.Settings.Tagline;
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Cream;
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Dark;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Dark;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 36;
            grid.DefaultCellStyle.BackColor = Cream;
            grid.DefaultCellStyle.ForeColor = Ink;
            grid.DefaultCellStyle.SelectionBackColor = TanDeep;
            grid.DefaultCellStyle.SelectionForeColor = Ink;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(234, 213, 198);
            grid.GridColor = Color.FromArgb(214, 188, 168);
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowTemplate.Height = 30;
        }
    }
}
