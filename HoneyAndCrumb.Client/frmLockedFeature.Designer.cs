namespace HoneyAndCrumb.Client
{
    partial class frmLockedFeature
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Panel pnlBadge;
        private System.Windows.Forms.Label lblLockIcon;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPlanInfo;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label lblHint;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            this.lblPlanInfo = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlBadge = new System.Windows.Forms.Panel();
            this.lblLockIcon = new System.Windows.Forms.Label();
            this.pnlCard.SuspendLayout();
            this.pnlBadge.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlCard
            // 
            this.pnlCard.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard.Controls.Add(this.lblHint);
            this.pnlCard.Controls.Add(this.lblMessage);
            this.pnlCard.Controls.Add(this.lblPlanInfo);
            this.pnlCard.Controls.Add(this.lblTitle);
            this.pnlCard.Controls.Add(this.pnlBadge);
            this.pnlCard.Location = new System.Drawing.Point(210, 110);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(540, 340);

            // 
            // pnlBadge
            // 
            this.pnlBadge.BackColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.pnlBadge.Controls.Add(this.lblLockIcon);
            this.pnlBadge.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBadge.Size = new System.Drawing.Size(538, 86);

            // 
            // lblLockIcon
            // 
            this.lblLockIcon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLockIcon.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblLockIcon.ForeColor = System.Drawing.Color.FromArgb(253, 217, 138);
            this.lblLockIcon.Text = "🔒  FEATURE LOCKED";
            this.lblLockIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblTitle.Location = new System.Drawing.Point(24, 110);
            this.lblTitle.Size = new System.Drawing.Size(490, 34);
            this.lblTitle.Text = "Module Locked";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // lblPlanInfo
            // 
            this.lblPlanInfo.AutoSize = false;
            this.lblPlanInfo.BackColor = System.Drawing.Color.FromArgb(254, 234, 188);
            this.lblPlanInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPlanInfo.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblPlanInfo.Location = new System.Drawing.Point(95, 158);
            this.lblPlanInfo.Size = new System.Drawing.Size(350, 34);
            this.lblPlanInfo.Text = "Requires Small Plan  •  Current: Micro";
            this.lblPlanInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // lblMessage
            // 
            this.lblMessage.AutoSize = false;
            this.lblMessage.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblMessage.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblMessage.Location = new System.Drawing.Point(36, 210);
            this.lblMessage.Size = new System.Drawing.Size(468, 54);
            this.lblMessage.Text = "This module is not included in your bakery's active subscription plan.";
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // lblHint
            // 
            this.lblHint.AutoSize = false;
            this.lblHint.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblHint.Location = new System.Drawing.Point(36, 276);
            this.lblHint.Size = new System.Drawing.Size(468, 36);
            this.lblHint.Text = "Contact your Honey & Crumb Super Admin to upgrade your subscription.";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // frmLockedFeature
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.ClientSize = new System.Drawing.Size(960, 580);
            this.Controls.Add(this.pnlCard);
            this.Name = "frmLockedFeature";
            this.Text = "Feature Locked";
            this.Resize += new System.EventHandler(this.frmLockedFeature_Resize);
            this.pnlCard.ResumeLayout(false);
            this.pnlBadge.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}