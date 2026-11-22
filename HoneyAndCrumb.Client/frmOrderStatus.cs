using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmOrderStatus : Form
    {
        public frmOrderStatus()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridOrders);
            Theme.StylePrimaryButton(btnUpdate);
            Theme.StyleSecondaryButton(btnRefresh);
            cboStatus.SelectedIndex = 0;
        }

        private async void frmOrderStatus_Load(object sender, EventArgs e) => await LoadOrdersAsync();
        private async void btnRefresh_Click(object sender, EventArgs e) => await LoadOrdersAsync();

        private async Task LoadOrdersAsync()
        {
            try
            {
                var orders = await ApiClient.GetAsync<List<OrderRow>>(
                    string.Format("tenant/{0}/orders", Session.CompanyId));
                gridOrders.DataSource = orders;
                if (gridOrders.Columns["orderId"] != null) gridOrders.Columns["orderId"].HeaderText = "ID";
                if (gridOrders.Columns["orderNumber"] != null) gridOrders.Columns["orderNumber"].HeaderText = "Order #";
                if (gridOrders.Columns["customerName"] != null) gridOrders.Columns["customerName"].HeaderText = "Customer";
                if (gridOrders.Columns["totalAmount"] != null) gridOrders.Columns["totalAmount"].DefaultCellStyle.Format = "₱#,##0.00";
                if (gridOrders.Columns["orderStatus"] != null) gridOrders.Columns["orderStatus"].HeaderText = "Order Status";
                if (gridOrders.Columns["paymentStatus"] != null) gridOrders.Columns["paymentStatus"].HeaderText = "Payment";
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("{0} order(s) loaded.", orders.Count);
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Load failed: " + ex.Message;
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (gridOrders.CurrentRow == null) return;
            var ord = gridOrders.CurrentRow.DataBoundItem as OrderRow;
            if (ord == null || cboStatus.SelectedItem == null) return;

            btnUpdate.Enabled = false;
            try
            {
                string status = cboStatus.SelectedItem.ToString();
                await ApiClient.PutAsync<object, object>(
                    string.Format("tenant/{0}/orders/{1}/status", Session.CompanyId, ord.orderId),
                    new { orderStatus = status });
                await LoadOrdersAsync();
                lblStatus.Text = string.Format("{0} updated to {1}.", ord.orderNumber, status);
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Update failed: " + ex.Message;
            }
            finally { btnUpdate.Enabled = true; }
        }

        private class OrderRow
        {
            public int orderId { get; set; }
            public string orderNumber { get; set; }
            public string customerName { get; set; }
            public DateTime orderDate { get; set; }
            public decimal totalAmount { get; set; }
            public string orderStatus { get; set; }
            public string paymentStatus { get; set; }
        }
    }
}