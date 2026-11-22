namespace HoneyAndCrumb.Client
{
    partial class frmRecordPayment
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.DataGridView gridOrders;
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
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeader = new System.Windows.Forms.Label();
            this.gridOrders = new System.Windows.Forms.DataGridView();
            this.grpPay = new System.Windows.Forms.GroupBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnPay = new System.Windows.Forms.Button();
            this.txtRef = new System.Windows.Forms.TextBox();
            this.lblRef = new System.Windows.Forms.Label();
            this.cboMethod = new System.Windows.Forms.ComboBox();
            this.lblMethod = new System.Windows.Forms.Label();
            this.numAmount = new System.Windows.Forms.NumericUpDown();
            this.lblAmount = new System.Windows.Forms.Label();
            this.cboOrder = new System.Windows.Forms.ComboBox();
            this.lblOrder = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridOrders)).BeginInit();
            this.grpPay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).BeginInit();
            this.SuspendLayout();

            this.lblHeader.AutoSize = true;
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblHeader.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblHeader.Text = "Record Payment";

            this.gridOrders.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridOrders.MultiSelect = false;
            this.gridOrders.ReadOnly = true;
            this.gridOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridOrders.Size = new System.Drawing.Size(968, 280);

            this.grpPay.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.grpPay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPay.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.grpPay.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.grpPay.Text = "Payment Details";
            this.grpPay.Controls.Add(this.lblStatus);
            this.grpPay.Controls.Add(this.btnPay);
            this.grpPay.Controls.Add(this.txtRef);
            this.grpPay.Controls.Add(this.lblRef);
            this.grpPay.Controls.Add(this.cboMethod);
            this.grpPay.Controls.Add(this.lblMethod);
            this.grpPay.Controls.Add(this.numAmount);
            this.grpPay.Controls.Add(this.lblAmount);
            this.grpPay.Controls.Add(this.cboOrder);
            this.grpPay.Controls.Add(this.lblOrder);

            this.lblOrder.AutoSize = true;
            this.lblOrder.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblOrder.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblOrder.Location = new System.Drawing.Point(20, 34);
            this.lblOrder.Text = "Select Order";

            this.cboOrder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboOrder.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboOrder.Location = new System.Drawing.Point(20, 54);
            this.cboOrder.Size = new System.Drawing.Size(340, 25);
            this.cboOrder.SelectedIndexChanged += new System.EventHandler(this.cboOrder_SelectedIndexChanged);

            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAmount.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblAmount.Location = new System.Drawing.Point(380, 34);
            this.lblAmount.Text = "Amount (₱)";

            this.numAmount.DecimalPlaces = 2;
            this.numAmount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numAmount.Location = new System.Drawing.Point(380, 54);
            this.numAmount.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numAmount.Size = new System.Drawing.Size(160, 25);

            this.lblMethod.AutoSize = true;
            this.lblMethod.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMethod.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblMethod.Location = new System.Drawing.Point(20, 96);
            this.lblMethod.Text = "Payment Method";

            this.cboMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMethod.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboMethod.Items.AddRange(new object[] { "Cash", "GCash", "Card" });
            this.cboMethod.Location = new System.Drawing.Point(20, 116);
            this.cboMethod.Size = new System.Drawing.Size(180, 25);

            this.lblRef.AutoSize = true;
            this.lblRef.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRef.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblRef.Location = new System.Drawing.Point(220, 96);
            this.lblRef.Text = "Reference # (optional)";

            this.txtRef.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtRef.Location = new System.Drawing.Point(220, 116);
            this.txtRef.Size = new System.Drawing.Size(260, 25);

            this.btnPay.Location = new System.Drawing.Point(20, 162);
            this.btnPay.Size = new System.Drawing.Size(190, 40);
            this.btnPay.Text = "Record Payment";
            this.btnPay.Click += new System.EventHandler(this.btnPay_Click);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblStatus.Location = new System.Drawing.Point(20, 214);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.grpPay);
            this.Controls.Add(this.gridOrders);
            this.Controls.Add(this.lblHeader);
            this.Name = "frmRecordPayment";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Record Payment";
            this.Load += new System.EventHandler(this.frmRecordPayment_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridOrders)).EndInit();
            this.grpPay.ResumeLayout(false);
            this.grpPay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}