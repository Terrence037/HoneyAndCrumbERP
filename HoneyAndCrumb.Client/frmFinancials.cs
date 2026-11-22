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
            dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTo.Value = DateTime.Today;
        }

        private async void frmFinancials_Load(object sender, EventArgs e) => await LoadStatementAsync();
        private async void btnGenerate_Click(object sender, EventArgs e) => await LoadStatementAsync();

        private async Task LoadStatementAsync()
        {
            btnGenerate.Enabled = false;
            try
            {
                string url = string.Format("tenant/{0}/reports/financials?from={1:yyyy-MM-dd}&to={2:yyyy-MM-dd}",
                    Session.CompanyId, dtpFrom.Value, dtpTo.Value);
                var data = await ApiClient.GetAsync<FinancialDto>(url);

                var rows = new List<StatementLine>
                {
                    new StatementLine { LineItem = "Gross Sales Revenue (Payments Collected)", Amount = data.totalRevenue },
                    new StatementLine { LineItem = "Less: Payroll Expense (Paid)", Amount = -data.payrollExpense },
                    new StatementLine { LineItem = "Net Operating Income", Amount = data.netOperatingIncome },
                    new StatementLine { LineItem = "Outstanding Accounts Receivable (Unpaid Orders)", Amount = data.accountsReceivable }
                };

                gridSummary.DataSource = rows;
                gridSummary.Columns["LineItem"].HeaderText = "Statement Line Item";
                gridSummary.Columns["Amount"].DefaultCellStyle.Format = "₱#,##0.00";
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("Statement generated for {0:d} – {1:d}.", dtpFrom.Value, dtpTo.Value);
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Failed: " + ex.Message;
            }
            finally { btnGenerate.Enabled = true; }
        }

        private class FinancialDto
        {
            public decimal totalRevenue { get; set; }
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