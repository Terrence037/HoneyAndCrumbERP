using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmClients : Form
    {
        private List<ClientDto> _allItems = new List<ClientDto>();
        private string _searchQuery = string.Empty;

        public frmClients()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridClients);
            Theme.StylePrimaryButton(btnCreateClient);
            Theme.StyleDarkButton(btnLinkDb);
            Theme.StyleDangerButton(btnArchive);
            Theme.StyleSecondaryButton(btnRestore);
            cboPlan.SelectedIndex = 0;

            btnCreateClient.Text = "Register Client";
            btnLinkDb.Text = "Link DB to Client";
            btnArchive.Text = "Archive Selected";
            btnRestore.Text = "Restore Selected";

            Theme.AddSearchBar(this, gridClients, "Search Clients:", q =>
            {
                _searchQuery = q;
                BindGrid();
            });
        }

        private async void frmClients_Load(object sender, EventArgs e) => await LoadClientsAsync();
        private async void chkShowArchived_CheckedChanged(object sender, EventArgs e) => await LoadClientsAsync();

        private async Task LoadClientsAsync()
        {
            try
            {
                string url = string.Format("companies?includeArchived={0}", chkShowArchived.Checked);
                _allItems = await ApiClient.GetAsync<List<ClientDto>>(url) ?? new List<ClientDto>();
                BindGrid();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("{0} client(s) loaded.", _allItems.Count);
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Failed to load: " + ex.Message;
            }
        }

        private void BindGrid()
        {
            string q = (_searchQuery ?? "").ToLowerInvariant();
            var rows = string.IsNullOrEmpty(q)
                ? _allItems
                : _allItems.Where(c =>
                    (c.companyCode ?? "").ToLowerInvariant().Contains(q) ||
                    (c.companyName ?? "").ToLowerInvariant().Contains(q) ||
                    (c.subscriptionPlan ?? "").ToLowerInvariant().Contains(q)).ToList();

            gridClients.DataSource = rows;
            if (gridClients.Columns["companyId"] != null) gridClients.Columns["companyId"].HeaderText = "ID";
            if (gridClients.Columns["companyCode"] != null) gridClients.Columns["companyCode"].HeaderText = "Code";
            if (gridClients.Columns["companyName"] != null) gridClients.Columns["companyName"].HeaderText = "Bakery / Client";
            if (gridClients.Columns["subscriptionPlan"] != null) gridClients.Columns["subscriptionPlan"].HeaderText = "Plan";
            if (gridClients.Columns["databaseName"] != null) gridClients.Columns["databaseName"].HeaderText = "Database";
            if (gridClients.Columns["credentialKey"] != null) gridClients.Columns["credentialKey"].HeaderText = "Credential Key";
            if (gridClients.Columns["isActive"] != null) gridClients.Columns["isActive"].HeaderText = "Active";
            if (gridClients.Columns["archivedAt"] != null) { gridClients.Columns["archivedAt"].HeaderText = "Archived At"; gridClients.Columns["archivedAt"].DefaultCellStyle.Format = "MMM dd, yyyy"; }
            if (gridClients.Columns["createdAt"] != null) gridClients.Columns["createdAt"].Visible = false;
        }

        private async void btnCreateClient_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Company Name is required.";
                return;
            }

            if (!Theme.Confirm(string.Format("Register new client '{0}' on {1} plan?", txtName.Text.Trim(), cboPlan.SelectedItem), "Confirm Register Client"))
                return;

            btnCreateClient.Enabled = false;
            try
            {
                await ApiClient.PostAsync<object, object>("companies", new
                {
                    companyCode = txtCode.Text.Trim(),
                    companyName = txtName.Text.Trim(),
                    subscriptionPlan = cboPlan.SelectedItem.ToString()
                });

                txtCode.Clear(); txtName.Clear();
                await LoadClientsAsync();
                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Client registered. Select it in the grid to link its database.";
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Register failed: " + ex.Message;
            }
            finally { btnCreateClient.Enabled = true; }
        }

        private async void btnLinkDb_Click(object sender, EventArgs e)
        {
            if (!(gridClients.CurrentRow?.DataBoundItem is ClientDto item)) return;
            if (string.IsNullOrWhiteSpace(txtServer.Text) ||
                string.IsNullOrWhiteSpace(txtDbName.Text) ||
                string.IsNullOrWhiteSpace(txtCredKey.Text))
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Enter Server Name, Database Name, and Credential Key.";
                return;
            }

            if (!Theme.Confirm(string.Format("Link database '{0}' to client '{1}'?", txtDbName.Text.Trim(), item.companyName), "Confirm Link DB"))
                return;

            btnLinkDb.Enabled = false;
            try
            {
                await ApiClient.PostAsync<object, object>("company-databases", new
                {
                    companyId = item.companyId,
                    serverName = txtServer.Text.Trim(),
                    databaseName = txtDbName.Text.Trim(),
                    credentialKey = txtCredKey.Text.Trim()
                });

                txtServer.Clear(); txtDbName.Clear(); txtCredKey.Clear();
                await LoadClientsAsync();
                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Database linked to " + item.companyCode;
            }
            catch (Exception ex)
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Link failed: " + ex.Message;
            }
            finally { btnLinkDb.Enabled = true; }
        }

        private async void btnArchive_Click(object sender, EventArgs e)
        {
            if (!(gridClients.CurrentRow?.DataBoundItem is ClientDto item)) return;
            if (!Theme.Confirm(string.Format("Archive client '{0}'?", item.companyName), "Confirm Archive"))
                return;

            try
            {
                using (UiFeedback.ShowBusy(this, "Archiving client..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("companies/{0}/archive", item.companyId), new { });
                    await LoadClientsAsync();
                }
                if (this.IsDisposed) return;

                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Archived " + item.companyCode;
                UiFeedback.ShowToast(this, string.Format("Archived {0}.", item.companyName), ToastType.Info);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Archive failed: " + ex.Message;
                UiFeedback.ShowToast(this, "Archive failed: " + ex.Message, ToastType.Error);
            }
        }

        private async void btnRestore_Click(object sender, EventArgs e)
        {
            if (!(gridClients.CurrentRow?.DataBoundItem is ClientDto item)) return;
            if (!Theme.Confirm(string.Format("Restore client '{0}'?", item.companyName), "Confirm Restore"))
                return;

            try
            {
                using (UiFeedback.ShowBusy(this, "Restoring client..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("companies/{0}/restore", item.companyId), new { });
                    await LoadClientsAsync();
                }
                if (this.IsDisposed) return;

                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Restored " + item.companyCode;
                UiFeedback.ShowToast(this, string.Format("Restored {0}.", item.companyName), ToastType.Success);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Restore failed: " + ex.Message;
                UiFeedback.ShowToast(this, "Restore failed: " + ex.Message, ToastType.Error);
            }
        }

        private class ClientDto
        {
            public int companyId { get; set; }
            public string companyCode { get; set; }
            public string companyName { get; set; }
            public string subscriptionPlan { get; set; }
            public bool isActive { get; set; }
            public DateTime? archivedAt { get; set; }
            public DateTime createdAt { get; set; }
            public string databaseName { get; set; }
            public string credentialKey { get; set; }
        }
    }
}