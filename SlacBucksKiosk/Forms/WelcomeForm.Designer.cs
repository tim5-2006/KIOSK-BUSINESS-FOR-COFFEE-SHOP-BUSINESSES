namespace SlacBucksKiosk
{
    partial class WelcomeForm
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
            this.picCoffeeCup = new System.Windows.Forms.PictureBox();
            this.pnlBrand = new SlacBucksKiosk.RoundedPanel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblShopName = new System.Windows.Forms.Label();
            this.lblTagline = new System.Windows.Forms.Label();
            this.lblHeadline = new System.Windows.Forms.Label();
            this.lblSubtext = new System.Windows.Forms.Label();
            this.btnTapToOrder = new SlacBucksKiosk.RoundedButton();
            this.lblUnavailable = new System.Windows.Forms.Label();
            this.lnkStaff = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.picCoffeeCup)).BeginInit();
            this.pnlBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            this.picCoffeeCup.BackColor = System.Drawing.Color.Transparent;
            this.picCoffeeCup.Location = new System.Drawing.Point(70, 110);
            this.picCoffeeCup.Name = "picCoffeeCup";
            this.picCoffeeCup.Size = new System.Drawing.Size(520, 520);
            this.picCoffeeCup.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCoffeeCup.TabStop = false;
            this.pnlBrand.Controls.Add(this.lblTagline);
            this.pnlBrand.Controls.Add(this.lblShopName);
            this.pnlBrand.Controls.Add(this.picLogo);
            this.pnlBrand.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.pnlBrand.Location = new System.Drawing.Point(660, 80);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Radius = 30;
            this.pnlBrand.Size = new System.Drawing.Size(540, 150);
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(25, 20);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(110, 110);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;
            this.lblShopName.BackColor = System.Drawing.Color.Transparent;
            this.lblShopName.Font = new System.Drawing.Font("Georgia", 30F, System.Drawing.FontStyle.Bold);
            this.lblShopName.ForeColor = System.Drawing.Color.White;
            this.lblShopName.Location = new System.Drawing.Point(145, 22);
            this.lblShopName.Name = "lblShopName";
            this.lblShopName.Size = new System.Drawing.Size(385, 62);
            this.lblShopName.Text = "SLAC BUCKS";
            this.lblShopName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTagline.BackColor = System.Drawing.Color.Transparent;
            this.lblTagline.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblTagline.ForeColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.lblTagline.Location = new System.Drawing.Point(150, 88);
            this.lblTagline.Name = "lblTagline";
            this.lblTagline.Size = new System.Drawing.Size(380, 28);
            this.lblTagline.Text = "COFFEE • DESSERTS • GOOD VIBES";
            this.lblHeadline.BackColor = System.Drawing.Color.Transparent;
            this.lblHeadline.Font = new System.Drawing.Font("Georgia", 40F, System.Drawing.FontStyle.Bold);
            this.lblHeadline.ForeColor = System.Drawing.Color.White;
            this.lblHeadline.Location = new System.Drawing.Point(656, 262);
            this.lblHeadline.Name = "lblHeadline";
            this.lblHeadline.Size = new System.Drawing.Size(590, 150);
            this.lblHeadline.Text = "Good Coffee.\r\nBetter Mood.";
            this.lblSubtext.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtext.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.lblSubtext.ForeColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.lblSubtext.Location = new System.Drawing.Point(664, 418);
            this.lblSubtext.Name = "lblSubtext";
            this.lblSubtext.Size = new System.Drawing.Size(560, 70);
            this.lblSubtext.Text = "Order now and Enjoy your favorite coffee and desserts!";
            this.btnTapToOrder.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.btnTapToOrder.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.btnTapToOrder.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnTapToOrder.Location = new System.Drawing.Point(664, 508);
            this.btnTapToOrder.Name = "btnTapToOrder";
            this.btnTapToOrder.Radius = 38;
            this.btnTapToOrder.Size = new System.Drawing.Size(330, 76);
            this.btnTapToOrder.TabIndex = 0;
            this.btnTapToOrder.Text = "Tap to Order  →";
            this.btnTapToOrder.Click += new System.EventHandler(this.btnTapToOrder_Click);
            this.lblUnavailable.BackColor = System.Drawing.Color.Transparent;
            this.lblUnavailable.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblUnavailable.ForeColor = System.Drawing.Color.FromArgb(255, 205, 170);
            this.lblUnavailable.Location = new System.Drawing.Point(664, 598);
            this.lblUnavailable.Name = "lblUnavailable";
            this.lblUnavailable.Size = new System.Drawing.Size(560, 52);
            this.lblUnavailable.Text = "Kiosk ordering is paused right now. Please order at the counter.";
            this.lblUnavailable.Visible = false;
            this.lnkStaff.ActiveLinkColor = System.Drawing.Color.White;
            this.lnkStaff.AutoSize = true;
            this.lnkStaff.BackColor = System.Drawing.Color.Transparent;
            this.lnkStaff.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lnkStaff.LinkColor = System.Drawing.Color.FromArgb(110, 88, 76);
            this.lnkStaff.Location = new System.Drawing.Point(18, 692);
            this.lnkStaff.Name = "lnkStaff";
            this.lnkStaff.Size = new System.Drawing.Size(66, 15);
            this.lnkStaff.TabIndex = 1;
            this.lnkStaff.TabStop = true;
            this.lnkStaff.Text = "Staff Login";
            this.lnkStaff.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkStaff_LinkClicked);
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.lnkStaff);
            this.Controls.Add(this.lblUnavailable);
            this.Controls.Add(this.btnTapToOrder);
            this.Controls.Add(this.lblSubtext);
            this.Controls.Add(this.lblHeadline);
            this.Controls.Add(this.pnlBrand);
            this.Controls.Add(this.picCoffeeCup);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "WelcomeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SLAC BUCKS Kiosk";
            this.Load += new System.EventHandler(this.WelcomeForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.WelcomeForm_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.picCoffeeCup)).EndInit();
            this.pnlBrand.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.PictureBox picCoffeeCup;
        private SlacBucksKiosk.RoundedPanel pnlBrand;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblShopName;
        private System.Windows.Forms.Label lblTagline;
        private System.Windows.Forms.Label lblHeadline;
        private System.Windows.Forms.Label lblSubtext;
        private SlacBucksKiosk.RoundedButton btnTapToOrder;
        private System.Windows.Forms.Label lblUnavailable;
        private System.Windows.Forms.LinkLabel lnkStaff;
    }
}
