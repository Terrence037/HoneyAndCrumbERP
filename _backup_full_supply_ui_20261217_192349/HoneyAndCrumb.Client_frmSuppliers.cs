using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public partial class frmSuppliers : Form
    {
        private List<SupplierDto> _allItems = new List<SupplierDto>();
        private string _searchQuery = string.Empty;

        public frmSuppliers()
        {
            InitializeComponent();
            Theme.StyleDataGrid(gridRecords);
            Theme.StyleSecondaryButton(btnAdd);
            Theme.StylePrimaryButton(btnSave);
            Theme.StyleDangerButton(btnArchive);
            Theme.StyleSecondaryButton(btnRestore);

            btnAdd.Text = "New Supplier";
            btnSave.Text = "Add Supplier";
            btnArchive.Text = "Archive Selected";
            btnRestore.Text = "Restore Selected";

            var btnEdit = new Button
            {
                Location = new System.Drawing.Point(558, 158),
                Size = new System.Drawing.Size(130, 38),
                Text = "Edit Selected"
            };
            Theme.StyleDarkButton(btnEdit);
            btnEdit.Click += async (s, e) => await EditSelectedAsync();
            grpDetails.Controls.Add(btnEdit);

            Theme.AddSearchBar(this, gridRecords, "Search Suppliers:", q =>
            {
                _searchQuery = q;
                BindGrid();
            });
        }

        private async void frmSuppliers_Load(object sender, EventArgs e) => await LoadSuppliersAsync();
        private async void chkShowArchived_CheckedChanged(object sender, EventArgs e) => await LoadSuppliersAsync();

        private async Task LoadSuppliersAsync()
        {
            try
            {
                string url = string.Format("tenant/{0}/suppliers?includeArchived={1}",
                    Session.CompanyId, chkShowArchived.Checked);
                _allItems = await ApiClient.GetAsync<List<SupplierDto>>(url) ?? new List<SupplierDto>();
                if (this.IsDisposed) return;
                BindGrid();
                lblStatus.ForeColor = Theme.WalnutBrown;
                lblStatus.Text = string.Format("{0} supplier(s) loaded.", _allItems.Count);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Failed to load: " + ex.Message;
            }
        }

        private void BindGrid()
        {
            string q = (_searchQuery ?? "").ToLowerInvariant();
            var rows = string.IsNullOrEmpty(q)
                ? _allItems
                : _allItems.Where(s =>
                    (s.supplierCode ?? "").ToLowerInvariant().Contains(q) ||
                    (s.supplierName ?? "").ToLowerInvariant().Contains(q) ||
                    (s.contactPerson ?? "").ToLowerInvariant().Contains(q)).ToList();

            gridRecords.DataSource = rows;
            if (gridRecords.Columns["supplierId"] != null) gridRecords.Columns["supplierId"].HeaderText = "ID";
            if (gridRecords.Columns["supplierCode"] != null) gridRecords.Columns["supplierCode"].HeaderText = "Code";
            if (gridRecords.Columns["supplierName"] != null) gridRecords.Columns["supplierName"].HeaderText = "Supplier Name";
            if (gridRecords.Columns["contactPerson"] != null) gridRecords.Columns["contactPerson"].HeaderText = "Contact Person";
            if (gridRecords.Columns["contactNumber"] != null) gridRecords.Columns["contactNumber"].HeaderText = "Contact #";
            if (gridRecords.Columns["email"] != null) gridRecords.Columns["email"].HeaderText = "Email";
            if (gridRecords.Columns["address"] != null) gridRecords.Columns["address"].HeaderText = "Address";
            if (gridRecords.Columns["isActive"] != null) gridRecords.Columns["isActive"].HeaderText = "Active";
            if (gridRecords.Columns["archivedAt"] != null) { gridRecords.Columns["archivedAt"].HeaderText = "Archived At"; gridRecords.Columns["archivedAt"].DefaultCellStyle.Format = "MMM dd, yyyy"; }
            if (gridRecords.Columns["createdAt"] != null) gridRecords.Columns["createdAt"].Visible = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtCode.Text = "Auto-generated";
            txtName.Clear(); txtContactPerson.Clear(); txtPhone.Clear(); txtEmail.Clear(); txtAddress.Clear();
            txtName.Focus();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Supplier Name is required.";
                return;
            }

            if (!Theme.Confirm(string.Format("Add supplier '{0}'?", txtName.Text.Trim()), "Confirm Add Supplier"))
                return;

            btnSave.Enabled = false;
            try
            {
                using (UiFeedback.ShowBusy(this, "Saving supplier..."))
                {
                    await ApiClient.PostAsync<object, SupplierDto>(
                        string.Format("tenant/{0}/suppliers", Session.CompanyId),
                        new
                        {
                            supplierCode = "",
                            supplierName = txtName.Text.Trim(),
                            contactPerson = txtContactPerson.Text.Trim(),
                            contactNumber = txtPhone.Text.Trim(),
                            email = txtEmail.Text.Trim(),
                            address = txtAddress.Text.Trim()
                        });

                    btnAdd_Click(null, EventArgs.Empty);
                    await LoadSuppliersAsync();
                }
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Supplier saved with auto-generated code.";
                UiFeedback.ShowToast(this, "Supplier saved.", ToastType.Success);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Save failed: " + ex.Message;
                UiFeedback.ShowToast(this, "Save failed: " + ex.Message, ToastType.Error);
            }
            finally { if (!this.IsDisposed) btnSave.Enabled = true; }
        }

        private async Task EditSelectedAsync()
        {
            if (!(gridRecords.CurrentRow?.DataBoundItem is SupplierDto item))
            {
                MessageBox.Show("Select a supplier row first.", "Edit Supplier", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!await frmAccessCodeModal.AuthorizeManagerOrAdminAsync(this, "edit supplier " + item.supplierCode))
                return;

            using (var dlg = new Form())
            {
                dlg.Text = "Edit Supplier - " + item.supplierCode;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.BackColor = Theme.PearlWhite;
                dlg.ClientSize = new System.Drawing.Size(440, 340);

                var lblN = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new System.Drawing.Point(18, 16), Text = "Supplier Name" };
                var txtN = new TextBox { Font = Theme.BodyFont, Location = new System.Drawing.Point(18, 36), Size = new System.Drawing.Size(400, 25), Text = item.supplierName };

                var lblCp = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new System.Drawing.Point(18, 70), Text = "Contact Person" };
                var txtCp = new TextBox { Font = Theme.BodyFont, Location = new System.Drawing.Point(18, 90), Size = new System.Drawing.Size(400, 25), Text = item.contactPerson };

                var lblPh = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new System.Drawing.Point(18, 124), Text = "Contact Number" };
                var txtPh = new TextBox { Font = Theme.BodyFont, Location = new System.Drawing.Point(18, 144), Size = new System.Drawing.Size(185, 25), Text = item.contactNumber };

                var lblEm = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new System.Drawing.Point(218, 124), Text = "Email" };
                var txtEm = new TextBox { Font = Theme.BodyFont, Location = new System.Drawing.Point(218, 144), Size = new System.Drawing.Size(200, 25), Text = item.email };

                var lblAd = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new System.Drawing.Point(18, 178), Text = "Address" };
                var txtAd = new TextBox { Font = Theme.BodyFont, Location = new System.Drawing.Point(18, 198), Size = new System.Drawing.Size(400, 25), Text = item.address };

                var btnCancel = new Button { DialogResult = DialogResult.Cancel, Location = new System.Drawing.Point(206, 282), Size = new System.Drawing.Size(96, 36), Text = "Cancel" };
                Theme.StyleSecondaryButton(btnCancel);
                var btnOk = new Button { DialogResult = DialogResult.OK, Location = new System.Drawing.Point(314, 282), Size = new System.Drawing.Size(104, 36), Text = "Save" };
                Theme.StylePrimaryButton(btnOk);

                dlg.Controls.AddRange(new Control[] { lblN, txtN, lblCp, txtCp, lblPh, txtPh, lblEm, txtEm, lblAd, txtAd, btnCancel, btnOk });
                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                if (string.IsNullOrWhiteSpace(txtN.Text))
                {
                    MessageBox.Show("Supplier Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!Theme.Confirm(string.Format("Save changes to '{0}'?", txtN.Text.Trim()), "Confirm Edit Supplier")) return;

                try
                {
                    using (UiFeedback.ShowBusy(this, "Updating supplier..."))
                    {
                        await ApiClient.PutAsync<object, object>(
                            string.Format("tenant/{0}/suppliers/{1}", Session.CompanyId, item.supplierId),
                            new { supplierCode = item.supplierCode, supplierName = txtN.Text.Trim(), contactPerson = txtCp.Text.Trim(), contactNumber = txtPh.Text.Trim(), email = txtEm.Text.Trim(), address = txtAd.Text.Trim() });
                        await LoadSuppliersAsync();
                    }
                    if (this.IsDisposed) return;
                    lblStatus.ForeColor = Theme.SuccessGreen;
                    lblStatus.Text = "Updated " + item.supplierCode;
                    UiFeedback.ShowToast(this, "Supplier updated.", ToastType.Success);
                }
                catch (Exception ex)
                {
                    if (this.IsDisposed) return;
                    UiFeedback.ShowToast(this, "Update failed: " + ex.Message, ToastType.Error);
                }
            }
        }

        private async void btnArchive_Click(object sender, EventArgs e)
        {
            if (!(gridRecords.CurrentRow?.DataBoundItem is SupplierDto item)) return;
            if (!Theme.Confirm(string.Format("Archive supplier '{0}'?", item.supplierName), "Confirm Archive")) return;

            try
            {
                using (UiFeedback.ShowBusy(this, "Archiving supplier..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("tenant/{0}/suppliers/{1}/archive", Session.CompanyId, item.supplierId), new { });
                    await LoadSuppliersAsync();
                }
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Archived " + item.supplierCode;
                UiFeedback.ShowToast(this, string.Format("Archived {0}.", item.supplierName), ToastType.Info);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Archive failed: " + ex.Message;
                UiFeedback.ShowToast(this, "Archive failed: " + ex.Message, ToastType.Error);
            }
        }

        private async void btnRestore_Click(object sender, EventArgs e)
        {
            if (!(gridRecords.CurrentRow?.DataBoundItem is SupplierDto item)) return;
            if (!Theme.Confirm(string.Format("Restore supplier '{0}'?", item.supplierName), "Confirm Restore")) return;

            try
            {
                using (UiFeedback.ShowBusy(this, "Restoring supplier..."))
                {
                    await ApiClient.PutAsync<object, object>(
                        string.Format("tenant/{0}/suppliers/{1}/restore", Session.CompanyId, item.supplierId), new { });
                    await LoadSuppliersAsync();
                }
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.SuccessGreen;
                lblStatus.Text = "Restored " + item.supplierCode;
                UiFeedback.ShowToast(this, string.Format("Restored {0}.", item.supplierName), ToastType.Success);
            }
            catch (Exception ex)
            {
                if (this.IsDisposed) return;
                lblStatus.ForeColor = Theme.ErrorCrimson;
                lblStatus.Text = "Restore failed: " + ex.Message;
                UiFeedback.ShowToast(this, "Restore failed: " + ex.Message, ToastType.Error);
            }
        }

        private class SupplierDto
        {
            public int supplierId { get; set; }
            public string supplierCode { get; set; }
            public string supplierName { get; set; }
            public string contactPerson { get; set; }
            public string contactNumber { get; set; }
            public string email { get; set; }
            public string address { get; set; }
            public bool isActive { get; set; }
            public DateTime? archivedAt { get; set; }
            public DateTime createdAt { get; set; }
        }
    }
}