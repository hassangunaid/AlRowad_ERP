using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data.Reports;
using AlRowad_ERP.HelpForms;
using AlRowad_ERP.Models.Reports;
using AlRowad_ERP.Services.Reports;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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

            cmbViewMode.SelectedIndexChanged -= cmbViewMode_SelectedIndexChanged;
            cmbViewMode.SelectedIndexChanged += cmbViewMode_SelectedIndexChanged;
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
        }

        private async Task LoadLookupsAsync()
        {
            _defaultPeriodStartDate = await _reportRepo.GetCurrentPeriodStartDateAsync();

            DataTable dtCurrencies = await _reportRepo.GetCurrenciesLookupAsync();
            cmbCurrency.DataSource = dtCurrencies;
            cmbCurrency.DisplayMember = "Currency_Name";
            cmbCurrency.ValueMember = "Currency_ID";
            cmbCurrency.SelectedValue = 0;
        }

        #endregion

        #region مزامنة DTO مع الواجهة وحالة الخيارات

        private void ApplyOptionsToControls(AccountStatementOptionsDto opt)
        {
            dtpFrom.Value = opt.FromDate == DateTime.MinValue ? _defaultPeriodStartDate : opt.FromDate.Date;
            dtpTo.Value = opt.ToDate == DateTime.MinValue ? DateTime.Today : opt.ToDate.Date;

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
        }

        private AccountStatementOptionsDto ReadOptionsFromControls()
        {
            int selectedCurrencyId = 0;
            if (cmbCurrency.SelectedValue != null && !(cmbCurrency.SelectedValue is DataRowView))
            {
                int.TryParse(cmbCurrency.SelectedValue.ToString(), out selectedCurrencyId);
            }

            return new AccountStatementOptionsDto
            {
                FromDate = dtpFrom.Value.Date,
                ToDate = dtpTo.Value.Date,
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
                PostingMode = cmbPostingMode.SelectedValue is StatementPostingMode pm ? pm : StatementPostingMode.AfterPosting,
                ShowRunningBalance = chkRunningBalance.Checked,
                ShowDocumentDetailsBelowRow = chkShowDocDetails.Enabled && chkShowDocDetails.Checked,

                DocumentType = cmbDocType.SelectedValue is StatementDocumentType dt ? dt : StatementDocumentType.All,
                SearchText = txtSearch.Text.Trim(),
                AmountFrom = numAmountFrom.Value > 0m ? numAmountFrom.Value : (decimal?)null,
                AmountTo = numAmountTo.Value > 0m ? numAmountTo.Value : (decimal?)null,
                ShowAuditInfo = chkShowAudit.Checked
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

        private bool ValidateInputs(AccountStatementOptionsDto opt, out string errorMessage)
        {
            if (opt.FromDate > opt.ToDate)
            {
                errorMessage = "تاريخ «من» لا يمكن أن يكون أكبر من تاريخ «إلى».";
                dtpFrom.Focus();
                return false;
            }

            if (opt.AmountFrom.HasValue && opt.AmountTo.HasValue && opt.AmountFrom.Value > opt.AmountTo.Value)
            {
                errorMessage = "قيمة «المبلغ من» لا يمكن أن تكون أكبر من «إلى مبلغ».";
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

        #region أحداث الأزرار والبحث F9

        private void cmbViewMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDependentControlsState();
        }

        private async void btnConfirm_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;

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
                        targetBox.Text = searchDlg.المعرف_المختار.Trim();
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_AccountStatementOptionsDialog.PickAccount");
                MessageBox.Show($"تعذّر فتح شاشة البحث عن الحسابات: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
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