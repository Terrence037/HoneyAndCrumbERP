using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmSuppliers : Form
    {
        private List<SupplierDto> _allItems = new List<SupplierDto>();
        private string _searchQuery = string.Empty;

        public frmSuppliers()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridRecords);
            Theme.StyleSecondaryButton(btnAdd);
            Theme.StylePrimaryButton(btnSave);
            Theme.StyleDangerButton(btnArchive);
            Theme.StyleSecondaryButton(btnRestore);

            btnAdd.Text = "New Supplier";
            btnSave.Text = "Add Supplier";
            btnArchive.Text = "Archive Selected";
            btnRestore.Text = "Restore Selected";

            Theme.AddSearchBar(this, gridRecords, "Search Suppliers:", q =>
            {
                _searchQuery = q;
                BindGrid();
            });
        }

        private async void frmSuppliers_Load(object sender, EventArgs e) => await LoadSuppliersAsync();
        private async void chkShowArchived_CheckedChanged(object sender, EventArgs e) => await LoadSuppliersAsync();

        private async Task LoadSuppliersAsync()
        {
            try
            {
                string url = string.Format("tenant/{0}/suppliers?includeArchived={1}",
                    Session.CompanyId, chkShowArchived.Checked);
                _allItems = await ApiClient.GetAsync<List<SupplierDto>>(url) ?? new List<SupplierDto>();
                BindGrid();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("{0} supplier(s) loaded.", _allItems.Count);
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Failed to load: " + ex.Message;
            }
        }

        private void BindGrid()
        {
            string q = (_searchQuery ?? "").ToLowerInvariant();
            var rows = string.IsNullOrEmpty(q)
                ? _allItems
                : _allItems.Where(s =>
                    (s.supplierCode ?? "").ToLowerInvariant().Contains(q) ||
                    (s.supplierName ?? "").ToLowerInvariant().Contains(q) ||
                    (s.contactPerson ?? "").ToLowerInvariant().Contains(q)).ToList();

            gridRecords.DataSource = rows;
            if (gridRecords.Columns["supplierId"] != null) gridRecords.Columns["supplierId"].HeaderText = "ID";
            if (gridRecords.Columns["supplierCode"] != null) gridRecords.Columns["supplierCode"].HeaderText = "Code";
            if (gridRecords.Columns["supplierName"] != null) gridRecords.Columns["supplierName"].HeaderText = "Supplier Name";
            if (gridRecords.Columns["contactPerson"] != null) gridRecords.Columns["contactPerson"].HeaderText = "Contact Person";
            if (gridRecords.Columns["contactNumber"] != null) gridRecords.Columns["contactNumber"].HeaderText = "Contact #";
            if (gridRecords.Columns["email"] != null) gridRecords.Columns["email"].HeaderText = "Email";
            if (gridRecords.Columns["address"] != null) gridRecords.Columns["address"].HeaderText = "Address";
            if (gridRecords.Columns["isActive"] != null) gridRecords.Columns["isActive"].HeaderText = "Active";
            if (gridRecords.Columns["archivedAt"] != null) { gridRecords.Columns["archivedAt"].HeaderText = "Archived At"; gridRecords.Columns["archivedAt"].DefaultCellStyle.Format = "MMM dd, yyyy"; }
            if (gridRecords.Columns["createdAt"] != null) gridRecords.Columns["createdAt"].Visible = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtCode.Text = "Auto-generated";
            txtName.Clear(); txtContactPerson.Clear(); txtPhone.Clear(); txtEmail.Clear(); txtAddress.Clear();
            txtName.Focus();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Supplier Name is required.";
                return;
            }

            if (!Theme.Confirm(string.Format("Add supplier '{0}'?", txtName.Text.Trim()), "Confirm Add Supplier"))
                return;

            btnSave.Enabled = false;
            try
            {
                await ApiClient.PostAsync<object, SupplierDto>(
                    string.Format("tenant/{0}/suppliers", Session.CompanyId),
                    new
                    {
                        supplierCode = "",
                        supplierName = txtName.Text.Trim(),
                        contactPerson = txtContactPerson.Text.Trim(),
                        contactNumber = txtPhone.Text.Trim(),
                        email = txtEmail.Text.Trim(),
                        address = txtAddress.Text.Trim()
                    });

                btnAdd_Click(null, EventArgs.Empty);
                await LoadSuppliersAsync();
                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Supplier saved with auto-generated code.";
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
            if (!(gridRecords.CurrentRow?.DataBoundItem is SupplierDto item)) return;
            if (!Theme.Confirm(string.Format("Archive supplier '{0}'?", item.supplierName), "Confirm Archive"))
                return;

            try
            {
                using (UiFeedback.ShowBusy(this, "Archiving supplier..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("tenant/{0}/suppliers/{1}/archive", Session.CompanyId, item.supplierId), new { });
                    await LoadSuppliersAsync();
                }
                if (this.IsDisposed) return;

                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Archived " + item.supplierCode;
                UiFeedback.ShowToast(this, string.Format("Archived {0}.", item.supplierName), ToastType.Info);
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
            if (!(gridRecords.CurrentRow?.DataBoundItem is SupplierDto item)) return;
            if (!Theme.Confirm(string.Format("Restore supplier '{0}'?", item.supplierName), "Confirm Restore"))
                return;

            try
            {
                using (UiFeedback.ShowBusy(this, "Restoring supplier..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("tenant/{0}/suppliers/{1}/restore", Session.CompanyId, item.supplierId), new { });
                    await LoadSuppliersAsync();
                }
                if (this.IsDisposed) return;

                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Restored " + item.supplierCode;
                UiFeedback.ShowToast(this, string.Format("Restored {0}.", item.supplierName), ToastType.Success);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Restore failed: " + ex.Message;
                UiFeedback.ShowToast(this, "Restore failed: " + ex.Message, ToastType.Error);
            }
        }

        private class SupplierDto
        {
            public int supplierId { get; set; }
            public string supplierCode { get; set; }
            public string supplierName { get; set; }
            public string contactPerson { get; set; }
            public string contactNumber { get; set; }
            public string email { get; set; }
            public string address { get; set; }
            public bool isActive { get; set; }
            public DateTime? archivedAt { get; set; }
            public DateTime createdAt { get; set; }
        }
    }
}