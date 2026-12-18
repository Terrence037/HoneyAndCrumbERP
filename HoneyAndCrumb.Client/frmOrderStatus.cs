using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmOrderStatus : Form
    {
        private List<OrderRow> _allOrders = new List<OrderRow>();
        private string _searchQuery = string.Empty; 

        public frmOrderStatus()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridOrders);
            Theme.StylePrimaryButton(btnUpdate);
            Theme.StyleDarkButton(btnViewBreakdown);
            var btnEditOrder = new Button
            {
                Location = new System.Drawing.Point(763, 28),
                Size = new System.Drawing.Size(145, 38),
                Text = "Edit Order"
            };
            Theme.StyleSecondaryButton(btnRefresh);
            btnEditOrder.Click += async (s, e) => await EditSelectedOrderAsync();
            pnlControls.Controls.Add(btnEditOrder);
            cboStatus.SelectedIndex = 0;
            gridOrders.SelectionChanged += gridOrders_SelectionChanged;

            Theme.AddSearchBar(this, gridOrders, "Search Orders:", q =>
            {
                _searchQuery = q;
                BindGrid();
            });
        }

        private void gridOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (!(gridOrders.CurrentRow?.DataBoundItem is OrderRow ord)) return;
            int idx = cboStatus.FindStringExact(ord.orderStatus);
            if (idx >= 0) cboStatus.SelectedIndex = idx;
        }
        private async void frmOrderStatus_Load(object sender, EventArgs e)
        {
            using (UiFeedback.ShowBusy(this, "Loading orders..."))
            {
                await LoadOrdersAsync();
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            using (UiFeedback.ShowBusy(this, "Refreshing orders..."))
            {
                await LoadOrdersAsync();
            }
        }

        private async Task LoadOrdersAsync()
        {
            try
            {
                _allOrders = await ApiClient.GetAsync<List<OrderRow>>(
                    string.Format("tenant/{0}/orders", Session.CompanyId)) ?? new List<OrderRow>();
                foreach (var o in _allOrders) o.orderDate = o.orderDate.ToLocalTime();
                BindGrid();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("{0} order(s) loaded.", _allOrders.Count);
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Load failed: " + ex.Message;
            }
        }
        private void BindGrid()
        {
            string q = (_searchQuery ?? "").ToLowerInvariant();
            var rows = string.IsNullOrEmpty(q)
                ? _allOrders
                : _allOrders.Where(o =>
                    (o.orderNumber ?? "").ToLowerInvariant().Contains(q) ||
                    (o.customerName ?? "").ToLowerInvariant().Contains(q) ||
                    (o.orderStatus ?? "").ToLowerInvariant().Contains(q) ||
                    (o.paymentStatus ?? "").ToLowerInvariant().Contains(q)).ToList();

            gridOrders.DataSource = rows;
            if (gridOrders.Columns["orderId"] != null) gridOrders.Columns["orderId"].HeaderText = "ID";
            if (gridOrders.Columns["orderNumber"] != null) gridOrders.Columns["orderNumber"].HeaderText = "Order #";
            if (gridOrders.Columns["customerName"] != null) gridOrders.Columns["customerName"].HeaderText = "Customer";
            if (gridOrders.Columns["orderDate"] != null)
            {
                gridOrders.Columns["orderDate"].HeaderText = "Order Date";
                gridOrders.Columns["orderDate"].DefaultCellStyle.Format = "MMM dd, yyyy hh:mm tt";
            }
            if (gridOrders.Columns["totalAmount"] != null) { gridOrders.Columns["totalAmount"].HeaderText = "Total"; gridOrders.Columns["totalAmount"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (gridOrders.Columns["orderStatus"] != null) gridOrders.Columns["orderStatus"].HeaderText = "Order Status";
            if (gridOrders.Columns["paymentStatus"] != null) gridOrders.Columns["paymentStatus"].HeaderText = "Payment";
        }

        private void btnViewBreakdown_Click(object sender, EventArgs e)
        {
            if (!(gridOrders.CurrentRow?.DataBoundItem is OrderRow ord))
            {
                MessageBox.Show("Select an order first.", "Order Breakdown", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (var dlg = new frmOrderDetails(ord.orderId))
            {
                dlg.ShowDialog(this);
            }
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!(gridOrders.CurrentRow?.DataBoundItem is OrderRow ord) || cboStatus.SelectedItem == null) return;

            string status = cboStatus.SelectedItem.ToString();
            if (!Theme.Confirm(string.Format("Change status of {0} from '{1}' to '{2}'?", ord.orderNumber, ord.orderStatus, status), "Confirm Status Update"))
                return;

            btnUpdate.Enabled = false;
            try
            {
                using (UiFeedback.ShowBusy(this, "Updating order status..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("tenant/{0}/orders/{1}/status", Session.CompanyId, ord.orderId),
                        new { orderStatus = status });
                    await LoadOrdersAsync();
                }

                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = string.Format("✓ {0} updated to {1}.", ord.orderNumber, status);
                UiFeedback.ShowToast(this, string.Format("{0} is now {1}.", ord.orderNumber, status), ToastType.Success);
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Update failed: " + ex.Message;
                UiFeedback.ShowToast(this, ex.Message, ToastType.Error);
            }
            finally { btnUpdate.Enabled = true; }
        }

        private async Task EditSelectedOrderAsync()
        {
            if (!(gridOrders.CurrentRow?.DataBoundItem is OrderRow ord))
            {
                MessageBox.Show("Select an order first.", "Edit Order", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.Equals(ord.orderStatus, "Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Cancelled orders cannot be edited.", "Edit Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!await frmAccessCodeModal.AuthorizeManagerOrAdminAsync(this, "edit order " + ord.orderNumber))
                return;

            using (var dlg = new frmEditOrder(ord.orderId))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    await LoadOrdersAsync();
                    UiFeedback.ShowToast(this, string.Format("Order {0} updated.", ord.orderNumber), ToastType.Success);
                }
            }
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