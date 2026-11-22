namespace HoneyAndCrumb.Client
{
    partial class frmBusinessIntelligence
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.FlowLayoutPanel flowKpis;
        private System.Windows.Forms.Panel pnlKpi1;
        private System.Windows.Forms.Label lblKpi1Title;
        private System.Windows.Forms.Label lblKpi1Val;
        private System.Windows.Forms.Panel pnlKpi2;
        private System.Windows.Forms.Label lblKpi2Title;
        private System.Windows.Forms.Label lblKpi2Val;
        private System.Windows.Forms.Panel pnlKpi3;
        private System.Windows.Forms.Label lblKpi3Title;
        private System.Windows.Forms.Label lblKpi3Val;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartBi;
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblHeader = new System.Windows.Forms.Label();
            this.flowKpis = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlKpi1 = new System.Windows.Forms.Panel();
            this.lblKpi1Val = new System.Windows.Forms.Label();
            this.lblKpi1Title = new System.Windows.Forms.Label();
            this.pnlKpi2 = new System.Windows.Forms.Panel();
            this.lblKpi2Val = new System.Windows.Forms.Label();
            this.lblKpi2Title = new System.Windows.Forms.Label();
            this.pnlKpi3 = new System.Windows.Forms.Panel();
            this.lblKpi3Val = new System.Windows.Forms.Label();
            this.lblKpi3Title = new System.Windows.Forms.Label();
            this.chartBi = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblStatus = new System.Windows.Forms.Label();
            this.flowKpis.SuspendLayout();
            this.pnlKpi1.SuspendLayout();
            this.pnlKpi2.SuspendLayout();
            this.pnlKpi3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartBi)).BeginInit();
            this.SuspendLayout();

            this.lblHeader.AutoSize = true;
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblHeader.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblHeader.Text = "Business Intelligence";

            this.flowKpis.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowKpis.Height = 120;
            this.flowKpis.Controls.Add(this.pnlKpi1);
            this.flowKpis.Controls.Add(this.pnlKpi2);
            this.flowKpis.Controls.Add(this.pnlKpi3);

            this.pnlKpi1.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.pnlKpi1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpi1.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlKpi1.Size = new System.Drawing.Size(260, 104);
            this.pnlKpi1.Controls.Add(this.lblKpi1Val);
            this.pnlKpi1.Controls.Add(this.lblKpi1Title);

            this.lblKpi1Title.AutoSize = true;
            this.lblKpi1Title.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKpi1Title.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblKpi1Title.Location = new System.Drawing.Point(16, 14);
            this.lblKpi1Title.Text = "Metric 1";

            this.lblKpi1Val.AutoSize = true;
            this.lblKpi1Val.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblKpi1Val.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblKpi1Val.Location = new System.Drawing.Point(14, 42);
            this.lblKpi1Val.Text = "0";

            this.pnlKpi2.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.pnlKpi2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpi2.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlKpi2.Size = new System.Drawing.Size(260, 104);
            this.pnlKpi2.Controls.Add(this.lblKpi2Val);
            this.pnlKpi2.Controls.Add(this.lblKpi2Title);

            this.lblKpi2Title.AutoSize = true;
            this.lblKpi2Title.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKpi2Title.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblKpi2Title.Location = new System.Drawing.Point(16, 14);
            this.lblKpi2Title.Text = "Metric 2";

            this.lblKpi2Val.AutoSize = true;
            this.lblKpi2Val.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblKpi2Val.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblKpi2Val.Location = new System.Drawing.Point(14, 42);
            this.lblKpi2Val.Text = "0";

            this.pnlKpi3.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.pnlKpi3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpi3.Size = new System.Drawing.Size(260, 104);
            this.pnlKpi3.Controls.Add(this.lblKpi3Val);
            this.pnlKpi3.Controls.Add(this.lblKpi3Title);

            this.lblKpi3Title.AutoSize = true;
            this.lblKpi3Title.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKpi3Title.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblKpi3Title.Location = new System.Drawing.Point(16, 14);
            this.lblKpi3Title.Text = "Metric 3";

            this.lblKpi3Val.AutoSize = true;
            this.lblKpi3Val.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblKpi3Val.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblKpi3Val.Location = new System.Drawing.Point(14, 42);
            this.lblKpi3Val.Text = "0";

            this.chartBi.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.chartBi.BorderlineColor = System.Drawing.Color.FromArgb(198, 178, 123);
            this.chartBi.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea1.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            chartArea1.Name = "MainArea";
            this.chartBi.ChartAreas.Add(chartArea1);
            this.chartBi.Dock = System.Windows.Forms.DockStyle.Fill;
            series1.ChartArea = "MainArea";
            series1.Color = System.Drawing.Color.FromArgb(203, 170, 96);
            series1.Name = "Analytics";
            this.chartBi.Series.Add(series1);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblStatus.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.chartBi);
            this.Controls.Add(this.flowKpis);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblStatus);
            this.Name = "frmBusinessIntelligence";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Business Intelligence";
            this.Load += new System.EventHandler(this.frmBusinessIntelligence_Load);
            this.flowKpis.ResumeLayout(false);
            this.pnlKpi1.ResumeLayout(false);
            this.pnlKpi1.PerformLayout();
            this.pnlKpi2.ResumeLayout(false);
            this.pnlKpi2.PerformLayout();
            this.pnlKpi3.ResumeLayout(false);
            this.pnlKpi3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartBi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}