namespace SlacBucksKiosk
{
    partial class AdminLoginForm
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
            this.btnBackToKiosk = new SlacBucksKiosk.RoundedButton();
            this.pnlCard = new SlacBucksKiosk.RoundedPanel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblShopName = new System.Windows.Forms.Label();
            this.lblTagline = new System.Windows.Forms.Label();
            this.pnlForm = new SlacBucksKiosk.RoundedPanel();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.lblError = new System.Windows.Forms.Label();
            this.btnLogin = new SlacBucksKiosk.RoundedButton();
            this.lnkForgot = new System.Windows.Forms.LinkLabel();
            this.pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlForm.SuspendLayout();
            this.SuspendLayout();

            this.btnBackToKiosk.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.btnBackToKiosk.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.btnBackToKiosk.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnBackToKiosk.Location = new System.Drawing.Point(30, 30);
            this.btnBackToKiosk.Name = "btnBackToKiosk";
            this.btnBackToKiosk.Radius = 27;
            this.btnBackToKiosk.Size = new System.Drawing.Size(220, 54);
            this.btnBackToKiosk.TabIndex = 6;
            this.btnBackToKiosk.Text = "←  Back to Kiosk";
            this.btnBackToKiosk.Click += new System.EventHandler(this.btnBackToKiosk_Click);

            this.pnlCard.Controls.Add(this.pnlForm);
            this.pnlCard.Controls.Add(this.lblTagline);
            this.pnlCard.Controls.Add(this.lblShopName);
            this.pnlCard.Controls.Add(this.picLogo);
            this.pnlCard.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.pnlCard.Location = new System.Drawing.Point(440, 40);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Radius = 40;
            this.pnlCard.Size = new System.Drawing.Size(400, 640);

            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(150, 25);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(100, 100);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;

            this.lblShopName.BackColor = System.Drawing.Color.Transparent;
            this.lblShopName.Font = new System.Drawing.Font("Georgia", 26F, System.Drawing.FontStyle.Bold);
            this.lblShopName.ForeColor = System.Drawing.Color.White;
            this.lblShopName.Location = new System.Drawing.Point(0, 128);
            this.lblShopName.Name = "lblShopName";
            this.lblShopName.Size = new System.Drawing.Size(400, 48);
            this.lblShopName.Text = "SLAC BUCKS";
            this.lblShopName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblTagline.BackColor = System.Drawing.Color.Transparent;
            this.lblTagline.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTagline.ForeColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.lblTagline.Location = new System.Drawing.Point(0, 176);
            this.lblTagline.Name = "lblTagline";
            this.lblTagline.Size = new System.Drawing.Size(400, 24);
            this.lblTagline.Text = "COFFEE • DESSERTS • GOOD VIBES";
            this.lblTagline.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlForm.Controls.Add(this.lnkForgot);
            this.pnlForm.Controls.Add(this.btnLogin);
            this.pnlForm.Controls.Add(this.lblError);
            this.pnlForm.Controls.Add(this.chkShowPassword);
            this.pnlForm.Controls.Add(this.txtPassword);
            this.pnlForm.Controls.Add(this.lblPassword);
            this.pnlForm.Controls.Add(this.txtUsername);
            this.pnlForm.Controls.Add(this.lblUsername);
            this.pnlForm.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.pnlForm.Location = new System.Drawing.Point(40, 220);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Radius = 36;
            this.pnlForm.Size = new System.Drawing.Size(320, 385);

            this.lblUsername.BackColor = System.Drawing.Color.Transparent;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblUsername.Location = new System.Drawing.Point(25, 25);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(270, 22);
            this.lblUsername.Text = "Username";

            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(245, 233, 225);
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.txtUsername.Location = new System.Drawing.Point(25, 50);
            this.txtUsername.MaxLength = 40;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(270, 31);
            this.txtUsername.TabIndex = 0;

            this.lblPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblPassword.Location = new System.Drawing.Point(25, 95);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(270, 22);
            this.lblPassword.Text = "Password";

            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(245, 233, 225);
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.txtPassword.Location = new System.Drawing.Point(25, 120);
            this.txtPassword.MaxLength = 64;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(270, 31);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.UseSystemPasswordChar = true;

            this.chkShowPassword.BackColor = System.Drawing.Color.Transparent;
            this.chkShowPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.chkShowPassword.Location = new System.Drawing.Point(25, 160);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Size = new System.Drawing.Size(200, 24);
            this.chkShowPassword.TabIndex = 2;
            this.chkShowPassword.Text = "Show password";
            this.chkShowPassword.UseVisualStyleBackColor = false;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);

            this.lblError.BackColor = System.Drawing.Color.Transparent;
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(150, 30, 30);
            this.lblError.Location = new System.Drawing.Point(25, 190);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(270, 44);
            this.lblError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.btnLogin.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(50, 245);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Radius = 28;
            this.btnLogin.Size = new System.Drawing.Size(220, 56);
            this.btnLogin.TabIndex = 3;
            this.btnLogin.Text = "Login";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            this.lnkForgot.ActiveLinkColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.lnkForgot.BackColor = System.Drawing.Color.Transparent;
            this.lnkForgot.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lnkForgot.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkForgot.LinkColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lnkForgot.Location = new System.Drawing.Point(25, 318);
            this.lnkForgot.Name = "lnkForgot";
            this.lnkForgot.Size = new System.Drawing.Size(270, 26);
            this.lnkForgot.TabIndex = 4;
            this.lnkForgot.TabStop = true;
            this.lnkForgot.Text = "Forgot Password?";
            this.lnkForgot.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lnkForgot.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkForgot_LinkClicked);

            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.btnBackToKiosk);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminLoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SLAC BUCKS - Admin Login";
            this.Load += new System.EventHandler(this.AdminLoginForm_Load);
            this.Shown += new System.EventHandler(this.AdminLoginForm_Shown);
            this.pnlCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            this.ResumeLayout(false);
        }

        private SlacBucksKiosk.RoundedButton btnBackToKiosk;
        private SlacBucksKiosk.RoundedPanel pnlCard;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblShopName;
        private System.Windows.Forms.Label lblTagline;
        private SlacBucksKiosk.RoundedPanel pnlForm;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Label lblError;
        private SlacBucksKiosk.RoundedButton btnLogin;
        private System.Windows.Forms.LinkLabel lnkForgot;
    }
}
