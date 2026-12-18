using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmHR : Form
    {
        private List<EmployeeDto> _allItems = new List<EmployeeDto>();
        private string _searchQuery = string.Empty;

        public frmHR()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridEmployees);
            Theme.StylePrimaryButton(btnSave);
            Theme.StyleDangerButton(btnArchive);
            Theme.StyleSecondaryButton(btnRestore);
            Theme.MakeSearchable(cboBranch);

            btnSave.Text = "Add Employee";
            btnArchive.Text = "Archive Selected";
            btnRestore.Text = "Restore Selected";

            Theme.AddSearchBar(this, gridEmployees, "Search Employees:", q =>
            {
                _searchQuery = q;
                BindGrid();
            });
        }

        private async void frmHR_Load(object sender, EventArgs e)
        {
            await LoadBranchesDropdownAsync();
            await LoadEmployeesAsync();
        }

        private async void chkShowArchived_CheckedChanged(object sender, EventArgs e) => await LoadEmployeesAsync();

        private async Task LoadBranchesDropdownAsync()
        {
            try
            {
                var branches = await ApiClient.GetAsync<List<BranchItem>>(
                    string.Format("tenant/{0}/branches", Session.CompanyId));
                var list = new List<BranchItem> { new BranchItem { branchId = 0, branchName = "(Main Bakery)" } };
                list.AddRange(branches);
                cboBranch.DataSource = list;
                cboBranch.DisplayMember = "branchName";
                cboBranch.ValueMember = "branchId";
            }
            catch { }
        }

        private async Task LoadEmployeesAsync()
        {
            try
            {
                string url = string.Format("tenant/{0}/employees?includeArchived={1}",
                    Session.CompanyId, chkShowArchived.Checked);
                _allItems = await ApiClient.GetAsync<List<EmployeeDto>>(url) ?? new List<EmployeeDto>();
                BindGrid();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("{0} employee(s) loaded.", _allItems.Count);
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Load failed: " + ex.Message;
            }
        }

        private void BindGrid()
        {
            string q = (_searchQuery ?? "").ToLowerInvariant();
            var rows = string.IsNullOrEmpty(q)
                ? _allItems
                : _allItems.Where(emp =>
                    (emp.employeeCode ?? "").ToLowerInvariant().Contains(q) ||
                    (emp.fullName ?? "").ToLowerInvariant().Contains(q) ||
                    (emp.position ?? "").ToLowerInvariant().Contains(q) ||
                    (emp.branchName ?? "").ToLowerInvariant().Contains(q)).ToList();

            gridEmployees.DataSource = rows;
            if (gridEmployees.Columns["employeeId"] != null) gridEmployees.Columns["employeeId"].HeaderText = "ID";
            if (gridEmployees.Columns["employeeCode"] != null) gridEmployees.Columns["employeeCode"].HeaderText = "Code";
            if (gridEmployees.Columns["fullName"] != null) gridEmployees.Columns["fullName"].HeaderText = "Full Name";
            if (gridEmployees.Columns["position"] != null) gridEmployees.Columns["position"].HeaderText = "Position";
            if (gridEmployees.Columns["baseSalary"] != null) { gridEmployees.Columns["baseSalary"].HeaderText = "Base Salary"; gridEmployees.Columns["baseSalary"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (gridEmployees.Columns["branchId"] != null) gridEmployees.Columns["branchId"].Visible = false;
            if (gridEmployees.Columns["branchName"] != null) gridEmployees.Columns["branchName"].HeaderText = "Branch";
            if (gridEmployees.Columns["hireDate"] != null) { gridEmployees.Columns["hireDate"].HeaderText = "Hire Date"; gridEmployees.Columns["hireDate"].DefaultCellStyle.Format = "MMM dd, yyyy"; }
            if (gridEmployees.Columns["archivedAt"] != null) { gridEmployees.Columns["archivedAt"].HeaderText = "Archived At"; gridEmployees.Columns["archivedAt"].DefaultCellStyle.Format = "MMM dd, yyyy"; }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            decimal salary;
            if (string.IsNullOrWhiteSpace(txtName.Text) || !decimal.TryParse(txtSalary.Text, out salary) || salary < 0)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Enter Full Name and a valid Base Salary.";
                return;
            }

            if (!Theme.Confirm(string.Format("Add employee '{0}' ({1})?", txtName.Text.Trim(), txtPosition.Text.Trim()), "Confirm Add Employee"))
                return;

            btnSave.Enabled = false;
            try
            {
                int? branchId = null;
                if (cboBranch.SelectedItem is BranchItem b && b.branchId > 0) branchId = b.branchId;

                await ApiClient.PostAsync<object, object>(
                    string.Format("tenant/{0}/employees", Session.CompanyId),
                    new { employeeCode = "", fullName = txtName.Text.Trim(), position = txtPosition.Text.Trim(), baseSalary = salary, branchId = branchId });

                txtCode.Text = "Auto-generated";
                txtName.Clear(); txtPosition.Clear(); txtSalary.Clear();
                await LoadEmployeesAsync();
                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Employee saved with auto-generated code.";
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Save failed: " + ex.Message;
            }
            finally { btnSave.Enabled = true; }
        }

        private async void btnArchive_Click(object sender, EventArgs e)
        {
            if (!(gridEmployees.CurrentRow?.DataBoundItem is EmployeeDto item)) return;
            if (!Theme.Confirm(string.Format("Archive employee '{0}'?", item.fullName), "Confirm Archive"))
                return;

            try
            {
                using (UiFeedback.ShowBusy(this, "Archiving employee..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("tenant/{0}/employees/{1}/archive", Session.CompanyId, item.employeeId), new { });
                    await LoadEmployeesAsync();
                }
                if (this.IsDisposed) return;

                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Archived " + item.employeeCode;
                UiFeedback.ShowToast(this, string.Format("Archived {0}.", item.fullName), ToastType.Info);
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
            if (!(gridEmployees.CurrentRow?.DataBoundItem is EmployeeDto item)) return;
            if (!Theme.Confirm(string.Format("Restore employee '{0}'?", item.fullName), "Confirm Restore"))
                return;

            try
            {
                using (UiFeedback.ShowBusy(this, "Restoring employee..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("tenant/{0}/employees/{1}/restore", Session.CompanyId, item.employeeId), new { });
                    await LoadEmployeesAsync();
                }
                if (this.IsDisposed) return;

                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Restored " + item.employeeCode;
                UiFeedback.ShowToast(this, string.Format("Restored {0}.", item.fullName), ToastType.Success);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Restore failed: " + ex.Message;
                UiFeedback.ShowToast(this, "Restore failed: " + ex.Message, ToastType.Error);
            }
        }

        private class BranchItem { public int branchId { get; set; } public string branchName { get; set; } }
        private class EmployeeDto
        {
            public int employeeId { get; set; }
            public string employeeCode { get; set; }
            public string fullName { get; set; }
            public string position { get; set; }
            public decimal baseSalary { get; set; }
            public int? branchId { get; set; }
            public string branchName { get; set; }
            public DateTime hireDate { get; set; }
            public bool isActive { get; set; }
            public DateTime? archivedAt { get; set; }
        }
    }
}