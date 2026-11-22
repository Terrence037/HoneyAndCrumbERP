namespace HoneyAndCrumb.Client
{
    partial class frmIngredients
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.DataGridView gridInventory;
        private System.Windows.Forms.GroupBox grpStock;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox cboProduct;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.TextBox txtQty;
        private System.Windows.Forms.Label lblReorder;
        private System.Windows.Forms.TextBox txtReorder;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeader = new System.Windows.Forms.Label();
            this.gridInventory = new System.Windows.Forms.DataGridView();
            this.grpStock = new System.Windows.Forms.GroupBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtReorder = new System.Windows.Forms.TextBox();
            this.lblReorder = new System.Windows.Forms.Label();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.lblQty = new System.Windows.Forms.Label();
            this.cboProduct = new System.Windows.Forms.ComboBox();
            this.lblProduct = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridInventory)).BeginInit();
            this.grpStock.SuspendLayout();
            this.SuspendLayout();

            this.lblHeader.AutoSize = true;
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.lblHeader.Padding = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.lblHeader.Text = "Ingredients & Stock Levels";

            this.gridInventory.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridInventory.MultiSelect = false;
            this.gridInventory.Name = "gridInventory";
            this.gridInventory.ReadOnly = true;
            this.gridInventory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridInventory.Size = new System.Drawing.Size(968, 300);

            this.grpStock.BackColor = System.Drawing.Color.FromArgb(255, 251, 247);
            this.grpStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpStock.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.grpStock.ForeColor = System.Drawing.Color.FromArgb(25, 21, 12);
            this.grpStock.Text = "Update Stock Level";
            this.grpStock.Controls.Add(this.lblStatus);
            this.grpStock.Controls.Add(this.btnSave);
            this.grpStock.Controls.Add(this.txtReorder);
            this.grpStock.Controls.Add(this.lblReorder);
            this.grpStock.Controls.Add(this.txtQty);
            this.grpStock.Controls.Add(this.lblQty);
            this.grpStock.Controls.Add(this.cboProduct);
            this.grpStock.Controls.Add(this.lblProduct);

            this.lblProduct.AutoSize = true;
            this.lblProduct.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblProduct.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblProduct.Location = new System.Drawing.Point(20, 34);
            this.lblProduct.Text = "Menu Item / Stock Product";

            this.cboProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProduct.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboProduct.Location = new System.Drawing.Point(20, 54);
            this.cboProduct.Size = new System.Drawing.Size(300, 25);

            this.lblQty.AutoSize = true;
            this.lblQty.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblQty.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblQty.Location = new System.Drawing.Point(340, 34);
            this.lblQty.Text = "Quantity on Hand";

            this.txtQty.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtQty.Location = new System.Drawing.Point(340, 54);
            this.txtQty.Size = new System.Drawing.Size(150, 25);

            this.lblReorder.AutoSize = true;
            this.lblReorder.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblReorder.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblReorder.Location = new System.Drawing.Point(510, 34);
            this.lblReorder.Text = "Reorder Level";

            this.txtReorder.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtReorder.Location = new System.Drawing.Point(510, 54);
            this.txtReorder.Size = new System.Drawing.Size(150, 25);

            this.btnSave.Location = new System.Drawing.Point(20, 104);
            this.btnSave.Size = new System.Drawing.Size(170, 38);
            this.btnSave.Text = "Update Stock";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(101, 85, 48);
            this.lblStatus.Location = new System.Drawing.Point(20, 158);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(255, 243, 228);
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.grpStock);
            this.Controls.Add(this.gridInventory);
            this.Controls.Add(this.lblHeader);
            this.Name = "frmIngredients";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Text = "Ingredients & Stock";
            this.Load += new System.EventHandler(this.frmIngredients_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridInventory)).EndInit();
            this.grpStock.ResumeLayout(false);
            this.grpStock.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}