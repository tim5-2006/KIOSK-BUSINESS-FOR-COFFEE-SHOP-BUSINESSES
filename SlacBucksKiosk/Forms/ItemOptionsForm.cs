using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public partial class ItemOptionsForm : Form
    {
        private readonly MenuItem item;
        private readonly List<CheckBox> addOnBoxes = new List<CheckBox>();

        public CartItem Result { get; private set; }

        public ItemOptionsForm(MenuItem item)
        {
            InitializeComponent();
            this.item = item;
        }

        private void ItemOptionsForm_Load(object sender, EventArgs e)
        {
            picItem.Image = Icons.Product(item, picItem.Width);
            lblItemName.Text = item.Name;
            lblDescription.Text = item.Description;

            if (item.HasSizes)
            {
                rdoRegular.Text = "Regular - " + Theme.MoneyShort(item.RegularPrice);
                rdoUpsize.Text = "Upsize - " + Theme.MoneyShort(item.UpsizePrice);
                rdoRegular.Checked = true;

                foreach (MenuItem addOn in DataStore.Menu.Where(m => m.Category == Categories.AddOns && DataStore.CanMake(m)))
                {
                    CheckBox box = new CheckBox();
                    box.Text = addOn.Name + "  (+" + Theme.MoneyShort(addOn.RegularPrice) + ")";
                    box.Tag = addOn;
                    box.Size = new Size(218, 28);
                    box.Font = new Font("Segoe UI", 10F);
                    box.CheckedChanged += Option_Changed;
                    flpAddOns.Controls.Add(box);
                    addOnBoxes.Add(box);
                }
                if (addOnBoxes.Count == 0) grpAddOns.Visible = false;
            }
            else
            {
                grpSize.Visible = false;
                grpAddOns.Visible = false;
                ClientSize = new Size(ClientSize.Width, 150 + pnlFooter.Height);
            }
            UpdateTotal();
        }

        private CartItem BuildItem()
        {
            CartItem cartItem = new CartItem();
            cartItem.Item = item;
            cartItem.Size = item.HasSizes ? (rdoUpsize.Checked ? "Upsize" : "Regular") : "";
            cartItem.Quantity = (int)nudQty.Value;
            foreach (CheckBox box in addOnBoxes)
            {
                if (box.Checked) cartItem.AddOns.Add((MenuItem)box.Tag);
            }
            return cartItem;
        }

        private void UpdateTotal()
        {
            lblLineTotal.Text = "Total: " + Theme.Money(BuildItem().LineTotal);
        }

        private void Option_Changed(object sender, EventArgs e)
        {
            UpdateTotal();
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            Result = BuildItem();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
