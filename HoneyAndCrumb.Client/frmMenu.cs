using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmMenu : Form
    {
        private List<ProductDto> _allItems = new List<ProductDto>();
        private string _searchQuery = string.Empty;
        private ComboBox _cboUnit;
        private TextBox _txtInitStock;
        private TextBox _txtInitReorder;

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
            btnArchive.Text = "Archive";
            btnRestore.Text = "Restore";

            // Add Unit, Opening Stock, Reorder Level + Edit + Recipe buttons into grpDetails
            var lblU = new Label { AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Theme.WalnutBrown, Location = new Point(435, 94), Text = "Unit" };
            _cboUnit = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.BodyFont, Location = new Point(435, 114), Size = new Size(90, 25) };
            _cboUnit.Items.AddRange(new object[] { "pcs", "loaf", "box", "slice", "cup" });
            _cboUnit.SelectedIndex = 0;

            var lblS = new Label { AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Theme.WalnutBrown, Location = new Point(540, 94), Text = "Opening Stock" };
            _txtInitStock = new TextBox { Font = Theme.BodyFont, Location = new Point(540, 114), Size = new Size(105, 25), Text = "10" };

            var lblR = new Label { AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Theme.WalnutBrown, Location = new Point(660, 94), Text = "Reorder At" };
            _txtInitReorder = new TextBox { Font = Theme.BodyFont, Location = new Point(660, 114), Size = new Size(100, 25), Text = "5" };

            grpDetails.Controls.AddRange(new Control[] { lblU, _cboUnit, lblS, _txtInitStock, lblR, _txtInitReorder });

            btnArchive.Size = new Size(105, 38);
            btnArchive.Location = new Point(284, 160);
            btnRestore.Size = new Size(105, 38);
            btnRestore.Location = new Point(398, 160);

            var btnEdit = new Button { Location = new Point(512, 160), Size = new Size(120, 38), Text = "Edit Selected" };
            Theme.StyleDarkButton(btnEdit);
            btnEdit.Click += async (s, e) => await EditSelectedAsync();

            var btnRecipe = new Button { Location = new Point(642, 160), Size = new Size(165, 38), Text = "Recipe (Ingredients)" };
            Theme.StylePrimaryButton(btnRecipe);
            btnRecipe.Click += async (s, e) => await OpenRecipeAsync();

            grpDetails.Controls.Add(btnEdit);
            grpDetails.Controls.Add(btnRecipe);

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
                var cats = await ApiClient.GetAsync<List<CategoryDto>>(string.Format("tenant/{0}/categories", Session.CompanyId));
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
                string url = string.Format("tenant/{0}/products?itemType=Menu&includeArchived={1}", Session.CompanyId, chkShowArchived.Checked);
                _allItems = await ApiClient.GetAsync<List<ProductDto>>(url) ?? new List<ProductDto>();
                if (this.IsDisposed) return;
                BindGrid();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("{0} menu item(s) loaded.", _allItems.Count);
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
            string[] hide = { "productId", "itemType", "categoryId", "hasInventory", "createdAt" };
            foreach (var h in hide) if (gridRecords.Columns[h] != null) gridRecords.Columns[h].Visible = false;

            if (gridRecords.Columns["productCode"] != null) gridRecords.Columns["productCode"].HeaderText = "Code";
            if (gridRecords.Columns["productName"] != null) gridRecords.Columns["productName"].HeaderText = "Menu Item";
            if (gridRecords.Columns["categoryName"] != null) gridRecords.Columns["categoryName"].HeaderText = "Category";
            if (gridRecords.Columns["unit"] != null) gridRecords.Columns["unit"].HeaderText = "Unit";
            if (gridRecords.Columns["unitPrice"] != null) { gridRecords.Columns["unitPrice"].HeaderText = "Price"; gridRecords.Columns["unitPrice"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (gridRecords.Columns["quantityOnHand"] != null) gridRecords.Columns["quantityOnHand"].HeaderText = "Stock";
            if (gridRecords.Columns["reorderLevel"] != null) gridRecords.Columns["reorderLevel"].HeaderText = "Reorder At";
            if (gridRecords.Columns["recipeCount"] != null) gridRecords.Columns["recipeCount"].HeaderText = "Ingredients";
            if (gridRecords.Columns["isActive"] != null) gridRecords.Columns["isActive"].HeaderText = "Active";
            if (gridRecords.Columns["archivedAt"] != null) { gridRecords.Columns["archivedAt"].HeaderText = "Archived"; gridRecords.Columns["archivedAt"].DefaultCellStyle.Format = "MMM dd, yyyy"; }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtCode.Text = "Auto-generated";
            txtName.Clear(); cboCategory.Text = string.Empty; txtPrice.Clear();
            _txtInitStock.Text = "10"; _txtInitReorder.Text = "5";
            txtName.Focus();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            decimal price, initStock, reorder;
            if (string.IsNullOrWhiteSpace(txtName.Text) || !decimal.TryParse(txtPrice.Text, out price) || price < 0 ||
                !decimal.TryParse(_txtInitStock.Text, out initStock) || initStock < 0 ||
                !decimal.TryParse(_txtInitReorder.Text, out reorder) || reorder < 0)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Enter valid Name, Price, Opening Stock, and Reorder Level.";
                return;
            }

            if (!Theme.Confirm(string.Format("Add menu item '{0}' at ₱{1:N2} with {2:0.##} opening stock?", txtName.Text.Trim(), price, initStock), "Confirm Add Menu Item"))
                return;

            btnSave.Enabled = false;
            try
            {
                using (UiFeedback.ShowBusy(this, "Adding menu item & opening stock..."))
                {
                    await ApiClient.PostAsync<object, ProductDto>(
                        string.Format("tenant/{0}/products", Session.CompanyId),
                        new
                        {
                            productCode = "",
                            productName = txtName.Text.Trim(),
                            categoryName = cboCategory.Text.Trim(),
                            unitPrice = price,
                            itemType = "Menu",
                            unit = _cboUnit.SelectedItem?.ToString() ?? "pcs",
                            initialStock = initStock,
                            reorderLevel = reorder
                        });

                    btnAdd_Click(null, EventArgs.Empty);
                    await LoadCategoriesAsync();
                    await LoadProductsAsync();
                }
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Menu item added & stock initialized.";
                UiFeedback.ShowToast(this, "Menu item added.", ToastType.Success);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Save failed: " + ex.Message;
            }
            finally { if (!this.IsDisposed) btnSave.Enabled = true; }
        }

        private async Task EditSelectedAsync()
        {
            if (!(gridRecords.CurrentRow?.DataBoundItem is ProductDto item)) return;
            if (!await frmAccessCodeModal.AuthorizeManagerOrAdminAsync(this, "edit menu item " + item.productCode)) return;

            using (var dlg = new Form())
            {
                dlg.Text = "Edit Menu Item - " + item.productCode;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.BackColor = Theme.PearlWhite;
                dlg.ClientSize = new Size(420, 260);

                var lblN = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(18, 16), Text = "Menu Item Name" };
                var txtN = new TextBox { Font = Theme.BodyFont, Location = new Point(18, 36), Size = new Size(380, 25), Text = item.productName };

                var lblC = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(18, 74), Text = "Category" };
                var cboC = new ComboBox { Font = Theme.BodyFont, Location = new Point(18, 94), Size = new Size(190, 25) };
                foreach (var cat in cboCategory.Items) cboC.Items.Add(cat);
                cboC.Text = item.categoryName;

                var lblP = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(220, 74), Text = "Price (₱)" };
                var txtP = new TextBox { Font = Theme.BodyFont, Location = new Point(220, 94), Size = new Size(100, 25), Text = item.unitPrice.ToString("0.00") };

                var lblU = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(330, 74), Text = "Unit" };
                var cboU = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.BodyFont, Location = new Point(330, 94), Size = new Size(68, 25) };
                cboU.Items.AddRange(new object[] { "pcs", "loaf", "box", "slice", "cup" });
                cboU.SelectedItem = item.unit ?? "pcs";
                if (cboU.SelectedIndex < 0) cboU.SelectedIndex = 0;

                var btnCancel = new Button { DialogResult = DialogResult.Cancel, Location = new Point(186, 198), Size = new Size(96, 36), Text = "Cancel" };
                Theme.StyleSecondaryButton(btnCancel);
                var btnOk = new Button { DialogResult = DialogResult.OK, Location = new Point(294, 198), Size = new Size(104, 36), Text = "Save" };
                Theme.StylePrimaryButton(btnOk);

                dlg.Controls.AddRange(new Control[] { lblN, txtN, lblC, cboC, lblP, txtP, lblU, cboU, btnCancel, btnOk });
                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnCancel;
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                decimal price;
                if (string.IsNullOrWhiteSpace(txtN.Text) || !decimal.TryParse(txtP.Text, out price) || price < 0) return;
                if (!Theme.Confirm(string.Format("Save changes to '{0}'?", txtN.Text.Trim()), "Confirm Edit")) return;

                using (UiFeedback.ShowBusy(this, "Updating menu item..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("tenant/{0}/products/{1}", Session.CompanyId, item.productId),
                        new { productCode = item.productCode, productName = txtN.Text.Trim(), categoryName = cboC.Text.Trim(), unitPrice = price, itemType = "Menu", unit = cboU.SelectedItem.ToString() });
                    await LoadCategoriesAsync();
                    await LoadProductsAsync();
                }
                UiFeedback.ShowToast(this, "Menu item updated.", ToastType.Success);
            }
        }

        private async Task OpenRecipeAsync()
        {
            if (!(gridRecords.CurrentRow?.DataBoundItem is ProductDto item))
            {
                MessageBox.Show("Select a menu item first.", "Recipe Builder", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var ingredients = await ApiClient.GetAsync<List<ProductDto>>(
                string.Format("tenant/{0}/products?itemType=Ingredient", Session.CompanyId)) ?? new List<ProductDto>();

            if (ingredients.Count == 0)
            {
                MessageBox.Show("No raw ingredients exist yet. Add raw ingredients in 'Ingredients & Stock' first (e.g. Bread Flour, Honey).",
                    "No Raw Ingredients", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dlg = new Form())
            {
                dlg.Text = "Recipe Ingredients per 1 " + item.unit + " of " + item.productName;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MaximizeBox = false;
                dlg.BackColor = Theme.Cream;
                dlg.ClientSize = new Size(640, 440);
                dlg.Padding = new Padding(12);

                var pnlTop = new Panel { BackColor = Theme.PearlWhite, BorderStyle = BorderStyle.FixedSingle, Dock = DockStyle.Top, Height = 82 };
                var lblIng = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(12, 10), Text = "Raw Ingredient" };
                var cboIng = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.BodyFont, Location = new Point(12, 30), Size = new Size(250, 25), DataSource = ingredients, DisplayMember = "productName", ValueMember = "productId" };

                var lblQty = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(276, 10), Text = "Qty Needed per Unit" };
                var txtQ = new TextBox { Font = Theme.BodyFont, Location = new Point(276, 30), Size = new Size(110, 25), Text = "0.25" };

                var btnAddIng = new Button { Location = new Point(400, 26), Size = new Size(195, 34), Text = "Add / Update Ingredient" };
                Theme.StylePrimaryButton(btnAddIng);

                pnlTop.Controls.AddRange(new Control[] { lblIng, cboIng, lblQty, txtQ, btnAddIng });

                var grid = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true };
                Theme.StyleDataGrid(grid);

                var pnlBot = new Panel { Dock = DockStyle.Bottom, Height = 46 };
                var btnRem = new Button { Location = new Point(0, 8), Size = new Size(165, 34), Text = "Remove Selected" };
                Theme.StyleDangerButton(btnRem);
                var btnClose = new Button { DialogResult = DialogResult.OK, Location = new Point(500, 8), Size = new Size(110, 34), Text = "Done" };
                Theme.StyleDarkButton(btnClose);
                pnlBot.Controls.AddRange(new Control[] { btnRem, btnClose });

                async Task ReloadRecipe()
                {
                    var rec = await ApiClient.GetAsync<List<RecipeRowDto>>(
                        string.Format("tenant/{0}/products/{1}/recipe", Session.CompanyId, item.productId)) ?? new List<RecipeRowDto>();
                    grid.DataSource = rec;
                    if (grid.Columns["recipeItemId"] != null) grid.Columns["recipeItemId"].Visible = false;
                    if (grid.Columns["productId"] != null) grid.Columns["productId"].Visible = false;
                    if (grid.Columns["ingredientProductId"] != null) grid.Columns["ingredientProductId"].Visible = false;
                    if (grid.Columns["ingredientCode"] != null) grid.Columns["ingredientCode"].HeaderText = "Code";
                    if (grid.Columns["ingredientName"] != null) grid.Columns["ingredientName"].HeaderText = "Ingredient";
                    if (grid.Columns["quantityRequired"] != null) grid.Columns["quantityRequired"].HeaderText = "Qty Required";
                    if (grid.Columns["unit"] != null) grid.Columns["unit"].HeaderText = "Unit";
                    if (grid.Columns["availableStock"] != null) grid.Columns["availableStock"].HeaderText = "In Stock";
                }

                btnAddIng.Click += async (s, e) =>
                {
                    decimal reqQty;
                    if (!(cboIng.SelectedItem is ProductDto ing) || !decimal.TryParse(txtQ.Text, out reqQty) || reqQty <= 0)
                    {
                        MessageBox.Show("Enter a positive ingredient quantity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    await ApiClient.PostAsync<object, object>(
                        string.Format("tenant/{0}/products/{1}/recipe", Session.CompanyId, item.productId),
                        new { ingredientProductId = ing.productId, quantityRequired = reqQty });
                    await ReloadRecipe();
                };

                btnRem.Click += async (s, e) =>
                {
                    if (!(grid.CurrentRow?.DataBoundItem is RecipeRowDto r)) return;
                    await ApiClient.PutAsync<object, object>(
                        string.Format("tenant/{0}/products/{1}/recipe/{2}/remove", Session.CompanyId, item.productId, r.recipeItemId), new { });
                    await ReloadRecipe();
                };

                dlg.Controls.Add(grid);
                dlg.Controls.Add(pnlTop);
                dlg.Controls.Add(pnlBot);
                dlg.Load += async (s, e) => await ReloadRecipe();
                dlg.ShowDialog(this);
                await LoadProductsAsync();
            }
        }

        private async void btnArchive_Click(object sender, EventArgs e)
        {
            if (!(gridRecords.CurrentRow?.DataBoundItem is ProductDto item)) return;
            if (!Theme.Confirm(string.Format("Archive product '{0}' ({1})?", item.productName, item.productCode), "Confirm Archive")) return;
            try
            {
                using (UiFeedback.ShowBusy(this, "Archiving..."))
                {
                    await ApiClient.PutAsync<object, object>(string.Format("tenant/{0}/products/{1}/archive", Session.CompanyId, item.productId), new { });
                    await LoadProductsAsync();
                }
                UiFeedback.ShowToast(this, "Archived " + item.productName, ToastType.Info);
            }
            catch (Exception ex) { UiFeedback.ShowToast(this, ex.Message, ToastType.Error); }
        }

        private async void btnRestore_Click(object sender, EventArgs e)
        {
            if (!(gridRecords.CurrentRow?.DataBoundItem is ProductDto item)) return;
            if (!Theme.Confirm(string.Format("Restore product '{0}' ({1})?", item.productName, item.productCode), "Confirm Restore")) return;
            try
            {
                using (UiFeedback.ShowBusy(this, "Restoring..."))
                {
                    await ApiClient.PutAsync<object, object>(string.Format("tenant/{0}/products/{1}/restore", Session.CompanyId, item.productId), new { });
                    await LoadProductsAsync();
                }
                UiFeedback.ShowToast(this, "Restored " + item.productName, ToastType.Success);
            }
            catch (Exception ex) { UiFeedback.ShowToast(this, ex.Message, ToastType.Error); }
        }

        private class CategoryDto { public int categoryId { get; set; } public string categoryName { get; set; } }
        private class RecipeRowDto
        {
            public int recipeItemId { get; set; }
            public int productId { get; set; }
            public int ingredientProductId { get; set; }
            public string ingredientCode { get; set; }
            public string ingredientName { get; set; }
            public decimal quantityRequired { get; set; }
            public string unit { get; set; }
            public decimal availableStock { get; set; }
        }
        private class ProductDto
        {
            public int productId { get; set; }
            public string productCode { get; set; }
            public string productName { get; set; }
            public string itemType { get; set; }
            public string unit { get; set; }
            public int? categoryId { get; set; }
            public string categoryName { get; set; }
            public decimal unitPrice { get; set; }
            public decimal? quantityOnHand { get; set; }
            public decimal? reorderLevel { get; set; }
            public bool hasInventory { get; set; }
            public int recipeCount { get; set; }
            public bool isActive { get; set; }
            public DateTime? archivedAt { get; set; }
            public DateTime createdAt { get; set; }
        }
    }
}