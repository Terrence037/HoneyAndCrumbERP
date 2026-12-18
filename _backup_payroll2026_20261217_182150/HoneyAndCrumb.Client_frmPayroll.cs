using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmPayroll : Form
    {
        private List<PayrollDto> _allItems = new List<PayrollDto>();
        private string _searchQuery = string.Empty;

        public frmPayroll()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridPayroll);
            Theme.StylePrimaryButton(btnCreate);
            Theme.StyleDarkButton(btnMarkPaid);
            Theme.MakeSearchable(cboEmployee);
            var btnEditPayroll = new Button
            {
                Location = new System.Drawing.Point(408, 160),
                Size = new System.Drawing.Size(185, 38),
                Text = "Edit Selected Payroll"
            };
            Theme.StyleSecondaryButton(btnEditPayroll);
            btnEditPayroll.Click += async (s, e) => await EditSelectedPayrollAsync();
            grpPayroll.Controls.Add(btnEditPayroll);
            txtPeriod.Text = DateTime.Today.ToString("yyyy-MM");

            btnCreate.Text = "Create Payroll Entry";
            btnMarkPaid.Text = "Mark Selected Paid";

            var btnPhDeduct = new Button
            {
                Location = new System.Drawing.Point(378, 108),
                Size = new System.Drawing.Size(195, 34),
                Text = "Compute PH Tax & Gov't"
            };
            Theme.StyleSecondaryButton(btnPhDeduct);
            btnPhDeduct.Click += (s, e) => ComputePhDeductions();
            grpPayroll.Controls.Add(btnPhDeduct);

            Theme.AddSearchBar(this, gridPayroll, "Search Payroll:", q =>
            {
                _searchQuery = q;
                BindGrid();
            });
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
                _allItems = await ApiClient.GetAsync<List<PayrollDto>>(
                    string.Format("tenant/{0}/payroll", Session.CompanyId)) ?? new List<PayrollDto>();
                BindGrid();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("{0} payroll record(s) loaded.", _allItems.Count);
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
                : _allItems.Where(p =>
                    (p.employeeName ?? "").ToLowerInvariant().Contains(q) ||
                    (p.payPeriod ?? "").ToLowerInvariant().Contains(q) ||
                    (p.status ?? "").ToLowerInvariant().Contains(q)).ToList();

            gridPayroll.DataSource = rows;
            if (gridPayroll.Columns["payrollRecordId"] != null) gridPayroll.Columns["payrollRecordId"].HeaderText = "ID";
            if (gridPayroll.Columns["employeeId"] != null) gridPayroll.Columns["employeeId"].Visible = false;
            if (gridPayroll.Columns["employeeName"] != null) gridPayroll.Columns["employeeName"].HeaderText = "Employee";
            if (gridPayroll.Columns["payPeriod"] != null) gridPayroll.Columns["payPeriod"].HeaderText = "Period";
            if (gridPayroll.Columns["grossPay"] != null) { gridPayroll.Columns["grossPay"].HeaderText = "Gross"; gridPayroll.Columns["grossPay"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (gridPayroll.Columns["deductions"] != null) { gridPayroll.Columns["deductions"].HeaderText = "Deductions"; gridPayroll.Columns["deductions"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (gridPayroll.Columns["netPay"] != null) { gridPayroll.Columns["netPay"].HeaderText = "Net Pay"; gridPayroll.Columns["netPay"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (gridPayroll.Columns["status"] != null) gridPayroll.Columns["status"].HeaderText = "Status";
            if (gridPayroll.Columns["createdAt"] != null) gridPayroll.Columns["createdAt"].Visible = false;
        }

        private async void btnCreate_Click(object sender, EventArgs e)
        {
            decimal gross, ded;
            if (!(cboEmployee.SelectedItem is EmpItem emp) ||
                string.IsNullOrWhiteSpace(txtPeriod.Text) ||
                !decimal.TryParse(txtGross.Text, out gross) || gross < 0 ||
                !decimal.TryParse(txtDeductions.Text, out ded) || ded < 0)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Select an employee and enter valid Period, Gross, and Deductions.";
                return;
            }

            if (!Theme.Confirm(string.Format("Create payroll entry for '{0}' (Net: ₱{1:N2})?", emp.fullName, gross - ded), "Confirm Create Payroll"))
                return;

            btnCreate.Enabled = false;
            try
            {
                await ApiClient.PostAsync<object, object>(
                    string.Format("tenant/{0}/payroll", Session.CompanyId),
                    new { employeeId = emp.employeeId, payPeriod = txtPeriod.Text.Trim(), grossPay = gross, deductions = ded });

                await LoadPayrollAsync();
                lblStatus.ForeColor = Theme.SuccessGreen;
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
            if (!(gridPayroll.CurrentRow?.DataBoundItem is PayrollDto row)) return;
            if (!Theme.Confirm(string.Format("Mark payroll for '{0}' (₱{1:N2}) as Paid?", row.employeeName, row.netPay), "Confirm Mark Paid"))
                return;

            btnMarkPaid.Enabled = false;
            try
            {
                await ApiClient.PutAsync<object, object>(
                    string.Format("tenant/{0}/payroll/{1}/pay", Session.CompanyId, row.payrollRecordId), new { });
                await LoadPayrollAsync();
                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Marked Paid for " + row.employeeName;
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Failed: " + ex.Message;
            }
            finally { btnMarkPaid.Enabled = true; }
        }
        private void ComputePhDeductions()
        {
            decimal gross;
            if (!decimal.TryParse(txtGross.Text, out gross) || gross <= 0)
            {
                MessageBox.Show("Enter a positive Gross Pay first.", "Compute PH Deductions",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // PH Statutory Employee Shares (Monthly basis)
            decimal sss = Math.Round(Math.Min(Math.Max(gross, 4000m), 30000m) * 0.045m, 2);
            decimal philHealth = Math.Round(Math.Min(Math.Max(gross, 10000m), 100000m) * 0.025m, 2);
            decimal pagIbig = Math.Round(Math.Min(gross, 10000m) * 0.02m, 2);

            decimal taxable = Math.Max(0m, gross - (sss + philHealth + pagIbig));
            decimal wht = 0m;
            if (taxable > 166666.67m) wht = 33541.67m + (taxable - 166666.67m) * 0.30m;
            else if (taxable > 66666.67m) wht = 8541.67m + (taxable - 66666.67m) * 0.25m;
            else if (taxable > 33333.33m) wht = 1875.00m + (taxable - 33333.33m) * 0.20m;
            else if (taxable > 20833.33m) wht = (taxable - 20833.33m) * 0.15m;
            wht = Math.Round(wht, 2);

            decimal totalDed = sss + philHealth + pagIbig + wht;
            txtDeductions.Text = totalDed.ToString("0.00");

            lblStatus.ForeColor = Theme.WalnutBrown;
            lblStatus.Text = string.Format("PH Deductions — SSS: ₱{0:N2} | PhilHealth: ₱{1:N2} | Pag-IBIG: ₱{2:N2} | TRAIN Tax: ₱{3:N2}",
                sss, philHealth, pagIbig, wht);
            UiFeedback.ShowToast(this, string.Format("Computed PH Deductions: ₱{0:N2}", totalDed), ToastType.Info);
        }
        private async Task EditSelectedPayrollAsync()
        {
            if (!(gridPayroll.CurrentRow?.DataBoundItem is PayrollDto row))
            {
                MessageBox.Show("Select a payroll entry first.", "Edit Payroll", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!await frmAccessCodeModal.AuthorizeManagerOrAdminAsync(this, "edit payroll for " + row.employeeName))
                return;

            using (var dlg = new Form())
            {
                dlg.Text = "Edit Payroll — " + row.employeeName;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.BackColor = Theme.PearlWhite;
                dlg.ClientSize = new System.Drawing.Size(400, 270);

                var lblP = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new System.Drawing.Point(18, 16), Text = "Pay Period" };
                var txtP = new TextBox { Font = Theme.BodyFont, Location = new System.Drawing.Point(18, 36), Size = new System.Drawing.Size(210, 25), Text = row.payPeriod };

                var lblS = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new System.Drawing.Point(242, 16), Text = "Status" };
                var cboS = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.BodyFont, Location = new System.Drawing.Point(242, 36), Size = new System.Drawing.Size(135, 25) };
                cboS.Items.AddRange(new object[] { "Pending", "Paid" });
                cboS.SelectedIndex = string.Equals(row.status, "Paid", StringComparison.OrdinalIgnoreCase) ? 1 : 0;

                var lblG = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new System.Drawing.Point(18, 76), Text = "Gross Pay (₱)" };
                var txtG = new TextBox { Font = Theme.BodyFont, Location = new System.Drawing.Point(18, 96), Size = new System.Drawing.Size(170, 25), Text = row.grossPay.ToString("0.00") };

                var lblD = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new System.Drawing.Point(206, 76), Text = "Deductions (₱)" };
                var txtD = new TextBox { Font = Theme.BodyFont, Location = new System.Drawing.Point(206, 96), Size = new System.Drawing.Size(170, 25), Text = row.deductions.ToString("0.00") };

                var btnCancel = new Button { DialogResult = DialogResult.Cancel, Location = new System.Drawing.Point(164, 212), Size = new System.Drawing.Size(96, 36), Text = "Cancel" };
                Theme.StyleSecondaryButton(btnCancel);

                var btnOk = new Button { DialogResult = DialogResult.OK, Location = new System.Drawing.Point(272, 212), Size = new System.Drawing.Size(104, 36), Text = "Save" };
                Theme.StylePrimaryButton(btnOk);

                dlg.Controls.AddRange(new Control[] { lblP, txtP, lblS, cboS, lblG, txtG, lblD, txtD, btnCancel, btnOk });
                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                decimal gross, ded;
                if (string.IsNullOrWhiteSpace(txtP.Text) || !decimal.TryParse(txtG.Text, out gross) || !decimal.TryParse(txtD.Text, out ded) || gross < 0 || ded < 0 || ded > gross)
                {
                    MessageBox.Show("Invalid Period, Gross Pay, or Deductions.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!Theme.Confirm(string.Format("Save payroll changes for {0} (Net: ₱{1:N2})?", row.employeeName, gross - ded), "Confirm Edit Payroll"))
                    return;

                try
                {
                    using (UiFeedback.ShowBusy(this, "Updating payroll..."))
                    {
                        await ApiClient.PutAsync<object, object>(
                            string.Format("tenant/{0}/payroll/{1}", Session.CompanyId, row.payrollRecordId),
                            new { payPeriod = txtP.Text.Trim(), grossPay = gross, deductions = ded, status = cboS.SelectedItem.ToString() });
                        await LoadPayrollAsync();
                    }
                    UiFeedback.ShowToast(this, "Payroll updated.", ToastType.Success);
                }
                catch (Exception ex)
                {
                    UiFeedback.ShowToast(this, "Update failed: " + ex.Message, ToastType.Error);
                }
            }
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