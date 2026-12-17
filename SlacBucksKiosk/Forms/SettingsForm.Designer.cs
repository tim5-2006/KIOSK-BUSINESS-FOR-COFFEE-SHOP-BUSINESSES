namespace SlacBucksKiosk
{
    partial class SettingsForm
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
            this.pnlHeader = new SlacBucksKiosk.RoundedPanel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblShopName = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.sidebar = new SlacBucksKiosk.AdminSidebar();
            this.pnlContent = new SlacBucksKiosk.RoundedPanel();
            this.grpShop = new System.Windows.Forms.GroupBox();
            this.lblShopNameField = new System.Windows.Forms.Label();
            this.txtShopName = new System.Windows.Forms.TextBox();
            this.lblTaglineField = new System.Windows.Forms.Label();
            this.txtTagline = new System.Windows.Forms.TextBox();
            this.lblResetSeconds = new System.Windows.Forms.Label();
            this.nudResetSeconds = new System.Windows.Forms.NumericUpDown();
            this.chkAutoPrint = new System.Windows.Forms.CheckBox();
            this.btnSaveSettings = new SlacBucksKiosk.RoundedButton();
            this.grpPassword = new System.Windows.Forms.GroupBox();
            this.lblCurrentPassword = new System.Windows.Forms.Label();
            this.txtCurrentPassword = new System.Windows.Forms.TextBox();
            this.lblNewPassword = new System.Windows.Forms.Label();
            this.txtNewPassword = new System.Windows.Forms.TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.btnChangePassword = new SlacBucksKiosk.RoundedButton();
            this.grpData = new System.Windows.Forms.GroupBox();
            this.lblDataPath = new System.Windows.Forms.Label();
            this.btnOpenDataFolder = new SlacBucksKiosk.RoundedButton();
            this.lblImagesHint = new System.Windows.Forms.Label();
            this.lblAccount = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlContent.SuspendLayout();
            this.grpShop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudResetSeconds)).BeginInit();
            this.grpPassword.SuspendLayout();
            this.grpData.SuspendLayout();
            this.SuspendLayout();

            this.pnlHeader.Controls.Add(this.lblUser);
            this.pnlHeader.Controls.Add(this.lblPageTitle);
            this.pnlHeader.Controls.Add(this.lblShopName);
            this.pnlHeader.Controls.Add(this.picLogo);
            this.pnlHeader.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.pnlHeader.Location = new System.Drawing.Point(20, 15);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Radius = 30;
            this.pnlHeader.Size = new System.Drawing.Size(1240, 80);

            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(22, 10);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(60, 60);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;

            this.lblShopName.AutoSize = true;
            this.lblShopName.BackColor = System.Drawing.Color.Transparent;
            this.lblShopName.Font = new System.Drawing.Font("Georgia", 24F, System.Drawing.FontStyle.Bold);
            this.lblShopName.ForeColor = System.Drawing.Color.White;
            this.lblShopName.Location = new System.Drawing.Point(92, 19);
            this.lblShopName.Name = "lblShopName";
            this.lblShopName.Size = new System.Drawing.Size(226, 38);
            this.lblShopName.Text = "SLAC BUCKS";

            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.lblPageTitle.ForeColor = System.Drawing.Color.White;
            this.lblPageTitle.Location = new System.Drawing.Point(326, 22);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(100, 32);
            this.lblPageTitle.Text = "Settings";

            this.lblUser.BackColor = System.Drawing.Color.Transparent;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.lblUser.Location = new System.Drawing.Point(820, 27);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(395, 26);
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.sidebar.ActivePage = "Settings";
            this.sidebar.Location = new System.Drawing.Point(20, 110);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(280, 595);
            this.sidebar.TabIndex = 0;

            this.pnlContent.Controls.Add(this.lblAccount);
            this.pnlContent.Controls.Add(this.grpData);
            this.pnlContent.Controls.Add(this.grpPassword);
            this.pnlContent.Controls.Add(this.grpShop);
            this.pnlContent.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.pnlContent.Location = new System.Drawing.Point(315, 110);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Radius = 30;
            this.pnlContent.Size = new System.Drawing.Size(945, 595);

            this.grpShop.BackColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.grpShop.Controls.Add(this.btnSaveSettings);
            this.grpShop.Controls.Add(this.chkAutoPrint);
            this.grpShop.Controls.Add(this.nudResetSeconds);
            this.grpShop.Controls.Add(this.lblResetSeconds);
            this.grpShop.Controls.Add(this.txtTagline);
            this.grpShop.Controls.Add(this.lblTaglineField);
            this.grpShop.Controls.Add(this.txtShopName);
            this.grpShop.Controls.Add(this.lblShopNameField);
            this.grpShop.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpShop.Location = new System.Drawing.Point(30, 55);
            this.grpShop.Name = "grpShop";
            this.grpShop.Size = new System.Drawing.Size(430, 330);
            this.grpShop.TabIndex = 1;
            this.grpShop.TabStop = false;
            this.grpShop.Text = "Kiosk Settings";

            this.lblShopNameField.AutoSize = true;
            this.lblShopNameField.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblShopNameField.Location = new System.Drawing.Point(20, 35);
            this.lblShopNameField.Name = "lblShopNameField";
            this.lblShopNameField.Size = new System.Drawing.Size(80, 19);
            this.lblShopNameField.Text = "Shop name";

            this.txtShopName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtShopName.Location = new System.Drawing.Point(20, 58);
            this.txtShopName.MaxLength = 30;
            this.txtShopName.Name = "txtShopName";
            this.txtShopName.Size = new System.Drawing.Size(390, 27);
            this.txtShopName.TabIndex = 2;

            this.lblTaglineField.AutoSize = true;
            this.lblTaglineField.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTaglineField.Location = new System.Drawing.Point(20, 98);
            this.lblTaglineField.Name = "lblTaglineField";
            this.lblTaglineField.Size = new System.Drawing.Size(55, 19);
            this.lblTaglineField.Text = "Tagline";

            this.txtTagline.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtTagline.Location = new System.Drawing.Point(20, 121);
            this.txtTagline.MaxLength = 60;
            this.txtTagline.Name = "txtTagline";
            this.txtTagline.Size = new System.Drawing.Size(390, 27);
            this.txtTagline.TabIndex = 3;

            this.lblResetSeconds.AutoSize = true;
            this.lblResetSeconds.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblResetSeconds.Location = new System.Drawing.Point(20, 166);
            this.lblResetSeconds.Name = "lblResetSeconds";
            this.lblResetSeconds.Size = new System.Drawing.Size(250, 19);
            this.lblResetSeconds.Text = "Return to welcome screen after (sec)";

            this.nudResetSeconds.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudResetSeconds.Location = new System.Drawing.Point(310, 162);
            this.nudResetSeconds.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            this.nudResetSeconds.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            this.nudResetSeconds.Name = "nudResetSeconds";
            this.nudResetSeconds.Size = new System.Drawing.Size(100, 27);
            this.nudResetSeconds.TabIndex = 4;
            this.nudResetSeconds.Value = new decimal(new int[] { 15, 0, 0, 0 });

            this.chkAutoPrint.AutoSize = true;
            this.chkAutoPrint.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkAutoPrint.Location = new System.Drawing.Point(22, 210);
            this.chkAutoPrint.Name = "chkAutoPrint";
            this.chkAutoPrint.Size = new System.Drawing.Size(310, 23);
            this.chkAutoPrint.TabIndex = 5;
            this.chkAutoPrint.Text = "Print the receipt automatically after payment";

            this.btnSaveSettings.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnSaveSettings.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnSaveSettings.ForeColor = System.Drawing.Color.White;
            this.btnSaveSettings.Location = new System.Drawing.Point(20, 260);
            this.btnSaveSettings.Name = "btnSaveSettings";
            this.btnSaveSettings.Radius = 20;
            this.btnSaveSettings.Size = new System.Drawing.Size(390, 44);
            this.btnSaveSettings.TabIndex = 6;
            this.btnSaveSettings.Text = "Save Settings";
            this.btnSaveSettings.Click += new System.EventHandler(this.btnSaveSettings_Click);

            this.grpPassword.BackColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.grpPassword.Controls.Add(this.btnChangePassword);
            this.grpPassword.Controls.Add(this.txtConfirmPassword);
            this.grpPassword.Controls.Add(this.lblConfirmPassword);
            this.grpPassword.Controls.Add(this.txtNewPassword);
            this.grpPassword.Controls.Add(this.lblNewPassword);
            this.grpPassword.Controls.Add(this.txtCurrentPassword);
            this.grpPassword.Controls.Add(this.lblCurrentPassword);
            this.grpPassword.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpPassword.Location = new System.Drawing.Point(485, 55);
            this.grpPassword.Name = "grpPassword";
            this.grpPassword.Size = new System.Drawing.Size(430, 330);
            this.grpPassword.TabIndex = 7;
            this.grpPassword.TabStop = false;
            this.grpPassword.Text = "Change My Password";

            this.lblCurrentPassword.AutoSize = true;
            this.lblCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCurrentPassword.Location = new System.Drawing.Point(20, 35);
            this.lblCurrentPassword.Name = "lblCurrentPassword";
            this.lblCurrentPassword.Size = new System.Drawing.Size(120, 19);
            this.lblCurrentPassword.Text = "Current password";

            this.txtCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtCurrentPassword.Location = new System.Drawing.Point(20, 58);
            this.txtCurrentPassword.Name = "txtCurrentPassword";
            this.txtCurrentPassword.Size = new System.Drawing.Size(390, 27);
            this.txtCurrentPassword.TabIndex = 8;
            this.txtCurrentPassword.UseSystemPasswordChar = true;

            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNewPassword.Location = new System.Drawing.Point(20, 98);
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.Size = new System.Drawing.Size(220, 19);
            this.lblNewPassword.Text = "New password (at least 6 characters)";

            this.txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtNewPassword.Location = new System.Drawing.Point(20, 121);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.Size = new System.Drawing.Size(390, 27);
            this.txtNewPassword.TabIndex = 9;
            this.txtNewPassword.UseSystemPasswordChar = true;

            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblConfirmPassword.Location = new System.Drawing.Point(20, 161);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(150, 19);
            this.lblConfirmPassword.Text = "Confirm new password";

            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtConfirmPassword.Location = new System.Drawing.Point(20, 184);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(390, 27);
            this.txtConfirmPassword.TabIndex = 10;
            this.txtConfirmPassword.UseSystemPasswordChar = true;

            this.btnChangePassword.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnChangePassword.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnChangePassword.ForeColor = System.Drawing.Color.White;
            this.btnChangePassword.Location = new System.Drawing.Point(20, 260);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Radius = 20;
            this.btnChangePassword.Size = new System.Drawing.Size(390, 44);
            this.btnChangePassword.TabIndex = 11;
            this.btnChangePassword.Text = "Change Password";
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);

            this.grpData.BackColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.grpData.Controls.Add(this.lblImagesHint);
            this.grpData.Controls.Add(this.btnOpenDataFolder);
            this.grpData.Controls.Add(this.lblDataPath);
            this.grpData.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.grpData.Location = new System.Drawing.Point(30, 400);
            this.grpData.Name = "grpData";
            this.grpData.Size = new System.Drawing.Size(885, 170);
            this.grpData.TabIndex = 12;
            this.grpData.TabStop = false;
            this.grpData.Text = "Data Files";

            this.lblDataPath.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDataPath.Location = new System.Drawing.Point(20, 32);
            this.lblDataPath.Name = "lblDataPath";
            this.lblDataPath.Size = new System.Drawing.Size(640, 44);

            this.btnOpenDataFolder.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.btnOpenDataFolder.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnOpenDataFolder.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnOpenDataFolder.Location = new System.Drawing.Point(680, 34);
            this.btnOpenDataFolder.Name = "btnOpenDataFolder";
            this.btnOpenDataFolder.Radius = 18;
            this.btnOpenDataFolder.Size = new System.Drawing.Size(185, 40);
            this.btnOpenDataFolder.TabIndex = 13;
            this.btnOpenDataFolder.Text = "Open Data Folder";
            this.btnOpenDataFolder.Click += new System.EventHandler(this.btnOpenDataFolder_Click);

            this.lblImagesHint.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Italic);
            this.lblImagesHint.ForeColor = System.Drawing.Color.FromArgb(110, 88, 76);
            this.lblImagesHint.Location = new System.Drawing.Point(20, 88);
            this.lblImagesHint.Name = "lblImagesHint";
            this.lblImagesHint.Size = new System.Drawing.Size(845, 66);

            this.lblAccount.BackColor = System.Drawing.Color.Transparent;
            this.lblAccount.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAccount.Location = new System.Drawing.Point(32, 18);
            this.lblAccount.Name = "lblAccount";
            this.lblAccount.Size = new System.Drawing.Size(880, 26);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.sidebar);
            this.Controls.Add(this.pnlHeader);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SLAC BUCKS - Settings";
            this.Load += new System.EventHandler(this.SettingsForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlContent.ResumeLayout(false);
            this.grpShop.ResumeLayout(false);
            this.grpShop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudResetSeconds)).EndInit();
            this.grpPassword.ResumeLayout(false);
            this.grpPassword.PerformLayout();
            this.grpData.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private SlacBucksKiosk.RoundedPanel pnlHeader;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblShopName;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblUser;
        private SlacBucksKiosk.AdminSidebar sidebar;
        private SlacBucksKiosk.RoundedPanel pnlContent;
        private System.Windows.Forms.GroupBox grpShop;
        private System.Windows.Forms.Label lblShopNameField;
        private System.Windows.Forms.TextBox txtShopName;
        private System.Windows.Forms.Label lblTaglineField;
        private System.Windows.Forms.TextBox txtTagline;
        private System.Windows.Forms.Label lblResetSeconds;
        private System.Windows.Forms.NumericUpDown nudResetSeconds;
        private System.Windows.Forms.CheckBox chkAutoPrint;
        private SlacBucksKiosk.RoundedButton btnSaveSettings;
        private System.Windows.Forms.GroupBox grpPassword;
        private System.Windows.Forms.Label lblCurrentPassword;
        private System.Windows.Forms.TextBox txtCurrentPassword;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private SlacBucksKiosk.RoundedButton btnChangePassword;
        private System.Windows.Forms.GroupBox grpData;
        private System.Windows.Forms.Label lblDataPath;
        private SlacBucksKiosk.RoundedButton btnOpenDataFolder;
        private System.Windows.Forms.Label lblImagesHint;
        private System.Windows.Forms.Label lblAccount;
    }
}
