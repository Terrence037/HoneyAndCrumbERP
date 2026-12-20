using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public class frmEditOrder : Form
    {
        private readonly int _orderId;
        private int? _branchId;   // the order's own branch, sent back unchanged when saving
        private readonly BindingList<EditOrderLine> _lines = new BindingList<EditOrderLine>();
        private readonly Dictionary<int, int> _originalQtyByProduct = new Dictionary<int, int>();
        private List<CustomerDto> _customers = new List<CustomerDto>();
        private List<ProductDto> _products = new List<ProductDto>();
        private decimal _paidAmount;
        private string _orderNumber;

        private ComboBox _cboCustomer;
        private ComboBox _cboProduct;
        private NumericUpDown _numQty;
        private DataGridView _gridLines;
        private Label _lblVatInfo;
        private Button _btnSave;

        public frmEditOrder(int orderId)
        {
            _orderId = orderId;
            InitializeModal();
        }

        private void InitializeModal()
        {
            this.Text = "Edit Order Transaction";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.BackColor = Theme.Cream;
            this.ClientSize = new Size(840, 560);
            this.Padding = new Padding(14);

            var pnlTop = new Panel
            {
                BackColor = Theme.PearlWhite,
                BorderStyle = BorderStyle.FixedSingle,
                Dock = DockStyle.Top,
                Height = 114
            };

            var lblCust = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(14, 10), Text = "Customer" };
            _cboCustomer = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.BodyFont, Location = new Point(14, 30), Size = new Size(340, 25) };

            var btnSearchCust = new Button { Location = new Point(362, 27), Size = new Size(100, 30), Text = "Search..." };
            Theme.StyleSecondaryButton(btnSearchCust);
            btnSearchCust.Click += (s, e) => PickCustomer();

            var lblProd = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(14, 62), Text = "Add / Update Menu Item" };
            _cboProduct = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.BodyFont, Location = new Point(14, 82), Size = new Size(270, 25) };

            var btnSearchProd = new Button { Location = new Point(292, 79), Size = new Size(100, 30), Text = "Search..." };
            Theme.StyleSecondaryButton(btnSearchProd);
            btnSearchProd.Click += (s, e) => PickProduct();

            _numQty = new NumericUpDown { DecimalPlaces = 0, Minimum = 1, Maximum = 10000, Value = 1, Font = Theme.BodyFont, Location = new Point(402, 82), Size = new Size(74, 25) };

            var btnAdd = new Button { Location = new Point(486, 77), Size = new Size(120, 32), Text = "Add Item" };
            Theme.StyleDarkButton(btnAdd);
            btnAdd.Click += (s, e) => AddItem();

            var btnRemove = new Button { Location = new Point(616, 77), Size = new Size(175, 32), Text = "Remove Selected Line" };
            Theme.StyleDangerButton(btnRemove);
            btnRemove.Click += (s, e) =>
            {
                if (_gridLines.CurrentRow?.DataBoundItem is EditOrderLine line)
                {
                    _lines.Remove(line);
                    UpdateSummary();
                }
            };

            pnlTop.Controls.AddRange(new Control[] { lblCust, _cboCustomer, btnSearchCust, lblProd, _cboProduct, btnSearchProd, _numQty, btnAdd, btnRemove });

            _gridLines = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, DataSource = _lines };
            Theme.StyleDataGrid(_gridLines);

            var pnlBottom = new Panel
            {
                BackColor = Theme.PearlWhite,
                BorderStyle = BorderStyle.FixedSingle,
                Dock = DockStyle.Bottom,
                Height = 84
            };

            _lblVatInfo = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Theme.Espresso,
                Location = new Point(14, 14),
                Size = new Size(510, 56),
                Text = "Loading order..."
            };

            var btnCancel = new Button { DialogResult = DialogResult.Cancel, Location = new Point(540, 22), Size = new Size(110, 40), Text = "Cancel" };
            Theme.StyleSecondaryButton(btnCancel);

            _btnSave = new Button { Location = new Point(660, 22), Size = new Size(140, 40), Text = "Save Changes" };
            Theme.StylePrimaryButton(_btnSave);
            _btnSave.Click += async (s, e) => await SaveAsync();

            pnlBottom.Controls.AddRange(new Control[] { _lblVatInfo, btnCancel, _btnSave });

            this.Controls.Add(_gridLines);
            this.Controls.Add(pnlTop);
            this.Controls.Add(pnlBottom);
            this.Load += async (s, e) => await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                using (UiFeedback.ShowBusy(this, "Loading order details..."))
                {
                    _customers = await ApiClient.GetAsync<List<CustomerDto>>(string.Format("tenant/{0}/customers", Session.CompanyId)) ?? new List<CustomerDto>();
                    _products = await ApiClient.GetAsync<List<ProductDto>>(string.Format("tenant/{0}/products", Session.CompanyId)) ?? new List<ProductDto>();
                    var detail = await ApiClient.GetAsync<OrderDetailDto>(string.Format("tenant/{0}/orders/{1}", Session.CompanyId, _orderId));
                    _branchId = detail != null ? detail.branchId : null;
                    if (this.IsDisposed) return;

                    _orderNumber = detail.orderNumber;
                    _paidAmount = detail.paidAmount;
                    this.Text = "Edit Order " + _orderNumber;

                    _cboCustomer.DataSource = _customers;
                    _cboCustomer.DisplayMember = "customerName";
                    _cboCustomer.ValueMember = "customerId";
                    _cboCustomer.SelectedValue = detail.customerId;

                    _cboProduct.DataSource = _products;
                    _cboProduct.DisplayMember = "DisplayText";
                    _cboProduct.ValueMember = "productId";

                    _lines.Clear();
                    _originalQtyByProduct.Clear();
                    foreach (var it in detail.items ?? new List<ItemDto>())
                    {
                        int q = Convert.ToInt32(it.quantity);
                        _originalQtyByProduct[it.productId] = (_originalQtyByProduct.ContainsKey(it.productId) ? _originalQtyByProduct[it.productId] : 0) + q;
                        _lines.Add(new EditOrderLine
                        {
                            ProductId = it.productId,
                            Product = it.productName,
                            Qty = q,
                            UnitPrice = it.unitPrice,
                            LineTotal = it.lineTotal
                        });
                    }

                    if (_gridLines.Columns["ProductId"] != null) _gridLines.Columns["ProductId"].Visible = false;
                    if (_gridLines.Columns["UnitPrice"] != null) _gridLines.Columns["UnitPrice"].DefaultCellStyle.Format = "₱#,##0.00";
                    if (_gridLines.Columns["LineTotal"] != null) _gridLines.Columns["LineTotal"].DefaultCellStyle.Format = "₱#,##0.00";
                    UpdateSummary();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load order: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void PickCustomer()
        {
            var choices = _customers.Select(c => new SearchChoice { Id = c.customerId, Code = c.customerCode, Name = c.customerName, Details = c.contactNumber }).ToList();
            using (var modal = new frmSearchModal("Search Customer", choices))
            {
                if (modal.ShowDialog(this) == DialogResult.OK && modal.SelectedChoice != null)
                    _cboCustomer.SelectedValue = modal.SelectedChoice.Id;
            }
        }

        private void PickProduct()
        {
            var choices = _products.Select(p => new SearchChoice
            {
                Id = p.productId,
                Code = p.productCode,
                Name = p.productName,
                Details = p.hasInventory ? string.Format("₱{0:N2} • Stock: {1:0}", p.unitPrice, p.quantityOnHand ?? 0m) : string.Format("₱{0:N2}", p.unitPrice)
            }).ToList();

            using (var modal = new frmSearchModal("Search Menu Item", choices))
            {
                if (modal.ShowDialog(this) == DialogResult.OK && modal.SelectedChoice != null)
                    _cboProduct.SelectedValue = modal.SelectedChoice.Id;
            }
        }

        private void AddItem()
        {
            if (!(_cboProduct.SelectedItem is ProductDto prod)) return;
            int qty;
            if (!int.TryParse(_numQty.Text.Trim(), out qty) || qty <= 0)
            {
                MessageBox.Show("Quantity must be a positive whole number.", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var existing = _lines.FirstOrDefault(l => l.ProductId == prod.productId);
            int nextTotalQty = qty + (existing == null ? 0 : existing.Qty);

            if (prod.hasInventory)
            {
                int origQty = _originalQtyByProduct.ContainsKey(prod.productId) ? _originalQtyByProduct[prod.productId] : 0;
                decimal effectiveAvailable = (prod.quantityOnHand ?? 0m) + origQty;
                if (nextTotalQty > effectiveAvailable)
                {
                    MessageBox.Show(string.Format("Insufficient stock for '{0}'. Max allowed (including current order): {1:0}.",
                        prod.productName, effectiveAvailable), "Insufficient Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (existing != null)
            {
                existing.Qty = nextTotalQty;
                existing.LineTotal = existing.Qty * existing.UnitPrice;
                _gridLines.Refresh();
            }
            else
            {
                _lines.Add(new EditOrderLine
                {
                    ProductId = prod.productId,
                    Product = prod.productName,
                    Qty = qty,
                    UnitPrice = prod.unitPrice,
                    LineTotal = qty * prod.unitPrice
                });
            }
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            decimal total = _lines.Sum(l => l.LineTotal);
            decimal vatable = Math.Round(total / 1.12m, 2, MidpointRounding.AwayFromZero);
            decimal vat = total - vatable;
            decimal bal = total - _paidAmount;
            _lblVatInfo.Text = string.Format(
                "Total: ₱{0:N2}  (VATable: ₱{1:N2} | 12% VAT: ₱{2:N2})\nPaid so far: ₱{3:N2}  •  New Balance: ₱{4:N2}",
                total, vatable, vat, _paidAmount, bal);
        }

        private async Task SaveAsync()
        {
            if (!(_cboCustomer.SelectedItem is CustomerDto cust) || _lines.Count == 0)
            {
                MessageBox.Show("Select a customer and keep at least one item.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal newTotal = _lines.Sum(l => l.LineTotal);
            if (newTotal < _paidAmount)
            {
                MessageBox.Show(string.Format("New total (₱{0:N2}) cannot be less than already paid amount (₱{1:N2}). Edit the payment first.",
                    newTotal, _paidAmount), "Cannot Reduce Below Paid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Theme.Confirm(string.Format("Save changes to {0} (New Total: ₱{1:N2})?", _orderNumber, newTotal), "Confirm Edit Order"))
                return;

            _btnSave.Enabled = false;
            try
            {
                using (UiFeedback.ShowBusy(this, "Saving edited order & recalculating stock/VAT..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("tenant/{0}/orders/{1}", Session.CompanyId, _orderId),
                        new
                        {
                            customerId = cust.customerId,
                            branchId = _branchId,
                            items = _lines.Select(l => new { productId = l.ProductId, quantity = (decimal)l.Qty }).ToList()
                        });
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Edit failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed) _btnSave.Enabled = true;
            }
        }

        private class CustomerDto { public int customerId { get; set; } public string customerCode { get; set; } public string customerName { get; set; } public string contactNumber { get; set; } }
        private class ProductDto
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
        private class OrderDetailDto
        {
            public string orderNumber { get; set; }
            public int customerId { get; set; }
            public int? branchId { get; set; }
            public decimal paidAmount { get; set; }
            public List<ItemDto> items { get; set; }
        }
        private class ItemDto { public int productId { get; set; } public string productName { get; set; } public decimal quantity { get; set; } public decimal unitPrice { get; set; } public decimal lineTotal { get; set; } }
        private class EditOrderLine { public int ProductId { get; set; } public string Product { get; set; } public int Qty { get; set; } public decimal UnitPrice { get; set; } public decimal LineTotal { get; set; } }
    }
}