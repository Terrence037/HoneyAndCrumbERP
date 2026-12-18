using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmSuppliers : Form
    {
        private List<SupplierDto> _allItems = new List<SupplierDto>();
        private List<PoDto> _allPos = new List<PoDto>();
        private List<ProductItem> _products = new List<ProductItem>();
        private string _searchQuery = string.Empty;
        private string _poSearch = string.Empty;

        private TabControl _tabs;
        private DataGridView _gridPos;
        private DataGridView _gridSpend;
        private ComboBox _cboPoSupplier;
        private ComboBox _cboPoProduct;
        private TextBox _txtPoQty;
        private TextBox _txtPoCost;
        private CheckBox _chkReceiveNow;
        private Label _lblPoTotalPreview;
        private Label _lblSpendBanner;

        public frmSuppliers()
        {
            InitializeComponent();
            BuildTabbedLayout();
            Theme.StyleDataGrid(gridRecords);
            Theme.StyleSecondaryButton(btnAdd);
            Theme.StylePrimaryButton(btnSave);
            Theme.StyleDangerButton(btnArchive);
            Theme.StyleSecondaryButton(btnRestore);

            btnAdd.Text = "New Supplier";
            btnSave.Text = "Add Supplier";
            btnArchive.Text = "Archive";
            btnRestore.Text = "Restore";
        }

        private void BuildTabbedLayout()
        {
            this.Controls.Remove(grpDetails);
            this.Controls.Remove(gridRecords);
            this.Controls.Remove(chkShowArchived);

            _tabs = new TabControl { Dock = DockStyle.Fill, Font = Theme.LabelFont };

            // TAB 1: Suppliers
            var tabSup = new TabPage { BackColor = Theme.Cream, Padding = new Padding(6), Text = "Suppliers" };
            var btnEdit = new Button { Location = new Point(558, 158), Size = new Size(130, 38), Text = "Edit Selected" };
            Theme.StyleDarkButton(btnEdit);
            btnEdit.Click += async (s, e) => await EditSelectedAsync();
            grpDetails.Controls.Add(btnEdit);

            gridRecords.Height = 220;
            tabSup.Controls.Add(grpDetails);
            tabSup.Controls.Add(gridRecords);
            tabSup.Controls.Add(chkShowArchived);
            Theme.AddSearchBar(tabSup, gridRecords, "Search Suppliers:", q => { _searchQuery = q; BindGrid(); });

            // TAB 2: Procurement / Purchase Orders
            var tabPo = new TabPage { BackColor = Theme.Cream, Padding = new Padding(6), Text = "Procurement (Purchase Orders)" };
            _gridPos = new DataGridView { Dock = DockStyle.Top, Height = 235, ReadOnly = true };
            Theme.StyleDataGrid(_gridPos);

            var grpPo = new GroupBox { BackColor = Theme.PearlWhite, Dock = DockStyle.Fill, Font = Theme.SectionFont, ForeColor = Theme.Espresso, Text = "Create Purchase Order (Logs Stock & Supplier Spend)" };

            var lblS = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(16, 28), Text = "Supplier" };
            _cboPoSupplier = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.BodyFont, Location = new Point(16, 48), Size = new Size(220, 25) };
            var btnFindSup = new Button { Location = new Point(242, 46), Size = new Size(80, 28), Text = "Find..." };
            Theme.StyleSecondaryButton(btnFindSup);
            btnFindSup.Click += (s, e) => PickSupplier();

            var lblP = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(338, 28), Text = "Ingredient / Item to Buy" };
            _cboPoProduct = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.BodyFont, Location = new Point(338, 48), Size = new Size(250, 25) };
            var btnFindProd = new Button { Location = new Point(594, 46), Size = new Size(80, 28), Text = "Find..." };
            Theme.StyleSecondaryButton(btnFindProd);
            btnFindProd.Click += (s, e) => PickProduct();

            var lblQ = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(16, 86), Text = "Quantity" };
            _txtPoQty = new TextBox { Font = Theme.BodyFont, Location = new Point(16, 106), Size = new Size(130, 25), Text = "10" };
            _txtPoQty.TextChanged += (s, e) => UpdatePoPreview();

            var lblC = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(162, 86), Text = "Unit Cost (₱)" };
            _txtPoCost = new TextBox { Font = Theme.BodyFont, Location = new Point(162, 106), Size = new Size(130, 25), Text = "100.00" };
            _txtPoCost.TextChanged += (s, e) => UpdatePoPreview();

            _chkReceiveNow = new CheckBox { AutoSize = true, Checked = true, Font = Theme.LabelFont, ForeColor = Theme.Espresso, Location = new Point(312, 109), Text = "Receive stock immediately" };

            _lblPoTotalPreview = new Label { AutoSize = true, Font = Theme.SectionFont, ForeColor = Theme.Espresso, Location = new Point(540, 106), Text = "PO Total: ₱1,000.00" };

            var btnCreatePo = new Button { Location = new Point(16, 148), Size = new Size(200, 38), Text = "Submit Purchase Order" };
            Theme.StylePrimaryButton(btnCreatePo);
            btnCreatePo.Click += async (s, e) => await CreatePoAsync();

            var btnReceivePo = new Button { Location = new Point(228, 148), Size = new Size(200, 38), Text = "Mark Selected Received" };
            Theme.StyleDarkButton(btnReceivePo);
            btnReceivePo.Click += async (s, e) => await ReceiveSelectedPoAsync();

            _lblSpendBanner = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(448, 158), Text = "" };

            grpPo.Controls.AddRange(new Control[] { lblS, _cboPoSupplier, btnFindSup, lblP, _cboPoProduct, btnFindProd, lblQ, _txtPoQty, lblC, _txtPoCost, _chkReceiveNow, _lblPoTotalPreview, btnCreatePo, btnReceivePo, _lblSpendBanner });
            tabPo.Controls.Add(grpPo);
            tabPo.Controls.Add(_gridPos);
            Theme.AddSearchBar(tabPo, _gridPos, "Search POs:", q => { _poSearch = q; BindPoGrid(); });

            // TAB 3: Supplier Spend Summary
            var tabSpend = new TabPage { BackColor = Theme.Cream, Padding = new Padding(6), Text = "Supplier Spend Summary" };
            _gridSpend = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true };
            Theme.StyleDataGrid(_gridSpend);
            tabSpend.Controls.Add(_gridSpend);

            _tabs.Controls.AddRange(new TabPage[] { tabSup, tabPo, tabSpend });
            this.Controls.Add(_tabs);
            _tabs.BringToFront();
        }

        private async void frmSuppliers_Load(object sender, EventArgs e) => await RefreshAllAsync();
        private async void chkShowArchived_CheckedChanged(object sender, EventArgs e) => await LoadSuppliersAsync();

        private async Task RefreshAllAsync()
        {
            await LoadSuppliersAsync();
            await LoadProductsAsync();
            await LoadPosAsync();
            await LoadSpendSummaryAsync();
        }

        private async Task LoadSuppliersAsync()
        {
            try
            {
                string url = string.Format("tenant/{0}/suppliers?includeArchived={1}", Session.CompanyId, chkShowArchived.Checked);
                _allItems = await ApiClient.GetAsync<List<SupplierDto>>(url) ?? new List<SupplierDto>();
                if (this.IsDisposed) return;
                BindGrid();

                _cboPoSupplier.DataSource = _allItems.Where(s => s.isActive).ToList();
                _cboPoSupplier.DisplayMember = "supplierName";
                _cboPoSupplier.ValueMember = "supplierId";

                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("{0} supplier(s) loaded.", _allItems.Count);
            }
            catch (Exception ex)
            {
                if (!this.IsDisposed) { lblStatus.ForeColor = Theme.ErrorCrimson; lblStatus.Text = "Failed to load: " + ex.Message; }
            }
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                _products = await ApiClient.GetAsync<List<ProductItem>>(string.Format("tenant/{0}/products", Session.CompanyId)) ?? new List<ProductItem>();
                if (this.IsDisposed) return;
                _cboPoProduct.DataSource = _products;
                _cboPoProduct.DisplayMember = "DisplayName";
                _cboPoProduct.ValueMember = "productId";
            }
            catch { }
        }

        private async Task LoadPosAsync()
        {
            try
            {
                _allPos = await ApiClient.GetAsync<List<PoDto>>(string.Format("tenant/{0}/procurement", Session.CompanyId)) ?? new List<PoDto>();
                if (this.IsDisposed) return;
                foreach (var p in _allPos) p.orderDate = p.orderDate.ToLocalTime();
                BindPoGrid();
            }
            catch { }
        }

        private async Task LoadSpendSummaryAsync()
        {
            try
            {
                var summary = await ApiClient.GetAsync<List<SupplierSpendDto>>(string.Format("tenant/{0}/procurement/supplier-summary", Session.CompanyId)) ?? new List<SupplierSpendDto>();
                if (this.IsDisposed) return;
                foreach (var s in summary) if (s.lastPurchaseDate.HasValue) s.lastPurchaseDate = s.lastPurchaseDate.Value.ToLocalTime();

                _gridSpend.DataSource = summary;
                if (_gridSpend.Columns["supplierId"] != null) _gridSpend.Columns["supplierId"].Visible = false;
                if (_gridSpend.Columns["supplierCode"] != null) _gridSpend.Columns["supplierCode"].HeaderText = "Code";
                if (_gridSpend.Columns["supplierName"] != null) _gridSpend.Columns["supplierName"].HeaderText = "Supplier";
                if (_gridSpend.Columns["totalOrders"] != null) _gridSpend.Columns["totalOrders"].HeaderText = "Total POs";
                if (_gridSpend.Columns["receivedOrders"] != null) _gridSpend.Columns["receivedOrders"].HeaderText = "Received POs";
                if (_gridSpend.Columns["totalSpent"] != null) { _gridSpend.Columns["totalSpent"].HeaderText = "Total Spent (Received)"; _gridSpend.Columns["totalSpent"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (_gridSpend.Columns["pendingAmount"] != null) { _gridSpend.Columns["pendingAmount"].HeaderText = "Pending POs"; _gridSpend.Columns["pendingAmount"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (_gridSpend.Columns["lastPurchaseDate"] != null) { _gridSpend.Columns["lastPurchaseDate"].HeaderText = "Last Purchase"; _gridSpend.Columns["lastPurchaseDate"].DefaultCellStyle.Format = "MMM dd, yyyy"; }

                tabSpendLabelUpdate(summary.Sum(x => x.totalSpent));
            }
            catch { }
        }

        private void tabSpendLabelUpdate(decimal grandTotal)
        {
            if (_tabs.TabPages.Count > 2)
                _tabs.TabPages[2].Text = string.Format("Supplier Spend Summary (₱{0:N2})", grandTotal);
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

        private void BindPoGrid()
        {
            string q = (_poSearch ?? "").ToLowerInvariant();
            var rows = string.IsNullOrEmpty(q)
                ? _allPos
                : _allPos.Where(p =>
                    (p.poNumber ?? "").ToLowerInvariant().Contains(q) ||
                    (p.supplierName ?? "").ToLowerInvariant().Contains(q) ||
                    (p.productName ?? "").ToLowerInvariant().Contains(q) ||
                    (p.status ?? "").ToLowerInvariant().Contains(q)).ToList();

            _gridPos.DataSource = rows;
            if (_gridPos.Columns["purchaseOrderId"] != null) _gridPos.Columns["purchaseOrderId"].Visible = false;
            if (_gridPos.Columns["supplierId"] != null) _gridPos.Columns["supplierId"].Visible = false;
            if (_gridPos.Columns["productId"] != null) _gridPos.Columns["productId"].Visible = false;
            if (_gridPos.Columns["poNumber"] != null) _gridPos.Columns["poNumber"].HeaderText = "PO #";
            if (_gridPos.Columns["supplierName"] != null) _gridPos.Columns["supplierName"].HeaderText = "Supplier";
            if (_gridPos.Columns["productName"] != null) _gridPos.Columns["productName"].HeaderText = "Item";
            if (_gridPos.Columns["quantity"] != null) _gridPos.Columns["quantity"].HeaderText = "Qty";
            if (_gridPos.Columns["unit"] != null) _gridPos.Columns["unit"].HeaderText = "Unit";
            if (_gridPos.Columns["unitCost"] != null) { _gridPos.Columns["unitCost"].HeaderText = "Unit Cost"; _gridPos.Columns["unitCost"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (_gridPos.Columns["totalCost"] != null) { _gridPos.Columns["totalCost"].HeaderText = "Total Spend"; _gridPos.Columns["totalCost"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (_gridPos.Columns["status"] != null) _gridPos.Columns["status"].HeaderText = "Status";
            if (_gridPos.Columns["orderDate"] != null) { _gridPos.Columns["orderDate"].HeaderText = "Date"; _gridPos.Columns["orderDate"].DefaultCellStyle.Format = "MMM dd, yyyy hh:mm tt"; }

            decimal receivedTotal = rows.Where(r => r.status == "Received").Sum(r => r.totalCost);
            _lblSpendBanner.Text = string.Format("Filtered Spend (Received): ₱{0:N2}", receivedTotal);
        }

        private void PickSupplier()
        {
            var choices = _allItems.Where(s => s.isActive).Select(s => new SearchChoice { Id = s.supplierId, Code = s.supplierCode, Name = s.supplierName, Details = s.contactPerson }).ToList();
            using (var modal = new frmSearchModal("Search Supplier", choices))
                if (modal.ShowDialog(this) == DialogResult.OK && modal.SelectedChoice != null)
                    _cboPoSupplier.SelectedValue = modal.SelectedChoice.Id;
        }

        private void PickProduct()
        {
            var choices = _products.Select(p => new SearchChoice { Id = p.productId, Code = p.productCode, Name = p.productName, Details = p.itemType + " (" + p.unit + ")" }).ToList();
            using (var modal = new frmSearchModal("Search Ingredient / Item", choices))
                if (modal.ShowDialog(this) == DialogResult.OK && modal.SelectedChoice != null)
                    _cboPoProduct.SelectedValue = modal.SelectedChoice.Id;
        }

        private void UpdatePoPreview()
        {
            decimal q, c;
            decimal.TryParse(_txtPoQty.Text, out q);
            decimal.TryParse(_txtPoCost.Text, out c);
            _lblPoTotalPreview.Text = string.Format("PO Total: ₱{0:N2}", Math.Max(0, q) * Math.Max(0, c));
        }

        private async Task CreatePoAsync()
        {
            decimal qty, cost;
            if (!(_cboPoSupplier.SelectedItem is SupplierDto sup) || !(_cboPoProduct.SelectedItem is ProductItem prod) ||
                !decimal.TryParse(_txtPoQty.Text, out qty) || qty <= 0 || !decimal.TryParse(_txtPoCost.Text, out cost) || cost < 0)
            {
                MessageBox.Show("Select Supplier, Item, and enter valid Quantity and Unit Cost.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Theme.Confirm(string.Format("Create Purchase Order to '{0}' for {1:0.##} {2} of '{3}' totaling ₱{4:N2}?",
                sup.supplierName, qty, prod.unit, prod.productName, qty * cost), "Confirm Purchase Order"))
                return;

            try
            {
                using (UiFeedback.ShowBusy(this, "Recording Purchase Order & updating inventory..."))
                {
                    await ApiClient.PostAsync<object, object>(
                        string.Format("tenant/{0}/procurement", Session.CompanyId),
                        new { supplierId = sup.supplierId, productId = prod.productId, quantity = qty, unitCost = cost, receiveNow = _chkReceiveNow.Checked });
                    await LoadPosAsync();
                    await LoadSpendSummaryAsync();
                }
                UiFeedback.ShowToast(this, "Purchase Order recorded!", ToastType.Success);
            }
            catch (Exception ex) { UiFeedback.ShowToast(this, ex.Message, ToastType.Error); }
        }

        private async Task ReceiveSelectedPoAsync()
        {
            if (!(_gridPos.CurrentRow?.DataBoundItem is PoDto po)) return;
            if (string.Equals(po.status, "Received", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("This Purchase Order is already Received.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!Theme.Confirm(string.Format("Mark {0} as Received and add {1:0.##} {2} to stock?", po.poNumber, po.quantity, po.unit), "Confirm Receipt")) return;

            try
            {
                using (UiFeedback.ShowBusy(this, "Receiving PO & updating stock ledger..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("tenant/{0}/procurement/{1}/receive", Session.CompanyId, po.purchaseOrderId), new { });
                    await LoadPosAsync();
                    await LoadSpendSummaryAsync();
                }
                UiFeedback.ShowToast(this, po.poNumber + " received into stock.", ToastType.Success);
            }
            catch (Exception ex) { UiFeedback.ShowToast(this, ex.Message, ToastType.Error); }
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
            if (!Theme.Confirm(string.Format("Add supplier '{0}'?", txtName.Text.Trim()), "Confirm Add Supplier")) return;

            btnSave.Enabled = false;
            try
            {
                using (UiFeedback.ShowBusy(this, "Saving supplier..."))
                {
                    await ApiClient.PostAsync<object, SupplierDto>(
                        string.Format("tenant/{0}/suppliers", Session.CompanyId),
                        new { supplierCode = "", supplierName = txtName.Text.Trim(), contactPerson = txtContactPerson.Text.Trim(), contactNumber = txtPhone.Text.Trim(), email = txtEmail.Text.Trim(), address = txtAddress.Text.Trim() });

                    btnAdd_Click(null, EventArgs.Empty);
                    await RefreshAllAsync();
                }
                UiFeedback.ShowToast(this, "Supplier saved.", ToastType.Success);
            }
            catch (Exception ex) { UiFeedback.ShowToast(this, ex.Message, ToastType.Error); }
            finally { if (!this.IsDisposed) btnSave.Enabled = true; }
        }

        private async Task EditSelectedAsync()
        {
            if (!(gridRecords.CurrentRow?.DataBoundItem is SupplierDto item)) return;
            if (!await frmAccessCodeModal.AuthorizeManagerOrAdminAsync(this, "edit supplier " + item.supplierCode)) return;

            using (var dlg = new Form())
            {
                dlg.Text = "Edit Supplier - " + item.supplierCode;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MaximizeBox = false;
                dlg.BackColor = Theme.PearlWhite;
                dlg.ClientSize = new Size(440, 340);

                var lblN = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(18, 16), Text = "Supplier Name" };
                var txtN = new TextBox { Font = Theme.BodyFont, Location = new Point(18, 36), Size = new Size(400, 25), Text = item.supplierName };
                var lblCp = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(18, 70), Text = "Contact Person" };
                var txtCp = new TextBox { Font = Theme.BodyFont, Location = new Point(18, 90), Size = new Size(400, 25), Text = item.contactPerson };
                var lblPh = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(18, 124), Text = "Contact Number" };
                var txtPh = new TextBox { Font = Theme.BodyFont, Location = new Point(18, 144), Size = new Size(185, 25), Text = item.contactNumber };
                var lblEm = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(218, 124), Text = "Email" };
                var txtEm = new TextBox { Font = Theme.BodyFont, Location = new Point(218, 144), Size = new Size(200, 25), Text = item.email };
                var lblAd = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(18, 178), Text = "Address" };
                var txtAd = new TextBox { Font = Theme.BodyFont, Location = new Point(18, 198), Size = new Size(400, 25), Text = item.address };

                var btnCancel = new Button { DialogResult = DialogResult.Cancel, Location = new Point(206, 282), Size = new Size(96, 36), Text = "Cancel" };
                Theme.StyleSecondaryButton(btnCancel);
                var btnOk = new Button { DialogResult = DialogResult.OK, Location = new Point(314, 282), Size = new Size(104, 36), Text = "Save" };
                Theme.StylePrimaryButton(btnOk);

                dlg.Controls.AddRange(new Control[] { lblN, txtN, lblCp, txtCp, lblPh, txtPh, lblEm, txtEm, lblAd, txtAd, btnCancel, btnOk });
                dlg.AcceptButton = btnOk;
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                if (string.IsNullOrWhiteSpace(txtN.Text)) return;
                if (!Theme.Confirm("Save supplier changes?", "Confirm")) return;

                using (UiFeedback.ShowBusy(this, "Updating supplier..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("tenant/{0}/suppliers/{1}", Session.CompanyId, item.supplierId),
                        new { supplierCode = item.supplierCode, supplierName = txtN.Text.Trim(), contactPerson = txtCp.Text.Trim(), contactNumber = txtPh.Text.Trim(), email = txtEm.Text.Trim(), address = txtAd.Text.Trim() });
                    await RefreshAllAsync();
                }
                UiFeedback.ShowToast(this, "Supplier updated.", ToastType.Success);
            }
        }

        private async void btnArchive_Click(object sender, EventArgs e)
        {
            if (!(gridRecords.CurrentRow?.DataBoundItem is SupplierDto item)) return;
            if (!Theme.Confirm(string.Format("Archive supplier '{0}'?", item.supplierName), "Confirm Archive")) return;
            try
            {
                using (UiFeedback.ShowBusy(this, "Archiving..."))
                {
                    await ApiClient.PutAsync<object, object>(string.Format("tenant/{0}/suppliers/{1}/archive", Session.CompanyId, item.supplierId), new { });
                    await RefreshAllAsync();
                }
                UiFeedback.ShowToast(this, "Archived " + item.supplierName, ToastType.Info);
            }
            catch (Exception ex) { UiFeedback.ShowToast(this, ex.Message, ToastType.Error); }
        }

        private async void btnRestore_Click(object sender, EventArgs e)
        {
            if (!(gridRecords.CurrentRow?.DataBoundItem is SupplierDto item)) return;
            if (!Theme.Confirm(string.Format("Restore supplier '{0}'?", item.supplierName), "Confirm Restore")) return;
            try
            {
                using (UiFeedback.ShowBusy(this, "Restoring..."))
                {
                    await ApiClient.PutAsync<object, object>(string.Format("tenant/{0}/suppliers/{1}/restore", Session.CompanyId, item.supplierId), new { });
                    await RefreshAllAsync();
                }
                UiFeedback.ShowToast(this, "Restored " + item.supplierName, ToastType.Success);
            }
            catch (Exception ex) { UiFeedback.ShowToast(this, ex.Message, ToastType.Error); }
        }

        private class SupplierDto { public int supplierId { get; set; } public string supplierCode { get; set; } public string supplierName { get; set; } public string contactPerson { get; set; } public string contactNumber { get; set; } public string email { get; set; } public string address { get; set; } public bool isActive { get; set; } public DateTime? archivedAt { get; set; } public DateTime createdAt { get; set; } }
        private class ProductItem { public int productId { get; set; } public string productCode { get; set; } public string productName { get; set; } public string itemType { get; set; } public string unit { get; set; } public string DisplayName => string.Format("[{0}] {1} ({2})", itemType, productName, unit); }
        private class PoDto { public int purchaseOrderId { get; set; } public string poNumber { get; set; } public int supplierId { get; set; } public string supplierName { get; set; } public int productId { get; set; } public string productName { get; set; } public string unit { get; set; } public decimal quantity { get; set; } public decimal unitCost { get; set; } public decimal totalCost { get; set; } public string status { get; set; } public DateTime orderDate { get; set; } }
        private class SupplierSpendDto { public int supplierId { get; set; } public string supplierCode { get; set; } public string supplierName { get; set; } public int totalOrders { get; set; } public int receivedOrders { get; set; } public decimal totalSpent { get; set; } public decimal pendingAmount { get; set; } public DateTime? lastPurchaseDate { get; set; } }
    }
}