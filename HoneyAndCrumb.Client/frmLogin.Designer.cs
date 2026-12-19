namespace HoneyAndCrumb.Client
{
    partial class frmLogin
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Panel pnlBrandAccent;
        private System.Windows.Forms.Label lblBrandTitle;
        private System.Windows.Forms.Label lblBrandSubtitle;
        private System.Windows.Forms.Label lblBrandTagline;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblSignIn;
        private System.Windows.Forms.Label lblSignInHint;
        private System.Windows.Forms.Label lblServer;
        private System.Windows.Forms.Label lblCompany;
        private System.Windows.Forms.Label lblCompanyHint;
        private System.Windows.Forms.TextBox txtCompany;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Label lblError;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.pnlBrandAccent = new System.Windows.Forms.Panel();
            this.lblBrandTagline = new System.Windows.Forms.Label();
            this.lblBrandSubtitle = new System.Windows.Forms.Label();
            this.lblBrandTitle = new System.Windows.Forms.Label();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblError = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtCompany = new System.Windows.Forms.TextBox();
            this.lblCompanyHint = new System.Windows.Forms.Label();
            this.lblCompany = new System.Windows.Forms.Label();
            this.txtUser = new System.Windows.Forms.TextBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.lblServer = new System.Windows.Forms.Label();
            this.lblSignInHint = new System.Windows.Forms.Label();
            this.lblSignIn = new System.Windows.Forms.Label();
            this.pnlBrand.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();

            // Left: brand panel
            this.pnlBrand.BackColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.pnlBrand.Controls.Add(this.lblBrandTagline);
            this.pnlBrand.Controls.Add(this.lblBrandSubtitle);
            this.pnlBrand.Controls.Add(this.lblBrandTitle);
            this.pnlBrand.Controls.Add(this.pnlBrandAccent);
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBrand.Size = new System.Drawing.Size(300, 564);

            this.pnlBrandAccent.BackColor = System.Drawing.Color.FromArgb(253, 217, 138);
            this.pnlBrandAccent.Location = new System.Drawing.Point(37, 200);
            this.pnlBrandAccent.Size = new System.Drawing.Size(44, 4);

            this.lblBrandTitle.AutoSize = true;
            this.lblBrandTitle.Font = new System.Drawing.Font("Georgia", 26F, System.Drawing.FontStyle.Bold);
            this.lblBrandTitle.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.lblBrandTitle.Location = new System.Drawing.Point(30, 216);
            this.lblBrandTitle.Text = "Honey & Crumb";

            this.lblBrandSubtitle.AutoSize = true;
            this.lblBrandSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBrandSubtitle.ForeColor = System.Drawing.Color.FromArgb(203, 170, 96);
            this.lblBrandSubtitle.Location = new System.Drawing.Point(37, 270);
            this.lblBrandSubtitle.Text = "BAKERY ERP SYSTEM";

            this.lblBrandTagline.AutoSize = true;
            this.lblBrandTagline.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBrandTagline.ForeColor = System.Drawing.Color.FromArgb(198, 178, 123);
            this.lblBrandTagline.Location = new System.Drawing.Point(37, 304);
            this.lblBrandTagline.MaximumSize = new System.Drawing.Size(228, 0);
            this.lblBrandTagline.Text = "Orders, stock, payroll and reports, all in one place.";

            // Right: sign-in form
            this.pnlCard.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.pnlCard.Controls.Add(this.lblError);
            this.pnlCard.Controls.Add(this.btnLogin);
            this.pnlCard.Controls.Add(this.chkShowPassword);
            this.pnlCard.Controls.Add(this.txtPassword);
            this.pnlCard.Controls.Add(this.lblPassword);
            this.pnlCard.Controls.Add(this.txtCompany);
            this.pnlCard.Controls.Add(this.lblCompanyHint);
            this.pnlCard.Controls.Add(this.lblCompany);
            this.pnlCard.Controls.Add(this.txtUser);
            this.pnlCard.Controls.Add(this.lblUser);
            this.pnlCard.Controls.Add(this.lblServer);
            this.pnlCard.Controls.Add(this.lblSignInHint);
            this.pnlCard.Controls.Add(this.lblSignIn);
            this.pnlCard.Dock = System.Windows.Forms.DockStyle.Fill;

            this.lblSignIn.AutoSize = true;
            this.lblSignIn.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblSignIn.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblSignIn.Location = new System.Drawing.Point(52, 48);
            this.lblSignIn.Text = "Welcome back";

            this.lblSignInHint.AutoSize = true;
            this.lblSignInHint.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSignInHint.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblSignInHint.Location = new System.Drawing.Point(56, 92);
            this.lblSignInHint.Text = "Sign in to your bakery workspace";

            this.lblServer.AutoSize = true;
            this.lblServer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblServer.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblServer.Location = new System.Drawing.Point(56, 122);
            this.lblServer.Text = "Detecting connection...";

            this.lblCompany.AutoSize = true;
            this.lblCompany.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCompany.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblCompany.Location = new System.Drawing.Point(56, 160);
            this.lblCompany.Text = "Company code";

            this.lblCompanyHint.AutoSize = true;
            this.lblCompanyHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCompanyHint.ForeColor = System.Drawing.Color.FromArgb(150, 130, 90);
            this.lblCompanyHint.Location = new System.Drawing.Point(160, 162);
            this.lblCompanyHint.Text = "leave blank for Super Admin";

            this.txtCompany.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtCompany.Location = new System.Drawing.Point(56, 183);
            this.txtCompany.Size = new System.Drawing.Size(348, 26);
            this.txtCompany.TabIndex = 0;

            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblUser.Location = new System.Drawing.Point(56, 238);
            this.lblUser.Text = "Username";

            this.txtUser.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtUser.Location = new System.Drawing.Point(56, 261);
            this.txtUser.Size = new System.Drawing.Size(348, 26);
            this.txtUser.TabIndex = 1;

            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblPassword.Location = new System.Drawing.Point(56, 316);
            this.lblPassword.Text = "Password";

            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtPassword.Location = new System.Drawing.Point(56, 339);
            this.txtPassword.Size = new System.Drawing.Size(348, 26);
            this.txtPassword.TabIndex = 2;
            this.txtPassword.UseSystemPasswordChar = true;

            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.chkShowPassword.Location = new System.Drawing.Point(56, 394);
            this.chkShowPassword.TabIndex = 3;
            this.chkShowPassword.Text = "Show password";
            this.chkShowPassword.UseVisualStyleBackColor = true;

            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(253, 217, 138);
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.btnLogin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(203, 170, 96);
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.btnLogin.Location = new System.Drawing.Point(56, 428);
            this.btnLogin.Size = new System.Drawing.Size(348, 46);
            this.btnLogin.TabIndex = 4;
            this.btnLogin.Text = "Log in";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            this.lblError.AutoSize = true;
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(165, 42, 42);
            this.lblError.Location = new System.Drawing.Point(56, 490);
            this.lblError.MaximumSize = new System.Drawing.Size(348, 0);

            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.ClientSize = new System.Drawing.Size(760, 564);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.pnlBrand);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Honey & Crumb ERP — Sign In";
            this.pnlBrand.ResumeLayout(false);
            this.pnlBrand.PerformLayout();
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}