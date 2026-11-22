using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridRecords);
            Theme.StyleSecondaryButton(btnAdd);
            Theme.StylePrimaryButton(btnSave);
            Theme.StyleSecondaryButton(btnClear);
        }

        private async void frmMenu_Load(object sender, EventArgs e)
        {
            await LoadProductsAsync();
        }

        private async Task LoadProductsAsync()
        {
            lblStatus.ForeColor = Theme.WalnutBrown;
            lblStatus.Text = "Loading menu...";
            try
            {
                var items = await ApiClient.GetAsync<List<ProductDto>>(
                    string.Format("tenant/{0}/products", Session.CompanyId));
                gridRecords.DataSource = items;
                if (gridRecords.Columns["productId"] != null) gridRecords.Columns["productId"].HeaderText = "ID";
                if (gridRecords.Columns["productCode"] != null) gridRecords.Columns["productCode"].HeaderText = "Code";
                if (gridRecords.Columns["productName"] != null) gridRecords.Columns["productName"].HeaderText = "Product Name";
                if (gridRecords.Columns["category"] != null) gridRecords.Columns["category"].HeaderText = "Category";
                if (gridRecords.Columns["unitPrice"] != null)
                {
                    gridRecords.Columns["unitPrice"].HeaderText = "Unit Price";
                    gridRecords.Columns["unitPrice"].DefaultCellStyle.Format = "₱#,##0.00";
                }
                if (gridRecords.Columns["isActive"] != null) gridRecords.Columns["isActive"].HeaderText = "Active";
                if (gridRecords.Columns["createdAt"] != null) gridRecords.Columns["createdAt"].Visible = false;

                lblStatus.Text = string.Format("{0} product(s) loaded.", items.Count);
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
            txtCategory.Clear();
            txtPrice.Clear();
            lblStatus.Text = string.Empty;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            decimal price;
            if (string.IsNullOrWhiteSpace(txtCode.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text) ||
                !decimal.TryParse(txtPrice.Text, out price) || price < 0)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Enter a valid Product Code, Name, and non-negative Price.";
                return;
            }

            btnSave.Enabled = false;
            btnSave.Text = "Saving...";
            try
            {
                var req = new
                {
                    productCode = txtCode.Text.Trim(),
                    productName = txtName.Text.Trim(),
                    category = txtCategory.Text.Trim(),
                    unitPrice = price
                };

                await ApiClient.PostAsync<object, ProductDto>(
                    string.Format("tenant/{0}/products", Session.CompanyId), req);

                ClearInputs();
                await LoadProductsAsync();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = "Product saved.";
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Save failed: " + ex.Message;
            }
            finally
            {
                btnSave.Enabled = true;
                btnSave.Text = "Save Product";
            }
        }

        private class ProductDto
        {
            public int productId { get; set; }
            public string productCode { get; set; }
            public string productName { get; set; }
            public string category { get; set; }
            public decimal unitPrice { get; set; }
            public bool isActive { get; set; }
            public DateTime createdAt { get; set; }
        }
    }
}