using System;
using System.Drawing;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public partial class PaymentForm : Form
    {
        private string selectedMethod = "";

        public PaymentForm()
        {
            InitializeComponent();
            Theme.ApplyBackdrop(this);
            picLogo.Image = Icons.Logo(picLogo.Width, Theme.Tan, Theme.Dark);
        }

        private void PaymentForm_Load(object sender, EventArgs e)
        {
            Theme.ApplyBrand(lblShopName, lblTagline);
            lblAmountDue.Text = "Amount Due: " + Theme.Money(Session.CartTotal) + "   •   " + Session.DiningType;
            ShowSelection();
        }

        private void btnCash_Click(object sender, EventArgs e)
        {
            selectedMethod = "Cash";
            ShowSelection();
        }

        private void btnCard_Click(object sender, EventArgs e)
        {
            selectedMethod = "Card";
            ShowSelection();
        }

        private void ShowSelection()
        {
            HighlightCard(pnlCash, btnCash, selectedMethod == "Cash");
            HighlightCard(pnlCard, btnCard, selectedMethod == "Card");
            picCashIcon.Image = Icons.Cash(picCashIcon.Width, pnlCash.FillColor);
            picCardIcon.Image = Icons.Card(picCardIcon.Width, pnlCard.FillColor);
        }

        private static void HighlightCard(RoundedPanel panel, RoundedButton button, bool selected)
        {
            Color fill = selected ? Theme.Cream : Theme.Tan;
            panel.FillColor = fill;
            panel.BorderColor = Theme.Dark;
            panel.BorderWidth = selected ? 5 : 0;
            button.FillColor = fill;
        }

        private void btnBackToCart_Click(object sender, EventArgs e)
        {
            Nav.Open(new CartForm(), this);
        }

        private void btnProceedPayment_Click(object sender, EventArgs e)
        {
            if (Session.Cart.Count == 0)
            {
                MessageBox.Show(this, "Your cart is empty.", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (selectedMethod.Length == 0)
            {
                MessageBox.Show(this, "Please choose Cash or Credit / Debit Card first.", "Payment",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string shortage = DataStore.CheckStock(Session.Cart);
            if (shortage != null)
            {
                MessageBox.Show(this, "Sorry, we don't have enough stock for your order right now:\n\n" + shortage +
                    "\n\nPlease go back to your cart and change your order.", "Out of Stock",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedMethod == "Card")
            {
                DialogResult answer = MessageBox.Show(this,
                    "Please tap or insert your card on the card terminal.\n\nAmount: " + Theme.Money(Session.CartTotal) +
                    "\n\nPress OK once the terminal shows APPROVED.", "Card Payment",
                    MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                if (answer != DialogResult.OK) return;
            }

            Session.LastOrder = DataStore.PlaceOrder(Session.Cart, Session.DiningType, selectedMethod);
            Nav.Open(new ConfirmationForm(), this);
        }
    }
}
