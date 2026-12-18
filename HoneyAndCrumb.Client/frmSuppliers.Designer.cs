namespace HoneyAndCrumb.Client
{
    partial class frmSuppliers
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.CheckBox chkShowArchived;
        private System.Windows.Forms.DataGridView gridRecords;
        private System.Windows.Forms.GroupBox grpDetails;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblContactPerson;
        private System.Windows.Forms.TextBox txtContactPerson;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Button btnAdd;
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
            this.gridRecords = new System.Windows.Forms.DataGridView();
            this.grpDetails = new System.Windows.Forms.GroupBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnRestore = new System.Windows.Forms.Button();
            this.btnArchive = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtContactPerson = new System.Windows.Forms.TextBox();
            this.lblContactPerson = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lblCode = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridRecords)).BeginInit();
            this.grpDetails.SuspendLayout();
            this.SuspendLayout();

            this.lblHeader.AutoSize = false;
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblHeader.Size = new System.Drawing.Size(968, 40);
            this.lblHeader.Text = "Supply Chain & Suppliers";

            this.chkShowArchived.AutoSize = true;
            this.chkShowArchived.Dock = System.Windows.Forms.DockStyle.Top;
            this.chkShowArchived.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.chkShowArchived.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.chkShowArchived.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.chkShowArchived.Text = "Show archived suppliers";
            this.chkShowArchived.CheckedChanged += new System.EventHandler(this.chkShowArchived_CheckedChanged);

            this.gridRecords.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridRecords.MultiSelect = false;
            this.gridRecords.ReadOnly = true;
            this.gridRecords.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridRecords.Size = new System.Drawing.Size(968, 250);

            this.grpDetails.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.grpDetails.Controls.Add(this.lblStatus);
            this.grpDetails.Controls.Add(this.btnRestore);
            this.grpDetails.Controls.Add(this.btnArchive);
            this.grpDetails.Controls.Add(this.btnSave);
            this.grpDetails.Controls.Add(this.btnAdd);
            this.grpDetails.Controls.Add(this.txtAddress);
            this.grpDetails.Controls.Add(this.lblAddress);
            this.grpDetails.Controls.Add(this.txtEmail);
            this.grpDetails.Controls.Add(this.lblEmail);
            this.grpDetails.Controls.Add(this.txtPhone);
            this.grpDetails.Controls.Add(this.lblPhone);
            this.grpDetails.Controls.Add(this.txtContactPerson);
            this.grpDetails.Controls.Add(this.lblContactPerson);
            this.grpDetails.Controls.Add(this.txtName);
            this.grpDetails.Controls.Add(this.lblName);
            this.grpDetails.Controls.Add(this.txtCode);
            this.grpDetails.Controls.Add(this.lblCode);
            this.grpDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDetails.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.grpDetails.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.grpDetails.Text = "Supplier Details";

            this.lblCode.AutoSize = true;
            this.lblCode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCode.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblCode.Location = new System.Drawing.Point(20, 32);
            this.lblCode.Text = "Supplier Code (Auto)";

            this.txtCode.BackColor = System.Drawing.Color.FromArgb(255, 247, 238);
            this.txtCode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCode.Location = new System.Drawing.Point(20, 52);
            this.txtCode.ReadOnly = true;
            this.txtCode.Size = new System.Drawing.Size(160, 25);
            this.txtCode.Text = "Auto-generated";

            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblName.Location = new System.Drawing.Point(200, 32);
            this.lblName.Text = "Supplier Name";

            this.txtName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtName.Location = new System.Drawing.Point(200, 52);
            this.txtName.Size = new System.Drawing.Size(260, 25);

            this.lblContactPerson.AutoSize = true;
            this.lblContactPerson.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblContactPerson.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblContactPerson.Location = new System.Drawing.Point(480, 32);
            this.lblContactPerson.Text = "Contact Person";

            this.txtContactPerson.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtContactPerson.Location = new System.Drawing.Point(480, 52);
            this.txtContactPerson.Size = new System.Drawing.Size(220, 25);

            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblPhone.Location = new System.Drawing.Point(20, 92);
            this.lblPhone.Text = "Contact Number";

            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPhone.Location = new System.Drawing.Point(20, 112);
            this.txtPhone.Size = new System.Drawing.Size(160, 25);

            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblEmail.Location = new System.Drawing.Point(200, 92);
            this.lblEmail.Text = "Email";

            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.Location = new System.Drawing.Point(200, 112);
            this.txtEmail.Size = new System.Drawing.Size(220, 25);

            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblAddress.Location = new System.Drawing.Point(440, 92);
            this.lblAddress.Text = "Address";

            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAddress.Location = new System.Drawing.Point(440, 112);
            this.txtAddress.Size = new System.Drawing.Size(340, 25);

            this.btnAdd.Location = new System.Drawing.Point(20, 158);
            this.btnAdd.Size = new System.Drawing.Size(100, 38);
            this.btnAdd.Text = "New";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnSave.Location = new System.Drawing.Point(132, 158);
            this.btnSave.Size = new System.Drawing.Size(150, 38);
            this.btnSave.Text = "Save Supplier";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnArchive.Location = new System.Drawing.Point(294, 158);
            this.btnArchive.Size = new System.Drawing.Size(120, 38);
            this.btnArchive.Text = "Archive";
            this.btnArchive.Click += new System.EventHandler(this.btnArchive_Click);

            this.btnRestore.Location = new System.Drawing.Point(426, 158);
            this.btnRestore.Size = new System.Drawing.Size(120, 38);
            this.btnRestore.Text = "Restore";
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblStatus.Location = new System.Drawing.Point(20, 210);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.grpDetails);
            this.Controls.Add(this.gridRecords);
            this.Controls.Add(this.chkShowArchived);
            this.Controls.Add(this.lblHeader);
            this.Name = "frmSuppliers";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Suppliers";
            this.Load += new System.EventHandler(this.frmSuppliers_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridRecords)).EndInit();
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}