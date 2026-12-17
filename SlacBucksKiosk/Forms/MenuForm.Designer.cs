namespace SlacBucksKiosk
{
    partial class MenuForm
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
            this.pnlSidebar = new SlacBucksKiosk.RoundedPanel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblShopName = new System.Windows.Forms.Label();
            this.lblTagline = new System.Windows.Forms.Label();
            this.lblCoffeeMenu = new System.Windows.Forms.Label();
            this.btnHotDrinks = new SlacBucksKiosk.RoundedButton();
            this.btnIcedDrinks = new SlacBucksKiosk.RoundedButton();
            this.btnCoffeeFrappe = new SlacBucksKiosk.RoundedButton();
            this.btnCreamFrappe = new SlacBucksKiosk.RoundedButton();
            this.lblDessertMenu = new System.Windows.Forms.Label();
            this.btnPastries = new SlacBucksKiosk.RoundedButton();
            this.btnSandwiches = new SlacBucksKiosk.RoundedButton();
            this.btnCakes = new SlacBucksKiosk.RoundedButton();
            this.btnAddOns = new SlacBucksKiosk.RoundedButton();
            this.lblDining = new System.Windows.Forms.Label();
            this.btnCancelOrder = new SlacBucksKiosk.RoundedButton();
            this.pnlContent = new SlacBucksKiosk.RoundedPanel();
            this.picCatIcon = new System.Windows.Forms.PictureBox();
            this.lblCategoryTitle = new System.Windows.Forms.Label();
            this.flpMenuItems = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCartSummary = new System.Windows.Forms.Label();
            this.pnlActions = new SlacBucksKiosk.RoundedPanel();
            this.btnCart = new SlacBucksKiosk.RoundedButton();
            this.btnPayment = new SlacBucksKiosk.RoundedButton();
            this.pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCatIcon)).BeginInit();
            this.pnlActions.SuspendLayout();
            this.SuspendLayout();

            this.pnlSidebar.Controls.Add(this.btnCancelOrder);
            this.pnlSidebar.Controls.Add(this.lblDining);
            this.pnlSidebar.Controls.Add(this.btnAddOns);
            this.pnlSidebar.Controls.Add(this.btnCakes);
            this.pnlSidebar.Controls.Add(this.btnSandwiches);
            this.pnlSidebar.Controls.Add(this.btnPastries);
            this.pnlSidebar.Controls.Add(this.lblDessertMenu);
            this.pnlSidebar.Controls.Add(this.btnCreamFrappe);
            this.pnlSidebar.Controls.Add(this.btnCoffeeFrappe);
            this.pnlSidebar.Controls.Add(this.btnIcedDrinks);
            this.pnlSidebar.Controls.Add(this.btnHotDrinks);
            this.pnlSidebar.Controls.Add(this.lblCoffeeMenu);
            this.pnlSidebar.Controls.Add(this.lblTagline);
            this.pnlSidebar.Controls.Add(this.lblShopName);
            this.pnlSidebar.Controls.Add(this.picLogo);
            this.pnlSidebar.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.pnlSidebar.Location = new System.Drawing.Point(20, 20);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Radius = 30;
            this.pnlSidebar.Size = new System.Drawing.Size(300, 680);

            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(110, 16);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(80, 80);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;

            this.lblShopName.BackColor = System.Drawing.Color.Transparent;
            this.lblShopName.Font = new System.Drawing.Font("Georgia", 20F, System.Drawing.FontStyle.Bold);
            this.lblShopName.ForeColor = System.Drawing.Color.White;
            this.lblShopName.Location = new System.Drawing.Point(10, 98);
            this.lblShopName.Name = "lblShopName";
            this.lblShopName.Size = new System.Drawing.Size(280, 40);
            this.lblShopName.Text = "SLAC BUCKS";
            this.lblShopName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblTagline.BackColor = System.Drawing.Color.Transparent;
            this.lblTagline.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblTagline.ForeColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.lblTagline.Location = new System.Drawing.Point(10, 138);
            this.lblTagline.Name = "lblTagline";
            this.lblTagline.Size = new System.Drawing.Size(280, 22);
            this.lblTagline.Text = "COFFEE • DESSERTS • GOOD VIBES";
            this.lblTagline.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblCoffeeMenu.BackColor = System.Drawing.Color.Transparent;
            this.lblCoffeeMenu.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblCoffeeMenu.ForeColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.lblCoffeeMenu.Location = new System.Drawing.Point(28, 176);
            this.lblCoffeeMenu.Name = "lblCoffeeMenu";
            this.lblCoffeeMenu.Size = new System.Drawing.Size(250, 28);
            this.lblCoffeeMenu.Text = "Coffee Menu";

            this.btnHotDrinks.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnHotDrinks.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.btnHotDrinks.ForeColor = System.Drawing.Color.White;
            this.btnHotDrinks.Location = new System.Drawing.Point(14, 206);
            this.btnHotDrinks.Name = "btnHotDrinks";
            this.btnHotDrinks.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnHotDrinks.Radius = 21;
            this.btnHotDrinks.SelectedFillColor = System.Drawing.Color.FromArgb(196, 156, 122);
            this.btnHotDrinks.Size = new System.Drawing.Size(272, 42);
            this.btnHotDrinks.TabIndex = 0;
            this.btnHotDrinks.Text = "Hot Drinks";
            this.btnHotDrinks.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHotDrinks.Click += new System.EventHandler(this.CategoryButton_Click);

            this.btnIcedDrinks.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnIcedDrinks.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.btnIcedDrinks.ForeColor = System.Drawing.Color.White;
            this.btnIcedDrinks.Location = new System.Drawing.Point(14, 250);
            this.btnIcedDrinks.Name = "btnIcedDrinks";
            this.btnIcedDrinks.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnIcedDrinks.Radius = 21;
            this.btnIcedDrinks.SelectedFillColor = System.Drawing.Color.FromArgb(196, 156, 122);
            this.btnIcedDrinks.Size = new System.Drawing.Size(272, 42);
            this.btnIcedDrinks.TabIndex = 1;
            this.btnIcedDrinks.Text = "Iced Drinks";
            this.btnIcedDrinks.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIcedDrinks.Click += new System.EventHandler(this.CategoryButton_Click);

            this.btnCoffeeFrappe.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnCoffeeFrappe.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.btnCoffeeFrappe.ForeColor = System.Drawing.Color.White;
            this.btnCoffeeFrappe.Location = new System.Drawing.Point(14, 294);
            this.btnCoffeeFrappe.Name = "btnCoffeeFrappe";
            this.btnCoffeeFrappe.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnCoffeeFrappe.Radius = 21;
            this.btnCoffeeFrappe.SelectedFillColor = System.Drawing.Color.FromArgb(196, 156, 122);
            this.btnCoffeeFrappe.Size = new System.Drawing.Size(272, 42);
            this.btnCoffeeFrappe.TabIndex = 2;
            this.btnCoffeeFrappe.Text = "Coffee - Based Frappuccino";
            this.btnCoffeeFrappe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCoffeeFrappe.Click += new System.EventHandler(this.CategoryButton_Click);

            this.btnCreamFrappe.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnCreamFrappe.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.btnCreamFrappe.ForeColor = System.Drawing.Color.White;
            this.btnCreamFrappe.Location = new System.Drawing.Point(14, 338);
            this.btnCreamFrappe.Name = "btnCreamFrappe";
            this.btnCreamFrappe.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnCreamFrappe.Radius = 21;
            this.btnCreamFrappe.SelectedFillColor = System.Drawing.Color.FromArgb(196, 156, 122);
            this.btnCreamFrappe.Size = new System.Drawing.Size(272, 42);
            this.btnCreamFrappe.TabIndex = 3;
            this.btnCreamFrappe.Text = "Cream - Based Frappuccino";
            this.btnCreamFrappe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCreamFrappe.Click += new System.EventHandler(this.CategoryButton_Click);

            this.lblDessertMenu.BackColor = System.Drawing.Color.Transparent;
            this.lblDessertMenu.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblDessertMenu.ForeColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.lblDessertMenu.Location = new System.Drawing.Point(28, 390);
            this.lblDessertMenu.Name = "lblDessertMenu";
            this.lblDessertMenu.Size = new System.Drawing.Size(250, 28);
            this.lblDessertMenu.Text = "Dessert Menu";

            this.btnPastries.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnPastries.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.btnPastries.ForeColor = System.Drawing.Color.White;
            this.btnPastries.Location = new System.Drawing.Point(14, 420);
            this.btnPastries.Name = "btnPastries";
            this.btnPastries.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnPastries.Radius = 21;
            this.btnPastries.SelectedFillColor = System.Drawing.Color.FromArgb(196, 156, 122);
            this.btnPastries.Size = new System.Drawing.Size(272, 42);
            this.btnPastries.TabIndex = 4;
            this.btnPastries.Text = "Pastries";
            this.btnPastries.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPastries.Click += new System.EventHandler(this.CategoryButton_Click);

            this.btnSandwiches.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnSandwiches.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.btnSandwiches.ForeColor = System.Drawing.Color.White;
            this.btnSandwiches.Location = new System.Drawing.Point(14, 464);
            this.btnSandwiches.Name = "btnSandwiches";
            this.btnSandwiches.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnSandwiches.Radius = 21;
            this.btnSandwiches.SelectedFillColor = System.Drawing.Color.FromArgb(196, 156, 122);
            this.btnSandwiches.Size = new System.Drawing.Size(272, 42);
            this.btnSandwiches.TabIndex = 5;
            this.btnSandwiches.Text = "Sandwiches";
            this.btnSandwiches.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSandwiches.Click += new System.EventHandler(this.CategoryButton_Click);

            this.btnCakes.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnCakes.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.btnCakes.ForeColor = System.Drawing.Color.White;
            this.btnCakes.Location = new System.Drawing.Point(14, 508);
            this.btnCakes.Name = "btnCakes";
            this.btnCakes.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnCakes.Radius = 21;
            this.btnCakes.SelectedFillColor = System.Drawing.Color.FromArgb(196, 156, 122);
            this.btnCakes.Size = new System.Drawing.Size(272, 42);
            this.btnCakes.TabIndex = 6;
            this.btnCakes.Text = "Cakes";
            this.btnCakes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCakes.Click += new System.EventHandler(this.CategoryButton_Click);

            this.btnAddOns.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnAddOns.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.btnAddOns.ForeColor = System.Drawing.Color.White;
            this.btnAddOns.Location = new System.Drawing.Point(14, 552);
            this.btnAddOns.Name = "btnAddOns";
            this.btnAddOns.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnAddOns.Radius = 21;
            this.btnAddOns.SelectedFillColor = System.Drawing.Color.FromArgb(196, 156, 122);
            this.btnAddOns.Size = new System.Drawing.Size(272, 42);
            this.btnAddOns.TabIndex = 7;
            this.btnAddOns.Text = "Add ons";
            this.btnAddOns.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddOns.Click += new System.EventHandler(this.CategoryButton_Click);

            this.lblDining.BackColor = System.Drawing.Color.Transparent;
            this.lblDining.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblDining.ForeColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.lblDining.Location = new System.Drawing.Point(10, 600);
            this.lblDining.Name = "lblDining";
            this.lblDining.Size = new System.Drawing.Size(280, 24);
            this.lblDining.Text = "Dine In";
            this.lblDining.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.btnCancelOrder.FillColor = System.Drawing.Color.FromArgb(96, 58, 38);
            this.btnCancelOrder.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancelOrder.ForeColor = System.Drawing.Color.White;
            this.btnCancelOrder.Location = new System.Drawing.Point(60, 630);
            this.btnCancelOrder.Name = "btnCancelOrder";
            this.btnCancelOrder.Radius = 18;
            this.btnCancelOrder.Size = new System.Drawing.Size(180, 36);
            this.btnCancelOrder.TabIndex = 8;
            this.btnCancelOrder.Text = "Cancel Order";
            this.btnCancelOrder.Click += new System.EventHandler(this.btnCancelOrder_Click);

            this.pnlContent.Controls.Add(this.pnlActions);
            this.pnlContent.Controls.Add(this.lblCartSummary);
            this.pnlContent.Controls.Add(this.flpMenuItems);
            this.pnlContent.Controls.Add(this.lblCategoryTitle);
            this.pnlContent.Controls.Add(this.picCatIcon);
            this.pnlContent.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.pnlContent.Location = new System.Drawing.Point(335, 20);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Radius = 30;
            this.pnlContent.Size = new System.Drawing.Size(925, 680);

            this.picCatIcon.BackColor = System.Drawing.Color.Transparent;
            this.picCatIcon.Location = new System.Drawing.Point(25, 12);
            this.picCatIcon.Name = "picCatIcon";
            this.picCatIcon.Size = new System.Drawing.Size(86, 86);
            this.picCatIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCatIcon.TabStop = false;

            this.lblCategoryTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblCategoryTitle.Font = new System.Drawing.Font("Georgia", 30F, System.Drawing.FontStyle.Bold);
            this.lblCategoryTitle.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblCategoryTitle.Location = new System.Drawing.Point(122, 18);
            this.lblCategoryTitle.Name = "lblCategoryTitle";
            this.lblCategoryTitle.Size = new System.Drawing.Size(780, 74);
            this.lblCategoryTitle.Text = "Hot Drinks";
            this.lblCategoryTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.flpMenuItems.AutoScroll = true;
            this.flpMenuItems.BackColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.flpMenuItems.Location = new System.Drawing.Point(18, 105);
            this.flpMenuItems.Name = "flpMenuItems";
            this.flpMenuItems.Size = new System.Drawing.Size(890, 478);
            this.flpMenuItems.TabIndex = 9;

            this.lblCartSummary.BackColor = System.Drawing.Color.Transparent;
            this.lblCartSummary.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblCartSummary.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblCartSummary.Location = new System.Drawing.Point(25, 598);
            this.lblCartSummary.Name = "lblCartSummary";
            this.lblCartSummary.Size = new System.Drawing.Size(480, 64);
            this.lblCartSummary.Text = "Your cart is empty";
            this.lblCartSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.pnlActions.Controls.Add(this.btnPayment);
            this.pnlActions.Controls.Add(this.btnCart);
            this.pnlActions.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.pnlActions.Location = new System.Drawing.Point(515, 592);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Radius = 38;
            this.pnlActions.Size = new System.Drawing.Size(395, 76);

            this.btnCart.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.btnCart.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCart.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnCart.Location = new System.Drawing.Point(14, 12);
            this.btnCart.Name = "btnCart";
            this.btnCart.Radius = 26;
            this.btnCart.Size = new System.Drawing.Size(176, 52);
            this.btnCart.TabIndex = 10;
            this.btnCart.Text = "CART";
            this.btnCart.Click += new System.EventHandler(this.btnCart_Click);

            this.btnPayment.FillColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.btnPayment.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnPayment.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnPayment.Location = new System.Drawing.Point(204, 12);
            this.btnPayment.Name = "btnPayment";
            this.btnPayment.Radius = 26;
            this.btnPayment.Size = new System.Drawing.Size(176, 52);
            this.btnPayment.TabIndex = 11;
            this.btnPayment.Text = "PAYMENT";
            this.btnPayment.Click += new System.EventHandler(this.btnPayment_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SLAC BUCKS Kiosk - Menu";
            this.Load += new System.EventHandler(this.MenuForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCatIcon)).EndInit();
            this.pnlActions.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private SlacBucksKiosk.RoundedPanel pnlSidebar;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblShopName;
        private System.Windows.Forms.Label lblTagline;
        private System.Windows.Forms.Label lblCoffeeMenu;
        private SlacBucksKiosk.RoundedButton btnHotDrinks;
        private SlacBucksKiosk.RoundedButton btnIcedDrinks;
        private SlacBucksKiosk.RoundedButton btnCoffeeFrappe;
        private SlacBucksKiosk.RoundedButton btnCreamFrappe;
        private System.Windows.Forms.Label lblDessertMenu;
        private SlacBucksKiosk.RoundedButton btnPastries;
        private SlacBucksKiosk.RoundedButton btnSandwiches;
        private SlacBucksKiosk.RoundedButton btnCakes;
        private SlacBucksKiosk.RoundedButton btnAddOns;
        private System.Windows.Forms.Label lblDining;
        private SlacBucksKiosk.RoundedButton btnCancelOrder;
        private SlacBucksKiosk.RoundedPanel pnlContent;
        private System.Windows.Forms.PictureBox picCatIcon;
        private System.Windows.Forms.Label lblCategoryTitle;
        private System.Windows.Forms.FlowLayoutPanel flpMenuItems;
        private System.Windows.Forms.Label lblCartSummary;
        private SlacBucksKiosk.RoundedPanel pnlActions;
        private SlacBucksKiosk.RoundedButton btnCart;
        private SlacBucksKiosk.RoundedButton btnPayment;
    }
}
