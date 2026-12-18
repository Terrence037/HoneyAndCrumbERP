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
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(21)))), ((int)(((byte)(12)))));
            this.lblHeader.Location = new System.Drawing.Point(21, 20);
            this.lblHeader.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Padding = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.lblHeader.Size = new System.Drawing.Size(285, 49);
            this.lblHeader.TabIndex = 2;
            this.lblHeader.Text = "Payroll Management";
            // 
            // gridPayroll
            // 
            this.gridPayroll.ColumnHeadersHeight = 29;
            this.gridPayroll.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridPayroll.Location = new System.Drawing.Point(21, 69);
            this.gridPayroll.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gridPayroll.MultiSelect = false;
            this.gridPayroll.Name = "gridPayroll";
            this.gridPayroll.ReadOnly = true;
            this.gridPayroll.RowHeadersWidth = 51;
            this.gridPayroll.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridPayroll.Size = new System.Drawing.Size(1291, 345);
            this.gridPayroll.TabIndex = 1;
            // 
            // grpPayroll
            // 
            this.grpPayroll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(247)))));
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
            this.grpPayroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPayroll.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.grpPayroll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(21)))), ((int)(((byte)(12)))));
            this.grpPayroll.Location = new System.Drawing.Point(21, 414);
            this.grpPayroll.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpPayroll.Name = "grpPayroll";
            this.grpPayroll.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpPayroll.Size = new System.Drawing.Size(1291, 304);
            this.grpPayroll.TabIndex = 0;
            this.grpPayroll.TabStop = false;
            this.grpPayroll.Text = "Run Payroll Entry";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(85)))), ((int)(((byte)(48)))));
            this.lblStatus.Location = new System.Drawing.Point(27, 261);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(0, 21);
            this.lblStatus.TabIndex = 0;
            // 
            // btnMarkPaid
            // 
            this.btnMarkPaid.Location = new System.Drawing.Point(272, 197);
            this.btnMarkPaid.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnMarkPaid.Name = "btnMarkPaid";
            this.btnMarkPaid.Size = new System.Drawing.Size(253, 47);
            this.btnMarkPaid.TabIndex = 1;
            this.btnMarkPaid.Text = "Mark Selected Paid";
            this.btnMarkPaid.Click += new System.EventHandler(this.btnMarkPaid_Click);
            // 
            // btnCreate
            // 
            this.btnCreate.Location = new System.Drawing.Point(27, 197);
            this.btnCreate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(227, 47);
            this.btnCreate.TabIndex = 2;
            this.btnCreate.Text = "Create Payroll";
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // txtDeductions
            // 
            this.txtDeductions.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDeductions.Location = new System.Drawing.Point(267, 140);
            this.txtDeductions.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtDeductions.Name = "txtDeductions";
            this.txtDeductions.Size = new System.Drawing.Size(212, 30);
            this.txtDeductions.TabIndex = 3;
            this.txtDeductions.Text = "0";
            // 
            // lblDed
            // 
            this.lblDed.AutoSize = true;
            this.lblDed.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(85)))), ((int)(((byte)(48)))));
            this.lblDed.Location = new System.Drawing.Point(267, 116);
            this.lblDed.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDed.Name = "lblDed";
            this.lblDed.Size = new System.Drawing.Size(123, 21);
            this.lblDed.TabIndex = 4;
            this.lblDed.Text = "Deductions (₱)";
            // 
            // txtGross
            // 
            this.txtGross.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtGross.Location = new System.Drawing.Point(27, 140);
            this.txtGross.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtGross.Name = "txtGross";
            this.txtGross.Size = new System.Drawing.Size(212, 30);
            this.txtGross.TabIndex = 5;
            // 
            // lblGross
            // 
            this.lblGross.AutoSize = true;
            this.lblGross.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGross.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(85)))), ((int)(((byte)(48)))));
            this.lblGross.Location = new System.Drawing.Point(27, 116);
            this.lblGross.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGross.Name = "lblGross";
            this.lblGross.Size = new System.Drawing.Size(109, 21);
            this.lblGross.TabIndex = 6;
            this.lblGross.Text = "Gross Pay (₱)";
            // 
            // txtPeriod
            // 
            this.txtPeriod.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPeriod.Location = new System.Drawing.Point(400, 66);
            this.txtPeriod.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtPeriod.Name = "txtPeriod";
            this.txtPeriod.Size = new System.Drawing.Size(265, 30);
            this.txtPeriod.TabIndex = 7;
            // 
            // lblPeriod
            // 
            this.lblPeriod.AutoSize = true;
            this.lblPeriod.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPeriod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(85)))), ((int)(((byte)(48)))));
            this.lblPeriod.Location = new System.Drawing.Point(400, 42);
            this.lblPeriod.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPeriod.Name = "lblPeriod";
            this.lblPeriod.Size = new System.Drawing.Size(92, 21);
            this.lblPeriod.TabIndex = 8;
            this.lblPeriod.Text = "Pay Period";
            // 
            // cboEmployee
            // 
            this.cboEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEmployee.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboEmployee.Location = new System.Drawing.Point(27, 66);
            this.cboEmployee.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cboEmployee.Name = "cboEmployee";
            this.cboEmployee.Size = new System.Drawing.Size(345, 31);
            this.cboEmployee.TabIndex = 9;
            this.cboEmployee.SelectedIndexChanged += new System.EventHandler(this.cboEmployee_SelectedIndexChanged);
            // 
            // lblEmp
            // 
            this.lblEmp.AutoSize = true;
            this.lblEmp.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEmp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(85)))), ((int)(((byte)(48)))));
            this.lblEmp.Location = new System.Drawing.Point(27, 42);
            this.lblEmp.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmp.Name = "lblEmp";
            this.lblEmp.Size = new System.Drawing.Size(86, 21);
            this.lblEmp.TabIndex = 10;
            this.lblEmp.Text = "Employee";
            // 
            // frmPayroll
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(243)))), ((int)(((byte)(228)))));
            this.ClientSize = new System.Drawing.Size(1333, 738);
            this.Controls.Add(this.grpPayroll);
            this.Controls.Add(this.gridPayroll);
            this.Controls.Add(this.lblHeader);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmPayroll";
            this.Padding = new System.Windows.Forms.Padding(21, 20, 21, 20);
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