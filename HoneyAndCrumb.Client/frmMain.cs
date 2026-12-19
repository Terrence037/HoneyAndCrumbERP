using System;
using System.Drawing;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmMain : Form
    {
        public bool LoggedOut { get; private set; }
        private Button _activeNavButton;
        private bool _sidebarCollapsed;
        private readonly ToolTip _navTip = new ToolTip();

        private class NavMeta
        {
            public bool Unlocked { get; set; }
            public string FullText { get; set; }
            public string ShortText { get; set; }
        }

        public frmMain()
        {
            InitializeComponent();
            statusStrip1.Renderer = Theme.CreateMenuRenderer();
            pnlNav.HorizontalScroll.Enabled = false;
            pnlNav.HorizontalScroll.Visible = false;

            _navTip.SetToolTip(btnToggleSidebar, "Collapse / Expand Sidebar");
            _navTip.SetToolTip(btnSync, "Reconnect & Sync");
            _navTip.SetToolTip(btnLogout, "Log Out");

            ApiClient.StatusChanged += UpdateConnectionBanner;
            this.FormClosed += (s, args) =>
            {
                ApiClient.StatusChanged -= UpdateConnectionBanner;
                _navTip.Dispose();
            };
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            lblRoleBadge.Text = string.Format("{0}  •  {1}",
                (Session.Role ?? "").ToUpperInvariant(),
                (Session.SubscriptionPlan ?? "Micro").ToUpperInvariant());
            lblUser.Text = string.Format("Signed in: {0} ({1})  •  Branch: {2}", Session.FullName, Session.Role, Session.BranchName ?? "(Main)");
            UpdateConnectionBanner();
            btnSync.Visible = !ApiClient.IsLocalOnly;   // nothing to sync in local mode
            BuildSidebarNavigation();
        }

        private void btnToggleSidebar_Click(object sender, EventArgs e)
        {
            _sidebarCollapsed = !_sidebarCollapsed;
            pnlSidebar.Width = _sidebarCollapsed ? 62 : 250;
            lblBrandName.Visible = !_sidebarCollapsed;
            lblRoleBadge.Visible = !_sidebarCollapsed;
            btnToggleSidebar.Location = _sidebarCollapsed ? new Point(14, 18) : new Point(206, 12);

            btnSync.Text = _sidebarCollapsed ? "⟳" : "Reconnect & Sync";
            btnLogout.Text = _sidebarCollapsed ? "⎋" : "Log Out";

            foreach (Control c in pnlNav.Controls)
            {
                if (c is Button btn && btn.Tag is NavMeta meta)
                {
                    btn.Width = _sidebarCollapsed ? 42 : 210;
                    btn.Text = _sidebarCollapsed ? meta.ShortText : meta.FullText;
                    btn.TextAlign = _sidebarCollapsed ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleLeft;
                    btn.Padding = _sidebarCollapsed ? new Padding(0) : new Padding(10, 0, 8, 0);
                }
            }
        }

        private void BuildSidebarNavigation()
        {
            pnlNav.Controls.Clear();

            bool isSuperAdmin = string.Equals(Session.Role, "SuperAdmin", StringComparison.OrdinalIgnoreCase);
            bool isOwner = string.Equals(Session.Role, "Owner", StringComparison.OrdinalIgnoreCase);

            bool CanRoleSeeTenant(string module)
            {
                if (isSuperAdmin) return false;
                if (isOwner) return true;
                return Session.Permissions.Contains(module);
            }

            if (isSuperAdmin)
            {
                AddNavButton("Platform Dashboard", "DB", "Dashboard", "Platform", () => new frmDashboard(), true);
                AddNavButton("Manage Clients && Link DBs", "CL", "Manage clients", "Platform", () => new frmClients(), true);
                AddNavButton("Manage Subscriptions", "SB", "Subscriptions", "Platform", () => new frmSubscriptions(), true);
                AddNavButton("Platform Business Intelligence", "BI", "Business intelligence", "Platform", () => new frmBusinessIntelligence(), true);
                SelectFirstNavButton();
                return;
            }

            AddNavButton("Dashboard", "DB", "Dashboard", "Small", () => new frmDashboard(), CanRoleSeeTenant("Dashboard"));
            AddNavButton("Sales - Take Order", "POS", "Sales", "Micro", () => new frmSales(), CanRoleSeeTenant("Sales"));
            AddNavButton("Record Payment", "PAY", "Record payment", "Micro", () => new frmRecordPayment(), CanRoleSeeTenant("Record payment"));
            AddNavButton("Track Order Status", "ORD", "Track order status", "Micro", () => new frmOrderStatus(), CanRoleSeeTenant("Track order status"));
            AddNavButton("Operational Reports && Print", "RPT", "Operational reports", "Micro", () => new frmOperationalReports(), CanRoleSeeTenant("Operational reports"));
            AddNavButton("Menu && Categories", "MNU", "Menu", "Micro", () => new frmMenu(), CanRoleSeeTenant("Menu"));
            AddNavButton("Customers", "CUS", "Customers", "Micro", () => new frmCustomers(), CanRoleSeeTenant("Customers"));
            AddNavButton("Ingredients / Stock", "INV", "Ingredients", "Micro", () => new frmIngredients(), CanRoleSeeTenant("Ingredients"));
            AddNavButton("Supply Chain", "SUP", "Supply chain", "Small", () => new frmSuppliers(), CanRoleSeeTenant("Supply chain"));
            AddNavButton("Business Intelligence", "BI", "Business intelligence", "Small", () => new frmBusinessIntelligence(), CanRoleSeeTenant("Business intelligence"));
            AddNavButton("Payroll", "PRL", "Payroll", "Small", () => new frmPayroll(), CanRoleSeeTenant("Payroll"));
            AddNavButton("Financial Statements", "FIN", "Financial statements", "Small", () => new frmFinancials(), CanRoleSeeTenant("Financial statements"));
            AddNavButton("Human Resource", "HR", "Human resource", "Medium", () => new frmHR(), CanRoleSeeTenant("Human resource"));
            AddNavButton("Branching", "BRN", "Branching", "Medium", () => new frmBranches(), CanRoleSeeTenant("Branching"));

            if (isOwner || Session.Permissions.Contains("Staff & Permissions"))
                AddOwnerDirectButton("Staff && Permissions", "STF", () => new frmStaffPermissions());

            if (isOwner)
            {
                AddOwnerDirectButton("My Subscription", "SUB", () => new frmOwnerSubscription(() => {
                    lblRoleBadge.Text = string.Format("{0}  •  {1}", (Session.Role ?? "").ToUpperInvariant(), (Session.SubscriptionPlan ?? "Micro").ToUpperInvariant());
                    UpdateConnectionBanner();
                    BuildSidebarNavigation();
                }));
            }

            SelectFirstNavButton();
        }

        private void AddNavButton(string label, string shortCode, string moduleName, string requiredPlan, Func<Form> factory, bool visible)
        {
            if (!visible) return;
            bool unlocked = Session.CanAccess(moduleName);
            string full = unlocked ? label : (Theme.SymbolFontAvailable ? label : "🔒  " + label);
            string shortTxt = unlocked ? shortCode : "🔒";

            var btn = CreateSidebarButton(full, shortTxt, unlocked, shortCode);
            btn.Click += (s, e) =>
            {
                SetActiveNavButton(btn);
                if (!unlocked)
                    OpenChildForm(new frmLockedFeature(moduleName, requiredPlan));
                else
                    OpenChildForm(factory());
            };
            pnlNav.Controls.Add(btn);
        }

        private void AddOwnerDirectButton(string label, string shortCode, Func<Form> factory)
        {
            var btn = CreateSidebarButton(label, shortCode, true, shortCode);
            btn.Click += (s, e) =>
            {
                SetActiveNavButton(btn);
                OpenChildForm(factory());
            };
            pnlNav.Controls.Add(btn);
        }

        private Button CreateSidebarButton(string fullText, string shortText, bool unlocked, string glyphKey)
        {
            var btn = new Button
            {
                Width = 210,
                Height = 36,
                FlatStyle = FlatStyle.Flat,
                Text = fullText,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 8, 0),
                Margin = new Padding(0, 2, 0, 2),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BackColor = Theme.Espresso,
                ForeColor = unlocked ? Theme.Cream : Theme.Camel,
                Cursor = Cursors.Hand,
                Tag = new NavMeta { Unlocked = unlocked, FullText = fullText, ShortText = shortText }
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Theme.CoffeeBrown;
            _navTip.SetToolTip(btn, fullText);
            Theme.StyleNavButton(btn, unlocked ? GlyphFor(glyphKey) : "\U0001F512");
            return btn;
        }

        // One small icon per sidebar entry (Segoe UI Symbol). Unknown keys fall back to the text code.
        private static string GlyphFor(string key)
        {
            switch (key)
            {
                case "DB": return "\U0001F4CA";    // dashboard
                case "POS": return "\U0001F6D2";   // sales
                case "PAY": return "\U0001F4B3";   // record payment
                case "ORD": return "\U0001F4CB";   // track order status
                case "RPT": return "\U0001F4C4";   // operational reports
                case "MNU": return "\U0001F35E";   // menu
                case "CUS": return "\U0001F465";   // customers
                case "INV": return "\U0001F4E6";   // ingredients / stock
                case "SUP": return "\U0001F69A";   // supply chain
                case "BI": return "\U0001F4C8";    // business intelligence
                case "PRL": return "\U0001F4B0";   // payroll
                case "FIN": return "\U0001F3E6";   // financial statements
                case "HR": return "\U0001F464";    // human resource
                case "BRN": return "\U0001F3E2";   // branching
                case "STF": return "\U0001F511";   // staff & permissions
                case "SUB": return "\u2B50";        // my subscription
                case "CL": return "\U0001F3EC";    // manage clients
                case "SB": return "\U0001F9FE";    // manage subscriptions
                default: return null;
            }
        }

        private void SetActiveNavButton(Button btn)
        {
            if (_activeNavButton != null && _activeNavButton.Tag is NavMeta prevMeta)
            {
                _activeNavButton.BackColor = Theme.Espresso;
                _activeNavButton.ForeColor = prevMeta.Unlocked ? Theme.Cream : Theme.Camel;
            }
            _activeNavButton = btn;
            _activeNavButton.BackColor = Theme.CoffeeBrown;
            _activeNavButton.ForeColor = Theme.LightHoney;
        }

        private void SelectFirstNavButton()
        {
            foreach (Control c in pnlNav.Controls)
            {
                if (c is Button btn && btn.Tag is NavMeta meta && meta.Unlocked)
                {
                    btn.PerformClick();
                    return;
                }
            }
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

        private void UpdateConnectionBanner()
        {
            if (InvokeRequired) { BeginInvoke(new Action(UpdateConnectionBanner)); return; }
            if (ApiClient.IsLocalOnly)
            {
                lblPlan.Text = string.Format("{0}  •  Plan: {1}  •  LOCAL DATABASE", Session.CompanyName, Session.SubscriptionPlan);
                return;
            }

            int pending = ApiClient.PendingSyncCount;
            lblPlan.Text = ApiClient.IsOffline
                ? string.Format("{0}  •  OFFLINE BACKUP ({1} pending sync)", Session.CompanyName, pending)
                : string.Format("{0}  •  Plan: {1}  •  ONLINE (Cloud + Local Mirrored)", Session.CompanyName, Session.SubscriptionPlan);
        }

        private async void btnSync_Click(object sender, EventArgs e)
        {
            btnSync.Enabled = false;
            btnSync.Text = _sidebarCollapsed ? "..." : "Syncing...";
            try
            {
                string result;
                using (UiFeedback.ShowBusy(pnlContent, "Reconnecting & syncing offline queue to Cloud..."))
                {
                    result = await ApiClient.ReconnectAndSyncAsync(Session.CompanyId);
                }
                UpdateConnectionBanner();
                UiFeedback.ShowToast(this, result, ApiClient.IsOffline ? ToastType.Warning : ToastType.Success);
            }
            finally
            {
                btnSync.Enabled = true;
                btnSync.Text = _sidebarCollapsed ? "⟳" : "Reconnect & Sync";
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (!Theme.Confirm("Are you sure you want to log out of your workspace?", "Confirm Log Out"))
                return;

            LoggedOut = true;
            ApiClient.SetToken(null);
            Session.Clear();
            this.Close();
        }
    }
}