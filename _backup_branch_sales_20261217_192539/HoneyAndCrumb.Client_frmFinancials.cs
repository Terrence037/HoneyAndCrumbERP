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
        private FinancialDto _lastData;
        private List<StatementLine> _summaryRows = new List<StatementLine>();

        public frmFinancials()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridSummary);
            Theme.StyleDataGrid(gridRevenue);
            Theme.StyleDataGrid(gridPayroll);
            Theme.StyleDataGrid(gridReceivables);
            Theme.StylePrimaryButton(btnGenerate);
            Theme.StyleDarkButton(btnPrint);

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
                    Session.CompanyId,
                    Uri.EscapeDataString(fromUtc.ToString("O")),
                    Uri.EscapeDataString(toUtc.ToString("O")));

                FinancialDto data;
                using (UiFeedback.ShowBusy(this, "Calculating PH BIR financial statements & breakdowns..."))
                {
                    data = await ApiClient.GetAsync<FinancialDto>(url);
                }
                if (this.IsDisposed || gridSummary.IsDisposed) return;

                _lastData = data;

                // Tab 1: Income & Tax Statement + Channel Breakdown
                _summaryRows = new List<StatementLine>
                {
                    new StatementLine { Category = "REVENUE", LineItem = "Gross Sales Collections (12% VAT-Inclusive)", Amount = data.grossCollections },
                    new StatementLine { Category = "  By Mode", LineItem = "   • Cash Payments", Amount = data.cashTotal },
                    new StatementLine { Category = "  By Mode", LineItem = "   • GCash Payments", Amount = data.gcashTotal },
                    new StatementLine { Category = "  By Mode", LineItem = "   • Card Payments", Amount = data.cardTotal },
                    new StatementLine { Category = "TAX (BIR)", LineItem = "Less: 12% Output VAT Payable", Amount = -data.outputVat },
                    new StatementLine { Category = "NET SALES", LineItem = "Net Sales Revenue (VAT-Exclusive)", Amount = data.netSalesExclVat },
                    new StatementLine { Category = "EXPENSES", LineItem = "Less: Paid Payroll Expense", Amount = -data.payrollExpense },
                    new StatementLine { Category = "EXPENSES", LineItem = "Less: Supplier Purchases / Procurement (Received POs)", Amount = -data.procurementExpense },
                    new StatementLine { Category = "PROFIT", LineItem = "Net Operating Income", Amount = data.netOperatingIncome },
                    new StatementLine { Category = "RECEIVABLE", LineItem = "Accounts Receivable (Active Unpaid / Partial Orders)", Amount = data.accountsReceivable }
                };

                gridSummary.DataSource = _summaryRows;
                if (gridSummary.Columns["Category"] != null) { gridSummary.Columns["Category"].HeaderText = "Section"; gridSummary.Columns["Category"].Width = 120; }
                if (gridSummary.Columns["LineItem"] != null) gridSummary.Columns["LineItem"].HeaderText = "Statement Line Item";
                if (gridSummary.Columns["Amount"] != null) gridSummary.Columns["Amount"].DefaultCellStyle.Format = "₱#,##0.00";

                // Tab 2: Revenue Breakdown
                var rev = data.revenueItems ?? new List<RevenueItemDto>();
                foreach (var r in rev) r.paymentDate = r.paymentDate.ToLocalTime();
                gridRevenue.DataSource = rev;
                if (gridRevenue.Columns["paymentId"] != null) gridRevenue.Columns["paymentId"].HeaderText = "Pay #";
                if (gridRevenue.Columns["orderNumber"] != null) gridRevenue.Columns["orderNumber"].HeaderText = "Order #";
                if (gridRevenue.Columns["customerName"] != null) gridRevenue.Columns["customerName"].HeaderText = "Customer";
                if (gridRevenue.Columns["paymentMethod"] != null) gridRevenue.Columns["paymentMethod"].HeaderText = "Mode";
                if (gridRevenue.Columns["referenceNumber"] != null) gridRevenue.Columns["referenceNumber"].HeaderText = "Reference #";
                if (gridRevenue.Columns["paymentDate"] != null) { gridRevenue.Columns["paymentDate"].HeaderText = "Date"; gridRevenue.Columns["paymentDate"].DefaultCellStyle.Format = "MMM dd, yyyy hh:mm tt"; }
                if (gridRevenue.Columns["vatableAmount"] != null) { gridRevenue.Columns["vatableAmount"].HeaderText = "VATable"; gridRevenue.Columns["vatableAmount"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (gridRevenue.Columns["vatAmount"] != null) { gridRevenue.Columns["vatAmount"].HeaderText = "12% VAT"; gridRevenue.Columns["vatAmount"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (gridRevenue.Columns["amount"] != null) { gridRevenue.Columns["amount"].HeaderText = "Collected"; gridRevenue.Columns["amount"].DefaultCellStyle.Format = "₱#,##0.00"; }

                // Tab 3: Payroll Expense Breakdown
                var pay = data.payrollItems ?? new List<PayrollItemDto>();
                foreach (var p in pay) p.createdAt = p.createdAt.ToLocalTime();
                gridPayroll.DataSource = pay;
                if (gridPayroll.Columns["payrollRecordId"] != null) gridPayroll.Columns["payrollRecordId"].HeaderText = "ID";
                if (gridPayroll.Columns["employeeName"] != null) gridPayroll.Columns["employeeName"].HeaderText = "Employee";
                if (gridPayroll.Columns["payPeriod"] != null) gridPayroll.Columns["payPeriod"].HeaderText = "Pay Period";
                if (gridPayroll.Columns["grossPay"] != null) { gridPayroll.Columns["grossPay"].HeaderText = "Gross"; gridPayroll.Columns["grossPay"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (gridPayroll.Columns["deductions"] != null) { gridPayroll.Columns["deductions"].HeaderText = "Deductions"; gridPayroll.Columns["deductions"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (gridPayroll.Columns["netPay"] != null) { gridPayroll.Columns["netPay"].HeaderText = "Net Paid"; gridPayroll.Columns["netPay"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (gridPayroll.Columns["createdAt"] != null) { gridPayroll.Columns["createdAt"].HeaderText = "Date"; gridPayroll.Columns["createdAt"].DefaultCellStyle.Format = "MMM dd, yyyy"; }

                // Tab 4: Accounts Receivable Breakdown
                var ar = data.receivableItems ?? new List<ReceivableItemDto>();
                foreach (var a in ar) a.orderDate = a.orderDate.ToLocalTime();
                gridReceivables.DataSource = ar;
                if (gridReceivables.Columns["orderId"] != null) gridReceivables.Columns["orderId"].Visible = false;
                if (gridReceivables.Columns["orderNumber"] != null) gridReceivables.Columns["orderNumber"].HeaderText = "Order #";
                if (gridReceivables.Columns["customerName"] != null) gridReceivables.Columns["customerName"].HeaderText = "Customer";
                if (gridReceivables.Columns["orderDate"] != null) { gridReceivables.Columns["orderDate"].HeaderText = "Order Date"; gridReceivables.Columns["orderDate"].DefaultCellStyle.Format = "MMM dd, yyyy"; }
                if (gridReceivables.Columns["totalAmount"] != null) { gridReceivables.Columns["totalAmount"].HeaderText = "Total"; gridReceivables.Columns["totalAmount"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (gridReceivables.Columns["paidAmount"] != null) { gridReceivables.Columns["paidAmount"].HeaderText = "Paid"; gridReceivables.Columns["paidAmount"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (gridReceivables.Columns["balance"] != null) { gridReceivables.Columns["balance"].HeaderText = "Balance Due"; gridReceivables.Columns["balance"].DefaultCellStyle.Format = "₱#,##0.00"; }
                if (gridReceivables.Columns["paymentStatus"] != null) gridReceivables.Columns["paymentStatus"].HeaderText = "Status";

                tabRevenue.Text = string.Format("Revenue Breakdown ({0})", rev.Count);
                tabPayroll.Text = string.Format("Payroll Breakdown ({0})", pay.Count);
                tabReceivables.Text = string.Format("Accounts Receivable ({0})", ar.Count);

                lblStatus.ForeColor = Theme.Espresso;
                lblStatus.Text = string.Format("Period: {0:MMM dd, yyyy} - {1:MMM dd, yyyy}  |  Net Operating Income: ₱{2:N2}  |  12% Output VAT: ₱{3:N2}",
                    dtpFrom.Value, dtpTo.Value, data.netOperatingIncome, data.outputVat);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Failed: " + ex.Message;
            }
            finally
            {
                if (!this.IsDisposed) btnGenerate.Enabled = true;
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (_lastData == null) return;
            using (var doc = new PrintDocument())
            {
                doc.DocumentName = "Honey & Crumb Financial Statement";
                doc.PrintPage += Doc_PrintPage;
                using (var preview = new PrintPreviewDialog())
                {
                    preview.Document = doc;
                    preview.Width = 960;
                    preview.Height = 700;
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
            using (var secFont = new Font("Segoe UI", 11F, FontStyle.Bold))
            using (var rowFont = new Font("Segoe UI", 9.5F))
            using (var boldFont = new Font("Segoe UI", 9.5F, FontStyle.Bold))
            using (var esp = new SolidBrush(Theme.Espresso))
            using (var wal = new SolidBrush(Theme.WalnutBrown))
            using (var pen = new Pen(Theme.Camel, 1F))
            {
                g.DrawString((Session.CompanyName ?? "Honey & Crumb") + " — Financial Statement", titleFont, esp, left, y);
                y += 30;
                g.DrawString(string.Format("Period: {0:MMM dd, yyyy} - {1:MMM dd, yyyy}   |   Printed: {2:MMM dd, yyyy hh:mm tt}",
                    dtpFrom.Value, dtpTo.Value, DateTime.Now), rowFont, wal, left, y);
                y += 28;

                g.DrawString("Income & Tax Summary (PH BIR 12% VAT)", secFont, esp, left, y);
                y += 24;

                foreach (var line in _summaryRows)
                {
                    bool isBold = line.Category == "PROFIT" || line.Category == "REVENUE" || line.Category == "NET SALES";
                    var f = isBold ? boldFont : rowFont;
                    g.DrawString(line.Category, f, wal, left, y);
                    g.DrawString(line.LineItem, f, esp, left + 100, y);
                    g.DrawString(string.Format("₱{0:N2}", line.Amount), f, esp, right - 140, y);
                    y += 22;
                    g.DrawLine(pen, left, y - 3, right, y - 3);
                }

                y += 16;
                g.DrawString(string.Format("Collections Count: {0}   |   Paid Payroll Entries: {1}   |   Open Receivables: {2}",
                    _lastData.revenueItems?.Count ?? 0, _lastData.payrollItems?.Count ?? 0, _lastData.receivableItems?.Count ?? 0),
                    boldFont, wal, left, y);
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

        private class StatementLine
        {
            public string Category { get; set; }
            public string LineItem { get; set; }
            public decimal Amount { get; set; }
        }

        private class RevenueItemDto
        {
            public int paymentId { get; set; }
            public string orderNumber { get; set; }
            public string customerName { get; set; }
            public string paymentMethod { get; set; }
            public string referenceNumber { get; set; }
            public DateTime paymentDate { get; set; }
            public decimal vatableAmount { get; set; }
            public decimal vatAmount { get; set; }
            public decimal amount { get; set; }
        }

        private class PayrollItemDto
        {
            public int payrollRecordId { get; set; }
            public string employeeName { get; set; }
            public string payPeriod { get; set; }
            public decimal grossPay { get; set; }
            public decimal deductions { get; set; }
            public decimal netPay { get; set; }
            public DateTime createdAt { get; set; }
        }

        private class ReceivableItemDto
        {
            public int orderId { get; set; }
            public string orderNumber { get; set; }
            public string customerName { get; set; }
            public DateTime orderDate { get; set; }
            public decimal totalAmount { get; set; }
            public decimal paidAmount { get; set; }
            public decimal balance { get; set; }
            public string paymentStatus { get; set; }
        }
    }
}