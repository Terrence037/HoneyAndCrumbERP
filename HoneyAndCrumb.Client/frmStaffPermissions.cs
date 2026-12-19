using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmStaffPermissions : Form
    {
        private List<StaffDto> _allUsers = new List<StaffDto>();
        private List<HrEmployeeDto> _hrEmployees = new List<HrEmployeeDto>();
        private List<BranchItem> _branches = new List<BranchItem>();
        private string _searchQuery = string.Empty;

        private ComboBox _cboHrEmployee;
        private ComboBox _cboNewBranch;
        private ComboBox _cboEditBranch;
        private TextBox _txtOverridePin;

        private static readonly string[] Modules =
        {
            "Dashboard", "Sales", "Record payment", "Track order status",
            "Customers", "Menu", "Ingredients", "Supply chain",
            "Operational reports", "Business intelligence", "Human resource",
            "Payroll", "Financial statements", "Branching", "Staff & Permissions"
        };

        public frmStaffPermissions()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridUsers);
            Theme.StyleDarkButton(btnCreateUser);
            Theme.StylePrimaryButton(btnSavePerms);
            Theme.StyleDangerButton(btnArchive);
            Theme.StyleSecondaryButton(btnRestore);

            // Expand grpNewUser slightly & add HR Employee Picker + Branch Picker
            grpNewUser.Width = 365;

            var lblHr = new Label { AutoSize = true, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Theme.WalnutBrown, Location = new Point(16, 22), Text = "Pick HR Employee (auto-fills)" };
            _cboHrEmployee = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9F), Location = new Point(16, 40), Size = new Size(330, 23) };
            _cboHrEmployee.SelectedIndexChanged += (s, e) => OnHrEmployeePicked();

            lblUser.Location = new Point(16, 68);
            txtUsername.Location = new Point(16, 86);
            txtUsername.Size = new Size(160, 23);

            lblFullName.Location = new Point(186, 68);
            txtFullName.Location = new Point(186, 86);
            txtFullName.Size = new Size(160, 23);

            lblPass.Location = new Point(16, 114);
            txtPassword.Location = new Point(16, 132);
            txtPassword.Size = new Size(160, 23);

            lblRole.Location = new Point(186, 114);
            cboNewRole.Location = new Point(186, 132);
            cboNewRole.Size = new Size(160, 23);

            var lblNewBr = new Label { AutoSize = true, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Theme.WalnutBrown, Location = new Point(16, 160), Text = "Assign Branch" };
            _cboNewBranch = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5F), Location = new Point(16, 178), Size = new Size(330, 24) };

            btnCreateUser.Location = new Point(16, 214);
            btnCreateUser.Size = new Size(210, 38);
            btnCreateUser.Text = "Grant Login & Role";

            grpNewUser.Controls.Add(lblHr);
            grpNewUser.Controls.Add(_cboHrEmployee);
            grpNewUser.Controls.Add(lblNewBr);
            grpNewUser.Controls.Add(_cboNewBranch);

            // Right side: Edit Branch + Manager PIN + Permissions
            chkPermissions.Width = 415;
            chkPermissions.Height = 165;

            var lblPin = new Label { AutoSize = true, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Theme.WalnutBrown, Location = new Point(444, 28), Text = "Manager/Owner PIN" };
            _txtOverridePin = new TextBox { Font = new Font("Segoe UI", 9.5F), Location = new Point(444, 48), Size = new Size(140, 24) };

            var lblEditBr = new Label { AutoSize = true, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Theme.WalnutBrown, Location = new Point(444, 84), Text = "Assigned Branch" };
            _cboEditBranch = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5F), Location = new Point(444, 104), Size = new Size(165, 24) };

            grpPerms.Controls.Add(lblPin);
            grpPerms.Controls.Add(_txtOverridePin);
            grpPerms.Controls.Add(lblEditBr);
            grpPerms.Controls.Add(_cboEditBranch);

            cboNewRole.SelectedIndex = 1;
            btnSavePerms.Text = "Update Role & Branch";
            btnArchive.Text = "Archive Account";
            btnRestore.Text = "Restore Account";

            foreach (var m in Modules)
            {
                if (Session.PlanIncludes(m))
                    chkPermissions.Items.Add(m, false);
            }

            cboNewRole.SelectedIndexChanged += (s, e) => ApplyRoleDefaults();
            ApplyRoleDefaults();

            Theme.AddSearchBar(this, gridUsers, "Search Staff:", q =>
            {
                _searchQuery = q;
                BindGrid();
            });
        }

        // Pre-ticks the default modules for the role chosen in "Grant Login & Role".
        // The Owner can still tick or untick anything before creating the account.
        private void ApplyRoleDefaults()
        {
            string role = cboNewRole.SelectedItem as string;
            string[] defaults;
            if (role == null || !Session.RoleDefaults.TryGetValue(role, out defaults)) defaults = new string[0];
            var set = new HashSet<string>(defaults, StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < chkPermissions.Items.Count; i++)
                chkPermissions.SetItemChecked(i, set.Contains(chkPermissions.Items[i].ToString()));
        }

        private async void frmStaffPermissions_Load(object sender, EventArgs e)
        {
            await LoadBranchesAndHrAsync();
            await LoadUsersAsync();
        }

        private async void chkShowArchived_CheckedChanged(object sender, EventArgs e) => await LoadUsersAsync();

        private async Task LoadBranchesAndHrAsync()
        {
            try
            {
                var branches = await ApiClient.GetAsync<List<BranchItem>>(
                    string.Format("tenant/{0}/branches", Session.CompanyId)) ?? new List<BranchItem>();
                if (this.IsDisposed) return;

                _branches = new List<BranchItem> { new BranchItem { branchId = 0, branchName = "(Main)" } };
                _branches.AddRange(branches);

                _cboNewBranch.DataSource = new List<BranchItem>(_branches);
                _cboNewBranch.DisplayMember = "branchName";
                _cboNewBranch.ValueMember = "branchId";

                _cboEditBranch.DataSource = new List<BranchItem>(_branches);
                _cboEditBranch.DisplayMember = "branchName";
                _cboEditBranch.ValueMember = "branchId";

                var hr = await ApiClient.GetAsync<List<HrEmployeeDto>>(
                    string.Format("tenant/{0}/employees", Session.CompanyId)) ?? new List<HrEmployeeDto>();
                if (this.IsDisposed) return;

                _hrEmployees = new List<HrEmployeeDto> { new HrEmployeeDto { employeeId = 0, fullName = "-- Custom / Manual Entry --", position = "" } };
                _hrEmployees.AddRange(hr);
                _cboHrEmployee.DataSource = _hrEmployees;
                _cboHrEmployee.DisplayMember = "DisplayLabel";
                _cboHrEmployee.ValueMember = "employeeId";
            }
            catch { }
        }

        private void OnHrEmployeePicked()
        {
            if (!(_cboHrEmployee.SelectedItem is HrEmployeeDto emp) || emp.employeeId <= 0) return;

            txtFullName.Text = emp.fullName;
            txtUsername.Text = (emp.fullName ?? "")
                .ToLowerInvariant()
                .Replace(" ", ".")
                .Trim('.');

            if (emp.branchId.HasValue && emp.branchId.Value > 0)
                _cboNewBranch.SelectedValue = emp.branchId.Value;
            else
                _cboNewBranch.SelectedValue = 0;

            if ((emp.position ?? "").IndexOf("Manager", StringComparison.OrdinalIgnoreCase) >= 0 ||
                (emp.position ?? "").IndexOf("Supervisor", StringComparison.OrdinalIgnoreCase) >= 0 ||
                (emp.position ?? "").IndexOf("Head", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                cboNewRole.SelectedIndex = 0; // Manager
            }
            else
            {
                cboNewRole.SelectedIndex = 1; // Staff
            }
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                string url = string.Format("tenant/{0}/users?includeArchived={1}",
                    Session.CompanyId, chkShowArchived.Checked);
                _allUsers = await ApiClient.GetAsync<List<StaffDto>>(url) ?? new List<StaffDto>();
                if (this.IsDisposed) return;
                BindGrid();

                int pendingHr = _hrEmployees.Count(e => e.employeeId > 0 && !_allUsers.Any(u => u.employeeId == e.employeeId || string.Equals(u.fullName, e.fullName, StringComparison.OrdinalIgnoreCase)));
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("{0} account(s) loaded. {1} HR employee(s) without a login yet.", _allUsers.Count, pendingHr);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Failed to load users: " + ex.Message;
            }
        }

        private void BindGrid()
        {
            string q = (_searchQuery ?? "").ToLowerInvariant();
            var rows = string.IsNullOrEmpty(q)
                ? _allUsers
                : _allUsers.Where(u =>
                    (u.userName ?? "").ToLowerInvariant().Contains(q) ||
                    (u.fullName ?? "").ToLowerInvariant().Contains(q) ||
                    (u.role ?? "").ToLowerInvariant().Contains(q) ||
                    (u.branchName ?? "").ToLowerInvariant().Contains(q)).ToList();

            gridUsers.DataSource = rows;
            if (gridUsers.Columns["id"] != null) gridUsers.Columns["id"].Visible = false;
            if (gridUsers.Columns["employeeId"] != null) gridUsers.Columns["employeeId"].Visible = false;
            if (gridUsers.Columns["branchId"] != null) gridUsers.Columns["branchId"].Visible = false;
            if (gridUsers.Columns["permissions"] != null) gridUsers.Columns["permissions"].Visible = false;
            if (gridUsers.Columns["userName"] != null) gridUsers.Columns["userName"].HeaderText = "Username";
            if (gridUsers.Columns["fullName"] != null) gridUsers.Columns["fullName"].HeaderText = "Employee / Name";
            if (gridUsers.Columns["role"] != null) gridUsers.Columns["role"].HeaderText = "Role";
            if (gridUsers.Columns["branchName"] != null) gridUsers.Columns["branchName"].HeaderText = "Branch";
            if (gridUsers.Columns["overridePin"] != null) gridUsers.Columns["overridePin"].HeaderText = "Access PIN";
            if (gridUsers.Columns["PermissionsDisplay"] != null) gridUsers.Columns["PermissionsDisplay"].HeaderText = "Assigned Modules";
            if (gridUsers.Columns["isActive"] != null) gridUsers.Columns["isActive"].HeaderText = "Active";
            if (gridUsers.Columns["archivedAt"] != null) { gridUsers.Columns["archivedAt"].HeaderText = "Archived At"; gridUsers.Columns["archivedAt"].DefaultCellStyle.Format = "MMM dd, yyyy"; }
        }

        private void gridUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (!(gridUsers.CurrentRow?.DataBoundItem is StaffDto user)) return;

            _txtOverridePin.Text = user.overridePin ?? string.Empty;
            _cboEditBranch.SelectedValue = user.branchId ?? 0;

            int roleIdx = cboEditRole.FindStringExact(user.role);
            cboEditRole.SelectedIndex = roleIdx >= 0 ? roleIdx : 1;
            chkActive.Checked = user.isActive;

            var set = new HashSet<string>(user.permissions ?? new List<string>(), StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < chkPermissions.Items.Count; i++)
                chkPermissions.SetItemChecked(i, set.Contains(chkPermissions.Items[i].ToString()));
        }

        private async void btnCreateUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text) ||
                txtPassword.Text.Length < 6)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Enter Username, Full Name, and a 6+ character password.";
                return;
            }

            if (!Theme.Confirm(string.Format("Create {0} login '{1}' for '{2}'?", cboNewRole.SelectedItem, txtUsername.Text.Trim(), txtFullName.Text.Trim()), "Confirm Grant Login"))
                return;

            btnCreateUser.Enabled = false;
            try
            {
                var perms = chkPermissions.CheckedItems.Cast<string>().ToList();
                var hrEmp = _cboHrEmployee.SelectedItem as HrEmployeeDto;
                var br = _cboNewBranch.SelectedItem as BranchItem;

                using (UiFeedback.ShowBusy(this, "Creating staff account & linking branch..."))
                {
                    await ApiClient.PostAsync<object, object>(
                        string.Format("tenant/{0}/users", Session.CompanyId),
                        new
                        {
                            username = txtUsername.Text.Trim(),
                            password = txtPassword.Text,
                            fullName = txtFullName.Text.Trim(),
                            role = cboNewRole.SelectedItem.ToString(),
                            permissions = perms,
                            overridePin = _txtOverridePin.Text.Trim(),
                            employeeId = (hrEmp != null && hrEmp.employeeId > 0) ? (int?)hrEmp.employeeId : null,
                            branchId = (br != null && br.branchId > 0) ? (int?)br.branchId : null,
                            branchName = br != null ? br.branchName : "(Main)"
                        });

                    txtUsername.Clear(); txtFullName.Clear(); txtPassword.Clear();
                    _cboHrEmployee.SelectedIndex = 0;
                    await LoadUsersAsync();
                }
                if (this.IsDisposed) return;

                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Staff login & role created.";
                UiFeedback.ShowToast(this, "Staff account created.", ToastType.Success);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Create failed: " + ex.Message;
                UiFeedback.ShowToast(this, "Create failed: " + ex.Message, ToastType.Error);
            }
            finally { if (!this.IsDisposed) btnCreateUser.Enabled = true; }
        }

        private async void btnSavePerms_Click(object sender, EventArgs e)
        {
            if (!(gridUsers.CurrentRow?.DataBoundItem is StaffDto user)) return;
            if (!Theme.Confirm(string.Format("Save role, branch, and permissions for '{0}'?", user.userName), "Confirm Update Staff"))
                return;

            btnSavePerms.Enabled = false;
            try
            {
                var perms = chkPermissions.CheckedItems.Cast<string>().ToList();
                var br = _cboEditBranch.SelectedItem as BranchItem;

                using (UiFeedback.ShowBusy(this, "Updating role, branch & permissions..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("tenant/{0}/users/{1}/permissions", Session.CompanyId, user.id),
                        new
                        {
                            role = cboEditRole.SelectedItem.ToString(),
                            permissions = perms,
                            isActive = chkActive.Checked,
                            overridePin = _txtOverridePin.Text.Trim(),
                            employeeId = user.employeeId,
                            branchId = (br != null && br.branchId > 0) ? (int?)br.branchId : 0,
                            branchName = br != null ? br.branchName : "(Main)"
                        });

                    await LoadUsersAsync();
                }
                if (this.IsDisposed) return;

                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Updated " + user.userName;
                UiFeedback.ShowToast(this, "Updated role & branch for " + user.userName, ToastType.Success);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Update failed: " + ex.Message;
                UiFeedback.ShowToast(this, "Update failed: " + ex.Message, ToastType.Error);
            }
            finally { if (!this.IsDisposed) btnSavePerms.Enabled = true; }
        }

        private async void btnArchive_Click(object sender, EventArgs e)
        {
            if (!(gridUsers.CurrentRow?.DataBoundItem is StaffDto user)) return;
            if (!Theme.Confirm(string.Format("Archive account '{0}'?", user.userName), "Confirm Archive")) return;

            try
            {
                using (UiFeedback.ShowBusy(this, "Archiving staff account..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("tenant/{0}/users/{1}/archive", Session.CompanyId, user.id), new { });
                    await LoadUsersAsync();
                }
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Archived " + user.userName;
                UiFeedback.ShowToast(this, string.Format("Archived {0}.", user.userName), ToastType.Info);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                UiFeedback.ShowToast(this, "Archive failed: " + ex.Message, ToastType.Error);
            }
        }

        private async void btnRestore_Click(object sender, EventArgs e)
        {
            if (!(gridUsers.CurrentRow?.DataBoundItem is StaffDto user)) return;
            if (!Theme.Confirm(string.Format("Restore account '{0}'?", user.userName), "Confirm Restore")) return;

            try
            {
                using (UiFeedback.ShowBusy(this, "Restoring staff account..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("tenant/{0}/users/{1}/restore", Session.CompanyId, user.id), new { });
                    await LoadUsersAsync();
                }
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Restored " + user.userName;
                UiFeedback.ShowToast(this, string.Format("Restored {0}.", user.userName), ToastType.Success);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                UiFeedback.ShowToast(this, "Restore failed: " + ex.Message, ToastType.Error);
            }
        }

        private class BranchItem { public int branchId { get; set; } public string branchName { get; set; } }
        private class HrEmployeeDto
        {
            public int employeeId { get; set; }
            public string employeeCode { get; set; }
            public string fullName { get; set; }
            public string position { get; set; }
            public int? branchId { get; set; }
            public string branchName { get; set; }
            public string DisplayLabel => employeeId == 0
                ? fullName
                : string.Format("{0} — {1} ({2}) [{3}]", employeeCode, fullName, position, branchName ?? "(Main)");
        }
        private class StaffDto
        {
            public string id { get; set; }
            public int? employeeId { get; set; }
            public int? branchId { get; set; }
            public string userName { get; set; }
            public string fullName { get; set; }
            public string role { get; set; }
            public string branchName { get; set; }
            public string overridePin { get; set; }
            public List<string> permissions { get; set; }
            public string PermissionsDisplay => permissions == null ? "" : string.Join(", ", permissions);
            public bool isActive { get; set; }
            public DateTime? archivedAt { get; set; }
        }
    }
}