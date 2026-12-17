namespace SlacBucksKiosk
{
    partial class ConfirmationForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlCard = new SlacBucksKiosk.RoundedPanel();
            this.picCheckIcon = new System.Windows.Forms.PictureBox();
            this.lblConfirmed = new System.Windows.Forms.Label();
            this.lblThankYou = new System.Windows.Forms.Label();
            this.lblOrderNo = new System.Windows.Forms.Label();
            this.lblDetails = new System.Windows.Forms.Label();
            this.lblPayNote = new System.Windows.Forms.Label();
            this.btnPrintReceipt = new SlacBucksKiosk.RoundedButton();
            this.btnNewOrder = new SlacBucksKiosk.RoundedButton();
            this.lblReset = new System.Windows.Forms.Label();
            this.picCoffee = new System.Windows.Forms.PictureBox();
            this.tmrReset = new System.Windows.Forms.Timer(this.components);
            this.printDocReceipt = new System.Drawing.Printing.PrintDocument();
            this.printPreviewReceipt = new System.Windows.Forms.PrintPreviewDialog();
            this.pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCheckIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCoffee)).BeginInit();
            this.SuspendLayout();

            this.pnlCard.Controls.Add(this.picCoffee);
            this.pnlCard.Controls.Add(this.lblReset);
            this.pnlCard.Controls.Add(this.btnNewOrder);
            this.pnlCard.Controls.Add(this.btnPrintReceipt);
            this.pnlCard.Controls.Add(this.lblPayNote);
            this.pnlCard.Controls.Add(this.lblDetails);
            this.pnlCard.Controls.Add(this.lblOrderNo);
            this.pnlCard.Controls.Add(this.lblThankYou);
            this.pnlCard.Controls.Add(this.lblConfirmed);
            this.pnlCard.Controls.Add(this.picCheckIcon);
            this.pnlCard.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.pnlCard.Location = new System.Drawing.Point(140, 50);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Radius = 40;
            this.pnlCard.Size = new System.Drawing.Size(1000, 620);

            this.picCheckIcon.BackColor = System.Drawing.Color.Transparent;
            this.picCheckIcon.Location = new System.Drawing.Point(440, 36);
            this.picCheckIcon.Name = "picCheckIcon";
            this.picCheckIcon.Size = new System.Drawing.Size(120, 120);
            this.picCheckIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCheckIcon.TabStop = false;

            this.lblConfirmed.BackColor = System.Drawing.Color.Transparent;
            this.lblConfirmed.Font = new System.Drawing.Font("Georgia", 44F, System.Drawing.FontStyle.Bold);
            this.lblConfirmed.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblConfirmed.Location = new System.Drawing.Point(50, 162);
            this.lblConfirmed.Name = "lblConfirmed";
            this.lblConfirmed.Size = new System.Drawing.Size(900, 90);
            this.lblConfirmed.Text = "Order Confirmed!";
            this.lblConfirmed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblThankYou.BackColor = System.Drawing.Color.Transparent;
            this.lblThankYou.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.lblThankYou.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblThankYou.Location = new System.Drawing.Point(50, 252);
            this.lblThankYou.Name = "lblThankYou";
            this.lblThankYou.Size = new System.Drawing.Size(900, 42);
            this.lblThankYou.Text = "Thank you for choosing SLAC BUCKS!";
            this.lblThankYou.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblOrderNo.BackColor = System.Drawing.Color.Transparent;
            this.lblOrderNo.Font = new System.Drawing.Font("Georgia", 28F, System.Drawing.FontStyle.Bold);
            this.lblOrderNo.ForeColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.lblOrderNo.Location = new System.Drawing.Point(50, 300);
            this.lblOrderNo.Name = "lblOrderNo";
            this.lblOrderNo.Size = new System.Drawing.Size(900, 56);
            this.lblOrderNo.Text = "Order #";
            this.lblOrderNo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblDetails.BackColor = System.Drawing.Color.Transparent;
            this.lblDetails.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblDetails.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblDetails.Location = new System.Drawing.Point(50, 358);
            this.lblDetails.Name = "lblDetails";
            this.lblDetails.Size = new System.Drawing.Size(900, 30);
            this.lblDetails.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblPayNote.BackColor = System.Drawing.Color.Transparent;
            this.lblPayNote.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblPayNote.ForeColor = System.Drawing.Color.FromArgb(110, 88, 76);
            this.lblPayNote.Location = new System.Drawing.Point(50, 390);
            this.lblPayNote.Name = "lblPayNote";
            this.lblPayNote.Size = new System.Drawing.Size(900, 30);
            this.lblPayNote.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.btnPrintReceipt.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnPrintReceipt.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btnPrintReceipt.ForeColor = System.Drawing.Color.White;
            this.btnPrintReceipt.Location = new System.Drawing.Point(230, 442);
            this.btnPrintReceipt.Name = "btnPrintReceipt";
            this.btnPrintReceipt.Radius = 32;
            this.btnPrintReceipt.Size = new System.Drawing.Size(260, 64);
            this.btnPrintReceipt.TabIndex = 0;
            this.btnPrintReceipt.Text = "Print Receipt";
            this.btnPrintReceipt.Click += new System.EventHandler(this.btnPrintReceipt_Click);

            this.btnNewOrder.FillColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.btnNewOrder.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btnNewOrder.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnNewOrder.Location = new System.Drawing.Point(510, 442);
            this.btnNewOrder.Name = "btnNewOrder";
            this.btnNewOrder.Radius = 32;
            this.btnNewOrder.Size = new System.Drawing.Size(260, 64);
            this.btnNewOrder.TabIndex = 1;
            this.btnNewOrder.Text = "Done";
            this.btnNewOrder.Click += new System.EventHandler(this.btnNewOrder_Click);

            this.lblReset.BackColor = System.Drawing.Color.Transparent;
            this.lblReset.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblReset.ForeColor = System.Drawing.Color.FromArgb(110, 88, 76);
            this.lblReset.Location = new System.Drawing.Point(50, 550);
            this.lblReset.Name = "lblReset";
            this.lblReset.Size = new System.Drawing.Size(720, 30);
            this.lblReset.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.picCoffee.BackColor = System.Drawing.Color.Transparent;
            this.picCoffee.Location = new System.Drawing.Point(790, 410);
            this.picCoffee.Name = "picCoffee";
            this.picCoffee.Size = new System.Drawing.Size(190, 190);
            this.picCoffee.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCoffee.TabStop = false;

            this.tmrReset.Interval = 1000;
            this.tmrReset.Tick += new System.EventHandler(this.tmrReset_Tick);

            this.printDocReceipt.DocumentName = "Receipt";
            this.printDocReceipt.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocReceipt_PrintPage);

            this.printPreviewReceipt.ClientSize = new System.Drawing.Size(500, 700);
            this.printPreviewReceipt.Document = this.printDocReceipt;
            this.printPreviewReceipt.Enabled = true;
            this.printPreviewReceipt.Name = "printPreviewReceipt";
            this.printPreviewReceipt.Visible = false;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlCard);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ConfirmationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SLAC BUCKS Kiosk - Order Confirmed";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ConfirmationForm_FormClosing);
            this.Load += new System.EventHandler(this.ConfirmationForm_Load);
            this.pnlCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCheckIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picCoffee)).EndInit();
            this.ResumeLayout(false);
        }

        private SlacBucksKiosk.RoundedPanel pnlCard;
        private System.Windows.Forms.PictureBox picCheckIcon;
        private System.Windows.Forms.Label lblConfirmed;
        private System.Windows.Forms.Label lblThankYou;
        private System.Windows.Forms.Label lblOrderNo;
        private System.Windows.Forms.Label lblDetails;
        private System.Windows.Forms.Label lblPayNote;
        private SlacBucksKiosk.RoundedButton btnPrintReceipt;
        private SlacBucksKiosk.RoundedButton btnNewOrder;
        private System.Windows.Forms.Label lblReset;
        private System.Windows.Forms.PictureBox picCoffee;
        private System.Windows.Forms.Timer tmrReset;
        private System.Drawing.Printing.PrintDocument printDocReceipt;
        private System.Windows.Forms.PrintPreviewDialog printPreviewReceipt;
    }
}
