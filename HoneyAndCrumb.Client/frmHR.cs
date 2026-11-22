using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmHR : Form
    {
        public frmHR()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridEmployees);
            Theme.StylePrimaryButton(btnSave);
            Theme.StyleSecondaryButton(btnClear);
        }

        private async void frmHR_Load(object sender, EventArgs e)
        {
            await LoadBranchesDropdownAsync();
            await LoadEmployeesAsync();
        }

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
                var items = await ApiClient.GetAsync<List<EmployeeDto>>(
                    string.Format("tenant/{0}/employees", Session.CompanyId));
                gridEmployees.DataSource = items;
                if (gridEmployees.Columns["employeeId"] != null) gridEmployees.Columns["employeeId"].HeaderText = "ID";
                if (gridEmployees.Columns["employeeCode"] != null) gridEmployees.Columns["employeeCode"].HeaderText = "Code";
                if (gridEmployees.Columns["fullName"] != null) gridEmployees.Columns["fullName"].HeaderText = "Full Name";
                if (gridEmployees.Columns["position"] != null) gridEmployees.Columns["position"].HeaderText = "Position";
                if (gridEmployees.Columns["baseSalary"] != null)
                {
                    gridEmployees.Columns["baseSalary"].HeaderText = "Base Salary";
                    gridEmployees.Columns["baseSalary"].DefaultCellStyle.Format = "₱#,##0.00";
                }
                if (gridEmployees.Columns["branchId"] != null) gridEmployees.Columns["branchId"].Visible = false;
                if (gridEmployees.Columns["branchName"] != null) gridEmployees.Columns["branchName"].HeaderText = "Branch";
                if (gridEmployees.Columns["hireDate"] != null) gridEmployees.Columns["hireDate"].HeaderText = "Hire Date";
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("{0} employee(s) loaded.", items.Count);
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Load failed: " + ex.Message;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCode.Clear(); txtName.Clear(); txtPosition.Clear(); txtSalary.Clear();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            decimal salary;
            if (string.IsNullOrWhiteSpace(txtCode.Text) || string.IsNullOrWhiteSpace(txtName.Text) ||
                !decimal.TryParse(txtSalary.Text, out salary) || salary < 0)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Enter Employee Code, Full Name, and a valid Base Salary.";
                return;
            }

            btnSave.Enabled = false;
            try
            {
                int? branchId = null;
                if (cboBranch.SelectedItem is BranchItem b && b.branchId > 0) branchId = b.branchId;

                await ApiClient.PostAsync<object, object>(
                    string.Format("tenant/{0}/employees", Session.CompanyId),
                    new { employeeCode = txtCode.Text.Trim(), fullName = txtName.Text.Trim(), position = txtPosition.Text.Trim(), baseSalary = salary, branchId = branchId });

                btnClear_Click(null, EventArgs.Empty);
                await LoadEmployeesAsync();
                lblStatus.Text = "Employee saved.";
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Save failed: " + ex.Message;
            }
            finally { btnSave.Enabled = true; }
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
        }
    }
}