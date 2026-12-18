using System;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmLogin : Form
    {
        private const string PinnedCompanyCode = "COMP-C";

        public frmLogin()
        {
            InitializeComponent();
            lblError.Text = string.Empty;
            this.Load += frmLogin_Load;
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            lblServer.Text = ApiClient.IsOffline
                ? "● Offline Mode: Local Backup (Tenant C)"
                : "● Connected: Cloud Server (Tenant C)";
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
                    CompanyCode = PinnedCompanyCode,
                    Username = txtUser.Text.Trim(),
                    Password = txtPassword.Text
                };

                using (UiFeedback.ShowBusy(this, "Authenticating & syncing Tenant C backup..."))
                {
                    var res = await ApiClient.PostAsync<LoginRequest, LoginResponse>("auth/login", req);

                    Session.CompanyId = res.companyId;
                    Session.CompanyCode = res.companyCode;
                    Session.CompanyName = res.companyName;
                    Session.Username = res.username;
                    Session.FullName = res.fullName;
                    Session.Role = res.role;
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
                lblError.Text = ex.Message.Contains("401")
                    ? "Invalid username or password."
                    : "Unable to sign in: " + ex.Message;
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
            public int companyId { get; set; }
            public string companyCode { get; set; }
            public string companyName { get; set; }
            public string username { get; set; }
            public string fullName { get; set; }
            public string role { get; set; }
            public string subscriptionPlan { get; set; }
            public string[] permissions { get; set; }
            public string[] addOnModules { get; set; }
        }
    }
}