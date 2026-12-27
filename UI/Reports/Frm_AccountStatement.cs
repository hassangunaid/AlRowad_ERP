using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data.Reports;
using AlRowad_ERP.HelpForms;
using AlRowad_ERP.Models;
using AlRowad_ERP.Models.Reports;
using AlRowad_ERP.Reports.Form;
using AlRowad_ERP.UI.Base;
using AlRowad_ERP.UI.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

using AlRowad_ERP.Core.Security;

namespace AlRowad_ERP.UI.Reports
{
    /// <summary>
    /// شاشة تقرير كشف الحساب (متعدد العملات والتبويبات) - النسخة النهائية المحصّنة
    /// </summary>
    [ScreenPermission("إدارة الحسابات", "تقرير كشف حساب", SortOrder = 150)]
    public partial class Frm_AccountStatement : BaseEntryForm
    {
        private readonly ReportAccountRepository _reportRepo;
        private TabControl _tabCurrencies;
        private List<AccountStatementDto> _currentStatementData;

        // لقطة معايير آخر كشف تم تحميله فعلياً لمنع طباعة ترويسة مخالفة للبيانات
        private string _loadedAccountId = string.Empty;
        private string _loadedAccountName = string.Empty;
        private DateTime _loadedFromDate;
        private DateTime _loadedToDate;
        private bool _loadedIncludeUnposted;
        private int _loadedCurrencyId;

        private string _resolvedAccountId = string.Empty;
        private bool _isBusy = false;

        private bool IsInDesignMode =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode;

        public Frm_AccountStatement()
        {
            InitializeComponent();
            _reportRepo = new ReportAccountRepository();

            if (dgvStatement != null)
            {
                dgvStatement.AllowUserToOrderColumns = true;
                dgvStatement.ReadOnly = true;
                dgvStatement.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                SetupDataGridViewFormatting(dgvStatement);
            }

            if (btnPrintGrid != null)
            {
                btnPrintGrid.Click -= btnPrintGrid_Click;
                btnPrintGrid.Click += btnPrintGrid_Click;
            }
            if (btnPrintOfficial != null)
            {
                btnPrintOfficial.Click -= btnPrintOfficial_Click;
                btnPrintOfficial.Click += btnPrintOfficial_Click;
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (IsInDesignMode) return;

            this.BeginInvoke(new Action(() =>
            {
                if (txtAccountId != null && txtAccountId.CanFocus)
                {
                    this.ActiveControl = txtAccountId;
                    txtAccountId.Focus();
                    txtAccountId.SelectAll();
                }
            }));
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (IsInDesignMode) return;

            LockControls(this, false);

            if (chkIncludeUnposted != null) chkIncludeUnposted.Checked = true;
            if (dtpTo != null) dtpTo.DateValue = DateTime.Now.Date;
            if (txtAccountName != null) txtAccountName.ReadOnly = true;
            if (dgvStatement != null) dgvStatement.ReadOnly = true;

            if (txtAccountId != null)
            {
                txtAccountId.TextChanged -= txtAccountId_TextChanged;
                txtAccountId.TextChanged += txtAccountId_TextChanged;

                txtAccountId.Leave -= txtAccountId_Leave;
                txtAccountId.Leave += txtAccountId_Leave;

                txtAccountId.DoubleClick -= txtAccountId_DoubleClick;
                txtAccountId.DoubleClick += txtAccountId_DoubleClick;
            }

            if (btnLoadData != null)
            {
                btnLoadData.Click -= btnLoadData_Click;
                btnLoadData.Click += btnLoadData_Click;
            }

            await InitializeLookupsAsync();
        }

        private async Task InitializeLookupsAsync()
        {
            if (dtpFrom != null)
            {
                try
                {
                    dtpFrom.DateValue = await _reportRepo.GetCurrentPeriodStartDateAsync();
                }
                catch (Exception ex)
                {
                    GlobalExceptionHandler.LogError(ex, "Frm_AccountStatement.LoadFinancialPeriod");
                    dtpFrom.DateValue = new DateTime(DateTime.Now.Year, 1, 1);
                }
            }

            if (cmbCurrency != null)
            {
                try
                {
                    List<CurrencyLookupDto> currencies = await _reportRepo.GetCurrencyLookupsAsync();
                    cmbCurrency.DataSource = currencies;
                    cmbCurrency.DisplayMember = nameof(CurrencyLookupDto.Currency_Name);
                    cmbCurrency.ValueMember = nameof(CurrencyLookupDto.Currency_ID);
                    cmbCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
                    cmbCurrency.RightToLeft = RightToLeft.Yes;
                    cmbCurrency.SelectedValue = 0; // 0 = كافة العملات
                }
                catch (Exception ex)
                {
                    GlobalExceptionHandler.LogError(ex, "Frm_AccountStatement.LoadCurrenciesLookup");
                }
            }
        }

        #region إدارة الحالة وحماية التداخل والاختصارات

        protected override void LockControls(Control parent, bool isReadOnly)
        {
            base.LockControls(parent, isReadOnly);

            if (txtAccountName != null) txtAccountName.ReadOnly = true;
            if (dgvStatement != null)
            {
                dgvStatement.ReadOnly = true;
                dgvStatement.Enabled = !isReadOnly;
            }

            if (_tabCurrencies != null)
                _tabCurrencies.Enabled = !isReadOnly;

            SetActionButtonsEnabled(!isReadOnly);
        }

        private void SetActionButtonsEnabled(bool enabled)
        {
            if (btnLoadData != null) btnLoadData.Enabled = enabled;
            if (btnPrintGrid != null) btnPrintGrid.Enabled = enabled;
            if (btnPrintOfficial != null) btnPrintOfficial.Enabled = enabled;
        }

        private void txtAccountId_TextChanged(object sender, EventArgs e)
        {
            string current = txtAccountId?.Text?.Trim() ?? string.Empty;
            if (!string.Equals(current, _resolvedAccountId, StringComparison.OrdinalIgnoreCase))
            {
                if (txtAccountName != null) txtAccountName.Clear();
            }
        }

        private async void txtAccountId_Leave(object sender, EventArgs e)
        {
            if (_isBusy || IsInDesignMode) return;
            await ResolveManualAccountIdAsync(showNotFoundMessage: false);
        }

        private void txtAccountId_DoubleClick(object sender, EventArgs e)
        {
            if (!_isBusy) OpenAccountSearch();
        }

        private async Task<bool> ResolveManualAccountIdAsync(bool showNotFoundMessage)
        {
            string enteredId = txtAccountId?.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(enteredId))
            {
                _resolvedAccountId = string.Empty;
                if (txtAccountName != null) txtAccountName.Clear();
                return false;
            }

            if (string.Equals(enteredId, _resolvedAccountId, StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(txtAccountName?.Text))
            {
                return true;
            }

            try
            {
                var info = await _reportRepo.GetAccountInfoAsync(enteredId);
                if (info.Exists)
                {
                    _resolvedAccountId = info.AccId;
                    txtAccountId.Text = info.AccId;
                    if (txtAccountName != null)
                        txtAccountName.Text = info.IsStopped ? $"{info.AccName} (موقوف)" : info.AccName;
                    return true;
                }

                _resolvedAccountId = string.Empty;
                if (txtAccountName != null) txtAccountName.Clear();

                if (showNotFoundMessage)
                {
                    MessageBox.Show($"رقم الحساب [{enteredId}] غير موجود في دليل الحسابات (اضغط F9 للبحث).",
                                    "تحقق من الحساب", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAccountId?.Focus();
                    txtAccountId?.SelectAll();
                }

                return false;
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_AccountStatement.ResolveManualAccountIdAsync");
                return false;
            }
        }

        private void OpenAccountSearch()
        {
            try
            {
                string accountQuery = _reportRepo.GetAccountsLookupQuery();
                using (var searchForm = new UniversalSearchForm("دليل الحسابات (F9)", accountQuery))
                {
                    if (searchForm.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(searchForm.المعرف_المختار))
                    {
                        _resolvedAccountId = searchForm.المعرف_المختار.Trim();
                        txtAccountId.Text = _resolvedAccountId;
                        txtAccountName.Text = searchForm.الاسم_المختار?.Trim() ?? string.Empty;

                        if (dtpFrom != null) dtpFrom.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_AccountStatement.OpenAccountSearch");
                MessageBox.Show($"حدث خطأ أثناء فتح دليل الحسابات: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal override void OnF9Pressed()
        {
            base.OnF9Pressed();

            if (_isBusy) return;

            Control currentActiveControl = GetActiveControlDeep(this);
            if (currentActiveControl != null && currentActiveControl.Name == "txtAccountId")
            {
                OpenAccountSearch();
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (_isBusy) return true;

            Control currentActiveControl = GetActiveControlDeep(this);

            if (keyData == Keys.F9 && currentActiveControl != null && currentActiveControl.Name == "txtAccountId")
            {
                OnF9Pressed();
                return true;
            }

            if (keyData == Keys.F5)
            {
                btnLoadData_Click(this, EventArgs.Empty);
                return true;
            }

            if (keyData == Keys.Enter && currentActiveControl != null && currentActiveControl.Name == "txtAccountId")
            {
                this.SelectNextControl(currentActiveControl, true, true, true, true);
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private Control GetActiveControlDeep(ContainerControl container)
        {
            Control activeControl = container?.ActiveControl;
            while (activeControl is ContainerControl nestedContainer)
            {
                activeControl = nestedContainer.ActiveControl;
            }
            return activeControl;
        }

        #endregion

        #region جلب البيانات وتبويبات العملات

        private int GetSelectedCurrencyId()
        {
            if (cmbCurrency != null)
            {
                if (cmbCurrency.SelectedValue is int currId && currId > 0)
                    return currId;

                if (cmbCurrency.SelectedItem is CurrencyLookupDto curDto && curDto.Currency_ID > 0)
                    return curDto.Currency_ID;
            }
            return 0;
        }

        private bool HasUnappliedFilterChanges()
        {
            if (_currentStatementData == null || _currentStatementData.Count == 0)
                return false;

            string uiAccId = txtAccountId?.Text?.Trim() ?? string.Empty;
            DateTime uiFrom = dtpFrom != null ? dtpFrom.DateValue.Date : DateTime.MinValue;
            DateTime uiTo = dtpTo != null ? dtpTo.DateValue.Date : DateTime.MinValue;
            bool uiUnposted = chkIncludeUnposted != null && chkIncludeUnposted.Checked;
            int uiCurId = GetSelectedCurrencyId();

            return !string.Equals(uiAccId, _loadedAccountId, StringComparison.OrdinalIgnoreCase) ||
                   uiFrom != _loadedFromDate ||
                   uiTo != _loadedToDate ||
                   uiUnposted != _loadedIncludeUnposted ||
                   uiCurId != _loadedCurrencyId;
        }

        private async void btnLoadData_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;

            string enteredAccId = txtAccountId?.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(enteredAccId))
            {
                MessageBox.Show("يرجى اختيار الحساب المراد عرض كشفه (اضغط F9).", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAccountId?.Focus();
                return;
            }

            DateTime fromDate = dtpFrom != null ? dtpFrom.DateValue.Date : new DateTime(DateTime.Now.Year, 1, 1);
            DateTime toDate = dtpTo != null ? dtpTo.DateValue.Date : DateTime.Now.Date;

            if (fromDate > toDate)
            {
                MessageBox.Show("تاريخ «من» لا يمكن أن يكون أكبر من تاريخ «إلى».", "تحقق من الفترة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpFrom?.Focus();
                return;
            }

            _isBusy = true;
            LockControls(this, true);
            this.UseWaitCursor = true;

            try
            {
                // التحقق من الحساب وجلب اسمه الحقيقي قبل تنفيذ الإجراء المخزّن
                bool validAccount = await ResolveManualAccountIdAsync(showNotFoundMessage: true);
                if (!validAccount)
                {
                    _currentStatementData = null;
                    ClearStatementDisplay();
                    return;
                }

                int selectedCur = GetSelectedCurrencyId();
                int? selectedCurrencyId = selectedCur > 0 ? selectedCur : (int?)null;
                bool includeUnposted = chkIncludeUnposted != null && chkIncludeUnposted.Checked;

                _currentStatementData = await _reportRepo.GetStatementAsync(
                    _resolvedAccountId,
                    fromDate,
                    toDate,
                    includeUnposted,
                    selectedCurrencyId);

                // تثبيت لقطة المعايير المحمّلة فعلياً لمطابقة الطباعة 100%
                _loadedAccountId = _resolvedAccountId;
                _loadedAccountName = (_currentStatementData != null && _currentStatementData.Count > 0 &&
                                      !string.IsNullOrWhiteSpace(_currentStatementData[0].AccountName))
                    ? _currentStatementData[0].AccountName
                    : (txtAccountName?.Text?.Trim() ?? string.Empty);
                _loadedFromDate = fromDate;
                _loadedToDate = toDate;
                _loadedIncludeUnposted = includeUnposted;
                _loadedCurrencyId = selectedCur;

                dgvStatement.DataSource = _currentStatementData;
                SetupDataGridViewFormatting(dgvStatement);

                BindStatementByCurrencyTabs(_currentStatementData);

                if (_currentStatementData == null || _currentStatementData.Count == 0)
                {
                    MessageBox.Show("لا توجد حركات مالية لهذا الحساب في الفترة المحددة.", "معلومة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "تحقق من المعايير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_AccountStatement.btnLoadData");
                MessageBox.Show($"حدث خطأ أثناء جلب بيانات كشف الحساب: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.UseWaitCursor = false;
                _isBusy = false;
                LockControls(this, false);
            }
        }

        private void ClearStatementDisplay()
        {
            if (dgvStatement != null) dgvStatement.DataSource = null;
            DisposeTabPages();
        }

        private void DisposeTabPages()
        {
            if (_tabCurrencies == null || _tabCurrencies.IsDisposed) return;

            _tabCurrencies.SuspendLayout();
            try
            {
                while (_tabCurrencies.TabPages.Count > 0)
                {
                    TabPage page = _tabCurrencies.TabPages[0];
                    _tabCurrencies.TabPages.RemoveAt(0);
                    page.Dispose();
                }
            }
            finally
            {
                _tabCurrencies.ResumeLayout();
            }
        }

        private void BindStatementByCurrencyTabs(List<AccountStatementDto> allData)
        {
            if (_tabCurrencies == null)
            {
                _tabCurrencies = new TabControl
                {
                    Name = "tabCurrencies",
                    Location = dgvStatement.Location,
                    Size = dgvStatement.Size,
                    Anchor = dgvStatement.Anchor,
                    RightToLeft = RightToLeft.Yes,
                    RightToLeftLayout = true,
                    Font = new Font("Arial", 10, FontStyle.Bold)
                };

                Control parentContainer = dgvStatement.Parent ?? this;
                parentContainer.Controls.Add(_tabCurrencies);
                _tabCurrencies.BringToFront();

                dgvStatement.Visible = false;
            }

            DisposeTabPages();

            if (allData == null || allData.Count == 0)
                return;

            string numFmt = SystemSettingsHelper.GetFormatString(NumericCategory.AccountingAmount);
            _tabCurrencies.SuspendLayout();
            try
            {
                var currencyGroups = allData.GroupBy(x => new { x.Currency_ID, x.Currency_Name });

                foreach (var group in currencyGroups)
                {
                    string currencyTitle = !string.IsNullOrWhiteSpace(group.Key.Currency_Name)
                        ? group.Key.Currency_Name
                        : "محلي";

                    var groupItems = group.ToList();
                    var summaryItem = groupItems.First();

                    TabPage tabPage = new TabPage(
                        $"{currencyTitle}  ({summaryItem.Final_Balance.ToString(numFmt)} {summaryItem.Balance_Type_Text})")
                    {
                        BackColor = Color.White,
                        Padding = new Padding(4),
                        Tag = currencyTitle
                    };

                    var dgvCurrency = new AlRowadDataGridView
                    {
                        Dock = DockStyle.Fill,
                        ReadOnly = true,
                        AllowUserToAddRows = false,
                        AllowUserToDeleteRows = false,
                        AllowUserToOrderColumns = true,
                        BackgroundColor = dgvStatement.BackgroundColor,
                        BorderStyle = dgvStatement.BorderStyle,
                        CellBorderStyle = dgvStatement.CellBorderStyle,
                        ColumnHeadersBorderStyle = dgvStatement.ColumnHeadersBorderStyle,
                        ColumnHeadersDefaultCellStyle = dgvStatement.ColumnHeadersDefaultCellStyle.Clone(),
                        EnableHeadersVisualStyles = false,
                        RightToLeft = RightToLeft.Yes,
                        RowHeadersVisible = false,
                        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                        DataSource = groupItems
                    };

                    SetupDataGridViewFormatting(dgvCurrency);

                    Panel pnlSummary = new Panel
                    {
                        Dock = DockStyle.Bottom,
                        Height = 40,
                        BackColor = Color.AliceBlue,
                        BorderStyle = BorderStyle.FixedSingle
                    };

                    Label lblSummary = new Label
                    {
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleRight,
                        Font = new Font("Arial", 10, FontStyle.Bold),
                        ForeColor = Color.DarkBlue,
                        Padding = new Padding(0, 0, 10, 0),
                        Text = $"إجمالي المدين: {summaryItem.Total_Debit.ToString(numFmt)}   |   " +
                               $"إجمالي الدائن: {summaryItem.Total_Credit.ToString(numFmt)}   |   " +
                               $"الرصيد ({summaryItem.Balance_Type_Text}): {summaryItem.Final_Balance.ToString(numFmt)} {currencyTitle} — {summaryItem.Amount_In_Words}"
                    };

                    pnlSummary.Controls.Add(lblSummary);
                    tabPage.Controls.Add(dgvCurrency);
                    tabPage.Controls.Add(pnlSummary);

                    _tabCurrencies.TabPages.Add(tabPage);
                }
            }
            finally
            {
                _tabCurrencies.ResumeLayout();
            }
        }

        private void SetupDataGridViewFormatting(DataGridView grid)
        {
            if (grid == null || grid.Columns.Count == 0) return;

            grid.RightToLeft = RightToLeft.Yes;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.RowsDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            string numberFormat = SystemSettingsHelper.GetFormatString(NumericCategory.AccountingAmount);

            if (grid.Columns["Trans_Date"] != null)
            {
                grid.Columns["Trans_Date"].HeaderText = "التاريخ";
                grid.Columns["Trans_Date"].Width = 120;
                grid.Columns["Trans_Date"].DefaultCellStyle.Format = "yyyy/MM/dd";
                grid.Columns["Trans_Date"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                grid.Columns["Trans_Date"].DisplayIndex = 0;
            }

            if (grid.Columns["Description"] != null)
            {
                grid.Columns["Description"].HeaderText = "البيان";
                grid.Columns["Description"].Width = 350;
                grid.Columns["Description"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                grid.Columns["Description"].DisplayIndex = 1;
            }

            if (grid.Columns["Source_ID"] != null)
            {
                grid.Columns["Source_ID"].HeaderText = "رقم المستند";
                grid.Columns["Source_ID"].Width = 100;
                grid.Columns["Source_ID"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                grid.Columns["Source_ID"].DisplayIndex = 2;
            }

            if (grid.Columns["Debit"] != null)
            {
                grid.Columns["Debit"].HeaderText = "مدين";
                grid.Columns["Debit"].Width = 120;
                grid.Columns["Debit"].DefaultCellStyle.Format = numberFormat;
                grid.Columns["Debit"].DisplayIndex = 3;
            }

            if (grid.Columns["Credit"] != null)
            {
                grid.Columns["Credit"].HeaderText = "دائن";
                grid.Columns["Credit"].Width = 120;
                grid.Columns["Credit"].DefaultCellStyle.Format = numberFormat;
                grid.Columns["Credit"].DisplayIndex = 4;
            }

            if (grid.Columns["Running_Balance"] != null)
            {
                grid.Columns["Running_Balance"].HeaderText = "الرصيد التراكمي";
                grid.Columns["Running_Balance"].Width = 140;
                grid.Columns["Running_Balance"].DefaultCellStyle.Format = numberFormat;
                grid.Columns["Running_Balance"].DisplayIndex = 5;
            }

            if (grid.Columns["Currency_Name"] != null)
            {
                grid.Columns["Currency_Name"].HeaderText = "العملة";
                grid.Columns["Currency_Name"].Width = 100;
                grid.Columns["Currency_Name"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                grid.Columns["Currency_Name"].DisplayIndex = 6;
            }

            if (grid.Columns["Post_Status"] != null)
            {
                grid.Columns["Post_Status"].HeaderText = "حالة القيد";
                grid.Columns["Post_Status"].Width = 110;
                grid.Columns["Post_Status"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                grid.Columns["Post_Status"].DisplayIndex = 7;
            }

            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }

        private DataGridView GetActiveCurrencyGrid(out string activeCurrencyName)
        {
            activeCurrencyName = "كافة العملات";
            if (_tabCurrencies != null && _tabCurrencies.SelectedTab != null)
            {
                activeCurrencyName = _tabCurrencies.SelectedTab.Tag?.ToString() ?? _tabCurrencies.SelectedTab.Text;
                var gridInTab = _tabCurrencies.SelectedTab.Controls.OfType<DataGridView>().FirstOrDefault();
                if (gridInTab != null) return gridInTab;
            }
            return dgvStatement;
        }

        private bool ConfirmPrintIfFiltersChanged()
        {
            if (!HasUnappliedFilterChanges())
                return true;

            DialogResult answer = MessageBox.Show(
                $"تنبيه: لقد قمت بتغيير معايير البحث دون الضغط على «تحديث».\n\n" +
                $"البيانات الجاهزة للطباعة حالياً تخص الحساب:\n" +
                $"• {_loadedAccountId} - {_loadedAccountName}\n" +
                $"• الفترة: من {_loadedFromDate:yyyy/MM/dd} إلى {_loadedToDate:yyyy/MM/dd}\n\n" +
                $"هل تريد طباعة هذه البيانات المحمّلة كما هي؟ (اختر «لا» للرجوع والضغط على تحديث أولاً).",
                "تحقق من مطابقة بيانات الطباعة",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            return answer == DialogResult.Yes;
        }

        #endregion

        #region طباعة الشبكة المرنة (محمية بالكامل ضد تسريب GDI+ واقتصاص النصوص)

        private void btnPrintGrid_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;

            DataGridView targetGrid = GetActiveCurrencyGrid(out string activeCurrencyName);

            if (targetGrid == null || targetGrid.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات في الشبكة لطباعتها. يرجى الضغط على «تحديث» أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ConfirmPrintIfFiltersChanged())
                return;

            var visibleCols = targetGrid.Columns.Cast<DataGridViewColumn>()
                .Where(c => c.Visible && c.Width > 0)
                .OrderBy(c => c.DisplayIndex)
                .ToList();

            if (visibleCols.Count == 0)
            {
                MessageBox.Show("لا توجد أعمدة مرئية للطباعة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string numFmt = SystemSettingsHelper.GetFormatString(NumericCategory.AccountingAmount);
            string printUser = SystemConstants.CurrentUser?.FullName ?? SystemConstants.CurrentUser?.Username ?? "System";

            try
            {
                using (var printDocument = new PrintDocument())
                {
                    int currentRow = 0;
                    int pageNumber = 0;
                    bool summaryPrinted = false;

                    printDocument.DocumentName = $"كشف حساب - {_loadedAccountId} ({activeCurrencyName})";

                    printDocument.BeginPrint += (s, ev) =>
                    {
                        currentRow = 0;
                        pageNumber = 0;
                        summaryPrinted = false;
                    };

                    printDocument.PrintPage += (s, ev) =>
                    {
                        pageNumber++;
                        float leftMargin = ev.MarginBounds.Left;
                        float topMargin = ev.MarginBounds.Top;
                        float rightMargin = ev.MarginBounds.Right;
                        float footerTop = ev.MarginBounds.Bottom - 22f;
                        float currentY = topMargin + 5f;

                        using (var rtlFormat = new StringFormat { FormatFlags = StringFormatFlags.DirectionRightToLeft })
                        using (var centerFormat = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                        using (var nearCellFormat = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.DirectionRightToLeft })
                        using (var farCellFormat = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
                        using (var titleFont = new Font("Arial", 14, FontStyle.Bold))
                        using (var infoFont = new Font("Arial", 10, FontStyle.Bold))
                        using (var subInfoFont = new Font("Arial", 9, FontStyle.Regular))
                        using (var headerFont = new Font("Arial", 9, FontStyle.Bold))
                        using (var rowFont = new Font("Arial", 9, FontStyle.Regular))
                        using (var headerBrush = new SolidBrush(Color.LightGray))
                        using (var borderPen = new Pen(Color.Black, 1))
                        using (var cellPen = new Pen(Color.Silver, 1))
                        {
                            // 1. ترويسة التقرير (تقرأ حصراً من اللقطة المحمّلة فعلياً)
                            ev.Graphics.DrawString(
                                $"كشف حساب تفصيلي ({activeCurrencyName}) - نظام الرواد ERP",
                                titleFont, Brushes.DarkBlue, rightMargin, currentY, rtlFormat);
                            currentY += 32f;

                            string statusLabel = _loadedIncludeUnposted ? "شامل قبل الترحيل" : "المرحّل فقط";
                            string accountInfo = $"رقم الحساب: {_loadedAccountId}    |    اسم الحساب: {_loadedAccountName}    |    العملة: {activeCurrencyName}";
                            ev.Graphics.DrawString(accountInfo, infoFont, Brushes.Black, rightMargin, currentY, rtlFormat);
                            currentY += 22f;

                            string periodInfo = $"الفترة من: {_loadedFromDate:yyyy/MM/dd} إلى: {_loadedToDate:yyyy/MM/dd}    |    الوضع: {statusLabel}";
                            ev.Graphics.DrawString(periodInfo, subInfoFont, Brushes.DimGray, rightMargin, currentY, rtlFormat);
                            currentY += 28f;

                            // 2. حساب عرض ومواقع الأعمدة المرئية
                            float totalColsWidth = visibleCols.Sum(c => c.Width);
                            float availableWidth = rightMargin - leftMargin;
                            float scaleFactor = totalColsWidth > 0 ? (availableWidth / totalColsWidth) : 1f;

                            var colXPositions = new Dictionary<int, float>(visibleCols.Count);
                            var colWidths = new Dictionary<int, float>(visibleCols.Count);

                            float activeX = rightMargin;
                            foreach (var col in visibleCols)
                            {
                                float adjustedWidth = col.Width * scaleFactor;
                                activeX -= adjustedWidth;
                                colXPositions[col.Index] = activeX;
                                colWidths[col.Index] = adjustedWidth;
                            }

                            // 3. رسم رؤوس الأعمدة عند وجود سطور للطباعة
                            if (currentRow < targetGrid.Rows.Count)
                            {
                                const float headerHeight = 26f;
                                foreach (var col in visibleCols)
                                {
                                    float colX = colXPositions[col.Index];
                                    float colW = colWidths[col.Index];

                                    ev.Graphics.FillRectangle(headerBrush, colX, currentY, colW, headerHeight);
                                    ev.Graphics.DrawRectangle(borderPen, colX, currentY, colW, headerHeight);
                                    ev.Graphics.DrawString(col.HeaderText, headerFont, Brushes.Black,
                                        new RectangleF(colX + 2, currentY + 2, colW - 4, headerHeight - 4), centerFormat);
                                }
                                currentY += headerHeight;
                            }

                            // 4. رسم صفوف البيانات بارتفاع ديناميكي يمنع اقتصاص عمود البيان
                            int rowsDrawnOnPage = 0;
                            while (currentRow < targetGrid.Rows.Count)
                            {
                                DataGridViewRow row = targetGrid.Rows[currentRow];
                                var formattedValues = new Dictionary<int, string>(visibleCols.Count);
                                float dynamicRowHeight = 24f;

                                foreach (var col in visibleCols)
                                {
                                    string cellText = FormatCellValueForPrint(row.Cells[col.Index].Value, numFmt);
                                    formattedValues[col.Index] = cellText;

                                    float colW = Math.Max(10f, colWidths[col.Index] - 6f);
                                    SizeF measured = ev.Graphics.MeasureString(cellText, rowFont, (int)Math.Ceiling(colW));
                                    float neededH = measured.Height + 8f;
                                    if (neededH > dynamicRowHeight) dynamicRowHeight = neededH;
                                }

                                if (currentY + dynamicRowHeight > footerTop && rowsDrawnOnPage > 0)
                                {
                                    DrawPrintFooter(ev.Graphics, subInfoFont, leftMargin, rightMargin, footerTop, pageNumber, printUser, rtlFormat);
                                    ev.HasMorePages = true;
                                    return;
                                }

                                foreach (var col in visibleCols)
                                {
                                    float colX = colXPositions[col.Index];
                                    float colW = colWidths[col.Index];

                                    ev.Graphics.DrawRectangle(cellPen, colX, currentY, colW, dynamicRowHeight);

                                    StringFormat fmt = nearCellFormat;
                                    if (col.Name == "Debit" || col.Name == "Credit" || col.Name == "Running_Balance")
                                        fmt = farCellFormat;
                                    else if (col.Name == "Trans_Date" || col.Name == "Source_ID" || col.Name == "Post_Status" || col.Name == "Currency_Name")
                                        fmt = centerFormat;

                                    ev.Graphics.DrawString(
                                        formattedValues[col.Index],
                                        rowFont,
                                        Brushes.Black,
                                        new RectangleF(colX + 3, currentY + 2, colW - 6, dynamicRowHeight - 4),
                                        fmt);
                                }

                                currentY += dynamicRowHeight;
                                currentRow++;
                                rowsDrawnOnPage++;
                            }

                            // 5. رسم خلاصة العملة والتفقيط أسفل الجدول (مع حماية التجاوز لصفحة جديدة)
                            if (!summaryPrinted && targetGrid.DataSource is List<AccountStatementDto> tabList && tabList.Count > 0)
                            {
                                const float summaryBlockHeight = 58f;
                                if (currentY + summaryBlockHeight > footerTop)
                                {
                                    DrawPrintFooter(ev.Graphics, subInfoFont, leftMargin, rightMargin, footerTop, pageNumber, printUser, rtlFormat);
                                    ev.HasMorePages = true;
                                    return;
                                }

                                var summary = tabList.First();
                                currentY += 10f;
                                string summaryLine =
                                    $"إجمالي المدين: {summary.Total_Debit.ToString(numFmt)}  |  " +
                                    $"إجمالي الدائن: {summary.Total_Credit.ToString(numFmt)}  |  " +
                                    $"الرصيد ({summary.Balance_Type_Text}): {summary.Final_Balance.ToString(numFmt)} {summary.Currency_Name}";

                                ev.Graphics.DrawString(summaryLine, infoFont, Brushes.DarkBlue, rightMargin, currentY, rtlFormat);
                                currentY += 22f;
                                ev.Graphics.DrawString($"المبلغ كتابةً: {summary.Amount_In_Words}", infoFont, Brushes.DarkRed, rightMargin, currentY, rtlFormat);
                                summaryPrinted = true;
                            }

                            DrawPrintFooter(ev.Graphics, subInfoFont, leftMargin, rightMargin, footerTop, pageNumber, printUser, rtlFormat);
                            ev.HasMorePages = false;
                        }
                    };

                    using (var customPreviewForm = new Form
                    {
                        Text = $"معاينة طباعة كشف الحساب ({activeCurrencyName}) - نظام الرواد ERP",
                        Width = 1000,
                        Height = 800,
                        RightToLeft = RightToLeft.Yes,
                        RightToLeftLayout = true,
                        StartPosition = FormStartPosition.CenterScreen
                    })
                    using (var previewControl = new PrintPreviewControl
                    {
                        Document = printDocument,
                        Dock = DockStyle.Fill,
                        Zoom = 1.0
                    })
                    using (var panelTop = new FlowLayoutPanel
                    {
                        Dock = DockStyle.Top,
                        Height = 45,
                        FlowDirection = FlowDirection.RightToLeft,
                        Padding = new Padding(10)
                    })
                    using (var btnZoomIn = new Button { Text = "🔍 تكبير (+)", Width = 100, Height = 30 })
                    using (var btnZoomOut = new Button { Text = "🔍 تصغير (-)", Width = 100, Height = 30 })
                    using (var btnPrint = new Button { Text = "🖨️ طباعة", Width = 90, Height = 30 })
                    {
                        btnZoomIn.Click += (s, ev) => { if (previewControl.Zoom < 3.0) previewControl.Zoom += 0.25; };
                        btnZoomOut.Click += (s, ev) => { if (previewControl.Zoom > 0.4) previewControl.Zoom -= 0.25; };
                        btnPrint.Click += (s, ev) =>
                        {
                            using (var pDialog = new PrintDialog { Document = printDocument })
                            {
                                if (pDialog.ShowDialog(customPreviewForm) == DialogResult.OK)
                                    printDocument.Print();
                            }
                        };

                        panelTop.Controls.Add(btnPrint);
                        panelTop.Controls.Add(btnZoomIn);
                        panelTop.Controls.Add(btnZoomOut);

                        customPreviewForm.Controls.Add(previewControl);
                        customPreviewForm.Controls.Add(panelTop);

                        customPreviewForm.ShowDialog(this);
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_AccountStatement.btnPrintGrid");
                MessageBox.Show($"حدث خطأ أثناء معاينة الطباعة: {ex.Message}", "خطأ فني", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string FormatCellValueForPrint(object rawVal, string numFmt)
        {
            if (rawVal == null || Convert.IsDBNull(rawVal)) return string.Empty;
            if (rawVal is DateTime dt) return dt.ToString("yyyy/MM/dd");
            if (rawVal is decimal decVal) return decVal.ToString(numFmt);
            return rawVal.ToString();
        }

        private static void DrawPrintFooter(
            Graphics g, Font font, float leftMargin, float rightMargin,
            float footerTop, int pageNumber, string userName, StringFormat rtlFormat)
        {
            g.DrawString(
                $"صفحة {pageNumber}   |   تاريخ الطباعة: {DateTime.Now:yyyy/MM/dd hh:mm tt}   |   المستخدم: {userName}",
                font, Brushes.Gray, rightMargin, footerTop, rtlFormat);
        }

        #endregion

        #region الطباعة الرسمية RDLC (التقرير الأب / التقرير الفرعي)

        private async void btnPrintOfficial_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;

            if (_currentStatementData == null || _currentStatementData.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات لطباعتها. يرجى الضغط على «تحديث» أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ConfirmPrintIfFiltersChanged())
                return;

            _isBusy = true;
            SetActionButtonsEnabled(false);
            this.UseWaitCursor = true;

            try
            {
                string officialReportTitle = "كشف حساب تفصيلي";

                // تمرير التواريخ واسم الحساب من اللقطة المحمّلة فعلياً لضمان تطابق 100% مع جدول التفاصيل
                var extraParams = new Dictionary<string, string>
                {
                    ["FromDate"] = _loadedFromDate.ToString("yyyy/MM/dd"),
                    ["ToDate"] = _loadedToDate.ToString("yyyy/MM/dd"),
                    ["AccountName"] = _loadedAccountName
                };

                string dataSetName = "Rpt_AccountStatement";

                await Frm_ReportViewer.OpenDynamicMasterReportTabAsync(
                    "RPT02_AccountStatementContent.rdlc",
                    dataSetName,
                    _currentStatementData,
                    officialReportTitle,
                    extraParams);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_AccountStatement.btnPrintOfficial");
                MessageBox.Show($"حدث خطأ أثناء فتح عارض التقارير: {ex.Message}", "خطأ فني", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.UseWaitCursor = false;
                _isBusy = false;
                SetActionButtonsEnabled(true);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            DisposeTabPages();
            base.OnFormClosed(e);
        }

        #endregion
    }
}
