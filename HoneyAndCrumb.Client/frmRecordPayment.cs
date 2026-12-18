using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmRecordPayment : Form
    {
        private List<OrderDto> _allOrders = new List<OrderDto>();

        public frmRecordPayment()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridOrders);
            Theme.StyleDataGrid(gridPayments);
            Theme.StylePrimaryButton(btnPay);
            Theme.StyleDarkButton(btnViewBreakdown);
            Theme.MakeSearchable(cboOrder);
            var pnlEditPay = new Panel { Dock = DockStyle.Bottom, Height = 46 };
            var btnEditPayment = new Button
            {
                Location = new System.Drawing.Point(8, 6),
                Size = new System.Drawing.Size(195, 34),
                Text = "Edit Selected Payment"
            };
            Theme.StyleSecondaryButton(btnEditPayment);
            btnEditPayment.Click += async (s, e) => await EditSelectedPaymentAsync();
            pnlEditPay.Controls.Add(btnEditPayment);
            grpBreakdown.Controls.Add(pnlEditPay);
            cboMethod.SelectedIndex = 0;
        }

        private async void frmRecordPayment_Load(object sender, EventArgs e)
        {
            using (UiFeedback.ShowBusy(this, "Loading orders & balances..."))
            {
                await LoadOrdersAsync();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => ApplyFilter();
        private void chkUnpaidOnly_CheckedChanged(object sender, EventArgs e) => ApplyFilter();

        private async Task LoadOrdersAsync()
        {
            try
            {
                _allOrders = await ApiClient.GetAsync<List<OrderDto>>(
                    string.Format("tenant/{0}/orders", Session.CompanyId)) ?? new List<OrderDto>();
                ApplyFilter();

                if (this.IsDisposed) return;
                var unpaid = _allOrders.Where(o =>
                    o.balance > 0 &&
                    !string.Equals(o.orderStatus, "Cancelled", StringComparison.OrdinalIgnoreCase)).ToList();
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

        private void ApplyFilter()
        {
            string q = (txtSearch.Text ?? "").Trim().ToLowerInvariant();
            var filtered = _allOrders.Where(o =>
                (!chkUnpaidOnly.Checked || (o.balance > 0 && !string.Equals(o.orderStatus, "Cancelled", StringComparison.OrdinalIgnoreCase))) &&
                (string.IsNullOrEmpty(q) ||
                 (o.orderNumber ?? "").ToLowerInvariant().Contains(q) ||
                 (o.customerName ?? "").ToLowerInvariant().Contains(q) ||
                 (o.paymentStatus ?? "").ToLowerInvariant().Contains(q)))
                .ToList();

            gridOrders.DataSource = filtered;
            if (gridOrders.Columns["orderId"] != null) gridOrders.Columns["orderId"].HeaderText = "ID";
            if (gridOrders.Columns["orderNumber"] != null) gridOrders.Columns["orderNumber"].HeaderText = "Order #";
            if (gridOrders.Columns["customerId"] != null) gridOrders.Columns["customerId"].Visible = false;
            if (gridOrders.Columns["customerName"] != null) gridOrders.Columns["customerName"].HeaderText = "Customer";
            if (gridOrders.Columns["orderDate"] != null)
            {
                gridOrders.Columns["orderDate"].HeaderText = "Order Date";
                gridOrders.Columns["orderDate"].DefaultCellStyle.Format = "MMM dd, yyyy hh:mm tt";
            }
            if (gridOrders.Columns["totalAmount"] != null) { gridOrders.Columns["totalAmount"].HeaderText = "Total"; gridOrders.Columns["totalAmount"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (gridOrders.Columns["paidAmount"] != null) { gridOrders.Columns["paidAmount"].HeaderText = "Paid"; gridOrders.Columns["paidAmount"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (gridOrders.Columns["balance"] != null) { gridOrders.Columns["balance"].HeaderText = "Balance"; gridOrders.Columns["balance"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (gridOrders.Columns["orderStatus"] != null) gridOrders.Columns["orderStatus"].HeaderText = "Order Status";
            if (gridOrders.Columns["paymentStatus"] != null) gridOrders.Columns["paymentStatus"].HeaderText = "Payment Status";
            if (gridOrders.Columns["DisplayText"] != null) gridOrders.Columns["DisplayText"].Visible = false;
        }

        private async void gridOrders_SelectionChanged(object sender, EventArgs e)
        {
            if (!(gridOrders.CurrentRow?.DataBoundItem is OrderDto ord)) return;
            await LoadPaymentsBreakdownAsync(ord.orderId);
        }

        private async Task LoadPaymentsBreakdownAsync(int orderId)
        {
            try
            {
                var detail = await ApiClient.GetAsync<OrderDetailPaymentsDto>(
                    string.Format("tenant/{0}/orders/{1}", Session.CompanyId, orderId));
                gridPayments.DataSource = detail.payments ?? new List<PaymentLineDto>();
                if (gridPayments.Columns["paymentId"] != null) gridPayments.Columns["paymentId"].HeaderText = "#";
                if (gridPayments.Columns["amount"] != null) { gridPayments.Columns["amount"].HeaderText = "Amount"; gridPayments.Columns["amount"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (gridPayments.Columns["paymentMethod"] != null) gridPayments.Columns["paymentMethod"].HeaderText = "Mode";
                if (gridPayments.Columns["referenceNumber"] != null) gridPayments.Columns["referenceNumber"].HeaderText = "Reference #";
                if (gridPayments.Columns["paymentDate"] != null)
                {
                    gridPayments.Columns["paymentDate"].HeaderText = "Date";
                    gridPayments.Columns["paymentDate"].DefaultCellStyle.Format = "MMM dd, yyyy hh:mm tt";
                }
            }
            catch { }
        }

        private void cboOrder_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboOrder.SelectedItem is OrderDto ord)
                numAmount.Value = ord.balance > 0 ? ord.balance : 0;
        }

        private void btnViewBreakdown_Click(object sender, EventArgs e)
        {
            if (!(gridOrders.CurrentRow?.DataBoundItem is OrderDto ord))
            {
                MessageBox.Show("Select an order first.", "View Order Breakdown", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (var dlg = new frmOrderDetails(ord.orderId))
            {
                dlg.ShowDialog(this);
            }
        }

        private async void btnPay_Click(object sender, EventArgs e)
        {
            if (!(cboOrder.SelectedItem is OrderDto ord) || numAmount.Value <= 0)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Select an unpaid order and enter an amount > 0.";
                return;
            }

            decimal payAmount = numAmount.Value;
            if (payAmount > ord.balance)
            {
                MessageBox.Show(string.Format("Payment amount (₱{0:N2}) cannot exceed remaining balance (₱{1:N2}).",
                    payAmount, ord.balance), "Overpayment Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string method = cboMethod.SelectedItem.ToString();
            if (!Theme.Confirm(string.Format("Record ₱{0:N2} ({1}) payment for {2}?", payAmount, method, ord.orderNumber), "Confirm Payment"))
                return;

            btnPay.Enabled = false;
            try
            {
                using (UiFeedback.ShowBusy(this, "Recording payment..."))
                {
                    await ApiClient.PostAsync<object, object>(
                        string.Format("tenant/{0}/orders/{1}/payments", Session.CompanyId, ord.orderId),
                        new { amount = payAmount, paymentMethod = method, referenceNumber = txtRef.Text.Trim() });

                    txtRef.Clear();
                    await LoadOrdersAsync();
                    await LoadPaymentsBreakdownAsync(ord.orderId);
                }

                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = string.Format("✓ Payment of ₱{0:N2} recorded for {1} via {2}.", payAmount, ord.orderNumber, method);
                UiFeedback.ShowToast(this, string.Format("Payment ₱{0:N2} recorded ({1})!", payAmount, method), ToastType.Success);
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Payment failed: " + ex.Message;
                UiFeedback.ShowToast(this, "Payment failed: " + ex.Message, ToastType.Error);
            }
            finally { btnPay.Enabled = true; }
        }

        private async Task EditSelectedPaymentAsync()
        {
            if (!(gridOrders.CurrentRow?.DataBoundItem is OrderDto ord) ||
                !(gridPayments.CurrentRow?.DataBoundItem is PaymentLineDto pay))
            {
                MessageBox.Show("Select an order and a payment row in the breakdown first.", "Edit Payment",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.Equals(ord.orderStatus, "Cancelled", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Payments on cancelled orders cannot be edited.", "Edit Payment",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!await frmAccessCodeModal.AuthorizeManagerOrAdminAsync(this, "edit payment #" + pay.paymentId))
                return;

            using (var dlg = new Form())
            {
                dlg.Text = string.Format("Edit Payment #{0} ({1})", pay.paymentId, ord.orderNumber);
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.BackColor = Theme.PearlWhite;
                dlg.ClientSize = new System.Drawing.Size(380, 250);

                var lblA = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new System.Drawing.Point(18, 18), Text = "Amount (₱)" };
                var numA = new NumericUpDown { DecimalPlaces = 2, Maximum = 1000000, Minimum = 0.01m, Value = Math.Max(0.01m, pay.amount), Font = Theme.BodyFont, Location = new System.Drawing.Point(18, 38), Size = new System.Drawing.Size(160, 25) };

                var lblM = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new System.Drawing.Point(195, 18), Text = "Mode of Payment" };
                var cboM = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.BodyFont, Location = new System.Drawing.Point(195, 38), Size = new System.Drawing.Size(165, 25) };
                cboM.Items.AddRange(new object[] { "Cash", "GCash", "Card" });
                int mIdx = cboM.FindStringExact(pay.paymentMethod);
                cboM.SelectedIndex = mIdx >= 0 ? mIdx : 0;

                var lblR = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new System.Drawing.Point(18, 78), Text = "Reference #" };
                var txtR = new TextBox { Font = Theme.BodyFont, Location = new System.Drawing.Point(18, 98), Size = new System.Drawing.Size(342, 25), Text = pay.referenceNumber ?? "" };

                var btnCancel = new Button { DialogResult = DialogResult.Cancel, Location = new System.Drawing.Point(150, 192), Size = new System.Drawing.Size(96, 36), Text = "Cancel" };
                Theme.StyleSecondaryButton(btnCancel);

                var btnOk = new Button { DialogResult = DialogResult.OK, Location = new System.Drawing.Point(256, 192), Size = new System.Drawing.Size(104, 36), Text = "Save" };
                Theme.StylePrimaryButton(btnOk);

                dlg.Controls.AddRange(new Control[] { lblA, numA, lblM, cboM, lblR, txtR, btnCancel, btnOk });
                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                if (!Theme.Confirm(string.Format("Update payment #{0} to ₱{1:N2} ({2})?", pay.paymentId, numA.Value, cboM.SelectedItem), "Confirm Edit Payment"))
                    return;

                try
                {
                    using (UiFeedback.ShowBusy(this, "Updating payment..."))
                    {
                        await ApiClient.PutAsync<object, object>(
                            string.Format("tenant/{0}/orders/{1}/payments/{2}", Session.CompanyId, ord.orderId, pay.paymentId),
                            new { amount = numA.Value, paymentMethod = cboM.SelectedItem.ToString(), referenceNumber = txtR.Text.Trim() });

                        await LoadOrdersAsync();
                        await LoadPaymentsBreakdownAsync(ord.orderId);
                    }
                    UiFeedback.ShowToast(this, "Payment updated successfully.", ToastType.Success);
                }
                catch (Exception ex)
                {
                    UiFeedback.ShowToast(this, "Update failed: " + ex.Message, ToastType.Error);
                    MessageBox.Show(ex.Message, "Edit Payment Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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
            public string DisplayText => string.Format("{0} — {1} (Bal: ₱{2:N2})", orderNumber, customerName, balance);
        }

        private class OrderDetailPaymentsDto { public List<PaymentLineDto> payments { get; set; } }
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