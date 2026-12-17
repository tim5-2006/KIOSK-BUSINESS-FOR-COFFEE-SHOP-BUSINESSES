namespace SlacBucksKiosk
{
    partial class PermissionForm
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
            this.lblPermTitle = new System.Windows.Forms.Label();
            this.lblPermSub = new System.Windows.Forms.Label();
            this.pnlUser = new SlacBucksKiosk.RoundedPanel();
            this.picUsers = new System.Windows.Forms.PictureBox();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.lblUserPerm = new System.Windows.Forms.Label();
            this.tglUserPermission = new SlacBucksKiosk.ToggleSwitch();
            this.lblUserStatus = new System.Windows.Forms.Label();
            this.pnlAdmin = new SlacBucksKiosk.RoundedPanel();
            this.picAdmin = new System.Windows.Forms.PictureBox();
            this.lblAdminRole = new System.Windows.Forms.Label();
            this.lblAdminPerm = new System.Windows.Forms.Label();
            this.tglAdminPermission = new SlacBucksKiosk.ToggleSwitch();
            this.lblAdminStatus = new System.Windows.Forms.Label();
            this.lblNote = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlContent.SuspendLayout();
            this.pnlUser.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUsers)).BeginInit();
            this.pnlAdmin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAdmin)).BeginInit();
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
            this.lblPageTitle.Size = new System.Drawing.Size(132, 32);
            this.lblPageTitle.Text = "Permission";

            this.lblUser.BackColor = System.Drawing.Color.Transparent;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.lblUser.Location = new System.Drawing.Point(820, 27);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(395, 26);
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.sidebar.ActivePage = "Permissions";
            this.sidebar.Location = new System.Drawing.Point(20, 110);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(280, 595);
            this.sidebar.TabIndex = 0;

            this.pnlContent.Controls.Add(this.lblNote);
            this.pnlContent.Controls.Add(this.pnlAdmin);
            this.pnlContent.Controls.Add(this.pnlUser);
            this.pnlContent.Controls.Add(this.lblPermSub);
            this.pnlContent.Controls.Add(this.lblPermTitle);
            this.pnlContent.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.pnlContent.Location = new System.Drawing.Point(315, 110);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Radius = 30;
            this.pnlContent.Size = new System.Drawing.Size(945, 595);

            this.lblPermTitle.AutoSize = true;
            this.lblPermTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPermTitle.Font = new System.Drawing.Font("Georgia", 22F, System.Drawing.FontStyle.Bold);
            this.lblPermTitle.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblPermTitle.Location = new System.Drawing.Point(40, 30);
            this.lblPermTitle.Name = "lblPermTitle";
            this.lblPermTitle.Size = new System.Drawing.Size(259, 34);
            this.lblPermTitle.Text = "Access Control";

            this.lblPermSub.BackColor = System.Drawing.Color.Transparent;
            this.lblPermSub.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblPermSub.ForeColor = System.Drawing.Color.FromArgb(110, 88, 76);
            this.lblPermSub.Location = new System.Drawing.Point(42, 72);
            this.lblPermSub.Name = "lblPermSub";
            this.lblPermSub.Size = new System.Drawing.Size(860, 24);
            this.lblPermSub.Text = "Turn ordering on or off for customers, and choose whether Admin accounts can make changes.";

            this.pnlUser.Controls.Add(this.lblUserStatus);
            this.pnlUser.Controls.Add(this.tglUserPermission);
            this.pnlUser.Controls.Add(this.lblUserPerm);
            this.pnlUser.Controls.Add(this.lblUserRole);
            this.pnlUser.Controls.Add(this.picUsers);
            this.pnlUser.FillColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.pnlUser.Location = new System.Drawing.Point(40, 120);
            this.pnlUser.Name = "pnlUser";
            this.pnlUser.Radius = 26;
            this.pnlUser.Size = new System.Drawing.Size(865, 150);

            this.picUsers.BackColor = System.Drawing.Color.Transparent;
            this.picUsers.Location = new System.Drawing.Point(30, 25);
            this.picUsers.Name = "picUsers";
            this.picUsers.Size = new System.Drawing.Size(100, 100);
            this.picUsers.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picUsers.TabStop = false;

            this.lblUserRole.AutoSize = true;
            this.lblUserRole.BackColor = System.Drawing.Color.Transparent;
            this.lblUserRole.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblUserRole.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblUserRole.Location = new System.Drawing.Point(150, 28);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Size = new System.Drawing.Size(73, 37);
            this.lblUserRole.Text = "User";

            this.lblUserPerm.BackColor = System.Drawing.Color.Transparent;
            this.lblUserPerm.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblUserPerm.ForeColor = System.Drawing.Color.FromArgb(110, 88, 76);
            this.lblUserPerm.Location = new System.Drawing.Point(153, 72);
            this.lblUserPerm.Name = "lblUserPerm";
            this.lblUserPerm.Size = new System.Drawing.Size(500, 50);
            this.lblUserPerm.Text = "Customers can use the kiosk to place orders. When this is off, the welcome screen shows that ordering is unavailable.";

            this.tglUserPermission.Location = new System.Drawing.Point(735, 42);
            this.tglUserPermission.Name = "tglUserPermission";
            this.tglUserPermission.Size = new System.Drawing.Size(90, 44);
            this.tglUserPermission.TabIndex = 1;
            this.tglUserPermission.CheckedChanged += new System.EventHandler(this.tglUserPermission_CheckedChanged);

            this.lblUserStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblUserStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUserStatus.Location = new System.Drawing.Point(690, 92);
            this.lblUserStatus.Name = "lblUserStatus";
            this.lblUserStatus.Size = new System.Drawing.Size(150, 22);
            this.lblUserStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlAdmin.Controls.Add(this.lblAdminStatus);
            this.pnlAdmin.Controls.Add(this.tglAdminPermission);
            this.pnlAdmin.Controls.Add(this.lblAdminPerm);
            this.pnlAdmin.Controls.Add(this.lblAdminRole);
            this.pnlAdmin.Controls.Add(this.picAdmin);
            this.pnlAdmin.FillColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.pnlAdmin.Location = new System.Drawing.Point(40, 290);
            this.pnlAdmin.Name = "pnlAdmin";
            this.pnlAdmin.Radius = 26;
            this.pnlAdmin.Size = new System.Drawing.Size(865, 150);

            this.picAdmin.BackColor = System.Drawing.Color.Transparent;
            this.picAdmin.Location = new System.Drawing.Point(30, 25);
            this.picAdmin.Name = "picAdmin";
            this.picAdmin.Size = new System.Drawing.Size(100, 100);
            this.picAdmin.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAdmin.TabStop = false;

            this.lblAdminRole.AutoSize = true;
            this.lblAdminRole.BackColor = System.Drawing.Color.Transparent;
            this.lblAdminRole.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblAdminRole.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblAdminRole.Location = new System.Drawing.Point(150, 28);
            this.lblAdminRole.Name = "lblAdminRole";
            this.lblAdminRole.Size = new System.Drawing.Size(99, 37);
            this.lblAdminRole.Text = "Admin";

            this.lblAdminPerm.BackColor = System.Drawing.Color.Transparent;
            this.lblAdminPerm.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblAdminPerm.ForeColor = System.Drawing.Color.FromArgb(110, 88, 76);
            this.lblAdminPerm.Location = new System.Drawing.Point(153, 72);
            this.lblAdminPerm.Name = "lblAdminPerm";
            this.lblAdminPerm.Size = new System.Drawing.Size(500, 50);
            this.lblAdminPerm.Text = "Admin accounts can update order status and inventory. When this is off, Admins can only view.";

            this.tglAdminPermission.Location = new System.Drawing.Point(735, 42);
            this.tglAdminPermission.Name = "tglAdminPermission";
            this.tglAdminPermission.Size = new System.Drawing.Size(90, 44);
            this.tglAdminPermission.TabIndex = 2;
            this.tglAdminPermission.CheckedChanged += new System.EventHandler(this.tglAdminPermission_CheckedChanged);

            this.lblAdminStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblAdminStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAdminStatus.Location = new System.Drawing.Point(690, 92);
            this.lblAdminStatus.Name = "lblAdminStatus";
            this.lblAdminStatus.Size = new System.Drawing.Size(150, 22);
            this.lblAdminStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblNote.BackColor = System.Drawing.Color.Transparent;
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(110, 88, 76);
            this.lblNote.Location = new System.Drawing.Point(42, 465);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(860, 60);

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
            this.Name = "PermissionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SLAC BUCKS - Permission";
            this.Load += new System.EventHandler(this.PermissionForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.pnlUser.ResumeLayout(false);
            this.pnlUser.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUsers)).EndInit();
            this.pnlAdmin.ResumeLayout(false);
            this.pnlAdmin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAdmin)).EndInit();
            this.ResumeLayout(false);
        }

        private SlacBucksKiosk.RoundedPanel pnlHeader;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblShopName;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblUser;
        private SlacBucksKiosk.AdminSidebar sidebar;
        private SlacBucksKiosk.RoundedPanel pnlContent;
        private System.Windows.Forms.Label lblPermTitle;
        private System.Windows.Forms.Label lblPermSub;
        private SlacBucksKiosk.RoundedPanel pnlUser;
        private System.Windows.Forms.PictureBox picUsers;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.Label lblUserPerm;
        private SlacBucksKiosk.ToggleSwitch tglUserPermission;
        private System.Windows.Forms.Label lblUserStatus;
        private SlacBucksKiosk.RoundedPanel pnlAdmin;
        private System.Windows.Forms.PictureBox picAdmin;
        private System.Windows.Forms.Label lblAdminRole;
        private System.Windows.Forms.Label lblAdminPerm;
        private SlacBucksKiosk.ToggleSwitch tglAdminPermission;
        private System.Windows.Forms.Label lblAdminStatus;
        private System.Windows.Forms.Label lblNote;
    }
}
