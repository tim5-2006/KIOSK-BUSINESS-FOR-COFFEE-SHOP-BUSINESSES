namespace SlacBucksKiosk
{
    partial class InventoryForm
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
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.chkLowOnly = new System.Windows.Forms.CheckBox();
            this.lblLowStock = new System.Windows.Forms.Label();
            this.dgvInventory = new System.Windows.Forms.DataGridView();
            this.colItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReorder = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpAdjust = new System.Windows.Forms.GroupBox();
            this.lblSelected = new System.Windows.Forms.Label();
            this.lblCurrentStock = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.nudAdjust = new System.Windows.Forms.NumericUpDown();
            this.lblReorder = new System.Windows.Forms.Label();
            this.nudReorder = new System.Windows.Forms.NumericUpDown();
            this.btnAddStock = new SlacBucksKiosk.RoundedButton();
            this.btnDeduct = new SlacBucksKiosk.RoundedButton();
            this.btnSetStock = new SlacBucksKiosk.RoundedButton();
            this.btnSaveReorder = new SlacBucksKiosk.RoundedButton();
            this.grpSupply = new System.Windows.Forms.GroupBox();
            this.lblItemName = new System.Windows.Forms.Label();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.lblItemCategory = new System.Windows.Forms.Label();
            this.cboItemCategory = new System.Windows.Forms.ComboBox();
            this.lblUnit = new System.Windows.Forms.Label();
            this.txtUnit = new System.Windows.Forms.TextBox();
            this.lblStartNote = new System.Windows.Forms.Label();
            this.btnAddItem = new SlacBucksKiosk.RoundedButton();
            this.btnRemoveItem = new SlacBucksKiosk.RoundedButton();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).BeginInit();
            this.grpAdjust.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAdjust)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudReorder)).BeginInit();
            this.grpSupply.SuspendLayout();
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
            this.lblPageTitle.Size = new System.Drawing.Size(112, 32);
            this.lblPageTitle.Text = "Inventory";

            this.lblUser.BackColor = System.Drawing.Color.Transparent;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.lblUser.Location = new System.Drawing.Point(820, 27);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(395, 26);
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.sidebar.ActivePage = "Inventory";
            this.sidebar.Location = new System.Drawing.Point(20, 110);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(280, 595);
            this.sidebar.TabIndex = 0;

            this.pnlContent.Controls.Add(this.grpSupply);
            this.pnlContent.Controls.Add(this.grpAdjust);
            this.pnlContent.Controls.Add(this.dgvInventory);
            this.pnlContent.Controls.Add(this.lblLowStock);
            this.pnlContent.Controls.Add(this.chkLowOnly);
            this.pnlContent.Controls.Add(this.cboCategory);
            this.pnlContent.Controls.Add(this.txtSearch);
            this.pnlContent.Controls.Add(this.lblSearch);
            this.pnlContent.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.pnlContent.Location = new System.Drawing.Point(315, 110);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Radius = 30;
            this.pnlContent.Size = new System.Drawing.Size(945, 595);

            this.lblSearch.AutoSize = true;
            this.lblSearch.BackColor = System.Drawing.Color.Transparent;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.Location = new System.Drawing.Point(25, 20);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(57, 19);
            this.lblSearch.Text = "Search:";

            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.Location = new System.Drawing.Point(88, 16);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(200, 25);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.TextChanged += new System.EventHandler(this.Filter_Changed);

            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboCategory.Location = new System.Drawing.Point(300, 16);
            this.cboCategory.Name = "cboCategory";
            this.cboCategory.Size = new System.Drawing.Size(180, 25);
            this.cboCategory.TabIndex = 2;
            this.cboCategory.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);

            this.chkLowOnly.BackColor = System.Drawing.Color.Transparent;
            this.chkLowOnly.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkLowOnly.Location = new System.Drawing.Point(495, 17);
            this.chkLowOnly.Name = "chkLowOnly";
            this.chkLowOnly.Size = new System.Drawing.Size(150, 24);
            this.chkLowOnly.TabIndex = 3;
            this.chkLowOnly.Text = "Low stock only";
            this.chkLowOnly.UseVisualStyleBackColor = false;
            this.chkLowOnly.CheckedChanged += new System.EventHandler(this.Filter_Changed);

            this.lblLowStock.BackColor = System.Drawing.Color.Transparent;
            this.lblLowStock.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLowStock.Location = new System.Drawing.Point(650, 17);
            this.lblLowStock.Name = "lblLowStock";
            this.lblLowStock.Size = new System.Drawing.Size(270, 24);
            this.lblLowStock.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.dgvInventory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colItem,
            this.colCategory,
            this.colStock,
            this.colUnit,
            this.colReorder,
            this.colStatus});
            this.dgvInventory.Location = new System.Drawing.Point(25, 55);
            this.dgvInventory.Name = "dgvInventory";
            this.dgvInventory.Size = new System.Drawing.Size(895, 300);
            this.dgvInventory.TabIndex = 4;
            this.dgvInventory.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvInventory_CellPainting);
            this.dgvInventory.SelectionChanged += new System.EventHandler(this.dgvInventory_SelectionChanged);

            this.colItem.FillWeight = 170F;
            this.colItem.HeaderText = "Item";
            this.colItem.Name = "colItem";
            this.colCategory.FillWeight = 100F;
            this.colCategory.HeaderText = "Category";
            this.colCategory.Name = "colCategory";
            this.colStock.FillWeight = 70F;
            this.colStock.HeaderText = "Stock";
            this.colStock.Name = "colStock";
            this.colUnit.FillWeight = 45F;
            this.colUnit.HeaderText = "Unit";
            this.colUnit.Name = "colUnit";
            this.colReorder.FillWeight = 70F;
            this.colReorder.HeaderText = "Reorder At";
            this.colReorder.Name = "colReorder";
            this.colStatus.FillWeight = 85F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";

            this.grpAdjust.Controls.Add(this.btnSaveReorder);
            this.grpAdjust.Controls.Add(this.btnSetStock);
            this.grpAdjust.Controls.Add(this.btnDeduct);
            this.grpAdjust.Controls.Add(this.btnAddStock);
            this.grpAdjust.Controls.Add(this.nudReorder);
            this.grpAdjust.Controls.Add(this.lblReorder);
            this.grpAdjust.Controls.Add(this.nudAdjust);
            this.grpAdjust.Controls.Add(this.lblQuantity);
            this.grpAdjust.Controls.Add(this.lblCurrentStock);
            this.grpAdjust.Controls.Add(this.lblSelected);
            this.grpAdjust.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpAdjust.Location = new System.Drawing.Point(25, 362);
            this.grpAdjust.Name = "grpAdjust";
            this.grpAdjust.Size = new System.Drawing.Size(440, 218);
            this.grpAdjust.TabStop = false;
            this.grpAdjust.Text = "Update Stock";

            this.lblSelected.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSelected.Location = new System.Drawing.Point(15, 24);
            this.lblSelected.Name = "lblSelected";
            this.lblSelected.Size = new System.Drawing.Size(410, 22);
            this.lblSelected.Text = "Selected: (none)";

            this.lblCurrentStock.Location = new System.Drawing.Point(15, 47);
            this.lblCurrentStock.Name = "lblCurrentStock";
            this.lblCurrentStock.Size = new System.Drawing.Size(410, 22);

            this.lblQuantity.Location = new System.Drawing.Point(15, 82);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(70, 22);
            this.lblQuantity.Text = "Quantity:";

            this.nudAdjust.DecimalPlaces = 2;
            this.nudAdjust.Location = new System.Drawing.Point(88, 79);
            this.nudAdjust.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudAdjust.Name = "nudAdjust";
            this.nudAdjust.Size = new System.Drawing.Size(120, 25);
            this.nudAdjust.TabIndex = 5;
            this.nudAdjust.ThousandsSeparator = true;

            this.lblReorder.Location = new System.Drawing.Point(222, 82);
            this.lblReorder.Name = "lblReorder";
            this.lblReorder.Size = new System.Drawing.Size(80, 22);
            this.lblReorder.Text = "Reorder at:";

            this.nudReorder.DecimalPlaces = 2;
            this.nudReorder.Location = new System.Drawing.Point(305, 79);
            this.nudReorder.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudReorder.Name = "nudReorder";
            this.nudReorder.Size = new System.Drawing.Size(120, 25);
            this.nudReorder.TabIndex = 6;
            this.nudReorder.ThousandsSeparator = true;

            this.btnAddStock.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnAddStock.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddStock.ForeColor = System.Drawing.Color.White;
            this.btnAddStock.Location = new System.Drawing.Point(15, 117);
            this.btnAddStock.Name = "btnAddStock";
            this.btnAddStock.Radius = 20;
            this.btnAddStock.Size = new System.Drawing.Size(200, 40);
            this.btnAddStock.TabIndex = 7;
            this.btnAddStock.Text = "Add Stock (Restock)";
            this.btnAddStock.Click += new System.EventHandler(this.btnAddStock_Click);

            this.btnDeduct.FillColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.btnDeduct.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDeduct.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnDeduct.Location = new System.Drawing.Point(225, 117);
            this.btnDeduct.Name = "btnDeduct";
            this.btnDeduct.Radius = 20;
            this.btnDeduct.Size = new System.Drawing.Size(200, 40);
            this.btnDeduct.TabIndex = 8;
            this.btnDeduct.Text = "Deduct (Used / Waste)";
            this.btnDeduct.Click += new System.EventHandler(this.btnDeduct_Click);

            this.btnSetStock.FillColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.btnSetStock.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSetStock.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnSetStock.Location = new System.Drawing.Point(15, 165);
            this.btnSetStock.Name = "btnSetStock";
            this.btnSetStock.Radius = 20;
            this.btnSetStock.Size = new System.Drawing.Size(200, 40);
            this.btnSetStock.TabIndex = 9;
            this.btnSetStock.Text = "Set Exact Count";
            this.btnSetStock.Click += new System.EventHandler(this.btnSetStock_Click);

            this.btnSaveReorder.FillColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.btnSaveReorder.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaveReorder.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnSaveReorder.Location = new System.Drawing.Point(225, 165);
            this.btnSaveReorder.Name = "btnSaveReorder";
            this.btnSaveReorder.Radius = 20;
            this.btnSaveReorder.Size = new System.Drawing.Size(200, 40);
            this.btnSaveReorder.TabIndex = 10;
            this.btnSaveReorder.Text = "Save Reorder Level";
            this.btnSaveReorder.Click += new System.EventHandler(this.btnSaveReorder_Click);

            this.grpSupply.Controls.Add(this.btnRemoveItem);
            this.grpSupply.Controls.Add(this.btnAddItem);
            this.grpSupply.Controls.Add(this.lblStartNote);
            this.grpSupply.Controls.Add(this.txtUnit);
            this.grpSupply.Controls.Add(this.lblUnit);
            this.grpSupply.Controls.Add(this.cboItemCategory);
            this.grpSupply.Controls.Add(this.lblItemCategory);
            this.grpSupply.Controls.Add(this.txtItemName);
            this.grpSupply.Controls.Add(this.lblItemName);
            this.grpSupply.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.grpSupply.Location = new System.Drawing.Point(480, 362);
            this.grpSupply.Name = "grpSupply";
            this.grpSupply.Size = new System.Drawing.Size(440, 218);
            this.grpSupply.TabStop = false;
            this.grpSupply.Text = "Add / Remove Supply";

            this.lblItemName.Location = new System.Drawing.Point(15, 30);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(85, 22);
            this.lblItemName.Text = "Item name:";

            this.txtItemName.Location = new System.Drawing.Point(105, 27);
            this.txtItemName.MaxLength = 60;
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.Size = new System.Drawing.Size(320, 25);
            this.txtItemName.TabIndex = 11;

            this.lblItemCategory.Location = new System.Drawing.Point(15, 66);
            this.lblItemCategory.Name = "lblItemCategory";
            this.lblItemCategory.Size = new System.Drawing.Size(85, 22);
            this.lblItemCategory.Text = "Category:";

            this.cboItemCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboItemCategory.Location = new System.Drawing.Point(105, 63);
            this.cboItemCategory.Name = "cboItemCategory";
            this.cboItemCategory.Size = new System.Drawing.Size(170, 25);
            this.cboItemCategory.TabIndex = 12;

            this.lblUnit.Location = new System.Drawing.Point(285, 66);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(40, 22);
            this.lblUnit.Text = "Unit:";

            this.txtUnit.Location = new System.Drawing.Point(328, 63);
            this.txtUnit.MaxLength = 10;
            this.txtUnit.Name = "txtUnit";
            this.txtUnit.Size = new System.Drawing.Size(97, 25);
            this.txtUnit.TabIndex = 13;

            this.lblStartNote.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStartNote.ForeColor = System.Drawing.Color.FromArgb(110, 88, 76);
            this.lblStartNote.Location = new System.Drawing.Point(15, 96);
            this.lblStartNote.Name = "lblStartNote";
            this.lblStartNote.Size = new System.Drawing.Size(410, 40);
            this.lblStartNote.Text = "A new item starts with the Quantity and Reorder at values entered on the left.";

            this.btnAddItem.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnAddItem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddItem.ForeColor = System.Drawing.Color.White;
            this.btnAddItem.Location = new System.Drawing.Point(15, 150);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Radius = 21;
            this.btnAddItem.Size = new System.Drawing.Size(200, 44);
            this.btnAddItem.TabIndex = 14;
            this.btnAddItem.Text = "Add New Item";
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);

            this.btnRemoveItem.FillColor = System.Drawing.Color.FromArgb(150, 40, 30);
            this.btnRemoveItem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRemoveItem.ForeColor = System.Drawing.Color.White;
            this.btnRemoveItem.Location = new System.Drawing.Point(225, 150);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Radius = 21;
            this.btnRemoveItem.Size = new System.Drawing.Size(200, 44);
            this.btnRemoveItem.TabIndex = 15;
            this.btnRemoveItem.Text = "Remove Selected";
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);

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
            this.Name = "InventoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SLAC BUCKS - Inventory";
            this.Load += new System.EventHandler(this.InventoryForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).EndInit();
            this.grpAdjust.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudAdjust)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudReorder)).EndInit();
            this.grpSupply.ResumeLayout(false);
            this.grpSupply.PerformLayout();
            this.ResumeLayout(false);
        }

        private SlacBucksKiosk.RoundedPanel pnlHeader;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblShopName;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblUser;
        private SlacBucksKiosk.AdminSidebar sidebar;
        private SlacBucksKiosk.RoundedPanel pnlContent;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.CheckBox chkLowOnly;
        private System.Windows.Forms.Label lblLowStock;
        private System.Windows.Forms.DataGridView dgvInventory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReorder;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.GroupBox grpAdjust;
        private System.Windows.Forms.Label lblSelected;
        private System.Windows.Forms.Label lblCurrentStock;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown nudAdjust;
        private System.Windows.Forms.Label lblReorder;
        private System.Windows.Forms.NumericUpDown nudReorder;
        private SlacBucksKiosk.RoundedButton btnAddStock;
        private SlacBucksKiosk.RoundedButton btnDeduct;
        private SlacBucksKiosk.RoundedButton btnSetStock;
        private SlacBucksKiosk.RoundedButton btnSaveReorder;
        private System.Windows.Forms.GroupBox grpSupply;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.TextBox txtItemName;
        private System.Windows.Forms.Label lblItemCategory;
        private System.Windows.Forms.ComboBox cboItemCategory;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.TextBox txtUnit;
        private System.Windows.Forms.Label lblStartNote;
        private SlacBucksKiosk.RoundedButton btnAddItem;
        private SlacBucksKiosk.RoundedButton btnRemoveItem;
    }
}
