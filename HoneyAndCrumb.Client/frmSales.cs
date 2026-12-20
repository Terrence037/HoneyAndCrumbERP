using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmSales : Form
    {
        private readonly BindingList<OrderLine> _lines = new BindingList<OrderLine>();
        private List<CustomerItem> _customers = new List<CustomerItem>();
        private List<ProductItem> _products = new List<ProductItem>();
        private ComboBox _cboBranch;

        public frmSales()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridLines);
            Theme.StyleSecondaryButton(btnSearchCustomer);
            Theme.StyleSecondaryButton(btnSearchProduct);
            Theme.StyleDarkButton(btnAddItem);
            Theme.StyleDangerButton(btnRemoveItem);
            Theme.StylePrimaryButton(btnSaveOrder);
            Theme.StyleSecondaryButton(btnClearOrder);
            gridLines.DataSource = _lines;
            var lblBr = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new System.Drawing.Point(494, 10), Text = "Branch" };
            _cboBranch = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.BodyFont, Location = new System.Drawing.Point(494, 30), Size = new System.Drawing.Size(210, 25) };
            if (Session.PlanIncludes("Branching"))   // only plans with the Branching module pick a branch
            {
                pnlTop.Controls.Add(lblBr);
                pnlTop.Controls.Add(_cboBranch);
            }

            // Keyboard flow for fast order entry: Enter adds the item, Delete removes the selected line.
            numQty.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                e.Handled = true;
                btnAddItem.PerformClick();
            };
            gridLines.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Delete) return;
                e.Handled = true;
                btnRemoveItem.PerformClick();
            };
        }

        private async void frmSales_Load(object sender, EventArgs e)
        {
            using (UiFeedback.ShowBusy(this, "Loading customers and menu items..."))
            {
                await LoadPickersAsync();
            }
        }

        private async Task LoadPickersAsync()
        {
            try
            {
                _customers = await ApiClient.GetAsync<List<CustomerItem>>(
                    string.Format("tenant/{0}/customers", Session.CompanyId)) ?? new List<CustomerItem>();
                if (this.IsDisposed) return;

                cboCustomer.DataSource = _customers;
                cboCustomer.DisplayMember = "customerName";
                cboCustomer.ValueMember = "customerId";

                _products = await ApiClient.GetAsync<List<ProductItem>>(
                    string.Format("tenant/{0}/products?itemType=Menu", Session.CompanyId)) ?? new List<ProductItem>();
                if (this.IsDisposed) return;

                cboProduct.DataSource = _products;
                cboProduct.DisplayMember = "DisplayText";
                cboProduct.ValueMember = "productId";
                var branches = Session.PlanIncludes("Branching")
                    ? (await ApiClient.GetAsync<List<BranchItem>>(string.Format("tenant/{0}/branches", Session.CompanyId)) ?? new List<BranchItem>())
                    : new List<BranchItem>();
                if (this.IsDisposed) return;
                var brList = new List<BranchItem> { new BranchItem { branchId = 0, branchName = "(Main Bakery)" } };
                brList.AddRange(branches);
                _cboBranch.DataSource = brList;
                _cboBranch.DisplayMember = "branchName";
                _cboBranch.ValueMember = "branchId";
                if (Session.BranchId.HasValue && Session.BranchId.Value > 0) { _cboBranch.SelectedValue = Session.BranchId.Value; if (!string.Equals(Session.Role, "Owner", StringComparison.OrdinalIgnoreCase)) _cboBranch.Enabled = false; }

                if (gridLines.Columns["ProductId"] != null) gridLines.Columns["ProductId"].Visible = false;
                if (gridLines.Columns["UnitPrice"] != null) gridLines.Columns["UnitPrice"].DefaultCellStyle.Format = "₱#,##0.00";
                if (gridLines.Columns["Amount"] != null) gridLines.Columns["Amount"].DefaultCellStyle.Format = "₱#,##0.00";
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Failed to load lists: " + ex.Message;
            }
        }

        private void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCustomer.SelectedItem is CustomerItem cust)
                lblSummaryCustomer.Text = "Customer: " + cust.customerName;
        }

        private void btnSearchCustomer_Click(object sender, EventArgs e)
        {
            var choices = _customers.Select(c => new SearchChoice
            {
                Id = c.customerId,
                Code = c.customerCode,
                Name = c.customerName,
                Details = c.contactNumber
            }).ToList();

            using (var modal = new frmSearchModal("Search Customer", choices))
            {
                if (modal.ShowDialog(this) == DialogResult.OK && modal.SelectedChoice != null)
                {
                    cboCustomer.SelectedValue = modal.SelectedChoice.Id;
                }
            }
        }

        private void btnSearchProduct_Click(object sender, EventArgs e)
        {
            var choices = _products.Select(p => new SearchChoice
            {
                Id = p.productId,
                Code = p.productCode,
                Name = p.productName,
                Details = p.hasInventory
                    ? string.Format("₱{0:N2}  •  Stock: {1:0}", p.unitPrice, p.quantityOnHand ?? 0m)
                    : string.Format("₱{0:N2}", p.unitPrice)
            }).ToList();

            using (var modal = new frmSearchModal("Search Menu Item", choices))
            {
                if (modal.ShowDialog(this) == DialogResult.OK && modal.SelectedChoice != null)
                {
                    cboProduct.SelectedValue = modal.SelectedChoice.Id;
                }
            }
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (!(cboProduct.SelectedItem is ProductItem prod))
            {
                MessageBox.Show("Please select a menu item.", "Invalid Item", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int qty;
            if (!int.TryParse(numQty.Text.Trim(), out qty) || qty <= 0)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Quantity must be a positive whole number (1, 2, 3...).";
                UiFeedback.ShowToast(this, "Quantity must be a whole positive number.", ToastType.Error);
                numQty.Focus();
                return;
            }

            var existing = _lines.FirstOrDefault(l => l.ProductId == prod.productId);
            int totalQtyAfterAdd = qty + (existing == null ? 0 : existing.Qty);

            if (prod.hasInventory)
            {
                decimal stock = prod.quantityOnHand ?? 0m;
                if (stock <= 0)
                {
                    UiFeedback.ShowToast(this, string.Format("'{0}' is out of stock.", prod.productName), ToastType.Warning);
                    return;
                }
                if (totalQtyAfterAdd > stock)
                {
                    UiFeedback.ShowToast(this, string.Format("Insufficient stock: only {0:0} left.", stock), ToastType.Warning);
                    return;
                }
            }

            if (existing != null)
            {
                existing.Qty = totalQtyAfterAdd;
                existing.Amount = existing.Qty * existing.UnitPrice;
                gridLines.Refresh();
            }
            else
            {
                _lines.Add(new OrderLine
                {
                    ProductId = prod.productId,
                    Product = prod.productName,
                    Qty = qty,
                    UnitPrice = prod.unitPrice,
                    Amount = qty * prod.unitPrice
                });
            }

            lblStatus.ForeColor = Theme.WalnutBrown;
            lblStatus.Text = string.Format("Added {0} × {1}.", qty, prod.productName);
            UpdateTotal();
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (!(gridLines.CurrentRow?.DataBoundItem is OrderLine line)) return;
            _lines.Remove(line);
            UpdateTotal();
        }

        private void btnClearOrder_Click(object sender, EventArgs e)
        {
            if (_lines.Count > 0 && !Theme.Confirm("Clear all items from the current cart?", "Clear Cart"))
                return;
            _lines.Clear();
            UpdateTotal();
            lblStatus.Text = string.Empty;
        }

        private void UpdateTotal()
        {
            int units = _lines.Sum(l => l.Qty);
            decimal total = _lines.Sum(l => l.Amount);
            decimal vatable = Math.Round(total / 1.12m, 2, MidpointRounding.AwayFromZero);
            decimal vat = total - vatable;

            lblItemsCountVal.Text = units.ToString();
            lblVatableVal.Text = string.Format("₱{0:N2}", vatable);
            lblVatVal.Text = string.Format("₱{0:N2}", vat);
            lblTotal.Text = string.Format("₱{0:N2}", total);
        }

        private async void btnSaveOrder_Click(object sender, EventArgs e)
        {
            if (!(cboCustomer.SelectedItem is CustomerItem cust) || _lines.Count == 0)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Select a valid customer and add at least one item.";
                return;
            }

            decimal total = _lines.Sum(l => l.Amount);
            if (!Theme.Confirm(string.Format("Submit order for {0} totaling ₱{1:N2}?", cust.customerName, total), "Confirm Submit Order"))
                return;

            btnSaveOrder.Enabled = false;
            try
            {
                var req = new
                {
                    customerId = cust.customerId,
                    branchId = (_cboBranch.SelectedItem is BranchItem sb && sb.branchId > 0) ? (int?)sb.branchId : null,
                    items = _lines.Select(l => new { productId = l.ProductId, quantity = (decimal)l.Qty }).ToList()
                };

                CreatedOrderDto created;
                using (UiFeedback.ShowBusy(this, "Submitting order & updating inventory..."))
                {
                    created = await ApiClient.PostAsync<object, CreatedOrderDto>(
                        string.Format("tenant/{0}/orders", Session.CompanyId), req);

                    _lines.Clear();
                    UpdateTotal();
                    await LoadPickersAsync();
                }

                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = string.Format("✓ Order {0} submitted (₱{1:N2}). Stock updated.", created.orderNumber, created.totalAmount);
                UiFeedback.ShowToast(this, string.Format("Order {0} submitted (₱{1:N2})!", created.orderNumber, created.totalAmount), ToastType.Success);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Save failed: " + ex.Message;
                UiFeedback.ShowToast(this, "Order failed: " + ex.Message, ToastType.Error);
            }
            finally
            {
                if (!this.IsDisposed) btnSaveOrder.Enabled = true;
            }
        }

        private class BranchItem { public int branchId { get; set; } public string branchName { get; set; } }
        private class CustomerItem
        {
            public int customerId { get; set; }
            public string customerCode { get; set; }
            public string customerName { get; set; }
            public string contactNumber { get; set; }
        }

        private class ProductItem
        {
            public int productId { get; set; }
            public string productCode { get; set; }
            public string productName { get; set; }
            public decimal unitPrice { get; set; }
            public decimal? quantityOnHand { get; set; }
            public bool hasInventory { get; set; }
            public string DisplayText => hasInventory
                ? string.Format("{0} — ₱{1:N2} (Stock: {2:0})", productName, unitPrice, quantityOnHand ?? 0m)
                : string.Format("{0} — ₱{1:N2}", productName, unitPrice);
        }

        private class CreatedOrderDto { public string orderNumber { get; set; } public decimal totalAmount { get; set; } }
        private class OrderLine
        {
            public int ProductId { get; set; }
            public string Product { get; set; }
            public int Qty { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal Amount { get; set; }
        }
    }
}