using System;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public partial class LogoutForm : Form
    {
        public LogoutForm()
        {
            InitializeComponent();
        }

        private void LogoutForm_Load(object sender, EventArgs e)
        {
            Theme.ApplyBackdrop(this);
            Theme.ApplyBrand(lblShopName, lblTagline);
            picLogo.Image = Icons.Logo(picLogo.Width, Theme.Tan, Theme.Cream);
            picLogoutIcon.Image = Icons.Logout(picLogoutIcon.Width, Theme.Dark);
            if (Session.CurrentUser != null) lblThanks.Text = "Thank you, " + Session.CurrentUser.FullName + "!";

            DataStore.Log(Session.UserName, "Logged out");
            Session.CurrentUser = null;

            prgLoading.Minimum = 0;
            prgLoading.Maximum = 100;
            prgLoading.Value = 0;
            tmrLogout.Start();
        }

        private void tmrLogout_Tick(object sender, EventArgs e)
        {
            if (prgLoading.Value < prgLoading.Maximum)
            {
                prgLoading.Value = Math.Min(prgLoading.Maximum, prgLoading.Value + 2);
                return;
            }
            tmrLogout.Stop();
            Nav.Open(new AdminLoginForm(), this);
        }
    }
}
