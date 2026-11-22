namespace HoneyAndCrumb.Client
{
    partial class frmPayroll
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.DataGridView gridPayroll;
        private System.Windows.Forms.GroupBox grpPayroll;
        private System.Windows.Forms.Label lblEmp;
        private System.Windows.Forms.ComboBox cboEmployee;
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.TextBox txtPeriod;
        private System.Windows.Forms.Label lblGross;
        private System.Windows.Forms.TextBox txtGross;
        private System.Windows.Forms.Label lblDed;
        private System.Windows.Forms.TextBox txtDeductions;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnMarkPaid;
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeader = new System.Windows.Forms.Label();
            this.gridPayroll = new System.Windows.Forms.DataGridView();
            this.grpPayroll = new System.Windows.Forms.GroupBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnMarkPaid = new System.Windows.Forms.Button();
            this.btnCreate = new System.Windows.Forms.Button();
            this.txtDeductions = new System.Windows.Forms.TextBox();
            this.lblDed = new System.Windows.Forms.Label();
            this.txtGross = new System.Windows.Forms.TextBox();
            this.lblGross = new System.Windows.Forms.Label();
            this.txtPeriod = new System.Windows.Forms.TextBox();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.cboEmployee = new System.Windows.Forms.ComboBox();
            this.lblEmp = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridPayroll)).BeginInit();
            this.grpPayroll.SuspendLayout();
            this.SuspendLayout();

            this.lblHeader.AutoSize = true;
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblHeader.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblHeader.Text = "Payroll Management";

            this.gridPayroll.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridPayroll.MultiSelect = false;
            this.gridPayroll.Name = "gridPayroll";
            this.gridPayroll.ReadOnly = true;
            this.gridPayroll.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridPayroll.Size = new System.Drawing.Size(968, 280);

            this.grpPayroll.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.grpPayroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPayroll.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.grpPayroll.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.grpPayroll.Text = "Run Payroll Entry";
            this.grpPayroll.Controls.Add(this.lblStatus);
            this.grpPayroll.Controls.Add(this.btnMarkPaid);
            this.grpPayroll.Controls.Add(this.btnCreate);
            this.grpPayroll.Controls.Add(this.txtDeductions);
            this.grpPayroll.Controls.Add(this.lblDed);
            this.grpPayroll.Controls.Add(this.txtGross);
            this.grpPayroll.Controls.Add(this.lblGross);
            this.grpPayroll.Controls.Add(this.txtPeriod);
            this.grpPayroll.Controls.Add(this.lblPeriod);
            this.grpPayroll.Controls.Add(this.cboEmployee);
            this.grpPayroll.Controls.Add(this.lblEmp);

            this.lblEmp.AutoSize = true;
            this.lblEmp.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEmp.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblEmp.Location = new System.Drawing.Point(20, 34);
            this.lblEmp.Text = "Employee";

            this.cboEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEmployee.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboEmployee.Location = new System.Drawing.Point(20, 54);
            this.cboEmployee.Size = new System.Drawing.Size(260, 25);
            this.cboEmployee.SelectedIndexChanged += new System.EventHandler(this.cboEmployee_SelectedIndexChanged);

            this.lblPeriod.AutoSize = true;
            this.lblPeriod.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPeriod.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblPeriod.Location = new System.Drawing.Point(300, 34);
            this.lblPeriod.Text = "Pay Period";

            this.txtPeriod.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPeriod.Location = new System.Drawing.Point(300, 54);
            this.txtPeriod.Size = new System.Drawing.Size(200, 25);

            this.lblGross.AutoSize = true;
            this.lblGross.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGross.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblGross.Location = new System.Drawing.Point(20, 94);
            this.lblGross.Text = "Gross Pay (₱)";

            this.txtGross.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtGross.Location = new System.Drawing.Point(20, 114);
            this.txtGross.Size = new System.Drawing.Size(160, 25);

            this.lblDed.AutoSize = true;
            this.lblDed.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDed.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblDed.Location = new System.Drawing.Point(200, 94);
            this.lblDed.Text = "Deductions (₱)";

            this.txtDeductions.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDeductions.Location = new System.Drawing.Point(200, 114);
            this.txtDeductions.Size = new System.Drawing.Size(160, 25);
            this.txtDeductions.Text = "0";

            this.btnCreate.Location = new System.Drawing.Point(20, 160);
            this.btnCreate.Size = new System.Drawing.Size(170, 38);
            this.btnCreate.Text = "Create Payroll";
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);

            this.btnMarkPaid.Location = new System.Drawing.Point(204, 160);
            this.btnMarkPaid.Size = new System.Drawing.Size(190, 38);
            this.btnMarkPaid.Text = "Mark Selected Paid";
            this.btnMarkPaid.Click += new System.EventHandler(this.btnMarkPaid_Click);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblStatus.Location = new System.Drawing.Point(20, 212);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.grpPayroll);
            this.Controls.Add(this.gridPayroll);
            this.Controls.Add(this.lblHeader);
            this.Name = "frmPayroll";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Payroll";
            this.Load += new System.EventHandler(this.frmPayroll_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridPayroll)).EndInit();
            this.grpPayroll.ResumeLayout(false);
            this.grpPayroll.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}