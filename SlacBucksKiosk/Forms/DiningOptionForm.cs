using System;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public partial class DiningOptionForm : Form
    {
        public DiningOptionForm()
        {
            InitializeComponent();
            Theme.ApplyBackdrop(this);
            picLogo.Image = Icons.Logo(picLogo.Width, Theme.Tan, Theme.Dark);
            picDineInIcon.Image = Icons.DineIn(picDineInIcon.Width);
            picTakeOutIcon.Image = Icons.TakeOut(picTakeOutIcon.Width);
        }

        private void DiningOptionForm_Load(object sender, EventArgs e)
        {
            Theme.ApplyBrand(lblShopName, lblTagline);
        }

        private void btnGoBack_Click(object sender, EventArgs e)
        {
            Nav.Open(new WelcomeForm(), this);
        }

        private void btnDineIn_Click(object sender, EventArgs e)
        {
            ChooseDining("Dine In");
        }

        private void btnTakeOut_Click(object sender, EventArgs e)
        {
            ChooseDining("Take Out");
        }

        private void ChooseDining(string diningType)
        {
            Session.DiningType = diningType;
            Nav.Open(new MenuForm(), this);
        }
    }
}
