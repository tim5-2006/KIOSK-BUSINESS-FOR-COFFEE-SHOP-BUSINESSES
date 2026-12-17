using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public partial class ReportsForm : Form
    {
        private string period = "Monthly";
        private bool loading;

        public ReportsForm()
        {
            InitializeComponent();
            Theme.StyleGrid(dgvReport);
            btnDaily.Tag = "Daily";
            btnWeekly.Tag = "Weekly";
            btnMonthly.Tag = "Monthly";
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            AdminNav.ApplyHeader(this, picLogo, lblShopName, lblPageTitle, lblUser);
            loading = true;
            cboReportType.Items.AddRange(new object[] { "Sales Transactions", "Best-Selling Items", "Audit Log" });
            cboReportType.SelectedIndex = 0;
            loading = false;
            SetPeriod("Monthly");
        }

        private static DateTime StartOfWeek(DateTime day)
        {
            int diff = ((int)day.DayOfWeek + 6) % 7;
            return day.Date.AddDays(-diff);
        }

        private void FilterButton_Click(object sender, EventArgs e)
        {
            SetPeriod((string)((Control)sender).Tag);
        }

        private void SetPeriod(string newPeriod)
        {
            period = newPeriod;
            btnDaily.Selected = period == "Daily";
            btnWeekly.Selected = period == "Weekly";
            btnMonthly.Selected = period == "Monthly";

            DateTime today = DateTime.Today;
            if (period == "Daily") dtpFrom.Value = today.AddDays(-7);
            else if (period == "Weekly") dtpFrom.Value = StartOfWeek(today).AddDays(-7 * 7);
            else dtpFrom.Value = new DateTime(today.Year, today.Month, 1).AddMonths(-7);
            dtpTo.Value = today;
            GenerateReport();
        }

        private void cboReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!loading) GenerateReport();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            GenerateReport();
        }

        private void GenerateReport()
        {
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date.AddDays(1);
            if (from >= to)
            {
                MessageBox.Show(this, "The From date must be on or before the To date.", "Reports",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<Order> orders = DataStore.Orders.Where(o => o.Date >= from && o.Date < to).OrderBy(o => o.Date).ToList();
            List<Order> valid = orders.Where(o => o.Status != OrderStatus.Cancelled).ToList();

            DrawChart(valid, from, to);

            string type = cboReportType.SelectedItem as string ?? "Sales Transactions";
            if (type == "Best-Selling Items") ShowBestSellers(valid);
            else if (type == "Audit Log") ShowAudit(from, to);
            else ShowTransactions(orders);

            decimal revenue = valid.Sum(o => o.Total);
            decimal average = valid.Count == 0 ? 0 : revenue / valid.Count;
            int cancelled = orders.Count - valid.Count;
            lblSummary.Text = "Orders: " + valid.Count.ToString("#,##0") + "      Revenue: " + Theme.Money(revenue) +
                              "      Average per order: " + Theme.Money(average) + "      Cancelled: " + cancelled;
        }

        private void DrawChart(List<Order> valid, DateTime from, DateTime to)
        {
            List<string> labels = new List<string>();
            List<double> values = new List<double>();
            DateTime start;
            if (period == "Daily") start = from;
            else if (period == "Weekly") start = StartOfWeek(from);
            else start = new DateTime(from.Year, from.Month, 1);

            while (start < to)
            {
                DateTime next = period == "Daily" ? start.AddDays(1) : period == "Weekly" ? start.AddDays(7) : start.AddMonths(1);
                DateTime bucketStart = start;
                labels.Add(period == "Daily" ? start.ToString("MMM d") : period == "Weekly" ? "Wk " + start.ToString("MMM d") : start.ToString("MMM yy"));
                values.Add((double)valid.Where(o => o.Date >= bucketStart && o.Date < next).Sum(o => o.Total));
                start = next;
            }
            if (labels.Count > 31)
            {
                labels = labels.Skip(labels.Count - 31).ToList();
                values = values.Skip(values.Count - 31).ToList();
            }
            chartReports.Title = period + " Sales (" + Theme.Peso + ")";
            chartReports.SetData(labels.ToArray(), values.ToArray());
        }

        private void SetColumns(params string[] headers)
        {
            dgvReport.Columns.Clear();
            foreach (string header in headers)
            {
                dgvReport.Columns.Add("col" + header.Replace(" ", "").Replace("#", "No").Replace("&", ""), header);
            }
        }

        private void ShowTransactions(List<Order> orders)
        {
            SetColumns("Order #", "Date & Time", "Dining", "Payment", "Status", "Items", "Total");
            dgvReport.Columns[1].FillWeight = 190;
            dgvReport.Columns[5].FillWeight = 60;
            foreach (Order o in orders.OrderByDescending(o => o.Date))
            {
                dgvReport.Rows.Add(o.OrderNo, o.Date.ToString("yyyy-MM-dd hh:mm tt"), o.DiningType, o.PaymentMethod, o.Status, o.ItemCount, Theme.Money(o.Total));
            }
        }

        private void ShowBestSellers(List<Order> valid)
        {
            SetColumns("Rank", "Item", "Category", "Qty Sold", "Revenue");
            var groups = valid.SelectMany(o => o.Lines)
                .GroupBy(l => l.Name)
                .Select(g => new { Name = g.Key, Qty = g.Sum(l => l.Quantity), Revenue = g.Sum(l => l.LineTotal), Id = g.First().MenuItemId })
                .OrderByDescending(g => g.Qty)
                .ToList();
            int rank = 1;
            foreach (var g in groups)
            {
                MenuItem item = DataStore.FindMenuItem(g.Id);
                dgvReport.Rows.Add(rank++, g.Name, item == null ? "-" : item.Category, g.Qty, Theme.Money(g.Revenue));
            }
        }

        private void ShowAudit(DateTime from, DateTime to)
        {
            SetColumns("Date & Time", "User", "Action");
            dgvReport.Columns[2].FillWeight = 300;
            foreach (AuditEntry entry in DataStore.Audit.Where(a => a.Time >= from && a.Time < to).OrderByDescending(a => a.Time))
            {
                dgvReport.Rows.Add(entry.Time.ToString("yyyy-MM-dd hh:mm:ss tt"), entry.Username, entry.Action);
            }
        }

        private static string Csv(object value)
        {
            string text = value == null ? "" : value.ToString();
            if (text.Contains(",") || text.Contains("\"") || text.Contains("\n"))
            {
                text = "\"" + text.Replace("\"", "\"\"") + "\"";
            }
            return text;
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show(this, "There is nothing to export for this period.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV file (*.csv)|*.csv";
                dialog.FileName = (cboReportType.SelectedItem as string ?? "Report").Replace(" ", "") + "_" +
                                  dtpFrom.Value.ToString("yyyyMMdd") + "-" + dtpTo.Value.ToString("yyyyMMdd") + ".csv";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                StringBuilder sb = new StringBuilder();
                sb.AppendLine(string.Join(",", dgvReport.Columns.Cast<DataGridViewColumn>().Select(c => Csv(c.HeaderText)).ToArray()));
                foreach (DataGridViewRow row in dgvReport.Rows)
                {
                    sb.AppendLine(string.Join(",", row.Cells.Cast<DataGridViewCell>().Select(c => Csv(c.Value)).ToArray()));
                }
                File.WriteAllText(dialog.FileName, sb.ToString().Replace(Theme.Peso, "PHP"), Encoding.UTF8);
                DataStore.Log(Session.UserName, "Exported report: " + Path.GetFileName(dialog.FileName));
                MessageBox.Show(this, "Report saved to:\n" + dialog.FileName, "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
