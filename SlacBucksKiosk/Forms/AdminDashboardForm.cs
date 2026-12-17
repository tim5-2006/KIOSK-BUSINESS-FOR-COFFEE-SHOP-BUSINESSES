using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public partial class AdminDashboardForm : Form
    {
        public AdminDashboardForm()
        {
            InitializeComponent();
            picDaily.Image = Icons.MoneyBag(picDaily.Width);
            picWeekly.Image = Icons.Calendar(picWeekly.Width);
            picMonthly.Image = Icons.Growth(picMonthly.Width);
        }

        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {
            AdminNav.ApplyHeader(this, picLogo, lblShopName, lblPageTitle, lblUser);
            LoadStats();
            tmrRefresh.Start();
        }

        private void LoadStats()
        {
            DateTime today = DateTime.Today;
            DateTime tomorrow = today.AddDays(1);
            DateTime monthStart = new DateTime(today.Year, today.Month, 1);

            lblDailyIncome.Text = Theme.MoneyShort(DataStore.Income(today, tomorrow));
            lblWeeklyIncome.Text = Theme.MoneyShort(DataStore.Income(today.AddDays(-6), tomorrow));
            lblMonthlyIncome.Text = Theme.MoneyShort(DataStore.Income(monthStart, tomorrow));

            int ordersToday = DataStore.Orders.Count(o => o.Date >= today && o.Status != OrderStatus.Cancelled);
            int pending = DataStore.Orders.Count(o => o.Status == OrderStatus.Pending || o.Status == OrderStatus.Preparing);
            int lowStock = DataStore.LowStockCount();
            lblQuickStats.Text = "Orders today: " + ordersToday + "      •      Waiting to be served: " + pending +
                                 "      •      Low-stock items: " + lowStock;

            List<string> labels = new List<string>();
            List<double> values = new List<double>();
            for (int i = 11; i >= 0; i--)
            {
                DateTime start = monthStart.AddMonths(-i);
                labels.Add(start.ToString("MMM"));
                values.Add((double)(DataStore.Income(start, start.AddMonths(1)) / 1000m));
            }
            chartSales.Title = "Sales Overview  (" + Theme.Peso + " thousands, last 12 months)";
            chartSales.ValueFormat = "#,##0.#";
            chartSales.SetData(labels.ToArray(), values.ToArray());
        }

        private void tmrRefresh_Tick(object sender, EventArgs e)
        {
            LoadStats();
        }

        private void AdminDashboardForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            tmrRefresh.Stop();
        }
    }
}
