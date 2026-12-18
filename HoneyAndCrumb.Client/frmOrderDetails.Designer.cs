namespace HoneyAndCrumb.Client
{
    partial class frmOrderDetails
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.Label lblOrderTitle;
        private System.Windows.Forms.Label lblMeta;
        private System.Windows.Forms.Label lblAmounts;
        private System.Windows.Forms.Label lblItemsTitle;
        private System.Windows.Forms.DataGridView gridItems;
        private System.Windows.Forms.Label lblPaymentsTitle;
        private System.Windows.Forms.DataGridView gridPayments;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSummary = new System.Windows.Forms.Panel();
            this.lblAmounts = new System.Windows.Forms.Label();
            this.lblMeta = new System.Windows.Forms.Label();
            this.lblOrderTitle = new System.Windows.Forms.Label();
            this.lblItemsTitle = new System.Windows.Forms.Label();
            this.gridItems = new System.Windows.Forms.DataGridView();
            this.lblPaymentsTitle = new System.Windows.Forms.Label();
            this.gridPayments = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridPayments)).BeginInit();
            this.SuspendLayout();

            this.pnlSummary.BackColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.pnlSummary.Controls.Add(this.lblAmounts);
            this.pnlSummary.Controls.Add(this.lblMeta);
            this.pnlSummary.Controls.Add(this.lblOrderTitle);
            this.pnlSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSummary.Size = new System.Drawing.Size(780, 96);

            this.lblOrderTitle.AutoSize = true;
            this.lblOrderTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblOrderTitle.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.lblOrderTitle.Location = new System.Drawing.Point(16, 12);
            this.lblOrderTitle.Text = "Order Breakdown";

            this.lblMeta.AutoSize = true;
            this.lblMeta.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMeta.ForeColor = System.Drawing.Color.FromArgb(203, 170, 96);
            this.lblMeta.Location = new System.Drawing.Point(18, 44);
            this.lblMeta.Text = "Loading...";

            this.lblAmounts.AutoSize = true;
            this.lblAmounts.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblAmounts.ForeColor = System.Drawing.Color.FromArgb(253, 217, 138);
            this.lblAmounts.Location = new System.Drawing.Point(18, 66);
            this.lblAmounts.Text = "";

            this.lblItemsTitle.AutoSize = false;
            this.lblItemsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblItemsTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblItemsTitle.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblItemsTitle.Size = new System.Drawing.Size(780, 32);
            this.lblItemsTitle.Text = "Ordered Items";
            this.lblItemsTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

            this.gridItems.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridItems.ReadOnly = true;
            this.gridItems.Size = new System.Drawing.Size(780, 180);

            this.lblPaymentsTitle.AutoSize = false;
            this.lblPaymentsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPaymentsTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPaymentsTitle.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblPaymentsTitle.Size = new System.Drawing.Size(780, 32);
            this.lblPaymentsTitle.Text = "Payment Breakdown (Partial & Full Payments)";
            this.lblPaymentsTitle.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

            this.gridPayments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridPayments.ReadOnly = true;

            this.btnClose.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnClose.Height = 40;
            this.btnClose.Text = "Close Breakdown";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.ClientSize = new System.Drawing.Size(800, 560);
            this.Controls.Add(this.gridPayments);
            this.Controls.Add(this.lblPaymentsTitle);
            this.Controls.Add(this.gridItems);
            this.Controls.Add(this.lblItemsTitle);
            this.Controls.Add(this.pnlSummary);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmOrderDetails";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Order & Payment Breakdown";
            this.Load += new System.EventHandler(this.frmOrderDetails_Load);
            this.pnlSummary.ResumeLayout(false);
            this.pnlSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridPayments)).EndInit();
            this.ResumeLayout(false);
        }
    }
}