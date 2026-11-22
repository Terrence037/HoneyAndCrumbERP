namespace HoneyAndCrumb.Client
{
    partial class frmClients
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeader;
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
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeader = new System.Windows.Forms.Label();
            this.gridClients = new System.Windows.Forms.DataGridView();
            this.grpClient = new System.Windows.Forms.GroupBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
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

            this.lblHeader.AutoSize = true;
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblHeader.Location = new System.Drawing.Point(16, 16);
            this.lblHeader.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblHeader.Text = "Manage Client Tenants";

            this.gridClients.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridClients.Location = new System.Drawing.Point(16, 56);
            this.gridClients.MultiSelect = false;
            this.gridClients.Name = "gridClients";
            this.gridClients.ReadOnly = true;
            this.gridClients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridClients.Size = new System.Drawing.Size(968, 250);
            this.gridClients.TabIndex = 1;

            this.grpClient.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.grpClient.Controls.Add(this.lblStatus);
            this.grpClient.Controls.Add(this.btnRefresh);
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
            this.grpClient.Location = new System.Drawing.Point(16, 306);
            this.grpClient.Name = "grpClient";
            this.grpClient.Padding = new System.Windows.Forms.Padding(16);
            this.grpClient.Size = new System.Drawing.Size(968, 278);
            this.grpClient.TabIndex = 2;
            this.grpClient.TabStop = false;
            this.grpClient.Text = "Register Tenant & Link Cloud Database";

            this.lblCode.AutoSize = true;
            this.lblCode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCode.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblCode.Location = new System.Drawing.Point(20, 34);
            this.lblCode.Text = "Company Code";

            this.txtCode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCode.Location = new System.Drawing.Point(20, 54);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(160, 25);
            this.txtCode.TabIndex = 1;

            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblName.Location = new System.Drawing.Point(200, 34);
            this.lblName.Text = "Company Name";

            this.txtName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtName.Location = new System.Drawing.Point(200, 54);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(300, 25);
            this.txtName.TabIndex = 2;

            this.lblPlan.AutoSize = true;
            this.lblPlan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPlan.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblPlan.Location = new System.Drawing.Point(520, 34);
            this.lblPlan.Text = "Subscription Plan";

            this.cboPlan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPlan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboPlan.Items.AddRange(new object[] { "Micro", "Small", "Medium" });
            this.cboPlan.Location = new System.Drawing.Point(520, 54);
            this.cboPlan.Name = "cboPlan";
            this.cboPlan.Size = new System.Drawing.Size(160, 25);
            this.cboPlan.TabIndex = 3;

            this.lblServer.AutoSize = true;
            this.lblServer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblServer.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblServer.Location = new System.Drawing.Point(20, 96);
            this.lblServer.Text = "Database Server Name";

            this.txtServer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtServer.Location = new System.Drawing.Point(20, 116);
            this.txtServer.Name = "txtServer";
            this.txtServer.Size = new System.Drawing.Size(300, 25);
            this.txtServer.TabIndex = 4;

            this.lblDbName.AutoSize = true;
            this.lblDbName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDbName.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblDbName.Location = new System.Drawing.Point(340, 96);
            this.lblDbName.Text = "Database Name";

            this.txtDbName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDbName.Location = new System.Drawing.Point(340, 116);
            this.txtDbName.Name = "txtDbName";
            this.txtDbName.Size = new System.Drawing.Size(160, 25);
            this.txtDbName.TabIndex = 5;

            this.lblCredKey.AutoSize = true;
            this.lblCredKey.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCredKey.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblCredKey.Location = new System.Drawing.Point(520, 96);
            this.lblCredKey.Text = "Credential Key";

            this.txtCredKey.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCredKey.Location = new System.Drawing.Point(520, 116);
            this.txtCredKey.Name = "txtCredKey";
            this.txtCredKey.Size = new System.Drawing.Size(160, 25);
            this.txtCredKey.TabIndex = 6;

            this.btnCreateClient.Location = new System.Drawing.Point(20, 164);
            this.btnCreateClient.Name = "btnCreateClient";
            this.btnCreateClient.Size = new System.Drawing.Size(160, 38);
            this.btnCreateClient.TabIndex = 7;
            this.btnCreateClient.Text = "Register Client";
            this.btnCreateClient.Click += new System.EventHandler(this.btnCreateClient_Click);

            this.btnLinkDb.Location = new System.Drawing.Point(192, 164);
            this.btnLinkDb.Name = "btnLinkDb";
            this.btnLinkDb.Size = new System.Drawing.Size(210, 38);
            this.btnLinkDb.TabIndex = 8;
            this.btnLinkDb.Text = "Link DB to Selected Client";
            this.btnLinkDb.Click += new System.EventHandler(this.btnLinkDb_Click);

            this.btnRefresh.Location = new System.Drawing.Point(414, 164);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 38);
            this.btnRefresh.TabIndex = 9;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblStatus.Location = new System.Drawing.Point(20, 218);
            this.lblStatus.Name = "lblStatus";

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.grpClient);
            this.Controls.Add(this.gridClients);
            this.Controls.Add(this.lblHeader);
            this.Name = "frmClients";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Manage Clients";
            this.Load += new System.EventHandler(this.frmClients_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridClients)).EndInit();
            this.grpClient.ResumeLayout(false);
            this.grpClient.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}