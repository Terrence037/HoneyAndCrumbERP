using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmCustomers : Form
    {
        public frmCustomers()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridRecords);
            Theme.StyleSecondaryButton(btnAdd);
            Theme.StylePrimaryButton(btnSave);
            Theme.StyleSecondaryButton(btnClear);
        }

        private async void frmCustomers_Load(object sender, EventArgs e) => await LoadCustomersAsync();

        private async Task LoadCustomersAsync()
        {
            lblStatus.ForeColor = Theme.WalnutBrown;
            lblStatus.Text = "Loading customers...";
            try
            {
                var items = await ApiClient.GetAsync<List<CustomerDto>>(
                    string.Format("tenant/{0}/customers", Session.CompanyId));
                gridRecords.DataSource = items;
                if (gridRecords.Columns["customerId"] != null) gridRecords.Columns["customerId"].HeaderText = "ID";
                if (gridRecords.Columns["customerCode"] != null) gridRecords.Columns["customerCode"].HeaderText = "Code";
                if (gridRecords.Columns["customerName"] != null) gridRecords.Columns["customerName"].HeaderText = "Customer Name";
                if (gridRecords.Columns["contactNumber"] != null) gridRecords.Columns["contactNumber"].HeaderText = "Contact #";
                if (gridRecords.Columns["email"] != null) gridRecords.Columns["email"].HeaderText = "Email";
                if (gridRecords.Columns["address"] != null) gridRecords.Columns["address"].HeaderText = "Address";
                if (gridRecords.Columns["isActive"] != null) gridRecords.Columns["isActive"].HeaderText = "Active";
                if (gridRecords.Columns["createdAt"] != null) gridRecords.Columns["createdAt"].Visible = false;

                lblStatus.Text = string.Format("{0} customer(s) loaded.", items.Count);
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
                lblStatus.Text = "Customer Code and Customer Name are required.";
                return;
            }

            btnSave.Enabled = false;
            btnSave.Text = "Saving...";
            try
            {
                var req = new
                {
                    customerCode = txtCode.Text.Trim(),
                    customerName = txtName.Text.Trim(),
                    contactNumber = txtPhone.Text.Trim(),
                    email = txtEmail.Text.Trim(),
                    address = txtAddress.Text.Trim()
                };

                await ApiClient.PostAsync<object, CustomerDto>(
                    string.Format("tenant/{0}/customers", Session.CompanyId), req);

                ClearInputs();
                await LoadCustomersAsync();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = "Customer saved.";
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Save failed: " + ex.Message;
            }
            finally
            {
                btnSave.Enabled = true;
                btnSave.Text = "Save Customer";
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
            public DateTime createdAt { get; set; }
        }
    }
}