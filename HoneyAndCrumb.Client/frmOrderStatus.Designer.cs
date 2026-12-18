namespace HoneyAndCrumb.Client
{
    partial class frmOrderStatus
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.DataGridView gridOrders;
        private System.Windows.Forms.Panel pnlControls;
        private System.Windows.Forms.Label lblStatusPick;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnViewBreakdown;
        private System.Windows.Forms.Button btnRefresh;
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
            this.pnlControls = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnViewBreakdown = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.lblStatusPick = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridOrders)).BeginInit();
            this.pnlControls.SuspendLayout();
            this.SuspendLayout();

            this.lblHeader.AutoSize = false;
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblHeader.Size = new System.Drawing.Size(968, 40);
            this.lblHeader.Text = "Track Order Status";

            this.gridOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridOrders.MultiSelect = false;
            this.gridOrders.ReadOnly = true;
            this.gridOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.pnlControls.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.pnlControls.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlControls.Controls.Add(this.lblStatus);
            this.pnlControls.Controls.Add(this.btnRefresh);
            this.pnlControls.Controls.Add(this.btnViewBreakdown);
            this.pnlControls.Controls.Add(this.btnUpdate);
            this.pnlControls.Controls.Add(this.cboStatus);
            this.pnlControls.Controls.Add(this.lblStatusPick);
            this.pnlControls.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlControls.Size = new System.Drawing.Size(968, 98);

            this.lblStatusPick.AutoSize = true;
            this.lblStatusPick.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatusPick.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblStatusPick.Location = new System.Drawing.Point(18, 12);
            this.lblStatusPick.Text = "New Status for Selected Order";

            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboStatus.Items.AddRange(new object[] { "Pending", "Baking", "Ready", "Completed", "Cancelled" });
            this.cboStatus.Location = new System.Drawing.Point(18, 34);
            this.cboStatus.Size = new System.Drawing.Size(210, 25);

            this.btnUpdate.Location = new System.Drawing.Point(242, 28);
            this.btnUpdate.Size = new System.Drawing.Size(170, 38);
            this.btnUpdate.Text = "Apply Status Change";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnViewBreakdown.Location = new System.Drawing.Point(424, 28);
            this.btnViewBreakdown.Size = new System.Drawing.Size(185, 38);
            this.btnViewBreakdown.Text = "View Order Breakdown";
            this.btnViewBreakdown.Click += new System.EventHandler(this.btnViewBreakdown_Click);

            this.btnRefresh.Location = new System.Drawing.Point(621, 28);
            this.btnRefresh.Size = new System.Drawing.Size(130, 38);
            this.btnRefresh.Text = "Refresh Orders";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblStatus.Location = new System.Drawing.Point(18, 70);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.gridOrders);
            this.Controls.Add(this.pnlControls);
            this.Controls.Add(this.lblHeader);
            this.Name = "frmOrderStatus";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Track Order Status";
            this.Load += new System.EventHandler(this.frmOrderStatus_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridOrders)).EndInit();
            this.pnlControls.ResumeLayout(false);
            this.pnlControls.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}