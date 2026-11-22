namespace HoneyAndCrumb.Client
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuDashboard;
        private System.Windows.Forms.ToolStripMenuItem menuSales;
        private System.Windows.Forms.ToolStripMenuItem menuPayment;
        private System.Windows.Forms.ToolStripMenuItem menuOrderStatus;
        private System.Windows.Forms.ToolStripMenuItem menuCustomers;
        private System.Windows.Forms.ToolStripMenuItem menuMenu;
        private System.Windows.Forms.ToolStripMenuItem menuIngredients;
        private System.Windows.Forms.ToolStripMenuItem menuSupplyChain;
        private System.Windows.Forms.ToolStripMenuItem menuOpReports;
        private System.Windows.Forms.ToolStripMenuItem menuBI;
        private System.Windows.Forms.ToolStripMenuItem menuHR;
        private System.Windows.Forms.ToolStripMenuItem menuPayroll;
        private System.Windows.Forms.ToolStripMenuItem menuFinancials;
        private System.Windows.Forms.ToolStripMenuItem menuBranching;
        private System.Windows.Forms.ToolStripMenuItem menuStaffPerms;
        private System.Windows.Forms.ToolStripMenuItem menuClients;
        private System.Windows.Forms.ToolStripMenuItem menuSubscriptions;
        private System.Windows.Forms.ToolStripMenuItem menuSync;
        private System.Windows.Forms.ToolStripMenuItem menuLogout;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblUser;
        private System.Windows.Forms.ToolStripStatusLabel lblPlan;
        private System.Windows.Forms.Panel pnlContent;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuDashboard = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSales = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPayment = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOrderStatus = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCustomers = new System.Windows.Forms.ToolStripMenuItem();
            this.menuMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.menuIngredients = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSupplyChain = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOpReports = new System.Windows.Forms.ToolStripMenuItem();
            this.menuBI = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHR = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPayroll = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFinancials = new System.Windows.Forms.ToolStripMenuItem();
            this.menuBranching = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStaffPerms = new System.Windows.Forms.ToolStripMenuItem();
            this.menuClients = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSubscriptions = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSync = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblUser = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblPlan = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuDashboard,
            this.menuSales,
            this.menuPayment,
            this.menuOrderStatus,
            this.menuCustomers,
            this.menuMenu,
            this.menuIngredients,
            this.menuSupplyChain,
            this.menuOpReports,
            this.menuBI,
            this.menuHR,
            this.menuPayroll,
            this.menuFinancials,
            this.menuBranching,
            this.menuStaffPerms,
            this.menuClients,
            this.menuSubscriptions,
            this.menuLogout,
            this.menuSync});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.menuStrip1.Size = new System.Drawing.Size(1200, 33);
            this.menuStrip1.TabIndex = 0;

            this.menuDashboard.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.menuDashboard.Name = "menuDashboard";
            this.menuDashboard.Text = "Dashboard";
            this.menuDashboard.Click += new System.EventHandler(this.menuDashboard_Click);

            this.menuSales.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.menuSales.Name = "menuSales";
            this.menuSales.Text = "Sales";
            this.menuSales.Click += new System.EventHandler(this.menuSales_Click);

            this.menuPayment.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.menuPayment.Name = "menuPayment";
            this.menuPayment.Text = "Record payment";
            this.menuPayment.Click += new System.EventHandler(this.menuPayment_Click);

            this.menuOrderStatus.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.menuOrderStatus.Name = "menuOrderStatus";
            this.menuOrderStatus.Text = "Order status";
            this.menuOrderStatus.Click += new System.EventHandler(this.menuOrderStatus_Click);

            this.menuCustomers.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.menuCustomers.Name = "menuCustomers";
            this.menuCustomers.Text = "Customers";
            this.menuCustomers.Click += new System.EventHandler(this.menuCustomers_Click);

            this.menuMenu.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.menuMenu.Name = "menuMenu";
            this.menuMenu.Text = "Menu";
            this.menuMenu.Click += new System.EventHandler(this.menuMenu_Click);

            this.menuIngredients.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.menuIngredients.Name = "menuIngredients";
            this.menuIngredients.Text = "Ingredients";
            this.menuIngredients.Click += new System.EventHandler(this.menuIngredients_Click);

            this.menuSupplyChain.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.menuSupplyChain.Name = "menuSupplyChain";
            this.menuSupplyChain.Text = "Supply chain";
            this.menuSupplyChain.Click += new System.EventHandler(this.menuSupplyChain_Click);

            this.menuOpReports.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.menuOpReports.Name = "menuOpReports";
            this.menuOpReports.Text = "Reports";
            this.menuOpReports.Click += new System.EventHandler(this.menuOpReports_Click);

            this.menuBI.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.menuBI.Name = "menuBI";
            this.menuBI.Text = "Business intelligence";
            this.menuBI.Click += new System.EventHandler(this.menuBI_Click);

            this.menuHR.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.menuHR.Name = "menuHR";
            this.menuHR.Text = "HR";
            this.menuHR.Click += new System.EventHandler(this.menuHR_Click);

            this.menuPayroll.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.menuPayroll.Name = "menuPayroll";
            this.menuPayroll.Text = "Payroll";
            this.menuPayroll.Click += new System.EventHandler(this.menuPayroll_Click);

            this.menuFinancials.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.menuFinancials.Name = "menuFinancials";
            this.menuFinancials.Text = "Financials";
            this.menuFinancials.Click += new System.EventHandler(this.menuFinancials_Click);

            this.menuBranching.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.menuBranching.Name = "menuBranching";
            this.menuBranching.Text = "Branches";
            this.menuBranching.Click += new System.EventHandler(this.menuBranching_Click);

            this.menuStaffPerms.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.menuStaffPerms.Name = "menuStaffPerms";
            this.menuStaffPerms.Text = "Staff && permissions";
            this.menuStaffPerms.Click += new System.EventHandler(this.menuStaffPerms_Click);

            this.menuClients.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.menuClients.Name = "menuClients";
            this.menuClients.Text = "Manage clients";
            this.menuClients.Click += new System.EventHandler(this.menuClients_Click);

            this.menuSubscriptions.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.menuSubscriptions.Name = "menuSubscriptions";
            this.menuSubscriptions.Text = "Subscriptions";
            this.menuSubscriptions.Click += new System.EventHandler(this.menuSubscriptions_Click);

            this.menuLogout.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.menuLogout.ForeColor = System.Drawing.Color.FromArgb(253, 217, 138);
            this.menuLogout.Name = "menuLogout";
            this.menuLogout.Text = "Log out";
            this.menuLogout.Click += new System.EventHandler(this.menuLogout_Click);

            this.menuSync.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.menuSync.ForeColor = System.Drawing.Color.FromArgb(203, 170, 96);
            this.menuSync.Name = "menuSync";
            this.menuSync.Text = "Reconnect && Sync";
            this.menuSync.Click += new System.EventHandler(this.menuSync_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblUser,
            this.lblPlan});
            this.statusStrip1.Location = new System.Drawing.Point(0, 676);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(10, 0, 14, 0);
            this.statusStrip1.Size = new System.Drawing.Size(1200, 24);
            this.statusStrip1.TabIndex = 1;

            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(60, 19);
            this.lblUser.Text = "User: -";

            this.lblPlan.ForeColor = System.Drawing.Color.FromArgb(253, 217, 138);
            this.lblPlan.Name = "lblPlan";
            this.lblPlan.Size = new System.Drawing.Size(1110, 19);
            this.lblPlan.Spring = true;
            this.lblPlan.Text = "Plan: -";
            this.lblPlan.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 33);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(16);
            this.pnlContent.Size = new System.Drawing.Size(1200, 643);
            this.pnlContent.TabIndex = 2;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Honey & Crumb ERP";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}