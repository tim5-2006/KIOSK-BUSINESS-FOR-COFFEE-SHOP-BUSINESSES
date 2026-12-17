namespace SlacBucksKiosk
{
    partial class LogoutForm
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
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblShopName = new System.Windows.Forms.Label();
            this.lblTagline = new System.Windows.Forms.Label();
            this.pnlInner = new SlacBucksKiosk.RoundedPanel();
            this.picLogoutIcon = new System.Windows.Forms.PictureBox();
            this.lblLogoutMsg = new System.Windows.Forms.Label();
            this.lblThanks = new System.Windows.Forms.Label();
            this.prgLoading = new SlacBucksKiosk.PillProgressBar();
            this.tmrLogout = new System.Windows.Forms.Timer(this.components);
            this.pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlInner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogoutIcon)).BeginInit();
            this.SuspendLayout();

            this.pnlCard.Controls.Add(this.pnlInner);
            this.pnlCard.Controls.Add(this.lblTagline);
            this.pnlCard.Controls.Add(this.lblShopName);
            this.pnlCard.Controls.Add(this.picLogo);
            this.pnlCard.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.pnlCard.Location = new System.Drawing.Point(290, 70);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Radius = 40;
            this.pnlCard.Size = new System.Drawing.Size(700, 580);

            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(300, 25);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(100, 100);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;

            this.lblShopName.BackColor = System.Drawing.Color.Transparent;
            this.lblShopName.Font = new System.Drawing.Font("Georgia", 30F, System.Drawing.FontStyle.Bold);
            this.lblShopName.ForeColor = System.Drawing.Color.White;
            this.lblShopName.Location = new System.Drawing.Point(20, 130);
            this.lblShopName.Name = "lblShopName";
            this.lblShopName.Size = new System.Drawing.Size(660, 52);
            this.lblShopName.Text = "SLAC BUCKS";
            this.lblShopName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblTagline.BackColor = System.Drawing.Color.Transparent;
            this.lblTagline.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblTagline.ForeColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.lblTagline.Location = new System.Drawing.Point(20, 184);
            this.lblTagline.Name = "lblTagline";
            this.lblTagline.Size = new System.Drawing.Size(660, 26);
            this.lblTagline.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlInner.Controls.Add(this.prgLoading);
            this.pnlInner.Controls.Add(this.lblThanks);
            this.pnlInner.Controls.Add(this.lblLogoutMsg);
            this.pnlInner.Controls.Add(this.picLogoutIcon);
            this.pnlInner.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.pnlInner.Location = new System.Drawing.Point(60, 235);
            this.pnlInner.Name = "pnlInner";
            this.pnlInner.Radius = 30;
            this.pnlInner.Size = new System.Drawing.Size(580, 310);

            this.picLogoutIcon.BackColor = System.Drawing.Color.Transparent;
            this.picLogoutIcon.Location = new System.Drawing.Point(250, 25);
            this.picLogoutIcon.Name = "picLogoutIcon";
            this.picLogoutIcon.Size = new System.Drawing.Size(80, 80);
            this.picLogoutIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogoutIcon.TabStop = false;

            this.lblLogoutMsg.BackColor = System.Drawing.Color.Transparent;
            this.lblLogoutMsg.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblLogoutMsg.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblLogoutMsg.Location = new System.Drawing.Point(20, 115);
            this.lblLogoutMsg.Name = "lblLogoutMsg";
            this.lblLogoutMsg.Size = new System.Drawing.Size(540, 46);
            this.lblLogoutMsg.Text = "Logging Out";
            this.lblLogoutMsg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblThanks.BackColor = System.Drawing.Color.Transparent;
            this.lblThanks.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblThanks.ForeColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.lblThanks.Location = new System.Drawing.Point(20, 165);
            this.lblThanks.Name = "lblThanks";
            this.lblThanks.Size = new System.Drawing.Size(540, 32);
            this.lblThanks.Text = "Thank you!";
            this.lblThanks.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.prgLoading.Location = new System.Drawing.Point(70, 230);
            this.prgLoading.Name = "prgLoading";
            this.prgLoading.Size = new System.Drawing.Size(440, 22);
            this.prgLoading.TabIndex = 0;

            this.tmrLogout.Interval = 40;
            this.tmrLogout.Tick += new System.EventHandler(this.tmrLogout_Tick);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlCard);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LogoutForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SLAC BUCKS - Logout";
            this.Load += new System.EventHandler(this.LogoutForm_Load);
            this.pnlCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlInner.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogoutIcon)).EndInit();
            this.ResumeLayout(false);
        }

        private SlacBucksKiosk.RoundedPanel pnlCard;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblShopName;
        private System.Windows.Forms.Label lblTagline;
        private SlacBucksKiosk.RoundedPanel pnlInner;
        private System.Windows.Forms.PictureBox picLogoutIcon;
        private System.Windows.Forms.Label lblLogoutMsg;
        private System.Windows.Forms.Label lblThanks;
        private SlacBucksKiosk.PillProgressBar prgLoading;
        private System.Windows.Forms.Timer tmrLogout;
    }
}
