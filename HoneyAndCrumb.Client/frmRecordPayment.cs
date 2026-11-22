using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmRecordPayment : Form
    {
        public frmRecordPayment()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridOrders);
            Theme.StylePrimaryButton(btnPay);
            cboMethod.SelectedIndex = 0;
        }

        private async void frmRecordPayment_Load(object sender, EventArgs e) => await LoadOrdersAsync();

        private async Task LoadOrdersAsync()
        {
            try
            {
                var orders = await ApiClient.GetAsync<List<OrderDto>>(
                    string.Format("tenant/{0}/orders", Session.CompanyId));
                gridOrders.DataSource = orders;

                if (gridOrders.Columns["orderId"] != null) gridOrders.Columns["orderId"].HeaderText = "ID";
                if (gridOrders.Columns["orderNumber"] != null) gridOrders.Columns["orderNumber"].HeaderText = "Order #";
                if (gridOrders.Columns["customerId"] != null) gridOrders.Columns["customerId"].Visible = false;
                if (gridOrders.Columns["customerName"] != null) gridOrders.Columns["customerName"].HeaderText = "Customer";
                if (gridOrders.Columns["totalAmount"] != null) gridOrders.Columns["totalAmount"].DefaultCellStyle.Format = "₱#,##0.00";
                if (gridOrders.Columns["paidAmount"] != null) gridOrders.Columns["paidAmount"].DefaultCellStyle.Format = "₱#,##0.00";
                if (gridOrders.Columns["balance"] != null) gridOrders.Columns["balance"].DefaultCellStyle.Format = "₱#,##0.00";
                if (gridOrders.Columns["DisplayText"] != null) gridOrders.Columns["DisplayText"].Visible = false;

                var unpaid = orders.Where(o => o.balance > 0).ToList();
                cboOrder.DataSource = unpaid;
                cboOrder.DisplayMember = "DisplayText";
                cboOrder.ValueMember = "orderId";
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Load failed: " + ex.Message;
            }
        }

        private void cboOrder_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboOrder.SelectedItem is OrderDto ord)
                numAmount.Value = ord.balance > 0 ? ord.balance : 0;
        }

        private async void btnPay_Click(object sender, EventArgs e)
        {
            if (!(cboOrder.SelectedItem is OrderDto ord) || numAmount.Value <= 0)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Select an unpaid order and enter an amount > 0.";
                return;
            }

            btnPay.Enabled = false;
            try
            {
                await ApiClient.PostAsync<object, object>(
                    string.Format("tenant/{0}/orders/{1}/payments", Session.CompanyId, ord.orderId),
                    new { amount = numAmount.Value, paymentMethod = cboMethod.SelectedItem.ToString(), referenceNumber = txtRef.Text.Trim() });

                txtRef.Clear();
                await LoadOrdersAsync();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = "Payment recorded for " + ord.orderNumber;
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Payment failed: " + ex.Message;
            }
            finally { btnPay.Enabled = true; }
        }

        private class OrderDto
        {
            public int orderId { get; set; }
            public string orderNumber { get; set; }
            public int customerId { get; set; }
            public string customerName { get; set; }
            public DateTime orderDate { get; set; }
            public decimal totalAmount { get; set; }
            public decimal paidAmount { get; set; }
            public decimal balance { get; set; }
            public string orderStatus { get; set; }
            public string paymentStatus { get; set; }
            public string DisplayText { get { return string.Format("{0} — {1} (Bal: ₱{2:N2})", orderNumber, customerName, balance); } }
        }
    }
}