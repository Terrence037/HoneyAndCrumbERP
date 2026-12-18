namespace HoneyAndCrumb.Client
{
    partial class frmFinancials
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.TabControl tabStatements;
        private System.Windows.Forms.TabPage tabSummary;
        private System.Windows.Forms.TabPage tabRevenue;
        private System.Windows.Forms.TabPage tabPayroll;
        private System.Windows.Forms.TabPage tabReceivables;
        private System.Windows.Forms.DataGridView gridSummary;
        private System.Windows.Forms.DataGridView gridRevenue;
        private System.Windows.Forms.DataGridView gridPayroll;
        private System.Windows.Forms.DataGridView gridReceivables;
        private System.Windows.Forms.Label lblStatus;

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
            this.btnGenerate = new System.Windows.Forms.Button();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblFrom = new System.Windows.Forms.Label();
            this.tabStatements = new System.Windows.Forms.TabControl();
            this.tabSummary = new System.Windows.Forms.TabPage();
            this.gridSummary = new System.Windows.Forms.DataGridView();
            this.tabRevenue = new System.Windows.Forms.TabPage();
            this.gridRevenue = new System.Windows.Forms.DataGridView();
            this.tabPayroll = new System.Windows.Forms.TabPage();
            this.gridPayroll = new System.Windows.Forms.DataGridView();
            this.tabReceivables = new System.Windows.Forms.TabPage();
            this.gridReceivables = new System.Windows.Forms.DataGridView();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlFilter.SuspendLayout();
            this.tabStatements.SuspendLayout();
            this.tabSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSummary)).BeginInit();
            this.tabRevenue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridRevenue)).BeginInit();
            this.tabPayroll.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridPayroll)).BeginInit();
            this.tabReceivables.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridReceivables)).BeginInit();
            this.SuspendLayout();

            this.lblHeader.AutoSize = false;
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblHeader.Size = new System.Drawing.Size(968, 40);
            this.lblHeader.Text = "Financial Statements & Breakdown (PH BIR)";

            this.pnlFilter.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.pnlFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFilter.Controls.Add(this.btnPrint);
            this.pnlFilter.Controls.Add(this.btnGenerate);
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

            this.btnGenerate.Location = new System.Drawing.Point(338, 22);
            this.btnGenerate.Size = new System.Drawing.Size(175, 38);
            this.btnGenerate.Text = "Generate Statement";
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);

            this.btnPrint.Location = new System.Drawing.Point(525, 22);
            this.btnPrint.Size = new System.Drawing.Size(165, 38);
            this.btnPrint.Text = "Print / Export PDF";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);

            this.tabStatements.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabStatements.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.tabStatements.Controls.Add(this.tabSummary);
            this.tabStatements.Controls.Add(this.tabRevenue);
            this.tabStatements.Controls.Add(this.tabPayroll);
            this.tabStatements.Controls.Add(this.tabReceivables);

            this.tabSummary.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.tabSummary.Controls.Add(this.gridSummary);
            this.tabSummary.Padding = new System.Windows.Forms.Padding(6);
            this.tabSummary.Text = "Income & Tax Statement";

            this.gridSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridSummary.ReadOnly = true;

            this.tabRevenue.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.tabRevenue.Controls.Add(this.gridRevenue);
            this.tabRevenue.Padding = new System.Windows.Forms.Padding(6);
            this.tabRevenue.Text = "Revenue Breakdown";

            this.gridRevenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridRevenue.ReadOnly = true;

            this.tabPayroll.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.tabPayroll.Controls.Add(this.gridPayroll);
            this.tabPayroll.Padding = new System.Windows.Forms.Padding(6);
            this.tabPayroll.Text = "Payroll Expense Breakdown";

            this.gridPayroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridPayroll.ReadOnly = true;

            this.tabReceivables.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.tabReceivables.Controls.Add(this.gridReceivables);
            this.tabReceivables.Padding = new System.Windows.Forms.Padding(6);
            this.tabReceivables.Text = "Accounts Receivable";

            this.gridReceivables.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridReceivables.ReadOnly = true;

            this.lblStatus.AutoSize = true;
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblStatus.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.tabStatements);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblStatus);
            this.Name = "frmFinancials";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Financial Statements";
            this.Load += new System.EventHandler(this.frmFinancials_Load);
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.tabStatements.ResumeLayout(false);
            this.tabSummary.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridSummary)).EndInit();
            this.tabRevenue.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridRevenue)).EndInit();
            this.tabPayroll.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridPayroll)).EndInit();
            this.tabReceivables.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridReceivables)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}