using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public class KioskAppContext : ApplicationContext
    {
        public KioskAppContext(Form firstForm)
        {
            Nav.Context = this;
            Nav.Open(firstForm, null);
        }
    }

    public static class Nav
    {
        internal static ApplicationContext Context;

        public static void Open(Form next, Form current)
        {
            if (current != null)
            {
                next.StartPosition = FormStartPosition.Manual;
                next.Location = current.Location;
            }
            next.FormClosed += Form_Closed;
            next.Show();
            if (current != null) current.Close();
        }

        private static void Form_Closed(object sender, FormClosedEventArgs e)
        {
            foreach (Form form in Application.OpenForms)
            {
                if (form != sender && form.Visible) return;
            }
            if (Context != null) Context.ExitThread();
        }
    }

    public static class AdminNav
    {
        public static void Go(Form current, string page)
        {
            if (page == "Logout")
            {
                DialogResult answer = MessageBox.Show(current, "Are you sure you want to log out?", "Logout",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (answer == DialogResult.Yes) Nav.Open(new LogoutForm(), current);
                return;
            }

            Form next = null;
            switch (page)
            {
                case "Dashboard": next = new AdminDashboardForm(); break;
                case "Orders": next = new OrdersForm(); break;
                case "Inventory": next = new InventoryForm(); break;
                case "Reports": next = new ReportsForm(); break;
                case "Permissions": next = new PermissionForm(); break;
                case "Settings": next = new SettingsForm(); break;
                case "Super Admin": next = new SuperAdminForm(); break;
            }
            if (next != null) Nav.Open(next, current);
        }

        public static void ApplyHeader(Form form, PictureBox logo, Label shopName, Label pageTitle, Label user)
        {
            Theme.ApplyBackdrop(form);
            logo.Image = Icons.Logo(logo.Width, Theme.Tan, Theme.Dark);
            shopName.Text = DataStore.Settings.ShopName.ToUpper();
            pageTitle.Left = shopName.Right + 8;
            if (Session.CurrentUser != null)
            {
                user.Text = Session.CurrentUser.FullName + "  •  " + Session.CurrentUser.Role;
            }
        }
    }
}
