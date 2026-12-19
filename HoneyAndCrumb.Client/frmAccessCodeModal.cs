using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public class frmAccessCodeModal : Form
    {
        private TextBox _txtCode;
        private Label _lblError;
        private Button _btnVerify;
        private Button _btnCancel;

        public string AuthorizedBy { get; private set; }
        public string VerifiedCode { get; private set; }

        public frmAccessCodeModal(string actionDescription)
        {
            InitializeModal(actionDescription);
        }

        private void InitializeModal(string actionDescription)
        {
            this.Text = "Manager / Owner Authorization";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Theme.PearlWhite;
            this.ClientSize = new Size(440, 235);

            var header = new Panel
            {
                BackColor = Theme.Espresso,
                Dock = DockStyle.Top,
                Height = 48
            };
            var lblTitle = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = Theme.LightHoney,
                Padding = new Padding(14, 0, 14, 0),
                Text = "🔒  Manager / Owner Access Required",
                TextAlign = ContentAlignment.MiddleLeft
            };
            header.Controls.Add(lblTitle);

            var lblInfo = new Label
            {
                AutoSize = false,
                Font = Theme.BodyFont,
                ForeColor = Theme.Espresso,
                Location = new Point(20, 62),
                Size = new Size(400, 40),
                Text = string.Format("Staff access requires a Manager or Owner access code to {0}.", actionDescription)
            };

            var lblPin = new Label
            {
                AutoSize = true,
                Font = Theme.LabelFont,
                ForeColor = Theme.WalnutBrown,
                Location = new Point(20, 108),
                Text = "Manager / Owner Access Code (PIN or Password)"
            };

            _txtCode = new TextBox
            {
                Font = new Font("Segoe UI", 11F),
                Location = new Point(20, 128),
                Size = new Size(400, 27),
                UseSystemPasswordChar = true
            };

            _lblError = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Theme.ErrorCrimson,
                Location = new Point(20, 160),
                Size = new Size(400, 20),
                Text = ""
            };

            _btnCancel = new Button
            {
                DialogResult = DialogResult.Cancel,
                Location = new Point(206, 186),
                Size = new Size(100, 36),
                Text = "Cancel"
            };
            Theme.StyleSecondaryButton(_btnCancel);

            _btnVerify = new Button
            {
                Location = new Point(316, 186),
                Size = new Size(104, 36),
                Text = "Authorize"
            };
            Theme.StylePrimaryButton(_btnVerify);
            _btnVerify.Click += async (s, e) => await VerifyAsync();

            this.Controls.Add(_btnVerify);
            this.Controls.Add(_btnCancel);
            this.Controls.Add(_lblError);
            this.Controls.Add(_txtCode);
            this.Controls.Add(lblPin);
            this.Controls.Add(lblInfo);
            this.Controls.Add(header);
            this.AcceptButton = _btnVerify;
            this.CancelButton = _btnCancel;
            this.Shown += (s, e) => _txtCode.Focus();
        }

        private async Task VerifyAsync()
        {
            _lblError.Text = string.Empty;
            if (string.IsNullOrWhiteSpace(_txtCode.Text))
            {
                _lblError.Text = "Please enter a Manager or Owner access code.";
                return;
            }

            _btnVerify.Enabled = false;
            _btnVerify.Text = "Checking...";
            try
            {
                var res = await ApiClient.PostAsync<object, OverrideResponse>(
                    "auth/verify-override",
                    new { companyId = Session.CompanyId, accessCode = _txtCode.Text.Trim() });

                if (this.IsDisposed) return;
                AuthorizedBy = string.Format("{0} ({1})", res.authorizedBy, res.role);
                VerifiedCode = _txtCode.Text.Trim();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                _lblError.Text = ApiException.IsUnauthorized(ex)
                    ? "Invalid Manager or Owner access code."
                    : "Verification failed: " + ex.Message;
                _txtCode.SelectAll();
                _txtCode.Focus();
            }
            finally
            {
                if (!this.IsDisposed)
                {
                    _btnVerify.Enabled = true;
                    _btnVerify.Text = "Authorize";
                }
            }
        }

        public static async Task<bool> AuthorizeManagerOrAdminAsync(Control owner, string actionDescription)
        {
            if (string.Equals(Session.Role, "Owner", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(Session.Role, "Manager", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(Session.Role, "SuperAdmin", StringComparison.OrdinalIgnoreCase))
            {
                await Task.CompletedTask;
                return true;
            }

            using (var dlg = new frmAccessCodeModal(actionDescription))
            {
                if (dlg.ShowDialog(owner?.FindForm()) == DialogResult.OK)
                {
                    UiFeedback.ShowToast(owner, "Override authorized by " + dlg.AuthorizedBy, ToastType.Info);
                    return true;
                }
                return false;
            }
        }

        private class OverrideResponse
        {
            public string authorizedBy { get; set; }
            public string role { get; set; }
        }
    }
}