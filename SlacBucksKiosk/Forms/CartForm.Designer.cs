namespace SlacBucksKiosk
{
    partial class CartForm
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
            this.pnlSidebar = new SlacBucksKiosk.RoundedPanel();
            this.btnContinue = new SlacBucksKiosk.RoundedButton();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblShopName = new System.Windows.Forms.Label();
            this.lblTagline = new System.Windows.Forms.Label();
            this.lblDining = new System.Windows.Forms.Label();
            this.pnlContent = new SlacBucksKiosk.RoundedPanel();
            this.picBagIcon = new System.Windows.Forms.PictureBox();
            this.lblCartTitle = new System.Windows.Forms.Label();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.pnlCartList = new System.Windows.Forms.FlowLayoutPanel();
            this.lblItemsCount = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnCheckOut = new SlacBucksKiosk.RoundedButton();
            this.pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBagIcon)).BeginInit();
            this.SuspendLayout();

            this.pnlSidebar.Controls.Add(this.lblDining);
            this.pnlSidebar.Controls.Add(this.lblTagline);
            this.pnlSidebar.Controls.Add(this.lblShopName);
            this.pnlSidebar.Controls.Add(this.picLogo);
            this.pnlSidebar.Controls.Add(this.btnContinue);
            this.pnlSidebar.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.pnlSidebar.Location = new System.Drawing.Point(20, 20);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Radius = 30;
            this.pnlSidebar.Size = new System.Drawing.Size(300, 680);

            this.btnContinue.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.btnContinue.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.btnContinue.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnContinue.Location = new System.Drawing.Point(20, 25);
            this.btnContinue.Name = "btnContinue";
            this.btnContinue.Radius = 29;
            this.btnContinue.Size = new System.Drawing.Size(260, 58);
            this.btnContinue.TabIndex = 1;
            this.btnContinue.Text = "←  Continue Ordering";
            this.btnContinue.Click += new System.EventHandler(this.btnContinue_Click);

            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(100, 250);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(100, 100);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;

            this.lblShopName.BackColor = System.Drawing.Color.Transparent;
            this.lblShopName.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Bold);
            this.lblShopName.ForeColor = System.Drawing.Color.White;
            this.lblShopName.Location = new System.Drawing.Point(10, 355);
            this.lblShopName.Name = "lblShopName";
            this.lblShopName.Size = new System.Drawing.Size(280, 42);
            this.lblShopName.Text = "SLAC BUCKS";
            this.lblShopName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblTagline.BackColor = System.Drawing.Color.Transparent;
            this.lblTagline.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTagline.ForeColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.lblTagline.Location = new System.Drawing.Point(10, 397);
            this.lblTagline.Name = "lblTagline";
            this.lblTagline.Size = new System.Drawing.Size(280, 22);
            this.lblTagline.Text = "COFFEE • DESSERTS • GOOD VIBES";
            this.lblTagline.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblDining.BackColor = System.Drawing.Color.Transparent;
            this.lblDining.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblDining.ForeColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.lblDining.Location = new System.Drawing.Point(10, 615);
            this.lblDining.Name = "lblDining";
            this.lblDining.Size = new System.Drawing.Size(280, 30);
            this.lblDining.Text = "Order type: Dine In";
            this.lblDining.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlContent.Controls.Add(this.btnCheckOut);
            this.pnlContent.Controls.Add(this.lblTotal);
            this.pnlContent.Controls.Add(this.lblItemsCount);
            this.pnlContent.Controls.Add(this.lblEmpty);
            this.pnlContent.Controls.Add(this.pnlCartList);
            this.pnlContent.Controls.Add(this.lblCartTitle);
            this.pnlContent.Controls.Add(this.picBagIcon);
            this.pnlContent.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.pnlContent.Location = new System.Drawing.Point(335, 20);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Radius = 30;
            this.pnlContent.Size = new System.Drawing.Size(925, 680);

            this.picBagIcon.BackColor = System.Drawing.Color.Transparent;
            this.picBagIcon.Location = new System.Drawing.Point(25, 15);
            this.picBagIcon.Name = "picBagIcon";
            this.picBagIcon.Size = new System.Drawing.Size(80, 80);
            this.picBagIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBagIcon.TabStop = false;

            this.lblCartTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblCartTitle.Font = new System.Drawing.Font("Georgia", 30F, System.Drawing.FontStyle.Bold);
            this.lblCartTitle.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblCartTitle.Location = new System.Drawing.Point(115, 20);
            this.lblCartTitle.Name = "lblCartTitle";
            this.lblCartTitle.Size = new System.Drawing.Size(500, 70);
            this.lblCartTitle.Text = "Cart";
            this.lblCartTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblEmpty.BackColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.lblEmpty.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblEmpty.ForeColor = System.Drawing.Color.FromArgb(110, 88, 76);
            this.lblEmpty.Location = new System.Drawing.Point(25, 280);
            this.lblEmpty.Name = "lblEmpty";
            this.lblEmpty.Size = new System.Drawing.Size(875, 60);
            this.lblEmpty.Text = "Your cart is empty. Tap \"Continue Ordering\" to add items.";
            this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmpty.Visible = false;

            this.pnlCartList.AutoScroll = true;
            this.pnlCartList.BackColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.pnlCartList.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnlCartList.Location = new System.Drawing.Point(25, 105);
            this.pnlCartList.Name = "pnlCartList";
            this.pnlCartList.Size = new System.Drawing.Size(875, 470);
            this.pnlCartList.TabIndex = 2;
            this.pnlCartList.WrapContents = false;

            this.lblItemsCount.BackColor = System.Drawing.Color.Transparent;
            this.lblItemsCount.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblItemsCount.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblItemsCount.Location = new System.Drawing.Point(30, 590);
            this.lblItemsCount.Name = "lblItemsCount";
            this.lblItemsCount.Size = new System.Drawing.Size(500, 28);
            this.lblItemsCount.Text = "0 items";

            this.lblTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblTotal.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblTotal.Location = new System.Drawing.Point(30, 618);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(500, 42);
            this.lblTotal.Text = "Total:";

            this.btnCheckOut.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnCheckOut.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btnCheckOut.ForeColor = System.Drawing.Color.White;
            this.btnCheckOut.Location = new System.Drawing.Point(690, 600);
            this.btnCheckOut.Name = "btnCheckOut";
            this.btnCheckOut.Radius = 30;
            this.btnCheckOut.Size = new System.Drawing.Size(210, 60);
            this.btnCheckOut.TabIndex = 0;
            this.btnCheckOut.Text = "Check Out  →";
            this.btnCheckOut.Click += new System.EventHandler(this.btnCheckOut_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CartForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SLAC BUCKS Kiosk - Cart";
            this.Load += new System.EventHandler(this.CartForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picBagIcon)).EndInit();
            this.ResumeLayout(false);
        }

        private SlacBucksKiosk.RoundedPanel pnlSidebar;
        private SlacBucksKiosk.RoundedButton btnContinue;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblShopName;
        private System.Windows.Forms.Label lblTagline;
        private System.Windows.Forms.Label lblDining;
        private SlacBucksKiosk.RoundedPanel pnlContent;
        private System.Windows.Forms.PictureBox picBagIcon;
        private System.Windows.Forms.Label lblCartTitle;
        private System.Windows.Forms.Label lblEmpty;
        private System.Windows.Forms.FlowLayoutPanel pnlCartList;
        private System.Windows.Forms.Label lblItemsCount;
        private System.Windows.Forms.Label lblTotal;
        private SlacBucksKiosk.RoundedButton btnCheckOut;
    }
}
