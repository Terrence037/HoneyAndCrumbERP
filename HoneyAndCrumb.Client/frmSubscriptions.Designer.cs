namespace HoneyAndCrumb.Client
{
    partial class frmSubscriptions
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblCompany;
        private System.Windows.Forms.ComboBox cboCompany;
        private System.Windows.Forms.Label lblPlan;
        private System.Windows.Forms.ComboBox cboPlan;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.Label lblModules;
        private System.Windows.Forms.CheckedListBox chkModules;
        private System.Windows.Forms.Button btnSavePlan;
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnSavePlan = new System.Windows.Forms.Button();
            this.chkModules = new System.Windows.Forms.CheckedListBox();
            this.lblModules = new System.Windows.Forms.Label();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.cboPlan = new System.Windows.Forms.ComboBox();
            this.lblPlan = new System.Windows.Forms.Label();
            this.cboCompany = new System.Windows.Forms.ComboBox();
            this.lblCompany = new System.Windows.Forms.Label();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();

            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblHeader.Location = new System.Drawing.Point(20, 16);
            this.lblHeader.Text = "Manage Subscriptions — Plans && Module Access";

            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblSub.Location = new System.Drawing.Point(22, 50);
            this.lblSub.Text = "Assign a client's plan and preview which modules unlock under Micro, Small, or Medium.";

            this.pnlCard.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard.Controls.Add(this.lblStatus);
            this.pnlCard.Controls.Add(this.btnSavePlan);
            this.pnlCard.Controls.Add(this.chkModules);
            this.pnlCard.Controls.Add(this.lblModules);
            this.pnlCard.Controls.Add(this.chkActive);
            this.pnlCard.Controls.Add(this.cboPlan);
            this.pnlCard.Controls.Add(this.lblPlan);
            this.pnlCard.Controls.Add(this.cboCompany);
            this.pnlCard.Controls.Add(this.lblCompany);
            this.pnlCard.Location = new System.Drawing.Point(24, 86);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(680, 460);
            this.pnlCard.TabIndex = 0;

            this.lblCompany.AutoSize = true;
            this.lblCompany.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCompany.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblCompany.Location = new System.Drawing.Point(24, 24);
            this.lblCompany.Text = "Client Company";

            this.cboCompany.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCompany.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboCompany.Location = new System.Drawing.Point(24, 46);
            this.cboCompany.Name = "cboCompany";
            this.cboCompany.Size = new System.Drawing.Size(320, 25);
            this.cboCompany.TabIndex = 1;
            this.cboCompany.SelectedIndexChanged += new System.EventHandler(this.cboCompany_SelectedIndexChanged);

            this.lblPlan.AutoSize = true;
            this.lblPlan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPlan.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblPlan.Location = new System.Drawing.Point(366, 24);
            this.lblPlan.Text = "Plan Tier";

            this.cboPlan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPlan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboPlan.Items.AddRange(new object[] { "Micro", "Small", "Medium" });
            this.cboPlan.Location = new System.Drawing.Point(366, 46);
            this.cboPlan.Name = "cboPlan";
            this.cboPlan.Size = new System.Drawing.Size(160, 25);
            this.cboPlan.TabIndex = 2;
            this.cboPlan.SelectedIndexChanged += new System.EventHandler(this.cboPlan_SelectedIndexChanged);

            this.chkActive.AutoSize = true;
            this.chkActive.Checked = true;
            this.chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActive.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.chkActive.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.chkActive.Location = new System.Drawing.Point(548, 48);
            this.chkActive.Name = "chkActive";
            this.chkActive.Text = "Active";
            this.chkActive.TabIndex = 3;

            this.lblModules.AutoSize = true;
            this.lblModules.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblModules.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblModules.Location = new System.Drawing.Point(24, 92);
            this.lblModules.Text = "Modules Included in Selected Plan";

            this.chkModules.BackColor = System.Drawing.Color.FromArgb(255, 247, 238);
            this.chkModules.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.chkModules.Enabled = false;
            this.chkModules.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkModules.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.chkModules.Location = new System.Drawing.Point(24, 116);
            this.chkModules.MultiColumn = true;
            this.chkModules.ColumnWidth = 210;
            this.chkModules.Name = "chkModules";
            this.chkModules.Size = new System.Drawing.Size(628, 240);
            this.chkModules.TabIndex = 4;

            this.btnSavePlan.Location = new System.Drawing.Point(24, 376);
            this.btnSavePlan.Name = "btnSavePlan";
            this.btnSavePlan.Size = new System.Drawing.Size(210, 40);
            this.btnSavePlan.TabIndex = 5;
            this.btnSavePlan.Text = "Update Client Subscription";
            this.btnSavePlan.Click += new System.EventHandler(this.btnSavePlan_Click);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblStatus.Location = new System.Drawing.Point(24, 426);
            this.lblStatus.Name = "lblStatus";

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.ClientSize = new System.Drawing.Size(960, 600);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.lblHeader);
            this.Name = "frmSubscriptions";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Manage Subscriptions";
            this.Load += new System.EventHandler(this.frmSubscriptions_Load);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}