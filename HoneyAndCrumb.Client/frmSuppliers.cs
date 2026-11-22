using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmSuppliers : Form
    {
        public frmSuppliers()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridRecords);
            Theme.StyleSecondaryButton(btnAdd);
            Theme.StylePrimaryButton(btnSave);
            Theme.StyleSecondaryButton(btnClear);
        }

        private async void frmSuppliers_Load(object sender, EventArgs e) => await LoadSuppliersAsync();

        private async Task LoadSuppliersAsync()
        {
            lblStatus.ForeColor = Theme.WalnutBrown;
            lblStatus.Text = "Loading suppliers...";
            try
            {
                var items = await ApiClient.GetAsync<List<SupplierDto>>(
                    string.Format("tenant/{0}/suppliers", Session.CompanyId));
                gridRecords.DataSource = items;
                if (gridRecords.Columns["supplierId"] != null) gridRecords.Columns["supplierId"].HeaderText = "ID";
                if (gridRecords.Columns["supplierCode"] != null) gridRecords.Columns["supplierCode"].HeaderText = "Code";
                if (gridRecords.Columns["supplierName"] != null) gridRecords.Columns["supplierName"].HeaderText = "Supplier Name";
                if (gridRecords.Columns["contactPerson"] != null) gridRecords.Columns["contactPerson"].HeaderText = "Contact Person";
                if (gridRecords.Columns["contactNumber"] != null) gridRecords.Columns["contactNumber"].HeaderText = "Contact #";
                if (gridRecords.Columns["email"] != null) gridRecords.Columns["email"].HeaderText = "Email";
                if (gridRecords.Columns["address"] != null) gridRecords.Columns["address"].HeaderText = "Address";
                if (gridRecords.Columns["isActive"] != null) gridRecords.Columns["isActive"].HeaderText = "Active";
                if (gridRecords.Columns["createdAt"] != null) gridRecords.Columns["createdAt"].Visible = false;

                lblStatus.Text = string.Format("{0} supplier(s) loaded.", items.Count);
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Failed to load: " + ex.Message;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ClearInputs();
            txtCode.Focus();
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearInputs();

        private void ClearInputs()
        {
            txtCode.Clear();
            txtName.Clear();
            txtContactPerson.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            lblStatus.Text = string.Empty;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text) || string.IsNullOrWhiteSpace(txtName.Text))
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Supplier Code and Supplier Name are required.";
                return;
            }

            btnSave.Enabled = false;
            btnSave.Text = "Saving...";
            try
            {
                var req = new
                {
                    supplierCode = txtCode.Text.Trim(),
                    supplierName = txtName.Text.Trim(),
                    contactPerson = txtContactPerson.Text.Trim(),
                    contactNumber = txtPhone.Text.Trim(),
                    email = txtEmail.Text.Trim(),
                    address = txtAddress.Text.Trim()
                };

                await ApiClient.PostAsync<object, SupplierDto>(
                    string.Format("tenant/{0}/suppliers", Session.CompanyId), req);

                ClearInputs();
                await LoadSuppliersAsync();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = "Supplier saved.";
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Save failed: " + ex.Message;
            }
            finally
            {
                btnSave.Enabled = true;
                btnSave.Text = "Save Supplier";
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
            public DateTime createdAt { get; set; }
        }
    }
}