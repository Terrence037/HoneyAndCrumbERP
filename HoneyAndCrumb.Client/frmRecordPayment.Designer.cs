namespace HoneyAndCrumb.Client
{
    partial class frmRecordPayment
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.CheckBox chkUnpaidOnly;
        private System.Windows.Forms.Button btnViewBreakdown;
        private System.Windows.Forms.DataGridView gridOrders;
        private System.Windows.Forms.Panel pnlBottomSplit;
        private System.Windows.Forms.GroupBox grpPay;
        private System.Windows.Forms.Label lblOrder;
        private System.Windows.Forms.ComboBox cboOrder;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.NumericUpDown numAmount;
        private System.Windows.Forms.Label lblMethod;
        private System.Windows.Forms.ComboBox cboMethod;
        private System.Windows.Forms.Label lblRef;
        private System.Windows.Forms.TextBox txtRef;
        private System.Windows.Forms.Button btnPay;
        private System.Windows.Forms.GroupBox grpBreakdown;
        private System.Windows.Forms.DataGridView gridPayments;
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeader = new System.Windows.Forms.Label();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.btnViewBreakdown = new System.Windows.Forms.Button();
            this.chkUnpaidOnly = new System.Windows.Forms.CheckBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.gridOrders = new System.Windows.Forms.DataGridView();
            this.pnlBottomSplit = new System.Windows.Forms.Panel();
            this.grpBreakdown = new System.Windows.Forms.GroupBox();
            this.gridPayments = new System.Windows.Forms.DataGridView();
            this.grpPay = new System.Windows.Forms.GroupBox();
            this.btnPay = new System.Windows.Forms.Button();
            this.txtRef = new System.Windows.Forms.TextBox();
            this.lblRef = new System.Windows.Forms.Label();
            this.cboMethod = new System.Windows.Forms.ComboBox();
            this.lblMethod = new System.Windows.Forms.Label();
            this.numAmount = new System.Windows.Forms.NumericUpDown();
            this.lblAmount = new System.Windows.Forms.Label();
            this.cboOrder = new System.Windows.Forms.ComboBox();
            this.lblOrder = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridOrders)).BeginInit();
            this.pnlBottomSplit.SuspendLayout();
            this.grpBreakdown.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridPayments)).BeginInit();
            this.grpPay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).BeginInit();
            this.SuspendLayout();

            this.lblHeader.AutoSize = false;
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblHeader.Size = new System.Drawing.Size(968, 40);
            this.lblHeader.Text = "Record Payment & Payment Breakdown";

            this.pnlSearch.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.pnlSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSearch.Controls.Add(this.btnViewBreakdown);
            this.pnlSearch.Controls.Add(this.chkUnpaidOnly);
            this.pnlSearch.Controls.Add(this.txtSearch);
            this.pnlSearch.Controls.Add(this.lblSearch);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearch.Size = new System.Drawing.Size(968, 52);

            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblSearch.Location = new System.Drawing.Point(14, 16);
            this.lblSearch.Text = "Search Orders:";

            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.Location = new System.Drawing.Point(124, 12);
            this.txtSearch.Size = new System.Drawing.Size(260, 25);
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            this.chkUnpaidOnly.AutoSize = true;
            this.chkUnpaidOnly.Checked = true;
            this.chkUnpaidOnly.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.chkUnpaidOnly.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.chkUnpaidOnly.Location = new System.Drawing.Point(404, 15);
            this.chkUnpaidOnly.Text = "Unpaid / Partial only";
            this.chkUnpaidOnly.CheckedChanged += new System.EventHandler(this.chkUnpaidOnly_CheckedChanged);

            this.btnViewBreakdown.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewBreakdown.Location = new System.Drawing.Point(760, 8);
            this.btnViewBreakdown.Size = new System.Drawing.Size(192, 34);
            this.btnViewBreakdown.Text = "View Order Breakdown";
            this.btnViewBreakdown.Click += new System.EventHandler(this.btnViewBreakdown_Click);

            this.gridOrders.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridOrders.MultiSelect = false;
            this.gridOrders.ReadOnly = true;
            this.gridOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridOrders.Size = new System.Drawing.Size(968, 195);
            this.gridOrders.SelectionChanged += new System.EventHandler(this.gridOrders_SelectionChanged);

            this.pnlBottomSplit.Controls.Add(this.grpBreakdown);
            this.pnlBottomSplit.Controls.Add(this.grpPay);
            this.pnlBottomSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBottomSplit.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);

            this.grpPay.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.grpPay.Controls.Add(this.btnPay);
            this.grpPay.Controls.Add(this.txtRef);
            this.grpPay.Controls.Add(this.lblRef);
            this.grpPay.Controls.Add(this.cboMethod);
            this.grpPay.Controls.Add(this.lblMethod);
            this.grpPay.Controls.Add(this.numAmount);
            this.grpPay.Controls.Add(this.lblAmount);
            this.grpPay.Controls.Add(this.cboOrder);
            this.grpPay.Controls.Add(this.lblOrder);
            this.grpPay.Dock = System.Windows.Forms.DockStyle.Left;
            this.grpPay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpPay.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.grpPay.Size = new System.Drawing.Size(430, 260);
            this.grpPay.Text = "Collect Payment";

            this.lblOrder.AutoSize = true;
            this.lblOrder.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOrder.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblOrder.Location = new System.Drawing.Point(16, 28);
            this.lblOrder.Text = "Order (type to search)";

            this.cboOrder.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboOrder.Location = new System.Drawing.Point(16, 48);
            this.cboOrder.Size = new System.Drawing.Size(394, 24);
            this.cboOrder.SelectedIndexChanged += new System.EventHandler(this.cboOrder_SelectedIndexChanged);

            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAmount.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblAmount.Location = new System.Drawing.Point(16, 84);
            this.lblAmount.Text = "Amount to Pay (₱)";

            this.numAmount.DecimalPlaces = 2;
            this.numAmount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numAmount.Location = new System.Drawing.Point(16, 104);
            this.numAmount.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numAmount.Size = new System.Drawing.Size(180, 25);

            this.lblMethod.AutoSize = true;
            this.lblMethod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMethod.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblMethod.Location = new System.Drawing.Point(214, 84);
            this.lblMethod.Text = "Mode of Payment";

            this.cboMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMethod.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboMethod.Items.AddRange(new object[] { "Cash", "GCash", "Card" });
            this.cboMethod.Location = new System.Drawing.Point(214, 104);
            this.cboMethod.Size = new System.Drawing.Size(196, 25);

            this.lblRef.AutoSize = true;
            this.lblRef.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRef.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblRef.Location = new System.Drawing.Point(16, 140);
            this.lblRef.Text = "Reference # (for GCash / Card)";

            this.txtRef.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtRef.Location = new System.Drawing.Point(16, 160);
            this.txtRef.Size = new System.Drawing.Size(394, 25);

            this.btnPay.Location = new System.Drawing.Point(16, 200);
            this.btnPay.Size = new System.Drawing.Size(200, 40);
            this.btnPay.Text = "Submit Payment";
            this.btnPay.Click += new System.EventHandler(this.btnPay_Click);

            this.grpBreakdown.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.grpBreakdown.Controls.Add(this.gridPayments);
            this.grpBreakdown.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpBreakdown.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpBreakdown.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.grpBreakdown.Text = "Payment Breakdown (Partial & Full History for Selected Order)";

            this.gridPayments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridPayments.ReadOnly = true;

            this.lblStatus.AutoSize = true;
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblStatus.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.pnlBottomSplit);
            this.Controls.Add(this.gridOrders);
            this.Controls.Add(this.pnlSearch);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblStatus);
            this.Name = "frmRecordPayment";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Record Payment";
            this.Load += new System.EventHandler(this.frmRecordPayment_Load);
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridOrders)).EndInit();
            this.pnlBottomSplit.ResumeLayout(false);
            this.grpBreakdown.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridPayments)).EndInit();
            this.grpPay.ResumeLayout(false);
            this.grpPay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}