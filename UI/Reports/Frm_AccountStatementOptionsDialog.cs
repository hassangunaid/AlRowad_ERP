using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data.Reports;
using AlRowad_ERP.HelpForms;
using AlRowad_ERP.Models;
using AlRowad_ERP.Models.Reports;
using AlRowad_ERP.Services.Reports;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.UI.Reports
{
    public partial class Frm_AccountStatementOptionsDialog : BaseForm
    {
        private readonly ReportAccountRepository _reportRepo;
        private readonly AccountStatementOptionsDto _initialOptions;
        private DateTime _defaultPeriodStartDate = new DateTime(DateTime.Now.Year, 1, 1);
        private bool _isBusy = false;
        private bool _isUpdatingDates = false;

        public AccountStatementOptionsDto ResultOptions { get; private set; }

        private bool IsInDesignMode =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode;

        public Frm_AccountStatementOptionsDialog()
        {
            InitializeComponent();
            _reportRepo = new ReportAccountRepository();
            _initialOptions = new AccountStatementOptionsDto();
            ResultOptions = _initialOptions;

            if (!IsInDesignMode)
            {
                WireEvents();
            }
        }

        /// <summary>
        /// تراسل مباشر من أي زر في شاشات النظام لتحديد نطاق حساب معيّن دون التقيد بالمُنشئ
        /// </summary>
        public void SetAccountScope(string accountId, bool isParentAccount = false)
        {
            string cleanId = accountId?.Trim() ?? string.Empty;
            if (isParentAccount)
            {
                _initialOptions.ParentAccountFrom = cleanId;
                _initialOptions.ParentAccountTo = cleanId;
                _initialOptions.AnalyticAccountFrom = string.Empty;
                _initialOptions.AnalyticAccountTo = string.Empty;
                _initialOptions.IncludeSubAccounts = true;
            }
            else
            {
                _initialOptions.ParentAccountFrom = string.Empty;
                _initialOptions.ParentAccountTo = string.Empty;
                _initialOptions.AnalyticAccountFrom = cleanId;
                _initialOptions.AnalyticAccountTo = cleanId;
            }

            if (this.IsHandleCreated)
            {
                ApplyOptionsToControls(_initialOptions);
                UpdateDependentControlsState();
                _ = PreviewAccountHintAsync(cleanId);
            }
        }

        #region ربط الأحداث وتهيئة البيانات

        private void WireEvents()
        {
            btnConfirm.Click -= btnConfirm_Click;
            btnConfirm.Click += btnConfirm_Click;

            btnReset.Click -= btnReset_Click;
            btnReset.Click += btnReset_Click;

            btnCancel.Click -= btnCancel_Click;
            btnCancel.Click += btnCancel_Click;

            btnClearAdvancedFilters.Click -= btnClearAdvancedFilters_Click;
            btnClearAdvancedFilters.Click += btnClearAdvancedFilters_Click;

            rbPeriodRange.CheckedChanged -= DatePreset_CheckedChanged;
            rbPeriodRange.CheckedChanged += DatePreset_CheckedChanged;

            rbMonthly.CheckedChanged -= DatePreset_CheckedChanged;
            rbMonthly.CheckedChanged += DatePreset_CheckedChanged;

            rbWeekly.CheckedChanged -= DatePreset_CheckedChanged;
            rbWeekly.CheckedChanged += DatePreset_CheckedChanged;

            chkDaily.CheckedChanged -= chkDaily_CheckedChanged;
            chkDaily.CheckedChanged += chkDaily_CheckedChanged;

            dtpFrom.Leave -= dtpFrom_Leave;
            dtpFrom.Leave += dtpFrom_Leave;

            btnPrevDay.Click -= btnPrevDay_Click;
            btnPrevDay.Click += btnPrevDay_Click;

            btnNextDay.Click -= btnNextDay_Click;
            btnNextDay.Click += btnNextDay_Click;

            btnToday.Click -= btnToday_Click;
            btnToday.Click += btnToday_Click;

            btnPickParentFrom.Click -= btnPickParentFrom_Click;
            btnPickParentFrom.Click += btnPickParentFrom_Click;

            btnPickParentTo.Click -= btnPickParentTo_Click;
            btnPickParentTo.Click += btnPickParentTo_Click;

            btnPickAnalyticFrom.Click -= btnPickAnalyticFrom_Click;
            btnPickAnalyticFrom.Click += btnPickAnalyticFrom_Click;

            btnPickAnalyticTo.Click -= btnPickAnalyticTo_Click;
            btnPickAnalyticTo.Click += btnPickAnalyticTo_Click;

            txtParentFrom.DoubleClick -= btnPickParentFrom_Click;
            txtParentFrom.DoubleClick += btnPickParentFrom_Click;

            txtParentTo.DoubleClick -= btnPickParentTo_Click;
            txtParentTo.DoubleClick += btnPickParentTo_Click;

            txtAnalyticFrom.DoubleClick -= btnPickAnalyticFrom_Click;
            txtAnalyticFrom.DoubleClick += btnPickAnalyticFrom_Click;

            txtAnalyticTo.DoubleClick -= btnPickAnalyticTo_Click;
            txtAnalyticTo.DoubleClick += btnPickAnalyticTo_Click;

            txtParentFrom.Leave -= AccountTextBox_Leave;
            txtParentFrom.Leave += AccountTextBox_Leave;

            txtAnalyticFrom.Leave -= AccountTextBox_Leave;
            txtAnalyticFrom.Leave += AccountTextBox_Leave;

            cmbViewMode.SelectedIndexChanged -= cmbViewMode_SelectedIndexChanged;
            cmbViewMode.SelectedIndexChanged += cmbViewMode_SelectedIndexChanged;

            cmbDocType.SelectedIndexChanged -= AdvancedFilter_Changed;
            cmbDocType.SelectedIndexChanged += AdvancedFilter_Changed;

            txtSearch.TextChanged -= AdvancedFilter_Changed;
            txtSearch.TextChanged += AdvancedFilter_Changed;

            numAmountFrom.ValueChanged -= AdvancedFilter_Changed;
            numAmountFrom.ValueChanged += AdvancedFilter_Changed;

            numAmountTo.ValueChanged -= AdvancedFilter_Changed;
            numAmountTo.ValueChanged += AdvancedFilter_Changed;

            chkShowAudit.CheckedChanged -= AdvancedFilter_Changed;
            chkShowAudit.CheckedChanged += AdvancedFilter_Changed;

            cmbDecimalPlaces.SelectedIndexChanged -= AdvancedFilter_Changed;
            cmbDecimalPlaces.SelectedIndexChanged += AdvancedFilter_Changed;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (IsInDesignMode) return;

            _isBusy = true;
            this.UseWaitCursor = true;
            try
            {
                BindStaticDropdowns();
                await LoadLookupsAsync();
                ApplyOptionsToControls(_initialOptions);
                UpdateDependentControlsState();
                UpdateAdvancedTabBadge();

                string prefilledAcc = !string.IsNullOrWhiteSpace(_initialOptions.AnalyticAccountFrom)
                    ? _initialOptions.AnalyticAccountFrom
                    : _initialOptions.ParentAccountFrom;
                if (!string.IsNullOrWhiteSpace(prefilledAcc))
                {
                    await PreviewAccountHintAsync(prefilledAcc);
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_AccountStatementOptionsDialog.OnLoad");
                MessageBox.Show($"تعذّر تهيئة شاشة خيارات كشف الحساب: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.UseWaitCursor = false;
                _isBusy = false;
            }
        }

        private void BindStaticDropdowns()
        {
            cmbViewMode.DataSource = new List<KeyValuePair<StatementViewMode, string>>
            {
                new KeyValuePair<StatementViewMode, string>(StatementViewMode.Detailed, "تفصيلي"),
                new KeyValuePair<StatementViewMode, string>(StatementViewMode.Summary, "تجميعي"),
                new KeyValuePair<StatementViewMode, string>(StatementViewMode.Analytical, "تحليلي (الحساب الأب مع الابن)")
            };
            cmbViewMode.DisplayMember = "Value";
            cmbViewMode.ValueMember = "Key";

            cmbPostingMode.DataSource = new List<KeyValuePair<StatementPostingMode, string>>
            {
                new KeyValuePair<StatementPostingMode, string>(StatementPostingMode.BeforePosting, "قبل الترحيل"),
                new KeyValuePair<StatementPostingMode, string>(StatementPostingMode.AfterPosting, "بعد الترحيل"),
                new KeyValuePair<StatementPostingMode, string>(StatementPostingMode.BeforePostingWithEvaluatedShipments, "قبل الترحيل - احتواء الحمولات المقيّمة فعلياً"),
                new KeyValuePair<StatementPostingMode, string>(StatementPostingMode.AfterPostingWithEvaluatedShipments, "بعد الترحيل - احتواء الحمولات المقيّمة فعلياً"),
                new KeyValuePair<StatementPostingMode, string>(StatementPostingMode.BeforePostingWithShipments, "قبل الترحيل - احتواء الحمولات"),
                new KeyValuePair<StatementPostingMode, string>(StatementPostingMode.AfterPostingWithShipments, "بعد الترحيل - احتواء الحمولات")
            };
            cmbPostingMode.DisplayMember = "Value";
            cmbPostingMode.ValueMember = "Key";

            cmbDocType.DataSource = new List<KeyValuePair<StatementDocumentType, string>>
            {
                new KeyValuePair<StatementDocumentType, string>(StatementDocumentType.All, "الكل"),
                new KeyValuePair<StatementDocumentType, string>(StatementDocumentType.ReceiptVoucher, "سندات قبض"),
                new KeyValuePair<StatementDocumentType, string>(StatementDocumentType.PaymentVoucher, "سندات صرف"),
                new KeyValuePair<StatementDocumentType, string>(StatementDocumentType.JournalEntry, "قيود يومية"),
                new KeyValuePair<StatementDocumentType, string>(StatementDocumentType.FarmerInvoice, "فواتير مزارع"),
                new KeyValuePair<StatementDocumentType, string>(StatementDocumentType.AuctionBuyerInvoice, "فواتير مشتري مزاد")
            };
            cmbDocType.DisplayMember = "Value";
            cmbDocType.ValueMember = "Key";

            cmbDecimalPlaces.DataSource = new List<KeyValuePair<int, string>>
            {
                new KeyValuePair<int, string>(-1, $"حسب إعدادات النظام ({SystemSettingsHelper.AccountingDecimals} خانات)"),
                new KeyValuePair<int, string>(0, "0 (بدون كسور)"),
                new KeyValuePair<int, string>(1, "1 خانة عشرية"),
                new KeyValuePair<int, string>(2, "2 خانتان عشريتان"),
                new KeyValuePair<int, string>(3, "3 خانات عشرية"),
                new KeyValuePair<int, string>(4, "4 خانات عشرية"),
                new KeyValuePair<int, string>(5, "5 خانات عشرية"),
                new KeyValuePair<int, string>(6, "6 خانات عشرية")
            };
            cmbDecimalPlaces.DisplayMember = "Value";
            cmbDecimalPlaces.ValueMember = "Key";
            cmbDecimalPlaces.SelectedValue = -1;
        }

        private async Task LoadLookupsAsync()
        {
            _defaultPeriodStartDate = await _reportRepo.GetCurrentPeriodStartDateAsync();

            List<CurrencyLookupDto> currencies = await _reportRepo.GetCurrencyLookupsAsync();
            cmbCurrency.DataSource = currencies;
            cmbCurrency.DisplayMember = nameof(CurrencyLookupDto.Currency_Name);
            cmbCurrency.ValueMember = nameof(CurrencyLookupDto.Currency_ID);
            cmbCurrency.SelectedValue = 0;
        }

        #endregion

        #region إدارة التاريخ (فتري / شهري / أسبوعي / يومي للصندوق)

        private void DatePreset_CheckedChanged(object sender, EventArgs e)
        {
            if (_isUpdatingDates || chkDaily.Checked) return;
            if (sender is RadioButton rb && !rb.Checked) return;

            ApplySelectedDatePreset();
        }

        private void ApplySelectedDatePreset()
        {
            DateTime today = DateTime.Today;
            DateTime fromDate;

            if (rbMonthly.Checked)
                fromDate = new DateTime(today.Year, today.Month, 1);
            else if (rbWeekly.Checked)
                fromDate = today.AddDays(-6);
            else
                fromDate = _defaultPeriodStartDate;

            _isUpdatingDates = true;
            try
            {
                dtpFrom.DateValue = fromDate;
                dtpTo.DateValue = today;
            }
            finally
            {
                _isUpdatingDates = false;
            }
        }

        private void chkDaily_CheckedChanged(object sender, EventArgs e)
        {
            if (_isUpdatingDates) return;

            UpdateDailyModeUi();

            if (chkDaily.Checked)
            {
                DateTime targetDay = dtpTo.DateValue == DateTime.MinValue ? DateTime.Today : dtpTo.DateValue.Date;
                SetSingleDay(targetDay);
            }
            else
            {
                ApplySelectedDatePreset();
            }
        }

        private void UpdateDailyModeUi()
        {
            bool isDaily = chkDaily.Checked;

            rbPeriodRange.Enabled = !isDaily;
            rbMonthly.Enabled = !isDaily;
            rbWeekly.Enabled = !isDaily;

            dtpTo.Enabled = !isDaily;
            dtpTo.ReadOnly = isDaily;
            dtpTo.BackColor = isDaily ? SystemColors.Control : Color.White;

            btnPrevDay.Enabled = isDaily;
            btnNextDay.Enabled = isDaily;
            btnToday.Enabled = isDaily;

            lblFromDate.Text = isDaily ? "تاريخ اليوم:" : "من تاريخ:";
        }

        private void SetSingleDay(DateTime day)
        {
            _isUpdatingDates = true;
            try
            {
                dtpFrom.DateValue = day.Date;
                dtpTo.DateValue = day.Date;
            }
            finally
            {
                _isUpdatingDates = false;
            }
        }

        private void dtpFrom_Leave(object sender, EventArgs e)
        {
            if (_isUpdatingDates || !chkDaily.Checked) return;
            SetSingleDay(dtpFrom.DateValue.Date);
        }

        private void btnPrevDay_Click(object sender, EventArgs e)
        {
            if (!chkDaily.Checked) return;
            SetSingleDay(dtpFrom.DateValue.Date.AddDays(-1));
        }

        private void btnNextDay_Click(object sender, EventArgs e)
        {
            if (!chkDaily.Checked) return;
            SetSingleDay(dtpFrom.DateValue.Date.AddDays(1));
        }

        private void btnToday_Click(object sender, EventArgs e)
        {
            if (!chkDaily.Checked) return;
            SetSingleDay(DateTime.Today);
        }

        #endregion

        #region مزامنة DTO مع الواجهة ومؤشر التبويب الثاني

        private void ApplyOptionsToControls(AccountStatementOptionsDto opt)
        {
            _isUpdatingDates = true;
            try
            {
                DateTime from = opt.FromDate == DateTime.MinValue ? _defaultPeriodStartDate : opt.FromDate.Date;
                DateTime to = opt.ToDate == DateTime.MinValue ? DateTime.Today : opt.ToDate.Date;

                rbPeriodRange.Checked = true;
                chkDaily.Checked = (opt.FromDate != DateTime.MinValue && opt.ToDate != DateTime.MinValue && from == to);

                dtpFrom.DateValue = from;
                dtpTo.DateValue = to;
            }
            finally
            {
                _isUpdatingDates = false;
            }

            UpdateDailyModeUi();

            cmbCurrency.SelectedValue = opt.CurrencyId.HasValue && opt.CurrencyId.Value > 0 ? opt.CurrencyId.Value : 0;
            chkForeignAsLocal.Checked = opt.CurrencyMode == StatementCurrencyMode.LocalEquivalent;

            txtParentFrom.Text = opt.ParentAccountFrom ?? string.Empty;
            txtParentTo.Text = opt.ParentAccountTo ?? string.Empty;
            txtAnalyticFrom.Text = opt.AnalyticAccountFrom ?? string.Empty;
            txtAnalyticTo.Text = opt.AnalyticAccountTo ?? string.Empty;

            chkIncludeSubAccounts.Checked = opt.IncludeSubAccounts;
            chkHideZeroBalance.Checked = opt.HideZeroBalanceAccounts;
            chkShowOpening.Checked = opt.ShowOpeningBalanceRow;

            cmbViewMode.SelectedValue = opt.ViewMode;
            cmbPostingMode.SelectedValue = opt.PostingMode;
            chkRunningBalance.Checked = opt.ShowRunningBalance;
            chkShowDocDetails.Checked = opt.ShowDocumentDetailsBelowRow;

            cmbDocType.SelectedValue = opt.DocumentType;
            txtSearch.Text = opt.SearchText ?? string.Empty;
            numAmountFrom.Value = ClampNumericValue(numAmountFrom, opt.AmountFrom ?? 0m);
            numAmountTo.Value = ClampNumericValue(numAmountTo, opt.AmountTo ?? 0m);
            chkShowAudit.Checked = opt.ShowAuditInfo;
            cmbDecimalPlaces.SelectedValue = opt.DecimalPlaces.HasValue
                ? SystemSettingsHelper.ClampDecimals(opt.DecimalPlaces.Value)
                : -1;

            UpdateAdvancedTabBadge();
        }

        private AccountStatementOptionsDto ReadOptionsFromControls()
        {
            int selectedCurrencyId = 0;
            if (cmbCurrency.SelectedValue is int parsedCurId)
            {
                selectedCurrencyId = parsedCurId;
            }
            else if (cmbCurrency.SelectedItem is CurrencyLookupDto curDto)
            {
                selectedCurrencyId = curDto.Currency_ID;
            }

            DateTime fromDate = dtpFrom.DateValue.Date;
            DateTime toDate = chkDaily.Checked ? fromDate : dtpTo.DateValue.Date;

            int? decimalOverride = null;
            if (cmbDecimalPlaces.SelectedValue is int dp && dp >= SystemSettingsHelper.MinDecimals && dp <= SystemSettingsHelper.MaxDecimals)
            {
                decimalOverride = dp;
            }

            return new AccountStatementOptionsDto
            {
                FromDate = fromDate,
                ToDate = toDate,
                CurrencyId = selectedCurrencyId > 0 ? selectedCurrencyId : (int?)null,
                CurrencyMode = chkForeignAsLocal.Checked
                    ? StatementCurrencyMode.LocalEquivalent
                    : StatementCurrencyMode.TabsPerCurrency,

                ParentAccountFrom = txtParentFrom.Text.Trim(),
                ParentAccountTo = txtParentTo.Text.Trim(),
                AnalyticAccountFrom = txtAnalyticFrom.Text.Trim(),
                AnalyticAccountTo = txtAnalyticTo.Text.Trim(),
                IncludeSubAccounts = chkIncludeSubAccounts.Checked,
                HideZeroBalanceAccounts = chkHideZeroBalance.Checked,
                ShowOpeningBalanceRow = chkShowOpening.Checked,

                ViewMode = cmbViewMode.SelectedValue is StatementViewMode vm ? vm : StatementViewMode.Detailed,
                PostingMode = cmbPostingMode.SelectedValue is StatementPostingMode pm ? pm : StatementPostingMode.BeforePosting,
                ShowRunningBalance = chkRunningBalance.Checked,
                ShowDocumentDetailsBelowRow = chkShowDocDetails.Enabled && chkShowDocDetails.Checked,

                DocumentType = cmbDocType.SelectedValue is StatementDocumentType dt ? dt : StatementDocumentType.All,
                SearchText = txtSearch.Text.Trim(),
                AmountFrom = numAmountFrom.Value > 0m ? numAmountFrom.Value : (decimal?)null,
                AmountTo = numAmountTo.Value > 0m ? numAmountTo.Value : (decimal?)null,
                ShowAuditInfo = chkShowAudit.Checked,
                DecimalPlaces = decimalOverride
            };
        }

        private void UpdateDependentControlsState()
        {
            bool isSummary = cmbViewMode.SelectedValue is StatementViewMode mode && mode == StatementViewMode.Summary;

            chkShowDocDetails.Enabled = !isSummary;
            if (isSummary)
            {
                chkShowDocDetails.Checked = false;
            }
        }

        private void AdvancedFilter_Changed(object sender, EventArgs e)
        {
            UpdateAdvancedTabBadge();
        }

        private void UpdateAdvancedTabBadge()
        {
            bool hasDocFilter = cmbDocType.SelectedValue is StatementDocumentType dt && dt != StatementDocumentType.All;
            bool hasSearch = !string.IsNullOrWhiteSpace(txtSearch.Text);
            bool hasAmount = numAmountFrom.Value > 0m || numAmountTo.Value > 0m;
            bool hasAudit = chkShowAudit.Checked;
            bool hasDecimalOverride = cmbDecimalPlaces.SelectedValue is int dp && dp >= 0;

            bool anyActive = hasDocFilter || hasSearch || hasAmount || hasAudit || hasDecimalOverride;
            tpAdvanced.Text = anyActive ? "خيارات أخرى (● مفعّلة)" : "خيارات أخرى";
        }

        private bool ValidateInputs(AccountStatementOptionsDto opt, out string errorMessage)
        {
            if (opt.FromDate > opt.ToDate)
            {
                errorMessage = "تاريخ «من» لا يمكن أن يكون أكبر من تاريخ «إلى».";
                tabOptions.SelectedTab = tpMain;
                dtpFrom.Focus();
                return false;
            }

            if (opt.AmountFrom.HasValue && opt.AmountTo.HasValue && opt.AmountFrom.Value > opt.AmountTo.Value)
            {
                errorMessage = "قيمة «المبلغ من» لا يمكن أن تكون أكبر من «إلى مبلغ».";
                tabOptions.SelectedTab = tpAdvanced;
                numAmountFrom.Focus();
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        private static decimal ClampNumericValue(NumericUpDown control, decimal value)
        {
            if (value < control.Minimum) return control.Minimum;
            if (value > control.Maximum) return control.Maximum;
            return value;
        }

        #endregion

        #region أحداث الأزرار والبحث F9 ومعاينة الحساب

        private void cmbViewMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDependentControlsState();
        }

        private async void btnConfirm_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;

            if (chkDaily.Checked)
            {
                SetSingleDay(dtpFrom.DateValue.Date);
            }

            AccountStatementOptionsDto candidate = ReadOptionsFromControls();
            if (!ValidateInputs(candidate, out string errorMessage))
            {
                MessageBox.Show(errorMessage, "تحقق من الخيارات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ResultOptions = candidate;

            _isBusy = true;
            btnConfirm.Enabled = false;
            try
            {
                await AccountStatementReportCoordinator.ExecuteAndShowReportAsync(this, candidate);
            }
            finally
            {
                _isBusy = false;
                if (!this.IsDisposed)
                {
                    btnConfirm.Enabled = true;
                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;

            ApplyOptionsToControls(new AccountStatementOptionsDto());
            UpdateDependentControlsState();
            lblStatusHint.Text = "جاهز — اضغط F9 داخل حقول الحسابات للبحث السريع";
            tabOptions.SelectedTab = tpMain;
        }

        private void btnClearAdvancedFilters_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;

            cmbDocType.SelectedValue = StatementDocumentType.All;
            txtSearch.Clear();
            numAmountFrom.Value = 0m;
            numAmountTo.Value = 0m;
            chkShowAudit.Checked = false;
            cmbDecimalPlaces.SelectedValue = -1;
            UpdateAdvancedTabBadge();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPickParentFrom_Click(object sender, EventArgs e) => PickAccount(txtParentFrom, parentOnly: true);
        private void btnPickParentTo_Click(object sender, EventArgs e) => PickAccount(txtParentTo, parentOnly: true);
        private void btnPickAnalyticFrom_Click(object sender, EventArgs e) => PickAccount(txtAnalyticFrom, parentOnly: false);
        private void btnPickAnalyticTo_Click(object sender, EventArgs e) => PickAccount(txtAnalyticTo, parentOnly: false);

        private void PickAccount(TextBox targetBox, bool parentOnly)
        {
            if (_isBusy || targetBox == null) return;

            try
            {
                string title = parentOnly ? "اختيار حساب رئيسي (F9)" : "اختيار حساب تحليلي (F9)";
                string query = _reportRepo.GetAccountsLookupQuery(parentOnly);

                using (var searchDlg = new UniversalSearchForm(title, query))
                {
                    if (searchDlg.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(searchDlg.المعرف_المختار))
                    {
                        string selectedId = searchDlg.المعرف_المختار.Trim();
                        string selectedName = searchDlg.الاسم_المختار?.Trim() ?? string.Empty;

                        targetBox.Text = selectedId;

                        if (!string.IsNullOrWhiteSpace(selectedName))
                        {
                            lblStatusHint.Text = $"الحساب المحدد: {selectedId} - {selectedName}";
                        }
                        else
                        {
                            _ = PreviewAccountHintAsync(selectedId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_AccountStatementOptionsDialog.PickAccount");
                MessageBox.Show($"تعذّر فتح شاشة البحث عن الحسابات: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void AccountTextBox_Leave(object sender, EventArgs e)
        {
            if (_isBusy || !(sender is TextBox tb)) return;
            await PreviewAccountHintAsync(tb.Text);
        }

        private async Task PreviewAccountHintAsync(string accountId)
        {
            string cleanId = accountId?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(cleanId))
            {
                lblStatusHint.Text = "جاهز — اضغط F9 داخل حقول الحسابات للبحث السريع";
                return;
            }

            try
            {
                var info = await _reportRepo.GetAccountInfoAsync(cleanId);
                if (this.IsDisposed) return;

                if (info.Exists)
                {
                    string statusTag = info.IsStopped ? " (موقوف)" : string.Empty;
                    lblStatusHint.Text = $"الحساب: {info.AccId} - {info.AccName}{statusTag}";
                }
                else
                {
                    lblStatusHint.Text = $"تنبيه: رقم الحساب ({cleanId}) غير موجود في الدليل";
                }
            }
            catch
            {
                // تجاهل أخطاء المعاينة غير الحرجة
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (_isBusy) return true;

            if (keyData == Keys.F9)
            {
                Control active = GetActiveControlDeep(this);
                if (active == txtParentFrom) { PickAccount(txtParentFrom, parentOnly: true); return true; }
                if (active == txtParentTo) { PickAccount(txtParentTo, parentOnly: true); return true; }
                if (active == txtAnalyticFrom) { PickAccount(txtAnalyticFrom, parentOnly: false); return true; }
                if (active == txtAnalyticTo) { PickAccount(txtAnalyticTo, parentOnly: false); return true; }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private static Control GetActiveControlDeep(ContainerControl container)
        {
            Control active = container?.ActiveControl;
            while (active is ContainerControl nested)
            {
                active = nested.ActiveControl;
            }
            return active;
        }

        #endregion
    }
}