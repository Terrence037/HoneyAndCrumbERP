namespace HoneyAndCrumb.Client
{
    partial class frmSplash
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlBorder;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblTag;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ProgressBar progressBar1;
        private HoneyAndCrumb.Client.SpinnerControl spinnerControl1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlBorder = new System.Windows.Forms.Panel();
            this.spinnerControl1 = new HoneyAndCrumb.Client.SpinnerControl();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblTag = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.pnlBorder.SuspendLayout();
            this.SuspendLayout();

            this.pnlBorder.BackColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.pnlBorder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBorder.Controls.Add(this.spinnerControl1);
            this.pnlBorder.Controls.Add(this.progressBar1);
            this.pnlBorder.Controls.Add(this.lblStatus);
            this.pnlBorder.Controls.Add(this.lblTag);
            this.pnlBorder.Controls.Add(this.lblBrand);
            this.pnlBorder.Dock = System.Windows.Forms.DockStyle.Fill;

            this.lblBrand.AutoSize = false;
            this.lblBrand.Font = new System.Drawing.Font("Georgia", 24F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.lblBrand.Location = new System.Drawing.Point(20, 46);
            this.lblBrand.Size = new System.Drawing.Size(440, 44);
            this.lblBrand.Text = "Honey & Crumb";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblTag.AutoSize = false;
            this.lblTag.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTag.ForeColor = System.Drawing.Color.FromArgb(203, 170, 96);
            this.lblTag.Location = new System.Drawing.Point(20, 92);
            this.lblTag.Size = new System.Drawing.Size(440, 22);
            this.lblTag.Text = "HOME BAKERY  •  MULTI-TENANT ERP";
            this.lblTag.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.spinnerControl1.Location = new System.Drawing.Point(222, 132);
            this.spinnerControl1.Name = "spinnerControl1";
            this.spinnerControl1.Size = new System.Drawing.Size(36, 36);

            this.lblStatus.AutoSize = false;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(253, 217, 138);
            this.lblStatus.Location = new System.Drawing.Point(32, 182);
            this.lblStatus.Size = new System.Drawing.Size(416, 22);
            this.lblStatus.Text = "Initializing workspace...";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.progressBar1.Location = new System.Drawing.Point(44, 214);
            this.progressBar1.Maximum = 100;
            this.progressBar1.Size = new System.Drawing.Size(392, 12);
            this.progressBar1.Style = System.Windows.Forms.ProgressBarStyle.Continuous;

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 265);
            this.Controls.Add(this.pnlBorder);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmSplash";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Shown += new System.EventHandler(this.frmSplash_Shown);
            this.pnlBorder.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}