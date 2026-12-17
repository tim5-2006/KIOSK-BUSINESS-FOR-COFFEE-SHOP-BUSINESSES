using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public class AdminSidebar : UserControl
    {
        private readonly List<RoundedButton> buttons = new List<RoundedButton>();
        private string activePage = "Dashboard";

        public AdminSidebar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(280, 595);

            AddButton("Dashboard", '');
            AddButton("Orders", '');
            AddButton("Inventory", '');
            AddButton("Reports", '');
            AddButton("Permissions", '');
            AddButton("Settings", '');
            AddButton("Super Admin", '');
            AddButton("Logout", '');
            ArrangeButtons();
        }

        [DefaultValue("Dashboard")]
        public string ActivePage
        {
            get { return activePage; }
            set
            {
                activePage = value;
                foreach (RoundedButton b in buttons) b.Selected = (string)b.Tag == activePage;
            }
        }

        private void AddButton(string page, char glyph)
        {
            RoundedButton button = new RoundedButton();
            button.Text = page;
            button.Tag = page;
            button.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            button.ForeColor = Color.White;
            button.FillColor = Theme.Dark;
            button.SelectedFillColor = Theme.TanDeep;
            button.SelectedForeColor = Color.White;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(22, 0, 0, 0);
            button.Radius = 27;
            button.Size = new Size(250, 54);
            button.Image = Icons.Glyph(glyph, 26, Color.White);
            button.Selected = page == activePage;
            button.Click += Button_Click;
            Controls.Add(button);
            buttons.Add(button);
        }

        private void ArrangeButtons()
        {
            int y = 26;
            foreach (RoundedButton b in buttons)
            {
                bool show = (string)b.Tag != "Super Admin" || Session.CurrentUser == null || Session.IsSuperAdmin;
                b.Visible = show;
                if (!show) continue;
                b.Location = new Point(15, y);
                y += 66;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ArrangeButtons();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = Icons.Round(new RectangleF(0, 0, Width - 1, Height - 1), 30))
            using (SolidBrush brush = new SolidBrush(Theme.Dark))
            {
                e.Graphics.FillPath(brush, path);
            }
        }

        private void Button_Click(object sender, EventArgs e)
        {
            string page = (string)((Control)sender).Tag;
            if (page == activePage) return;
            Form form = FindForm();
            if (form != null) AdminNav.Go(form, page);
        }
    }
}
