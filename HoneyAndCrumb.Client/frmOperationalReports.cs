using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmOperationalReports : Form
    {
        public frmOperationalReports()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridReport);
            Theme.StylePrimaryButton(btnFilter);
            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;
        }

        private async void frmOperationalReports_Load(object sender, EventArgs e) => await LoadReportAsync();
        private async void btnFilter_Click(object sender, EventArgs e) => await LoadReportAsync();

        private async Task LoadReportAsync()
        {
            btnFilter.Enabled = false;
            try
            {
                string url = string.Format("tenant/{0}/orders?from={1:yyyy-MM-dd}&to={2:yyyy-MM-dd}",
                    Session.CompanyId, dtpFrom.Value, dtpTo.Value);
                var list = await ApiClient.GetAsync<List<ReportOrderDto>>(url);
                gridReport.DataSource = list;
                if (gridReport.Columns["totalAmount"] != null) gridReport.Columns["totalAmount"].DefaultCellStyle.Format = "₱#,##0.00";
                if (gridReport.Columns["paidAmount"] != null) gridReport.Columns["paidAmount"].DefaultCellStyle.Format = "₱#,##0.00";

                lblSummary.ForeColor = Theme.Espresso;
                lblSummary.Text = string.Format("Orders: {0}   |   Gross Total: ₱{1:N2}   |   Collected: ₱{2:N2}",
                    list.Count, list.Sum(o => o.totalAmount), list.Sum(o => o.paidAmount));
            }
            catch (Exception ex)
            {
                lblSummary.ForeColor = Theme.ErrorCrimson;
                lblSummary.Text = "Report failed: " + ex.Message;
            }
            finally { btnFilter.Enabled = true; }
        }

        private class ReportOrderDto
        {
            public string orderNumber { get; set; }
            public string customerName { get; set; }
            public DateTime orderDate { get; set; }
            public decimal totalAmount { get; set; }
            public decimal paidAmount { get; set; }
            public string orderStatus { get; set; }
            public string paymentStatus { get; set; }
        }
    }
}