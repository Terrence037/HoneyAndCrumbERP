using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmBranches : Form
    {
        public frmBranches()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridRecords);
            Theme.StyleSecondaryButton(btnAdd);
            Theme.StylePrimaryButton(btnSave);
            Theme.StyleSecondaryButton(btnClear);
        }

        private async void frmBranches_Load(object sender, EventArgs e) => await LoadBranchesAsync();

        private async Task LoadBranchesAsync()
        {
            try
            {
                var items = await ApiClient.GetAsync<List<BranchDto>>(
                    string.Format("tenant/{0}/branches", Session.CompanyId));
                gridRecords.DataSource = items;
                if (gridRecords.Columns["branchId"] != null) gridRecords.Columns["branchId"].HeaderText = "ID";
                if (gridRecords.Columns["branchCode"] != null) gridRecords.Columns["branchCode"].HeaderText = "Code";
                if (gridRecords.Columns["branchName"] != null) gridRecords.Columns["branchName"].HeaderText = "Branch Name";
                if (gridRecords.Columns["address"] != null) gridRecords.Columns["address"].HeaderText = "Address";
                if (gridRecords.Columns["contactNumber"] != null) gridRecords.Columns["contactNumber"].HeaderText = "Contact #";
                if (gridRecords.Columns["isActive"] != null) gridRecords.Columns["isActive"].HeaderText = "Active";
                if (gridRecords.Columns["createdAt"] != null) gridRecords.Columns["createdAt"].Visible = false;
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("{0} branch(es) loaded.", items.Count);
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Load failed: " + ex.Message;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e) { ClearInputs(); txtCode.Focus(); }
        private void btnClear_Click(object sender, EventArgs e) => ClearInputs();
        private void ClearInputs() { txtCode.Clear(); txtName.Clear(); txtPhone.Clear(); txtAddress.Clear(); }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text) || string.IsNullOrWhiteSpace(txtName.Text))
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Branch Code and Branch Name are required.";
                return;
            }

            btnSave.Enabled = false;
            try
            {
                await ApiClient.PostAsync<object, object>(
                    string.Format("tenant/{0}/branches", Session.CompanyId),
                    new { branchCode = txtCode.Text.Trim(), branchName = txtName.Text.Trim(), address = txtAddress.Text.Trim(), contactNumber = txtPhone.Text.Trim() });

                ClearInputs();
                await LoadBranchesAsync();
                lblStatus.Text = "Branch saved.";
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Save failed: " + ex.Message;
            }
            finally { btnSave.Enabled = true; }
        }

        private class BranchDto
        {
            public int branchId { get; set; }
            public string branchCode { get; set; }
            public string branchName { get; set; }
            public string address { get; set; }
            public string contactNumber { get; set; }
            public bool isActive { get; set; }
            public DateTime createdAt { get; set; }
        }
    }
}