using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HoneyAndCrumb.Client
{
    public class frmOwnerSubscription : Form
    {
        private readonly Action _onSubscriptionUpdated;
        private List<AddOnCatalogItem> _catalog = new List<AddOnCatalogItem>();

        private RadioButton _rbMicro;
        private RadioButton _rbSmall;
        private RadioButton _rbMedium;
        private Panel _pnlAddOns;
        private readonly Dictionary<string, CheckBox> _addOnChecks = new Dictionary<string, CheckBox>(StringComparer.OrdinalIgnoreCase);

        private Label _lblBasePrice;
        private Label _lblAddOnPrice;
        private Label _lblVatNote;
        private Label _lblTotal;
        private ComboBox _cboMethod;
        private TextBox _txtRef;
        private Button _btnPay;
        private DataGridView _gridHistory;

        private static readonly Dictionary<string, decimal> PlanPrices = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
        {
            { "Micro", 999m },
            { "Small", 2499m },
            { "Medium", 4499m }
        };

        public frmOwnerSubscription(Action onSubscriptionUpdated = null)
        {
            _onSubscriptionUpdated = onSubscriptionUpdated;
            InitializeUi();
            this.Load += async (s, e) => await LoadStoreAsync();
        }

        private void InitializeUi()
        {
            this.BackColor = Theme.Cream;
            this.Padding = new Padding(16);
            this.Text = "My Subscription & Module Store";

            var lblHeader = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Top,
                Font = Theme.TitleFont,
                ForeColor = Theme.Espresso,
                Height = 40,
                Text = "My Subscription & Add-On Modules"
            };

            var pnlTopSplit = new Panel { Dock = DockStyle.Top, Height = 345 };

            // LEFT: Plan cards + Add-on checkboxes
            var pnlLeft = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 12, 0) };

            var grpPlans = new GroupBox
            {
                BackColor = Theme.PearlWhite,
                Dock = DockStyle.Top,
                Font = Theme.SectionFont,
                ForeColor = Theme.Espresso,
                Height = 128,
                Text = "1. Choose Base Subscription Plan"
            };

            _rbMicro = new RadioButton
            {
                Font = Theme.LabelFont,
                Location = new Point(16, 28),
                Size = new Size(185, 86),
                Text = "MICRO — ₱999 / mo\nSales, Payments, Orders,\nReports, Menu, Customers,\nIngredients"
            };
            _rbSmall = new RadioButton
            {
                Font = Theme.LabelFont,
                Location = new Point(210, 28),
                Size = new Size(195, 86),
                Text = "SMALL — ₱2,499 / mo\nMicro + Dashboard, BI,\nSupply Chain, Payroll,\nFinancial Statements"
            };
            _rbMedium = new RadioButton
            {
                Font = Theme.LabelFont,
                Location = new Point(414, 28),
                Size = new Size(185, 86),
                Text = "MEDIUM — ₱4,499 / mo\nSmall + HR (Employees)\n& Multi-Branching\n(All 14 Modules)"
            };
            _rbMicro.CheckedChanged += (s, e) => RefreshPlanState();
            _rbSmall.CheckedChanged += (s, e) => RefreshPlanState();
            _rbMedium.CheckedChanged += (s, e) => RefreshPlanState();
            grpPlans.Controls.AddRange(new Control[] { _rbMicro, _rbSmall, _rbMedium });

            var grpAddOns = new GroupBox
            {
                BackColor = Theme.PearlWhite,
                Dock = DockStyle.Fill,
                Font = Theme.SectionFont,
                ForeColor = Theme.Espresso,
                Text = "2. Optional Add-On Modules (customize Micro or Small)"
            };
            _pnlAddOns = new FlowLayoutPanel
            {
                AutoScroll = true,
                Dock = DockStyle.Fill,
                Padding = new Padding(10)
            };
            grpAddOns.Controls.Add(_pnlAddOns);

            pnlLeft.Controls.Add(grpAddOns);
            pnlLeft.Controls.Add(grpPlans);

            // RIGHT: Checkout & Payment Methods Card
            var pnlCheckout = new Panel
            {
                BackColor = Theme.PearlWhite,
                BorderStyle = BorderStyle.FixedSingle,
                Dock = DockStyle.Right,
                Width = 340
            };

            var pnlCardHdr = new Panel { BackColor = Theme.Espresso, Dock = DockStyle.Top, Height = 42 };
            var lblCardTitle = new Label
            {
                Dock = DockStyle.Fill,
                Font = Theme.SectionFont,
                ForeColor = Theme.LightHoney,
                Padding = new Padding(12, 0, 12, 0),
                Text = "Subscription Checkout",
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlCardHdr.Controls.Add(lblCardTitle);

            _lblBasePrice = new Label { AutoSize = false, Font = Theme.BodyFont, ForeColor = Theme.Espresso, Location = new Point(16, 54), Size = new Size(306, 22), Text = "Base Plan: ₱0.00" };
            _lblAddOnPrice = new Label { AutoSize = false, Font = Theme.BodyFont, ForeColor = Theme.Espresso, Location = new Point(16, 78), Size = new Size(306, 22), Text = "Add-On Modules: ₱0.00" };
            _lblVatNote = new Label { AutoSize = false, Font = Theme.SmallFont, ForeColor = Theme.WalnutBrown, Location = new Point(16, 102), Size = new Size(306, 20), Text = "Includes 12% PH VAT" };
            _lblTotal = new Label { AutoSize = false, Font = new Font("Segoe UI", 18F, FontStyle.Bold), ForeColor = Theme.Espresso, Location = new Point(16, 124), Size = new Size(306, 36), Text = "Total: ₱0.00" };

            var lblMethod = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(16, 170), Text = "Payment Method" };
            _cboMethod = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = Theme.BodyFont, Location = new Point(16, 190), Size = new Size(304, 25) };
            _cboMethod.Items.AddRange(new object[]
            {
                "GCash",
                "Maya",
                "Credit / Debit Card",
                "Bank Transfer (InstaPay / PESONet)",
                "Over-the-Counter Cash"
            });
            _cboMethod.SelectedIndex = 0;

            var lblRef = new Label { AutoSize = true, Font = Theme.LabelFont, ForeColor = Theme.WalnutBrown, Location = new Point(16, 224), Text = "Reference / Account # (optional for Cash)" };
            _txtRef = new TextBox { Font = Theme.BodyFont, Location = new Point(16, 244), Size = new Size(304, 25) };

            _btnPay = new Button { Location = new Point(16, 282), Size = new Size(304, 44), Text = "Confirm & Pay Subscription" };
            Theme.StylePrimaryButton(_btnPay);
            _btnPay.Click += async (s, e) => await PurchaseAsync();

            pnlCheckout.Controls.AddRange(new Control[] { pnlCardHdr, _lblBasePrice, _lblAddOnPrice, _lblVatNote, _lblTotal, lblMethod, _cboMethod, lblRef, _txtRef, _btnPay });

            pnlTopSplit.Controls.Add(pnlLeft);
            pnlTopSplit.Controls.Add(pnlCheckout);

            // BOTTOM: Subscription Payment History
            var grpHistory = new GroupBox
            {
                BackColor = Theme.PearlWhite,
                Dock = DockStyle.Fill,
                Font = Theme.SectionFont,
                ForeColor = Theme.Espresso,
                Text = "Subscription & Add-On Payment History"
            };
            _gridHistory = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true };
            Theme.StyleDataGrid(_gridHistory);
            grpHistory.Controls.Add(_gridHistory);

            this.Controls.Add(grpHistory);
            this.Controls.Add(pnlTopSplit);
            this.Controls.Add(lblHeader);
        }

        private async Task LoadStoreAsync()
        {
            try
            {
                using (UiFeedback.ShowBusy(this, "Loading subscription plans & add-ons..."))
                {
                    var store = await ApiClient.GetAsync<StoreDto>(
                        string.Format("companies/{0}/subscription-store", Session.CompanyId));
                    if (this.IsDisposed) return;

                    _catalog = store.addOnCatalog ?? new List<AddOnCatalogItem>();
                    _pnlAddOns.Controls.Clear();
                    _addOnChecks.Clear();

                    var activeSet = new HashSet<string>(store.activeAddOns ?? new List<string>(), StringComparer.OrdinalIgnoreCase);

                    foreach (var item in _catalog)
                    {
                        var chk = new CheckBox
                        {
                            AutoSize = false,
                            Font = Theme.LabelFont,
                            ForeColor = Theme.Espresso,
                            Size = new Size(270, 30),
                            Text = string.Format("{0} (+₱{1:N0}/mo)", item.moduleName, item.monthlyPrice),
                            Tag = item,
                            Checked = activeSet.Contains(item.moduleName)
                        };
                        chk.CheckedChanged += (s, e) => RecalcSummary();
                        _addOnChecks[item.moduleName] = chk;
                        _pnlAddOns.Controls.Add(chk);
                    }

                    if (string.Equals(store.currentPlan, "Medium", StringComparison.OrdinalIgnoreCase)) _rbMedium.Checked = true;
                    else if (string.Equals(store.currentPlan, "Small", StringComparison.OrdinalIgnoreCase)) _rbSmall.Checked = true;
                    else _rbMicro.Checked = true;

                    RefreshPlanState();
                    BindHistory(store.paymentHistory ?? new List<PaymentHistoryDto>());
                }
            }
            catch (Exception ex)
            {
                if (!this.IsDisposed)
                    UiFeedback.ShowToast(this, "Failed to load subscription store: " + ex.Message, ToastType.Error);
            }
        }

        private string SelectedPlan => _rbMedium.Checked ? "Medium" : (_rbSmall.Checked ? "Small" : "Micro");

        private void RefreshPlanState()
        {
            string plan = SelectedPlan;
            foreach (var kv in _addOnChecks)
            {
                bool includedInBase = Session.BasePlanIncludes(plan, kv.Key);
                kv.Value.Enabled = !includedInBase;
                if (includedInBase) kv.Value.Checked = false;
            }
            RecalcSummary();
        }

        private void RecalcSummary()
        {
            string plan = SelectedPlan;
            decimal baseCost = PlanPrices[plan];
            decimal addOnCost = 0m;

            foreach (var kv in _addOnChecks)
            {
                if (kv.Value.Enabled && kv.Value.Checked && kv.Value.Tag is AddOnCatalogItem item)
                {
                    addOnCost += item.monthlyPrice;
                }
            }

            decimal total = baseCost + addOnCost;
            decimal vatable = Math.Round(total / 1.12m, 2, MidpointRounding.AwayFromZero);
            decimal vat = total - vatable;

            _lblBasePrice.Text = string.Format("Base Plan ({0}): ₱{1:N2}", plan, baseCost);
            _lblAddOnPrice.Text = string.Format("Add-On Modules: ₱{0:N2}", addOnCost);
            _lblVatNote.Text = string.Format("VATable: ₱{0:N2}  •  12% PH VAT: ₱{1:N2}", vatable, vat);
            _lblTotal.Text = string.Format("Total: ₱{0:N2}", total);
        }

        private void BindHistory(List<PaymentHistoryDto> list)
        {
            foreach (var h in list) h.paidAt = h.paidAt.ToLocalTime();
            _gridHistory.DataSource = list;
            if (_gridHistory.Columns["subscriptionPaymentId"] != null) _gridHistory.Columns["subscriptionPaymentId"].HeaderText = "Ref ID";
            if (_gridHistory.Columns["companyId"] != null) _gridHistory.Columns["companyId"].Visible = false;
            if (_gridHistory.Columns["company"] != null) _gridHistory.Columns["company"].Visible = false;
            if (_gridHistory.Columns["planName"] != null) _gridHistory.Columns["planName"].HeaderText = "Plan";
            if (_gridHistory.Columns["addOnModules"] != null) _gridHistory.Columns["addOnModules"].HeaderText = "Add-Ons";
            if (_gridHistory.Columns["basePlanPrice"] != null) { _gridHistory.Columns["basePlanPrice"].HeaderText = "Base"; _gridHistory.Columns["basePlanPrice"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (_gridHistory.Columns["addOnsPrice"] != null) { _gridHistory.Columns["addOnsPrice"].HeaderText = "Add-Ons Cost"; _gridHistory.Columns["addOnsPrice"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (_gridHistory.Columns["totalAmount"] != null) { _gridHistory.Columns["totalAmount"].HeaderText = "Total Paid"; _gridHistory.Columns["totalAmount"].DefaultCellStyle.Format = "₱#,##0.00"; }
            if (_gridHistory.Columns["paymentMethod"] != null) _gridHistory.Columns["paymentMethod"].HeaderText = "Method";
            if (_gridHistory.Columns["referenceNumber"] != null) _gridHistory.Columns["referenceNumber"].HeaderText = "Reference #";
            if (_gridHistory.Columns["paidAt"] != null) { _gridHistory.Columns["paidAt"].HeaderText = "Paid Date"; _gridHistory.Columns["paidAt"].DefaultCellStyle.Format = "MMM dd, yyyy hh:mm tt"; }
        }

        private async Task PurchaseAsync()
        {
            string plan = SelectedPlan;
            var chosenAddOns = _addOnChecks
                .Where(kv => kv.Value.Enabled && kv.Value.Checked)
                .Select(kv => kv.Key)
                .ToList();

            string method = _cboMethod.SelectedItem.ToString();
            if (!method.Contains("Cash") && string.IsNullOrWhiteSpace(_txtRef.Text))
            {
                MessageBox.Show("Please enter a Reference / Transaction # for " + method + ".", "Reference Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtRef.Focus();
                return;
            }

            if (!Theme.Confirm(string.Format("Confirm {0} subscription ({1} add-on(s)) via {2}?\n{3}",
                plan, chosenAddOns.Count, method, _lblTotal.Text), "Confirm Subscription Payment"))
                return;

            _btnPay.Enabled = false;
            try
            {
                PurchaseResponseDto res;
                using (UiFeedback.ShowBusy(this, "Processing subscription payment..."))
                {
                    res = await ApiClient.PostAsync<object, PurchaseResponseDto>(
                        string.Format("companies/{0}/subscription-store/purchase", Session.CompanyId),
                        new
                        {
                            planName = plan,
                            addOnModules = chosenAddOns,
                            paymentMethod = method,
                            referenceNumber = _txtRef.Text.Trim()
                        });

                    Session.SubscriptionPlan = res.subscriptionPlan;
                    Session.SetAddOnModules(res.addOnModules);
                    _txtRef.Clear();
                    await LoadStoreAsync();
                }

                if (this.IsDisposed) return;
                _onSubscriptionUpdated?.Invoke();
                UiFeedback.ShowToast(this, string.Format("Subscription updated! Paid ₱{0:N2} via {1}.", res.totalAmount, method), ToastType.Success);
            }
            catch (Exception ex)
            {
                if (!this.IsDisposed)
                    UiFeedback.ShowToast(this, "Payment failed: " + ex.Message, ToastType.Error);
            }
            finally
            {
                if (!this.IsDisposed) _btnPay.Enabled = true;
            }
        }

        private class StoreDto
        {
            public string currentPlan { get; set; }
            public List<string> activeAddOns { get; set; }
            public List<AddOnCatalogItem> addOnCatalog { get; set; }
            public List<PaymentHistoryDto> paymentHistory { get; set; }
        }
        private class AddOnCatalogItem { public string moduleName { get; set; } public decimal monthlyPrice { get; set; } }
        private class PurchaseResponseDto { public string subscriptionPlan { get; set; } public List<string> addOnModules { get; set; } public decimal totalAmount { get; set; } }
        private class PaymentHistoryDto
        {
            public int subscriptionPaymentId { get; set; }
            public int companyId { get; set; }
            public string planName { get; set; }
            public string addOnModules { get; set; }
            public decimal basePlanPrice { get; set; }
            public decimal addOnsPrice { get; set; }
            public decimal totalAmount { get; set; }
            public string paymentMethod { get; set; }
            public string referenceNumber { get; set; }
            public DateTime paidAt { get; set; }
        }
    }
}