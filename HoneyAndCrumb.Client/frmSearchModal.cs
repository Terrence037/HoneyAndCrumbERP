using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public class SearchChoice
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Details { get; set; }
    }

    public class frmSearchModal : Form
    {
        private readonly List<SearchChoice> _items;
        private TextBox _txtSearch;
        private DataGridView _grid;
        private Button _btnSelect;
        private Button _btnCancel;

        public SearchChoice SelectedChoice { get; private set; }

        public frmSearchModal(string title, List<SearchChoice> items)
        {
            _items = items ?? new List<SearchChoice>();
            InitializeModal(title);
            BindGrid(string.Empty);
        }

        private void InitializeModal(string title)
        {
            this.Text = title;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Theme.Cream;
            this.ClientSize = new Size(640, 460);
            this.Padding = new Padding(14);

            var pnlTop = new Panel
            {
                BackColor = Theme.PearlWhite,
                BorderStyle = BorderStyle.FixedSingle,
                Dock = DockStyle.Top,
                Height = 54,
                Padding = new Padding(10)
            };

            var lbl = new Label
            {
                AutoSize = true,
                Font = Theme.LabelFont,
                ForeColor = Theme.WalnutBrown,
                Location = new Point(12, 17),
                Text = "Type to search:"
            };

            _txtSearch = new TextBox
            {
                Font = new Font("Segoe UI", 11F),
                Location = new Point(124, 13),
                Width = 470
            };
            _txtSearch.TextChanged += (s, e) => BindGrid(_txtSearch.Text);
            _txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    ConfirmSelection();
                }
            };

            pnlTop.Controls.Add(lbl);
            pnlTop.Controls.Add(_txtSearch);

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                MultiSelect = false
            };
            Theme.StyleDataGrid(_grid);
            _grid.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) ConfirmSelection();
            };

            var pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 52,
                Padding = new Padding(0, 10, 0, 0)
            };

            _btnCancel = new Button
            {
                DialogResult = DialogResult.Cancel,
                Location = new Point(394, 12),
                Size = new Size(100, 38),
                Text = "Cancel"
            };
            Theme.StyleSecondaryButton(_btnCancel);

            _btnSelect = new Button
            {
                Location = new Point(504, 12),
                Size = new Size(108, 38),
                Text = "Select"
            };
            Theme.StylePrimaryButton(_btnSelect);
            _btnSelect.Click += (s, e) => ConfirmSelection();

            pnlBottom.Controls.Add(_btnCancel);
            pnlBottom.Controls.Add(_btnSelect);

            this.Controls.Add(_grid);
            this.Controls.Add(pnlTop);
            this.Controls.Add(pnlBottom);
            this.AcceptButton = _btnSelect;
            this.CancelButton = _btnCancel;
            this.Shown += (s, e) => _txtSearch.Focus();
        }

        private void BindGrid(string query)
        {
            string q = (query ?? "").Trim().ToLowerInvariant();
            var rows = string.IsNullOrEmpty(q)
                ? _items
                : _items.Where(i =>
                    (i.Code ?? "").ToLowerInvariant().Contains(q) ||
                    (i.Name ?? "").ToLowerInvariant().Contains(q) ||
                    (i.Details ?? "").ToLowerInvariant().Contains(q)).ToList();

            _grid.DataSource = rows;
            if (_grid.Columns["Id"] != null) _grid.Columns["Id"].Visible = false;
            if (_grid.Columns["Code"] != null) _grid.Columns["Code"].Width = 110;
            if (_grid.Columns["Name"] != null) _grid.Columns["Name"].HeaderText = "Name";
            if (_grid.Columns["Details"] != null) _grid.Columns["Details"].HeaderText = "Details";
        }

        private void ConfirmSelection()
        {
            if (_grid.CurrentRow?.DataBoundItem is SearchChoice choice)
            {
                SelectedChoice = choice;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}