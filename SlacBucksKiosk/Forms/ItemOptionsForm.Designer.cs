namespace SlacBucksKiosk
{
    partial class ItemOptionsForm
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
            this.picItem = new System.Windows.Forms.PictureBox();
            this.lblItemName = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.grpSize = new System.Windows.Forms.GroupBox();
            this.rdoRegular = new System.Windows.Forms.RadioButton();
            this.rdoUpsize = new System.Windows.Forms.RadioButton();
            this.grpAddOns = new System.Windows.Forms.GroupBox();
            this.flpAddOns = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblQty = new System.Windows.Forms.Label();
            this.nudQty = new System.Windows.Forms.NumericUpDown();
            this.lblLineTotal = new System.Windows.Forms.Label();
            this.btnCancel = new SlacBucksKiosk.RoundedButton();
            this.btnAddToCart = new SlacBucksKiosk.RoundedButton();
            ((System.ComponentModel.ISupportInitialize)(this.picItem)).BeginInit();
            this.grpSize.SuspendLayout();
            this.grpAddOns.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).BeginInit();
            this.SuspendLayout();

            this.picItem.Location = new System.Drawing.Point(20, 18);
            this.picItem.Name = "picItem";
            this.picItem.Size = new System.Drawing.Size(120, 120);
            this.picItem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picItem.TabStop = false;

            this.lblItemName.Font = new System.Drawing.Font("Georgia", 15F, System.Drawing.FontStyle.Bold);
            this.lblItemName.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblItemName.Location = new System.Drawing.Point(155, 18);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(345, 58);
            this.lblItemName.Text = "Item Name";

            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(110, 88, 76);
            this.lblDescription.Location = new System.Drawing.Point(157, 78);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(343, 62);
            this.lblDescription.Text = "Description";

            this.grpSize.Controls.Add(this.rdoUpsize);
            this.grpSize.Controls.Add(this.rdoRegular);
            this.grpSize.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpSize.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.grpSize.Location = new System.Drawing.Point(20, 150);
            this.grpSize.Name = "grpSize";
            this.grpSize.Size = new System.Drawing.Size(480, 72);
            this.grpSize.TabStop = false;
            this.grpSize.Text = "Cup Size";

            this.rdoRegular.Checked = true;
            this.rdoRegular.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.rdoRegular.Location = new System.Drawing.Point(20, 30);
            this.rdoRegular.Name = "rdoRegular";
            this.rdoRegular.Size = new System.Drawing.Size(210, 28);
            this.rdoRegular.TabIndex = 0;
            this.rdoRegular.TabStop = true;
            this.rdoRegular.Text = "Regular";
            this.rdoRegular.CheckedChanged += new System.EventHandler(this.Option_Changed);

            this.rdoUpsize.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.rdoUpsize.Location = new System.Drawing.Point(250, 30);
            this.rdoUpsize.Name = "rdoUpsize";
            this.rdoUpsize.Size = new System.Drawing.Size(210, 28);
            this.rdoUpsize.TabIndex = 1;
            this.rdoUpsize.Text = "Upsize";
            this.rdoUpsize.CheckedChanged += new System.EventHandler(this.Option_Changed);

            this.grpAddOns.Controls.Add(this.flpAddOns);
            this.grpAddOns.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpAddOns.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.grpAddOns.Location = new System.Drawing.Point(20, 230);
            this.grpAddOns.Name = "grpAddOns";
            this.grpAddOns.Size = new System.Drawing.Size(480, 228);
            this.grpAddOns.TabStop = false;
            this.grpAddOns.Text = "Add-ons (optional)";

            this.flpAddOns.AutoScroll = true;
            this.flpAddOns.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpAddOns.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.flpAddOns.Name = "flpAddOns";
            this.flpAddOns.Padding = new System.Windows.Forms.Padding(8, 2, 0, 0);
            this.flpAddOns.TabIndex = 2;

            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(207, 173, 148);
            this.pnlFooter.Controls.Add(this.btnAddToCart);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.lblLineTotal);
            this.pnlFooter.Controls.Add(this.nudQty);
            this.pnlFooter.Controls.Add(this.lblQty);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 465);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(520, 120);

            this.lblQty.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblQty.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblQty.Location = new System.Drawing.Point(20, 18);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(90, 30);
            this.lblQty.Text = "Quantity:";
            this.lblQty.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.nudQty.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.nudQty.Location = new System.Drawing.Point(112, 17);
            this.nudQty.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            this.nudQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudQty.Name = "nudQty";
            this.nudQty.Size = new System.Drawing.Size(70, 29);
            this.nudQty.TabIndex = 3;
            this.nudQty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nudQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudQty.ValueChanged += new System.EventHandler(this.Option_Changed);

            this.lblLineTotal.Font = new System.Drawing.Font("Georgia", 15F, System.Drawing.FontStyle.Bold);
            this.lblLineTotal.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.lblLineTotal.Location = new System.Drawing.Point(200, 14);
            this.lblLineTotal.Name = "lblLineTotal";
            this.lblLineTotal.Size = new System.Drawing.Size(300, 36);
            this.lblLineTotal.Text = "Total:";
            this.lblLineTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FillColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(38, 22, 12);
            this.btnCancel.Location = new System.Drawing.Point(20, 60);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Radius = 25;
            this.btnCancel.Size = new System.Drawing.Size(200, 50);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";

            this.btnAddToCart.FillColor = System.Drawing.Color.FromArgb(59, 32, 16);
            this.btnAddToCart.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnAddToCart.ForeColor = System.Drawing.Color.White;
            this.btnAddToCart.Location = new System.Drawing.Point(240, 60);
            this.btnAddToCart.Name = "btnAddToCart";
            this.btnAddToCart.Radius = 25;
            this.btnAddToCart.Size = new System.Drawing.Size(260, 50);
            this.btnAddToCart.TabIndex = 4;
            this.btnAddToCart.Text = "Add to Cart";
            this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click);

            this.AcceptButton = this.btnAddToCart;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(242, 224, 212);
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(520, 585);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.grpAddOns);
            this.Controls.Add(this.grpSize);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblItemName);
            this.Controls.Add(this.picItem);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ItemOptionsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Customize Your Order";
            this.Load += new System.EventHandler(this.ItemOptionsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picItem)).EndInit();
            this.grpSize.ResumeLayout(false);
            this.grpAddOns.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.PictureBox picItem;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.GroupBox grpSize;
        private System.Windows.Forms.RadioButton rdoRegular;
        private System.Windows.Forms.RadioButton rdoUpsize;
        private System.Windows.Forms.GroupBox grpAddOns;
        private System.Windows.Forms.FlowLayoutPanel flpAddOns;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.NumericUpDown nudQty;
        private System.Windows.Forms.Label lblLineTotal;
        private SlacBucksKiosk.RoundedButton btnCancel;
        private SlacBucksKiosk.RoundedButton btnAddToCart;
    }
}
