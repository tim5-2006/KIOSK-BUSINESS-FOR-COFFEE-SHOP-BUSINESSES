using System;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace SlacBucksKiosk
{
    public partial class ConfirmationForm : Form
    {
        private Order order;
        private int secondsLeft;

        public ConfirmationForm()
        {
            InitializeComponent();
            Theme.ApplyBackdrop(this);
            picCheckIcon.Image = Icons.Check(picCheckIcon.Width);
            picCoffee.Image = Icons.BigCup(picCoffee.Width, picCoffee.Height);
        }

        private void ConfirmationForm_Load(object sender, EventArgs e)
        {
            order = Session.LastOrder;
            if (order == null)
            {
                BeginInvoke(new Action(GoToWelcome));
                return;
            }

            lblThankYou.Text = "Thank you for choosing " + DataStore.Settings.ShopName.ToUpper() + "!";
            lblOrderNo.Text = "Order #" + order.OrderNo;
            lblDetails.Text = order.DiningType + "   •   " + (order.PaymentMethod == "Card" ? "Credit / Debit Card" : "Cash") +
                              "   •   " + Theme.Money(order.Total);
            lblPayNote.Text = order.PaymentMethod == "Cash"
                ? "Please pay at the counter, then wait for your order number to be called."
                : "Payment received. Please wait for your order number to be called.";
            printDocReceipt.DocumentName = "Receipt #" + order.OrderNo;

            if (DataStore.Settings.AutoPrint) PrintDirect();

            secondsLeft = Math.Max(5, DataStore.Settings.ResetSeconds);
            ShowCountdown();
            tmrReset.Start();
        }

        private void PrintDirect()
        {
            try
            {
                printDocReceipt.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "The receipt could not be printed: " + ex.Message, "Printer",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void printDocReceipt_PrintPage(object sender, PrintPageEventArgs e)
        {
            ReceiptPrinter.Draw(e.Graphics, e.MarginBounds, order);
            e.HasMorePages = false;
        }

        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            tmrReset.Stop();
            try
            {
                printPreviewReceipt.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "The receipt could not be shown: " + ex.Message, "Printer",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            secondsLeft = Math.Max(5, DataStore.Settings.ResetSeconds);
            ShowCountdown();
            tmrReset.Start();
        }

        private void ShowCountdown()
        {
            lblReset.Text = "Returning to the welcome screen in " + secondsLeft + " second" + (secondsLeft == 1 ? "" : "s") + "...";
        }

        private void tmrReset_Tick(object sender, EventArgs e)
        {
            secondsLeft--;
            ShowCountdown();
            if (secondsLeft <= 0) GoToWelcome();
        }

        private void btnNewOrder_Click(object sender, EventArgs e)
        {
            GoToWelcome();
        }

        private void GoToWelcome()
        {
            tmrReset.Stop();
            Session.ResetOrder();
            Nav.Open(new WelcomeForm(), this);
        }

        private void ConfirmationForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            tmrReset.Stop();
        }
    }
}
