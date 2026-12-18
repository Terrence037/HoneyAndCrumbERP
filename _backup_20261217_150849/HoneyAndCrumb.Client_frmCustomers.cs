using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmCustomers : Form
    {
        private List<CustomerDto> _allItems = new List<CustomerDto>();
        private string _searchQuery = string.Empty;

        public frmCustomers()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridRecords);
            Theme.StyleSecondaryButton(btnAdd);
            Theme.StylePrimaryButton(btnSave);
            Theme.StyleDangerButton(btnArchive);
            Theme.StyleSecondaryButton(btnRestore);

            btnAdd.Text = "New Customer";
            btnSave.Text = "Register Customer";
            btnArchive.Text = "Archive Selected";
            btnRestore.Text = "Restore Selected";

            Theme.AddSearchBar(this, gridRecords, "Search Customers:", q =>
            {
                _searchQuery = q;
                BindGrid();
            });
        }

        private async void frmCustomers_Load(object sender, EventArgs e) => await LoadCustomersAsync();
        private async void chkShowArchived_CheckedChanged(object sender, EventArgs e) => await LoadCustomersAsync();

        private async Task LoadCustomersAsync()
        {
            try
            {
                string url = string.Format("tenant/{0}/customers?includeArchived={1}",
                    Session.CompanyId, chkShowArchived.Checked);
                _allItems = await ApiClient.GetAsync<List<CustomerDto>>(url) ?? new List<CustomerDto>();
                BindGrid();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("{0} customer(s) loaded.", _allItems.Count);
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
                : _allItems.Where(c =>
                    (c.customerCode ?? "").ToLowerInvariant().Contains(q) ||
                    (c.customerName ?? "").ToLowerInvariant().Contains(q) ||
                    (c.contactNumber ?? "").ToLowerInvariant().Contains(q) ||
                    (c.email ?? "").ToLowerInvariant().Contains(q)).ToList();

            gridRecords.DataSource = rows;
            if (gridRecords.Columns["customerId"] != null) gridRecords.Columns["customerId"].HeaderText = "ID";
            if (gridRecords.Columns["customerCode"] != null) gridRecords.Columns["customerCode"].HeaderText = "Code";
            if (gridRecords.Columns["customerName"] != null) gridRecords.Columns["customerName"].HeaderText = "Customer Name";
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
            txtName.Clear(); txtPhone.Clear(); txtEmail.Clear(); txtAddress.Clear();
            txtName.Focus();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Customer Name is required.";
                return;
            }

            if (_allItems.Any(c => string.Equals(c.customerName, name, StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrWhiteSpace(email) && _allItems.Any(c => string.Equals(c.email, email, StringComparison.OrdinalIgnoreCase))) ||
                (!string.IsNullOrWhiteSpace(phone) && !phone.Equals("N/A", StringComparison.OrdinalIgnoreCase) && _allItems.Any(c => c.contactNumber == phone)))
            {
                MessageBox.Show("Duplicate detected: a customer with that Name, Email, or Contact Number already exists.",
                    "Duplicate Customer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Theme.Confirm(string.Format("Register new customer '{0}'?", name), "Confirm Registration"))
                return;

            btnSave.Enabled = false;
            try
            {
                await ApiClient.PostAsync<object, CustomerDto>(
                    string.Format("tenant/{0}/customers", Session.CompanyId),
                    new { customerCode = "", customerName = name, contactNumber = phone, email = email, address = txtAddress.Text.Trim() });

                btnAdd_Click(null, EventArgs.Empty);
                await LoadCustomersAsync();
                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Customer registered with auto-generated code.";
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Save failed: " + ex.Message;
                MessageBox.Show(ex.Message, "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { btnSave.Enabled = true; }
        }

        private async void btnArchive_Click(object sender, EventArgs e)
        {
            if (!(gridRecords.CurrentRow?.DataBoundItem is CustomerDto item)) return;
            if (!Theme.Confirm(string.Format("Archive customer '{0}' ({1})?", item.customerName, item.customerCode), "Confirm Archive"))
                return;

            try
            {
                using (UiFeedback.ShowBusy(this, "Archiving customer..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("tenant/{0}/customers/{1}/archive", Session.CompanyId, item.customerId), new { });
                    await LoadCustomersAsync();
                }
                if (this.IsDisposed) return;

                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Archived " + item.customerCode;
                UiFeedback.ShowToast(this, string.Format("Archived {0}.", item.customerName), ToastType.Info);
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
            if (!(gridRecords.CurrentRow?.DataBoundItem is CustomerDto item)) return;
            if (!Theme.Confirm(string.Format("Restore customer '{0}' ({1})?", item.customerName, item.customerCode), "Confirm Restore"))
                return;

            try
            {
                using (UiFeedback.ShowBusy(this, "Restoring customer..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("tenant/{0}/customers/{1}/restore", Session.CompanyId, item.customerId), new { });
                    await LoadCustomersAsync();
                }
                if (this.IsDisposed) return;

                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Restored " + item.customerCode;
                UiFeedback.ShowToast(this, string.Format("Restored {0}.", item.customerName), ToastType.Success);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Restore failed: " + ex.Message;
                UiFeedback.ShowToast(this, "Restore failed: " + ex.Message, ToastType.Error);
            }
        }

        private class CustomerDto
        {
            public int customerId { get; set; }
            public string customerCode { get; set; }
            public string customerName { get; set; }
            public string contactNumber { get; set; }
            public string email { get; set; }
            public string address { get; set; }
            public bool isActive { get; set; }
            public DateTime? archivedAt { get; set; }
            public DateTime createdAt { get; set; }
        }
    }
}