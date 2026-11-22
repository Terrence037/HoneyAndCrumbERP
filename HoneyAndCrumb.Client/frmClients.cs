using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmClients : Form
    {
        public frmClients()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridClients);
            Theme.StylePrimaryButton(btnCreateClient);
            Theme.StyleDarkButton(btnLinkDb);
            Theme.StyleSecondaryButton(btnRefresh);
            cboPlan.SelectedIndex = 0;
        }

        private async void frmClients_Load(object sender, EventArgs e) => await LoadClientsAsync();

        private async void btnRefresh_Click(object sender, EventArgs e) => await LoadClientsAsync();

        private async Task LoadClientsAsync()
        {
            lblStatus.ForeColor = Theme.WalnutBrown;
            lblStatus.Text = "Loading clients...";
            try
            {
                var items = await ApiClient.GetAsync<List<ClientDto>>("companies");
                gridClients.DataSource = items;
                if (gridClients.Columns["companyId"] != null) gridClients.Columns["companyId"].HeaderText = "ID";
                if (gridClients.Columns["companyCode"] != null) gridClients.Columns["companyCode"].HeaderText = "Code";
                if (gridClients.Columns["companyName"] != null) gridClients.Columns["companyName"].HeaderText = "Bakery / Client";
                if (gridClients.Columns["subscriptionPlan"] != null) gridClients.Columns["subscriptionPlan"].HeaderText = "Plan";
                if (gridClients.Columns["databaseName"] != null) gridClients.Columns["databaseName"].HeaderText = "Database";
                if (gridClients.Columns["credentialKey"] != null) gridClients.Columns["credentialKey"].HeaderText = "Credential Key";
                if (gridClients.Columns["isActive"] != null) gridClients.Columns["isActive"].HeaderText = "Active";
                if (gridClients.Columns["createdAt"] != null) gridClients.Columns["createdAt"].Visible = false;

                lblStatus.Text = string.Format("{0} client(s) loaded.", items.Count);
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Failed to load: " + ex.Message;
            }
        }

        private async void btnCreateClient_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text) || string.IsNullOrWhiteSpace(txtName.Text))
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Company Code and Company Name are required.";
                return;
            }

            btnCreateClient.Enabled = false;
            try
            {
                await ApiClient.PostAsync<object, object>("companies", new
                {
                    companyCode = txtCode.Text.Trim(),
                    companyName = txtName.Text.Trim(),
                    subscriptionPlan = cboPlan.SelectedItem.ToString()
                });

                txtCode.Clear();
                txtName.Clear();
                await LoadClientsAsync();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = "Client registered. Select it in the grid to link its database.";
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Register failed: " + ex.Message;
            }
            finally
            {
                btnCreateClient.Enabled = true;
            }
        }

        private async void btnLinkDb_Click(object sender, EventArgs e)
        {
            if (gridClients.CurrentRow == null)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Select a client row in the grid first.";
                return;
            }

            if (string.IsNullOrWhiteSpace(txtServer.Text) ||
                string.IsNullOrWhiteSpace(txtDbName.Text) ||
                string.IsNullOrWhiteSpace(txtCredKey.Text))
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Enter Server Name, Database Name, and Credential Key.";
                return;
            }

            int companyId = Convert.ToInt32(gridClients.CurrentRow.Cells["companyId"].Value);
            btnLinkDb.Enabled = false;
            try
            {
                await ApiClient.PostAsync<object, object>("company-databases", new
                {
                    companyId = companyId,
                    serverName = txtServer.Text.Trim(),
                    databaseName = txtDbName.Text.Trim(),
                    credentialKey = txtCredKey.Text.Trim()
                });

                txtServer.Clear();
                txtDbName.Clear();
                txtCredKey.Clear();
                await LoadClientsAsync();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = "Database linked to Company #" + companyId;
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Link failed: " + ex.Message;
            }
            finally
            {
                btnLinkDb.Enabled = true;
            }
        }

        private class ClientDto
        {
            public int companyId { get; set; }
            public string companyCode { get; set; }
            public string companyName { get; set; }
            public string subscriptionPlan { get; set; }
            public bool isActive { get; set; }
            public DateTime createdAt { get; set; }
            public string databaseName { get; set; }
            public string credentialKey { get; set; }
        }
    }
}