using System;
using System.Drawing;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public static class Theme
    {
        // Honey & Crumb Brand Palette
        public static readonly Color Espresso = Color.FromArgb(25, 21, 12);         // #19150C
        public static readonly Color CoffeeBrown = Color.FromArgb(76, 64, 36);     // #4C4024
        public static readonly Color WalnutBrown = Color.FromArgb(101, 85, 48);    // #655530
        public static readonly Color MustardGold = Color.FromArgb(203, 170, 96);   // #CBAA60
        public static readonly Color Camel = Color.FromArgb(198, 178, 123);        // #C6B27B
        public static readonly Color LightHoney = Color.FromArgb(253, 217, 138);   // #FDD98A
        public static readonly Color Buttercream = Color.FromArgb(254, 234, 188);  // #FEEABC
        public static readonly Color Cream = Color.FromArgb(255, 243, 228);        // #FFF3E4
        public static readonly Color Eggshell = Color.FromArgb(255, 247, 238);     // #FFF7EE
        public static readonly Color PearlWhite = Color.FromArgb(255, 251, 247);   // #FFFBF7
        public static readonly Color PureWhite = Color.FromArgb(255, 255, 255);    // #FFFFFF

        // HCI Semantic Colors
        public static readonly Color ErrorCrimson = Color.FromArgb(165, 42, 42);
        public static readonly Color SuccessGreen = Color.FromArgb(46, 111, 64);
        public static readonly Color WarningAmber = Color.FromArgb(180, 83, 9);

        // Typography
        public static readonly Font TitleFont = new Font("Segoe UI", 16F, FontStyle.Bold);
        public static readonly Font SectionFont = new Font("Segoe UI", 11F, FontStyle.Bold);
        public static readonly Font BodyFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        public static readonly Font LabelFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font SmallFont = new Font("Segoe UI", 9F, FontStyle.Regular);

        public static bool Confirm(string message, string title = "Confirm Action")
        {
            bool isDanger = title.IndexOf("Archive", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            title.IndexOf("Clear", StringComparison.OrdinalIgnoreCase) >= 0;
            return UiFeedback.Confirm(message, title, "Confirm", isDanger);
        }

        public static void MakeSearchable(ComboBox combo)
        {
            combo.DropDownStyle = ComboBoxStyle.DropDown;
            combo.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            combo.AutoCompleteSource = AutoCompleteSource.ListItems;
        }

        public static TextBox AddSearchBar(Control container, Control gridControl, string labelText, Action<string> onSearchChanged)
        {
            var pnl = new Panel
            {
                BackColor = PearlWhite,
                BorderStyle = BorderStyle.FixedSingle,
                Dock = DockStyle.Top,
                Height = 44,
                Padding = new Padding(10, 8, 10, 8)
            };

            var lbl = new Label
            {
                AutoSize = true,
                Font = LabelFont,
                ForeColor = WalnutBrown,
                Location = new Point(10, 12),
                Text = labelText
            };

            var txt = new TextBox
            {
                Font = BodyFont,
                Location = new Point(140, 9),
                Width = 300
            };
            txt.TextChanged += (s, e) => onSearchChanged(txt.Text.Trim());

            pnl.Controls.Add(lbl);
            pnl.Controls.Add(txt);
            container.Controls.Add(pnl);

            int gridIdx = container.Controls.GetChildIndex(gridControl);
            container.Controls.SetChildIndex(pnl, gridIdx + 1);
            return txt;
        }

        public static void StylePrimaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = WalnutBrown;
            btn.FlatAppearance.MouseOverBackColor = MustardGold;
            btn.BackColor = LightHoney;
            btn.ForeColor = Espresso;
            btn.Font = LabelFont;
            btn.Cursor = Cursors.Hand;
        }

        public static void StyleDarkButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = CoffeeBrown;
            btn.BackColor = Espresso;
            btn.ForeColor = Cream;
            btn.Font = LabelFont;
            btn.Cursor = Cursors.Hand;
        }

        public static void StyleSecondaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Camel;
            btn.FlatAppearance.MouseOverBackColor = Buttercream;
            btn.BackColor = PearlWhite;
            btn.ForeColor = Espresso;
            btn.Font = LabelFont;
            btn.Cursor = Cursors.Hand;
        }

        public static void StyleDangerButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = ErrorCrimson;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(253, 232, 232);
            btn.BackColor = PearlWhite;
            btn.ForeColor = ErrorCrimson;
            btn.Font = LabelFont;
            btn.Cursor = Cursors.Hand;
        }

        public static void StyleDataGrid(DataGridView grid)
        {
            grid.BackgroundColor = PureWhite;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.GridColor = Color.FromArgb(228, 214, 185);
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowTemplate.Height = 34;

            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeight = 38;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Espresso;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Cream;
            grid.ColumnHeadersDefaultCellStyle.Font = LabelFont;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Espresso;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Cream;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            grid.DefaultCellStyle.BackColor = PureWhite;
            grid.DefaultCellStyle.ForeColor = Espresso;
            grid.DefaultCellStyle.Font = BodyFont;
            grid.DefaultCellStyle.SelectionBackColor = Buttercream;
            grid.DefaultCellStyle.SelectionForeColor = Espresso;
            grid.DefaultCellStyle.Padding = new Padding(8, 2, 8, 2);

            grid.AlternatingRowsDefaultCellStyle.BackColor = Eggshell;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = Espresso;

            // Friendly empty state instead of a blank white box.
            grid.Paint -= DrawEmptyState;
            grid.Paint += DrawEmptyState;
        }

        private static void DrawEmptyState(object sender, PaintEventArgs e)
        {
            var grid = (DataGridView)sender;
            // Only once data has been bound (so nothing flashes while a screen is still loading).
            if (grid.DataSource == null || grid.RowCount > 0) return;

            var area = grid.ClientRectangle;
            area.Y += grid.ColumnHeadersHeight;
            area.Height -= grid.ColumnHeadersHeight;
            if (area.Height <= 0) return;

            TextRenderer.DrawText(e.Graphics, "No records to display.", BodyFont, area, WalnutBrown,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }

        public static ToolStripRenderer CreateMenuRenderer()
        {
            return new ToolStripProfessionalRenderer(new HoneyCrumbColorTable());
        }

        private class HoneyCrumbColorTable : ProfessionalColorTable
        {
            public override Color StatusStripGradientBegin => Espresso;
            public override Color StatusStripGradientEnd => Espresso;
        }
    }
}