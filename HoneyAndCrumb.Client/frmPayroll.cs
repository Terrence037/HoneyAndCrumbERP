using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmPayroll : Form
    {
        public frmPayroll()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridPayroll);
            Theme.StylePrimaryButton(btnCreate);
            Theme.StyleDarkButton(btnMarkPaid);
            txtPeriod.Text = DateTime.Today.ToString("yyyy-MM");
        }

        private async void frmPayroll_Load(object sender, EventArgs e)
        {
            await LoadEmployeesDropdownAsync();
            await LoadPayrollAsync();
        }

        private async Task LoadEmployeesDropdownAsync()
        {
            try
            {
                var emps = await ApiClient.GetAsync<List<EmpItem>>(
                    string.Format("tenant/{0}/employees", Session.CompanyId));
                cboEmployee.DataSource = emps;
                cboEmployee.DisplayMember = "fullName";
                cboEmployee.ValueMember = "employeeId";
            }
            catch { }
        }

        private void cboEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboEmployee.SelectedItem is EmpItem emp)
                txtGross.Text = emp.baseSalary.ToString("0.00");
        }

        private async Task LoadPayrollAsync()
        {
            try
            {
                var list = await ApiClient.GetAsync<List<PayrollDto>>(
                    string.Format("tenant/{0}/payroll", Session.CompanyId));
                gridPayroll.DataSource = list;
                if (gridPayroll.Columns["payrollRecordId"] != null) gridPayroll.Columns["payrollRecordId"].HeaderText = "ID";
                if (gridPayroll.Columns["employeeId"] != null) gridPayroll.Columns["employeeId"].Visible = false;
                if (gridPayroll.Columns["employeeName"] != null) gridPayroll.Columns["employeeName"].HeaderText = "Employee";
                if (gridPayroll.Columns["payPeriod"] != null) gridPayroll.Columns["payPeriod"].HeaderText = "Period";
                if (gridPayroll.Columns["grossPay"] != null) { gridPayroll.Columns["grossPay"].HeaderText = "Gross"; gridPayroll.Columns["grossPay"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (gridPayroll.Columns["deductions"] != null) { gridPayroll.Columns["deductions"].HeaderText = "Deductions"; gridPayroll.Columns["deductions"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (gridPayroll.Columns["netPay"] != null) { gridPayroll.Columns["netPay"].HeaderText = "Net Pay"; gridPayroll.Columns["netPay"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (gridPayroll.Columns["status"] != null) gridPayroll.Columns["status"].HeaderText = "Status";
                if (gridPayroll.Columns["createdAt"] != null) gridPayroll.Columns["createdAt"].Visible = false;
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("{0} payroll record(s) loaded.", list.Count);
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Load failed: " + ex.Message;
            }
        }

        private async void btnCreate_Click(object sender, EventArgs e)
        {
            decimal gross, ded;
            if (!(cboEmployee.SelectedItem is EmpItem emp) ||
                string.IsNullOrWhiteSpace(txtPeriod.Text) ||
                !decimal.TryParse(txtGross.Text, out gross) ||
                !decimal.TryParse(txtDeductions.Text, out ded))
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Select an employee and enter valid Period, Gross, and Deductions.";
                return;
            }

            btnCreate.Enabled = false;
            try
            {
                await ApiClient.PostAsync<object, object>(
                    string.Format("tenant/{0}/payroll", Session.CompanyId),
                    new { employeeId = emp.employeeId, payPeriod = txtPeriod.Text.Trim(), grossPay = gross, deductions = ded });

                await LoadPayrollAsync();
                lblStatus.Text = "Payroll entry created.";
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Save failed: " + ex.Message;
            }
            finally { btnCreate.Enabled = true; }
        }

        private async void btnMarkPaid_Click(object sender, EventArgs e)
        {
            if (gridPayroll.CurrentRow == null) return;
            var row = gridPayroll.CurrentRow.DataBoundItem as PayrollDto;
            if (row == null) return;

            btnMarkPaid.Enabled = false;
            try
            {
                await ApiClient.PutAsync<object, object>(
                    string.Format("tenant/{0}/payroll/{1}/pay", Session.CompanyId, row.payrollRecordId), new { });
                await LoadPayrollAsync();
                lblStatus.Text = "Marked Paid for " + row.employeeName;
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Failed: " + ex.Message;
            }
            finally { btnMarkPaid.Enabled = true; }
        }

        private class EmpItem { public int employeeId { get; set; } public string fullName { get; set; } public decimal baseSalary { get; set; } }
        private class PayrollDto
        {
            public int payrollRecordId { get; set; }
            public int employeeId { get; set; }
            public string employeeName { get; set; }
            public string payPeriod { get; set; }
            public decimal grossPay { get; set; }
            public decimal deductions { get; set; }
            public decimal netPay { get; set; }
            public string status { get; set; }
            public DateTime createdAt { get; set; }
        }
    }
}