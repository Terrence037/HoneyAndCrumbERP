using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmHR : Form
    {
        private List<EmployeeDto> _allItems = new List<EmployeeDto>();
        private List<BranchItem> _branches = new List<BranchItem>();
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

            var btnEdit = new Button
            {
                Location = new Point(456, 160),
                Size = new Size(170, 38),
                Text = "Edit / Assign Branch"
            };
            Theme.StyleDarkButton(btnEdit);
            btnEdit.Click += async (s, e) => await EditSelectedAsync();
            grpDetails.Controls.Add(btnEdit);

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
                if (this.IsDisposed) return;
                _branches = new List<BranchItem> { new BranchItem { branchId = 0, branchName = "(Main Bakery)" } };
                if (branches != null) _branches.AddRange(branches);
                cboBranch.DataSource = new List<BranchItem>(_branches);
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
                if (this.IsDisposed) return;
                BindGrid();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("{0} employee(s) loaded.", _allItems.Count);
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
            if (gridEmployees.Columns["branchName"] != null) gridEmployees.Columns["branchName"].HeaderText = "Assigned Branch";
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

                using (UiFeedback.ShowBusy(this, "Saving employee..."))
                {
                    await ApiClient.PostAsync<object, object>(
                        string.Format("tenant/{0}/employees", Session.CompanyId),
                        new { employeeCode = "", fullName = txtName.Text.Trim(), position = txtPosition.Text.Trim(), baseSalary = salary, branchId = branchId });

                    txtCode.Text = "Auto-generated";
                    txtName.Clear(); txtPosition.Clear(); txtSalary.Clear();
                    await LoadEmployeesAsync();
                }
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Employee saved with auto-generated code.";
                UiFeedback.ShowToast(this, "Employee added.", ToastType.Success);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Save failed: " + ex.Message;
            }
            finally { if (!this.IsDisposed) btnSave.Enabled = true; }
        }

        private async Task EditSelectedAsync()
        {
            if (!(gridEmployees.CurrentRow?.DataBoundItem is EmployeeDto item))
            {
                MessageBox.Show("Select an employee row first.", "Edit Employee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!await frmAccessCodeModal.AuthorizeManagerOrAdminAsync(this, "edit employee " + item.fullName))
                return;

            using (var dlg = new Form())
            {
                dlg.Text = "Edit Employee & Assign Branch - " + item.employeeCode;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.BackColor = Theme.PearlWhite;
                dlg.ClientSize = new Size(440, 290);

                var lblN = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(18, 16), Text = "Full Name" };
                var txtN = new TextBox { Font = Theme.BodyFont, Location = new Point(18, 36), Size = new Size(400, 25), Text = item.fullName };

                var lblPos = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(18, 72), Text = "Position" };
                var txtPos = new TextBox { Font = Theme.BodyFont, Location = new Point(18, 92), Size = new Size(210, 25), Text = item.position };

                var lblSal = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(242, 72), Text = "Base Salary (₱)" };
                var txtSal = new TextBox { Font = Theme.BodyFont, Location = new Point(242, 92), Size = new Size(176, 25), Text = item.baseSalary.ToString("0.00") };

                var lblBr = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(18, 128), Text = "Assigned Branch" };
                var cboBr = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.BodyFont, Location = new Point(18, 148), Size = new Size(400, 25) };
                cboBr.DataSource = new List<BranchItem>(_branches);
                cboBr.DisplayMember = "branchName";
                cboBr.ValueMember = "branchId";
                cboBr.SelectedValue = item.branchId ?? 0;

                var btnCancel = new Button { DialogResult = DialogResult.Cancel, Location = new Point(206, 232), Size = new Size(96, 36), Text = "Cancel" };
                Theme.StyleSecondaryButton(btnCancel);
                var btnOk = new Button { DialogResult = DialogResult.OK, Location = new Point(314, 232), Size = new Size(104, 36), Text = "Save" };
                Theme.StylePrimaryButton(btnOk);

                dlg.Controls.AddRange(new Control[] { lblN, txtN, lblPos, txtPos, lblSal, txtSal, lblBr, cboBr, btnCancel, btnOk });
                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                decimal salary;
                if (string.IsNullOrWhiteSpace(txtN.Text) || !decimal.TryParse(txtSal.Text, out salary) || salary < 0)
                {
                    MessageBox.Show("Enter a valid Full Name and Base Salary.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!Theme.Confirm("Save employee & branch assignment changes?", "Confirm Edit Employee")) return;

                int? branchId = (cboBr.SelectedItem is BranchItem selB && selB.branchId > 0) ? (int?)selB.branchId : null;
                try
                {
                    using (UiFeedback.ShowBusy(this, "Updating employee..."))
                    {
                        await ApiClient.PutAsync<object, object>(
                            string.Format("tenant/{0}/employees/{1}", Session.CompanyId, item.employeeId),
                            new { fullName = txtN.Text.Trim(), position = txtPos.Text.Trim(), baseSalary = salary, branchId = branchId });
                        await LoadEmployeesAsync();
                    }
                    UiFeedback.ShowToast(this, "Employee updated.", ToastType.Success);
                }
                catch (Exception ex)
                {
                    UiFeedback.ShowToast(this, "Update failed: " + ex.Message, ToastType.Error);
                }
            }
        }

        private async void btnArchive_Click(object sender, EventArgs e)
        {
            if (!(gridEmployees.CurrentRow?.DataBoundItem is EmployeeDto item)) return;
            if (!Theme.Confirm(string.Format("Archive employee '{0}'?", item.fullName), "Confirm Archive")) return;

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
                UiFeedback.ShowToast(this, "Archive failed: " + ex.Message, ToastType.Error);
            }
        }

        private async void btnRestore_Click(object sender, EventArgs e)
        {
            if (!(gridEmployees.CurrentRow?.DataBoundItem is EmployeeDto item)) return;
            if (!Theme.Confirm(string.Format("Restore employee '{0}'?", item.fullName), "Confirm Restore")) return;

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