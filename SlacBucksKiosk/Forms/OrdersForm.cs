using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public partial class OrdersForm : Form
    {
        private bool loading;

        public OrdersForm()
        {
            InitializeComponent();
            Theme.StyleGrid(dgvOrders);
            Theme.StyleGrid(dgvOrderLines);
        }

        private void OrdersForm_Load(object sender, EventArgs e)
        {
            AdminNav.ApplyHeader(this, picLogo, lblShopName, lblPageTitle, lblUser);
            loading = true;
            cboStatus.Items.AddRange(new object[] { "All", OrderStatus.Pending, OrderStatus.Preparing, OrderStatus.Ready, OrderStatus.Completed, OrderStatus.Cancelled });
            cboStatus.SelectedIndex = 0;
            dtpOrderDate.Value = DateTime.Today;
            loading = false;

            bool canEdit = Session.CanEdit;
            btnPreparing.Enabled = canEdit;
            btnReady.Enabled = canEdit;
            btnCompleted.Enabled = canEdit;
            btnCancelOrder.Enabled = canEdit;
            if (!canEdit) lblSelectedOrder.Text = "View only - admin permission is turned off";

            LoadOrders();
            tmrRefresh.Start();
        }

        private Order SelectedOrder
        {
            get
            {
                if (dgvOrders.SelectedRows.Count == 0) return null;
                return dgvOrders.SelectedRows[0].Tag as Order;
            }
        }

        private void LoadOrders()
        {
            Order selected = SelectedOrder;
            int keepNumber = selected == null ? -1 : selected.OrderNo;
            string status = cboStatus.SelectedItem as string ?? "All";
            DateTime day = dtpOrderDate.Value.Date;
            dtpOrderDate.Enabled = !chkAllDates.Checked;

            List<Order> list = DataStore.Orders
                .Where(o => chkAllDates.Checked || o.Date.Date == day)
                .Where(o => status == "All" || o.Status == status)
                .OrderByDescending(o => o.Date)
                .Take(500)
                .ToList();

            loading = true;
            dgvOrders.Rows.Clear();
            foreach (Order o in list)
            {
                int index = dgvOrders.Rows.Add(
                    o.OrderNo,
                    o.Date.ToString("MMM dd, yyyy  hh:mm tt"),
                    o.DiningType,
                    (o.PaymentMethod == "Card" ? "Card" : "Cash") + " - " + o.PaymentStatus,
                    o.ItemCount,
                    o.Status,
                    Theme.Money(o.Total));
                dgvOrders.Rows[index].Tag = o;
            }
            dgvOrders.ClearSelection();
            foreach (DataGridViewRow row in dgvOrders.Rows)
            {
                if (((Order)row.Tag).OrderNo == keepNumber)
                {
                    row.Selected = true;
                    break;
                }
            }
            loading = false;

            decimal total = list.Where(o => o.Status != OrderStatus.Cancelled).Sum(o => o.Total);
            lblOrdersSummary.Text = list.Count + " order(s)  •  " + Theme.Money(total);
            ShowLines(SelectedOrder);
        }

        private void ShowLines(Order order)
        {
            dgvOrderLines.Rows.Clear();
            if (order == null)
            {
                if (Session.CanEdit) lblSelectedOrder.Text = "Select an order to see its items";
                return;
            }
            lblSelectedOrder.Text = "Order #" + order.OrderNo + "  •  " + order.Status + "  •  " + Theme.Money(order.Total);
            foreach (OrderLine line in order.Lines)
            {
                dgvOrderLines.Rows.Add(line.DisplayName, line.AddOnNames, line.Quantity, Theme.Money(line.UnitPrice), Theme.Money(line.LineTotal));
            }
        }

        private void dgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (loading) return;
            ShowLines(SelectedOrder);
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            if (loading) return;
            LoadOrders();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void tmrRefresh_Tick(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void ChangeStatus(string status)
        {
            Order order = SelectedOrder;
            if (order == null)
            {
                MessageBox.Show(this, "Please select an order first.", "Orders", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!Session.CanEdit)
            {
                MessageBox.Show(this, "Admin permission is turned off. Ask the Super Admin to turn it on.", "Orders",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (order.Status == OrderStatus.Cancelled)
            {
                MessageBox.Show(this, "This order was already cancelled.", "Orders", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (order.Status == status) return;
            if (status == OrderStatus.Cancelled)
            {
                DialogResult answer = MessageBox.Show(this, "Cancel order #" + order.OrderNo + "? The ingredients will be returned to inventory.",
                    "Cancel Order", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (answer != DialogResult.Yes) return;
            }
            DataStore.UpdateOrderStatus(order, status, Session.UserName);
            LoadOrders();
        }

        private void btnPreparing_Click(object sender, EventArgs e)
        {
            ChangeStatus(OrderStatus.Preparing);
        }

        private void btnReady_Click(object sender, EventArgs e)
        {
            ChangeStatus(OrderStatus.Ready);
        }

        private void btnCompleted_Click(object sender, EventArgs e)
        {
            ChangeStatus(OrderStatus.Completed);
        }

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            ChangeStatus(OrderStatus.Cancelled);
        }

        private void OrdersForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            tmrRefresh.Stop();
        }
    }
}
