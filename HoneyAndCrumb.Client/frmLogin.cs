using System;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmLogin : Form
    {
        // Remembers the last company code for this session so it does not have to be retyped after logging out.
        private static string _lastCompanyCode = string.Empty;

        public frmLogin()
        {
            InitializeComponent();
            Theme.StylePrimaryButton(btnLogin);
            Theme.StyleTextField(txtCompany);
            Theme.StyleTextField(txtUser);
            txtCompany.Text = _lastCompanyCode;
            Theme.StyleTextField(txtPassword);
            chkShowPassword.CheckedChanged += (s, e) => txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            lblError.Text = string.Empty;
            this.Load += frmLogin_Load;

            // Keep the connection label in step with the real connection state.
            ApiClient.StatusChanged += UpdateServerLabel;
            this.FormClosed += (s, e) => ApiClient.StatusChanged -= UpdateServerLabel;
        }

        private void UpdateServerLabel()
        {
            if (IsDisposed || !IsHandleCreated) return;
            if (InvokeRequired) { BeginInvoke(new Action(UpdateServerLabel)); return; }
            if (lblServer == null) return;

            if (ApiClient.IsLocalOnly)
            {
                lblServer.Text = "● Local Database";
                lblServer.ForeColor = Theme.SuccessGreen;
                return;
            }

            lblServer.Text = ApiClient.IsOffline
                ? "● Offline Mode: Using Local Backup"
                : "● Connected: Cloud Server";
            lblServer.ForeColor = ApiClient.IsOffline ? Theme.WarningAmber : Theme.SuccessGreen;
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            UpdateServerLabel();
            (string.IsNullOrEmpty(txtCompany.Text) ? txtCompany : txtUser).Focus();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;

            if (string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblError.Text = "Please enter your username and password.";
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = "Signing in...";

            try
            {
                var req = new LoginRequest
                {
                    CompanyCode = txtCompany.Text.Trim(),
                    Username = txtUser.Text.Trim(),
                    Password = txtPassword.Text
                };

                using (UiFeedback.ShowBusy(this, "Authenticating & syncing workspace..."))
                {
                    ApiClient.SetToken(null);
                    var res = await ApiClient.PostAsync<LoginRequest, LoginResponse>("auth/login", req);
                    ApiClient.SetToken(res.token);
                    _lastCompanyCode = txtCompany.Text.Trim();

                    Session.UserId = res.userId;
                    Session.CompanyId = res.companyId;
                    Session.CompanyCode = res.companyCode;
                    Session.CompanyName = res.companyName;
                    Session.Username = res.username;
                    Session.FullName = res.fullName;
                    Session.Role = res.role;
                    Session.BranchId = res.branchId;
                    Session.BranchName = res.branchName;
                    Session.SubscriptionPlan = res.subscriptionPlan;
                    Session.SetPermissions(res.permissions);
                    Session.SetAddOnModules(res.addOnModules);

                    await ApiClient.BackupCloudToLocalAsync(Session.CompanyId);
                }

                this.Hide();
                var main = new frmMain();
                main.FormClosed += (s, args) =>
                {
                    if (main.LoggedOut)
                    {
                        txtPassword.Clear();
                        lblError.Text = string.Empty;
                        this.Show();
                    }
                    else
                    {
                        this.Close();
                    }
                };
                main.Show();
            }
            catch (Exception ex)
            {
                lblError.Text = ApiException.IsUnauthorized(ex)
                    ? "Invalid username or password."
                    : "Unable to sign in: " + ex.Message;
                txtPassword.SelectAll();
                txtPassword.Focus();
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "Log in";
            }
        }

        private class LoginRequest
        {
            public string CompanyCode { get; set; }
            public string Username { get; set; }
            public string Password { get; set; }
        }

        private class LoginResponse
        {
            public string token { get; set; }
            public string userId { get; set; }
            public int companyId { get; set; }
            public string companyCode { get; set; }
            public string companyName { get; set; }
            public string username { get; set; }
            public string fullName { get; set; }
            public string role { get; set; }
            public int? branchId { get; set; }
            public string branchName { get; set; }
            public string subscriptionPlan { get; set; }
            public string[] permissions { get; set; }
            public string[] addOnModules { get; set; }
        }
    }
}
