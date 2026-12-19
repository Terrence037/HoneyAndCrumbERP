namespace HoneyAndCrumb.Client
{
    partial class frmOperationalReports
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.Button btnViewBreakdown;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.DataGridView gridReport;
        private System.Windows.Forms.Label lblSummary;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeader = new System.Windows.Forms.Label();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnViewBreakdown = new System.Windows.Forms.Button();
            this.btnFilter = new System.Windows.Forms.Button();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblFrom = new System.Windows.Forms.Label();
            this.gridReport = new System.Windows.Forms.DataGridView();
            this.lblSummary = new System.Windows.Forms.Label();
            this.pnlFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridReport)).BeginInit();
            this.SuspendLayout();

            this.lblHeader.AutoSize = false;
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblHeader.Size = new System.Drawing.Size(968, 40);
            this.lblHeader.Text = "Operational Reports && Print";

            this.pnlFilter.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.pnlFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFilter.Controls.Add(this.btnPrint);
            this.pnlFilter.Controls.Add(this.btnViewBreakdown);
            this.pnlFilter.Controls.Add(this.btnFilter);
            this.pnlFilter.Controls.Add(this.dtpTo);
            this.pnlFilter.Controls.Add(this.lblTo);
            this.pnlFilter.Controls.Add(this.dtpFrom);
            this.pnlFilter.Controls.Add(this.lblFrom);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Size = new System.Drawing.Size(968, 76);

            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFrom.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblFrom.Location = new System.Drawing.Point(16, 10);
            this.lblFrom.Text = "From Date";

            this.dtpFrom.CustomFormat = "MMM dd, yyyy";
            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(16, 30);
            this.dtpFrom.Size = new System.Drawing.Size(145, 25);

            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblTo.Location = new System.Drawing.Point(175, 10);
            this.lblTo.Text = "To Date";

            this.dtpTo.CustomFormat = "MMM dd, yyyy";
            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(175, 30);
            this.dtpTo.Size = new System.Drawing.Size(145, 25);

            this.btnFilter.Location = new System.Drawing.Point(338, 22);
            this.btnFilter.Size = new System.Drawing.Size(150, 38);
            this.btnFilter.Text = "Apply Date Filter";
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);

            this.btnViewBreakdown.Location = new System.Drawing.Point(500, 22);
            this.btnViewBreakdown.Size = new System.Drawing.Size(185, 38);
            this.btnViewBreakdown.Text = "View Order Breakdown";
            this.btnViewBreakdown.Click += new System.EventHandler(this.btnViewBreakdown_Click);

            this.btnPrint.Location = new System.Drawing.Point(697, 22);
            this.btnPrint.Size = new System.Drawing.Size(155, 38);
            this.btnPrint.Text = "Print / Export PDF";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);

            this.gridReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridReport.ReadOnly = true;

            this.lblSummary.AutoSize = true;
            this.lblSummary.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblSummary.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblSummary.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.gridReport);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblSummary);
            this.Name = "frmOperationalReports";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Operational Reports & Print";
            this.Load += new System.EventHandler(this.frmOperationalReports_Load);
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridReport)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}