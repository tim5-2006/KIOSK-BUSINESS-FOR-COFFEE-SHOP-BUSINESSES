using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public partial class MenuForm : Form
    {
        private readonly List<RoundedButton> categoryButtons = new List<RoundedButton>();

        public MenuForm()
        {
            InitializeComponent();
            Theme.ApplyBackdrop(this);
            picLogo.Image = Icons.Logo(picLogo.Width, Theme.Tan, Theme.Dark);

            btnHotDrinks.Tag = Categories.HotDrinks;
            btnIcedDrinks.Tag = Categories.IcedDrinks;
            btnCoffeeFrappe.Tag = Categories.CoffeeFrappe;
            btnCreamFrappe.Tag = Categories.CreamFrappe;
            btnPastries.Tag = Categories.Pastries;
            btnSandwiches.Tag = Categories.Sandwiches;
            btnCakes.Tag = Categories.Cakes;
            btnAddOns.Tag = Categories.AddOns;
            categoryButtons.AddRange(new[] { btnHotDrinks, btnIcedDrinks, btnCoffeeFrappe, btnCreamFrappe, btnPastries, btnSandwiches, btnCakes, btnAddOns });
        }

        private void MenuForm_Load(object sender, EventArgs e)
        {
            Theme.ApplyBrand(lblShopName, lblTagline);
            lblDining.Text = "Order type: " + Session.DiningType;
            LoadCategory(Session.LastCategory);
            UpdateCartSummary();
        }

        private void CategoryButton_Click(object sender, EventArgs e)
        {
            LoadCategory((string)((Control)sender).Tag);
        }

        private void LoadCategory(string category)
        {
            Session.LastCategory = category;
            foreach (RoundedButton button in categoryButtons)
            {
                button.Selected = (string)button.Tag == category;
            }
            lblCategoryTitle.Text = category;
            picCatIcon.Image = Icons.CategoryIcon(category, picCatIcon.Width);

            flpMenuItems.SuspendLayout();
            while (flpMenuItems.Controls.Count > 0)
            {
                Control old = flpMenuItems.Controls[0];
                flpMenuItems.Controls.RemoveAt(0);
                old.Dispose();
            }
            foreach (MenuItem item in DataStore.Menu.Where(m => m.Category == category && m.Available))
            {
                flpMenuItems.Controls.Add(CreateTile(item));
            }
            if (flpMenuItems.Controls.Count == 0)
            {
                Label empty = new Label();
                empty.Text = "No items are available in this category right now.";
                empty.Font = new Font("Segoe UI", 13F);
                empty.ForeColor = Theme.Muted;
                empty.Size = new Size(860, 60);
                empty.TextAlign = ContentAlignment.MiddleCenter;
                flpMenuItems.Controls.Add(empty);
            }
            flpMenuItems.ResumeLayout();
        }

        private Panel CreateTile(MenuItem item)
        {
            bool canMake = DataStore.CanMake(item);

            Panel tile = new Panel();
            tile.Size = new Size(160, 222);
            tile.Margin = new Padding(6);
            tile.BackColor = Theme.Tan;
            tile.Cursor = canMake ? Cursors.Hand : Cursors.No;
            tile.Tag = item;

            PictureBox picture = new PictureBox();
            picture.Location = new Point(10, 4);
            picture.Size = new Size(140, 140);
            picture.SizeMode = PictureBoxSizeMode.Zoom;
            picture.Image = Icons.Product(item, 140);
            picture.Cursor = tile.Cursor;
            picture.Tag = item;

            Label name = new Label();
            name.Location = new Point(0, 148);
            name.Size = new Size(160, 44);
            name.Text = item.Name;
            name.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            name.ForeColor = Theme.Ink;
            name.TextAlign = ContentAlignment.TopCenter;
            name.AutoEllipsis = true;
            name.Cursor = tile.Cursor;
            name.Tag = item;

            Label price = new Label();
            price.Location = new Point(0, 194);
            price.Size = new Size(160, 24);
            price.Font = new Font("Segoe UI", 10F);
            price.TextAlign = ContentAlignment.MiddleCenter;
            price.Cursor = tile.Cursor;
            price.Tag = item;
            if (!canMake)
            {
                price.Text = "SOLD OUT";
                price.ForeColor = Theme.Warn;
                price.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            }
            else if (item.HasSizes)
            {
                price.Text = "Reg " + Theme.MoneyShort(item.RegularPrice) + "  •  Up " + Theme.MoneyShort(item.UpsizePrice);
                price.ForeColor = Theme.Ink;
            }
            else
            {
                price.Text = Theme.MoneyShort(item.RegularPrice);
                price.ForeColor = Theme.Ink;
            }

            tile.Controls.Add(picture);
            tile.Controls.Add(name);
            tile.Controls.Add(price);

            tile.Click += MenuItem_Click;
            picture.Click += MenuItem_Click;
            name.Click += MenuItem_Click;
            price.Click += MenuItem_Click;
            return tile;
        }

        private void MenuItem_Click(object sender, EventArgs e)
        {
            MenuItem item = (MenuItem)((Control)sender).Tag;
            if (!DataStore.CanMake(item))
            {
                MessageBox.Show(this, "Sorry, " + item.Name + " is sold out right now.", "Sold Out",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (ItemOptionsForm options = new ItemOptionsForm(item))
            {
                if (options.ShowDialog(this) == DialogResult.OK && options.Result != null)
                {
                    Session.AddToCart(options.Result);
                    UpdateCartSummary();
                }
            }
        }

        private void UpdateCartSummary()
        {
            int count = Session.CartCount;
            if (count == 0)
            {
                lblCartSummary.Text = "Your cart is empty.\r\nTap an item to add it.";
                btnCart.Text = "CART";
            }
            else
            {
                lblCartSummary.Text = count + (count == 1 ? " item" : " items") + " in your cart\r\nTotal: " + Theme.Money(Session.CartTotal);
                btnCart.Text = "CART (" + count + ")";
            }
        }

        private void btnCart_Click(object sender, EventArgs e)
        {
            Nav.Open(new CartForm(), this);
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            if (Session.Cart.Count == 0)
            {
                MessageBox.Show(this, "Your cart is empty. Please add at least one item first.", "Payment",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Nav.Open(new PaymentForm(), this);
        }

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            if (Session.Cart.Count > 0)
            {
                DialogResult answer = MessageBox.Show(this, "Cancel this order and clear your cart?", "Cancel Order",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (answer != DialogResult.Yes) return;
            }
            Session.ResetOrder();
            Nav.Open(new WelcomeForm(), this);
        }
    }
}
