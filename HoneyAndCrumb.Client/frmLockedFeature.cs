using System;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmLockedFeature : Form
    {
        public frmLockedFeature(string moduleName, string requiredPlan)
        {
            InitializeComponent();
            lblTitle.Text = moduleName + " is Locked";
            lblPlanInfo.Text = string.Format("Requires {0} Plan  •  Current Plan: {1}",
                requiredPlan, Session.SubscriptionPlan ?? "Micro");
            lblMessage.Text = string.Format(
                "Your company ({0}) is currently subscribed to the {1} plan, which does not include {2}.",
                Session.CompanyName, Session.SubscriptionPlan ?? "Micro", moduleName);
            lblHint.Text = string.Equals(Session.Role, "Owner", StringComparison.OrdinalIgnoreCase)
                ? "Open My Subscription to upgrade your plan or add this module."
                : "Ask your Owner to upgrade the subscription or add this module.";
            CenterCard();
        }

        private void frmLockedFeature_Resize(object sender, EventArgs e) => CenterCard();

        private void CenterCard()
        {
            pnlCard.Left = Math.Max(16, (this.ClientSize.Width - pnlCard.Width) / 2);
            pnlCard.Top = Math.Max(16, (this.ClientSize.Height - pnlCard.Height) / 2);
        }
    }
}