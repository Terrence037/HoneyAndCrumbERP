using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public enum ToastType
    {
        Success,
        Info,
        Warning,
        Error
    }

    public static class UiFeedback
    {
        // -------------------- 1. THROBBER / SPINNER OVERLAY --------------------
        public static IDisposable ShowBusy(Control host, string message = "Processing, please wait...")
        {
            if (host == null || host.IsDisposed) return new NoopDisposable();

            var overlay = new Panel
            {
                BackColor = Color.FromArgb(245, 255, 247, 238),
                Dock = DockStyle.Fill,
                Name = "_busyOverlay"
            };

            var card = new Panel
            {
                BackColor = Theme.PearlWhite,
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(340, 130)
            };

            var spinner = new SpinnerControl
            {
                Location = new Point(146, 16),
                Size = new Size(46, 46)
            };

            var lblMsg = new Label
            {
                AutoSize = false,
                Font = Theme.LabelFont,
                ForeColor = Theme.Espresso,
                Location = new Point(16, 72),
                Size = new Size(306, 24),
                Text = message,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var bar = new ProgressBar
            {
                Location = new Point(34, 102),
                Size = new Size(270, 10),
                Style = ProgressBarStyle.Marquee,
                MarqueeAnimationSpeed = 25
            };

            card.Controls.Add(spinner);
            card.Controls.Add(lblMsg);
            card.Controls.Add(bar);
            overlay.Controls.Add(card);

            void CenterCard()
            {
                if (overlay.IsDisposed || card.IsDisposed) return;
                card.Left = Math.Max(8, (overlay.Width - card.Width) / 2);
                card.Top = Math.Max(8, (overlay.Height - card.Height) / 2);
            }

            overlay.Resize += (s, e) => CenterCard();
            host.Controls.Add(overlay);
            overlay.BringToFront();
            CenterCard();
            host.UseWaitCursor = true;
            Application.DoEvents();

            return new BusyScope(host, overlay);
        }

        private class BusyScope : IDisposable
        {
            private readonly Control _host;
            private readonly Panel _overlay;
            private bool _disposed;

            public BusyScope(Control host, Panel overlay)
            {
                _host = host;
                _overlay = overlay;
            }

            public void Dispose()
            {
                if (_disposed) return;
                _disposed = true;
                try
                {
                    if (_host != null && !_host.IsDisposed)
                    {
                        _host.UseWaitCursor = false;
                        if (_overlay != null && !_overlay.IsDisposed)
                        {
                            _host.Controls.Remove(_overlay);
                            _overlay.Dispose();
                        }
                    }
                }
                catch { }
            }
        }

        private class NoopDisposable : IDisposable { public void Dispose() { } }

        // -------------------- 2. TOAST / SNACKBAR --------------------
        public static void ShowToast(Control owner, string message, ToastType type = ToastType.Success, int durationMs = 3200)
        {
            Form hostForm = owner == null ? Form.ActiveForm : owner.FindForm();
            if (hostForm == null || hostForm.IsDisposed) return;

            // Remove any previous toast on the same form
            foreach (Control c in hostForm.Controls)
            {
                if (c.Name == "_hcToast")
                {
                    hostForm.Controls.Remove(c);
                    c.Dispose();
                    break;
                }
            }

            Color accent = Theme.SuccessGreen;
            string icon = "✓";
            if (type == ToastType.Info) { accent = Theme.MustardGold; icon = "ℹ"; }
            else if (type == ToastType.Warning) { accent = Theme.WarningAmber; icon = "!"; }
            else if (type == ToastType.Error) { accent = Theme.ErrorCrimson; icon = "✕"; }

            var toast = new Panel
            {
                Name = "_hcToast",
                BackColor = Theme.Espresso,
                Size = new Size(380, 52),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };

            var strip = new Panel
            {
                BackColor = accent,
                Dock = DockStyle.Left,
                Width = 7
            };

            var lblIcon = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = accent,
                Location = new Point(14, 10),
                Size = new Size(30, 32),
                Text = icon,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblText = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Theme.Cream,
                Location = new Point(46, 6),
                Size = new Size(322, 40),
                Text = message,
                TextAlign = ContentAlignment.MiddleLeft
            };

            toast.Controls.Add(lblText);
            toast.Controls.Add(lblIcon);
            toast.Controls.Add(strip);

            toast.Left = Math.Max(12, hostForm.ClientSize.Width - toast.Width - 22);
            toast.Top = Math.Max(12, hostForm.ClientSize.Height - toast.Height - 38);

            hostForm.Controls.Add(toast);
            toast.BringToFront();

            var timer = new Timer { Interval = durationMs };
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                timer.Dispose();
                if (!hostForm.IsDisposed && !toast.IsDisposed)
                {
                    hostForm.Controls.Remove(toast);
                    toast.Dispose();
                }
            };
            timer.Start();
        }

        // -------------------- 3. BRANDED CONFIRMATION MODAL --------------------
        public static bool Confirm(string message, string title = "Confirm Action", string confirmButtonText = "Confirm", bool isDanger = false)
        {
            using (var dlg = new Form())
            {
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.BackColor = Theme.PearlWhite;
                dlg.ClientSize = new Size(440, 195);
                dlg.Text = title;

                var header = new Panel
                {
                    BackColor = Theme.Espresso,
                    Dock = DockStyle.Top,
                    Height = 46
                };

                var lblTitle = new Label
                {
                    AutoSize = false,
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                    ForeColor = isDanger ? Theme.LightHoney : Theme.Cream,
                    Padding = new Padding(14, 0, 14, 0),
                    Text = title,
                    TextAlign = ContentAlignment.MiddleLeft
                };
                header.Controls.Add(lblTitle);

                var lblMsg = new Label
                {
                    AutoSize = false,
                    Font = Theme.BodyFont,
                    ForeColor = Theme.Espresso,
                    Location = new Point(20, 62),
                    Size = new Size(400, 68),
                    Text = message
                };

                var btnCancel = new Button
                {
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(206, 140),
                    Size = new Size(100, 36),
                    Text = "Cancel"
                };
                Theme.StyleSecondaryButton(btnCancel);

                var btnOk = new Button
                {
                    DialogResult = DialogResult.Yes,
                    Location = new Point(316, 140),
                    Size = new Size(104, 36),
                    Text = confirmButtonText
                };
                if (isDanger) Theme.StyleDangerButton(btnOk);
                else Theme.StylePrimaryButton(btnOk);

                dlg.Controls.Add(btnOk);
                dlg.Controls.Add(btnCancel);
                dlg.Controls.Add(lblMsg);
                dlg.Controls.Add(header);
                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnCancel;

                return dlg.ShowDialog(Form.ActiveForm) == DialogResult.Yes;
            }
        }
    }

    // Smooth GDI+ Rotating Spinner Control
    public class SpinnerControl : Control
    {
        private readonly Timer _timer;
        private int _angle;

        public SpinnerControl()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
            this.BackColor = Color.Transparent;

            _timer = new Timer { Interval = 35 };
            _timer.Tick += (s, e) =>
            {
                _angle = (_angle + 18) % 360;
                this.Invalidate();
            };
            _timer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(5, 5, this.Width - 10, this.Height - 10);
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using (var trackPen = new Pen(Theme.Buttercream, 4.5F))
            using (var arcPen = new Pen(Theme.Espresso, 4.5F) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                e.Graphics.DrawEllipse(trackPen, rect);
                e.Graphics.DrawArc(arcPen, rect, _angle, 110);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _timer.Stop();
                _timer.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}