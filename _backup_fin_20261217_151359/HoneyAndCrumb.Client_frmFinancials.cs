using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmFinancials : Form
    {
        public frmFinancials()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridSummary);
            Theme.StylePrimaryButton(btnGenerate);
            btnGenerate.Text = "Generate Statement";

            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.CustomFormat = "MMM dd, yyyy";
            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.CustomFormat = "MMM dd, yyyy";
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
                using (UiFeedback.ShowBusy(this, "Calculating PH BIR financial statement..."))
                {
                    data = await ApiClient.GetAsync<FinancialDto>(url);
                }
                if (this.IsDisposed || gridSummary.IsDisposed) return;

                var rows = new List<StatementLine>
                {
                    new StatementLine { LineItem = "Gross Sales Collections (12% VAT-Inclusive)", Amount = data.grossCollections },
                    new StatementLine { LineItem = "Less: 12% Output VAT Payable (BIR)", Amount = -data.outputVat },
                    new StatementLine { LineItem = "Net Sales Revenue (VAT-Exclusive)", Amount = data.netSalesExclVat },
                    new StatementLine { LineItem = "Less: Payroll Expense (Paid)", Amount = -data.payrollExpense },
                    new StatementLine { LineItem = "Net Operating Income", Amount = data.netOperatingIncome },
                    new StatementLine { LineItem = "Accounts Receivable (Active Unpaid Orders)", Amount = data.accountsReceivable }
                };

                gridSummary.DataSource = rows;
                if (gridSummary.Columns["LineItem"] != null) gridSummary.Columns["LineItem"].HeaderText = "Statement Line Item";
                if (gridSummary.Columns["Amount"] != null) gridSummary.Columns["Amount"].DefaultCellStyle.Format = "₱#,##0.00";

                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("Statement generated for {0:MMM dd, yyyy} – {1:MMM dd, yyyy}.", dtpFrom.Value, dtpTo.Value);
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

        private class FinancialDto
        {
            public decimal grossCollections { get; set; }
            public decimal netSalesExclVat { get; set; }
            public decimal outputVat { get; set; }
            public decimal payrollExpense { get; set; }
            public decimal netOperatingIncome { get; set; }
            public decimal accountsReceivable { get; set; }
        }

        private class StatementLine
        {
            public string LineItem { get; set; }
            public decimal Amount { get; set; }
        }
    }
}