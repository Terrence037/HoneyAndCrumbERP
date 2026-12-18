using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmBranches : Form
    {
        private List<BranchDto> _allItems = new List<BranchDto>();
        private string _searchQuery = string.Empty;

        public frmBranches()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridRecords);
            Theme.StyleSecondaryButton(btnAdd);
            Theme.StylePrimaryButton(btnSave);
            Theme.StyleDangerButton(btnArchive);
            Theme.StyleSecondaryButton(btnRestore);

            btnAdd.Text = "New Branch";
            btnSave.Text = "Add Branch";
            btnArchive.Text = "Archive Selected";
            btnRestore.Text = "Restore Selected";

            Theme.AddSearchBar(this, gridRecords, "Search Branches:", q =>
            {
                _searchQuery = q;
                BindGrid();
            });
        }

        private async void frmBranches_Load(object sender, EventArgs e) => await LoadBranchesAsync();
        private async void chkShowArchived_CheckedChanged(object sender, EventArgs e) => await LoadBranchesAsync();

        private async Task LoadBranchesAsync()
        {
            try
            {
                string url = string.Format("tenant/{0}/branches?includeArchived={1}",
                    Session.CompanyId, chkShowArchived.Checked);
                _allItems = await ApiClient.GetAsync<List<BranchDto>>(url) ?? new List<BranchDto>();
                BindGrid();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("{0} branch(es) loaded.", _allItems.Count);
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
                : _allItems.Where(b =>
                    (b.branchCode ?? "").ToLowerInvariant().Contains(q) ||
                    (b.branchName ?? "").ToLowerInvariant().Contains(q) ||
                    (b.address ?? "").ToLowerInvariant().Contains(q)).ToList();

            gridRecords.DataSource = rows;
            if (gridRecords.Columns["branchId"] != null) gridRecords.Columns["branchId"].HeaderText = "ID";
            if (gridRecords.Columns["branchCode"] != null) gridRecords.Columns["branchCode"].HeaderText = "Code";
            if (gridRecords.Columns["branchName"] != null) gridRecords.Columns["branchName"].HeaderText = "Branch Name";
            if (gridRecords.Columns["address"] != null) gridRecords.Columns["address"].HeaderText = "Address";
            if (gridRecords.Columns["contactNumber"] != null) gridRecords.Columns["contactNumber"].HeaderText = "Contact #";
            if (gridRecords.Columns["isActive"] != null) gridRecords.Columns["isActive"].HeaderText = "Active";
            if (gridRecords.Columns["archivedAt"] != null) { gridRecords.Columns["archivedAt"].HeaderText = "Archived At"; gridRecords.Columns["archivedAt"].DefaultCellStyle.Format = "MMM dd, yyyy"; }
            if (gridRecords.Columns["createdAt"] != null) gridRecords.Columns["createdAt"].Visible = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtCode.Text = "Auto-generated";
            txtName.Clear(); txtPhone.Clear(); txtAddress.Clear();
            txtName.Focus();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Branch Name is required.";
                return;
            }

            if (!Theme.Confirm(string.Format("Add branch '{0}'?", txtName.Text.Trim()), "Confirm Add Branch"))
                return;

            btnSave.Enabled = false;
            try
            {
                await ApiClient.PostAsync<object, object>(
                    string.Format("tenant/{0}/branches", Session.CompanyId),
                    new { branchCode = "", branchName = txtName.Text.Trim(), address = txtAddress.Text.Trim(), contactNumber = txtPhone.Text.Trim() });

                btnAdd_Click(null, EventArgs.Empty);
                await LoadBranchesAsync();
                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Branch saved with auto-generated code.";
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
            if (!(gridRecords.CurrentRow?.DataBoundItem is BranchDto item)) return;
            if (!Theme.Confirm(string.Format("Archive branch '{0}'?", item.branchName), "Confirm Archive"))
                return;

            try
            {
                using (UiFeedback.ShowBusy(this, "Archiving branch..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("tenant/{0}/branches/{1}/archive", Session.CompanyId, item.branchId), new { });
                    await LoadBranchesAsync();
                }
                if (this.IsDisposed) return;

                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Archived " + item.branchCode;
                UiFeedback.ShowToast(this, string.Format("Archived {0}.", item.branchName), ToastType.Info);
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
            if (!(gridRecords.CurrentRow?.DataBoundItem is BranchDto item)) return;
            if (!Theme.Confirm(string.Format("Restore branch '{0}'?", item.branchName), "Confirm Restore"))
                return;

            try
            {
                using (UiFeedback.ShowBusy(this, "Restoring branch..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("tenant/{0}/branches/{1}/restore", Session.CompanyId, item.branchId), new { });
                    await LoadBranchesAsync();
                }
                if (this.IsDisposed) return;

                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Restored " + item.branchCode;
                UiFeedback.ShowToast(this, string.Format("Restored {0}.", item.branchName), ToastType.Success);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Restore failed: " + ex.Message;
                UiFeedback.ShowToast(this, "Restore failed: " + ex.Message, ToastType.Error);
            }
        }

        private class BranchDto
        {
            public int branchId { get; set; }
            public string branchCode { get; set; }
            public string branchName { get; set; }
            public string address { get; set; }
            public string contactNumber { get; set; }
            public bool isActive { get; set; }
            public DateTime? archivedAt { get; set; }
            public DateTime createdAt { get; set; }
        }
    }
}