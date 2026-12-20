using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmPayroll : Form
    {
        private List<PayrollDto> _allItems = new List<PayrollDto>();
        private string _searchQuery = string.Empty;
        private LinkLabel _lnkAddEmployee;

        public frmPayroll()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridPayroll);
            Theme.StylePrimaryButton(btnCreate);
            Theme.StyleDarkButton(btnMarkPaid);
            Theme.StyleSecondaryButton(btnEdit);
            Theme.StyleSecondaryButton(btnViewPayslip);
            Theme.MakeSearchable(cboEmployee);

            // Payroll needs employees, but the full Human Resource screen is a separate (Medium) module.
            // This link lets any plan with Payroll add the employees it needs.
            _lnkAddEmployee = new LinkLabel
            {
                AutoSize = true,
                Text = "+ New employee",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                LinkColor = Theme.WalnutBrown,
                ActiveLinkColor = Theme.CoffeeBrown,
                LinkBehavior = LinkBehavior.HoverUnderline,
                Cursor = Cursors.Hand,
                Location = new Point(104, 27)
            };
            _lnkAddEmployee.LinkClicked += async (s, e) => await AddEmployeeAsync();
            grpPayroll.Controls.Add(_lnkAddEmployee);
            _lnkAddEmployee.BringToFront();

            cboSchedule.SelectedIndex = 0; // Semi-Monthly
            txtPeriod.Text = DateTime.Today.ToString("yyyy-MM") + " (1st Half)";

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
                if (this.IsDisposed) return;
                cboEmployee.DataSource = emps;
                cboEmployee.DisplayMember = "fullName";
                cboEmployee.ValueMember = "employeeId";

                if (emps == null || emps.Count == 0)
                    lblBreakdownText.Text = "No employees yet. Click \"+ New employee\" above to add the first one.";
            }
            catch { }
        }

        private async Task AddEmployeeAsync()
        {
            string name, position;
            decimal salary;
            if (!PromptNewEmployee(out name, out position, out salary)) return;

            try
            {
                using (UiFeedback.ShowBusy(this, "Saving employee..."))
                {
                    await ApiClient.PostAsync<object, object>(
                        string.Format("tenant/{0}/employees", Session.CompanyId),
                        new { employeeCode = (string)null, fullName = name, position = position, baseSalary = salary, branchId = (int?)null });
                }

                await LoadEmployeesDropdownAsync();
                if (this.IsDisposed) return;

                for (int i = cboEmployee.Items.Count - 1; i >= 0; i--)
                {
                    var item = cboEmployee.Items[i] as EmpItem;
                    if (item != null && item.fullName == name) { cboEmployee.SelectedIndex = i; break; }
                }
                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Employee added: " + name;
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Could not add employee: " + ex.Message;
            }
        }

        // A small dialog (built in code) asking for the three things Payroll needs about an employee.
        private bool PromptNewEmployee(out string name, out string position, out decimal salary)
        {
            name = null; position = null; salary = 0m;
            string chosenName = null, chosenPosition = null;
            decimal chosenSalary = 0m;

            using (var dlg = new Form())
            {
                dlg.Text = "New Employee";
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.ShowInTaskbar = false;
                dlg.ClientSize = new Size(380, 268);
                dlg.BackColor = Theme.PearlWhite;

                var lblName = new Label { Text = "Full name", AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(24, 18) };
                var txtName = new TextBox { Font = Theme.BodyFont, Location = new Point(24, 38), Size = new Size(332, 26) };
                var lblPos = new Label { Text = "Position", AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(24, 76) };
                var txtPos = new TextBox { Font = Theme.BodyFont, Location = new Point(24, 96), Size = new Size(332, 26) };
                var lblSal = new Label { Text = "Monthly base salary (₱)", AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(24, 134) };
                var txtSal = new TextBox { Font = Theme.BodyFont, Location = new Point(24, 154), Size = new Size(332, 26) };
                var lblErr = new Label { AutoSize = false, Font = Theme.LabelFont, ForeColor = Theme.ErrorCrimson, Location = new Point(24, 188), Size = new Size(332, 20) };
                var btnOk = new Button { Text = "Save employee", Location = new Point(24, 216), Size = new Size(160, 38) };
                var btnCancel = new Button { Text = "Cancel", Location = new Point(196, 216), Size = new Size(160, 38), DialogResult = DialogResult.Cancel };
                Theme.StylePrimaryButton(btnOk);
                Theme.StyleSecondaryButton(btnCancel);

                btnOk.Click += (s, e) =>
                {
                    string n = txtName.Text.Trim();
                    string p = txtPos.Text.Trim();
                    decimal sal;
                    string raw = txtSal.Text.Replace(",", "").Replace("₱", "").Trim();
                    if (n.Length == 0 || p.Length == 0) { lblErr.Text = "Please enter the name and the position."; return; }
                    if (!decimal.TryParse(raw, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out sal) || sal <= 0m || sal > 1000000m)
                    { lblErr.Text = "Enter a monthly salary between 1 and 1,000,000."; return; }

                    chosenName = n; chosenPosition = p; chosenSalary = sal;
                    dlg.DialogResult = DialogResult.OK;
                };

                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnCancel;
                dlg.Controls.AddRange(new Control[] { lblName, txtName, lblPos, txtPos, lblSal, txtSal, lblErr, btnOk, btnCancel });

                if (dlg.ShowDialog(this) != DialogResult.OK) return false;
            }

            name = chosenName; position = chosenPosition; salary = chosenSalary;
            return true;
        }

        private void cboEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboEmployee.SelectedItem is EmpItem emp)
            {
                bool semi = cboSchedule.SelectedIndex == 0;
                txtBasic.Text = (semi ? emp.baseSalary / 2m : emp.baseSalary).ToString("0.00");
                UpdateLiveBreakdown();
            }
        }

        private void OnInputChanged(object sender, EventArgs e) => UpdateLiveBreakdown();

        private decimal ParseVal(TextBox tb)
        {
            decimal v;
            return decimal.TryParse(tb.Text, out v) && v >= 0 ? v : 0m;
        }

        private PhCalcResult CalculatePh2026(bool semi, decimal basic, decimal ot, decimal taxAllow, decimal nonTaxAllow, decimal absences, decimal loans)
        {
            decimal gross = Math.Max(0m, basic + ot + taxAllow + nonTaxAllow - absences);
            decimal monthlyBasicEq = semi ? basic * 2m : basic;
            decimal div = semi ? 2m : 1m;

            // 2026 SSS: 5% EE (MSC 5k - 35k), 10% ER + EC
            decimal msc = monthlyBasicEq <= 0m ? 0m : Math.Min(Math.Max(monthlyBasicEq, 5000m), 35000m);
            decimal sssEe = Math.Round((msc * 0.05m) / div, 2, MidpointRounding.AwayFromZero);
            decimal sssEr = Math.Round((msc * 0.10m + (msc >= 15000m ? 30m : 10m)) / div, 2, MidpointRounding.AwayFromZero);

            // PhilHealth: 2.5% EE (10k floor, 100k ceiling)
            decimal phBase = monthlyBasicEq <= 0m ? 0m : Math.Min(Math.Max(monthlyBasicEq, 10000m), 100000m);
            decimal phEe = Math.Round((phBase * 0.025m) / div, 2, MidpointRounding.AwayFromZero);

            // Pag-IBIG: 1% if <= 1,500 else 2% capped at 10k
            decimal pagBase = Math.Min(monthlyBasicEq, 10000m);
            decimal pagRate = monthlyBasicEq <= 1500m ? 0.01m : 0.02m;
            decimal pagEe = monthlyBasicEq <= 0m ? 0m : Math.Round((pagBase * pagRate) / div, 2, MidpointRounding.AwayFromZero);

            decimal taxable = Math.Max(0m, gross - (sssEe + phEe + pagEe) - nonTaxAllow);

            decimal mTax = semi ? taxable * 2m : taxable;
            decimal mWht = 0m;
            if (mTax > 666666.67m) mWht = 183541.67m + (mTax - 666666.67m) * 0.35m;
            else if (mTax > 166666.67m) mWht = 33541.67m + (mTax - 166666.67m) * 0.30m;
            else if (mTax > 66666.67m) mWht = 8541.67m + (mTax - 66666.67m) * 0.25m;
            else if (mTax > 33333.33m) mWht = 1875.00m + (mTax - 33333.33m) * 0.20m;
            else if (mTax > 20833.33m) mWht = (mTax - 20833.33m) * 0.15m;
            decimal wht = Math.Round(mWht / div, 2, MidpointRounding.AwayFromZero);

            decimal totalDed = sssEe + phEe + pagEe + wht + loans;
            decimal net = Math.Max(0m, gross - totalDed);

            return new PhCalcResult
            {
                Gross = gross,
                Sss = sssEe,
                SssEmployer = sssEr,
                PhilHealth = phEe,
                PagIbig = pagEe,
                TaxableIncome = taxable,
                WithholdingTax = wht,
                Loans = loans,
                TotalDeductions = totalDed,
                NetPay = net
            };
        }

        private void UpdateLiveBreakdown()
        {
            bool semi = cboSchedule.SelectedIndex == 0;
            var r = CalculatePh2026(semi, ParseVal(txtBasic), ParseVal(txtOt), ParseVal(txtTaxAllow),
                ParseVal(txtNonTaxAllow), ParseVal(txtAbsences), ParseVal(txtOtherDed));

            lblBreakdownText.Text = string.Format(
                "GROSS PAY:              ₱{0,10:N2}\r\n" +
                "-----------------------------------\r\n" +
                "SSS (5% EE):           -₱{1,10:N2}\r\n" +
                "PhilHealth (2.5%):     -₱{2,10:N2}\r\n" +
                "Pag-IBIG (2%):         -₱{3,10:N2}\r\n" +
                "Taxable Income:         ₱{4,10:N2}\r\n" +
                "BIR Withholding Tax:   -₱{5,10:N2}\r\n" +
                "Loans / Advances:      -₱{6,10:N2}\r\n" +
                "-----------------------------------\r\n" +
                "TOTAL DEDUCTIONS:      -₱{7,10:N2}\r\n" +
                "NET PAY (RELEASE):      ₱{8,10:N2}\r\n" +
                "(Employer SSS+EC Ref:   ₱{9,10:N2})",
                r.Gross, r.Sss, r.PhilHealth, r.PagIbig, r.TaxableIncome, r.WithholdingTax, r.Loans, r.TotalDeductions, r.NetPay, r.SssEmployer);
        }

        private async Task LoadPayrollAsync()
        {
            try
            {
                _allItems = await ApiClient.GetAsync<List<PayrollDto>>(
                    string.Format("tenant/{0}/payroll", Session.CompanyId)) ?? new List<PayrollDto>();
                if (this.IsDisposed) return;
                BindGrid();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("{0} payroll record(s) loaded.", _allItems.Count);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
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
            string[] hidden = { "payrollRecordId", "employeeId", "position", "overtimeHolidayPay", "taxableAllowances", "nonTaxableAllowances", "absencesTardiness", "taxableIncome", "otherDeductions", "createdAt" };
            foreach (var h in hidden)
                if (gridPayroll.Columns[h] != null) gridPayroll.Columns[h].Visible = false;

            if (gridPayroll.Columns["employeeName"] != null) gridPayroll.Columns["employeeName"].HeaderText = "Employee";
            if (gridPayroll.Columns["payPeriod"] != null) gridPayroll.Columns["payPeriod"].HeaderText = "Period";
            if (gridPayroll.Columns["paySchedule"] != null) gridPayroll.Columns["paySchedule"].HeaderText = "Schedule";
            if (gridPayroll.Columns["basicPay"] != null) { gridPayroll.Columns["basicPay"].HeaderText = "Basic"; gridPayroll.Columns["basicPay"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (gridPayroll.Columns["grossPay"] != null) { gridPayroll.Columns["grossPay"].HeaderText = "Gross"; gridPayroll.Columns["grossPay"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (gridPayroll.Columns["sssContribution"] != null) { gridPayroll.Columns["sssContribution"].HeaderText = "SSS"; gridPayroll.Columns["sssContribution"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (gridPayroll.Columns["philHealthContribution"] != null) { gridPayroll.Columns["philHealthContribution"].HeaderText = "PhilHealth"; gridPayroll.Columns["philHealthContribution"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (gridPayroll.Columns["pagIbigContribution"] != null) { gridPayroll.Columns["pagIbigContribution"].HeaderText = "Pag-IBIG"; gridPayroll.Columns["pagIbigContribution"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (gridPayroll.Columns["withholdingTax"] != null) { gridPayroll.Columns["withholdingTax"].HeaderText = "WHT Tax"; gridPayroll.Columns["withholdingTax"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (gridPayroll.Columns["deductions"] != null) { gridPayroll.Columns["deductions"].HeaderText = "Total Ded."; gridPayroll.Columns["deductions"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (gridPayroll.Columns["netPay"] != null) { gridPayroll.Columns["netPay"].HeaderText = "Net Pay"; gridPayroll.Columns["netPay"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (gridPayroll.Columns["status"] != null) gridPayroll.Columns["status"].HeaderText = "Status";
        }

        private async void btnCreate_Click(object sender, EventArgs e)
        {
            if (!(cboEmployee.SelectedItem is EmpItem emp) || string.IsNullOrWhiteSpace(txtPeriod.Text))
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = cboEmployee.Items.Count == 0
                    ? "Add an employee first (click \"+ New employee\")."
                    : "Select an employee and enter a Pay Period.";
                return;
            }

            bool semi = cboSchedule.SelectedIndex == 0;
            var calc = CalculatePh2026(semi, ParseVal(txtBasic), ParseVal(txtOt), ParseVal(txtTaxAllow),
                ParseVal(txtNonTaxAllow), ParseVal(txtAbsences), ParseVal(txtOtherDed));

            if (!Theme.Confirm(string.Format("Create payroll for '{0}'?\nGross: ₱{1:N2}  |  Total Deductions: ₱{2:N2}  |  Net Pay: ₱{3:N2}",
                emp.fullName, calc.Gross, calc.TotalDeductions, calc.NetPay), "Confirm Create Payroll"))
                return;

            btnCreate.Enabled = false;
            try
            {
                using (UiFeedback.ShowBusy(this, "Saving PH payroll calculation..."))
                {
                    await ApiClient.PostAsync<object, object>(
                        string.Format("tenant/{0}/payroll", Session.CompanyId),
                        new
                        {
                            employeeId = emp.employeeId,
                            payPeriod = txtPeriod.Text.Trim(),
                            paySchedule = cboSchedule.SelectedItem.ToString(),
                            basicPay = ParseVal(txtBasic),
                            overtimeHolidayPay = ParseVal(txtOt),
                            taxableAllowances = ParseVal(txtTaxAllow),
                            nonTaxableAllowances = ParseVal(txtNonTaxAllow),
                            absencesTardiness = ParseVal(txtAbsences),
                            otherDeductions = ParseVal(txtOtherDed)
                        });
                    await LoadPayrollAsync();
                }
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "✓ Payroll entry created.";
                UiFeedback.ShowToast(this, "Payroll entry created for " + emp.fullName, ToastType.Success);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Save failed: " + ex.Message;
                UiFeedback.ShowToast(this, "Save failed: " + ex.Message, ToastType.Error);
            }
            finally { if (!this.IsDisposed) btnCreate.Enabled = true; }
        }

        private async void btnMarkPaid_Click(object sender, EventArgs e)
        {
            if (!(gridPayroll.CurrentRow?.DataBoundItem is PayrollDto row)) return;
            if (!Theme.Confirm(string.Format("Mark payroll for '{0}' (Net: ₱{1:N2}) as Paid?", row.employeeName, row.netPay), "Confirm Mark Paid"))
                return;

            btnMarkPaid.Enabled = false;
            try
            {
                using (UiFeedback.ShowBusy(this, "Marking payroll paid..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("tenant/{0}/payroll/{1}/pay", Session.CompanyId, row.payrollRecordId), new { });
                    await LoadPayrollAsync();
                }
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "✓ Marked Paid for " + row.employeeName;
                UiFeedback.ShowToast(this, "Marked Paid: " + row.employeeName, ToastType.Success);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Failed: " + ex.Message;
            }
            finally { if (!this.IsDisposed) btnMarkPaid.Enabled = true; }
        }

        private void btnViewPayslip_Click(object sender, EventArgs e)
        {
            if (!(gridPayroll.CurrentRow?.DataBoundItem is PayrollDto row))
            {
                MessageBox.Show("Select a payroll row first.", "View Payslip", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dlg = new Form())
            {
                dlg.Text = "PH Payslip Breakdown — " + row.employeeName;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.BackColor = Theme.PearlWhite;
                dlg.ClientSize = new Size(460, 460);

                var hdr = new Panel { BackColor = Theme.Espresso, Dock = DockStyle.Top, Height = 58 };
                var lblTitle = new Label
                {
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                    ForeColor = Theme.LightHoney,
                    Padding = new Padding(14, 6, 14, 6),
                    Text = string.Format("{0} ({1})\n{2}  •  {3}  •  Status: {4}",
                        row.employeeName, row.position ?? "Employee", row.payPeriod, row.paySchedule, row.status)
                };
                hdr.Controls.Add(lblTitle);

                var lblBody = new Label
                {
                    AutoSize = false,
                    Font = new Font("Consolas", 10F, FontStyle.Bold),
                    ForeColor = Theme.Espresso,
                    Location = new Point(18, 70),
                    Size = new Size(424, 330),
                    Text = string.Format(
                        "EARNINGS\r\n" +
                        "  Basic Pay:                 ₱{0,10:N2}\r\n" +
                        "  OT / Night / Holiday Pay:  ₱{1,10:N2}\r\n" +
                        "  Taxable Allowances:        ₱{2,10:N2}\r\n" +
                        "  De Minimis (Non-Taxable):  ₱{3,10:N2}\r\n" +
                        "  Less Absences / Late:     -₱{4,10:N2}\r\n" +
                        "  GROSS PAY:                 ₱{5,10:N2}\r\n\r\n" +
                        "MANDATORY GOV'T & TAX DEDUCTIONS\r\n" +
                        "  SSS (5% EE Share):        -₱{6,10:N2}\r\n" +
                        "  PhilHealth (2.5% EE):     -₱{7,10:N2}\r\n" +
                        "  Pag-IBIG (2% EE):         -₱{8,10:N2}\r\n" +
                        "  Taxable Income:            ₱{9,10:N2}\r\n" +
                        "  BIR Withholding Tax:      -₱{10,10:N2}\r\n" +
                        "  Loans / Cash Advances:    -₱{11,10:N2}\r\n" +
                        "----------------------------------------\r\n" +
                        "  TOTAL DEDUCTIONS:         -₱{12,10:N2}\r\n" +
                        "  NET PAY RELEASED:          ₱{13,10:N2}",
                        row.basicPay, row.overtimeHolidayPay, row.taxableAllowances, row.nonTaxableAllowances,
                        row.absencesTardiness, row.grossPay, row.sssContribution, row.philHealthContribution,
                        row.pagIbigContribution, row.taxableIncome, row.withholdingTax, row.otherDeductions,
                        row.deductions, row.netPay)
                };

                var btnClose = new Button { DialogResult = DialogResult.OK, Location = new Point(320, 410), Size = new Size(118, 36), Text = "Close" };
                Theme.StyleDarkButton(btnClose);

                dlg.Controls.AddRange(new Control[] { hdr, lblBody, btnClose });
                dlg.AcceptButton = btnClose;
                dlg.ShowDialog(this);
            }
        }

        private async void btnEdit_Click(object sender, EventArgs e) => await EditSelectedPayrollAsync();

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
                dlg.ClientSize = new Size(440, 340);

                var lblP = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(18, 14), Text = "Pay Period" };
                var txtP = new TextBox { Font = Theme.BodyFont, Location = new Point(18, 34), Size = new Size(180, 25), Text = row.payPeriod };

                var lblSch = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(210, 14), Text = "Schedule" };
                var cboSch = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.BodyFont, Location = new Point(210, 34), Size = new Size(115, 25) };
                cboSch.Items.AddRange(new object[] { "Semi-Monthly", "Monthly" });
                cboSch.SelectedIndex = string.Equals(row.paySchedule, "Monthly", StringComparison.OrdinalIgnoreCase) ? 1 : 0;

                var lblS = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(334, 14), Text = "Status" };
                var cboS = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.BodyFont, Location = new Point(334, 34), Size = new Size(88, 25) };
                cboS.Items.AddRange(new object[] { "Pending", "Paid" });
                cboS.SelectedIndex = string.Equals(row.status, "Paid", StringComparison.OrdinalIgnoreCase) ? 1 : 0;

                var lblB = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(18, 72), Text = "Basic Pay" };
                var txtB = new TextBox { Font = Theme.BodyFont, Location = new Point(18, 92), Size = new Size(125, 25), Text = row.basicPay.ToString("0.00") };

                var lblO = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(156, 72), Text = "OT / Holiday" };
                var txtO = new TextBox { Font = Theme.BodyFont, Location = new Point(156, 92), Size = new Size(125, 25), Text = row.overtimeHolidayPay.ToString("0.00") };

                var lblTA = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(294, 72), Text = "Taxable Allow." };
                var txtTA = new TextBox { Font = Theme.BodyFont, Location = new Point(294, 92), Size = new Size(128, 25), Text = row.taxableAllowances.ToString("0.00") };

                var lblNT = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(18, 130), Text = "De Minimis Allow." };
                var txtNT = new TextBox { Font = Theme.BodyFont, Location = new Point(18, 150), Size = new Size(125, 25), Text = row.nonTaxableAllowances.ToString("0.00") };

                var lblAb = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(156, 130), Text = "Absences / Late" };
                var txtAb = new TextBox { Font = Theme.BodyFont, Location = new Point(156, 150), Size = new Size(125, 25), Text = row.absencesTardiness.ToString("0.00") };

                var lblLo = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(294, 130), Text = "Loans / Advances" };
                var txtLo = new TextBox { Font = Theme.BodyFont, Location = new Point(294, 150), Size = new Size(128, 25), Text = row.otherDeductions.ToString("0.00") };

                var lblNote = new Label { AutoSize = false, Font = Theme.SmallFont, ForeColor = Theme.WalnutBrown, Location = new Point(18, 192), Size = new Size(404, 48), Text = "SSS (5%), PhilHealth (2.5%), Pag-IBIG (2%), and BIR Withholding Tax will be recalculated automatically upon saving." };

                var btnCancel = new Button { DialogResult = DialogResult.Cancel, Location = new Point(206, 278), Size = new Size(96, 36), Text = "Cancel" };
                Theme.StyleSecondaryButton(btnCancel);
                var btnOk = new Button { DialogResult = DialogResult.OK, Location = new Point(314, 278), Size = new Size(108, 36), Text = "Save & Recalc" };
                Theme.StylePrimaryButton(btnOk);

                dlg.Controls.AddRange(new Control[] { lblP, txtP, lblSch, cboSch, lblS, cboS, lblB, txtB, lblO, txtO, lblTA, txtTA, lblNT, txtNT, lblAb, txtAb, lblLo, txtLo, lblNote, btnCancel, btnOk });
                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                decimal b = ParseVal(txtB), o = ParseVal(txtO), ta = ParseVal(txtTA), nt = ParseVal(txtNT), ab = ParseVal(txtAb), lo = ParseVal(txtLo);
                if (string.IsNullOrWhiteSpace(txtP.Text)) { MessageBox.Show("Pay Period is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                if (!Theme.Confirm("Recalculate PH taxes & save payroll changes for " + row.employeeName + "?", "Confirm Edit Payroll")) return;

                try
                {
                    using (UiFeedback.ShowBusy(this, "Recalculating & updating payroll..."))
                    {
                        await ApiClient.PutAsync<object, object>(
                            string.Format("tenant/{0}/payroll/{1}", Session.CompanyId, row.payrollRecordId),
                            new
                            {
                                payPeriod = txtP.Text.Trim(),
                                paySchedule = cboSch.SelectedItem.ToString(),
                                basicPay = b,
                                overtimeHolidayPay = o,
                                taxableAllowances = ta,
                                nonTaxableAllowances = nt,
                                absencesTardiness = ab,
                                otherDeductions = lo,
                                status = cboS.SelectedItem.ToString()
                            });
                        await LoadPayrollAsync();
                    }
                    UiFeedback.ShowToast(this, "Payroll updated & recalculated.", ToastType.Success);
                }
                catch (Exception ex)
                {
                    UiFeedback.ShowToast(this, "Update failed: " + ex.Message, ToastType.Error);
                }
            }
        }

        private class EmpItem { public int employeeId { get; set; } public string fullName { get; set; } public decimal baseSalary { get; set; } }
        private class PhCalcResult
        {
            public decimal Gross { get; set; }
            public decimal Sss { get; set; }
            public decimal SssEmployer { get; set; }
            public decimal PhilHealth { get; set; }
            public decimal PagIbig { get; set; }
            public decimal TaxableIncome { get; set; }
            public decimal WithholdingTax { get; set; }
            public decimal Loans { get; set; }
            public decimal TotalDeductions { get; set; }
            public decimal NetPay { get; set; }
        }
        private class PayrollDto
        {
            public int payrollRecordId { get; set; }
            public int employeeId { get; set; }
            public string employeeName { get; set; }
            public string position { get; set; }
            public string payPeriod { get; set; }
            public string paySchedule { get; set; }
            public decimal basicPay { get; set; }
            public decimal overtimeHolidayPay { get; set; }
            public decimal taxableAllowances { get; set; }
            public decimal nonTaxableAllowances { get; set; }
            public decimal absencesTardiness { get; set; }
            public decimal grossPay { get; set; }
            public decimal sssContribution { get; set; }
            public decimal philHealthContribution { get; set; }
            public decimal pagIbigContribution { get; set; }
            public decimal taxableIncome { get; set; }
            public decimal withholdingTax { get; set; }
            public decimal otherDeductions { get; set; }
            public decimal deductions { get; set; }
            public decimal netPay { get; set; }
            public string status { get; set; }
            public DateTime createdAt { get; set; }
        }
    }
}