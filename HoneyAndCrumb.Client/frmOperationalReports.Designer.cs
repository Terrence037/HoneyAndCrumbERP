namespace HoneyAndCrumb.Client
{
    partial class frmOperationalReports
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnFilter;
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
            this.btnFilter = new System.Windows.Forms.Button();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.gridReport = new System.Windows.Forms.DataGridView();
            this.lblSummary = new System.Windows.Forms.Label();
            this.pnlFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridReport)).BeginInit();
            this.SuspendLayout();

            this.lblHeader.AutoSize = true;
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblHeader.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblHeader.Text = "Operational Reports";

            this.pnlFilter.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.pnlFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Height = 68;
            this.pnlFilter.Controls.Add(this.btnFilter);
            this.pnlFilter.Controls.Add(this.dtpTo);
            this.pnlFilter.Controls.Add(this.dtpFrom);

            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(18, 20);
            this.dtpFrom.Size = new System.Drawing.Size(140, 25);

            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(174, 20);
            this.dtpTo.Size = new System.Drawing.Size(140, 25);

            this.btnFilter.Location = new System.Drawing.Point(332, 14);
            this.btnFilter.Size = new System.Drawing.Size(150, 38);
            this.btnFilter.Text = "Run Report";
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);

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
            this.Text = "Operational Reports";
            this.Load += new System.EventHandler(this.frmOperationalReports_Load);
            this.pnlFilter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridReport)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}