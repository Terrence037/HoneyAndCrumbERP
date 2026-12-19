namespace HoneyAndCrumb.Client
{
    partial class frmClients
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.CheckBox chkShowArchived;
        private System.Windows.Forms.DataGridView gridClients;
        private System.Windows.Forms.GroupBox grpClient;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblPlan;
        private System.Windows.Forms.ComboBox cboPlan;
        private System.Windows.Forms.Label lblServer;
        private System.Windows.Forms.TextBox txtServer;
        private System.Windows.Forms.Label lblDbName;
        private System.Windows.Forms.TextBox txtDbName;
        private System.Windows.Forms.Label lblCredKey;
        private System.Windows.Forms.TextBox txtCredKey;
        private System.Windows.Forms.Button btnCreateClient;
        private System.Windows.Forms.Button btnLinkDb;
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
            this.gridClients = new System.Windows.Forms.DataGridView();
            this.grpClient = new System.Windows.Forms.GroupBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnRestore = new System.Windows.Forms.Button();
            this.btnArchive = new System.Windows.Forms.Button();
            this.btnLinkDb = new System.Windows.Forms.Button();
            this.btnCreateClient = new System.Windows.Forms.Button();
            this.txtCredKey = new System.Windows.Forms.TextBox();
            this.lblCredKey = new System.Windows.Forms.Label();
            this.txtDbName = new System.Windows.Forms.TextBox();
            this.lblDbName = new System.Windows.Forms.Label();
            this.txtServer = new System.Windows.Forms.TextBox();
            this.lblServer = new System.Windows.Forms.Label();
            this.cboPlan = new System.Windows.Forms.ComboBox();
            this.lblPlan = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lblCode = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridClients)).BeginInit();
            this.grpClient.SuspendLayout();
            this.SuspendLayout();

            this.lblHeader.AutoSize = false;
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblHeader.Size = new System.Drawing.Size(968, 40);
            this.lblHeader.Text = "Manage Clients && Link DBs";

            this.chkShowArchived.AutoSize = true;
            this.chkShowArchived.Dock = System.Windows.Forms.DockStyle.Top;
            this.chkShowArchived.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.chkShowArchived.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.chkShowArchived.Padding = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.chkShowArchived.Text = "Show archived clients";
            this.chkShowArchived.CheckedChanged += new System.EventHandler(this.chkShowArchived_CheckedChanged);

            this.gridClients.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridClients.MultiSelect = false;
            this.gridClients.ReadOnly = true;
            this.gridClients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridClients.Size = new System.Drawing.Size(968, 230);

            this.grpClient.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.grpClient.Controls.Add(this.lblStatus);
            this.grpClient.Controls.Add(this.btnRestore);
            this.grpClient.Controls.Add(this.btnArchive);
            this.grpClient.Controls.Add(this.btnLinkDb);
            this.grpClient.Controls.Add(this.btnCreateClient);
            this.grpClient.Controls.Add(this.txtCredKey);
            this.grpClient.Controls.Add(this.lblCredKey);
            this.grpClient.Controls.Add(this.txtDbName);
            this.grpClient.Controls.Add(this.lblDbName);
            this.grpClient.Controls.Add(this.txtServer);
            this.grpClient.Controls.Add(this.lblServer);
            this.grpClient.Controls.Add(this.cboPlan);
            this.grpClient.Controls.Add(this.lblPlan);
            this.grpClient.Controls.Add(this.txtName);
            this.grpClient.Controls.Add(this.lblName);
            this.grpClient.Controls.Add(this.txtCode);
            this.grpClient.Controls.Add(this.lblCode);
            this.grpClient.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpClient.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.grpClient.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.grpClient.Text = "Register Tenant & Link Cloud Database";

            this.lblCode.AutoSize = true;
            this.lblCode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCode.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblCode.Location = new System.Drawing.Point(20, 34);
            this.lblCode.Text = "Code (blank = Auto)";

            this.txtCode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCode.Location = new System.Drawing.Point(20, 54);
            this.txtCode.Size = new System.Drawing.Size(160, 25);

            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblName.Location = new System.Drawing.Point(200, 34);
            this.lblName.Text = "Company Name";

            this.txtName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtName.Location = new System.Drawing.Point(200, 54);
            this.txtName.Size = new System.Drawing.Size(300, 25);

            this.lblPlan.AutoSize = true;
            this.lblPlan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPlan.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblPlan.Location = new System.Drawing.Point(520, 34);
            this.lblPlan.Text = "Subscription Plan";

            this.cboPlan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPlan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboPlan.Items.AddRange(new object[] { "Micro", "Small", "Medium" });
            this.cboPlan.Location = new System.Drawing.Point(520, 54);
            this.cboPlan.Size = new System.Drawing.Size(160, 25);

            this.lblServer.AutoSize = true;
            this.lblServer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblServer.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblServer.Location = new System.Drawing.Point(20, 96);
            this.lblServer.Text = "Database Server Name";

            this.txtServer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtServer.Location = new System.Drawing.Point(20, 116);
            this.txtServer.Size = new System.Drawing.Size(300, 25);

            this.lblDbName.AutoSize = true;
            this.lblDbName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDbName.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblDbName.Location = new System.Drawing.Point(340, 96);
            this.lblDbName.Text = "Database Name";

            this.txtDbName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDbName.Location = new System.Drawing.Point(340, 116);
            this.txtDbName.Size = new System.Drawing.Size(160, 25);

            this.lblCredKey.AutoSize = true;
            this.lblCredKey.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCredKey.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblCredKey.Location = new System.Drawing.Point(520, 96);
            this.lblCredKey.Text = "Credential Key";

            this.txtCredKey.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCredKey.Location = new System.Drawing.Point(520, 116);
            this.txtCredKey.Size = new System.Drawing.Size(160, 25);

            this.btnCreateClient.Location = new System.Drawing.Point(20, 164);
            this.btnCreateClient.Size = new System.Drawing.Size(160, 38);
            this.btnCreateClient.Text = "Register Client";
            this.btnCreateClient.Click += new System.EventHandler(this.btnCreateClient_Click);

            this.btnLinkDb.Location = new System.Drawing.Point(192, 164);
            this.btnLinkDb.Size = new System.Drawing.Size(210, 38);
            this.btnLinkDb.Text = "Link DB to Selected Client";
            this.btnLinkDb.Click += new System.EventHandler(this.btnLinkDb_Click);

            this.btnArchive.Location = new System.Drawing.Point(414, 164);
            this.btnArchive.Size = new System.Drawing.Size(110, 38);
            this.btnArchive.Text = "Archive";
            this.btnArchive.Click += new System.EventHandler(this.btnArchive_Click);

            this.btnRestore.Location = new System.Drawing.Point(536, 164);
            this.btnRestore.Size = new System.Drawing.Size(110, 38);
            this.btnRestore.Text = "Restore";
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblStatus.Location = new System.Drawing.Point(20, 218);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.grpClient);
            this.Controls.Add(this.gridClients);
            this.Controls.Add(this.chkShowArchived);
            this.Controls.Add(this.lblHeader);
            this.Name = "frmClients";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Manage Clients & Link DBs";
            this.Load += new System.EventHandler(this.frmClients_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridClients)).EndInit();
            this.grpClient.ResumeLayout(false);
            this.grpClient.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}