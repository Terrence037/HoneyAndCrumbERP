namespace HoneyAndCrumb.Client
{
    partial class frmDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.TableLayoutPanel tblCards;
        private System.Windows.Forms.Panel pnlSales;
        private System.Windows.Forms.Panel pnlSalesAccent;
        private System.Windows.Forms.Label lblSalesTitle;
        private System.Windows.Forms.Label lblSalesValue;
        private System.Windows.Forms.Label lblSalesHint;
        private System.Windows.Forms.Panel pnlOrders;
        private System.Windows.Forms.Panel pnlOrdersAccent;
        private System.Windows.Forms.Label lblOrdersTitle;
        private System.Windows.Forms.Label lblOrdersValue;
        private System.Windows.Forms.Label lblOrdersHint;
        private System.Windows.Forms.Panel pnlStock;
        private System.Windows.Forms.Panel pnlStockAccent;
        private System.Windows.Forms.Label lblStockTitle;
        private System.Windows.Forms.Label lblStockValue;
        private System.Windows.Forms.Label lblStockHint;
        private System.Windows.Forms.Panel pnlCustomers;
        private System.Windows.Forms.Panel pnlCustomersAccent;
        private System.Windows.Forms.Label lblCustomersTitle;
        private System.Windows.Forms.Label lblCustomersValue;
        private System.Windows.Forms.Label lblCustomersHint;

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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tblCards = new System.Windows.Forms.TableLayoutPanel();
            this.pnlSales = new System.Windows.Forms.Panel();
            this.lblSalesHint = new System.Windows.Forms.Label();
            this.lblSalesValue = new System.Windows.Forms.Label();
            this.lblSalesTitle = new System.Windows.Forms.Label();
            this.pnlSalesAccent = new System.Windows.Forms.Panel();
            this.pnlOrders = new System.Windows.Forms.Panel();
            this.lblOrdersHint = new System.Windows.Forms.Label();
            this.lblOrdersValue = new System.Windows.Forms.Label();
            this.lblOrdersTitle = new System.Windows.Forms.Label();
            this.pnlOrdersAccent = new System.Windows.Forms.Panel();
            this.pnlStock = new System.Windows.Forms.Panel();
            this.lblStockHint = new System.Windows.Forms.Label();
            this.lblStockValue = new System.Windows.Forms.Label();
            this.lblStockTitle = new System.Windows.Forms.Label();
            this.pnlStockAccent = new System.Windows.Forms.Panel();
            this.pnlCustomers = new System.Windows.Forms.Panel();
            this.lblCustomersHint = new System.Windows.Forms.Label();
            this.lblCustomersValue = new System.Windows.Forms.Label();
            this.lblCustomersTitle = new System.Windows.Forms.Label();
            this.pnlCustomersAccent = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            this.tblCards.SuspendLayout();
            this.pnlSales.SuspendLayout();
            this.pnlOrders.SuspendLayout();
            this.pnlStock.SuspendLayout();
            this.pnlCustomers.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(16, 16);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(968, 70);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblTitle.Location = new System.Drawing.Point(8, 4);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(136, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Dashboard";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblSubtitle.Location = new System.Drawing.Point(10, 40);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(120, 19);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Workspace overview";
            // 
            // tblCards
            // 
            this.tblCards.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.tblCards.ColumnCount = 2;
            this.tblCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblCards.Controls.Add(this.pnlSales, 0, 0);
            this.tblCards.Controls.Add(this.pnlOrders, 1, 0);
            this.tblCards.Controls.Add(this.pnlStock, 0, 1);
            this.tblCards.Controls.Add(this.pnlCustomers, 1, 1);
            this.tblCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblCards.Location = new System.Drawing.Point(16, 86);
            this.tblCards.Name = "tblCards";
            this.tblCards.RowCount = 2;
            this.tblCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblCards.Size = new System.Drawing.Size(968, 498);
            this.tblCards.TabIndex = 1;
            // 
            // pnlSales
            // 
            this.pnlSales.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.pnlSales.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSales.Controls.Add(this.lblSalesHint);
            this.pnlSales.Controls.Add(this.lblSalesValue);
            this.pnlSales.Controls.Add(this.lblSalesTitle);
            this.pnlSales.Controls.Add(this.pnlSalesAccent);
            this.pnlSales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSales.Location = new System.Drawing.Point(10, 10);
            this.pnlSales.Margin = new System.Windows.Forms.Padding(10);
            this.pnlSales.Name = "pnlSales";
            this.pnlSales.Size = new System.Drawing.Size(464, 229);
            this.pnlSales.TabIndex = 0;
            // 
            // pnlSalesAccent
            // 
            this.pnlSalesAccent.BackColor = System.Drawing.Color.FromArgb(203, 170, 96);
            this.pnlSalesAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSalesAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlSalesAccent.Name = "pnlSalesAccent";
            this.pnlSalesAccent.Size = new System.Drawing.Size(462, 6);
            this.pnlSalesAccent.TabIndex = 0;
            // 
            // lblSalesTitle
            // 
            this.lblSalesTitle.AutoSize = true;
            this.lblSalesTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSalesTitle.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblSalesTitle.Location = new System.Drawing.Point(22, 26);
            this.lblSalesTitle.Name = "lblSalesTitle";
            this.lblSalesTitle.Size = new System.Drawing.Size(92, 20);
            this.lblSalesTitle.TabIndex = 1;
            this.lblSalesTitle.Text = "Total Sales";
            // 
            // lblSalesValue
            // 
            this.lblSalesValue.AutoSize = true;
            this.lblSalesValue.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblSalesValue.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblSalesValue.Location = new System.Drawing.Point(20, 62);
            this.lblSalesValue.Name = "lblSalesValue";
            this.lblSalesValue.Size = new System.Drawing.Size(110, 50);
            this.lblSalesValue.TabIndex = 2;
            this.lblSalesValue.Text = "₱0.00";
            // 
            // lblSalesHint
            // 
            this.lblSalesHint.AutoSize = true;
            this.lblSalesHint.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSalesHint.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblSalesHint.Location = new System.Drawing.Point(23, 128);
            this.lblSalesHint.Name = "lblSalesHint";
            this.lblSalesHint.Size = new System.Drawing.Size(145, 17);
            this.lblSalesHint.TabIndex = 3;
            this.lblSalesHint.Text = "Recorded paid orders";
            // 
            // pnlOrders
            // 
            this.pnlOrders.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.pnlOrders.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOrders.Controls.Add(this.lblOrdersHint);
            this.pnlOrders.Controls.Add(this.lblOrdersValue);
            this.pnlOrders.Controls.Add(this.lblOrdersTitle);
            this.pnlOrders.Controls.Add(this.pnlOrdersAccent);
            this.pnlOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOrders.Location = new System.Drawing.Point(494, 10);
            this.pnlOrders.Margin = new System.Windows.Forms.Padding(10);
            this.pnlOrders.Name = "pnlOrders";
            this.pnlOrders.Size = new System.Drawing.Size(464, 229);
            this.pnlOrders.TabIndex = 1;
            // 
            // pnlOrdersAccent
            // 
            this.pnlOrdersAccent.BackColor = System.Drawing.Color.FromArgb(253, 217, 138);
            this.pnlOrdersAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlOrdersAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlOrdersAccent.Name = "pnlOrdersAccent";
            this.pnlOrdersAccent.Size = new System.Drawing.Size(462, 6);
            this.pnlOrdersAccent.TabIndex = 0;
            // 
            // lblOrdersTitle
            // 
            this.lblOrdersTitle.AutoSize = true;
            this.lblOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblOrdersTitle.Location = new System.Drawing.Point(22, 26);
            this.lblOrdersTitle.Name = "lblOrdersTitle";
            this.lblOrdersTitle.Size = new System.Drawing.Size(111, 20);
            this.lblOrdersTitle.TabIndex = 1;
            this.lblOrdersTitle.Text = "Active Orders";
            // 
            // lblOrdersValue
            // 
            this.lblOrdersValue.AutoSize = true;
            this.lblOrdersValue.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblOrdersValue.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblOrdersValue.Location = new System.Drawing.Point(20, 62);
            this.lblOrdersValue.Name = "lblOrdersValue";
            this.lblOrdersValue.Size = new System.Drawing.Size(40, 50);
            this.lblOrdersValue.TabIndex = 2;
            this.lblOrdersValue.Text = "0";
            // 
            // lblOrdersHint
            // 
            this.lblOrdersHint.AutoSize = true;
            this.lblOrdersHint.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblOrdersHint.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblOrdersHint.Location = new System.Drawing.Point(23, 128);
            this.lblOrdersHint.Name = "lblOrdersHint";
            this.lblOrdersHint.Size = new System.Drawing.Size(156, 17);
            this.lblOrdersHint.TabIndex = 3;
            this.lblOrdersHint.Text = "Orders in queue today";
            // 
            // pnlStock
            // 
            this.pnlStock.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.pnlStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStock.Controls.Add(this.lblStockHint);
            this.pnlStock.Controls.Add(this.lblStockValue);
            this.pnlStock.Controls.Add(this.lblStockTitle);
            this.pnlStock.Controls.Add(this.pnlStockAccent);
            this.pnlStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStock.Location = new System.Drawing.Point(10, 259);
            this.pnlStock.Margin = new System.Windows.Forms.Padding(10);
            this.pnlStock.Name = "pnlStock";
            this.pnlStock.Size = new System.Drawing.Size(464, 229);
            this.pnlStock.TabIndex = 2;
            // 
            // pnlStockAccent
            // 
            this.pnlStockAccent.BackColor = System.Drawing.Color.FromArgb(198, 178, 123);
            this.pnlStockAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStockAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlStockAccent.Name = "pnlStockAccent";
            this.pnlStockAccent.Size = new System.Drawing.Size(462, 6);
            this.pnlStockAccent.TabIndex = 0;
            // 
            // lblStockTitle
            // 
            this.lblStockTitle.AutoSize = true;
            this.lblStockTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStockTitle.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblStockTitle.Location = new System.Drawing.Point(22, 26);
            this.lblStockTitle.Name = "lblStockTitle";
            this.lblStockTitle.Size = new System.Drawing.Size(118, 20);
            this.lblStockTitle.TabIndex = 1;
            this.lblStockTitle.Text = "Menu & Stock";
            // 
            // lblStockValue
            // 
            this.lblStockValue.AutoSize = true;
            this.lblStockValue.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblStockValue.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblStockValue.Location = new System.Drawing.Point(20, 62);
            this.lblStockValue.Name = "lblStockValue";
            this.lblStockValue.Size = new System.Drawing.Size(40, 50);
            this.lblStockValue.TabIndex = 2;
            this.lblStockValue.Text = "0";
            // 
            // lblStockHint
            // 
            this.lblStockHint.AutoSize = true;
            this.lblStockHint.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStockHint.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblStockHint.Location = new System.Drawing.Point(23, 128);
            this.lblStockHint.Name = "lblStockHint";
            this.lblStockHint.Size = new System.Drawing.Size(145, 17);
            this.lblStockHint.TabIndex = 3;
            this.lblStockHint.Text = "Active bakery items";
            // 
            // pnlCustomers
            // 
            this.pnlCustomers.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.pnlCustomers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCustomers.Controls.Add(this.lblCustomersHint);
            this.pnlCustomers.Controls.Add(this.lblCustomersValue);
            this.pnlCustomers.Controls.Add(this.lblCustomersTitle);
            this.pnlCustomers.Controls.Add(this.pnlCustomersAccent);
            this.pnlCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCustomers.Location = new System.Drawing.Point(494, 259);
            this.pnlCustomers.Margin = new System.Windows.Forms.Padding(10);
            this.pnlCustomers.Name = "pnlCustomers";
            this.pnlCustomers.Size = new System.Drawing.Size(464, 229);
            this.pnlCustomers.TabIndex = 3;
            // 
            // pnlCustomersAccent
            // 
            this.pnlCustomersAccent.BackColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.pnlCustomersAccent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCustomersAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlCustomersAccent.Name = "pnlCustomersAccent";
            this.pnlCustomersAccent.Size = new System.Drawing.Size(462, 6);
            this.pnlCustomersAccent.TabIndex = 0;
            // 
            // lblCustomersTitle
            // 
            this.lblCustomersTitle.AutoSize = true;
            this.lblCustomersTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCustomersTitle.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblCustomersTitle.Location = new System.Drawing.Point(22, 26);
            this.lblCustomersTitle.Name = "lblCustomersTitle";
            this.lblCustomersTitle.Size = new System.Drawing.Size(89, 20);
            this.lblCustomersTitle.TabIndex = 1;
            this.lblCustomersTitle.Text = "Customers";
            // 
            // lblCustomersValue
            // 
            this.lblCustomersValue.AutoSize = true;
            this.lblCustomersValue.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblCustomersValue.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblCustomersValue.Location = new System.Drawing.Point(20, 62);
            this.lblCustomersValue.Name = "lblCustomersValue";
            this.lblCustomersValue.Size = new System.Drawing.Size(40, 50);
            this.lblCustomersValue.TabIndex = 2;
            this.lblCustomersValue.Text = "0";
            // 
            // lblCustomersHint
            // 
            this.lblCustomersHint.AutoSize = true;
            this.lblCustomersHint.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCustomersHint.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblCustomersHint.Location = new System.Drawing.Point(23, 128);
            this.lblCustomersHint.Name = "lblCustomersHint";
            this.lblCustomersHint.Size = new System.Drawing.Size(145, 17);
            this.lblCustomersHint.TabIndex = 3;
            this.lblCustomersHint.Text = "Registered accounts";
            // 
            // frmDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.tblCards);
            this.Controls.Add(this.pnlHeader);
            this.Name = "frmDashboard";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Dashboard";
            this.Load += new System.EventHandler(this.frmDashboard_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tblCards.ResumeLayout(false);
            this.pnlSales.ResumeLayout(false);
            this.pnlSales.PerformLayout();
            this.pnlOrders.ResumeLayout(false);
            this.pnlOrders.PerformLayout();
            this.pnlStock.ResumeLayout(false);
            this.pnlStock.PerformLayout();
            this.pnlCustomers.ResumeLayout(false);
            this.pnlCustomers.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}