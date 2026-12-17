namespace SlacBucksKiosk
{
    partial class DiningOptionForm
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
            this.btnGoBack = new SlacBucksKiosk.RoundedButton();
            this.pnlBrand = new SlacBucksKiosk.RoundedPanel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblShopName = new System.Windows.Forms.Label();
            this.lblTagline = new System.Windows.Forms.Label();
            this.pnlPrompt = new SlacBucksKiosk.RoundedPanel();
            this.lblPrompt = new System.Windows.Forms.Label();
            this.pnlDineIn = new SlacBucksKiosk.RoundedPanel();
            this.picDineInIcon = new System.Windows.Forms.PictureBox();
            this.btnDineIn = new SlacBucksKiosk.RoundedButton();
            this.pnlTakeOut = new SlacBucksKiosk.RoundedPanel();
            this.picTakeOutIcon = new System.Windows.Forms.PictureBox();
            this.btnTakeOut = new SlacBucksKiosk.RoundedButton();
            this.lblHint = new System.Windows.Forms.Label();
            this.pnlBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlPrompt.SuspendLayout();
            this.pnlDineIn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDineInIcon)).BeginInit();
            this.pnlTakeOut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picTakeOutIcon)).BeginInit();
            this.SuspendLayout();

            this.btnGoBack.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.btnGoBack.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btnGoBack.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnGoBack.Location = new System.Drawing.Point(40, 35);
            this.btnGoBack.Name = "btnGoBack";
            this.btnGoBack.Radius = 29;
            this.btnGoBack.Size = new System.Drawing.Size(210, 58);
            this.btnGoBack.TabIndex = 2;
            this.btnGoBack.Text = "←  Go Back";
            this.btnGoBack.Click += new System.EventHandler(this.btnGoBack_Click);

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

            this.pnlPrompt.Controls.Add(this.lblPrompt);
            this.pnlPrompt.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.pnlPrompt.Location = new System.Drawing.Point(340, 190);
            this.pnlPrompt.Name = "pnlPrompt";
            this.pnlPrompt.Radius = 40;
            this.pnlPrompt.Size = new System.Drawing.Size(600, 80);

            this.lblPrompt.BackColor = System.Drawing.Color.Transparent;
            this.lblPrompt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPrompt.Font = new System.Drawing.Font("Segoe UI", 22F);
            this.lblPrompt.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblPrompt.Name = "lblPrompt";
            this.lblPrompt.Text = "How would you like to order?";
            this.lblPrompt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlDineIn.Controls.Add(this.btnDineIn);
            this.pnlDineIn.Controls.Add(this.picDineInIcon);
            this.pnlDineIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlDineIn.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.pnlDineIn.Location = new System.Drawing.Point(270, 300);
            this.pnlDineIn.Name = "pnlDineIn";
            this.pnlDineIn.Radius = 36;
            this.pnlDineIn.Size = new System.Drawing.Size(340, 330);
            this.pnlDineIn.Click += new System.EventHandler(this.btnDineIn_Click);

            this.picDineInIcon.BackColor = System.Drawing.Color.Transparent;
            this.picDineInIcon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picDineInIcon.Location = new System.Drawing.Point(85, 30);
            this.picDineInIcon.Name = "picDineInIcon";
            this.picDineInIcon.Size = new System.Drawing.Size(170, 170);
            this.picDineInIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picDineInIcon.TabStop = false;
            this.picDineInIcon.Click += new System.EventHandler(this.btnDineIn_Click);

            this.btnDineIn.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.btnDineIn.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.btnDineIn.ForeColor = System.Drawing.Color.Black;
            this.btnDineIn.Location = new System.Drawing.Point(20, 225);
            this.btnDineIn.Name = "btnDineIn";
            this.btnDineIn.Size = new System.Drawing.Size(300, 80);
            this.btnDineIn.TabIndex = 0;
            this.btnDineIn.Text = "DINE IN";
            this.btnDineIn.Click += new System.EventHandler(this.btnDineIn_Click);

            this.pnlTakeOut.Controls.Add(this.btnTakeOut);
            this.pnlTakeOut.Controls.Add(this.picTakeOutIcon);
            this.pnlTakeOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlTakeOut.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.pnlTakeOut.Location = new System.Drawing.Point(670, 300);
            this.pnlTakeOut.Name = "pnlTakeOut";
            this.pnlTakeOut.Radius = 36;
            this.pnlTakeOut.Size = new System.Drawing.Size(340, 330);
            this.pnlTakeOut.Click += new System.EventHandler(this.btnTakeOut_Click);

            this.picTakeOutIcon.BackColor = System.Drawing.Color.Transparent;
            this.picTakeOutIcon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picTakeOutIcon.Location = new System.Drawing.Point(85, 30);
            this.picTakeOutIcon.Name = "picTakeOutIcon";
            this.picTakeOutIcon.Size = new System.Drawing.Size(170, 170);
            this.picTakeOutIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picTakeOutIcon.TabStop = false;
            this.picTakeOutIcon.Click += new System.EventHandler(this.btnTakeOut_Click);

            this.btnTakeOut.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.btnTakeOut.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.btnTakeOut.ForeColor = System.Drawing.Color.Black;
            this.btnTakeOut.Location = new System.Drawing.Point(20, 225);
            this.btnTakeOut.Name = "btnTakeOut";
            this.btnTakeOut.Size = new System.Drawing.Size(300, 80);
            this.btnTakeOut.TabIndex = 1;
            this.btnTakeOut.Text = "TAKE OUT";
            this.btnTakeOut.Click += new System.EventHandler(this.btnTakeOut_Click);

            this.lblHint.BackColor = System.Drawing.Color.Transparent;
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.lblHint.Location = new System.Drawing.Point(270, 640);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(740, 30);
            this.lblHint.Text = "Tap a choice to see the menu";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.pnlTakeOut);
            this.Controls.Add(this.pnlDineIn);
            this.Controls.Add(this.pnlPrompt);
            this.Controls.Add(this.pnlBrand);
            this.Controls.Add(this.btnGoBack);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "DiningOptionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SLAC BUCKS Kiosk - Dining Option";
            this.Load += new System.EventHandler(this.DiningOptionForm_Load);
            this.pnlBrand.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlPrompt.ResumeLayout(false);
            this.pnlDineIn.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picDineInIcon)).EndInit();
            this.pnlTakeOut.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picTakeOutIcon)).EndInit();
            this.ResumeLayout(false);
        }

        private SlacBucksKiosk.RoundedButton btnGoBack;
        private SlacBucksKiosk.RoundedPanel pnlBrand;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblShopName;
        private System.Windows.Forms.Label lblTagline;
        private SlacBucksKiosk.RoundedPanel pnlPrompt;
        private System.Windows.Forms.Label lblPrompt;
        private SlacBucksKiosk.RoundedPanel pnlDineIn;
        private System.Windows.Forms.PictureBox picDineInIcon;
        private SlacBucksKiosk.RoundedButton btnDineIn;
        private SlacBucksKiosk.RoundedPanel pnlTakeOut;
        private System.Windows.Forms.PictureBox picTakeOutIcon;
        private SlacBucksKiosk.RoundedButton btnTakeOut;
        private System.Windows.Forms.Label lblHint;
    }
}
