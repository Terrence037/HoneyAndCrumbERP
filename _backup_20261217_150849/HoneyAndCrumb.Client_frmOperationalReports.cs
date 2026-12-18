using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmOperationalReports : Form
    {
        private List<ReportOrderDto> _currentRows = new List<ReportOrderDto>();
        private string _searchQuery = string.Empty;
        private int _printRowIndex;

        public frmOperationalReports()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridReport);
            Theme.StylePrimaryButton(btnFilter);
            Theme.StyleSecondaryButton(btnViewBreakdown);
            Theme.StyleDarkButton(btnPrint);
            btnFilter.Size = new System.Drawing.Size(128, 38);
            btnViewBreakdown.Location = new System.Drawing.Point(474, 22);
            btnViewBreakdown.Size = new System.Drawing.Size(165, 38);
            btnPrint.Location = new System.Drawing.Point(648, 22);
            btnPrint.Size = new System.Drawing.Size(140, 38);

            var btnEditOrder = new Button
            {
                Location = new System.Drawing.Point(796, 22),
                Size = new System.Drawing.Size(125, 38),
                Text = "Edit Order"
            };
            Theme.StyleSecondaryButton(btnEditOrder);
            btnEditOrder.Click += async (s, e) => await EditSelectedOrderAsync();
            pnlFilter.Controls.Add(btnEditOrder);
            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;

            Theme.AddSearchBar(this, gridReport, "Search Report:", q =>
            {
                _searchQuery = q;
                BindGrid();
            });
        }

        private async void frmOperationalReports_Load(object sender, EventArgs e) => await LoadReportAsync();
        private async void btnFilter_Click(object sender, EventArgs e) => await LoadReportAsync();

        private async Task LoadReportAsync()
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("'From Date' cannot be later than 'To Date'.", "Invalid Date Range",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnFilter.Enabled = false;
            try
            {
                DateTime fromUtc = DateTime.SpecifyKind(dtpFrom.Value.Date, DateTimeKind.Local).ToUniversalTime();
                DateTime toUtc = DateTime.SpecifyKind(dtpTo.Value.Date.AddDays(1), DateTimeKind.Local).ToUniversalTime();

                string url = string.Format("tenant/{0}/orders?from={1}&to={2}",
                    Session.CompanyId,
                    Uri.EscapeDataString(fromUtc.ToString("O")),
                    Uri.EscapeDataString(toUtc.ToString("O")));

                using (UiFeedback.ShowBusy(this, "Generating operational report..."))
                {
                    _currentRows = await ApiClient.GetAsync<List<ReportOrderDto>>(url) ?? new List<ReportOrderDto>();
                }
                if (this.IsDisposed) return;

                foreach (var r in _currentRows) r.orderDate = r.orderDate.ToLocalTime();
                BindGrid();
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblSummary.ForeColor = Theme.ErrorCrimson;
                lblSummary.Text = "Report failed: " + ex.Message;
            }
            finally
            {
                if (!this.IsDisposed) btnFilter.Enabled = true;
            }
        }

        private void BindGrid()
        {
            string q = (_searchQuery ?? "").ToLowerInvariant();
            var filtered = string.IsNullOrEmpty(q)
                ? _currentRows
                : _currentRows.Where(o =>
                    (o.orderNumber ?? "").ToLowerInvariant().Contains(q) ||
                    (o.customerName ?? "").ToLowerInvariant().Contains(q) ||
                    (o.orderStatus ?? "").ToLowerInvariant().Contains(q) ||
                    (o.paymentStatus ?? "").ToLowerInvariant().Contains(q)).ToList();

            gridReport.DataSource = filtered;
            if (gridReport.Columns["orderId"] != null) gridReport.Columns["orderId"].Visible = false;
            if (gridReport.Columns["orderNumber"] != null) gridReport.Columns["orderNumber"].HeaderText = "Order #";
            if (gridReport.Columns["customerName"] != null) gridReport.Columns["customerName"].HeaderText = "Customer";
            if (gridReport.Columns["orderDate"] != null)
            {
                gridReport.Columns["orderDate"].HeaderText = "Order Date";
                gridReport.Columns["orderDate"].DefaultCellStyle.Format = "MMM dd, yyyy hh:mm tt";
            }
            if (gridReport.Columns["vatableSales"] != null) { gridReport.Columns["vatableSales"].HeaderText = "VATable Sales"; gridReport.Columns["vatableSales"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (gridReport.Columns["vatAmount"] != null) { gridReport.Columns["vatAmount"].HeaderText = "12% VAT"; gridReport.Columns["vatAmount"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (gridReport.Columns["totalAmount"] != null) { gridReport.Columns["totalAmount"].HeaderText = "Gross Total"; gridReport.Columns["totalAmount"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (gridReport.Columns["paidAmount"] != null) { gridReport.Columns["paidAmount"].HeaderText = "Collected"; gridReport.Columns["paidAmount"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (gridReport.Columns["orderStatus"] != null) gridReport.Columns["orderStatus"].HeaderText = "Order Status";
            if (gridReport.Columns["paymentStatus"] != null) gridReport.Columns["paymentStatus"].HeaderText = "Payment";

            var active = filtered.Where(o => !string.Equals(o.orderStatus, "Cancelled", StringComparison.OrdinalIgnoreCase)).ToList();
            lblSummary.ForeColor = Theme.Espresso;
            lblSummary.Text = string.Format(
                "Active Orders: {0}  |  VATable: ₱{1:N2}  |  12% VAT: ₱{2:N2}  |  Gross Sales: ₱{3:N2}  |  Collected: ₱{4:N2}",
                active.Count, active.Sum(o => o.vatableSales), active.Sum(o => o.vatAmount),
                active.Sum(o => o.totalAmount), active.Sum(o => o.paidAmount));
        }

        private void btnViewBreakdown_Click(object sender, EventArgs e)
        {
            if (!(gridReport.CurrentRow?.DataBoundItem is ReportOrderDto ord))
            {
                MessageBox.Show("Select an order row first.", "Order Breakdown", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (var dlg = new frmOrderDetails(ord.orderId))
            {
                dlg.ShowDialog(this);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (_currentRows == null || _currentRows.Count == 0)
            {
                MessageBox.Show("No orders in the selected date range to print.", "Print Report",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _printRowIndex = 0;
            using (var doc = new PrintDocument())
            {
                doc.DocumentName = "Honey & Crumb Operational Report";
                doc.PrintPage += Doc_PrintPage;

                using (var preview = new PrintPreviewDialog())
                {
                    preview.Document = doc;
                    preview.Width = 980;
                    preview.Height = 720;
                    preview.StartPosition = FormStartPosition.CenterParent;
                    preview.ShowDialog(this);
                }
            }
        }

        private void Doc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            int left = e.MarginBounds.Left;
            int right = e.MarginBounds.Right;
            int y = e.MarginBounds.Top;

            using (var titleFont = new Font("Segoe UI", 16F, FontStyle.Bold))
            using (var subFont = new Font("Segoe UI", 9.5F, FontStyle.Regular))
            using (var headerFont = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (var rowFont = new Font("Segoe UI", 8.5F, FontStyle.Regular))
            using (var espressoBrush = new SolidBrush(Theme.Espresso))
            using (var walnutBrush = new SolidBrush(Theme.WalnutBrown))
            using (var linePen = new Pen(Theme.Camel, 1F))
            using (var headerFill = new SolidBrush(Theme.Buttercream))
            {
                if (_printRowIndex == 0)
                {
                    g.DrawString(Session.CompanyName ?? "Honey & Crumb Bakery", titleFont, espressoBrush, left, y);
                    y += 30;
                    g.DrawString(string.Format("Operational Sales & VAT Report  |  Period: {0:MMM dd, yyyy} – {1:MMM dd, yyyy}  |  Printed: {2:MMM dd, yyyy hh:mm tt}",
                        dtpFrom.Value, dtpTo.Value, DateTime.Now), subFont, walnutBrush, left, y);
                    y += 26;
                }

                g.FillRectangle(headerFill, left, y, right - left, 24);
                g.DrawRectangle(linePen, left, y, right - left, 24);
                g.DrawString("Order #", headerFont, espressoBrush, left + 4, y + 4);
                g.DrawString("Customer", headerFont, espressoBrush, left + 78, y + 4);
                g.DrawString("Date", headerFont, espressoBrush, left + 205, y + 4);
                g.DrawString("VATable", headerFont, espressoBrush, left + 295, y + 4);
                g.DrawString("12% VAT", headerFont, espressoBrush, left + 375, y + 4);
                g.DrawString("Gross", headerFont, espressoBrush, left + 450, y + 4);
                g.DrawString("Paid", headerFont, espressoBrush, left + 525, y + 4);
                g.DrawString("Status", headerFont, espressoBrush, left + 595, y + 4);
                y += 28;

                while (_printRowIndex < _currentRows.Count)
                {
                    if (y + 24 > e.MarginBounds.Bottom - 60)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    var r = _currentRows[_printRowIndex];
                    string cust = (r.customerName ?? "");
                    if (cust.Length > 17) cust = cust.Substring(0, 17) + "...";

                    g.DrawString(r.orderNumber ?? "", rowFont, espressoBrush, left + 4, y);
                    g.DrawString(cust, rowFont, espressoBrush, left + 78, y);
                    g.DrawString(r.orderDate.ToString("MMM dd, yy"), rowFont, espressoBrush, left + 205, y);
                    g.DrawString(string.Format("₱{0:N2}", r.vatableSales), rowFont, espressoBrush, left + 295, y);
                    g.DrawString(string.Format("₱{0:N2}", r.vatAmount), rowFont, espressoBrush, left + 375, y);
                    g.DrawString(string.Format("₱{0:N2}", r.totalAmount), rowFont, espressoBrush, left + 450, y);
                    g.DrawString(string.Format("₱{0:N2}", r.paidAmount), rowFont, espressoBrush, left + 525, y);
                    g.DrawString(r.orderStatus ?? "", rowFont, walnutBrush, left + 595, y);

                    y += 21;
                    g.DrawLine(linePen, left, y - 2, right, y - 2);
                    _printRowIndex++;
                }

                y += 12;
                var active = _currentRows.Where(o => !string.Equals(o.orderStatus, "Cancelled", StringComparison.OrdinalIgnoreCase)).ToList();
                decimal vatable = active.Sum(o => o.vatableSales);
                decimal vat = active.Sum(o => o.vatAmount);
                decimal gross = active.Sum(o => o.totalAmount);
                decimal paid = active.Sum(o => o.paidAmount);

                g.DrawString(string.Format("Orders: {0}   |   VATable Sales: ₱{1:N2}   |   12% Output VAT: ₱{2:N2}",
                    active.Count, vatable, vat), headerFont, espressoBrush, left, y);
                y += 20;
                g.DrawString(string.Format("Gross Sales (VAT-Incl.): ₱{0:N2}   |   Collected: ₱{1:N2}   |   Balance: ₱{2:N2}",
                    gross, paid, gross - paid), headerFont, espressoBrush, left, y);

                e.HasMorePages = false;
            }
        }

        private async Task EditSelectedOrderAsync()
        {
            if (!(gridReport.CurrentRow?.DataBoundItem is ReportOrderDto ord))
            {
                MessageBox.Show("Select an order row first.", "Edit Order", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                    await LoadReportAsync();
                    UiFeedback.ShowToast(this, string.Format("Order {0} updated.", ord.orderNumber), ToastType.Success);
                }
            }
        }
        private class ReportOrderDto
        {
            public int orderId { get; set; }
            public string orderNumber { get; set; }
            public string customerName { get; set; }
            public DateTime orderDate { get; set; }
            public decimal vatableSales { get; set; }
            public decimal vatAmount { get; set; }
            public decimal totalAmount { get; set; }
            public decimal paidAmount { get; set; }
            public string orderStatus { get; set; }
            public string paymentStatus { get; set; }
        }
    }
}