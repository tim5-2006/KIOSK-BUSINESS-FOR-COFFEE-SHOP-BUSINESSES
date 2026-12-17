namespace SlacBucksKiosk
{
    partial class ReportsForm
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
            this.btnDaily = new SlacBucksKiosk.RoundedButton();
            this.btnWeekly = new SlacBucksKiosk.RoundedButton();
            this.btnMonthly = new SlacBucksKiosk.RoundedButton();
            this.lblReportType = new System.Windows.Forms.Label();
            this.cboReportType = new System.Windows.Forms.ComboBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnGenerate = new SlacBucksKiosk.RoundedButton();
            this.btnExport = new SlacBucksKiosk.RoundedButton();
            this.chartReports = new SlacBucksKiosk.SimpleChart();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.lblSummary = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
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
            this.lblPageTitle.Size = new System.Drawing.Size(93, 32);
            this.lblPageTitle.Text = "Reports";

            this.lblUser.BackColor = System.Drawing.Color.Transparent;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.lblUser.Location = new System.Drawing.Point(820, 27);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(395, 26);
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.sidebar.ActivePage = "Reports";
            this.sidebar.Location = new System.Drawing.Point(20, 110);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(280, 595);
            this.sidebar.TabIndex = 0;

            this.pnlContent.Controls.Add(this.lblSummary);
            this.pnlContent.Controls.Add(this.dgvReport);
            this.pnlContent.Controls.Add(this.chartReports);
            this.pnlContent.Controls.Add(this.btnExport);
            this.pnlContent.Controls.Add(this.btnGenerate);
            this.pnlContent.Controls.Add(this.dtpTo);
            this.pnlContent.Controls.Add(this.lblTo);
            this.pnlContent.Controls.Add(this.dtpFrom);
            this.pnlContent.Controls.Add(this.lblFrom);
            this.pnlContent.Controls.Add(this.cboReportType);
            this.pnlContent.Controls.Add(this.lblReportType);
            this.pnlContent.Controls.Add(this.btnMonthly);
            this.pnlContent.Controls.Add(this.btnWeekly);
            this.pnlContent.Controls.Add(this.btnDaily);
            this.pnlContent.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.pnlContent.Location = new System.Drawing.Point(315, 110);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Radius = 30;
            this.pnlContent.Size = new System.Drawing.Size(945, 595);

            this.btnDaily.FillColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.btnDaily.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.btnDaily.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnDaily.Location = new System.Drawing.Point(30, 20);
            this.btnDaily.Name = "btnDaily";
            this.btnDaily.Radius = 26;
            this.btnDaily.Size = new System.Drawing.Size(200, 52);
            this.btnDaily.TabIndex = 1;
            this.btnDaily.Text = "Daily";
            this.btnDaily.Click += new System.EventHandler(this.FilterButton_Click);

            this.btnWeekly.FillColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.btnWeekly.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.btnWeekly.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnWeekly.Location = new System.Drawing.Point(245, 20);
            this.btnWeekly.Name = "btnWeekly";
            this.btnWeekly.Radius = 26;
            this.btnWeekly.Size = new System.Drawing.Size(200, 52);
            this.btnWeekly.TabIndex = 2;
            this.btnWeekly.Text = "Weekly";
            this.btnWeekly.Click += new System.EventHandler(this.FilterButton_Click);

            this.btnMonthly.FillColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.btnMonthly.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.btnMonthly.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnMonthly.Location = new System.Drawing.Point(460, 20);
            this.btnMonthly.Name = "btnMonthly";
            this.btnMonthly.Radius = 26;
            this.btnMonthly.Size = new System.Drawing.Size(200, 52);
            this.btnMonthly.TabIndex = 3;
            this.btnMonthly.Text = "Monthly";
            this.btnMonthly.Click += new System.EventHandler(this.FilterButton_Click);

            this.lblReportType.AutoSize = true;
            this.lblReportType.BackColor = System.Drawing.Color.Transparent;
            this.lblReportType.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblReportType.Location = new System.Drawing.Point(680, 16);
            this.lblReportType.Name = "lblReportType";
            this.lblReportType.Size = new System.Drawing.Size(55, 19);
            this.lblReportType.Text = "Report:";

            this.cboReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboReportType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboReportType.Location = new System.Drawing.Point(680, 40);
            this.cboReportType.Name = "cboReportType";
            this.cboReportType.Size = new System.Drawing.Size(240, 25);
            this.cboReportType.TabIndex = 4;
            this.cboReportType.SelectedIndexChanged += new System.EventHandler(this.cboReportType_SelectedIndexChanged);

            this.lblFrom.AutoSize = true;
            this.lblFrom.BackColor = System.Drawing.Color.Transparent;
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFrom.Location = new System.Drawing.Point(30, 92);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(45, 19);
            this.lblFrom.Text = "From:";

            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(80, 88);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(150, 25);
            this.dtpFrom.TabIndex = 5;

            this.lblTo.AutoSize = true;
            this.lblTo.BackColor = System.Drawing.Color.Transparent;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTo.Location = new System.Drawing.Point(245, 92);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(27, 19);
            this.lblTo.Text = "To:";

            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(278, 88);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(150, 25);
            this.dtpTo.TabIndex = 6;

            this.btnGenerate.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnGenerate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGenerate.ForeColor = System.Drawing.Color.White;
            this.btnGenerate.Location = new System.Drawing.Point(445, 82);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Radius = 18;
            this.btnGenerate.Size = new System.Drawing.Size(150, 38);
            this.btnGenerate.TabIndex = 7;
            this.btnGenerate.Text = "Generate Report";
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);

            this.btnExport.FillColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnExport.Location = new System.Drawing.Point(605, 82);
            this.btnExport.Name = "btnExport";
            this.btnExport.Radius = 18;
            this.btnExport.Size = new System.Drawing.Size(130, 38);
            this.btnExport.TabIndex = 8;
            this.btnExport.Text = "Export CSV";
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);

            this.chartReports.BackColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.chartReports.Kind = SlacBucksKiosk.ChartKind.Bar;
            this.chartReports.Location = new System.Drawing.Point(30, 132);
            this.chartReports.Name = "chartReports";
            this.chartReports.SeriesColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.chartReports.Size = new System.Drawing.Size(885, 240);
            this.chartReports.TabIndex = 9;

            this.dgvReport.Location = new System.Drawing.Point(30, 380);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.Size = new System.Drawing.Size(885, 168);
            this.dgvReport.TabIndex = 10;

            this.lblSummary.BackColor = System.Drawing.Color.Transparent;
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSummary.Location = new System.Drawing.Point(30, 554);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(885, 28);
            this.lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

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
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SLAC BUCKS - Reports";
            this.Load += new System.EventHandler(this.ReportsForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);
        }

        private SlacBucksKiosk.RoundedPanel pnlHeader;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblShopName;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblUser;
        private SlacBucksKiosk.AdminSidebar sidebar;
        private SlacBucksKiosk.RoundedPanel pnlContent;
        private SlacBucksKiosk.RoundedButton btnDaily;
        private SlacBucksKiosk.RoundedButton btnWeekly;
        private SlacBucksKiosk.RoundedButton btnMonthly;
        private System.Windows.Forms.Label lblReportType;
        private System.Windows.Forms.ComboBox cboReportType;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private SlacBucksKiosk.RoundedButton btnGenerate;
        private SlacBucksKiosk.RoundedButton btnExport;
        private SlacBucksKiosk.SimpleChart chartReports;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Label lblSummary;
    }
}
