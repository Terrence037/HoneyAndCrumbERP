using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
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
            MakeRounded(btn);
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
            MakeRounded(btn);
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
            MakeRounded(btn);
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
            MakeRounded(btn);
        }

        public static void StyleDataGrid(DataGridView grid)
        {
            grid.BackgroundColor = PureWhite;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;   // thin row dividers only
            grid.GridColor = Color.FromArgb(238, 228, 208);
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowTemplate.Height = 38;

            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.ColumnHeadersHeight = 42;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            // Light, quiet header (dark text on a warm tint) instead of a heavy dark bar.
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(250, 243, 230);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = WalnutBrown;
            grid.ColumnHeadersDefaultCellStyle.Font = LabelFont;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(250, 243, 230);
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = WalnutBrown;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 10, 0);

            grid.DefaultCellStyle.BackColor = PureWhite;
            grid.DefaultCellStyle.ForeColor = Espresso;
            grid.DefaultCellStyle.Font = BodyFont;
            grid.DefaultCellStyle.SelectionBackColor = Buttercream;
            grid.DefaultCellStyle.SelectionForeColor = Espresso;
            grid.DefaultCellStyle.Padding = new Padding(10, 2, 10, 2);

            // No zebra striping: the row dividers carry the structure.
            grid.AlternatingRowsDefaultCellStyle.BackColor = PureWhite;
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

        // ------------------------------------------------------------------
        // Modern look: rounded, anti-aliased buttons and an icon sidebar.
        // ------------------------------------------------------------------
        private class VisualState { public bool Hover; public bool Down; }

        private static readonly ConditionalWeakTable<Button, VisualState> ButtonStates =
            new ConditionalWeakTable<Button, VisualState>();

        private static bool? _symbolFont;
        private static Font _navIconFont;

        /// <summary>True when the Segoe UI Symbol font (used for sidebar icons) is installed.</summary>
        public static bool SymbolFontAvailable
        {
            get
            {
                if (!_symbolFont.HasValue)
                {
                    bool found = false;
                    foreach (var family in FontFamily.Families)
                    {
                        if (string.Equals(family.Name, "Segoe UI Symbol", StringComparison.OrdinalIgnoreCase)) { found = true; break; }
                    }
                    _symbolFont = found;
                }
                return _symbolFont.Value;
            }
        }

        private static VisualState AttachState(Button btn, out bool isNew)
        {
            VisualState state;
            if (ButtonStates.TryGetValue(btn, out state)) { isNew = false; return state; }

            state = new VisualState();
            ButtonStates.Add(btn, state);
            isNew = true;

            btn.MouseEnter += (s, e) => { state.Hover = true; btn.Invalidate(); };
            btn.MouseLeave += (s, e) => { state.Hover = false; state.Down = false; btn.Invalidate(); };
            btn.MouseDown += (s, e) => { state.Down = true; btn.Invalidate(); };
            btn.MouseUp += (s, e) => { state.Down = false; btn.Invalidate(); };
            btn.GotFocus += (s, e) => btn.Invalidate();
            btn.LostFocus += (s, e) => btn.Invalidate();

            try   // reduces flicker while repainting; purely cosmetic, so never fail on it
            {
                typeof(Control).GetMethod("SetStyle", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                    .Invoke(btn, new object[] { ControlStyles.OptimizedDoubleBuffer, true });
            }
            catch { }
            return state;
        }

        private static void MakeRounded(Button btn)
        {
            bool isNew;
            var state = AttachState(btn, out isNew);
            if (!isNew) { btn.Invalidate(); return; }
            btn.Paint += (s, e) => PaintRoundedButton(btn, state, e.Graphics);
        }

        /// <summary>Gives a sidebar button an icon, a rounded hover/selected pill and an accent bar.</summary>
        public static void StyleNavButton(Button btn, string glyph)
        {
            if (!SymbolFontAvailable || string.IsNullOrEmpty(glyph)) return;
            bool isNew;
            var state = AttachState(btn, out isNew);
            if (!isNew) return;
            btn.Paint += (s, e) => PaintNavButton(btn, state, glyph, e.Graphics);
        }

        private static void PaintRoundedButton(Button btn, VisualState state, Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color surface = SurfaceColor(btn);
            using (var surfaceBrush = new SolidBrush(surface))
                g.FillRectangle(surfaceBrush, btn.ClientRectangle);   // hide the square flat-button background

            Color fill = btn.BackColor;
            if (!btn.Enabled) fill = Blend(fill, surface, 0.55f);
            else if (state.Down) fill = Blend(fill, Color.Black, 0.12f);
            else if (state.Hover && !btn.FlatAppearance.MouseOverBackColor.IsEmpty) fill = btn.FlatAppearance.MouseOverBackColor;

            var rect = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);
            using (var path = RoundedRect(rect, 8))
            {
                using (var brush = new SolidBrush(fill)) g.FillPath(brush, path);
                if (btn.FlatAppearance.BorderSize > 0)
                {
                    Color border = btn.Enabled ? btn.FlatAppearance.BorderColor : Blend(btn.FlatAppearance.BorderColor, surface, 0.5f);
                    using (var pen = new Pen(border, 1f)) g.DrawPath(pen, path);
                }
            }

            // Keep a visible focus cue for keyboard users (Tab navigation).
            if (btn.Focused && btn.ShowFocusCues && btn.Enabled)
            {
                var focusRect = Rectangle.Inflate(rect, -3, -3);
                using (var focusPath = RoundedRect(focusRect, 6))
                using (var focusPen = new Pen(Color.FromArgb(150, WalnutBrown), 1f) { DashStyle = DashStyle.Dot })
                    g.DrawPath(focusPen, focusPath);
            }

            Color text = btn.Enabled ? btn.ForeColor : Blend(btn.ForeColor, fill, 0.55f);
            var textRect = new Rectangle(btn.Padding.Left, btn.Padding.Top,
                Math.Max(0, btn.Width - btn.Padding.Horizontal), Math.Max(0, btn.Height - btn.Padding.Vertical));
            TextRenderer.DrawText(g, btn.Text, btn.Font, textRect, text, FlagsFor(btn.TextAlign));
        }

        private static void PaintNavButton(Button btn, VisualState state, string glyph, Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color surface = SurfaceColor(btn);
            using (var surfaceBrush = new SolidBrush(surface))
                g.FillRectangle(surfaceBrush, btn.ClientRectangle);

            // The selected item is the one the sidebar has painted CoffeeBrown.
            bool active = btn.BackColor.ToArgb() == CoffeeBrown.ToArgb();
            Color fill = active ? CoffeeBrown : (state.Hover ? Blend(surface, CoffeeBrown, 0.6f) : surface);

            var rect = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);
            using (var path = RoundedRect(rect, 8))
            using (var brush = new SolidBrush(fill))
                g.FillPath(brush, path);

            bool collapsed = btn.Width < 100;
            if (active && !collapsed)
            {
                using (var bar = new SolidBrush(LightHoney))
                    g.FillRectangle(bar, 0, 8, 3, Math.Max(0, btn.Height - 16));
            }

            if (_navIconFont == null) _navIconFont = new Font("Segoe UI Symbol", 11F, FontStyle.Regular);
            var iconRect = collapsed ? btn.ClientRectangle : new Rectangle(8, 0, 30, btn.Height);
            TextRenderer.DrawText(g, glyph, _navIconFont, iconRect, btn.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);

            if (!collapsed)
            {
                var labelRect = new Rectangle(44, 0, Math.Max(0, btn.Width - 50), btn.Height);
                TextRenderer.DrawText(g, btn.Text, btn.Font, labelRect, btn.ForeColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.HidePrefix);
            }
        }

        private static Color SurfaceColor(Control c)
        {
            for (var p = c.Parent; p != null; p = p.Parent)
                if (p.BackColor.A == 255) return p.BackColor;
            return SystemColors.Control;
        }

        private static Color Blend(Color a, Color b, float t)
        {
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            int d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            if (d <= 0) { path.AddRectangle(r); return path; }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static TextFormatFlags FlagsFor(ContentAlignment a)
        {
            var f = TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.HidePrefix;
            switch (a)
            {
                case ContentAlignment.TopLeft: return f | TextFormatFlags.Left | TextFormatFlags.Top;
                case ContentAlignment.TopCenter: return f | TextFormatFlags.HorizontalCenter | TextFormatFlags.Top;
                case ContentAlignment.TopRight: return f | TextFormatFlags.Right | TextFormatFlags.Top;
                case ContentAlignment.MiddleLeft: return f | TextFormatFlags.Left | TextFormatFlags.VerticalCenter;
                case ContentAlignment.MiddleRight: return f | TextFormatFlags.Right | TextFormatFlags.VerticalCenter;
                case ContentAlignment.BottomLeft: return f | TextFormatFlags.Left | TextFormatFlags.Bottom;
                case ContentAlignment.BottomCenter: return f | TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom;
                case ContentAlignment.BottomRight: return f | TextFormatFlags.Right | TextFormatFlags.Bottom;
                default: return f | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter;
            }
        }

        private static Font _cardIconFont;

        private static void SetDoubleBuffered(Control c)
        {
            try
            {
                typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                    .SetValue(c, true, null);
            }
            catch { }
        }

        /// <summary>
        /// Turns a panel into a rounded white "card" with a soft border and, when the icon font is
        /// available, a tinted icon badge in the top-right corner.
        /// </summary>
        public static void StyleCard(Panel card, string glyph, Color accent)
        {
            card.BorderStyle = BorderStyle.None;
            card.BackColor = PureWhite;
            SetDoubleBuffered(card);
            card.Paint += (s, e) => PaintCard(card, glyph, accent, e.Graphics);
            card.Resize += (s, e) => card.Invalidate();
        }

        private static void PaintCard(Panel card, string glyph, Color accent, Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(SurfaceColor(card));

            var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
            using (var path = RoundedRect(rect, 14))
            {
                using (var fill = new SolidBrush(PureWhite)) g.FillPath(fill, path);
                using (var pen = new Pen(Color.FromArgb(236, 225, 203), 1f)) g.DrawPath(pen, path);
            }

            if (!SymbolFontAvailable || string.IsNullOrEmpty(glyph)) return;

            var badge = new Rectangle(card.Width - 66, 20, 44, 44);
            using (var badgePath = RoundedRect(badge, 12))
            using (var badgeBrush = new SolidBrush(Blend(accent, PureWhite, 0.65f)))
                g.FillPath(badgeBrush, badgePath);

            if (_cardIconFont == null) _cardIconFont = new Font("Segoe UI Symbol", 16F, FontStyle.Regular);
            TextRenderer.DrawText(g, glyph, _cardIconFont, badge, WalnutBrown,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }

        /// <summary>
        /// Wraps a TextBox in a rounded, bordered field whose border turns gold when it has focus.
        /// The TextBox keeps its name, so existing code keeps working.
        /// </summary>
        public static Panel StyleTextField(TextBox tb, int height = 42)
        {
            var parent = tb.Parent;
            if (parent == null) return null;

            int index = parent.Controls.GetChildIndex(tb);
            int tabIndex = tb.TabIndex;

            var host = new Panel
            {
                Bounds = new Rectangle(tb.Left, tb.Top, tb.Width, height),
                BackColor = SurfaceColor(tb),
                Anchor = tb.Anchor,
                TabStop = false
            };
            SetDoubleBuffered(host);

            tb.BorderStyle = BorderStyle.None;
            tb.BackColor = PureWhite;
            int textHeight = tb.PreferredHeight;

            parent.Controls.Remove(tb);
            host.Controls.Add(tb);
            tb.SetBounds(12, Math.Max(0, (height - textHeight) / 2), host.Width - 24, textHeight);
            tb.TabIndex = 0;

            parent.Controls.Add(host);
            parent.Controls.SetChildIndex(host, index);
            host.TabIndex = tabIndex;

            host.Click += (s, e) => tb.Focus();
            tb.Enter += (s, e) => host.Invalidate();
            tb.Leave += (s, e) => host.Invalidate();
            host.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                bool focused = tb.Focused;
                var rect = new Rectangle(0, 0, host.Width - 1, host.Height - 1);
                if (focused) rect.Inflate(-1, -1);
                using (var path = RoundedRect(rect, 8))
                {
                    using (var fill = new SolidBrush(PureWhite)) g.FillPath(fill, path);
                    using (var pen = new Pen(focused ? MustardGold : Color.FromArgb(222, 208, 178), focused ? 2f : 1f))
                        g.DrawPath(pen, path);
                }
            };
            return host;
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