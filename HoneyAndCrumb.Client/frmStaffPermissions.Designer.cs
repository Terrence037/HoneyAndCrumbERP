namespace HoneyAndCrumb.Client
{
    partial class frmStaffPermissions
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.CheckBox chkShowArchived;
        private System.Windows.Forms.DataGridView gridUsers;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.GroupBox grpPerms;
        private System.Windows.Forms.CheckedListBox chkPermissions;
        private System.Windows.Forms.ComboBox cboEditRole;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.Button btnSavePerms;
        private System.Windows.Forms.Button btnArchive;
        private System.Windows.Forms.Button btnRestore;
        private System.Windows.Forms.GroupBox grpNewUser;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cboNewRole;
        private System.Windows.Forms.Button btnCreateUser;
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
            this.gridUsers = new System.Windows.Forms.DataGridView();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.grpPerms = new System.Windows.Forms.GroupBox();
            this.btnRestore = new System.Windows.Forms.Button();
            this.btnArchive = new System.Windows.Forms.Button();
            this.btnSavePerms = new System.Windows.Forms.Button();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.cboEditRole = new System.Windows.Forms.ComboBox();
            this.chkPermissions = new System.Windows.Forms.CheckedListBox();
            this.grpNewUser = new System.Windows.Forms.GroupBox();
            this.btnCreateUser = new System.Windows.Forms.Button();
            this.cboNewRole = new System.Windows.Forms.ComboBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridUsers)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.grpPerms.SuspendLayout();
            this.grpNewUser.SuspendLayout();
            this.SuspendLayout();

            this.lblHeader.AutoSize = false;
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(968, 40);
            this.lblHeader.Text = "Manage Staff & Permissions";

            this.chkShowArchived.AutoSize = true;
            this.chkShowArchived.Dock = System.Windows.Forms.DockStyle.Top;
            this.chkShowArchived.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.chkShowArchived.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.chkShowArchived.Name = "chkShowArchived";
            this.chkShowArchived.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.chkShowArchived.Text = "Show archived accounts";
            this.chkShowArchived.CheckedChanged += new System.EventHandler(this.chkShowArchived_CheckedChanged);

            this.gridUsers.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridUsers.MultiSelect = false;
            this.gridUsers.Name = "gridUsers";
            this.gridUsers.ReadOnly = true;
            this.gridUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridUsers.Size = new System.Drawing.Size(968, 195);
            this.gridUsers.SelectionChanged += new System.EventHandler(this.gridUsers_SelectionChanged);

            this.pnlBottom.Controls.Add(this.grpPerms);
            this.pnlBottom.Controls.Add(this.grpNewUser);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);

            this.grpNewUser.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.grpNewUser.Controls.Add(this.btnCreateUser);
            this.grpNewUser.Controls.Add(this.cboNewRole);
            this.grpNewUser.Controls.Add(this.lblRole);
            this.grpNewUser.Controls.Add(this.txtPassword);
            this.grpNewUser.Controls.Add(this.lblPass);
            this.grpNewUser.Controls.Add(this.txtFullName);
            this.grpNewUser.Controls.Add(this.lblFullName);
            this.grpNewUser.Controls.Add(this.txtUsername);
            this.grpNewUser.Controls.Add(this.lblUser);
            this.grpNewUser.Dock = System.Windows.Forms.DockStyle.Left;
            this.grpNewUser.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpNewUser.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.grpNewUser.Name = "grpNewUser";
            this.grpNewUser.Size = new System.Drawing.Size(340, 290);
            this.grpNewUser.Text = "Add Staff / Manager";

            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblUser.Location = new System.Drawing.Point(16, 28);
            this.lblUser.Text = "Username";

            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtUsername.Location = new System.Drawing.Point(16, 48);
            this.txtUsername.Size = new System.Drawing.Size(304, 24);

            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblFullName.Location = new System.Drawing.Point(16, 78);
            this.lblFullName.Text = "Full Name";

            this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtFullName.Location = new System.Drawing.Point(16, 98);
            this.txtFullName.Size = new System.Drawing.Size(304, 24);

            this.lblPass.AutoSize = true;
            this.lblPass.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPass.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblPass.Location = new System.Drawing.Point(16, 128);
            this.lblPass.Text = "Password (min 6 chars)";

            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPassword.Location = new System.Drawing.Point(16, 148);
            this.txtPassword.Size = new System.Drawing.Size(180, 24);
            this.txtPassword.UseSystemPasswordChar = true;

            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblRole.Location = new System.Drawing.Point(208, 128);
            this.lblRole.Text = "Role";

            this.cboNewRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNewRole.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboNewRole.Items.AddRange(new object[] { "Manager", "Staff" });
            this.cboNewRole.Location = new System.Drawing.Point(208, 148);
            this.cboNewRole.Size = new System.Drawing.Size(112, 24);

            this.btnCreateUser.Location = new System.Drawing.Point(16, 190);
            this.btnCreateUser.Size = new System.Drawing.Size(180, 38);
            this.btnCreateUser.Text = "Create Staff Account";
            this.btnCreateUser.Click += new System.EventHandler(this.btnCreateUser_Click);

            this.grpPerms.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.grpPerms.Controls.Add(this.btnRestore);
            this.grpPerms.Controls.Add(this.btnArchive);
            this.grpPerms.Controls.Add(this.btnSavePerms);
            this.grpPerms.Controls.Add(this.chkActive);
            this.grpPerms.Controls.Add(this.cboEditRole);
            this.grpPerms.Controls.Add(this.chkPermissions);
            this.grpPerms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPerms.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpPerms.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.grpPerms.Name = "grpPerms";
            this.grpPerms.Text = "Selected User Permissions";

            this.chkPermissions.BackColor = System.Drawing.Color.FromArgb(255, 247, 238);
            this.chkPermissions.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.chkPermissions.CheckOnClick = true;
            this.chkPermissions.ColumnWidth = 190;
            this.chkPermissions.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkPermissions.Location = new System.Drawing.Point(18, 28);
            this.chkPermissions.MultiColumn = true;
            this.chkPermissions.Size = new System.Drawing.Size(590, 175);

            this.cboEditRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEditRole.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboEditRole.Items.AddRange(new object[] { "Manager", "Staff" });
            this.cboEditRole.Location = new System.Drawing.Point(18, 218);
            this.cboEditRole.Size = new System.Drawing.Size(120, 24);

            this.chkActive.AutoSize = true;
            this.chkActive.Checked = true;
            this.chkActive.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.chkActive.Location = new System.Drawing.Point(150, 220);
            this.chkActive.Text = "Active";

            this.btnSavePerms.Location = new System.Drawing.Point(225, 212);
            this.btnSavePerms.Size = new System.Drawing.Size(160, 38);
            this.btnSavePerms.Text = "Save Permissions";
            this.btnSavePerms.Click += new System.EventHandler(this.btnSavePerms_Click);

            this.btnArchive.Location = new System.Drawing.Point(395, 212);
            this.btnArchive.Size = new System.Drawing.Size(100, 38);
            this.btnArchive.Text = "Archive";
            this.btnArchive.Click += new System.EventHandler(this.btnArchive_Click);

            this.btnRestore.Location = new System.Drawing.Point(505, 212);
            this.btnRestore.Size = new System.Drawing.Size(100, 38);
            this.btnRestore.Text = "Restore";
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblStatus.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.gridUsers);
            this.Controls.Add(this.chkShowArchived);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblStatus);
            this.Name = "frmStaffPermissions";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Staff & Permissions";
            this.Load += new System.EventHandler(this.frmStaffPermissions_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridUsers)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.grpPerms.ResumeLayout(false);
            this.grpPerms.PerformLayout();
            this.grpNewUser.ResumeLayout(false);
            this.grpNewUser.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}