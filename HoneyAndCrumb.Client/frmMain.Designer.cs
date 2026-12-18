namespace HoneyAndCrumb.Client
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlBrandBox;
        private System.Windows.Forms.Button btnToggleSidebar;
        private System.Windows.Forms.Label lblBrandName;
        private System.Windows.Forms.Label lblRoleBadge;
        private System.Windows.Forms.FlowLayoutPanel pnlNav;
        private System.Windows.Forms.Panel pnlSidebarBottom;
        private System.Windows.Forms.Button btnSync;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblUser;
        private System.Windows.Forms.ToolStripStatusLabel lblPlan;
        private System.Windows.Forms.Panel pnlContent;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlNav = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlSidebarBottom = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnSync = new System.Windows.Forms.Button();
            this.pnlBrandBox = new System.Windows.Forms.Panel();
            this.btnToggleSidebar = new System.Windows.Forms.Button();
            this.lblRoleBadge = new System.Windows.Forms.Label();
            this.lblBrandName = new System.Windows.Forms.Label();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblPlan = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            this.pnlSidebarBottom.SuspendLayout();
            this.pnlBrandBox.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();

            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.pnlSidebar.Controls.Add(this.pnlNav);
            this.pnlSidebar.Controls.Add(this.pnlSidebarBottom);
            this.pnlSidebar.Controls.Add(this.pnlBrandBox);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(250, 676);

            this.pnlBrandBox.BackColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.pnlBrandBox.Controls.Add(this.btnToggleSidebar);
            this.pnlBrandBox.Controls.Add(this.lblRoleBadge);
            this.pnlBrandBox.Controls.Add(this.lblBrandName);
            this.pnlBrandBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBrandBox.Name = "pnlBrandBox";
            this.pnlBrandBox.Size = new System.Drawing.Size(250, 74);

            this.btnToggleSidebar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnToggleSidebar.BackColor = System.Drawing.Color.FromArgb(50, 42, 24);
            this.btnToggleSidebar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToggleSidebar.FlatAppearance.BorderSize = 0;
            this.btnToggleSidebar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(76, 64, 36);
            this.btnToggleSidebar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleSidebar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnToggleSidebar.ForeColor = System.Drawing.Color.FromArgb(253, 217, 138);
            this.btnToggleSidebar.Location = new System.Drawing.Point(206, 12);
            this.btnToggleSidebar.Name = "btnToggleSidebar";
            this.btnToggleSidebar.Size = new System.Drawing.Size(34, 32);
            this.btnToggleSidebar.Text = "☰";
            this.btnToggleSidebar.UseVisualStyleBackColor = false;
            this.btnToggleSidebar.Click += new System.EventHandler(this.btnToggleSidebar_Click);

            this.lblBrandName.AutoSize = true;
            this.lblBrandName.Font = new System.Drawing.Font("Georgia", 14.5F, System.Drawing.FontStyle.Bold);
            this.lblBrandName.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.lblBrandName.Location = new System.Drawing.Point(14, 14);
            this.lblBrandName.Text = "Honey & Crumb";

            this.lblRoleBadge.AutoSize = true;
            this.lblRoleBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRoleBadge.ForeColor = System.Drawing.Color.FromArgb(203, 170, 96);
            this.lblRoleBadge.Location = new System.Drawing.Point(16, 44);
            this.lblRoleBadge.Text = "ERP WORKSPACE";

            this.pnlNav.AutoScroll = true;
            this.pnlNav.BackColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.pnlNav.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNav.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnlNav.Name = "pnlNav";
            this.pnlNav.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.pnlNav.WrapContents = false;

            this.pnlSidebarBottom.BackColor = System.Drawing.Color.FromArgb(36, 30, 18);
            this.pnlSidebarBottom.Controls.Add(this.btnSync);
            this.pnlSidebarBottom.Controls.Add(this.btnLogout);
            this.pnlSidebarBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSidebarBottom.Padding = new System.Windows.Forms.Padding(10, 8, 10, 10);
            this.pnlSidebarBottom.Size = new System.Drawing.Size(250, 90);

            this.btnSync.BackColor = System.Drawing.Color.FromArgb(76, 64, 36);
            this.btnSync.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSync.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSync.FlatAppearance.BorderSize = 0;
            this.btnSync.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSync.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSync.ForeColor = System.Drawing.Color.FromArgb(253, 217, 138);
            this.btnSync.Size = new System.Drawing.Size(230, 34);
            this.btnSync.Text = "Reconnect & Sync";
            this.btnSync.UseVisualStyleBackColor = false;
            this.btnSync.Click += new System.EventHandler(this.btnSync_Click);

            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(50, 42, 24);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.btnLogout.Size = new System.Drawing.Size(230, 34);
            this.btnLogout.Text = "Log Out";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            this.statusStrip1.BackColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblUser,
            this.lblPlan});
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(12, 0, 14, 0);
            this.statusStrip1.Size = new System.Drawing.Size(1200, 26);

            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.lblUser.Name = "lblUser";
            this.lblUser.Text = "User: -";

            this.lblPlan.ForeColor = System.Drawing.Color.FromArgb(253, 217, 138);
            this.lblPlan.Name = "lblPlan";
            this.lblPlan.Spring = true;
            this.lblPlan.Text = "Plan: -";
            this.lblPlan.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(16);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.ClientSize = new System.Drawing.Size(1200, 702);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.statusStrip1);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Honey & Crumb ERP";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebarBottom.ResumeLayout(false);
            this.pnlBrandBox.ResumeLayout(false);
            this.pnlBrandBox.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}