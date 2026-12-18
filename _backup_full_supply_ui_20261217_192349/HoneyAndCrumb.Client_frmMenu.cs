using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmMenu : Form
    {
        private List<ProductDto> _allItems = new List<ProductDto>();
        private string _searchQuery = string.Empty;

        public frmMenu()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridRecords);
            Theme.StyleSecondaryButton(btnAdd);
            Theme.StylePrimaryButton(btnSave);
            Theme.StyleDangerButton(btnArchive);
            Theme.StyleSecondaryButton(btnRestore);
            Theme.MakeSearchable(cboCategory);

            btnAdd.Text = "New Item";
            btnSave.Text = "Add Product";
            btnArchive.Text = "Archive Selected";
            btnRestore.Text = "Restore Selected";

            var btnEdit = new Button
            {
                Location = new System.Drawing.Point(558, 160),
                Size = new System.Drawing.Size(130, 38),
                Text = "Edit Selected"
            };
            Theme.StyleDarkButton(btnEdit);
            btnEdit.Click += async (s, e) => await EditSelectedAsync();
            grpDetails.Controls.Add(btnEdit);

            Theme.AddSearchBar(this, gridRecords, "Search Menu:", q =>
            {
                _searchQuery = q;
                BindGrid();
            });
        }

        private async void frmMenu_Load(object sender, EventArgs e)
        {
            await LoadCategoriesAsync();
            await LoadProductsAsync();
        }

        private async void chkShowArchived_CheckedChanged(object sender, EventArgs e) => await LoadProductsAsync();

        private async Task LoadCategoriesAsync()
        {
            try
            {
                var cats = await ApiClient.GetAsync<List<CategoryDto>>(
                    string.Format("tenant/{0}/categories", Session.CompanyId));
                if (this.IsDisposed) return;
                cboCategory.Items.Clear();
                foreach (var c in cats) cboCategory.Items.Add(c.categoryName);
            }
            catch { }
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                string url = string.Format("tenant/{0}/products?includeArchived={1}",
                    Session.CompanyId, chkShowArchived.Checked);
                _allItems = await ApiClient.GetAsync<List<ProductDto>>(url) ?? new List<ProductDto>();
                if (this.IsDisposed) return;
                BindGrid();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("{0} product(s) loaded.", _allItems.Count);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Failed to load: " + ex.Message;
            }
        }

        private void BindGrid()
        {
            string q = (_searchQuery ?? "").ToLowerInvariant();
            var rows = string.IsNullOrEmpty(q)
                ? _allItems
                : _allItems.Where(p =>
                    (p.productCode ?? "").ToLowerInvariant().Contains(q) ||
                    (p.productName ?? "").ToLowerInvariant().Contains(q) ||
                    (p.categoryName ?? "").ToLowerInvariant().Contains(q)).ToList();

            gridRecords.DataSource = rows;
            if (gridRecords.Columns["productId"] != null) gridRecords.Columns["productId"].HeaderText = "ID";
            if (gridRecords.Columns["productCode"] != null) gridRecords.Columns["productCode"].HeaderText = "Code";
            if (gridRecords.Columns["productName"] != null) gridRecords.Columns["productName"].HeaderText = "Product Name";
            if (gridRecords.Columns["categoryId"] != null) gridRecords.Columns["categoryId"].Visible = false;
            if (gridRecords.Columns["categoryName"] != null) gridRecords.Columns["categoryName"].HeaderText = "Category";
            if (gridRecords.Columns["unitPrice"] != null) { gridRecords.Columns["unitPrice"].HeaderText = "Unit Price"; gridRecords.Columns["unitPrice"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (gridRecords.Columns["quantityOnHand"] != null) gridRecords.Columns["quantityOnHand"].HeaderText = "Stock";
            if (gridRecords.Columns["hasInventory"] != null) gridRecords.Columns["hasInventory"].Visible = false;
            if (gridRecords.Columns["isActive"] != null) gridRecords.Columns["isActive"].HeaderText = "Active";
            if (gridRecords.Columns["archivedAt"] != null) { gridRecords.Columns["archivedAt"].HeaderText = "Archived At"; gridRecords.Columns["archivedAt"].DefaultCellStyle.Format = "MMM dd, yyyy"; }
            if (gridRecords.Columns["createdAt"] != null) gridRecords.Columns["createdAt"].Visible = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtCode.Text = "Auto-generated";
            txtName.Clear(); cboCategory.Text = string.Empty; txtPrice.Clear();
            txtName.Focus();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            decimal price;
            if (string.IsNullOrWhiteSpace(txtName.Text) || !decimal.TryParse(txtPrice.Text, out price) || price < 0)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Enter a valid Product Name and non-negative Price.";
                return;
            }

            if (!Theme.Confirm(string.Format("Add product '{0}' at ₱{1:N2}?", txtName.Text.Trim(), price), "Confirm Add Product"))
                return;

            btnSave.Enabled = false;
            try
            {
                using (UiFeedback.ShowBusy(this, "Saving product..."))
                {
                    await ApiClient.PostAsync<object, ProductDto>(
                        string.Format("tenant/{0}/products", Session.CompanyId),
                        new { productCode = "", productName = txtName.Text.Trim(), categoryName = cboCategory.Text.Trim(), unitPrice = price });

                    btnAdd_Click(null, EventArgs.Empty);
                    await LoadCategoriesAsync();
                    await LoadProductsAsync();
                }
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Product added with auto-generated code.";
                UiFeedback.ShowToast(this, "Product added.", ToastType.Success);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Save failed: " + ex.Message;
                UiFeedback.ShowToast(this, "Save failed: " + ex.Message, ToastType.Error);
            }
            finally { if (!this.IsDisposed) btnSave.Enabled = true; }
        }

        private async Task EditSelectedAsync()
        {
            if (!(gridRecords.CurrentRow?.DataBoundItem is ProductDto item))
            {
                MessageBox.Show("Select a product row first.", "Edit Product", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!await frmAccessCodeModal.AuthorizeManagerOrAdminAsync(this, "edit product " + item.productCode))
                return;

            using (var dlg = new Form())
            {
                dlg.Text = "Edit Product - " + item.productCode;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.BackColor = Theme.PearlWhite;
                dlg.ClientSize = new System.Drawing.Size(420, 250);

                var lblN = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new System.Drawing.Point(18, 16), Text = "Product Name" };
                var txtN = new TextBox { Font = Theme.BodyFont, Location = new System.Drawing.Point(18, 36), Size = new System.Drawing.Size(380, 25), Text = item.productName };

                var lblC = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new System.Drawing.Point(18, 74), Text = "Category" };
                var cboC = new ComboBox { Font = Theme.BodyFont, Location = new System.Drawing.Point(18, 94), Size = new System.Drawing.Size(220, 25) };
                foreach (var cat in cboCategory.Items) cboC.Items.Add(cat);
                cboC.Text = item.categoryName;

                var lblP = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new System.Drawing.Point(254, 74), Text = "Unit Price (₱)" };
                var txtP = new TextBox { Font = Theme.BodyFont, Location = new System.Drawing.Point(254, 94), Size = new System.Drawing.Size(144, 25), Text = item.unitPrice.ToString("0.00") };

                var btnCancel = new Button { DialogResult = DialogResult.Cancel, Location = new System.Drawing.Point(186, 192), Size = new System.Drawing.Size(96, 36), Text = "Cancel" };
                Theme.StyleSecondaryButton(btnCancel);
                var btnOk = new Button { DialogResult = DialogResult.OK, Location = new System.Drawing.Point(294, 192), Size = new System.Drawing.Size(104, 36), Text = "Save" };
                Theme.StylePrimaryButton(btnOk);

                dlg.Controls.AddRange(new Control[] { lblN, txtN, lblC, cboC, lblP, txtP, btnCancel, btnOk });
                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                decimal price;
                if (string.IsNullOrWhiteSpace(txtN.Text) || !decimal.TryParse(txtP.Text, out price) || price < 0)
                {
                    MessageBox.Show("Enter a valid Product Name and non-negative Price.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!Theme.Confirm(string.Format("Save changes to '{0}'?", txtN.Text.Trim()), "Confirm Edit Product")) return;

                try
                {
                    using (UiFeedback.ShowBusy(this, "Updating product..."))
                    {
                        await ApiClient.PutAsync<object, object>(
                            string.Format("tenant/{0}/products/{1}", Session.CompanyId, item.productId),
                            new { productCode = item.productCode, productName = txtN.Text.Trim(), categoryName = cboC.Text.Trim(), unitPrice = price });
                        await LoadCategoriesAsync();
                        await LoadProductsAsync();
                    }
                    if (this.IsDisposed) return;
                    lblStatus.ForeColor = Theme.SuccessGreen;
                    lblStatus.Text = "Updated " + item.productCode;
                    UiFeedback.ShowToast(this, "Product updated.", ToastType.Success);
                }
                catch (Exception ex)
                {
                    if (this.IsDisposed) return;
                    UiFeedback.ShowToast(this, "Update failed: " + ex.Message, ToastType.Error);
                }
            }
        }

        private async void btnArchive_Click(object sender, EventArgs e)
        {
            if (!(gridRecords.CurrentRow?.DataBoundItem is ProductDto item)) return;
            if (!Theme.Confirm(string.Format("Archive product '{0}' ({1})?", item.productName, item.productCode), "Confirm Archive"))
                return;

            try
            {
                using (UiFeedback.ShowBusy(this, "Archiving product..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("tenant/{0}/products/{1}/archive", Session.CompanyId, item.productId), new { });
                    await LoadProductsAsync();
                }
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Archived " + item.productCode;
                UiFeedback.ShowToast(this, string.Format("Archived {0}.", item.productName), ToastType.Info);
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
            if (!(gridRecords.CurrentRow?.DataBoundItem is ProductDto item)) return;
            if (!Theme.Confirm(string.Format("Restore product '{0}' ({1})?", item.productName, item.productCode), "Confirm Restore"))
                return;

            try
            {
                using (UiFeedback.ShowBusy(this, "Restoring product..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("tenant/{0}/products/{1}/restore", Session.CompanyId, item.productId), new { });
                    await LoadProductsAsync();
                }
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Restored " + item.productCode;
                UiFeedback.ShowToast(this, string.Format("Restored {0}.", item.productName), ToastType.Success);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Restore failed: " + ex.Message;
                UiFeedback.ShowToast(this, "Restore failed: " + ex.Message, ToastType.Error);
            }
        }

        private class CategoryDto { public int categoryId { get; set; } public string categoryName { get; set; } }
        private class ProductDto
        {
            public int productId { get; set; }
            public string productCode { get; set; }
            public string productName { get; set; }
            public int? categoryId { get; set; }
            public string categoryName { get; set; }
            public decimal unitPrice { get; set; }
            public decimal? quantityOnHand { get; set; }
            public bool hasInventory { get; set; }
            public bool isActive { get; set; }
            public DateTime? archivedAt { get; set; }
            public DateTime createdAt { get; set; }
        }
    }
}