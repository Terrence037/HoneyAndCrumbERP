using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmSubscriptions : Form
    {
        private List<CompanyItem> _companies = new List<CompanyItem>();

        private static readonly string[] AllModules =
        {
            "Sales", "Record payment", "Track order status", "Operational reports",
            "Customers", "Menu", "Ingredients",
            "Supply chain", "Payroll", "Financial statements", "Dashboard", "Business intelligence",
            "Human resource", "Branching"
        };

        public frmSubscriptions()
        {
            InitializeComponent();
            Theme.StylePrimaryButton(btnSavePlan);
            foreach (var m in AllModules) chkModules.Items.Add(m, false);
        }

        private async void frmSubscriptions_Load(object sender, EventArgs e)
        {
            try
            {
                _companies = await ApiClient.GetAsync<List<CompanyItem>>("companies");
                cboCompany.DataSource = _companies;
                cboCompany.DisplayMember = "companyName";
                cboCompany.ValueMember = "companyId";
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Failed to load clients: " + ex.Message;
            }
        }

        private void cboCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selected = cboCompany.SelectedItem as CompanyItem;
            if (selected == null) return;

            int idx = cboPlan.FindStringExact(selected.subscriptionPlan ?? "Micro");
            cboPlan.SelectedIndex = idx >= 0 ? idx : 0;
            chkActive.Checked = selected.isActive;
            RefreshModulePreview();
        }

        private void cboPlan_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshModulePreview();
        }

        private void RefreshModulePreview()
        {
            string plan = cboPlan.SelectedItem == null ? "Micro" : cboPlan.SelectedItem.ToString();
            int limit = 7; // Micro
            if (string.Equals(plan, "Small", StringComparison.OrdinalIgnoreCase)) limit = 12;
            if (string.Equals(plan, "Medium", StringComparison.OrdinalIgnoreCase)) limit = 14;

            for (int i = 0; i < chkModules.Items.Count; i++)
            {
                chkModules.SetItemChecked(i, i < limit);
            }
        }

        private async void btnSavePlan_Click(object sender, EventArgs e)
        {
            var selected = cboCompany.SelectedItem as CompanyItem;
            if (selected == null || cboPlan.SelectedItem == null) return;

            btnSavePlan.Enabled = false;
            try
            {
                string plan = cboPlan.SelectedItem.ToString();
                await ApiClient.PutAsync<object, object>(
                    string.Format("companies/{0}/subscription", selected.companyId),
                    new { subscriptionPlan = plan, isActive = chkActive.Checked });

                selected.subscriptionPlan = plan;
                selected.isActive = chkActive.Checked;
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("Updated {0} to {1} plan.", selected.companyName, plan);
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Update failed: " + ex.Message;
            }
            finally
            {
                btnSavePlan.Enabled = true;
            }
        }

        private class CompanyItem
        {
            public int companyId { get; set; }
            public string companyCode { get; set; }
            public string companyName { get; set; }
            public string subscriptionPlan { get; set; }
            public bool isActive { get; set; }
        }
    }
}