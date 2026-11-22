using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmSales : Form
    {
        private readonly BindingList<OrderLine> _lines = new BindingList<OrderLine>();

        public frmSales()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridLines);
            Theme.StyleDarkButton(btnAddItem);
            Theme.StylePrimaryButton(btnSaveOrder);
            Theme.StyleSecondaryButton(btnClearOrder);
            gridLines.DataSource = _lines;
        }

        private async void frmSales_Load(object sender, EventArgs e)
        {
            try
            {
                var customers = await ApiClient.GetAsync<List<CustomerItem>>(
                    string.Format("tenant/{0}/customers", Session.CompanyId));
                cboCustomer.DataSource = customers;
                cboCustomer.DisplayMember = "customerName";
                cboCustomer.ValueMember = "customerId";

                var products = await ApiClient.GetAsync<List<ProductItem>>(
                    string.Format("tenant/{0}/products", Session.CompanyId));
                cboProduct.DataSource = products;
                cboProduct.DisplayMember = "productName";
                cboProduct.ValueMember = "productId";

                if (gridLines.Columns["ProductId"] != null) gridLines.Columns["ProductId"].Visible = false;
                if (gridLines.Columns["UnitPrice"] != null) gridLines.Columns["UnitPrice"].DefaultCellStyle.Format = "₱#,##0.00";
                if (gridLines.Columns["Amount"] != null) gridLines.Columns["Amount"].DefaultCellStyle.Format = "₱#,##0.00";
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Failed to load lists: " + ex.Message;
            }
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (!(cboProduct.SelectedItem is ProductItem prod)) return;
            decimal qty = numQty.Value;

            var existing = _lines.FirstOrDefault(l => l.ProductId == prod.productId);
            if (existing != null)
            {
                existing.Qty += qty;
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

            UpdateTotal();
        }

        private void btnClearOrder_Click(object sender, EventArgs e)
        {
            _lines.Clear();
            UpdateTotal();
            lblStatus.Text = string.Empty;
        }

        private void UpdateTotal()
        {
            decimal total = _lines.Sum(l => l.Amount);
            lblTotal.Text = string.Format("Total: ₱{0:N2}", total);
        }

        private async void btnSaveOrder_Click(object sender, EventArgs e)
        {
            if (!(cboCustomer.SelectedItem is CustomerItem cust) || _lines.Count == 0)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Select a customer and add at least one item.";
                return;
            }

            btnSaveOrder.Enabled = false;
            try
            {
                var req = new
                {
                    customerId = cust.customerId,
                    items = _lines.Select(l => new { productId = l.ProductId, quantity = l.Qty }).ToList()
                };

                var created = await ApiClient.PostAsync<object, CreatedOrderDto>(
                    string.Format("tenant/{0}/orders", Session.CompanyId), req);

                _lines.Clear();
                UpdateTotal();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("Order {0} saved (₱{1:N2}).", created.orderNumber, created.totalAmount);
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Save failed: " + ex.Message;
            }
            finally { btnSaveOrder.Enabled = true; }
        }

        private class CustomerItem { public int customerId { get; set; } public string customerName { get; set; } }
        private class ProductItem { public int productId { get; set; } public string productName { get; set; } public decimal unitPrice { get; set; } }
        private class CreatedOrderDto { public string orderNumber { get; set; } public decimal totalAmount { get; set; } }
        private class OrderLine
        {
            public int ProductId { get; set; }
            public string Product { get; set; }
            public decimal Qty { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal Amount { get; set; }
        }
    }
}