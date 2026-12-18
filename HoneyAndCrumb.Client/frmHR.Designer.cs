namespace HoneyAndCrumb.Client
{
    partial class frmHR
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.CheckBox chkShowArchived;
        private System.Windows.Forms.DataGridView gridEmployees;
        private System.Windows.Forms.GroupBox grpDetails;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblPosition;
        private System.Windows.Forms.TextBox txtPosition;
        private System.Windows.Forms.Label lblSalary;
        private System.Windows.Forms.TextBox txtSalary;
        private System.Windows.Forms.Label lblBranch;
        private System.Windows.Forms.ComboBox cboBranch;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnArchive;
        private System.Windows.Forms.Button btnRestore;
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeader = new System.Windows.Forms.Label();
            this.chkShowArchived = new System.Windows.Forms.CheckBox();
            this.gridEmployees = new System.Windows.Forms.DataGridView();
            this.grpDetails = new System.Windows.Forms.GroupBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnRestore = new System.Windows.Forms.Button();
            this.btnArchive = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.cboBranch = new System.Windows.Forms.ComboBox();
            this.lblBranch = new System.Windows.Forms.Label();
            this.txtSalary = new System.Windows.Forms.TextBox();
            this.lblSalary = new System.Windows.Forms.Label();
            this.txtPosition = new System.Windows.Forms.TextBox();
            this.lblPosition = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lblCode = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridEmployees)).BeginInit();
            this.grpDetails.SuspendLayout();
            this.SuspendLayout();

            this.lblHeader.AutoSize = false;
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblHeader.Size = new System.Drawing.Size(968, 40);
            this.lblHeader.Text = "Human Resources — Employees";

            this.chkShowArchived.AutoSize = true;
            this.chkShowArchived.Dock = System.Windows.Forms.DockStyle.Top;
            this.chkShowArchived.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.chkShowArchived.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.chkShowArchived.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.chkShowArchived.Text = "Show archived employees";
            this.chkShowArchived.CheckedChanged += new System.EventHandler(this.chkShowArchived_CheckedChanged);

            this.gridEmployees.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridEmployees.MultiSelect = false;
            this.gridEmployees.ReadOnly = true;
            this.gridEmployees.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridEmployees.Size = new System.Drawing.Size(968, 250);

            this.grpDetails.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.grpDetails.Controls.Add(this.lblStatus);
            this.grpDetails.Controls.Add(this.btnRestore);
            this.grpDetails.Controls.Add(this.btnArchive);
            this.grpDetails.Controls.Add(this.btnSave);
            this.grpDetails.Controls.Add(this.cboBranch);
            this.grpDetails.Controls.Add(this.lblBranch);
            this.grpDetails.Controls.Add(this.txtSalary);
            this.grpDetails.Controls.Add(this.lblSalary);
            this.grpDetails.Controls.Add(this.txtPosition);
            this.grpDetails.Controls.Add(this.lblPosition);
            this.grpDetails.Controls.Add(this.txtName);
            this.grpDetails.Controls.Add(this.lblName);
            this.grpDetails.Controls.Add(this.txtCode);
            this.grpDetails.Controls.Add(this.lblCode);
            this.grpDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDetails.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.grpDetails.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.grpDetails.Text = "Employee Record";

            this.lblCode.AutoSize = true;
            this.lblCode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCode.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblCode.Location = new System.Drawing.Point(20, 34);
            this.lblCode.Text = "Employee Code (Auto)";

            this.txtCode.BackColor = System.Drawing.Color.FromArgb(255, 247, 238);
            this.txtCode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCode.Location = new System.Drawing.Point(20, 54);
            this.txtCode.ReadOnly = true;
            this.txtCode.Size = new System.Drawing.Size(160, 25);
            this.txtCode.Text = "Auto-generated";

            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblName.Location = new System.Drawing.Point(200, 34);
            this.lblName.Text = "Full Name";

            this.txtName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtName.Location = new System.Drawing.Point(200, 54);
            this.txtName.Size = new System.Drawing.Size(280, 25);

            this.lblPosition.AutoSize = true;
            this.lblPosition.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPosition.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblPosition.Location = new System.Drawing.Point(500, 34);
            this.lblPosition.Text = "Position";

            this.txtPosition.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPosition.Location = new System.Drawing.Point(500, 54);
            this.txtPosition.Size = new System.Drawing.Size(200, 25);

            this.lblSalary.AutoSize = true;
            this.lblSalary.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSalary.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblSalary.Location = new System.Drawing.Point(20, 94);
            this.lblSalary.Text = "Base Salary (₱)";

            this.txtSalary.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSalary.Location = new System.Drawing.Point(20, 114);
            this.txtSalary.Size = new System.Drawing.Size(160, 25);

            this.lblBranch.AutoSize = true;
            this.lblBranch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBranch.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblBranch.Location = new System.Drawing.Point(200, 94);
            this.lblBranch.Text = "Branch";

            this.cboBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBranch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboBranch.Location = new System.Drawing.Point(200, 114);
            this.cboBranch.Size = new System.Drawing.Size(280, 25);

            this.btnSave.Location = new System.Drawing.Point(20, 160);
            this.btnSave.Size = new System.Drawing.Size(160, 38);
            this.btnSave.Text = "Save Employee";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnArchive.Location = new System.Drawing.Point(192, 160);
            this.btnArchive.Size = new System.Drawing.Size(120, 38);
            this.btnArchive.Text = "Archive";
            this.btnArchive.Click += new System.EventHandler(this.btnArchive_Click);

            this.btnRestore.Location = new System.Drawing.Point(324, 160);
            this.btnRestore.Size = new System.Drawing.Size(120, 38);
            this.btnRestore.Text = "Restore";
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblStatus.Location = new System.Drawing.Point(20, 212);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.grpDetails);
            this.Controls.Add(this.gridEmployees);
            this.Controls.Add(this.chkShowArchived);
            this.Controls.Add(this.lblHeader);
            this.Name = "frmHR";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Human Resources";
            this.Load += new System.EventHandler(this.frmHR_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridEmployees)).EndInit();
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}