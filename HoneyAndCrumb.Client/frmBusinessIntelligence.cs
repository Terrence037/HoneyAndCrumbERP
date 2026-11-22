using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace HoneyAndCrumb.Client
{
    public partial class frmBusinessIntelligence : Form
    {
        public frmBusinessIntelligence()
        {
            InitializeComponent();
        }

        private async void frmBusinessIntelligence_Load(object sender, EventArgs e)
        {
            chartBi.Series["Analytics"].Points.Clear();
            chartBi.Series["Analytics"].ChartType = SeriesChartType.Column;

            try
            {
                if (string.Equals(Session.Role, "SuperAdmin", StringComparison.OrdinalIgnoreCase))
                {
                    var bi = await ApiClient.GetAsync<PlatformBiDto>("bi/platform");
                    if (this.IsDisposed || chartBi.IsDisposed) return;

                    lblKpi1Title.Text = "Total Clients";
                    lblKpi1Val.Text = bi.totalClients.ToString();
                    lblKpi2Title.Text = "Active Clients";
                    lblKpi2Val.Text = bi.activeClients.ToString();
                    lblKpi3Title.Text = "Platform Users";
                    lblKpi3Val.Text = bi.totalUsers.ToString();

                    chartBi.Titles.Clear();
                    chartBi.Titles.Add("Clients by Subscription Plan");
                    if (bi.planBreakdown != null)
                    {
                        foreach (var p in bi.planBreakdown)
                        {
                            chartBi.Series["Analytics"].Points.AddXY(p.plan, p.count);
                        }
                    }
                }
                else
                {
                    var bi = await ApiClient.GetAsync<TenantBiDto>(
                        string.Format("bi/tenant/{0}", Session.CompanyId));
                    if (this.IsDisposed || chartBi.IsDisposed) return;

                    lblKpi1Title.Text = "Menu Items";
                    lblKpi1Val.Text = bi.productCount.ToString();
                    lblKpi2Title.Text = "Customers";
                    lblKpi2Val.Text = bi.customerCount.ToString();
                    lblKpi3Title.Text = "Avg Item Price";
                    lblKpi3Val.Text = string.Format("₱{0:N2}", bi.avgProductPrice);

                    chartBi.Titles.Clear();
                    chartBi.Titles.Add("Products by Category");
                    if (bi.categories != null)
                    {
                        foreach (var c in bi.categories)
                        {
                            chartBi.Series["Analytics"].Points.AddXY(c.category, c.productCount);
                        }
                    }
                }
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = "Analytics updated.";
            }
            catch (Exception ex)
            {
                if (this.IsDisposed || lblStatus.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Could not load BI: " + ex.Message;
            }
        }

        private class PlatformBiDto
        {
            public int totalClients { get; set; }
            public int activeClients { get; set; }
            public int totalUsers { get; set; }
            public List<PlanCountDto> planBreakdown { get; set; }
        }

        private class PlanCountDto
        {
            public string plan { get; set; }
            public int count { get; set; }
        }

        private class TenantBiDto
        {
            public int productCount { get; set; }
            public int customerCount { get; set; }
            public decimal avgProductPrice { get; set; }
            public List<CategoryDto> categories { get; set; }
        }

        private class CategoryDto
        {
            public string category { get; set; }
            public int productCount { get; set; }
        }
    }
}