using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmIngredients : Form
    {
        private List<InventoryDto> _allItems = new List<InventoryDto>();
        private List<StockTxDto> _allTx = new List<StockTxDto>();
        private string _stockSearch = string.Empty;
        private string _txSearch = string.Empty;

        private TabControl _tabs;
        private ComboBox _cboTypeFilter;
        private DataGridView _gridBatches;
        private DataGridView _gridTx;
        private ComboBox _cboBakeProduct;
        private TextBox _txtBakeQty;
        private TextBox _txtBakeCost;
        private TextBox _txtBakeNotes;
        private Label _lblRecipePreview;

        public frmIngredients()
        {
            InitializeComponent();
            BuildTabbedLayout();
            Theme.StyleDataGrid(gridInventory);
            Theme.StylePrimaryButton(btnSave);
            Theme.MakeSearchable(cboProduct);
            btnSave.Text = "Save Stock Level";
        }

        private void BuildTabbedLayout()
        {
            // Move existing gridInventory & grpStock into Tab 1, add Tab 2 (Bake Batches) & Tab 3 (Stock Ledger)
            this.Controls.Remove(grpStock);
            this.Controls.Remove(gridInventory);

            _tabs = new TabControl { Dock = DockStyle.Fill, Font = Theme.LabelFont };

            // TAB 1: Stock Levels & Raw Ingredients
            var tabStock = new TabPage { BackColor = Theme.Cream, Padding = new Padding(6), Text = "Ingredients & Stock Levels" };

            var pnlStockTop = new Panel { BackColor = Theme.PearlWhite, BorderStyle = BorderStyle.FixedSingle, Dock = DockStyle.Top, Height = 46 };
            var lblFilter = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(12, 13), Text = "Type:" };
            _cboTypeFilter = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.BodyFont, Location = new Point(60, 10), Size = new Size(150, 25) };
            _cboTypeFilter.Items.AddRange(new object[] { "All Items", "Ingredient", "Menu" });
            _cboTypeFilter.SelectedIndex = 0;
            _cboTypeFilter.SelectedIndexChanged += (s, e) => BindStockGrid();

            var lblS = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(226, 13), Text = "Search:" };
            var txtS = new TextBox { Font = Theme.BodyFont, Location = new Point(286, 10), Size = new Size(240, 25) };
            txtS.TextChanged += (s, e) => { _stockSearch = txtS.Text.Trim(); BindStockGrid(); };

            var btnNewIng = new Button { Location = new Point(544, 6), Size = new Size(185, 32), Text = "+ Add Raw Ingredient" };
            Theme.StyleDarkButton(btnNewIng);
            btnNewIng.Click += async (s, e) => await AddNewIngredientAsync();

            pnlStockTop.Controls.AddRange(new Control[] { lblFilter, _cboTypeFilter, lblS, txtS, btnNewIng });

            var btnEdit = new Button { Location = new Point(204, 104), Size = new Size(150, 38), Text = "Edit Selected" };
            Theme.StyleDarkButton(btnEdit);
            btnEdit.Click += async (s, e) => await EditSelectedAsync();
            grpStock.Controls.Add(btnEdit);

            gridInventory.Height = 250;
            tabStock.Controls.Add(grpStock);
            tabStock.Controls.Add(gridInventory);
            tabStock.Controls.Add(pnlStockTop);

            // TAB 2: Manufacturing / Bake Batch
            var tabBake = new TabPage { BackColor = Theme.Cream, Padding = new Padding(6), Text = "Bake / Production Batches" };
            _gridBatches = new DataGridView { Dock = DockStyle.Top, Height = 230, ReadOnly = true };
            Theme.StyleDataGrid(_gridBatches);

            var grpBake = new GroupBox { BackColor = Theme.PearlWhite, Dock = DockStyle.Fill, Font = Theme.SectionFont, ForeColor = Theme.Espresso, Text = "Run Bakery Production Batch (Auto-deducts Recipe Ingredients)" };
            var lblBP = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(18, 30), Text = "Menu Item to Bake" };
            _cboBakeProduct = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.BodyFont, Location = new Point(18, 50), Size = new Size(250, 25) };
            _cboBakeProduct.SelectedIndexChanged += async (s, e) => await RefreshRecipePreviewAsync();

            var lblBQ = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(284, 30), Text = "Qty Produced" };
            _txtBakeQty = new TextBox { Font = Theme.BodyFont, Location = new Point(284, 50), Size = new Size(110, 25), Text = "12" };
            _txtBakeQty.TextChanged += async (s, e) => await RefreshRecipePreviewAsync();

            var lblBC = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(408, 30), Text = "Batch Cost (₱)" };
            _txtBakeCost = new TextBox { Font = Theme.BodyFont, Location = new Point(408, 50), Size = new Size(120, 25), Text = "500.00" };

            var lblBN = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(18, 86), Text = "Batch Notes" };
            _txtBakeNotes = new TextBox { Font = Theme.BodyFont, Location = new Point(18, 106), Size = new Size(510, 25) };

            var btnBake = new Button { Location = new Point(18, 146), Size = new Size(210, 40), Text = "Bake & Record Batch" };
            Theme.StylePrimaryButton(btnBake);
            btnBake.Click += async (s, e) => await BakeBatchAsync();

            _lblRecipePreview = new Label
            {
                AutoSize = false,
                BackColor = Theme.Eggshell,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 9.5F, FontStyle.Bold),
                ForeColor = Theme.Espresso,
                Location = new Point(548, 30),
                Padding = new Padding(10),
                Size = new Size(390, 165),
                Text = "Recipe preview will appear here."
            };

            grpBake.Controls.AddRange(new Control[] { lblBP, _cboBakeProduct, lblBQ, _txtBakeQty, lblBC, _txtBakeCost, lblBN, _txtBakeNotes, btnBake, _lblRecipePreview });
            tabBake.Controls.Add(grpBake);
            tabBake.Controls.Add(_gridBatches);

            // TAB 3: Stock Transaction Ledger
            var tabTx = new TabPage { BackColor = Theme.Cream, Padding = new Padding(6), Text = "Stock Transaction Ledger" };
            _gridTx = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true };
            Theme.StyleDataGrid(_gridTx);
            tabTx.Controls.Add(_gridTx);
            Theme.AddSearchBar(tabTx, _gridTx, "Search Ledger:", q => { _txSearch = q; BindTxGrid(); });

            _tabs.Controls.AddRange(new TabPage[] { tabStock, tabBake, tabTx });
            this.Controls.Add(_tabs);
            _tabs.BringToFront();
        }

        private async void frmIngredients_Load(object sender, EventArgs e)
        {
            await RefreshAllAsync();
        }

        private async Task RefreshAllAsync()
        {
            await LoadProductsDropdownAsync();
            await LoadInventoryAsync();
            await LoadBatchesAsync();
            await LoadTransactionsAsync();
        }

        private async Task LoadProductsDropdownAsync()
        {
            try
            {
                var all = await ApiClient.GetAsync<List<ProductItem>>(string.Format("tenant/{0}/products", Session.CompanyId)) ?? new List<ProductItem>();
                if (this.IsDisposed) return;
                cboProduct.DataSource = new List<ProductItem>(all);
                cboProduct.DisplayMember = "DisplayName";
                cboProduct.ValueMember = "productId";

                var menuOnly = all.Where(p => string.Equals(p.itemType, "Menu", StringComparison.OrdinalIgnoreCase)).ToList();
                _cboBakeProduct.DataSource = menuOnly;
                _cboBakeProduct.DisplayMember = "productName";
                _cboBakeProduct.ValueMember = "productId";
            }
            catch { }
        }

        private async Task LoadInventoryAsync()
        {
            try
            {
                _allItems = await ApiClient.GetAsync<List<InventoryDto>>(string.Format("tenant/{0}/inventory", Session.CompanyId)) ?? new List<InventoryDto>();
                if (this.IsDisposed) return;
                foreach (var x in _allItems) x.lastUpdated = x.lastUpdated.ToLocalTime();
                BindStockGrid();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("{0} stock record(s) loaded.", _allItems.Count);
            }
            catch (Exception ex)
            {
                if (!this.IsDisposed) { lblStatus.ForeColor = Theme.ErrorCrimson; lblStatus.Text = "Load failed: " + ex.Message; }
            }
        }

        private void BindStockGrid()
        {
            string typeFilter = _cboTypeFilter.SelectedItem?.ToString() ?? "All Items";
            string q = (_stockSearch ?? "").ToLowerInvariant();

            var rows = _allItems.Where(i =>
                (typeFilter == "All Items" || string.Equals(i.itemType, typeFilter, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrEmpty(q) || (i.productCode ?? "").ToLowerInvariant().Contains(q) || (i.productName ?? "").ToLowerInvariant().Contains(q)))
                .ToList();

            gridInventory.DataSource = rows;
            if (gridInventory.Columns["inventoryId"] != null) gridInventory.Columns["inventoryId"].Visible = false;
            if (gridInventory.Columns["productId"] != null) gridInventory.Columns["productId"].Visible = false;
            if (gridInventory.Columns["productCode"] != null) gridInventory.Columns["productCode"].HeaderText = "Code";
            if (gridInventory.Columns["productName"] != null) gridInventory.Columns["productName"].HeaderText = "Item";
            if (gridInventory.Columns["itemType"] != null) gridInventory.Columns["itemType"].HeaderText = "Type";
            if (gridInventory.Columns["unit"] != null) gridInventory.Columns["unit"].HeaderText = "Unit";
            if (gridInventory.Columns["quantityOnHand"] != null) gridInventory.Columns["quantityOnHand"].HeaderText = "On Hand";
            if (gridInventory.Columns["reorderLevel"] != null) gridInventory.Columns["reorderLevel"].HeaderText = "Reorder At";
            if (gridInventory.Columns["needsReorder"] != null) gridInventory.Columns["needsReorder"].HeaderText = "Low Stock?";
            if (gridInventory.Columns["lastUpdated"] != null) { gridInventory.Columns["lastUpdated"].HeaderText = "Updated"; gridInventory.Columns["lastUpdated"].DefaultCellStyle.Format = "MMM dd, yyyy hh:mm tt"; }
        }

        private async Task AddNewIngredientAsync()
        {
            using (var dlg = new Form())
            {
                dlg.Text = "Add Raw Ingredient";
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MaximizeBox = false;
                dlg.BackColor = Theme.PearlWhite;
                dlg.ClientSize = new Size(400, 270);

                var lblN = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(18, 16), Text = "Ingredient Name (e.g. Bread Flour, Wild Honey)" };
                var txtN = new TextBox { Font = Theme.BodyFont, Location = new Point(18, 36), Size = new Size(360, 25) };

                var lblU = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(18, 72), Text = "Unit" };
                var cboU = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.BodyFont, Location = new Point(18, 92), Size = new Size(100, 25) };
                cboU.Items.AddRange(new object[] { "kg", "g", "L", "mL", "pcs", "box" });
                cboU.SelectedIndex = 0;

                var lblC = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(132, 72), Text = "Unit Cost (₱)" };
                var txtC = new TextBox { Font = Theme.BodyFont, Location = new Point(132, 92), Size = new Size(115, 25), Text = "0.00" };

                var lblQ = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(260, 72), Text = "Opening Qty" };
                var txtQ = new TextBox { Font = Theme.BodyFont, Location = new Point(260, 92), Size = new Size(118, 25), Text = "0" };

                var lblR = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(18, 128), Text = "Reorder Level" };
                var txtR = new TextBox { Font = Theme.BodyFont, Location = new Point(18, 148), Size = new Size(150, 25), Text = "5" };

                var btnCancel = new Button { DialogResult = DialogResult.Cancel, Location = new Point(168, 210), Size = new Size(96, 36), Text = "Cancel" };
                Theme.StyleSecondaryButton(btnCancel);
                var btnOk = new Button { DialogResult = DialogResult.OK, Location = new Point(276, 210), Size = new Size(102, 36), Text = "Save" };
                Theme.StylePrimaryButton(btnOk);

                dlg.Controls.AddRange(new Control[] { lblN, txtN, lblU, cboU, lblC, txtC, lblQ, txtQ, lblR, txtR, btnCancel, btnOk });
                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnCancel;
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                decimal cost, qty, reo;
                if (string.IsNullOrWhiteSpace(txtN.Text) || !decimal.TryParse(txtC.Text, out cost) || !decimal.TryParse(txtQ.Text, out qty) || !decimal.TryParse(txtR.Text, out reo))
                {
                    MessageBox.Show("Enter valid ingredient details.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (UiFeedback.ShowBusy(this, "Creating raw ingredient..."))
                {
                    await ApiClient.PostAsync<object, object>(
                        string.Format("tenant/{0}/products", Session.CompanyId),
                        new { productCode = "", productName = txtN.Text.Trim(), categoryName = "Raw Ingredients", unitPrice = cost, itemType = "Ingredient", unit = cboU.SelectedItem.ToString(), initialStock = qty, reorderLevel = reo });
                    await RefreshAllAsync();
                }
                UiFeedback.ShowToast(this, "Raw ingredient added.", ToastType.Success);
            }
        }

        private async Task RefreshRecipePreviewAsync()
        {
            if (!(_cboBakeProduct.SelectedItem is ProductItem prod)) return;
            try
            {
                var rec = await ApiClient.GetAsync<List<RecipeItemDto>>(
                    string.Format("tenant/{0}/products/{1}/recipe", Session.CompanyId, prod.productId)) ?? new List<RecipeItemDto>();
                if (this.IsDisposed) return;

                if (rec.Count == 0)
                {
                    _lblRecipePreview.Text = string.Format("No recipe linked for {0}.\n\nBatch will add finished stock directly.\n(Link ingredients under Menu -> Recipe)", prod.productName);
                    return;
                }

                decimal mult = 1m;
                decimal.TryParse(_txtBakeQty.Text, out mult);
                if (mult < 0) mult = 0;

                var lines = rec.Select(r => string.Format("• {0}: {1:0.##} {2} (Stock: {3:0.##})",
                    r.ingredientName, r.quantityRequired * mult, r.unit, r.availableStock));
                _lblRecipePreview.Text = string.Format("Ingredients Needed for {0:0.##} {1}:\n\n{2}",
                    mult, prod.productName, string.Join("\n", lines));
            }
            catch { }
        }

        private async Task LoadBatchesAsync()
        {
            try
            {
                var batches = await ApiClient.GetAsync<List<BatchDto>>(string.Format("tenant/{0}/manufacturing", Session.CompanyId)) ?? new List<BatchDto>();
                if (this.IsDisposed) return;
                foreach (var b in batches) b.producedAt = b.producedAt.ToLocalTime();
                _gridBatches.DataSource = batches;
                if (_gridBatches.Columns["productionBatchId"] != null) _gridBatches.Columns["productionBatchId"].Visible = false;
                if (_gridBatches.Columns["productId"] != null) _gridBatches.Columns["productId"].Visible = false;
                if (_gridBatches.Columns["batchNumber"] != null) _gridBatches.Columns["batchNumber"].HeaderText = "Batch #";
                if (_gridBatches.Columns["productName"] != null) _gridBatches.Columns["productName"].HeaderText = "Baked Item";
                if (_gridBatches.Columns["quantityProduced"] != null) _gridBatches.Columns["quantityProduced"].HeaderText = "Qty Produced";
                if (_gridBatches.Columns["unit"] != null) _gridBatches.Columns["unit"].HeaderText = "Unit";
                if (_gridBatches.Columns["productionCost"] != null) { _gridBatches.Columns["productionCost"].HeaderText = "Cost"; _gridBatches.Columns["productionCost"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (_gridBatches.Columns["notes"] != null) _gridBatches.Columns["notes"].HeaderText = "Notes";
                if (_gridBatches.Columns["producedAt"] != null) { _gridBatches.Columns["producedAt"].HeaderText = "Date"; _gridBatches.Columns["producedAt"].DefaultCellStyle.Format = "MMM dd, yyyy hh:mm tt"; }
            }
            catch { }
        }

        private async Task BakeBatchAsync()
        {
            decimal qty, cost;
            if (!(_cboBakeProduct.SelectedItem is ProductItem prod) || !decimal.TryParse(_txtBakeQty.Text, out qty) || qty <= 0 || !decimal.TryParse(_txtBakeCost.Text, out cost) || cost < 0)
            {
                MessageBox.Show("Select a Menu Item and enter valid Qty and Cost.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Theme.Confirm(string.Format("Record production batch of {0:0.##} {1} for '{2}'?", qty, prod.unit, prod.productName), "Confirm Production Batch"))
                return;

            try
            {
                using (UiFeedback.ShowBusy(this, "Recording batch & updating recipe/stock ledger..."))
                {
                    await ApiClient.PostAsync<object, object>(
                        string.Format("tenant/{0}/manufacturing", Session.CompanyId),
                        new { productId = prod.productId, quantityProduced = qty, productionCost = cost, notes = _txtBakeNotes.Text.Trim() });
                    _txtBakeNotes.Clear();
                    await RefreshAllAsync();
                    await RefreshRecipePreviewAsync();
                }
                UiFeedback.ShowToast(this, string.Format("Baked {0:0.##} {1}!", qty, prod.productName), ToastType.Success);
            }
            catch (Exception ex)
            {
                UiFeedback.ShowToast(this, ex.Message, ToastType.Error);
                MessageBox.Show(ex.Message, "Production Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task LoadTransactionsAsync()
        {
            try
            {
                _allTx = await ApiClient.GetAsync<List<StockTxDto>>(string.Format("tenant/{0}/inventory/transactions", Session.CompanyId)) ?? new List<StockTxDto>();
                if (this.IsDisposed) return;
                foreach (var t in _allTx) t.transactionDate = t.transactionDate.ToLocalTime();
                BindTxGrid();
            }
            catch { }
        }

        private void BindTxGrid()
        {
            string q = (_txSearch ?? "").ToLowerInvariant();
            var rows = string.IsNullOrEmpty(q)
                ? _allTx
                : _allTx.Where(t =>
                    (t.productCode ?? "").ToLowerInvariant().Contains(q) ||
                    (t.productName ?? "").ToLowerInvariant().Contains(q) ||
                    (t.transactionType ?? "").ToLowerInvariant().Contains(q) ||
                    (t.referenceNumber ?? "").ToLowerInvariant().Contains(q)).ToList();

            _gridTx.DataSource = rows;
            if (_gridTx.Columns["stockTransactionId"] != null) _gridTx.Columns["stockTransactionId"].Visible = false;
            if (_gridTx.Columns["productId"] != null) _gridTx.Columns["productId"].Visible = false;
            if (_gridTx.Columns["productCode"] != null) _gridTx.Columns["productCode"].HeaderText = "Code";
            if (_gridTx.Columns["productName"] != null) _gridTx.Columns["productName"].HeaderText = "Item";
            if (_gridTx.Columns["itemType"] != null) _gridTx.Columns["itemType"].HeaderText = "Type";
            if (_gridTx.Columns["transactionType"] != null) _gridTx.Columns["transactionType"].HeaderText = "Movement";
            if (_gridTx.Columns["referenceNumber"] != null) _gridTx.Columns["referenceNumber"].HeaderText = "Ref #";
            if (_gridTx.Columns["quantityChange"] != null) { _gridTx.Columns["quantityChange"].HeaderText = "Qty +/-"; _gridTx.Columns["quantityChange"].DefaultCellStyle.Format = "+#,##0.##;-#,##0.##;0"; }
            if (_gridTx.Columns["balanceAfter"] != null) _gridTx.Columns["balanceAfter"].HeaderText = "Balance";
            if (_gridTx.Columns["unit"] != null) _gridTx.Columns["unit"].HeaderText = "Unit";
            if (_gridTx.Columns["unitCost"] != null) { _gridTx.Columns["unitCost"].HeaderText = "Unit Cost/Price"; _gridTx.Columns["unitCost"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (_gridTx.Columns["notes"] != null) _gridTx.Columns["notes"].HeaderText = "Notes";
            if (_gridTx.Columns["transactionDate"] != null) { _gridTx.Columns["transactionDate"].HeaderText = "Date"; _gridTx.Columns["transactionDate"].DefaultCellStyle.Format = "MMM dd, yyyy hh:mm tt"; }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            decimal qty, reorder;
            if (!(cboProduct.SelectedItem is ProductItem prod) || !decimal.TryParse(txtQty.Text, out qty) || qty < 0 || !decimal.TryParse(txtReorder.Text, out reorder) || reorder < 0)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Select a valid item and enter non-negative quantities.";
                return;
            }
            if (!Theme.Confirm(string.Format("Update stock for '{0}' to {1:0.##}?", prod.productName, qty), "Confirm Stock Update")) return;

            btnSave.Enabled = false;
            try
            {
                using (UiFeedback.ShowBusy(this, "Saving stock & logging transaction..."))
                {
                    await ApiClient.PostAsync<object, object>(
                        string.Format("tenant/{0}/inventory", Session.CompanyId),
                        new { productId = prod.productId, quantityOnHand = qty, reorderLevel = reorder });
                    txtQty.Clear(); txtReorder.Clear();
                    await RefreshAllAsync();
                }
                UiFeedback.ShowToast(this, "Stock level saved.", ToastType.Success);
            }
            catch (Exception ex) { UiFeedback.ShowToast(this, ex.Message, ToastType.Error); }
            finally { if (!this.IsDisposed) btnSave.Enabled = true; }
        }

        private async Task EditSelectedAsync()
        {
            if (!(gridInventory.CurrentRow?.DataBoundItem is InventoryDto item)) return;
            if (!await frmAccessCodeModal.AuthorizeManagerOrAdminAsync(this, "edit stock for " + item.productName)) return;

            using (var dlg = new Form())
            {
                dlg.Text = "Edit Stock - " + item.productName;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MaximizeBox = false;
                dlg.BackColor = Theme.PearlWhite;
                dlg.ClientSize = new Size(360, 210);

                var lblQ = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(18, 20), Text = "Quantity On Hand" };
                var txtQ = new TextBox { Font = Theme.BodyFont, Location = new Point(18, 40), Size = new Size(150, 25), Text = item.quantityOnHand.ToString("0.##") };
                var lblR = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(188, 20), Text = "Reorder Level" };
                var txtR = new TextBox { Font = Theme.BodyFont, Location = new Point(188, 40), Size = new Size(150, 25), Text = item.reorderLevel.ToString("0.##") };

                var btnCancel = new Button { DialogResult = DialogResult.Cancel, Location = new Point(128, 148), Size = new Size(96, 36), Text = "Cancel" };
                Theme.StyleSecondaryButton(btnCancel);
                var btnOk = new Button { DialogResult = DialogResult.OK, Location = new Point(234, 148), Size = new Size(104, 36), Text = "Save" };
                Theme.StylePrimaryButton(btnOk);

                dlg.Controls.AddRange(new Control[] { lblQ, txtQ, lblR, txtR, btnCancel, btnOk });
                dlg.AcceptButton = btnOk;
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                decimal qty, reorder;
                if (!decimal.TryParse(txtQ.Text, out qty) || qty < 0 || !decimal.TryParse(txtR.Text, out reorder) || reorder < 0) return;
                if (!Theme.Confirm("Save stock adjustment?", "Confirm")) return;

                using (UiFeedback.ShowBusy(this, "Updating stock..."))
                {
                    await ApiClient.PostAsync<object, object>(
                        string.Format("tenant/{0}/inventory", Session.CompanyId),
                        new { productId = item.productId, quantityOnHand = qty, reorderLevel = reorder });
                    await RefreshAllAsync();
                }
                UiFeedback.ShowToast(this, "Stock updated.", ToastType.Success);
            }
        }

        private class ProductItem
        {
            public int productId { get; set; }
            public string productName { get; set; }
            public string itemType { get; set; }
            public string unit { get; set; }
            public string DisplayName => string.Format("[{0}] {1} ({2})", itemType, productName, unit);
        }
        private class RecipeItemDto { public string ingredientName { get; set; } public string unit { get; set; } public decimal quantityRequired { get; set; } public decimal availableStock { get; set; } }
        private class InventoryDto { public int inventoryId { get; set; } public int productId { get; set; } public string productCode { get; set; } public string productName { get; set; } public string itemType { get; set; } public string unit { get; set; } public decimal quantityOnHand { get; set; } public decimal reorderLevel { get; set; } public bool needsReorder { get; set; } public DateTime lastUpdated { get; set; } }
        private class BatchDto { public int productionBatchId { get; set; } public string batchNumber { get; set; } public int productId { get; set; } public string productName { get; set; } public string unit { get; set; } public decimal quantityProduced { get; set; } public decimal productionCost { get; set; } public string notes { get; set; } public DateTime producedAt { get; set; } }
        private class StockTxDto { public int stockTransactionId { get; set; } public int productId { get; set; } public string productCode { get; set; } public string productName { get; set; } public string itemType { get; set; } public string unit { get; set; } public string transactionType { get; set; } public string referenceNumber { get; set; } public decimal quantityChange { get; set; } public decimal balanceAfter { get; set; } public decimal unitCost { get; set; } public string notes { get; set; } public DateTime transactionDate { get; set; } }
    }
}