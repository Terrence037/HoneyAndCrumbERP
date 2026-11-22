using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmIngredients : Form
    {
        public frmIngredients()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridInventory);
            Theme.StylePrimaryButton(btnSave);
        }

        private async void frmIngredients_Load(object sender, EventArgs e)
        {
            await LoadProductsDropdownAsync();
            await LoadInventoryAsync();
        }

        private async Task LoadProductsDropdownAsync()
        {
            try
            {
                var products = await ApiClient.GetAsync<List<ProductItem>>(
                    string.Format("tenant/{0}/products", Session.CompanyId));
                cboProduct.DataSource = products;
                cboProduct.DisplayMember = "productName";
                cboProduct.ValueMember = "productId";
            }
            catch { }
        }

        private async Task LoadInventoryAsync()
        {
            try
            {
                var items = await ApiClient.GetAsync<List<InventoryDto>>(
                    string.Format("tenant/{0}/inventory", Session.CompanyId));
                gridInventory.DataSource = items;
                if (gridInventory.Columns["inventoryId"] != null) gridInventory.Columns["inventoryId"].Visible = false;
                if (gridInventory.Columns["productId"] != null) gridInventory.Columns["productId"].Visible = false;
                if (gridInventory.Columns["productCode"] != null) gridInventory.Columns["productCode"].HeaderText = "Code";
                if (gridInventory.Columns["productName"] != null) gridInventory.Columns["productName"].HeaderText = "Item";
                if (gridInventory.Columns["quantityOnHand"] != null) gridInventory.Columns["quantityOnHand"].HeaderText = "Qty On Hand";
                if (gridInventory.Columns["reorderLevel"] != null) gridInventory.Columns["reorderLevel"].HeaderText = "Reorder Level";
                if (gridInventory.Columns["needsReorder"] != null) gridInventory.Columns["needsReorder"].HeaderText = "Low Stock?";
                if (gridInventory.Columns["lastUpdated"] != null) gridInventory.Columns["lastUpdated"].HeaderText = "Updated";
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("{0} stock record(s) loaded.", items.Count);
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Load failed: " + ex.Message;
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            decimal qty, reorder;
            if (!(cboProduct.SelectedItem is ProductItem prod) ||
                !decimal.TryParse(txtQty.Text, out qty) ||
                !decimal.TryParse(txtReorder.Text, out reorder))
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Select a product and enter valid numeric quantities.";
                return;
            }

            btnSave.Enabled = false;
            try
            {
                await ApiClient.PostAsync<object, object>(
                    string.Format("tenant/{0}/inventory", Session.CompanyId),
                    new { productId = prod.productId, quantityOnHand = qty, reorderLevel = reorder });
                txtQty.Clear(); txtReorder.Clear();
                await LoadInventoryAsync();
                lblStatus.Text = "Stock level updated.";
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Update failed: " + ex.Message;
            }
            finally { btnSave.Enabled = true; }
        }

        private class ProductItem { public int productId { get; set; } public string productName { get; set; } }
        private class InventoryDto
        {
            public int inventoryId { get; set; }
            public int productId { get; set; }
            public string productCode { get; set; }
            public string productName { get; set; }
            public decimal quantityOnHand { get; set; }
            public decimal reorderLevel { get; set; }
            public bool needsReorder { get; set; }
            public DateTime lastUpdated { get; set; }
        }
    }
}