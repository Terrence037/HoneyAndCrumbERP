using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmDashboard : Form
    {
        public frmDashboard()
        {
            InitializeComponent();
        }

        private async void frmDashboard_Load(object sender, EventArgs e)
        {
            lblSubtitle.Text = string.Format("Welcome back, {0}  •  {1} View", Session.FullName, Session.Role);
            ApplyRoleVisibility();
            await LoadMetricsAsync();
        }

        private void ApplyRoleVisibility()
        {
            string role = Session.Role ?? "";

            if (string.Equals(role, "SuperAdmin", StringComparison.OrdinalIgnoreCase))
            {
                pnlSales.Visible = false;
                pnlOrders.Visible = false;
                pnlStock.Visible = false;
                pnlCustomers.Visible = true;
                lblCustomersTitle.Text = "Registered Clients";
                lblCustomersHint.Text = "Active tenant bakeries on platform";
                return;
            }

            if (string.Equals(role, "Owner", StringComparison.OrdinalIgnoreCase))
            {
                pnlSales.Visible = true;
                pnlOrders.Visible = true;
                pnlStock.Visible = true;
                pnlCustomers.Visible = true;
            }
            else if (string.Equals(role, "Manager", StringComparison.OrdinalIgnoreCase))
            {
                pnlSales.Visible = false;
                pnlOrders.Visible = true;
                pnlStock.Visible = true;
                pnlCustomers.Visible = true;
            }
            else
            {
                pnlSales.Visible = false;
                pnlOrders.Visible = true;
                pnlStock.Visible = false;
                pnlCustomers.Visible = false;
            }
        }

        private async Task LoadMetricsAsync()
        {
            try
            {
                if (string.Equals(Session.Role, "SuperAdmin", StringComparison.OrdinalIgnoreCase))
                {
                    var companies = await ApiClient.GetAsync<List<object>>("companies");
                    lblCustomersValue.Text = companies.Count.ToString();
                    return;
                }

                if (Session.CompanyId <= 0) return;

                var dash = await ApiClient.GetAsync<DashboardDto>(
                    string.Format("tenant/{0}/reports/dashboard", Session.CompanyId));
                lblSalesValue.Text = string.Format("₱{0:N2}", dash.totalSales);
                lblOrdersValue.Text = dash.activeOrders.ToString();
                lblStockValue.Text = dash.productCount.ToString();
                lblCustomersValue.Text = dash.customerCount.ToString();
            }
            catch (Exception ex)
            {
                lblSubtitle.Text = "Could not load live metrics: " + ex.Message;
            }
        }

        private class DashboardDto
        {
            public decimal totalSales { get; set; }
            public int activeOrders { get; set; }
            public int productCount { get; set; }
            public int customerCount { get; set; }
        }
    }
}