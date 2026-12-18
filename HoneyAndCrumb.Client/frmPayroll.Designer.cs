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
        private System.Windows.Forms.Label lblSchedule;
        private System.Windows.Forms.ComboBox cboSchedule;
        private System.Windows.Forms.Label lblPeriod;
        private System.Windows.Forms.TextBox txtPeriod;
        private System.Windows.Forms.Label lblBasic;
        private System.Windows.Forms.TextBox txtBasic;
        private System.Windows.Forms.Label lblOt;
        private System.Windows.Forms.TextBox txtOt;
        private System.Windows.Forms.Label lblTaxAllow;
        private System.Windows.Forms.TextBox txtTaxAllow;
        private System.Windows.Forms.Label lblNonTaxAllow;
        private System.Windows.Forms.TextBox txtNonTaxAllow;
        private System.Windows.Forms.Label lblAbsences;
        private System.Windows.Forms.TextBox txtAbsences;
        private System.Windows.Forms.Label lblOtherDed;
        private System.Windows.Forms.TextBox txtOtherDed;
        private System.Windows.Forms.Panel pnlBreakdownBox;
        private System.Windows.Forms.Label lblBreakdownText;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnMarkPaid;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnViewPayslip;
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
            this.btnViewPayslip = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnMarkPaid = new System.Windows.Forms.Button();
            this.btnCreate = new System.Windows.Forms.Button();
            this.pnlBreakdownBox = new System.Windows.Forms.Panel();
            this.lblBreakdownText = new System.Windows.Forms.Label();
            this.txtOtherDed = new System.Windows.Forms.TextBox();
            this.lblOtherDed = new System.Windows.Forms.Label();
            this.txtAbsences = new System.Windows.Forms.TextBox();
            this.lblAbsences = new System.Windows.Forms.Label();
            this.txtNonTaxAllow = new System.Windows.Forms.TextBox();
            this.lblNonTaxAllow = new System.Windows.Forms.Label();
            this.txtTaxAllow = new System.Windows.Forms.TextBox();
            this.lblTaxAllow = new System.Windows.Forms.Label();
            this.txtOt = new System.Windows.Forms.TextBox();
            this.lblOt = new System.Windows.Forms.Label();
            this.txtBasic = new System.Windows.Forms.TextBox();
            this.lblBasic = new System.Windows.Forms.Label();
            this.txtPeriod = new System.Windows.Forms.TextBox();
            this.lblPeriod = new System.Windows.Forms.Label();
            this.cboSchedule = new System.Windows.Forms.ComboBox();
            this.lblSchedule = new System.Windows.Forms.Label();
            this.cboEmployee = new System.Windows.Forms.ComboBox();
            this.lblEmp = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridPayroll)).BeginInit();
            this.grpPayroll.SuspendLayout();
            this.pnlBreakdownBox.SuspendLayout();
            this.SuspendLayout();

            this.lblHeader.AutoSize = false;
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblHeader.Size = new System.Drawing.Size(968, 38);
            this.lblHeader.Text = "Philippine Payroll Management (2026 Rates & BIR TRAIN)";

            this.gridPayroll.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridPayroll.MultiSelect = false;
            this.gridPayroll.ReadOnly = true;
            this.gridPayroll.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridPayroll.Size = new System.Drawing.Size(968, 215);

            this.grpPayroll.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.grpPayroll.Controls.Add(this.lblStatus);
            this.grpPayroll.Controls.Add(this.btnViewPayslip);
            this.grpPayroll.Controls.Add(this.btnEdit);
            this.grpPayroll.Controls.Add(this.btnMarkPaid);
            this.grpPayroll.Controls.Add(this.btnCreate);
            this.grpPayroll.Controls.Add(this.pnlBreakdownBox);
            this.grpPayroll.Controls.Add(this.txtOtherDed);
            this.grpPayroll.Controls.Add(this.lblOtherDed);
            this.grpPayroll.Controls.Add(this.txtAbsences);
            this.grpPayroll.Controls.Add(this.lblAbsences);
            this.grpPayroll.Controls.Add(this.txtNonTaxAllow);
            this.grpPayroll.Controls.Add(this.lblNonTaxAllow);
            this.grpPayroll.Controls.Add(this.txtTaxAllow);
            this.grpPayroll.Controls.Add(this.lblTaxAllow);
            this.grpPayroll.Controls.Add(this.txtOt);
            this.grpPayroll.Controls.Add(this.lblOt);
            this.grpPayroll.Controls.Add(this.txtBasic);
            this.grpPayroll.Controls.Add(this.lblBasic);
            this.grpPayroll.Controls.Add(this.txtPeriod);
            this.grpPayroll.Controls.Add(this.lblPeriod);
            this.grpPayroll.Controls.Add(this.cboSchedule);
            this.grpPayroll.Controls.Add(this.lblSchedule);
            this.grpPayroll.Controls.Add(this.cboEmployee);
            this.grpPayroll.Controls.Add(this.lblEmp);
            this.grpPayroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPayroll.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpPayroll.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.grpPayroll.Text = "Run Payroll & Live PH Deduction Breakdown";

            // Row 1
            this.lblEmp.AutoSize = true;
            this.lblEmp.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEmp.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblEmp.Location = new System.Drawing.Point(16, 26);
            this.lblEmp.Text = "Employee";

            this.cboEmployee.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboEmployee.Location = new System.Drawing.Point(16, 44);
            this.cboEmployee.Size = new System.Drawing.Size(210, 24);
            this.cboEmployee.SelectedIndexChanged += new System.EventHandler(this.cboEmployee_SelectedIndexChanged);

            this.lblSchedule.AutoSize = true;
            this.lblSchedule.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSchedule.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblSchedule.Location = new System.Drawing.Point(238, 26);
            this.lblSchedule.Text = "Cutoff Schedule";

            this.cboSchedule.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSchedule.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboSchedule.Items.AddRange(new object[] { "Semi-Monthly", "Monthly" });
            this.cboSchedule.Location = new System.Drawing.Point(238, 44);
            this.cboSchedule.Size = new System.Drawing.Size(140, 24);
            this.cboSchedule.SelectedIndexChanged += new System.EventHandler(this.OnInputChanged);

            this.lblPeriod.AutoSize = true;
            this.lblPeriod.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPeriod.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblPeriod.Location = new System.Drawing.Point(390, 26);
            this.lblPeriod.Text = "Pay Period";

            this.txtPeriod.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPeriod.Location = new System.Drawing.Point(390, 44);
            this.txtPeriod.Size = new System.Drawing.Size(155, 24);

            // Row 2
            this.lblBasic.AutoSize = true;
            this.lblBasic.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBasic.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblBasic.Location = new System.Drawing.Point(16, 78);
            this.lblBasic.Text = "Basic Pay (Cutoff ₱)";

            this.txtBasic.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtBasic.Location = new System.Drawing.Point(16, 96);
            this.txtBasic.Size = new System.Drawing.Size(120, 24);
            this.txtBasic.Text = "0.00";
            this.txtBasic.TextChanged += new System.EventHandler(this.OnInputChanged);

            this.lblOt.AutoSize = true;
            this.lblOt.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblOt.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblOt.Location = new System.Drawing.Point(148, 78);
            this.lblOt.Text = "OT / Night / Holiday";

            this.txtOt.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtOt.Location = new System.Drawing.Point(148, 96);
            this.txtOt.Size = new System.Drawing.Size(125, 24);
            this.txtOt.Text = "0.00";
            this.txtOt.TextChanged += new System.EventHandler(this.OnInputChanged);

            this.lblTaxAllow.AutoSize = true;
            this.lblTaxAllow.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTaxAllow.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblTaxAllow.Location = new System.Drawing.Point(285, 78);
            this.lblTaxAllow.Text = "Taxable Allow.";

            this.txtTaxAllow.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtTaxAllow.Location = new System.Drawing.Point(285, 96);
            this.txtTaxAllow.Size = new System.Drawing.Size(125, 24);
            this.txtTaxAllow.Text = "0.00";
            this.txtTaxAllow.TextChanged += new System.EventHandler(this.OnInputChanged);

            this.lblNonTaxAllow.AutoSize = true;
            this.lblNonTaxAllow.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblNonTaxAllow.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblNonTaxAllow.Location = new System.Drawing.Point(422, 78);
            this.lblNonTaxAllow.Text = "De Minimis (Non-Tax)";

            this.txtNonTaxAllow.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtNonTaxAllow.Location = new System.Drawing.Point(422, 96);
            this.txtNonTaxAllow.Size = new System.Drawing.Size(123, 24);
            this.txtNonTaxAllow.Text = "0.00";
            this.txtNonTaxAllow.TextChanged += new System.EventHandler(this.OnInputChanged);

            // Row 3
            this.lblAbsences.AutoSize = true;
            this.lblAbsences.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAbsences.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblAbsences.Location = new System.Drawing.Point(16, 130);
            this.lblAbsences.Text = "Unpaid Absences / Late";

            this.txtAbsences.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtAbsences.Location = new System.Drawing.Point(16, 148);
            this.txtAbsences.Size = new System.Drawing.Size(160, 24);
            this.txtAbsences.Text = "0.00";
            this.txtAbsences.TextChanged += new System.EventHandler(this.OnInputChanged);

            this.lblOtherDed.AutoSize = true;
            this.lblOtherDed.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblOtherDed.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblOtherDed.Location = new System.Drawing.Point(190, 130);
            this.lblOtherDed.Text = "Loans / Cash Advances";

            this.txtOtherDed.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtOtherDed.Location = new System.Drawing.Point(190, 148);
            this.txtOtherDed.Size = new System.Drawing.Size(165, 24);
            this.txtOtherDed.Text = "0.00";
            this.txtOtherDed.TextChanged += new System.EventHandler(this.OnInputChanged);

            // Right Live Breakdown Card
            this.pnlBreakdownBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlBreakdownBox.BackColor = System.Drawing.Color.FromArgb(255, 247, 238);
            this.pnlBreakdownBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBreakdownBox.Controls.Add(this.lblBreakdownText);
            this.pnlBreakdownBox.Location = new System.Drawing.Point(562, 26);
            this.pnlBreakdownBox.Size = new System.Drawing.Size(390, 210);

            this.lblBreakdownText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBreakdownText.Font = new System.Drawing.Font("Consolas", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBreakdownText.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblBreakdownText.Padding = new System.Windows.Forms.Padding(10);
            this.lblBreakdownText.Text = "Select an employee to preview 2026 PH calculations.";

            // Action Buttons
            this.btnCreate.Location = new System.Drawing.Point(16, 186);
            this.btnCreate.Size = new System.Drawing.Size(145, 36);
            this.btnCreate.Text = "Create Payroll";
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);

            this.btnMarkPaid.Location = new System.Drawing.Point(170, 186);
            this.btnMarkPaid.Size = new System.Drawing.Size(130, 36);
            this.btnMarkPaid.Text = "Mark Paid";
            this.btnMarkPaid.Click += new System.EventHandler(this.btnMarkPaid_Click);

            this.btnEdit.Location = new System.Drawing.Point(309, 186);
            this.btnEdit.Size = new System.Drawing.Size(115, 36);
            this.btnEdit.Text = "Edit Selected";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            this.btnViewPayslip.Location = new System.Drawing.Point(433, 186);
            this.btnViewPayslip.Size = new System.Drawing.Size(120, 36);
            this.btnViewPayslip.Text = "View Payslip";
            this.btnViewPayslip.Click += new System.EventHandler(this.btnViewPayslip_Click);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblStatus.Location = new System.Drawing.Point(16, 232);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.ClientSize = new System.Drawing.Size(1000, 620);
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
            this.pnlBreakdownBox.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}