using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmOrderDetails : Form
    {
        private readonly int _orderId;

        public frmOrderDetails(int orderId)
        {
            _orderId = orderId;
            InitializeComponent();
            Theme.StyleDataGrid(gridItems);
            Theme.StyleDataGrid(gridPayments);
            Theme.StyleDarkButton(btnClose);
        }

        private async void frmOrderDetails_Load(object sender, EventArgs e)
        {
            try
            {
                var detail = await ApiClient.GetAsync<OrderDetailDto>(
                    string.Format("tenant/{0}/orders/{1}", Session.CompanyId, _orderId));

                lblOrderTitle.Text = string.Format("Order {0}  —  {1}", detail.orderNumber, detail.customerName);
                lblMeta.Text = string.Format("Date: {0:MMM dd, yyyy hh:mm tt}   |   Branch: {1}   |   Status: {2} ({3})",
                    detail.orderDate.ToLocalTime(), detail.branchName, detail.orderStatus, detail.paymentStatus);
                if (this.IsDisposed) return;
                lblAmounts.Text = string.Format(
                    "Total: ₱{0:N2} (VATable: ₱{1:N2} | 12% VAT: ₱{2:N2})   •   Paid: ₱{3:N2}   •   Bal: ₱{4:N2}",
                    detail.totalAmount, detail.vatableSales, detail.vatAmount, detail.paidAmount, detail.balance);

                gridItems.DataSource = detail.items ?? new List<ItemLineDto>();
                if (gridItems.Columns["orderItemId"] != null) gridItems.Columns["orderItemId"].Visible = false;
                if (gridItems.Columns["productId"] != null) gridItems.Columns["productId"].Visible = false;
                if (gridItems.Columns["productCode"] != null) gridItems.Columns["productCode"].HeaderText = "Code";
                if (gridItems.Columns["productName"] != null) gridItems.Columns["productName"].HeaderText = "Product";
                if (gridItems.Columns["quantity"] != null) gridItems.Columns["quantity"].HeaderText = "Qty";
                if (gridItems.Columns["unitPrice"] != null) { gridItems.Columns["unitPrice"].HeaderText = "Unit Price"; gridItems.Columns["unitPrice"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (gridItems.Columns["lineTotal"] != null) { gridItems.Columns["lineTotal"].HeaderText = "Line Total"; gridItems.Columns["lineTotal"].DefaultCellStyle.Format = "₱#,##0.00"; }

                gridPayments.DataSource = detail.payments ?? new List<PaymentLineDto>();
                if (gridPayments.Columns["paymentId"] != null) gridPayments.Columns["paymentId"].HeaderText = "Payment #";
                if (gridPayments.Columns["amount"] != null) { gridPayments.Columns["amount"].HeaderText = "Amount Paid"; gridPayments.Columns["amount"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (gridPayments.Columns["paymentMethod"] != null) gridPayments.Columns["paymentMethod"].HeaderText = "Mode of Payment";
                if (gridPayments.Columns["referenceNumber"] != null) gridPayments.Columns["referenceNumber"].HeaderText = "Reference #";
                if (gridPayments.Columns["paymentDate"] != null)
                {
                    gridPayments.Columns["paymentDate"].HeaderText = "Payment Date";
                    gridPayments.Columns["paymentDate"].DefaultCellStyle.Format = "MMM dd, yyyy hh:mm tt";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load order breakdown: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private class OrderDetailDto
        {
            public int orderId { get; set; }
            public string orderNumber { get; set; }
            public string customerName { get; set; }
            public string branchName { get; set; }
            public DateTime orderDate { get; set; }
            public decimal totalAmount { get; set; }
            public decimal paidAmount { get; set; }
            public decimal vatableSales { get; set; }
            public decimal vatAmount { get; set; }
            public decimal balance { get; set; }
            public string orderStatus { get; set; }
            public string paymentStatus { get; set; }
            public List<ItemLineDto> items { get; set; }
            public List<PaymentLineDto> payments { get; set; }
        }

        private class ItemLineDto
        {
            public int orderItemId { get; set; }
            public int productId { get; set; }
            public string productCode { get; set; }
            public string productName { get; set; }
            public decimal quantity { get; set; }
            public decimal unitPrice { get; set; }
            public decimal lineTotal { get; set; }
        }

        private class PaymentLineDto
        {
            public int paymentId { get; set; }
            public decimal amount { get; set; }
            public string paymentMethod { get; set; }
            public string referenceNumber { get; set; }
            public DateTime paymentDate { get; set; }
        }
    }
}