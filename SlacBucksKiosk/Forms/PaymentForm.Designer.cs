namespace SlacBucksKiosk
{
    partial class PaymentForm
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
            this.btnBackToCart = new SlacBucksKiosk.RoundedButton();
            this.pnlBrand = new SlacBucksKiosk.RoundedPanel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblShopName = new System.Windows.Forms.Label();
            this.lblTagline = new System.Windows.Forms.Label();
            this.pnlPrompt = new SlacBucksKiosk.RoundedPanel();
            this.lblPayPrompt = new System.Windows.Forms.Label();
            this.lblAmountDue = new System.Windows.Forms.Label();
            this.pnlCash = new SlacBucksKiosk.RoundedPanel();
            this.picCashIcon = new System.Windows.Forms.PictureBox();
            this.btnCash = new SlacBucksKiosk.RoundedButton();
            this.pnlCard = new SlacBucksKiosk.RoundedPanel();
            this.picCardIcon = new System.Windows.Forms.PictureBox();
            this.btnCard = new SlacBucksKiosk.RoundedButton();
            this.btnProceedPayment = new SlacBucksKiosk.RoundedButton();
            this.pnlBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlPrompt.SuspendLayout();
            this.pnlCash.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCashIcon)).BeginInit();
            this.pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCardIcon)).BeginInit();
            this.SuspendLayout();

            this.btnBackToCart.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.btnBackToCart.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btnBackToCart.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnBackToCart.Location = new System.Drawing.Point(40, 35);
            this.btnBackToCart.Name = "btnBackToCart";
            this.btnBackToCart.Radius = 29;
            this.btnBackToCart.Size = new System.Drawing.Size(240, 58);
            this.btnBackToCart.TabIndex = 3;
            this.btnBackToCart.Text = "←  Back to Cart";
            this.btnBackToCart.Click += new System.EventHandler(this.btnBackToCart_Click);

            this.pnlBrand.Controls.Add(this.lblTagline);
            this.pnlBrand.Controls.Add(this.lblShopName);
            this.pnlBrand.Controls.Add(this.picLogo);
            this.pnlBrand.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.pnlBrand.Location = new System.Drawing.Point(700, 20);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Radius = 30;
            this.pnlBrand.Size = new System.Drawing.Size(540, 140);

            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(25, 15);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(110, 110);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;

            this.lblShopName.BackColor = System.Drawing.Color.Transparent;
            this.lblShopName.Font = new System.Drawing.Font("Georgia", 28F, System.Drawing.FontStyle.Bold);
            this.lblShopName.ForeColor = System.Drawing.Color.White;
            this.lblShopName.Location = new System.Drawing.Point(145, 20);
            this.lblShopName.Name = "lblShopName";
            this.lblShopName.Size = new System.Drawing.Size(380, 58);
            this.lblShopName.Text = "SLAC BUCKS";
            this.lblShopName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblTagline.BackColor = System.Drawing.Color.Transparent;
            this.lblTagline.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblTagline.ForeColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.lblTagline.Location = new System.Drawing.Point(150, 80);
            this.lblTagline.Name = "lblTagline";
            this.lblTagline.Size = new System.Drawing.Size(375, 28);
            this.lblTagline.Text = "COFFEE • DESSERTS • GOOD VIBES";

            this.pnlPrompt.Controls.Add(this.lblPayPrompt);
            this.pnlPrompt.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.pnlPrompt.Location = new System.Drawing.Point(340, 180);
            this.pnlPrompt.Name = "pnlPrompt";
            this.pnlPrompt.Radius = 38;
            this.pnlPrompt.Size = new System.Drawing.Size(600, 76);

            this.lblPayPrompt.BackColor = System.Drawing.Color.Transparent;
            this.lblPayPrompt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPayPrompt.Font = new System.Drawing.Font("Segoe UI", 22F);
            this.lblPayPrompt.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblPayPrompt.Name = "lblPayPrompt";
            this.lblPayPrompt.Text = "How would you like to pay?";
            this.lblPayPrompt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblAmountDue.BackColor = System.Drawing.Color.Transparent;
            this.lblAmountDue.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblAmountDue.ForeColor = System.Drawing.Color.White;
            this.lblAmountDue.Location = new System.Drawing.Point(270, 262);
            this.lblAmountDue.Name = "lblAmountDue";
            this.lblAmountDue.Size = new System.Drawing.Size(740, 38);
            this.lblAmountDue.Text = "Amount Due:";
            this.lblAmountDue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlCash.Controls.Add(this.btnCash);
            this.pnlCash.Controls.Add(this.picCashIcon);
            this.pnlCash.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCash.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.pnlCash.Location = new System.Drawing.Point(270, 310);
            this.pnlCash.Name = "pnlCash";
            this.pnlCash.Radius = 36;
            this.pnlCash.Size = new System.Drawing.Size(340, 290);
            this.pnlCash.Click += new System.EventHandler(this.btnCash_Click);

            this.picCashIcon.BackColor = System.Drawing.Color.Transparent;
            this.picCashIcon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picCashIcon.Location = new System.Drawing.Point(95, 22);
            this.picCashIcon.Name = "picCashIcon";
            this.picCashIcon.Size = new System.Drawing.Size(150, 150);
            this.picCashIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCashIcon.TabStop = false;
            this.picCashIcon.Click += new System.EventHandler(this.btnCash_Click);

            this.btnCash.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.btnCash.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.btnCash.ForeColor = System.Drawing.Color.Black;
            this.btnCash.Location = new System.Drawing.Point(20, 190);
            this.btnCash.Name = "btnCash";
            this.btnCash.Size = new System.Drawing.Size(300, 78);
            this.btnCash.TabIndex = 0;
            this.btnCash.Text = "CASH";
            this.btnCash.Click += new System.EventHandler(this.btnCash_Click);

            this.pnlCard.Controls.Add(this.btnCard);
            this.pnlCard.Controls.Add(this.picCardIcon);
            this.pnlCard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlCard.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.pnlCard.Location = new System.Drawing.Point(670, 310);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Radius = 36;
            this.pnlCard.Size = new System.Drawing.Size(340, 290);
            this.pnlCard.Click += new System.EventHandler(this.btnCard_Click);

            this.picCardIcon.BackColor = System.Drawing.Color.Transparent;
            this.picCardIcon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picCardIcon.Location = new System.Drawing.Point(95, 22);
            this.picCardIcon.Name = "picCardIcon";
            this.picCardIcon.Size = new System.Drawing.Size(150, 150);
            this.picCardIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCardIcon.TabStop = false;
            this.picCardIcon.Click += new System.EventHandler(this.btnCard_Click);

            this.btnCard.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.btnCard.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.btnCard.ForeColor = System.Drawing.Color.Black;
            this.btnCard.Location = new System.Drawing.Point(10, 190);
            this.btnCard.Name = "btnCard";
            this.btnCard.Size = new System.Drawing.Size(320, 78);
            this.btnCard.TabIndex = 1;
            this.btnCard.Text = "CREDIT / DEBIT CARD";
            this.btnCard.Click += new System.EventHandler(this.btnCard_Click);

            this.btnProceedPayment.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.btnProceedPayment.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.btnProceedPayment.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnProceedPayment.Location = new System.Drawing.Point(390, 622);
            this.btnProceedPayment.Name = "btnProceedPayment";
            this.btnProceedPayment.Radius = 31;
            this.btnProceedPayment.Size = new System.Drawing.Size(500, 62);
            this.btnProceedPayment.TabIndex = 2;
            this.btnProceedPayment.Text = "Proceed to Payment  →";
            this.btnProceedPayment.Click += new System.EventHandler(this.btnProceedPayment_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.btnProceedPayment);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.pnlCash);
            this.Controls.Add(this.lblAmountDue);
            this.Controls.Add(this.pnlPrompt);
            this.Controls.Add(this.pnlBrand);
            this.Controls.Add(this.btnBackToCart);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "PaymentForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SLAC BUCKS Kiosk - Payment";
            this.Load += new System.EventHandler(this.PaymentForm_Load);
            this.pnlBrand.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlPrompt.ResumeLayout(false);
            this.pnlCash.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCashIcon)).EndInit();
            this.pnlCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCardIcon)).EndInit();
            this.ResumeLayout(false);
        }

        private SlacBucksKiosk.RoundedButton btnBackToCart;
        private SlacBucksKiosk.RoundedPanel pnlBrand;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblShopName;
        private System.Windows.Forms.Label lblTagline;
        private SlacBucksKiosk.RoundedPanel pnlPrompt;
        private System.Windows.Forms.Label lblPayPrompt;
        private System.Windows.Forms.Label lblAmountDue;
        private SlacBucksKiosk.RoundedPanel pnlCash;
        private System.Windows.Forms.PictureBox picCashIcon;
        private SlacBucksKiosk.RoundedButton btnCash;
        private SlacBucksKiosk.RoundedPanel pnlCard;
        private System.Windows.Forms.PictureBox picCardIcon;
        private SlacBucksKiosk.RoundedButton btnCard;
        private SlacBucksKiosk.RoundedButton btnProceedPayment;
    }
}
