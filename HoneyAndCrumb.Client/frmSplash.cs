using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmSplash : Form
    {
        public frmSplash()
        {
            InitializeComponent();
        }

        private async void frmSplash_Shown(object sender, EventArgs e)
        {
            lblStatus.Text = "Loading Honey & Crumb modules...";
            progressBar1.Value = 25;
            await Task.Delay(250);

            lblStatus.Text = ApiClient.IsLocalOnly ? "Connecting to local database..." : "Detecting Cloud server & LocalDB backup...";
            progressBar1.Value = 60;
            bool online = await ApiClient.DetectConnectionAsync();

            progressBar1.Value = 90;
            lblStatus.Text = ApiClient.IsLocalOnly
                ? "Using Local Database"
                : (online
                    ? "Connected to Cloud Server (Local Backup active)"
                    : "Offline Mode — Using LocalDB Backup");
            await Task.Delay(350);

            progressBar1.Value = 100;
            await Task.Delay(150);
            this.Close();
        }
    }
}