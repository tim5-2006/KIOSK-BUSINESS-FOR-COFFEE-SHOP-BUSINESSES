namespace SlacBucksKiosk
{
    partial class OrdersForm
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
            this.pnlHeader = new SlacBucksKiosk.RoundedPanel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblShopName = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.sidebar = new SlacBucksKiosk.AdminSidebar();
            this.pnlContent = new SlacBucksKiosk.RoundedPanel();
            this.lblStatusFilter = new System.Windows.Forms.Label();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpOrderDate = new System.Windows.Forms.DateTimePicker();
            this.chkAllDates = new System.Windows.Forms.CheckBox();
            this.btnRefresh = new SlacBucksKiosk.RoundedButton();
            this.lblOrdersSummary = new System.Windows.Forms.Label();
            this.dgvOrders = new System.Windows.Forms.DataGridView();
            this.colOrderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDining = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPayment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItems = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSelectedOrder = new System.Windows.Forms.Label();
            this.dgvOrderLines = new System.Windows.Forms.DataGridView();
            this.colLineItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLineAddOns = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLineQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLineUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLineTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnPreparing = new SlacBucksKiosk.RoundedButton();
            this.btnReady = new SlacBucksKiosk.RoundedButton();
            this.btnCompleted = new SlacBucksKiosk.RoundedButton();
            this.btnCancelOrder = new SlacBucksKiosk.RoundedButton();
            this.tmrRefresh = new System.Windows.Forms.Timer(this.components);
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderLines)).BeginInit();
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
            this.lblPageTitle.Size = new System.Drawing.Size(85, 32);
            this.lblPageTitle.Text = "Orders";

            this.lblUser.BackColor = System.Drawing.Color.Transparent;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.lblUser.Location = new System.Drawing.Point(820, 27);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(395, 26);
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.sidebar.ActivePage = "Orders";
            this.sidebar.Location = new System.Drawing.Point(20, 110);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(280, 595);
            this.sidebar.TabIndex = 0;

            this.pnlContent.Controls.Add(this.btnCancelOrder);
            this.pnlContent.Controls.Add(this.btnCompleted);
            this.pnlContent.Controls.Add(this.btnReady);
            this.pnlContent.Controls.Add(this.btnPreparing);
            this.pnlContent.Controls.Add(this.dgvOrderLines);
            this.pnlContent.Controls.Add(this.lblSelectedOrder);
            this.pnlContent.Controls.Add(this.dgvOrders);
            this.pnlContent.Controls.Add(this.lblOrdersSummary);
            this.pnlContent.Controls.Add(this.btnRefresh);
            this.pnlContent.Controls.Add(this.chkAllDates);
            this.pnlContent.Controls.Add(this.dtpOrderDate);
            this.pnlContent.Controls.Add(this.lblDate);
            this.pnlContent.Controls.Add(this.cboStatus);
            this.pnlContent.Controls.Add(this.lblStatusFilter);
            this.pnlContent.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.pnlContent.Location = new System.Drawing.Point(315, 110);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Radius = 30;
            this.pnlContent.Size = new System.Drawing.Size(945, 595);

            this.lblStatusFilter.AutoSize = true;
            this.lblStatusFilter.BackColor = System.Drawing.Color.Transparent;
            this.lblStatusFilter.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblStatusFilter.Location = new System.Drawing.Point(25, 22);
            this.lblStatusFilter.Name = "lblStatusFilter";
            this.lblStatusFilter.Size = new System.Drawing.Size(54, 19);
            this.lblStatusFilter.Text = "Status:";

            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboStatus.Location = new System.Drawing.Point(85, 18);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(150, 25);
            this.cboStatus.TabIndex = 1;
            this.cboStatus.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);

            this.lblDate.AutoSize = true;
            this.lblDate.BackColor = System.Drawing.Color.Transparent;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblDate.Location = new System.Drawing.Point(250, 22);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(43, 19);
            this.lblDate.Text = "Date:";

            this.dtpOrderDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpOrderDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOrderDate.Location = new System.Drawing.Point(298, 18);
            this.dtpOrderDate.Name = "dtpOrderDate";
            this.dtpOrderDate.Size = new System.Drawing.Size(130, 25);
            this.dtpOrderDate.TabIndex = 2;
            this.dtpOrderDate.ValueChanged += new System.EventHandler(this.Filter_Changed);

            this.chkAllDates.BackColor = System.Drawing.Color.Transparent;
            this.chkAllDates.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkAllDates.Location = new System.Drawing.Point(440, 19);
            this.chkAllDates.Name = "chkAllDates";
            this.chkAllDates.Size = new System.Drawing.Size(95, 24);
            this.chkAllDates.TabIndex = 3;
            this.chkAllDates.Text = "All dates";
            this.chkAllDates.UseVisualStyleBackColor = false;
            this.chkAllDates.CheckedChanged += new System.EventHandler(this.Filter_Changed);

            this.btnRefresh.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(545, 13);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Radius = 18;
            this.btnRefresh.Size = new System.Drawing.Size(110, 36);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.lblOrdersSummary.BackColor = System.Drawing.Color.Transparent;
            this.lblOrdersSummary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblOrdersSummary.Location = new System.Drawing.Point(665, 20);
            this.lblOrdersSummary.Name = "lblOrdersSummary";
            this.lblOrdersSummary.Size = new System.Drawing.Size(255, 22);
            this.lblOrdersSummary.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.dgvOrders.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colOrderNo,
            this.colDate,
            this.colDining,
            this.colPayment,
            this.colItems,
            this.colStatus,
            this.colTotal});
            this.dgvOrders.Location = new System.Drawing.Point(25, 60);
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.Size = new System.Drawing.Size(895, 285);
            this.dgvOrders.TabIndex = 5;
            this.dgvOrders.SelectionChanged += new System.EventHandler(this.dgvOrders_SelectionChanged);

            this.colOrderNo.FillWeight = 60F;
            this.colOrderNo.HeaderText = "Order #";
            this.colOrderNo.Name = "colOrderNo";
            this.colDate.FillWeight = 130F;
            this.colDate.HeaderText = "Date & Time";
            this.colDate.Name = "colDate";
            this.colDining.FillWeight = 70F;
            this.colDining.HeaderText = "Dining";
            this.colDining.Name = "colDining";
            this.colPayment.FillWeight = 140F;
            this.colPayment.HeaderText = "Payment";
            this.colPayment.Name = "colPayment";
            this.colItems.FillWeight = 50F;
            this.colItems.HeaderText = "Items";
            this.colItems.Name = "colItems";
            this.colStatus.FillWeight = 80F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colTotal.FillWeight = 80F;
            this.colTotal.HeaderText = "Total";
            this.colTotal.Name = "colTotal";

            this.lblSelectedOrder.BackColor = System.Drawing.Color.Transparent;
            this.lblSelectedOrder.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSelectedOrder.Location = new System.Drawing.Point(25, 355);
            this.lblSelectedOrder.Name = "lblSelectedOrder";
            this.lblSelectedOrder.Size = new System.Drawing.Size(600, 28);
            this.lblSelectedOrder.Text = "Select an order to see its items";

            this.dgvOrderLines.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLineItem,
            this.colLineAddOns,
            this.colLineQty,
            this.colLineUnit,
            this.colLineTotal});
            this.dgvOrderLines.Location = new System.Drawing.Point(25, 388);
            this.dgvOrderLines.Name = "dgvOrderLines";
            this.dgvOrderLines.Size = new System.Drawing.Size(600, 185);
            this.dgvOrderLines.TabIndex = 6;

            this.colLineItem.FillWeight = 170F;
            this.colLineItem.HeaderText = "Item";
            this.colLineItem.Name = "colLineItem";
            this.colLineAddOns.FillWeight = 110F;
            this.colLineAddOns.HeaderText = "Add-ons";
            this.colLineAddOns.Name = "colLineAddOns";
            this.colLineQty.FillWeight = 40F;
            this.colLineQty.HeaderText = "Qty";
            this.colLineQty.Name = "colLineQty";
            this.colLineUnit.FillWeight = 70F;
            this.colLineUnit.HeaderText = "Price";
            this.colLineUnit.Name = "colLineUnit";
            this.colLineTotal.FillWeight = 75F;
            this.colLineTotal.HeaderText = "Subtotal";
            this.colLineTotal.Name = "colLineTotal";

            this.btnPreparing.FillColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.btnPreparing.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnPreparing.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnPreparing.Location = new System.Drawing.Point(645, 388);
            this.btnPreparing.Name = "btnPreparing";
            this.btnPreparing.Radius = 21;
            this.btnPreparing.Size = new System.Drawing.Size(275, 42);
            this.btnPreparing.TabIndex = 7;
            this.btnPreparing.Text = "Mark as Preparing";
            this.btnPreparing.Click += new System.EventHandler(this.btnPreparing_Click);

            this.btnReady.FillColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.btnReady.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnReady.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnReady.Location = new System.Drawing.Point(645, 436);
            this.btnReady.Name = "btnReady";
            this.btnReady.Radius = 21;
            this.btnReady.Size = new System.Drawing.Size(275, 42);
            this.btnReady.TabIndex = 8;
            this.btnReady.Text = "Mark as Ready";
            this.btnReady.Click += new System.EventHandler(this.btnReady_Click);

            this.btnCompleted.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnCompleted.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCompleted.ForeColor = System.Drawing.Color.White;
            this.btnCompleted.Location = new System.Drawing.Point(645, 484);
            this.btnCompleted.Name = "btnCompleted";
            this.btnCompleted.Radius = 21;
            this.btnCompleted.Size = new System.Drawing.Size(275, 42);
            this.btnCompleted.TabIndex = 9;
            this.btnCompleted.Text = "Mark as Completed (Paid)";
            this.btnCompleted.Click += new System.EventHandler(this.btnCompleted_Click);

            this.btnCancelOrder.FillColor = System.Drawing.Color.FromArgb(150, 40, 30);
            this.btnCancelOrder.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCancelOrder.ForeColor = System.Drawing.Color.White;
            this.btnCancelOrder.Location = new System.Drawing.Point(645, 532);
            this.btnCancelOrder.Name = "btnCancelOrder";
            this.btnCancelOrder.Radius = 21;
            this.btnCancelOrder.Size = new System.Drawing.Size(275, 42);
            this.btnCancelOrder.TabIndex = 10;
            this.btnCancelOrder.Text = "Cancel Order";
            this.btnCancelOrder.Click += new System.EventHandler(this.btnCancelOrder_Click);

            this.tmrRefresh.Interval = 10000;
            this.tmrRefresh.Tick += new System.EventHandler(this.tmrRefresh_Tick);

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
            this.Name = "OrdersForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SLAC BUCKS - Orders";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.OrdersForm_FormClosing);
            this.Load += new System.EventHandler(this.OrdersForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderLines)).EndInit();
            this.ResumeLayout(false);
        }

        private SlacBucksKiosk.RoundedPanel pnlHeader;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblShopName;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblUser;
        private SlacBucksKiosk.AdminSidebar sidebar;
        private SlacBucksKiosk.RoundedPanel pnlContent;
        private System.Windows.Forms.Label lblStatusFilter;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpOrderDate;
        private System.Windows.Forms.CheckBox chkAllDates;
        private SlacBucksKiosk.RoundedButton btnRefresh;
        private System.Windows.Forms.Label lblOrdersSummary;
        private System.Windows.Forms.DataGridView dgvOrders;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDining;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPayment;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.Label lblSelectedOrder;
        private System.Windows.Forms.DataGridView dgvOrderLines;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineAddOns;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineTotal;
        private SlacBucksKiosk.RoundedButton btnPreparing;
        private SlacBucksKiosk.RoundedButton btnReady;
        private SlacBucksKiosk.RoundedButton btnCompleted;
        private SlacBucksKiosk.RoundedButton btnCancelOrder;
        private System.Windows.Forms.Timer tmrRefresh;
    }
}
