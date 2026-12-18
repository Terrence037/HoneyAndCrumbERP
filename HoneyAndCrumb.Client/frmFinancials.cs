using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmFinancials : Form
    {
        private List<StatementLine> _summaryRows = new List<StatementLine>();
        private string _lastAuditText = string.Empty;

        public frmFinancials()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridSummary);
            Theme.StyleDataGrid(gridRevenue);
            Theme.StyleDataGrid(gridPayroll);
            Theme.StyleDataGrid(gridReceivables);
            Theme.StylePrimaryButton(btnGenerate);
            Theme.StyleDarkButton(btnPrint);

            var btnHistory = new Button { Location = new Point(702, 22), Size = new Size(140, 38), Text = "Report History" };
            Theme.StyleSecondaryButton(btnHistory);
            btnHistory.Click += (s, e) => { using (var dlg = new frmReportHistoryModal()) dlg.ShowDialog(this); };
            pnlFilter.Controls.Add(btnHistory);

            dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTo.Value = DateTime.Today;
        }

        private async void frmFinancials_Load(object sender, EventArgs e) => await LoadStatementAsync();
        private async void btnGenerate_Click(object sender, EventArgs e) => await LoadStatementAsync();

        private async Task LoadStatementAsync()
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("'From Date' cannot be later than 'To Date'.", "Invalid Date Range",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnGenerate.Enabled = false;
            try
            {
                DateTime fromUtc = DateTime.SpecifyKind(dtpFrom.Value.Date, DateTimeKind.Local).ToUniversalTime();
                DateTime toUtc = DateTime.SpecifyKind(dtpTo.Value.Date.AddDays(1), DateTimeKind.Local).ToUniversalTime();

                string url = string.Format("tenant/{0}/reports/financials?from={1}&to={2}",
                    Session.CompanyId, Uri.EscapeDataString(fromUtc.ToString("O")), Uri.EscapeDataString(toUtc.ToString("O")));

                FinancialDto data;
                using (UiFeedback.ShowBusy(this, "Calculating PH BIR financial statement..."))
                {
                    data = await ApiClient.GetAsync<FinancialDto>(url);
                    try
                    {
                        await ApiClient.PostAsync<object, object>(
                            string.Format("tenant/{0}/reports/logs", Session.CompanyId),
                            new
                            {
                                createdByUserId = Session.UserId,
                                username = Session.Username,
                                reportType = "PH BIR Financial Statement",
                                filtersSummary = string.Format("{0:MMM dd, yyyy} to {1:MMM dd, yyyy}", dtpFrom.Value, dtpTo.Value)
                            });
                    }
                    catch { }
                }
                if (this.IsDisposed || gridSummary.IsDisposed) return;

                _summaryRows = new List<StatementLine>
                {
                    new StatementLine { LineItem = "Gross Sales Collections (12% VAT-Inclusive)", Amount = data.grossCollections },
                    new StatementLine { LineItem = "   • Cash Collections", Amount = data.cashTotal },
                    new StatementLine { LineItem = "   • GCash Collections", Amount = data.gcashTotal },
                    new StatementLine { LineItem = "   • Card Collections", Amount = data.cardTotal },
                    new StatementLine { LineItem = "Less: 12% Output VAT Payable (BIR)", Amount = -data.outputVat },
                    new StatementLine { LineItem = "Net Sales Revenue (VAT-Exclusive)", Amount = data.netSalesExclVat },
                    new StatementLine { LineItem = "Less: Payroll Expense (Paid)", Amount = -data.payrollExpense },
                    new StatementLine { LineItem = "Less: Procurement Expense (Received POs)", Amount = -data.procurementExpense },
                    new StatementLine { LineItem = "Net Operating Income", Amount = data.netOperatingIncome },
                    new StatementLine { LineItem = "Accounts Receivable (Active Unpaid Orders)", Amount = data.accountsReceivable }
                };

                gridSummary.DataSource = _summaryRows;
                if (gridSummary.Columns["LineItem"] != null) gridSummary.Columns["LineItem"].HeaderText = "Statement Line Item";
                if (gridSummary.Columns["Amount"] != null) gridSummary.Columns["Amount"].DefaultCellStyle.Format = "₱#,##0.00";

                var rev = data.revenueItems ?? new List<RevenueItemDto>();
                foreach (var r in rev) r.paymentDate = r.paymentDate.ToLocalTime();
                gridRevenue.DataSource = rev;
                if (gridRevenue.Columns["paymentId"] != null) gridRevenue.Columns["paymentId"].HeaderText = "#";
                if (gridRevenue.Columns["orderNumber"] != null) gridRevenue.Columns["orderNumber"].HeaderText = "Order #";
                if (gridRevenue.Columns["customerName"] != null) gridRevenue.Columns["customerName"].HeaderText = "Customer";
                if (gridRevenue.Columns["paymentMethod"] != null) gridRevenue.Columns["paymentMethod"].HeaderText = "Method";
                if (gridRevenue.Columns["referenceNumber"] != null) gridRevenue.Columns["referenceNumber"].HeaderText = "Reference #";
                if (gridRevenue.Columns["paymentDate"] != null) { gridRevenue.Columns["paymentDate"].HeaderText = "Date"; gridRevenue.Columns["paymentDate"].DefaultCellStyle.Format = "MMM dd, yyyy hh:mm tt"; }
                if (gridRevenue.Columns["vatableAmount"] != null) { gridRevenue.Columns["vatableAmount"].HeaderText = "VATable"; gridRevenue.Columns["vatableAmount"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (gridRevenue.Columns["vatAmount"] != null) { gridRevenue.Columns["vatAmount"].HeaderText = "12% VAT"; gridRevenue.Columns["vatAmount"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (gridRevenue.Columns["amount"] != null) { gridRevenue.Columns["amount"].HeaderText = "Amount"; gridRevenue.Columns["amount"].DefaultCellStyle.Format = "₱#,##0.00"; }

                var pay = data.payrollItems ?? new List<PayrollItemDto>();
                foreach (var p in pay) p.createdAt = p.createdAt.ToLocalTime();
                gridPayroll.DataSource = pay;
                if (gridPayroll.Columns["payrollRecordId"] != null) gridPayroll.Columns["payrollRecordId"].HeaderText = "#";
                if (gridPayroll.Columns["employeeName"] != null) gridPayroll.Columns["employeeName"].HeaderText = "Employee";
                if (gridPayroll.Columns["payPeriod"] != null) gridPayroll.Columns["payPeriod"].HeaderText = "Period";
                if (gridPayroll.Columns["grossPay"] != null) { gridPayroll.Columns["grossPay"].HeaderText = "Gross"; gridPayroll.Columns["grossPay"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (gridPayroll.Columns["deductions"] != null) { gridPayroll.Columns["deductions"].HeaderText = "Deductions"; gridPayroll.Columns["deductions"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (gridPayroll.Columns["netPay"] != null) { gridPayroll.Columns["netPay"].HeaderText = "Net Paid"; gridPayroll.Columns["netPay"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (gridPayroll.Columns["createdAt"] != null) { gridPayroll.Columns["createdAt"].HeaderText = "Date"; gridPayroll.Columns["createdAt"].DefaultCellStyle.Format = "MMM dd, yyyy"; }

                var rec = data.receivableItems ?? new List<ReceivableItemDto>();
                foreach (var x in rec) x.orderDate = x.orderDate.ToLocalTime();
                gridReceivables.DataSource = rec;
                if (gridReceivables.Columns["orderId"] != null) gridReceivables.Columns["orderId"].Visible = false;
                if (gridReceivables.Columns["orderNumber"] != null) gridReceivables.Columns["orderNumber"].HeaderText = "Order #";
                if (gridReceivables.Columns["customerName"] != null) gridReceivables.Columns["customerName"].HeaderText = "Customer";
                if (gridReceivables.Columns["orderDate"] != null) { gridReceivables.Columns["orderDate"].HeaderText = "Order Date"; gridReceivables.Columns["orderDate"].DefaultCellStyle.Format = "MMM dd, yyyy"; }
                if (gridReceivables.Columns["totalAmount"] != null) { gridReceivables.Columns["totalAmount"].HeaderText = "Total"; gridReceivables.Columns["totalAmount"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (gridReceivables.Columns["paidAmount"] != null) { gridReceivables.Columns["paidAmount"].HeaderText = "Paid"; gridReceivables.Columns["paidAmount"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (gridReceivables.Columns["balance"] != null) { gridReceivables.Columns["balance"].HeaderText = "Balance"; gridReceivables.Columns["balance"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (gridReceivables.Columns["paymentStatus"] != null) gridReceivables.Columns["paymentStatus"].HeaderText = "Status";

                _lastAuditText = string.Format("Generated by {0} on {1:MMM dd, yyyy hh:mm tt}",
                    Session.FullName ?? Session.Username, DateTime.Now);
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("{0}   •   Period: {1:MMM dd, yyyy} – {2:MMM dd, yyyy}",
                    _lastAuditText, dtpFrom.Value, dtpTo.Value);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Failed: " + ex.Message;
            }
            finally { if (!this.IsDisposed) btnGenerate.Enabled = true; }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (_summaryRows == null || _summaryRows.Count == 0)
            {
                MessageBox.Show("Generate a statement first before printing.");
                return;
            }
            using (var doc = new PrintDocument())
            {
                doc.DocumentName = "Honey & Crumb PH BIR Financial Statement";
                doc.PrintPage += (s, ev) =>
                {
                    Graphics g = ev.Graphics;
                    int left = ev.MarginBounds.Left, right = ev.MarginBounds.Right, y = ev.MarginBounds.Top;
                    using (var titleFont = new Font("Segoe UI", 16F, FontStyle.Bold))
                    using (var subFont = new Font("Segoe UI", 9.5F))
                    using (var hdrFont = new Font("Segoe UI", 10F, FontStyle.Bold))
                    using (var rowFont = new Font("Segoe UI", 10F))
                    using (var b1 = new SolidBrush(Theme.Espresso))
                    using (var b2 = new SolidBrush(Theme.WalnutBrown))
                    using (var pen = new Pen(Theme.Camel, 1F))
                    {
                        g.DrawString(Session.CompanyName ?? "Honey & Crumb Bakery", titleFont, b1, left, y);
                        y += 30;
                        g.DrawString(string.Format("PH BIR Income & Tax Statement  |  {0:MMM dd, yyyy} – {1:MMM dd, yyyy}", dtpFrom.Value, dtpTo.Value), subFont, b2, left, y);
                        y += 18;
                        g.DrawString(_lastAuditText, subFont, b2, left, y);
                        y += 28;

                        g.DrawLine(pen, left, y, right, y);
                        y += 8;
                        foreach (var row in _summaryRows)
                        {
                            g.DrawString(row.LineItem, rowFont, b1, left + 4, y);
                            g.DrawString(string.Format("₱{0:N2}", row.Amount), hdrFont, b1, right - 150, y);
                            y += 24;
                            g.DrawLine(pen, left, y - 4, right, y - 4);
                        }
                    }
                    ev.HasMorePages = false;
                };
                using (var preview = new PrintPreviewDialog { Document = doc, Width = 920, Height = 680, StartPosition = FormStartPosition.CenterParent })
                    preview.ShowDialog(this);
            }
        }

        private class FinancialDto
        {
            public decimal grossCollections { get; set; }
            public decimal netSalesExclVat { get; set; }
            public decimal outputVat { get; set; }
            public decimal payrollExpense { get; set; }
            public decimal procurementExpense { get; set; }
            public decimal netOperatingIncome { get; set; }
            public decimal accountsReceivable { get; set; }
            public decimal cashTotal { get; set; }
            public decimal gcashTotal { get; set; }
            public decimal cardTotal { get; set; }
            public List<RevenueItemDto> revenueItems { get; set; }
            public List<PayrollItemDto> payrollItems { get; set; }
            public List<ReceivableItemDto> receivableItems { get; set; }
        }
        private class RevenueItemDto { public int paymentId { get; set; } public string orderNumber { get; set; } public string customerName { get; set; } public string paymentMethod { get; set; } public string referenceNumber { get; set; } public DateTime paymentDate { get; set; } public decimal vatableAmount { get; set; } public decimal vatAmount { get; set; } public decimal amount { get; set; } }
        private class PayrollItemDto { public int payrollRecordId { get; set; } public string employeeName { get; set; } public string payPeriod { get; set; } public decimal grossPay { get; set; } public decimal deductions { get; set; } public decimal netPay { get; set; } public DateTime createdAt { get; set; } }
        private class ReceivableItemDto { public int orderId { get; set; } public string orderNumber { get; set; } public string customerName { get; set; } public DateTime orderDate { get; set; } public decimal totalAmount { get; set; } public decimal paidAmount { get; set; } public decimal balance { get; set; } public string paymentStatus { get; set; } }
        private class StatementLine { public string LineItem { get; set; } public decimal Amount { get; set; } }
    }
}
