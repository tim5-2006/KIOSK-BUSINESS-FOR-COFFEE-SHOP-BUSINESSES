using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public partial class InventoryForm : Form
    {
        private bool loading;

        public InventoryForm()
        {
            InitializeComponent();
            Theme.StyleGrid(dgvInventory);
        }

        private void InventoryForm_Load(object sender, EventArgs e)
        {
            AdminNav.ApplyHeader(this, picLogo, lblShopName, lblPageTitle, lblUser);
            loading = true;
            cboCategory.Items.Add("All Categories");
            cboCategory.Items.AddRange(InventoryCategories.All);
            cboCategory.SelectedIndex = 0;
            cboItemCategory.Items.AddRange(InventoryCategories.All);
            cboItemCategory.SelectedIndex = 0;
            loading = false;

            bool canEdit = Session.CanEdit;
            grpAdjust.Enabled = canEdit;
            grpSupply.Enabled = canEdit;
            if (!canEdit) grpAdjust.Text = "Update Stock (view only - admin permission is off)";

            LoadGrid(null);
        }

        private InventoryItem SelectedItem
        {
            get
            {
                if (dgvInventory.SelectedRows.Count == 0) return null;
                return dgvInventory.SelectedRows[0].Tag as InventoryItem;
            }
        }

        private void LoadGrid(InventoryItem keep)
        {
            string search = txtSearch.Text.Trim().ToLower();
            string category = cboCategory.SelectedIndex <= 0 ? null : (string)cboCategory.SelectedItem;

            List<InventoryItem> items = DataStore.Inventory
                .Where(i => search.Length == 0 || i.Name.ToLower().Contains(search))
                .Where(i => category == null || i.Category == category)
                .Where(i => !chkLowOnly.Checked || i.Stock <= i.ReorderLevel)
                .OrderBy(i => i.Stock > i.ReorderLevel)
                .ThenBy(i => i.Category)
                .ThenBy(i => i.Name)
                .ToList();

            loading = true;
            dgvInventory.Rows.Clear();
            foreach (InventoryItem item in items)
            {
                int index = dgvInventory.Rows.Add(item.Name, item.Category, item.Stock.ToString("#,##0.##"), item.Unit,
                    item.ReorderLevel.ToString("#,##0.##"), item.Status);
                dgvInventory.Rows[index].Tag = item;
            }
            dgvInventory.ClearSelection();
            if (keep != null)
            {
                foreach (DataGridViewRow row in dgvInventory.Rows)
                {
                    if (row.Tag == keep)
                    {
                        row.Selected = true;
                        dgvInventory.FirstDisplayedScrollingRowIndex = row.Index;
                        break;
                    }
                }
            }
            loading = false;

            int low = DataStore.LowStockCount();
            lblLowStock.Text = low == 0 ? "All items are in stock" : "⚠ " + low + " item(s) need restocking";
            lblLowStock.ForeColor = low == 0 ? Theme.Good : Theme.Warn;
            ShowSelected();
        }

        private void ShowSelected()
        {
            InventoryItem item = SelectedItem;
            if (item == null)
            {
                lblSelected.Text = "Selected: (none)";
                lblCurrentStock.Text = "Click an item in the table to update it.";
                return;
            }
            lblSelected.Text = "Selected: " + item.Name;
            lblCurrentStock.Text = "Current stock: " + item.Stock.ToString("#,##0.##") + " " + item.Unit + "   •   " + item.Status;
            nudReorder.Value = Math.Min(nudReorder.Maximum, item.ReorderLevel);
        }

        private void dgvInventory_SelectionChanged(object sender, EventArgs e)
        {
            if (!loading) ShowSelected();
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            if (!loading) LoadGrid(SelectedItem);
        }

        private void dgvInventory_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colStatus.Index || e.Value == null) return;
            e.PaintBackground(e.CellBounds, true);

            string status = e.Value.ToString();
            Color badge = status == "In Stock" ? Theme.Good : status == "Low Stock" ? Theme.Warn : Color.FromArgb(110, 20, 20);
            Size textSize = TextRenderer.MeasureText(status, e.CellStyle.Font);
            Rectangle pill = new Rectangle(
                e.CellBounds.Left + (e.CellBounds.Width - textSize.Width - 20) / 2,
                e.CellBounds.Top + 5,
                textSize.Width + 20,
                e.CellBounds.Height - 10);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = Icons.Round(pill, pill.Height / 2f))
            using (SolidBrush brush = new SolidBrush(badge))
            {
                e.Graphics.FillPath(brush, path);
            }
            TextRenderer.DrawText(e.Graphics, status, e.CellStyle.Font, pill, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            e.Handled = true;
        }

        private InventoryItem RequireSelection()
        {
            InventoryItem item = SelectedItem;
            if (item == null)
            {
                MessageBox.Show(this, "Please select an item in the table first.", "Inventory",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            return item;
        }

        private void SetStock(InventoryItem item, decimal newStock, string reason)
        {
            decimal old = item.Stock;
            item.Stock = newStock;
            DataStore.SaveInventory();
            DataStore.Log(Session.UserName, "Inventory: " + item.Name + " " + old.ToString("0.##") + " -> " +
                newStock.ToString("0.##") + " " + item.Unit + " (" + reason + ")");
            LoadGrid(item);
        }

        private void btnAddStock_Click(object sender, EventArgs e)
        {
            InventoryItem item = RequireSelection();
            if (item == null) return;
            if (nudAdjust.Value <= 0)
            {
                MessageBox.Show(this, "Enter the quantity to add.", "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            SetStock(item, item.Stock + nudAdjust.Value, "restock");
        }

        private void btnDeduct_Click(object sender, EventArgs e)
        {
            InventoryItem item = RequireSelection();
            if (item == null) return;
            if (nudAdjust.Value <= 0)
            {
                MessageBox.Show(this, "Enter the quantity to deduct.", "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (nudAdjust.Value > item.Stock)
            {
                MessageBox.Show(this, "You can't deduct more than the current stock (" + item.Stock.ToString("0.##") + " " + item.Unit + ").",
                    "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SetStock(item, item.Stock - nudAdjust.Value, "used / waste");
        }

        private void btnSetStock_Click(object sender, EventArgs e)
        {
            InventoryItem item = RequireSelection();
            if (item == null) return;
            DialogResult answer = MessageBox.Show(this, "Set the stock of " + item.Name + " to exactly " + nudAdjust.Value.ToString("0.##") + " " + item.Unit + "?",
                "Set Exact Count", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;
            SetStock(item, nudAdjust.Value, "stock count");
        }

        private void btnSaveReorder_Click(object sender, EventArgs e)
        {
            InventoryItem item = RequireSelection();
            if (item == null) return;
            item.ReorderLevel = nudReorder.Value;
            DataStore.SaveInventory();
            DataStore.Log(Session.UserName, "Inventory: reorder level of " + item.Name + " set to " + item.ReorderLevel.ToString("0.##") + " " + item.Unit);
            LoadGrid(item);
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            string name = txtItemName.Text.Trim();
            string unit = txtUnit.Text.Trim();
            if (name.Length == 0 || unit.Length == 0)
            {
                MessageBox.Show(this, "Please enter the item name and unit (for example: pcs, g, ml).", "Add Item",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (DataStore.FindInventory(name) != null)
            {
                MessageBox.Show(this, "\"" + name + "\" is already in the inventory.", "Add Item",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            InventoryItem item = new InventoryItem
            {
                Id = DataStore.NextInventoryId(),
                Name = name,
                Category = (string)cboItemCategory.SelectedItem,
                Unit = unit,
                Stock = nudAdjust.Value,
                ReorderLevel = nudReorder.Value
            };
            DataStore.Inventory.Add(item);
            DataStore.SaveInventory();
            DataStore.Log(Session.UserName, "Inventory: added " + name + " (" + item.Stock.ToString("0.##") + " " + unit + ")");
            txtItemName.Clear();
            txtUnit.Clear();
            LoadGrid(item);
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            InventoryItem item = RequireSelection();
            if (item == null) return;
            int usedBy = DataStore.Menu.Count(m => DataStore.RecipeFor(m, "Regular").ContainsKey(item.Name));
            string message = "Remove " + item.Name + " from the inventory?";
            if (usedBy > 0) message += "\n\nIt is used in " + usedBy + " menu recipe(s). Those items will no longer track this supply.";
            DialogResult answer = MessageBox.Show(this, message, "Remove Item", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;
            DataStore.Inventory.Remove(item);
            DataStore.SaveInventory();
            DataStore.Log(Session.UserName, "Inventory: removed " + item.Name);
            LoadGrid(null);
        }
    }
}
