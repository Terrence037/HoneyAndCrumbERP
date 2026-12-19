namespace HoneyAndCrumb.Client
{
    partial class frmSales
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cboCustomer;
        private System.Windows.Forms.Button btnSearchCustomer;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox cboProduct;
        private System.Windows.Forms.Button btnSearchProduct;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.NumericUpDown numQty;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.DataGridView gridLines;
        private System.Windows.Forms.Panel pnlCartActions;
        private System.Windows.Forms.Button btnRemoveItem;
        private System.Windows.Forms.Panel pnlSummaryCard;
        private System.Windows.Forms.Panel pnlCardHeader;
        private System.Windows.Forms.Label lblCardTitle;
        private System.Windows.Forms.Label lblSummaryCustomer;
        private System.Windows.Forms.Label lblItemsCountTitle;
        private System.Windows.Forms.Label lblItemsCountVal;
        private System.Windows.Forms.Label lblVatableTitle;
        private System.Windows.Forms.Label lblVatableVal;
        private System.Windows.Forms.Label lblVatTitle;
        private System.Windows.Forms.Label lblVatVal;
        private System.Windows.Forms.Panel pnlDivider;
        private System.Windows.Forms.Label lblTotalTitle;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnSaveOrder;
        private System.Windows.Forms.Button btnClearOrder;
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeader = new System.Windows.Forms.Label();
            this.pnlSummaryCard = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnClearOrder = new System.Windows.Forms.Button();
            this.btnSaveOrder = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.lblVatVal = new System.Windows.Forms.Label();
            this.lblVatTitle = new System.Windows.Forms.Label();
            this.lblVatableVal = new System.Windows.Forms.Label();
            this.lblVatableTitle = new System.Windows.Forms.Label();
            this.lblItemsCountVal = new System.Windows.Forms.Label();
            this.lblItemsCountTitle = new System.Windows.Forms.Label();
            this.lblSummaryCustomer = new System.Windows.Forms.Label();
            this.pnlCardHeader = new System.Windows.Forms.Panel();
            this.lblCardTitle = new System.Windows.Forms.Label();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.gridLines = new System.Windows.Forms.DataGridView();
            this.pnlCartActions = new System.Windows.Forms.Panel();
            this.btnRemoveItem = new System.Windows.Forms.Button();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.numQty = new System.Windows.Forms.NumericUpDown();
            this.lblQty = new System.Windows.Forms.Label();
            this.btnSearchProduct = new System.Windows.Forms.Button();
            this.cboProduct = new System.Windows.Forms.ComboBox();
            this.lblProduct = new System.Windows.Forms.Label();
            this.btnSearchCustomer = new System.Windows.Forms.Button();
            this.cboCustomer = new System.Windows.Forms.ComboBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.pnlSummaryCard.SuspendLayout();
            this.pnlCardHeader.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridLines)).BeginInit();
            this.pnlCartActions.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).BeginInit();
            this.SuspendLayout();

            // lblHeader
            this.lblHeader.AutoSize = false;
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblHeader.Size = new System.Drawing.Size(968, 40);
            this.lblHeader.Text = "Sales - Take Order";

            // RIGHT SUMMARY CALCULATION CARD
            this.pnlSummaryCard.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.pnlSummaryCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSummaryCard.Controls.Add(this.lblStatus);
            this.pnlSummaryCard.Controls.Add(this.btnClearOrder);
            this.pnlSummaryCard.Controls.Add(this.btnSaveOrder);
            this.pnlSummaryCard.Controls.Add(this.lblTotal);
            this.pnlSummaryCard.Controls.Add(this.lblTotalTitle);
            this.pnlSummaryCard.Controls.Add(this.pnlDivider);
            this.pnlSummaryCard.Controls.Add(this.lblVatVal);
            this.pnlSummaryCard.Controls.Add(this.lblVatTitle);
            this.pnlSummaryCard.Controls.Add(this.lblVatableVal);
            this.pnlSummaryCard.Controls.Add(this.lblVatableTitle);
            this.pnlSummaryCard.Controls.Add(this.lblItemsCountVal);
            this.pnlSummaryCard.Controls.Add(this.lblItemsCountTitle);
            this.pnlSummaryCard.Controls.Add(this.lblSummaryCustomer);
            this.pnlSummaryCard.Controls.Add(this.pnlCardHeader);
            this.pnlSummaryCard.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSummaryCard.Size = new System.Drawing.Size(330, 528);

            this.pnlCardHeader.BackColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.pnlCardHeader.Controls.Add(this.lblCardTitle);
            this.pnlCardHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCardHeader.Size = new System.Drawing.Size(328, 46);

            this.lblCardTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCardTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCardTitle.ForeColor = System.Drawing.Color.FromArgb(253, 217, 138);
            this.lblCardTitle.Padding = new System.Windows.Forms.Padding(14, 0, 14, 0);
            this.lblCardTitle.Text = "Order Summary & PH VAT";
            this.lblCardTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblSummaryCustomer.AutoSize = false;
            this.lblSummaryCustomer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSummaryCustomer.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblSummaryCustomer.Location = new System.Drawing.Point(16, 60);
            this.lblSummaryCustomer.Size = new System.Drawing.Size(296, 24);
            this.lblSummaryCustomer.Text = "Customer: -";

            this.lblItemsCountTitle.AutoSize = true;
            this.lblItemsCountTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblItemsCountTitle.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblItemsCountTitle.Location = new System.Drawing.Point(16, 102);
            this.lblItemsCountTitle.Text = "Total Units:";

            this.lblItemsCountVal.AutoSize = false;
            this.lblItemsCountVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblItemsCountVal.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblItemsCountVal.Location = new System.Drawing.Point(170, 102);
            this.lblItemsCountVal.Size = new System.Drawing.Size(140, 22);
            this.lblItemsCountVal.Text = "0";
            this.lblItemsCountVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblVatableTitle.AutoSize = true;
            this.lblVatableTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblVatableTitle.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblVatableTitle.Location = new System.Drawing.Point(16, 136);
            this.lblVatableTitle.Text = "VATable Sales (Net):";

            this.lblVatableVal.AutoSize = false;
            this.lblVatableVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblVatableVal.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblVatableVal.Location = new System.Drawing.Point(170, 136);
            this.lblVatableVal.Size = new System.Drawing.Size(140, 22);
            this.lblVatableVal.Text = "₱0.00";
            this.lblVatableVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblVatTitle.AutoSize = true;
            this.lblVatTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblVatTitle.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblVatTitle.Location = new System.Drawing.Point(16, 170);
            this.lblVatTitle.Text = "12% VAT (BIR):";

            this.lblVatVal.AutoSize = false;
            this.lblVatVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblVatVal.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblVatVal.Location = new System.Drawing.Point(170, 170);
            this.lblVatVal.Size = new System.Drawing.Size(140, 22);
            this.lblVatVal.Text = "₱0.00";
            this.lblVatVal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(198, 178, 123);
            this.pnlDivider.Location = new System.Drawing.Point(16, 208);
            this.pnlDivider.Size = new System.Drawing.Size(296, 1);

            this.lblTotalTitle.AutoSize = true;
            this.lblTotalTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalTitle.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblTotalTitle.Location = new System.Drawing.Point(16, 224);
            this.lblTotalTitle.Text = "TOTAL DUE (VAT-Inclusive)";

            this.lblTotal.AutoSize = false;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblTotal.Location = new System.Drawing.Point(16, 250);
            this.lblTotal.Size = new System.Drawing.Size(296, 46);
            this.lblTotal.Text = "₱0.00";

            this.btnSaveOrder.Location = new System.Drawing.Point(16, 314);
            this.btnSaveOrder.Size = new System.Drawing.Size(296, 46);
            this.btnSaveOrder.Text = "Submit Order";
            this.btnSaveOrder.Click += new System.EventHandler(this.btnSaveOrder_Click);

            this.btnClearOrder.Location = new System.Drawing.Point(16, 370);
            this.btnClearOrder.Size = new System.Drawing.Size(296, 38);
            this.btnClearOrder.Text = "Clear Cart";
            this.btnClearOrder.Click += new System.EventHandler(this.btnClearOrder_Click);

            this.lblStatus.AutoSize = false;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblStatus.Location = new System.Drawing.Point(16, 422);
            this.lblStatus.Size = new System.Drawing.Size(296, 70);

            // LEFT ITEMS AREA
            this.pnlLeft.Controls.Add(this.gridLines);
            this.pnlLeft.Controls.Add(this.pnlCartActions);
            this.pnlLeft.Controls.Add(this.pnlTop);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLeft.Padding = new System.Windows.Forms.Padding(0, 0, 14, 0);

            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.pnlTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTop.Controls.Add(this.btnAddItem);
            this.pnlTop.Controls.Add(this.numQty);
            this.pnlTop.Controls.Add(this.lblQty);
            this.pnlTop.Controls.Add(this.btnSearchProduct);
            this.pnlTop.Controls.Add(this.cboProduct);
            this.pnlTop.Controls.Add(this.lblProduct);
            this.pnlTop.Controls.Add(this.btnSearchCustomer);
            this.pnlTop.Controls.Add(this.cboCustomer);
            this.pnlTop.Controls.Add(this.lblCustomer);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(624, 134);

            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblCustomer.Location = new System.Drawing.Point(14, 10);
            this.lblCustomer.Text = "Customer";

            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboCustomer.Location = new System.Drawing.Point(14, 30);
            this.cboCustomer.Size = new System.Drawing.Size(340, 25);
            this.cboCustomer.SelectedIndexChanged += new System.EventHandler(this.cboCustomer_SelectedIndexChanged);

            this.btnSearchCustomer.Location = new System.Drawing.Point(362, 27);
            this.btnSearchCustomer.Size = new System.Drawing.Size(120, 30);
            this.btnSearchCustomer.Text = "Search...";
            this.btnSearchCustomer.Click += new System.EventHandler(this.btnSearchCustomer_Click);

            this.lblProduct.AutoSize = true;
            this.lblProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProduct.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblProduct.Location = new System.Drawing.Point(14, 68);
            this.lblProduct.Text = "Menu Item & Stock";

            this.cboProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProduct.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboProduct.Location = new System.Drawing.Point(14, 88);
            this.cboProduct.Size = new System.Drawing.Size(250, 25);

            this.btnSearchProduct.Location = new System.Drawing.Point(272, 85);
            this.btnSearchProduct.Size = new System.Drawing.Size(100, 30);
            this.btnSearchProduct.Text = "Search...";
            this.btnSearchProduct.Click += new System.EventHandler(this.btnSearchProduct_Click);

            this.lblQty.AutoSize = true;
            this.lblQty.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblQty.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblQty.Location = new System.Drawing.Point(384, 68);
            this.lblQty.Text = "Qty";

            this.numQty.DecimalPlaces = 0;
            this.numQty.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numQty.Location = new System.Drawing.Point(384, 88);
            this.numQty.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numQty.Size = new System.Drawing.Size(74, 25);
            this.numQty.Value = new decimal(new int[] { 1, 0, 0, 0 });

            this.btnAddItem.Location = new System.Drawing.Point(468, 82);
            this.btnAddItem.Size = new System.Drawing.Size(130, 36);
            this.btnAddItem.Text = "Add to Order";
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);

            this.gridLines.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridLines.ReadOnly = true;

            this.pnlCartActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlCartActions.Height = 46;
            this.pnlCartActions.Controls.Add(this.btnRemoveItem);

            this.btnRemoveItem.Location = new System.Drawing.Point(0, 8);
            this.btnRemoveItem.Size = new System.Drawing.Size(175, 34);
            this.btnRemoveItem.Text = "Remove Selected Item";
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);

            // frmSales
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.pnlLeft);
            this.Controls.Add(this.pnlSummaryCard);
            this.Controls.Add(this.lblHeader);
            this.Name = "frmSales";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Sales - Take Order";
            this.Load += new System.EventHandler(this.frmSales_Load);
            this.pnlSummaryCard.ResumeLayout(false);
            this.pnlSummaryCard.PerformLayout();
            this.pnlCardHeader.ResumeLayout(false);
            this.pnlLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridLines)).EndInit();
            this.pnlCartActions.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).EndInit();
            this.ResumeLayout(false);
        }
    }
}