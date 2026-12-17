using System;
using System.Drawing;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public partial class CartForm : Form
    {
        private Image trashIcon;

        public CartForm()
        {
            InitializeComponent();
            Theme.ApplyBackdrop(this);
            picLogo.Image = Icons.Logo(picLogo.Width, Theme.Tan, Theme.Dark);
            picBagIcon.Image = Icons.Bag(picBagIcon.Width, Theme.Ink);
            trashIcon = Icons.Trash(26, Theme.Dark);
        }

        private void CartForm_Load(object sender, EventArgs e)
        {
            Theme.ApplyBrand(lblShopName, lblTagline);
            lblDining.Text = "Order type: " + Session.DiningType;
            BuildRows();
        }

        private void BuildRows()
        {
            pnlCartList.SuspendLayout();
            while (pnlCartList.Controls.Count > 0)
            {
                Control old = pnlCartList.Controls[0];
                pnlCartList.Controls.RemoveAt(0);
                old.Dispose();
            }
            foreach (CartItem cartItem in Session.Cart)
            {
                pnlCartList.Controls.Add(CreateRow(cartItem));
            }
            pnlCartList.ResumeLayout();

            int count = Session.CartCount;
            lblEmpty.Visible = count == 0;
            lblItemsCount.Text = count + (count == 1 ? " item" : " items");
            lblTotal.Text = "Total: " + Theme.Money(Session.CartTotal);
            btnCheckOut.Enabled = count > 0;
        }

        private RoundedPanel CreateRow(CartItem cartItem)
        {
            RoundedPanel row = new RoundedPanel();
            row.Size = new Size(845, 72);
            row.Margin = new Padding(0, 0, 0, 10);
            row.FillColor = Theme.Dark;
            row.Radius = 36;

            RoundedButton btnDelete = new RoundedButton();
            btnDelete.Location = new Point(12, 12);
            btnDelete.Size = new Size(48, 48);
            btnDelete.Radius = 24;
            btnDelete.FillColor = Theme.Tan;
            btnDelete.Image = trashIcon;
            btnDelete.Tag = cartItem;
            btnDelete.Click += btnDelete_Click;

            Label lblName = new Label();
            lblName.Location = new Point(74, 10);
            lblName.Size = new Size(470, 28);
            lblName.Text = cartItem.DisplayName;
            lblName.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblName.ForeColor = Color.White;
            lblName.BackColor = Color.Transparent;
            lblName.AutoEllipsis = true;

            Label lblInfo = new Label();
            lblInfo.Location = new Point(76, 39);
            lblInfo.Size = new Size(470, 22);
            lblInfo.Text = (cartItem.AddOnText.Length > 0 ? cartItem.AddOnText + "   •   " : "") + Theme.Money(cartItem.UnitPrice) + " each";
            lblInfo.Font = new Font("Segoe UI", 9.5F);
            lblInfo.ForeColor = Theme.Tan;
            lblInfo.BackColor = Color.Transparent;
            lblInfo.AutoEllipsis = true;

            Label lblLinePrice = new Label();
            lblLinePrice.Location = new Point(548, 22);
            lblLinePrice.Size = new Size(130, 28);
            lblLinePrice.Text = Theme.Money(cartItem.LineTotal);
            lblLinePrice.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblLinePrice.ForeColor = Color.White;
            lblLinePrice.BackColor = Color.Transparent;
            lblLinePrice.TextAlign = ContentAlignment.MiddleRight;

            RoundedButton btnMinus = CircleButton("−", new Point(692, 15), cartItem);
            btnMinus.Click += btnMinus_Click;

            Label lblQty = new Label();
            lblQty.Location = new Point(736, 15);
            lblQty.Size = new Size(44, 42);
            lblQty.Text = cartItem.Quantity.ToString();
            lblQty.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblQty.ForeColor = Color.White;
            lblQty.BackColor = Color.Transparent;
            lblQty.TextAlign = ContentAlignment.MiddleCenter;

            RoundedButton btnPlus = CircleButton("+", new Point(782, 15), cartItem);
            btnPlus.Click += btnPlus_Click;

            row.Controls.Add(btnDelete);
            row.Controls.Add(lblName);
            row.Controls.Add(lblInfo);
            row.Controls.Add(lblLinePrice);
            row.Controls.Add(btnMinus);
            row.Controls.Add(lblQty);
            row.Controls.Add(btnPlus);
            return row;
        }

        private RoundedButton CircleButton(string text, Point location, CartItem cartItem)
        {
            RoundedButton button = new RoundedButton();
            button.Text = text;
            button.Location = location;
            button.Size = new Size(42, 42);
            button.Radius = 21;
            button.FillColor = Theme.Tan;
            button.ForeColor = Theme.Dark;
            button.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            button.Tag = cartItem;
            return button;
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            CartItem cartItem = (CartItem)((Control)sender).Tag;
            if (cartItem.Quantity < 20) cartItem.Quantity++;
            BuildRows();
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            CartItem cartItem = (CartItem)((Control)sender).Tag;
            if (cartItem.Quantity > 1)
            {
                cartItem.Quantity--;
                BuildRows();
                return;
            }
            RemoveItem(cartItem);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            RemoveItem((CartItem)((Control)sender).Tag);
        }

        private void RemoveItem(CartItem cartItem)
        {
            DialogResult answer = MessageBox.Show(this, "Remove " + cartItem.DisplayName + " from your cart?", "Remove Item",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;
            Session.Cart.Remove(cartItem);
            BuildRows();
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            Nav.Open(new MenuForm(), this);
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            if (Session.Cart.Count == 0)
            {
                MessageBox.Show(this, "Your cart is empty.", "Check Out", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Nav.Open(new PaymentForm(), this);
        }
    }
}
