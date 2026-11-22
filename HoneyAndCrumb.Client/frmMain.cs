using System;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmMain : Form
    {
        public bool LoggedOut { get; private set; }

        public frmMain()
        {
            InitializeComponent();
            var renderer = Theme.CreateMenuRenderer();
            menuStrip1.Renderer = renderer;
            statusStrip1.Renderer = renderer;

            ApiClient.StatusChanged += UpdateConnectionBanner;
            this.FormClosed += (s, args) => ApiClient.StatusChanged -= UpdateConnectionBanner;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            lblUser.Text = string.Format("Signed in: {0} ({1})", Session.FullName, Session.Role);
            UpdateConnectionBanner();

            bool isSuperAdmin = string.Equals(Session.Role, "SuperAdmin", StringComparison.OrdinalIgnoreCase);
            bool isOwner = string.Equals(Session.Role, "Owner", StringComparison.OrdinalIgnoreCase);

            bool CanRoleSeeTenantModule(string module)
            {
                if (isSuperAdmin) return false;
                if (isOwner) return true;
                return Session.Permissions.Contains(module);
            }

            void SetMenu(ToolStripMenuItem item, string module, string label, bool roleVisible)
            {
                item.Visible = roleVisible;
                if (!roleVisible) return;

                if (!isSuperAdmin && !Session.PlanIncludes(module))
                {
                    item.Text = "🔒 " + label;
                    item.ForeColor = Theme.Camel;
                }
                else
                {
                    item.Text = label;
                    item.ForeColor = Theme.Cream;
                }
            }

            SetMenu(menuDashboard, "Dashboard", "Dashboard", isSuperAdmin || CanRoleSeeTenantModule("Dashboard"));
            SetMenu(menuSales, "Sales", "Sales", CanRoleSeeTenantModule("Sales"));
            SetMenu(menuPayment, "Record payment", "Record payment", CanRoleSeeTenantModule("Record payment"));
            SetMenu(menuOrderStatus, "Track order status", "Order status", CanRoleSeeTenantModule("Track order status"));
            SetMenu(menuCustomers, "Customers", "Customers", CanRoleSeeTenantModule("Customers"));
            SetMenu(menuMenu, "Menu", "Menu", CanRoleSeeTenantModule("Menu"));
            SetMenu(menuIngredients, "Ingredients", "Ingredients", CanRoleSeeTenantModule("Ingredients"));
            SetMenu(menuSupplyChain, "Supply chain", "Supply chain", CanRoleSeeTenantModule("Supply chain"));
            SetMenu(menuOpReports, "Operational reports", "Reports", CanRoleSeeTenantModule("Operational reports"));
            SetMenu(menuBI, "Business intelligence", "Business intelligence", isSuperAdmin || CanRoleSeeTenantModule("Business intelligence"));
            SetMenu(menuHR, "Human resource", "HR", CanRoleSeeTenantModule("Human resource"));
            SetMenu(menuPayroll, "Payroll", "Payroll", CanRoleSeeTenantModule("Payroll"));
            SetMenu(menuFinancials, "Financial statements", "Financials", CanRoleSeeTenantModule("Financial statements"));
            SetMenu(menuBranching, "Branching", "Branches", CanRoleSeeTenantModule("Branching"));

            menuStaffPerms.Visible = isOwner;
            menuClients.Visible = isSuperAdmin;
            menuSubscriptions.Visible = isSuperAdmin;

            if (Session.CanAccess("Dashboard"))
            {
                OpenChildForm(new frmDashboard());
            }
            else if (CanRoleSeeTenantModule("Sales") && Session.PlanIncludes("Sales"))
            {
                OpenChildForm(new frmSales());
            }
        }

        private void OpenModule(string moduleName, string requiredPlan, Func<Form> createForm)
        {
            if (!Session.CanAccess(moduleName))
            {
                OpenChildForm(new frmLockedFeature(moduleName, requiredPlan));
                return;
            }
            OpenChildForm(createForm());
        }

        private void OpenChildForm(Form child)
        {
            foreach (Control c in pnlContent.Controls)
            {
                if (c is Form oldForm) oldForm.Close();
            }
            pnlContent.Controls.Clear();

            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(child);
            child.Show();
        }

        private void menuDashboard_Click(object sender, EventArgs e) => OpenModule("Dashboard", "Small", () => new frmDashboard());
        private void menuSales_Click(object sender, EventArgs e) => OpenModule("Sales", "Micro", () => new frmSales());
        private void menuPayment_Click(object sender, EventArgs e) => OpenModule("Record payment", "Micro", () => new frmRecordPayment());
        private void menuOrderStatus_Click(object sender, EventArgs e) => OpenModule("Track order status", "Micro", () => new frmOrderStatus());
        private void menuCustomers_Click(object sender, EventArgs e) => OpenModule("Customers", "Micro", () => new frmCustomers());
        private void menuMenu_Click(object sender, EventArgs e) => OpenModule("Menu", "Micro", () => new frmMenu());
        private void menuIngredients_Click(object sender, EventArgs e) => OpenModule("Ingredients", "Micro", () => new frmIngredients());
        private void menuSupplyChain_Click(object sender, EventArgs e) => OpenModule("Supply chain", "Small", () => new frmSuppliers());
        private void menuOpReports_Click(object sender, EventArgs e) => OpenModule("Operational reports", "Micro", () => new frmOperationalReports());
        private void menuBI_Click(object sender, EventArgs e) => OpenModule("Business intelligence", "Small", () => new frmBusinessIntelligence());
        private void menuHR_Click(object sender, EventArgs e) => OpenModule("Human resource", "Medium", () => new frmHR());
        private void menuPayroll_Click(object sender, EventArgs e) => OpenModule("Payroll", "Small", () => new frmPayroll());
        private void menuFinancials_Click(object sender, EventArgs e) => OpenModule("Financial statements", "Small", () => new frmFinancials());
        private void menuBranching_Click(object sender, EventArgs e) => OpenModule("Branching", "Medium", () => new frmBranches());
        private void menuStaffPerms_Click(object sender, EventArgs e) => OpenChildForm(new frmStaffPermissions());
        private void menuClients_Click(object sender, EventArgs e) => OpenChildForm(new frmClients());
        private void menuSubscriptions_Click(object sender, EventArgs e) => OpenChildForm(new frmSubscriptions());

        private void menuLogout_Click(object sender, EventArgs e)
        {
            LoggedOut = true;
            Session.Clear();
            this.Close();
        }

        private void UpdateConnectionBanner()
        {
            if (InvokeRequired) { BeginInvoke(new Action(UpdateConnectionBanner)); return; }
            int pending = ApiClient.PendingSyncCount;
            lblPlan.Text = ApiClient.IsOffline
                ? string.Format("{0}  •  OFFLINE BACKUP ({1} pending sync)", (Session.CompanyName ?? "").Replace("&", "&&"), pending)
                : string.Format("{0}  •  Plan: {1}  •  ONLINE (Cloud)", (Session.CompanyName ?? "").Replace("&", "&&"), Session.SubscriptionPlan);
        }

        private async void menuSync_Click(object sender, EventArgs e)
        {
            menuSync.Enabled = false;
            menuSync.Text = "Syncing...";
            try
            {
                string result = await ApiClient.ReconnectAndSyncAsync(Session.CompanyId);
                UpdateConnectionBanner();
                MessageBox.Show(result, "Honey & Crumb Sync", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally
            {
                menuSync.Enabled = true;
                menuSync.Text = "Reconnect && Sync";
            }
        }
    }
}