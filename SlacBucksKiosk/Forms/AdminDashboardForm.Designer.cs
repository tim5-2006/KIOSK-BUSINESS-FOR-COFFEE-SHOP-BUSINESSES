namespace SlacBucksKiosk
{
    partial class AdminDashboardForm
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
            this.pnlDaily = new SlacBucksKiosk.RoundedPanel();
            this.picDaily = new System.Windows.Forms.PictureBox();
            this.lblDailyIncome = new System.Windows.Forms.Label();
            this.lblDailyCaption = new System.Windows.Forms.Label();
            this.pnlWeekly = new SlacBucksKiosk.RoundedPanel();
            this.picWeekly = new System.Windows.Forms.PictureBox();
            this.lblWeeklyIncome = new System.Windows.Forms.Label();
            this.lblWeeklyCaption = new System.Windows.Forms.Label();
            this.pnlMonthly = new SlacBucksKiosk.RoundedPanel();
            this.picMonthly = new System.Windows.Forms.PictureBox();
            this.lblMonthlyIncome = new System.Windows.Forms.Label();
            this.lblMonthlyCaption = new System.Windows.Forms.Label();
            this.lblQuickStats = new System.Windows.Forms.Label();
            this.chartSales = new SlacBucksKiosk.SimpleChart();
            this.tmrRefresh = new System.Windows.Forms.Timer(this.components);
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlContent.SuspendLayout();
            this.pnlDaily.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDaily)).BeginInit();
            this.pnlWeekly.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picWeekly)).BeginInit();
            this.pnlMonthly.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMonthly)).BeginInit();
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
            this.lblPageTitle.Size = new System.Drawing.Size(196, 32);
            this.lblPageTitle.Text = "Admin Dashboard";

            this.lblUser.BackColor = System.Drawing.Color.Transparent;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.lblUser.Location = new System.Drawing.Point(820, 27);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(395, 26);
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.sidebar.ActivePage = "Dashboard";
            this.sidebar.Location = new System.Drawing.Point(20, 110);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(280, 595);
            this.sidebar.TabIndex = 0;

            this.pnlContent.Controls.Add(this.chartSales);
            this.pnlContent.Controls.Add(this.lblQuickStats);
            this.pnlContent.Controls.Add(this.pnlMonthly);
            this.pnlContent.Controls.Add(this.pnlWeekly);
            this.pnlContent.Controls.Add(this.pnlDaily);
            this.pnlContent.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.pnlContent.Location = new System.Drawing.Point(315, 110);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Radius = 30;
            this.pnlContent.Size = new System.Drawing.Size(945, 595);

            this.pnlDaily.Controls.Add(this.lblDailyCaption);
            this.pnlDaily.Controls.Add(this.lblDailyIncome);
            this.pnlDaily.Controls.Add(this.picDaily);
            this.pnlDaily.FillColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.pnlDaily.Location = new System.Drawing.Point(30, 25);
            this.pnlDaily.Name = "pnlDaily";
            this.pnlDaily.Radius = 28;
            this.pnlDaily.Size = new System.Drawing.Size(280, 175);

            this.picDaily.BackColor = System.Drawing.Color.Transparent;
            this.picDaily.Location = new System.Drawing.Point(105, 12);
            this.picDaily.Name = "picDaily";
            this.picDaily.Size = new System.Drawing.Size(70, 70);
            this.picDaily.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picDaily.TabStop = false;

            this.lblDailyIncome.BackColor = System.Drawing.Color.Transparent;
            this.lblDailyIncome.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblDailyIncome.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblDailyIncome.Location = new System.Drawing.Point(0, 86);
            this.lblDailyIncome.Name = "lblDailyIncome";
            this.lblDailyIncome.Size = new System.Drawing.Size(280, 42);
            this.lblDailyIncome.Text = "0";
            this.lblDailyIncome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblDailyCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblDailyCaption.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblDailyCaption.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblDailyCaption.Location = new System.Drawing.Point(0, 128);
            this.lblDailyCaption.Name = "lblDailyCaption";
            this.lblDailyCaption.Size = new System.Drawing.Size(280, 30);
            this.lblDailyCaption.Text = "Daily Income";
            this.lblDailyCaption.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlWeekly.Controls.Add(this.lblWeeklyCaption);
            this.pnlWeekly.Controls.Add(this.lblWeeklyIncome);
            this.pnlWeekly.Controls.Add(this.picWeekly);
            this.pnlWeekly.FillColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.pnlWeekly.Location = new System.Drawing.Point(332, 25);
            this.pnlWeekly.Name = "pnlWeekly";
            this.pnlWeekly.Radius = 28;
            this.pnlWeekly.Size = new System.Drawing.Size(280, 175);

            this.picWeekly.BackColor = System.Drawing.Color.Transparent;
            this.picWeekly.Location = new System.Drawing.Point(105, 12);
            this.picWeekly.Name = "picWeekly";
            this.picWeekly.Size = new System.Drawing.Size(70, 70);
            this.picWeekly.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picWeekly.TabStop = false;

            this.lblWeeklyIncome.BackColor = System.Drawing.Color.Transparent;
            this.lblWeeklyIncome.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblWeeklyIncome.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblWeeklyIncome.Location = new System.Drawing.Point(0, 86);
            this.lblWeeklyIncome.Name = "lblWeeklyIncome";
            this.lblWeeklyIncome.Size = new System.Drawing.Size(280, 42);
            this.lblWeeklyIncome.Text = "0";
            this.lblWeeklyIncome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblWeeklyCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblWeeklyCaption.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblWeeklyCaption.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblWeeklyCaption.Location = new System.Drawing.Point(0, 128);
            this.lblWeeklyCaption.Name = "lblWeeklyCaption";
            this.lblWeeklyCaption.Size = new System.Drawing.Size(280, 30);
            this.lblWeeklyCaption.Text = "Weekly Income";
            this.lblWeeklyCaption.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.pnlMonthly.Controls.Add(this.lblMonthlyCaption);
            this.pnlMonthly.Controls.Add(this.lblMonthlyIncome);
            this.pnlMonthly.Controls.Add(this.picMonthly);
            this.pnlMonthly.FillColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.pnlMonthly.Location = new System.Drawing.Point(634, 25);
            this.pnlMonthly.Name = "pnlMonthly";
            this.pnlMonthly.Radius = 28;
            this.pnlMonthly.Size = new System.Drawing.Size(280, 175);

            this.picMonthly.BackColor = System.Drawing.Color.Transparent;
            this.picMonthly.Location = new System.Drawing.Point(105, 12);
            this.picMonthly.Name = "picMonthly";
            this.picMonthly.Size = new System.Drawing.Size(70, 70);
            this.picMonthly.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMonthly.TabStop = false;

            this.lblMonthlyIncome.BackColor = System.Drawing.Color.Transparent;
            this.lblMonthlyIncome.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblMonthlyIncome.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblMonthlyIncome.Location = new System.Drawing.Point(0, 86);
            this.lblMonthlyIncome.Name = "lblMonthlyIncome";
            this.lblMonthlyIncome.Size = new System.Drawing.Size(280, 42);
            this.lblMonthlyIncome.Text = "0";
            this.lblMonthlyIncome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblMonthlyCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblMonthlyCaption.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblMonthlyCaption.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblMonthlyCaption.Location = new System.Drawing.Point(0, 128);
            this.lblMonthlyCaption.Name = "lblMonthlyCaption";
            this.lblMonthlyCaption.Size = new System.Drawing.Size(280, 30);
            this.lblMonthlyCaption.Text = "Monthly Income";
            this.lblMonthlyCaption.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblQuickStats.BackColor = System.Drawing.Color.Transparent;
            this.lblQuickStats.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblQuickStats.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblQuickStats.Location = new System.Drawing.Point(30, 210);
            this.lblQuickStats.Name = "lblQuickStats";
            this.lblQuickStats.Size = new System.Drawing.Size(884, 26);

            this.chartSales.BackColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.chartSales.Location = new System.Drawing.Point(30, 245);
            this.chartSales.Name = "chartSales";
            this.chartSales.SeriesColor = System.Drawing.Color.FromArgb(156, 74, 40);
            this.chartSales.Size = new System.Drawing.Size(884, 325);
            this.chartSales.TabIndex = 1;
            this.chartSales.Title = "Sales Overview";

            this.tmrRefresh.Interval = 15000;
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
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AdminDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SLAC BUCKS - Admin Dashboard";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AdminDashboardForm_FormClosing);
            this.Load += new System.EventHandler(this.AdminDashboardForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlContent.ResumeLayout(false);
            this.pnlDaily.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picDaily)).EndInit();
            this.pnlWeekly.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picWeekly)).EndInit();
            this.pnlMonthly.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picMonthly)).EndInit();
            this.ResumeLayout(false);
        }

        private SlacBucksKiosk.RoundedPanel pnlHeader;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblShopName;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblUser;
        private SlacBucksKiosk.AdminSidebar sidebar;
        private SlacBucksKiosk.RoundedPanel pnlContent;
        private SlacBucksKiosk.RoundedPanel pnlDaily;
        private System.Windows.Forms.PictureBox picDaily;
        private System.Windows.Forms.Label lblDailyIncome;
        private System.Windows.Forms.Label lblDailyCaption;
        private SlacBucksKiosk.RoundedPanel pnlWeekly;
        private System.Windows.Forms.PictureBox picWeekly;
        private System.Windows.Forms.Label lblWeeklyIncome;
        private System.Windows.Forms.Label lblWeeklyCaption;
        private SlacBucksKiosk.RoundedPanel pnlMonthly;
        private System.Windows.Forms.PictureBox picMonthly;
        private System.Windows.Forms.Label lblMonthlyIncome;
        private System.Windows.Forms.Label lblMonthlyCaption;
        private System.Windows.Forms.Label lblQuickStats;
        private SlacBucksKiosk.SimpleChart chartSales;
        private System.Windows.Forms.Timer tmrRefresh;
    }
}
