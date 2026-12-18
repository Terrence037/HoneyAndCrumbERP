using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmIngredients : Form
    {
        private List<InventoryDto> _allItems = new List<InventoryDto>();
        private string _searchQuery = string.Empty;

        public frmIngredients()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridInventory);
            Theme.StylePrimaryButton(btnSave);
            Theme.MakeSearchable(cboProduct);
            btnSave.Text = "Save Stock Level";

            var btnEdit = new Button
            {
                Location = new System.Drawing.Point(204, 104),
                Size = new System.Drawing.Size(150, 38),
                Text = "Edit Selected"
            };
            Theme.StyleDarkButton(btnEdit);
            btnEdit.Click += async (s, e) => await EditSelectedAsync();
            grpStock.Controls.Add(btnEdit);

            Theme.AddSearchBar(this, gridInventory, "Search Stock:", q =>
            {
                _searchQuery = q;
                BindGrid();
            });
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
                if (this.IsDisposed) return;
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
                _allItems = await ApiClient.GetAsync<List<InventoryDto>>(
                    string.Format("tenant/{0}/inventory", Session.CompanyId)) ?? new List<InventoryDto>();
                if (this.IsDisposed) return;
                foreach (var x in _allItems) x.lastUpdated = x.lastUpdated.ToLocalTime();
                BindGrid();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("{0} stock record(s) loaded.", _allItems.Count);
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
                : _allItems.Where(i =>
                    (i.productCode ?? "").ToLowerInvariant().Contains(q) ||
                    (i.productName ?? "").ToLowerInvariant().Contains(q)).ToList();

            gridInventory.DataSource = rows;
            if (gridInventory.Columns["inventoryId"] != null) gridInventory.Columns["inventoryId"].Visible = false;
            if (gridInventory.Columns["productId"] != null) gridInventory.Columns["productId"].Visible = false;
            if (gridInventory.Columns["productCode"] != null) gridInventory.Columns["productCode"].HeaderText = "Code";
            if (gridInventory.Columns["productName"] != null) gridInventory.Columns["productName"].HeaderText = "Item";
            if (gridInventory.Columns["quantityOnHand"] != null) gridInventory.Columns["quantityOnHand"].HeaderText = "Qty On Hand";
            if (gridInventory.Columns["reorderLevel"] != null) gridInventory.Columns["reorderLevel"].HeaderText = "Reorder Level";
            if (gridInventory.Columns["needsReorder"] != null) gridInventory.Columns["needsReorder"].HeaderText = "Low Stock?";
            if (gridInventory.Columns["lastUpdated"] != null)
            {
                gridInventory.Columns["lastUpdated"].HeaderText = "Last Updated";
                gridInventory.Columns["lastUpdated"].DefaultCellStyle.Format = "MMM dd, yyyy hh:mm tt";
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            decimal qty, reorder;
            if (!(cboProduct.SelectedItem is ProductItem prod) ||
                !decimal.TryParse(txtQty.Text, out qty) || qty < 0 ||
                !decimal.TryParse(txtReorder.Text, out reorder) || reorder < 0)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Select a valid product and enter non-negative quantities.";
                return;
            }

            if (!Theme.Confirm(string.Format("Update stock for '{0}' to {1:0.##} (Reorder at {2:0.##})?", prod.productName, qty, reorder), "Confirm Stock Update"))
                return;

            btnSave.Enabled = false;
            try
            {
                using (UiFeedback.ShowBusy(this, "Saving stock level..."))
                {
                    await ApiClient.PostAsync<object, object>(
                        string.Format("tenant/{0}/inventory", Session.CompanyId),
                        new { productId = prod.productId, quantityOnHand = qty, reorderLevel = reorder });
                    txtQty.Clear(); txtReorder.Clear();
                    await LoadInventoryAsync();
                }
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Stock level updated.";
                UiFeedback.ShowToast(this, "Stock level saved.", ToastType.Success);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Update failed: " + ex.Message;
                UiFeedback.ShowToast(this, "Save failed: " + ex.Message, ToastType.Error);
            }
            finally { if (!this.IsDisposed) btnSave.Enabled = true; }
        }

        private async Task EditSelectedAsync()
        {
            if (!(gridInventory.CurrentRow?.DataBoundItem is InventoryDto item))
            {
                MessageBox.Show("Select a stock row first.", "Edit Stock", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!await frmAccessCodeModal.AuthorizeManagerOrAdminAsync(this, "edit stock for " + item.productName))
                return;

            using (var dlg = new Form())
            {
                dlg.Text = "Edit Stock - " + item.productName;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.BackColor = Theme.PearlWhite;
                dlg.ClientSize = new System.Drawing.Size(360, 210);

                var lblQ = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new System.Drawing.Point(18, 20), Text = "Quantity On Hand" };
                var txtQ = new TextBox { Font = Theme.BodyFont, Location = new System.Drawing.Point(18, 40), Size = new System.Drawing.Size(150, 25), Text = item.quantityOnHand.ToString("0.##") };

                var lblR = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new System.Drawing.Point(188, 20), Text = "Reorder Level" };
                var txtR = new TextBox { Font = Theme.BodyFont, Location = new System.Drawing.Point(188, 40), Size = new System.Drawing.Size(150, 25), Text = item.reorderLevel.ToString("0.##") };

                var btnCancel = new Button { DialogResult = DialogResult.Cancel, Location = new System.Drawing.Point(128, 148), Size = new System.Drawing.Size(96, 36), Text = "Cancel" };
                Theme.StyleSecondaryButton(btnCancel);
                var btnOk = new Button { DialogResult = DialogResult.OK, Location = new System.Drawing.Point(234, 148), Size = new System.Drawing.Size(104, 36), Text = "Save" };
                Theme.StylePrimaryButton(btnOk);

                dlg.Controls.AddRange(new Control[] { lblQ, txtQ, lblR, txtR, btnCancel, btnOk });
                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                decimal qty, reorder;
                if (!decimal.TryParse(txtQ.Text, out qty) || qty < 0 || !decimal.TryParse(txtR.Text, out reorder) || reorder < 0)
                {
                    MessageBox.Show("Enter valid non-negative quantities.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!Theme.Confirm(string.Format("Update '{0}' stock to {1:0.##} (Reorder: {2:0.##})?", item.productName, qty, reorder), "Confirm Stock Edit"))
                    return;

                try
                {
                    using (UiFeedback.ShowBusy(this, "Updating stock..."))
                    {
                        await ApiClient.PostAsync<object, object>(
                            string.Format("tenant/{0}/inventory", Session.CompanyId),
                            new { productId = item.productId, quantityOnHand = qty, reorderLevel = reorder });
                        await LoadInventoryAsync();
                    }
                    if (this.IsDisposed) return;
                    lblStatus.ForeColor = Theme.SuccessGreen;
                    lblStatus.Text = "Stock updated for " + item.productName;
                    UiFeedback.ShowToast(this, "Stock updated.", ToastType.Success);
                }
                catch (Exception ex)
                {
                    if (this.IsDisposed) return;
                    UiFeedback.ShowToast(this, "Update failed: " + ex.Message, ToastType.Error);
                }
            }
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