namespace SlacBucksKiosk
{
    partial class SuperAdminForm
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
            this.tabSuper = new System.Windows.Forms.TabControl();
            this.tabAccounts = new System.Windows.Forms.TabPage();
            this.dgvAccounts = new System.Windows.Forms.DataGridView();
            this.grpAccount = new System.Windows.Forms.GroupBox();
            this.lblNewUsername = new System.Windows.Forms.Label();
            this.txtNewUsername = new System.Windows.Forms.TextBox();
            this.lblNewFullName = new System.Windows.Forms.Label();
            this.txtNewFullName = new System.Windows.Forms.TextBox();
            this.lblNewPassword = new System.Windows.Forms.Label();
            this.txtNewPassword = new System.Windows.Forms.TextBox();
            this.lblNewRole = new System.Windows.Forms.Label();
            this.cboNewRole = new System.Windows.Forms.ComboBox();
            this.btnCreateAccount = new SlacBucksKiosk.RoundedButton();
            this.btnResetPassword = new SlacBucksKiosk.RoundedButton();
            this.btnToggleActive = new SlacBucksKiosk.RoundedButton();
            this.btnRemoveAccount = new SlacBucksKiosk.RoundedButton();
            this.tabMenu = new System.Windows.Forms.TabPage();
            this.cboMenuFilter = new System.Windows.Forms.ComboBox();
            this.dgvMenu = new System.Windows.Forms.DataGridView();
            this.lblMenuName = new System.Windows.Forms.Label();
            this.txtMenuName = new System.Windows.Forms.TextBox();
            this.lblMenuCategory = new System.Windows.Forms.Label();
            this.cboMenuCategory = new System.Windows.Forms.ComboBox();
            this.lblRegularPrice = new System.Windows.Forms.Label();
            this.nudRegularPrice = new System.Windows.Forms.NumericUpDown();
            this.lblUpsizePrice = new System.Windows.Forms.Label();
            this.nudUpsizePrice = new System.Windows.Forms.NumericUpDown();
            this.chkHasSizes = new System.Windows.Forms.CheckBox();
            this.chkAvailable = new System.Windows.Forms.CheckBox();
            this.lblMenuDescription = new System.Windows.Forms.Label();
            this.txtMenuDescription = new System.Windows.Forms.TextBox();
            this.lblRecipe = new System.Windows.Forms.Label();
            this.txtRecipe = new System.Windows.Forms.TextBox();
            this.btnAddMenu = new SlacBucksKiosk.RoundedButton();
            this.btnUpdateMenu = new SlacBucksKiosk.RoundedButton();
            this.btnDeleteMenu = new SlacBucksKiosk.RoundedButton();
            this.btnClearMenu = new SlacBucksKiosk.RoundedButton();
            this.picMenuPhoto = new System.Windows.Forms.PictureBox();
            this.btnChoosePhoto = new SlacBucksKiosk.RoundedButton();
            this.btnRemovePhoto = new SlacBucksKiosk.RoundedButton();
            this.lblPhotoInfo = new System.Windows.Forms.Label();
            this.tabAudit = new System.Windows.Forms.TabPage();
            this.lblAuditFrom = new System.Windows.Forms.Label();
            this.dtpAuditFrom = new System.Windows.Forms.DateTimePicker();
            this.lblAuditTo = new System.Windows.Forms.Label();
            this.dtpAuditTo = new System.Windows.Forms.DateTimePicker();
            this.txtAuditSearch = new System.Windows.Forms.TextBox();
            this.btnAuditSearch = new SlacBucksKiosk.RoundedButton();
            this.dgvAudit = new System.Windows.Forms.DataGridView();
            this.lblAuditCount = new System.Windows.Forms.Label();
            this.tabBackup = new System.Windows.Forms.TabPage();
            this.lblBackupInfo = new System.Windows.Forms.Label();
            this.btnBackupNow = new SlacBucksKiosk.RoundedButton();
            this.lstBackups = new System.Windows.Forms.ListBox();
            this.btnRestore = new SlacBucksKiosk.RoundedButton();
            this.btnOpenBackupFolder = new SlacBucksKiosk.RoundedButton();
            this.lblDanger = new System.Windows.Forms.Label();
            this.btnClearOrders = new SlacBucksKiosk.RoundedButton();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlContent.SuspendLayout();
            this.tabSuper.SuspendLayout();
            this.tabAccounts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccounts)).BeginInit();
            this.grpAccount.SuspendLayout();
            this.tabMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRegularPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpsizePrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMenuPhoto)).BeginInit();
            this.tabAudit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAudit)).BeginInit();
            this.tabBackup.SuspendLayout();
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
            this.lblPageTitle.Size = new System.Drawing.Size(141, 32);
            this.lblPageTitle.Text = "Super Admin";

            this.lblUser.BackColor = System.Drawing.Color.Transparent;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.lblUser.Location = new System.Drawing.Point(820, 27);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(395, 26);
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.sidebar.ActivePage = "Super Admin";
            this.sidebar.Location = new System.Drawing.Point(20, 110);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(280, 595);
            this.sidebar.TabIndex = 0;

            this.pnlContent.Controls.Add(this.tabSuper);
            this.pnlContent.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.pnlContent.Location = new System.Drawing.Point(315, 110);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Radius = 30;
            this.pnlContent.Size = new System.Drawing.Size(945, 595);

            this.tabSuper.Controls.Add(this.tabAccounts);
            this.tabSuper.Controls.Add(this.tabMenu);
            this.tabSuper.Controls.Add(this.tabAudit);
            this.tabSuper.Controls.Add(this.tabBackup);
            this.tabSuper.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tabSuper.ItemSize = new System.Drawing.Size(140, 32);
            this.tabSuper.Location = new System.Drawing.Point(20, 20);
            this.tabSuper.Name = "tabSuper";
            this.tabSuper.SelectedIndex = 0;
            this.tabSuper.Size = new System.Drawing.Size(905, 555);
            this.tabSuper.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabSuper.TabIndex = 1;

            this.tabAccounts.BackColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.tabAccounts.Controls.Add(this.grpAccount);
            this.tabAccounts.Controls.Add(this.dgvAccounts);
            this.tabAccounts.Location = new System.Drawing.Point(4, 36);
            this.tabAccounts.Name = "tabAccounts";
            this.tabAccounts.Padding = new System.Windows.Forms.Padding(3);
            this.tabAccounts.Size = new System.Drawing.Size(897, 515);
            this.tabAccounts.TabIndex = 0;
            this.tabAccounts.Text = "Accounts";

            this.dgvAccounts.Location = new System.Drawing.Point(15, 15);
            this.dgvAccounts.Name = "dgvAccounts";
            this.dgvAccounts.Size = new System.Drawing.Size(520, 485);
            this.dgvAccounts.TabIndex = 2;

            this.grpAccount.Controls.Add(this.btnRemoveAccount);
            this.grpAccount.Controls.Add(this.btnToggleActive);
            this.grpAccount.Controls.Add(this.btnResetPassword);
            this.grpAccount.Controls.Add(this.btnCreateAccount);
            this.grpAccount.Controls.Add(this.cboNewRole);
            this.grpAccount.Controls.Add(this.lblNewRole);
            this.grpAccount.Controls.Add(this.txtNewPassword);
            this.grpAccount.Controls.Add(this.lblNewPassword);
            this.grpAccount.Controls.Add(this.txtNewFullName);
            this.grpAccount.Controls.Add(this.lblNewFullName);
            this.grpAccount.Controls.Add(this.txtNewUsername);
            this.grpAccount.Controls.Add(this.lblNewUsername);
            this.grpAccount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpAccount.Location = new System.Drawing.Point(550, 10);
            this.grpAccount.Name = "grpAccount";
            this.grpAccount.Size = new System.Drawing.Size(330, 490);
            this.grpAccount.TabIndex = 3;
            this.grpAccount.TabStop = false;
            this.grpAccount.Text = "Account";

            this.lblNewUsername.AutoSize = true;
            this.lblNewUsername.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNewUsername.Location = new System.Drawing.Point(15, 28);
            this.lblNewUsername.Name = "lblNewUsername";
            this.lblNewUsername.Text = "Username";

            this.txtNewUsername.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtNewUsername.Location = new System.Drawing.Point(15, 49);
            this.txtNewUsername.MaxLength = 20;
            this.txtNewUsername.Name = "txtNewUsername";
            this.txtNewUsername.Size = new System.Drawing.Size(300, 26);
            this.txtNewUsername.TabIndex = 4;

            this.lblNewFullName.AutoSize = true;
            this.lblNewFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNewFullName.Location = new System.Drawing.Point(15, 84);
            this.lblNewFullName.Name = "lblNewFullName";
            this.lblNewFullName.Text = "Full name";

            this.txtNewFullName.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtNewFullName.Location = new System.Drawing.Point(15, 105);
            this.txtNewFullName.MaxLength = 40;
            this.txtNewFullName.Name = "txtNewFullName";
            this.txtNewFullName.Size = new System.Drawing.Size(300, 26);
            this.txtNewFullName.TabIndex = 5;

            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNewPassword.Location = new System.Drawing.Point(15, 140);
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.Text = "Password (at least 6 characters)";

            this.txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtNewPassword.Location = new System.Drawing.Point(15, 161);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.Size = new System.Drawing.Size(300, 26);
            this.txtNewPassword.TabIndex = 6;
            this.txtNewPassword.UseSystemPasswordChar = true;

            this.lblNewRole.AutoSize = true;
            this.lblNewRole.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNewRole.Location = new System.Drawing.Point(15, 196);
            this.lblNewRole.Name = "lblNewRole";
            this.lblNewRole.Text = "Role";

            this.cboNewRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNewRole.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cboNewRole.Location = new System.Drawing.Point(15, 217);
            this.cboNewRole.Name = "cboNewRole";
            this.cboNewRole.Size = new System.Drawing.Size(300, 27);
            this.cboNewRole.TabIndex = 7;

            this.btnCreateAccount.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnCreateAccount.ForeColor = System.Drawing.Color.White;
            this.btnCreateAccount.Location = new System.Drawing.Point(15, 262);
            this.btnCreateAccount.Name = "btnCreateAccount";
            this.btnCreateAccount.Radius = 18;
            this.btnCreateAccount.Size = new System.Drawing.Size(300, 40);
            this.btnCreateAccount.TabIndex = 8;
            this.btnCreateAccount.Text = "Create Account";
            this.btnCreateAccount.Click += new System.EventHandler(this.btnCreateAccount_Click);

            this.btnResetPassword.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.btnResetPassword.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnResetPassword.Location = new System.Drawing.Point(15, 330);
            this.btnResetPassword.Name = "btnResetPassword";
            this.btnResetPassword.Radius = 18;
            this.btnResetPassword.Size = new System.Drawing.Size(300, 40);
            this.btnResetPassword.TabIndex = 9;
            this.btnResetPassword.Text = "Reset Password of Selected";
            this.btnResetPassword.Click += new System.EventHandler(this.btnResetPassword_Click);

            this.btnToggleActive.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.btnToggleActive.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnToggleActive.Location = new System.Drawing.Point(15, 380);
            this.btnToggleActive.Name = "btnToggleActive";
            this.btnToggleActive.Radius = 18;
            this.btnToggleActive.Size = new System.Drawing.Size(300, 40);
            this.btnToggleActive.TabIndex = 10;
            this.btnToggleActive.Text = "Enable / Disable Selected";
            this.btnToggleActive.Click += new System.EventHandler(this.btnToggleActive_Click);

            this.btnRemoveAccount.FillColor = System.Drawing.Color.FromArgb(150, 40, 30);
            this.btnRemoveAccount.ForeColor = System.Drawing.Color.White;
            this.btnRemoveAccount.Location = new System.Drawing.Point(15, 430);
            this.btnRemoveAccount.Name = "btnRemoveAccount";
            this.btnRemoveAccount.Radius = 18;
            this.btnRemoveAccount.Size = new System.Drawing.Size(300, 40);
            this.btnRemoveAccount.TabIndex = 11;
            this.btnRemoveAccount.Text = "Remove Selected";
            this.btnRemoveAccount.Click += new System.EventHandler(this.btnRemoveAccount_Click);

            this.tabMenu.BackColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.tabMenu.Controls.Add(this.lblPhotoInfo);
            this.tabMenu.Controls.Add(this.btnRemovePhoto);
            this.tabMenu.Controls.Add(this.btnChoosePhoto);
            this.tabMenu.Controls.Add(this.picMenuPhoto);
            this.tabMenu.Controls.Add(this.btnClearMenu);
            this.tabMenu.Controls.Add(this.btnDeleteMenu);
            this.tabMenu.Controls.Add(this.btnUpdateMenu);
            this.tabMenu.Controls.Add(this.btnAddMenu);
            this.tabMenu.Controls.Add(this.txtRecipe);
            this.tabMenu.Controls.Add(this.lblRecipe);
            this.tabMenu.Controls.Add(this.txtMenuDescription);
            this.tabMenu.Controls.Add(this.lblMenuDescription);
            this.tabMenu.Controls.Add(this.chkAvailable);
            this.tabMenu.Controls.Add(this.chkHasSizes);
            this.tabMenu.Controls.Add(this.nudUpsizePrice);
            this.tabMenu.Controls.Add(this.lblUpsizePrice);
            this.tabMenu.Controls.Add(this.nudRegularPrice);
            this.tabMenu.Controls.Add(this.lblRegularPrice);
            this.tabMenu.Controls.Add(this.cboMenuCategory);
            this.tabMenu.Controls.Add(this.lblMenuCategory);
            this.tabMenu.Controls.Add(this.txtMenuName);
            this.tabMenu.Controls.Add(this.lblMenuName);
            this.tabMenu.Controls.Add(this.dgvMenu);
            this.tabMenu.Controls.Add(this.cboMenuFilter);
            this.tabMenu.Location = new System.Drawing.Point(4, 36);
            this.tabMenu.Name = "tabMenu";
            this.tabMenu.Padding = new System.Windows.Forms.Padding(3);
            this.tabMenu.Size = new System.Drawing.Size(897, 515);
            this.tabMenu.TabIndex = 1;
            this.tabMenu.Text = "Menu";

            this.cboMenuFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMenuFilter.Location = new System.Drawing.Point(15, 12);
            this.cboMenuFilter.Name = "cboMenuFilter";
            this.cboMenuFilter.Size = new System.Drawing.Size(470, 25);
            this.cboMenuFilter.TabIndex = 12;
            this.cboMenuFilter.SelectedIndexChanged += new System.EventHandler(this.cboMenuFilter_SelectedIndexChanged);

            this.dgvMenu.Location = new System.Drawing.Point(15, 45);
            this.dgvMenu.Name = "dgvMenu";
            this.dgvMenu.Size = new System.Drawing.Size(470, 455);
            this.dgvMenu.TabIndex = 13;
            this.dgvMenu.SelectionChanged += new System.EventHandler(this.dgvMenu_SelectionChanged);

            this.lblMenuName.AutoSize = true;
            this.lblMenuName.Location = new System.Drawing.Point(500, 10);
            this.lblMenuName.Name = "lblMenuName";
            this.lblMenuName.Text = "Item name";

            this.txtMenuName.Location = new System.Drawing.Point(500, 31);
            this.txtMenuName.MaxLength = 50;
            this.txtMenuName.Name = "txtMenuName";
            this.txtMenuName.Size = new System.Drawing.Size(380, 25);
            this.txtMenuName.TabIndex = 14;

            this.lblMenuCategory.AutoSize = true;
            this.lblMenuCategory.Location = new System.Drawing.Point(500, 62);
            this.lblMenuCategory.Name = "lblMenuCategory";
            this.lblMenuCategory.Text = "Category";

            this.cboMenuCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMenuCategory.Location = new System.Drawing.Point(500, 83);
            this.cboMenuCategory.Name = "cboMenuCategory";
            this.cboMenuCategory.Size = new System.Drawing.Size(380, 25);
            this.cboMenuCategory.TabIndex = 15;
            this.cboMenuCategory.SelectedIndexChanged += new System.EventHandler(this.cboMenuCategory_SelectedIndexChanged);

            this.lblRegularPrice.AutoSize = true;
            this.lblRegularPrice.Location = new System.Drawing.Point(500, 114);
            this.lblRegularPrice.Name = "lblRegularPrice";
            this.lblRegularPrice.Text = "Regular price";

            this.nudRegularPrice.DecimalPlaces = 2;
            this.nudRegularPrice.Location = new System.Drawing.Point(500, 135);
            this.nudRegularPrice.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            this.nudRegularPrice.Name = "nudRegularPrice";
            this.nudRegularPrice.Size = new System.Drawing.Size(180, 25);
            this.nudRegularPrice.TabIndex = 16;

            this.lblUpsizePrice.AutoSize = true;
            this.lblUpsizePrice.Location = new System.Drawing.Point(700, 114);
            this.lblUpsizePrice.Name = "lblUpsizePrice";
            this.lblUpsizePrice.Text = "Upsize price";

            this.nudUpsizePrice.DecimalPlaces = 2;
            this.nudUpsizePrice.Location = new System.Drawing.Point(700, 135);
            this.nudUpsizePrice.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            this.nudUpsizePrice.Name = "nudUpsizePrice";
            this.nudUpsizePrice.Size = new System.Drawing.Size(180, 25);
            this.nudUpsizePrice.TabIndex = 17;

            this.chkHasSizes.AutoSize = true;
            this.chkHasSizes.Location = new System.Drawing.Point(502, 170);
            this.chkHasSizes.Name = "chkHasSizes";
            this.chkHasSizes.TabIndex = 18;
            this.chkHasSizes.Text = "Has Regular / Upsize";
            this.chkHasSizes.CheckedChanged += new System.EventHandler(this.chkHasSizes_CheckedChanged);

            this.chkAvailable.AutoSize = true;
            this.chkAvailable.Location = new System.Drawing.Point(702, 170);
            this.chkAvailable.Name = "chkAvailable";
            this.chkAvailable.TabIndex = 19;
            this.chkAvailable.Text = "Available on kiosk";

            this.lblMenuDescription.AutoSize = true;
            this.lblMenuDescription.Location = new System.Drawing.Point(500, 196);
            this.lblMenuDescription.Name = "lblMenuDescription";
            this.lblMenuDescription.Text = "Description";

            this.txtMenuDescription.Location = new System.Drawing.Point(500, 216);
            this.txtMenuDescription.MaxLength = 150;
            this.txtMenuDescription.Multiline = true;
            this.txtMenuDescription.Name = "txtMenuDescription";
            this.txtMenuDescription.Size = new System.Drawing.Size(380, 40);
            this.txtMenuDescription.TabIndex = 20;

            this.lblRecipe.AutoSize = true;
            this.lblRecipe.Location = new System.Drawing.Point(500, 262);
            this.lblRecipe.Name = "lblRecipe";
            this.lblRecipe.Text = "Recipe (Ingredient:Amount; ...)  CUP_HOT / CUP_COLD = cup";

            this.txtRecipe.Location = new System.Drawing.Point(500, 282);
            this.txtRecipe.Multiline = true;
            this.txtRecipe.Name = "txtRecipe";
            this.txtRecipe.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRecipe.Size = new System.Drawing.Size(380, 56);
            this.txtRecipe.TabIndex = 21;

            this.picMenuPhoto.BackColor = System.Drawing.Color.FromArgb(3, 59, 51);
            this.picMenuPhoto.Location = new System.Drawing.Point(500, 346);
            this.picMenuPhoto.Name = "picMenuPhoto";
            this.picMenuPhoto.Size = new System.Drawing.Size(76, 76);
            this.picMenuPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMenuPhoto.TabStop = false;

            this.btnChoosePhoto.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.btnChoosePhoto.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnChoosePhoto.Location = new System.Drawing.Point(588, 346);
            this.btnChoosePhoto.Name = "btnChoosePhoto";
            this.btnChoosePhoto.Radius = 16;
            this.btnChoosePhoto.Size = new System.Drawing.Size(142, 34);
            this.btnChoosePhoto.TabIndex = 22;
            this.btnChoosePhoto.Text = "Choose Photo...";
            this.btnChoosePhoto.Click += new System.EventHandler(this.btnChoosePhoto_Click);

            this.btnRemovePhoto.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.btnRemovePhoto.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnRemovePhoto.Location = new System.Drawing.Point(738, 346);
            this.btnRemovePhoto.Name = "btnRemovePhoto";
            this.btnRemovePhoto.Radius = 16;
            this.btnRemovePhoto.Size = new System.Drawing.Size(142, 34);
            this.btnRemovePhoto.TabIndex = 22;
            this.btnRemovePhoto.Text = "Remove Photo";
            this.btnRemovePhoto.Click += new System.EventHandler(this.btnRemovePhoto_Click);

            this.lblPhotoInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblPhotoInfo.ForeColor = System.Drawing.Color.FromArgb(110, 88, 76);
            this.lblPhotoInfo.Location = new System.Drawing.Point(588, 384);
            this.lblPhotoInfo.Name = "lblPhotoInfo";
            this.lblPhotoInfo.Size = new System.Drawing.Size(292, 40);

            this.btnAddMenu.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnAddMenu.ForeColor = System.Drawing.Color.White;
            this.btnAddMenu.Location = new System.Drawing.Point(500, 432);
            this.btnAddMenu.Name = "btnAddMenu";
            this.btnAddMenu.Radius = 18;
            this.btnAddMenu.Size = new System.Drawing.Size(185, 34);
            this.btnAddMenu.TabIndex = 22;
            this.btnAddMenu.Text = "Add New Item";
            this.btnAddMenu.Click += new System.EventHandler(this.btnAddMenu_Click);

            this.btnUpdateMenu.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnUpdateMenu.ForeColor = System.Drawing.Color.White;
            this.btnUpdateMenu.Location = new System.Drawing.Point(695, 432);
            this.btnUpdateMenu.Name = "btnUpdateMenu";
            this.btnUpdateMenu.Radius = 18;
            this.btnUpdateMenu.Size = new System.Drawing.Size(185, 34);
            this.btnUpdateMenu.TabIndex = 23;
            this.btnUpdateMenu.Text = "Save Changes";
            this.btnUpdateMenu.Click += new System.EventHandler(this.btnUpdateMenu_Click);

            this.btnDeleteMenu.FillColor = System.Drawing.Color.FromArgb(150, 40, 30);
            this.btnDeleteMenu.ForeColor = System.Drawing.Color.White;
            this.btnDeleteMenu.Location = new System.Drawing.Point(500, 472);
            this.btnDeleteMenu.Name = "btnDeleteMenu";
            this.btnDeleteMenu.Radius = 18;
            this.btnDeleteMenu.Size = new System.Drawing.Size(185, 34);
            this.btnDeleteMenu.TabIndex = 24;
            this.btnDeleteMenu.Text = "Delete Item";
            this.btnDeleteMenu.Click += new System.EventHandler(this.btnDeleteMenu_Click);

            this.btnClearMenu.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.btnClearMenu.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnClearMenu.Location = new System.Drawing.Point(695, 472);
            this.btnClearMenu.Name = "btnClearMenu";
            this.btnClearMenu.Radius = 18;
            this.btnClearMenu.Size = new System.Drawing.Size(185, 34);
            this.btnClearMenu.TabIndex = 25;
            this.btnClearMenu.Text = "Clear Fields";
            this.btnClearMenu.Click += new System.EventHandler(this.btnClearMenu_Click);

            this.tabAudit.BackColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.tabAudit.Controls.Add(this.lblAuditCount);
            this.tabAudit.Controls.Add(this.dgvAudit);
            this.tabAudit.Controls.Add(this.btnAuditSearch);
            this.tabAudit.Controls.Add(this.txtAuditSearch);
            this.tabAudit.Controls.Add(this.dtpAuditTo);
            this.tabAudit.Controls.Add(this.lblAuditTo);
            this.tabAudit.Controls.Add(this.dtpAuditFrom);
            this.tabAudit.Controls.Add(this.lblAuditFrom);
            this.tabAudit.Location = new System.Drawing.Point(4, 36);
            this.tabAudit.Name = "tabAudit";
            this.tabAudit.Size = new System.Drawing.Size(897, 515);
            this.tabAudit.TabIndex = 2;
            this.tabAudit.Text = "Audit Log";

            this.lblAuditFrom.AutoSize = true;
            this.lblAuditFrom.Location = new System.Drawing.Point(15, 19);
            this.lblAuditFrom.Name = "lblAuditFrom";
            this.lblAuditFrom.Text = "From:";

            this.dtpAuditFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpAuditFrom.Location = new System.Drawing.Point(62, 15);
            this.dtpAuditFrom.Name = "dtpAuditFrom";
            this.dtpAuditFrom.Size = new System.Drawing.Size(130, 25);
            this.dtpAuditFrom.TabIndex = 26;

            this.lblAuditTo.AutoSize = true;
            this.lblAuditTo.Location = new System.Drawing.Point(205, 19);
            this.lblAuditTo.Name = "lblAuditTo";
            this.lblAuditTo.Text = "To:";

            this.dtpAuditTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpAuditTo.Location = new System.Drawing.Point(235, 15);
            this.dtpAuditTo.Name = "dtpAuditTo";
            this.dtpAuditTo.Size = new System.Drawing.Size(130, 25);
            this.dtpAuditTo.TabIndex = 27;

            this.txtAuditSearch.Location = new System.Drawing.Point(380, 15);
            this.txtAuditSearch.Name = "txtAuditSearch";
            this.txtAuditSearch.Size = new System.Drawing.Size(320, 25);
            this.txtAuditSearch.TabIndex = 28;
            this.txtAuditSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAuditSearch_KeyDown);

            this.btnAuditSearch.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnAuditSearch.ForeColor = System.Drawing.Color.White;
            this.btnAuditSearch.Location = new System.Drawing.Point(715, 10);
            this.btnAuditSearch.Name = "btnAuditSearch";
            this.btnAuditSearch.Radius = 16;
            this.btnAuditSearch.Size = new System.Drawing.Size(165, 36);
            this.btnAuditSearch.TabIndex = 29;
            this.btnAuditSearch.Text = "Search";
            this.btnAuditSearch.Click += new System.EventHandler(this.btnAuditSearch_Click);

            this.dgvAudit.Location = new System.Drawing.Point(15, 55);
            this.dgvAudit.Name = "dgvAudit";
            this.dgvAudit.Size = new System.Drawing.Size(865, 420);
            this.dgvAudit.TabIndex = 30;

            this.lblAuditCount.Location = new System.Drawing.Point(15, 482);
            this.lblAuditCount.Name = "lblAuditCount";
            this.lblAuditCount.Size = new System.Drawing.Size(865, 24);

            this.tabBackup.BackColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.tabBackup.Controls.Add(this.btnClearOrders);
            this.tabBackup.Controls.Add(this.lblDanger);
            this.tabBackup.Controls.Add(this.btnOpenBackupFolder);
            this.tabBackup.Controls.Add(this.btnRestore);
            this.tabBackup.Controls.Add(this.lstBackups);
            this.tabBackup.Controls.Add(this.btnBackupNow);
            this.tabBackup.Controls.Add(this.lblBackupInfo);
            this.tabBackup.Location = new System.Drawing.Point(4, 36);
            this.tabBackup.Name = "tabBackup";
            this.tabBackup.Size = new System.Drawing.Size(897, 515);
            this.tabBackup.TabIndex = 3;
            this.tabBackup.Text = "Backup";

            this.lblBackupInfo.Location = new System.Drawing.Point(15, 15);
            this.lblBackupInfo.Name = "lblBackupInfo";
            this.lblBackupInfo.Size = new System.Drawing.Size(865, 44);
            this.lblBackupInfo.Text = "A backup copies every data file (orders, menu, inventory, accounts, settings and audit log) into its own dated folder. Restoring a backup replaces the current data.";

            this.btnBackupNow.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnBackupNow.ForeColor = System.Drawing.Color.White;
            this.btnBackupNow.Location = new System.Drawing.Point(15, 70);
            this.btnBackupNow.Name = "btnBackupNow";
            this.btnBackupNow.Radius = 18;
            this.btnBackupNow.Size = new System.Drawing.Size(220, 42);
            this.btnBackupNow.TabIndex = 31;
            this.btnBackupNow.Text = "Back Up Now";
            this.btnBackupNow.Click += new System.EventHandler(this.btnBackupNow_Click);

            this.lstBackups.ItemHeight = 17;
            this.lstBackups.Location = new System.Drawing.Point(15, 125);
            this.lstBackups.Name = "lstBackups";
            this.lstBackups.Size = new System.Drawing.Size(500, 225);
            this.lstBackups.TabIndex = 32;

            this.btnRestore.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.btnRestore.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnRestore.Location = new System.Drawing.Point(535, 125);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Radius = 18;
            this.btnRestore.Size = new System.Drawing.Size(220, 42);
            this.btnRestore.TabIndex = 33;
            this.btnRestore.Text = "Restore Selected";
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);

            this.btnOpenBackupFolder.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.btnOpenBackupFolder.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnOpenBackupFolder.Location = new System.Drawing.Point(535, 177);
            this.btnOpenBackupFolder.Name = "btnOpenBackupFolder";
            this.btnOpenBackupFolder.Radius = 18;
            this.btnOpenBackupFolder.Size = new System.Drawing.Size(220, 42);
            this.btnOpenBackupFolder.TabIndex = 34;
            this.btnOpenBackupFolder.Text = "Open Backup Folder";
            this.btnOpenBackupFolder.Click += new System.EventHandler(this.btnOpenBackupFolder_Click);

            this.lblDanger.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDanger.ForeColor = System.Drawing.Color.FromArgb(150, 40, 30);
            this.lblDanger.Location = new System.Drawing.Point(15, 375);
            this.lblDanger.Name = "lblDanger";
            this.lblDanger.Size = new System.Drawing.Size(865, 44);
            this.lblDanger.Text = "Clear all orders removes every order and sales record (including the sample data). A backup is made first so it can be restored.";

            this.btnClearOrders.FillColor = System.Drawing.Color.FromArgb(150, 40, 30);
            this.btnClearOrders.ForeColor = System.Drawing.Color.White;
            this.btnClearOrders.Location = new System.Drawing.Point(15, 425);
            this.btnClearOrders.Name = "btnClearOrders";
            this.btnClearOrders.Radius = 18;
            this.btnClearOrders.Size = new System.Drawing.Size(220, 42);
            this.btnClearOrders.TabIndex = 35;
            this.btnClearOrders.Text = "Clear All Orders";
            this.btnClearOrders.Click += new System.EventHandler(this.btnClearOrders_Click);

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
            this.Name = "SuperAdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SLAC BUCKS - Super Admin";
            this.Load += new System.EventHandler(this.SuperAdminForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlContent.ResumeLayout(false);
            this.tabSuper.ResumeLayout(false);
            this.tabAccounts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAccounts)).EndInit();
            this.grpAccount.ResumeLayout(false);
            this.grpAccount.PerformLayout();
            this.tabMenu.ResumeLayout(false);
            this.tabMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudRegularPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUpsizePrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMenuPhoto)).EndInit();
            this.tabAudit.ResumeLayout(false);
            this.tabAudit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAudit)).EndInit();
            this.tabBackup.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private SlacBucksKiosk.RoundedPanel pnlHeader;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblShopName;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblUser;
        private SlacBucksKiosk.AdminSidebar sidebar;
        private SlacBucksKiosk.RoundedPanel pnlContent;
        private System.Windows.Forms.TabControl tabSuper;
        private System.Windows.Forms.TabPage tabAccounts;
        private System.Windows.Forms.DataGridView dgvAccounts;
        private System.Windows.Forms.GroupBox grpAccount;
        private System.Windows.Forms.Label lblNewUsername;
        private System.Windows.Forms.TextBox txtNewUsername;
        private System.Windows.Forms.Label lblNewFullName;
        private System.Windows.Forms.TextBox txtNewFullName;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.Label lblNewRole;
        private System.Windows.Forms.ComboBox cboNewRole;
        private SlacBucksKiosk.RoundedButton btnCreateAccount;
        private SlacBucksKiosk.RoundedButton btnResetPassword;
        private SlacBucksKiosk.RoundedButton btnToggleActive;
        private SlacBucksKiosk.RoundedButton btnRemoveAccount;
        private System.Windows.Forms.TabPage tabMenu;
        private System.Windows.Forms.ComboBox cboMenuFilter;
        private System.Windows.Forms.DataGridView dgvMenu;
        private System.Windows.Forms.Label lblMenuName;
        private System.Windows.Forms.TextBox txtMenuName;
        private System.Windows.Forms.Label lblMenuCategory;
        private System.Windows.Forms.ComboBox cboMenuCategory;
        private System.Windows.Forms.Label lblRegularPrice;
        private System.Windows.Forms.NumericUpDown nudRegularPrice;
        private System.Windows.Forms.Label lblUpsizePrice;
        private System.Windows.Forms.NumericUpDown nudUpsizePrice;
        private System.Windows.Forms.CheckBox chkHasSizes;
        private System.Windows.Forms.CheckBox chkAvailable;
        private System.Windows.Forms.Label lblMenuDescription;
        private System.Windows.Forms.TextBox txtMenuDescription;
        private System.Windows.Forms.Label lblRecipe;
        private System.Windows.Forms.TextBox txtRecipe;
        private SlacBucksKiosk.RoundedButton btnAddMenu;
        private SlacBucksKiosk.RoundedButton btnUpdateMenu;
        private SlacBucksKiosk.RoundedButton btnDeleteMenu;
        private SlacBucksKiosk.RoundedButton btnClearMenu;
        private System.Windows.Forms.PictureBox picMenuPhoto;
        private SlacBucksKiosk.RoundedButton btnChoosePhoto;
        private SlacBucksKiosk.RoundedButton btnRemovePhoto;
        private System.Windows.Forms.Label lblPhotoInfo;
        private System.Windows.Forms.TabPage tabAudit;
        private System.Windows.Forms.Label lblAuditFrom;
        private System.Windows.Forms.DateTimePicker dtpAuditFrom;
        private System.Windows.Forms.Label lblAuditTo;
        private System.Windows.Forms.DateTimePicker dtpAuditTo;
        private System.Windows.Forms.TextBox txtAuditSearch;
        private SlacBucksKiosk.RoundedButton btnAuditSearch;
        private System.Windows.Forms.DataGridView dgvAudit;
        private System.Windows.Forms.Label lblAuditCount;
        private System.Windows.Forms.TabPage tabBackup;
        private System.Windows.Forms.Label lblBackupInfo;
        private SlacBucksKiosk.RoundedButton btnBackupNow;
        private System.Windows.Forms.ListBox lstBackups;
        private SlacBucksKiosk.RoundedButton btnRestore;
        private SlacBucksKiosk.RoundedButton btnOpenBackupFolder;
        private System.Windows.Forms.Label lblDanger;
        private SlacBucksKiosk.RoundedButton btnClearOrders;
    }
}
