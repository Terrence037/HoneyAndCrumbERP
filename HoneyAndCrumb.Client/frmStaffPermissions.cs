using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmStaffPermissions : Form
    {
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
            cboNewRole.SelectedIndex = 1;
            foreach (var m in Modules) chkPermissions.Items.Add(m, false);
        }

        private async void frmStaffPermissions_Load(object sender, EventArgs e) => await LoadUsersAsync();

        private async Task LoadUsersAsync()
        {
            try
            {
                var users = await ApiClient.GetAsync<List<StaffDto>>(
                    string.Format("tenant/{0}/users", Session.CompanyId));
                gridUsers.DataSource = users;
                if (gridUsers.Columns["id"] != null) gridUsers.Columns["id"].Visible = false;
                if (gridUsers.Columns["userName"] != null) gridUsers.Columns["userName"].HeaderText = "Username";
                if (gridUsers.Columns["fullName"] != null) gridUsers.Columns["fullName"].HeaderText = "Full Name";
                if (gridUsers.Columns["role"] != null) gridUsers.Columns["role"].HeaderText = "Role";
                if (gridUsers.Columns["permissions"] != null) gridUsers.Columns["permissions"].HeaderText = "Assigned Modules";
                if (gridUsers.Columns["isActive"] != null) gridUsers.Columns["isActive"].HeaderText = "Active";
                lblStatus.Text = string.Format("{0} user(s) loaded.", users.Count);
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Failed to load users: " + ex.Message;
            }
        }

        private void gridUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (gridUsers.CurrentRow == null) return;
            var user = gridUsers.CurrentRow.DataBoundItem as StaffDto;
            if (user == null) return;

            int roleIdx = cboEditRole.FindStringExact(user.role);
            cboEditRole.SelectedIndex = roleIdx >= 0 ? roleIdx : 1;
            chkActive.Checked = user.isActive;

            var set = new HashSet<string>(
                (user.permissions ?? "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim()),
                StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < chkPermissions.Items.Count; i++)
            {
                chkPermissions.SetItemChecked(i, set.Contains(chkPermissions.Items[i].ToString()));
            }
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

            btnCreateUser.Enabled = false;
            try
            {
                string perms = string.Join(",", chkPermissions.CheckedItems.Cast<string>());
                await ApiClient.PostAsync<object, object>(
                    string.Format("tenant/{0}/users", Session.CompanyId),
                    new
                    {
                        username = txtUsername.Text.Trim(),
                        password = txtPassword.Text,
                        fullName = txtFullName.Text.Trim(),
                        role = cboNewRole.SelectedItem.ToString(),
                        permissions = perms
                    });

                txtUsername.Clear();
                txtFullName.Clear();
                txtPassword.Clear();
                await LoadUsersAsync();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = "Staff account created.";
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Create failed: " + ex.Message;
            }
            finally
            {
                btnCreateUser.Enabled = true;
            }
        }

        private async void btnSavePerms_Click(object sender, EventArgs e)
        {
            if (gridUsers.CurrentRow == null) return;
            var user = gridUsers.CurrentRow.DataBoundItem as StaffDto;
            if (user == null) return;

            btnSavePerms.Enabled = false;
            try
            {
                string perms = string.Join(",", chkPermissions.CheckedItems.Cast<string>());
                await ApiClient.PutAsync<object, object>(
                    string.Format("tenant/{0}/users/{1}/permissions", Session.CompanyId, user.id),
                    new
                    {
                        role = cboEditRole.SelectedItem.ToString(),
                        permissions = perms,
                        isActive = chkActive.Checked
                    });

                await LoadUsersAsync();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = "Permissions updated for " + user.userName;
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Update failed: " + ex.Message;
            }
            finally
            {
                btnSavePerms.Enabled = true;
            }
        }

        private class StaffDto
        {
            public string id { get; set; }
            public string userName { get; set; }
            public string fullName { get; set; }
            public string role { get; set; }
            public string permissions { get; set; }
            public bool isActive { get; set; }
        }
    }
}