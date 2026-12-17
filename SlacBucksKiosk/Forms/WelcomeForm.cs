using System;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public partial class WelcomeForm : Form
    {
        public WelcomeForm()
        {
            InitializeComponent();
            Theme.ApplyBackdrop(this);
            picCoffeeCup.Image = Icons.BigCup(picCoffeeCup.Width, picCoffeeCup.Height);
            picLogo.Image = Icons.Logo(picLogo.Width, Theme.Tan, Theme.Dark);
        }

        private void WelcomeForm_Load(object sender, EventArgs e)
        {
            Session.ResetOrder();
            Theme.ApplyBrand(lblShopName, lblTagline);
            bool open = DataStore.Settings.KioskEnabled;
            btnTapToOrder.Enabled = open;
            lblUnavailable.Visible = !open;
        }

        private void btnTapToOrder_Click(object sender, EventArgs e)
        {
            Nav.Open(new DiningOptionForm(), this);
        }

        private void lnkStaff_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Nav.Open(new AdminLoginForm(), this);
        }

        private void WelcomeForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.Shift && e.KeyCode == Keys.A)
            {
                Nav.Open(new AdminLoginForm(), this);
            }
        }
    }
}
