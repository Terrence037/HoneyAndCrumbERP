using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmStaffPermissions : Form
    {
        private List<StaffDto> _allUsers = new List<StaffDto>();
        private string _searchQuery = string.Empty;
        private TextBox _txtOverridePin;

        private static readonly string[] Modules =
        {
            "Dashboard", "Sales", "Record payment", "Track order status",
            "Customers", "Menu", "Ingredients", "Supply chain",
            "Operational reports", "Business intelligence", "Human resource",
            "Payroll", "Financial statements", "Branching"
        };

        public frmStaffPermissions()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridUsers);
            Theme.StyleDarkButton(btnCreateUser);
            Theme.StylePrimaryButton(btnSavePerms);
            Theme.StyleDangerButton(btnArchive);
            Theme.StyleSecondaryButton(btnRestore);

            chkPermissions.Width = 425;
            var lblPin = new Label
            {
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold),
                ForeColor = Theme.WalnutBrown,
                Location = new System.Drawing.Point(456, 28),
                Text = "Manager/Owner PIN"
            };
            _txtOverridePin = new TextBox
            {
                Font = new System.Drawing.Font("Segoe UI", 9.5F),
                Location = new System.Drawing.Point(456, 48),
                Size = new System.Drawing.Size(130, 24)
            };
            grpPerms.Controls.Add(lblPin);
            grpPerms.Controls.Add(_txtOverridePin);

            cboNewRole.SelectedIndex = 1;

            btnCreateUser.Text = "Create Staff Account";
            btnSavePerms.Text = "Update Permissions";
            btnArchive.Text = "Archive Account";
            btnRestore.Text = "Restore Account";

            foreach (var m in Modules)
            {
                if (Session.PlanIncludes(m))
                    chkPermissions.Items.Add(m, false);
            }

            Theme.AddSearchBar(this, gridUsers, "Search Staff:", q =>
            {
                _searchQuery = q;
                BindGrid();
            });
        }

        private async void frmStaffPermissions_Load(object sender, EventArgs e) => await LoadUsersAsync();
        private async void chkShowArchived_CheckedChanged(object sender, EventArgs e) => await LoadUsersAsync();

        private async Task LoadUsersAsync()
        {
            try
            {
                string url = string.Format("tenant/{0}/users?includeArchived={1}",
                    Session.CompanyId, chkShowArchived.Checked);
                _allUsers = await ApiClient.GetAsync<List<StaffDto>>(url) ?? new List<StaffDto>();
                BindGrid();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("{0} user(s) loaded.", _allUsers.Count);
            }
            catch (Exception ex)
            {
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
                    (u.role ?? "").ToLowerInvariant().Contains(q)).ToList();

            gridUsers.DataSource = rows;
            if (gridUsers.Columns["id"] != null) gridUsers.Columns["id"].Visible = false;
            if (gridUsers.Columns["permissions"] != null) gridUsers.Columns["permissions"].Visible = false;
            if (gridUsers.Columns["overridePin"] != null) gridUsers.Columns["overridePin"].HeaderText = "Access PIN";
            if (gridUsers.Columns["userName"] != null) gridUsers.Columns["userName"].HeaderText = "Username";
            if (gridUsers.Columns["fullName"] != null) gridUsers.Columns["fullName"].HeaderText = "Full Name";
            if (gridUsers.Columns["role"] != null) gridUsers.Columns["role"].HeaderText = "Role";
            if (gridUsers.Columns["PermissionsDisplay"] != null) gridUsers.Columns["PermissionsDisplay"].HeaderText = "Assigned Modules";
            if (gridUsers.Columns["isActive"] != null) gridUsers.Columns["isActive"].HeaderText = "Active";
            if (gridUsers.Columns["archivedAt"] != null) { gridUsers.Columns["archivedAt"].HeaderText = "Archived At"; gridUsers.Columns["archivedAt"].DefaultCellStyle.Format = "MMM dd, yyyy"; }
        }

        private void gridUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (!(gridUsers.CurrentRow?.DataBoundItem is StaffDto user)) return;

            _txtOverridePin.Text = user.overridePin ?? string.Empty;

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

            if (!Theme.Confirm(string.Format("Create {0} account '{1}'?", cboNewRole.SelectedItem, txtUsername.Text.Trim()), "Confirm Create Staff"))
                return;

            btnCreateUser.Enabled = false;
            try
            {
                var perms = chkPermissions.CheckedItems.Cast<string>().ToList();
                using (UiFeedback.ShowBusy(this, "Creating staff account..."))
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
                            overridePin = _txtOverridePin.Text.Trim()
                        });

                    txtUsername.Clear(); txtFullName.Clear(); txtPassword.Clear();
                    await LoadUsersAsync();
                }
                if (this.IsDisposed) return;

                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Staff account created.";
                UiFeedback.ShowToast(this, "Staff account created.", ToastType.Success);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Create failed: " + ex.Message;
                UiFeedback.ShowToast(this, "Create failed: " + ex.Message, ToastType.Error);
            }
            finally
            {
                if (!this.IsDisposed) btnCreateUser.Enabled = true;
            }
        }

        private async void btnSavePerms_Click(object sender, EventArgs e)
        {
            if (!(gridUsers.CurrentRow?.DataBoundItem is StaffDto user)) return;
            if (!Theme.Confirm(string.Format("Save updated permissions for '{0}'?", user.userName), "Confirm Update Permissions"))
                return;

            btnSavePerms.Enabled = false;
            try
            {
                var perms = chkPermissions.CheckedItems.Cast<string>().ToList();
                using (UiFeedback.ShowBusy(this, "Updating permissions..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("tenant/{0}/users/{1}/permissions", Session.CompanyId, user.id),
                        new
                        {
                            role = cboEditRole.SelectedItem.ToString(),
                            permissions = perms,
                            isActive = chkActive.Checked,
                            overridePin = _txtOverridePin.Text.Trim()
                        });

                    await LoadUsersAsync();
                }
                if (this.IsDisposed) return;

                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Permissions updated for " + user.userName;
                UiFeedback.ShowToast(this, "Permissions updated for " + user.userName, ToastType.Success);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Update failed: " + ex.Message;
                UiFeedback.ShowToast(this, "Update failed: " + ex.Message, ToastType.Error);
            }
            finally
            {
                if (!this.IsDisposed) btnSavePerms.Enabled = true;
            }
        }

        private async void btnArchive_Click(object sender, EventArgs e)
        {
            if (!(gridUsers.CurrentRow?.DataBoundItem is StaffDto user)) return;
            if (!Theme.Confirm(string.Format("Archive account '{0}'?", user.userName), "Confirm Archive"))
                return;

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
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Archive failed: " + ex.Message;
                UiFeedback.ShowToast(this, "Archive failed: " + ex.Message, ToastType.Error);
            }
        }

        private async void btnRestore_Click(object sender, EventArgs e)
        {
            if (!(gridUsers.CurrentRow?.DataBoundItem is StaffDto user)) return;
            if (!Theme.Confirm(string.Format("Restore account '{0}'?", user.userName), "Confirm Restore"))
                return;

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
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Restore failed: " + ex.Message;
                UiFeedback.ShowToast(this, "Restore failed: " + ex.Message, ToastType.Error);
            }
        }

        private class StaffDto
        {
            public string id { get; set; }
            public string userName { get; set; }
            public string fullName { get; set; }
            public string role { get; set; }
            public string overridePin { get; set; }
            public List<string> permissions { get; set; }
            public string PermissionsDisplay => permissions == null ? "" : string.Join(", ", permissions);
            public bool isActive { get; set; }
            public DateTime? archivedAt { get; set; }
        }
    }
}