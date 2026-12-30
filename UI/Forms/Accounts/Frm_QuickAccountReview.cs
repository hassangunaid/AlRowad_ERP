using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data.Reports;
using AlRowad_ERP.HelpForms;
using AlRowad_ERP.Models;
using AlRowad_ERP.Models.Reports;
using AlRowad_ERP.Services;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

using AlRowad_ERP.Core.Security;

namespace AlRowad_ERP.Forms
{
    [ScreenPermission("إدارة الحسابات", "شاشة التدخل السريع", SortOrder = 160)]
    public partial class Frm_QuickAccountReview : BaseForm
    {
        // تثبيت حساب طرف القيد الآخر طوال جلسة نفس المستخدم بمجرد اختياره للمرة الأولى
        private static int _fixedCounterUserId = 0;
        private static string _fixedCounterAccId = string.Empty;
        private static string _fixedCounterAccName = string.Empty;

        private readonly QuickVoucherService _quickService;
        private readonly ReportAccountRepository _reportRepo;
        private readonly int _formOwnerUserId;
        private readonly string _formOwnerUserName;

        // محرك القفل النشط الفريد لهذه النافذة (موحّد مع RecordLockService وشاشات السندات)
        private readonly string _formInstanceId = Guid.NewGuid().ToString("N");
        private string _lockedVoucherId = string.Empty;
        private System.Windows.Forms.Timer _lockHeartbeatTimer;

        private Bitmap _receiptArrowIcon;
        private Bitmap _paymentArrowIcon;

        private bool _isBusy = false;
        private bool _suppressCurrencyReload = false;

        // سياق التعديل عند النقر المزدوج على سند من الجريد
        private CashVoucherHeader _editingVoucher = null;
        private int? _previousDisplayCurrencyId = null;

        public Frm_QuickAccountReview()
        {
            InitializeComponent();
            _formOwnerUserId = SystemConstants.CurrentUser?.UserID ?? 0;
            _formOwnerUserName = !string.IsNullOrWhiteSpace(SystemConstants.CurrentUser?.FullName)
                ? SystemConstants.CurrentUser.FullName
                : SystemConstants.CurrentUser?.Username ?? string.Empty;
            _quickService = new QuickVoucherService();
            _reportRepo = new ReportAccountRepository();
            this.Load += Frm_QuickAccountReview_Load;
            this.FormClosing += Frm_QuickAccountReview_FormClosing;
            this.FormClosed += Frm_QuickAccountReview_FormClosed;
        }

        private int GetEffectiveUserId()
        {
            return _formOwnerUserId;
        }

        private string GetEffectiveUserName()
        {
            return string.IsNullOrWhiteSpace(_formOwnerUserName) ? "مستخدم" : _formOwnerUserName;
        }

        private async void Frm_QuickAccountReview_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. ضبط التواريخ الافتراضية (من بداية الفترة المالية المفتوحة الحالية إلى اليوم)
                DateTime fiscalStart = await _quickService.GetActiveFinancialPeriodStartAsync();

                if (dtp_TransDate != null) dtp_TransDate.DateValue = DateTime.Now;
                if (dtp_FromDate != null) dtp_FromDate.DateValue = fiscalStart;
                if (dtp_ToDate != null) dtp_ToDate.DateValue = DateTime.Now;

                // 2. تلوين الأسهم فقط (▲ أخضر لـ "له"، ▼ أحمر لـ "عليه")
                ApplyColoredArrowIcons();
                SetEditModeButtonsVisibility(isEditMode: false, docTypeId: 0);

                // 3. تحميل العملات والتحقق من طرف القيد المثبّت لنفس المستخدم
                await LoadCurrenciesAsync();
                await RestoreAndValidateFixedCounterAccountAsync();

                // 4. ربط الأحداث مع تغليف كامل ضد استثناءات async void
                btn_SearchAcc.Click += async (s, ev) => await SafeRunUiActionAsync(OpenTargetAccountSearchAsync, "btn_SearchAcc");
                txt_AccID.DoubleClick += async (s, ev) => await SafeRunUiActionAsync(OpenTargetAccountSearchAsync, "txt_AccID_DoubleClick");
                txt_AccID.Leave += async (s, ev) => await SafeRunUiActionAsync(ValidateManualTargetAccountAsync, "txt_AccID_Leave");

                txt_CounterAccID.DoubleClick += (s, ev) => OpenCounterAccountSearch();
                txt_CounterAccID.Leave += async (s, ev) => await SafeRunUiActionAsync(ValidateManualCounterAccountAsync, "txt_CounterAccID_Leave");
                btn_ChangeCounterAcc.Click += (s, ev) => OpenCounterAccountSearch(forceChange: true);

                txt_Amount.KeyPress += NumericOnly_KeyPress;
                txt_Amount.Leave += Txt_Amount_Leave;

                btn_Refresh.Click += async (s, ev) => await SafeRunUiActionAsync(async () =>
                {
                    if (_isBusy) return;
                    await LoadAccountMovementsCoreAsync();
                }, "btn_Refresh");

                btn_Receipt.Click += async (s, ev) => await SafeRunUiActionAsync(() => ExecuteCashActionAsync(docTypeId: 1), "btn_Receipt");
                btn_Payment.Click += async (s, ev) => await SafeRunUiActionAsync(() => ExecuteCashActionAsync(docTypeId: 2), "btn_Payment");

                if (btn_CancelEdit != null)
                    btn_CancelEdit.Click += async (s, ev) => await SafeRunUiActionAsync(async () =>
                    {
                        if (_isBusy) return;
                        await ExitEditModeAndRefreshAsync();
                    }, "btn_CancelEdit");

                if (btn_DeleteVoucher != null)
                    btn_DeleteVoucher.Click += async (s, ev) => await SafeRunUiActionAsync(ExecuteDeleteEditingVoucherAsync, "btn_DeleteVoucher");

                if (dgv_Movements != null)
                    dgv_Movements.CellDoubleClick += async (s, ev) => await SafeRunUiActionAsync(() => HandleGridRowDoubleClickAsync(ev.RowIndex), "dgv_CellDoubleClick");

                cmb_Currency.SelectedIndexChanged += async (s, ev) => await SafeRunUiActionAsync(async () =>
                {
                    if (_isBusy || _suppressCurrencyReload || _editingVoucher != null || string.IsNullOrWhiteSpace(txt_AccID.Text))
                        return;
                    await LoadAccountMovementsCoreAsync();
                }, "cmb_Currency_SelectedIndexChanged");

                txt_AccID.Focus();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_QuickAccountReview_Load");
            }
        }

        private async Task SafeRunUiActionAsync(Func<Task> action, string source)
        {
            try
            {
                await action();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, $"Frm_QuickAccountReview.{source}");
                MessageBox.Show($"حدث خطأ غير متوقع: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region محرك القفل النشط وإغلاق الشاشة بأمان

        private void StartLockHeartbeat()
        {
            if (_lockHeartbeatTimer == null)
            {
                _lockHeartbeatTimer = new System.Windows.Forms.Timer { Interval = 60000 };
                _lockHeartbeatTimer.Tick += LockHeartbeatTimer_Tick;
            }

            if (!_lockHeartbeatTimer.Enabled)
                _lockHeartbeatTimer.Start();
        }

        private void StopLockHeartbeat()
        {
            if (_lockHeartbeatTimer != null && _lockHeartbeatTimer.Enabled)
                _lockHeartbeatTimer.Stop();
        }

        private async void LockHeartbeatTimer_Tick(object sender, EventArgs e)
        {
            if (_editingVoucher != null && !string.IsNullOrWhiteSpace(_lockedVoucherId))
            {
                await RecordLockService.RenewLockAsync(
                    QuickVoucherService.CashVouchersTableName,
                    _lockedVoucherId,
                    _formInstanceId);
            }
            else
            {
                StopLockHeartbeat();
            }
        }

        private async Task ReleaseActiveLockAsync()
        {
            StopLockHeartbeat();

            if (string.IsNullOrWhiteSpace(_lockedVoucherId))
                return;

            string recordIdToRelease = _lockedVoucherId;
            _lockedVoucherId = string.Empty;

            await RecordLockService.ReleaseLockAsync(
                QuickVoucherService.CashVouchersTableName,
                recordIdToRelease,
                _formInstanceId);
        }

        private void Frm_QuickAccountReview_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_editingVoucher != null)
            {
                DialogResult result = MessageBox.Show(
                    "أنت حالياً في وضع تعديل سند قائم ولم يتم حفظ التغييرات.\nهل تريد التراجع عن التعديل ثم الخروج من الشاشة؟",
                    "تأكيد التراجع والخروج",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (result != DialogResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }

                _editingVoucher = null;
            }
        }

        private async void Frm_QuickAccountReview_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                StopLockHeartbeat();
                if (_lockHeartbeatTimer != null)
                {
                    _lockHeartbeatTimer.Tick -= LockHeartbeatTimer_Tick;
                    _lockHeartbeatTimer.Dispose();
                    _lockHeartbeatTimer = null;
                }

                await ReleaseActiveLockAsync();

                if (btn_Receipt != null) btn_Receipt.Image = null;
                if (btn_Payment != null) btn_Payment.Image = null;

                _receiptArrowIcon?.Dispose();
                _receiptArrowIcon = null;

                _paymentArrowIcon?.Dispose();
                _paymentArrowIcon = null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Frm_QuickAccountReview icon dispose skipped: {ex.Message}");
            }
        }

        #endregion

        #region تلوين الأسهم وتنسيق الجريد والتحقق الرقمي

        private void ApplyColoredArrowIcons()
        {
            _receiptArrowIcon?.Dispose();
            _paymentArrowIcon?.Dispose();

            _receiptArrowIcon = CreateArrowIcon("▲", Color.LimeGreen);
            _paymentArrowIcon = CreateArrowIcon("▼", Color.OrangeRed);

            if (btn_Receipt != null)
            {
                btn_Receipt.Text = "له";
                btn_Receipt.Image = _receiptArrowIcon;
                btn_Receipt.ImageAlign = ContentAlignment.MiddleLeft;
                btn_Receipt.TextAlign = ContentAlignment.MiddleCenter;
                btn_Receipt.TextImageRelation = TextImageRelation.TextBeforeImage;
            }

            if (btn_Payment != null)
            {
                btn_Payment.Text = "عليه";
                btn_Payment.Image = _paymentArrowIcon;
                btn_Payment.ImageAlign = ContentAlignment.MiddleLeft;
                btn_Payment.TextAlign = ContentAlignment.MiddleCenter;
                btn_Payment.TextImageRelation = TextImageRelation.TextBeforeImage;
            }
        }

        private Bitmap CreateArrowIcon(string arrowSymbol, Color arrowColor)
        {
            var bmp = new Bitmap(22, 22);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                g.Clear(Color.Transparent);

                using (var font = new Font("Segoe UI Symbol", 12F, FontStyle.Bold))
                using (var brush = new SolidBrush(arrowColor))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString(arrowSymbol, font, brush, new RectangleF(0, 0, bmp.Width, bmp.Height), sf);
                }
            }
            return bmp;
        }

        private void ApplyGridFormattingAndHeaders()
        {
            if (dgv_Movements == null || dgv_Movements.Columns.Count == 0) return;

            var arabicHeaders = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "Source_ID", "المرجع" },
                { "Trans_Date", "التاريخ" },
                { "Description", "البيان" },
                { "Debit", "مدين (عليه)" },
                { "Credit", "دائن (له)" },
                { "Running_Balance", "الرصيد" },
                { "Currency_Name", "العملة" },
                { "Post_Status", "الحالة" }
            };

            foreach (DataGridViewColumn col in dgv_Movements.Columns)
            {
                if (arabicHeaders.TryGetValue(col.Name, out string headerTitle) &&
                    string.Equals(col.HeaderText, col.Name, StringComparison.OrdinalIgnoreCase))
                {
                    col.HeaderText = headerTitle;
                }
            }

            if (dgv_Movements.Columns.Contains("Trans_Date"))
            {
                dgv_Movements.Columns["Trans_Date"].DefaultCellStyle.Format = "yyyy/MM/dd";
                dgv_Movements.Columns["Trans_Date"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            UIHelper.FormatGridColumns(dgv_Movements, NumericCategory.AccountingAmount,
                "Debit", "Credit", "Running_Balance");

            ConfigureGridAutoSize();
        }

        private void ConfigureGridAutoSize()
        {
            if (dgv_Movements == null) return;

            dgv_Movements.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgv_Movements.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            dgv_Movements.AllowUserToResizeColumns = true;
            dgv_Movements.AllowUserToResizeRows = true;
            dgv_Movements.AllowUserToOrderColumns = true;
            dgv_Movements.DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            foreach (DataGridViewColumn col in dgv_Movements.Columns)
            {
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                col.Resizable = DataGridViewTriState.True;
            }

            dgv_Movements.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            if (dgv_Movements.Columns.Contains("Description"))
            {
                var descCol = dgv_Movements.Columns["Description"];
                int otherColsWidth = 0;
                foreach (DataGridViewColumn col in dgv_Movements.Columns)
                {
                    if (col.Visible && col != descCol)
                        otherColsWidth += col.Width;
                }

                int availableWidth = dgv_Movements.ClientSize.Width - otherColsWidth - SystemInformation.VerticalScrollBarWidth - 4;
                descCol.Width = Math.Max(Math.Max(descCol.Width, 220), availableWidth);
            }

            dgv_Movements.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCells);
        }

        private void NumericOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;

            if (sender is TextBox txt && e.KeyChar == '.' && txt.Text.IndexOf('.') > -1)
                e.Handled = true;
        }

        private void Txt_Amount_Leave(object sender, EventArgs e)
        {
            string raw = txt_Amount.Text?.Trim();
            if (string.IsNullOrWhiteSpace(raw)) return;

            if (decimal.TryParse(raw, out decimal val) && val > 0)
            {
                txt_Amount.Text = val.ToString("F2");
            }
            else
            {
                MessageBox.Show("يرجى إدخال قيمة رقمية موجبة صحيحة في خانة المبلغ.", "تحقق من المبلغ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_Amount.Clear();
            }
        }

        #endregion

        #region إدارة وضع التعديل (إقفال الزر المعاكس وحماية القفل النشط)

        private void SetEditModeButtonsVisibility(bool isEditMode, int docTypeId)
        {
            if (btn_CancelEdit != null) btn_CancelEdit.Visible = isEditMode;
            if (btn_DeleteVoucher != null) btn_DeleteVoucher.Visible = isEditMode;

            if (!isEditMode)
            {
                btn_Receipt.Enabled = true;
                btn_Payment.Enabled = true;
                btn_Receipt.Text = "له";
                btn_Payment.Text = "عليه";
            }
            else
            {
                btn_Receipt.Enabled = (docTypeId == 1);
                btn_Payment.Enabled = (docTypeId == 2);
                btn_Receipt.Text = (docTypeId == 1) ? "حفظ (له)" : "له";
                btn_Payment.Text = (docTypeId == 2) ? "حفظ (عليه)" : "عليه";
            }

            txt_AccID.ReadOnly = isEditMode;
            btn_SearchAcc.Enabled = !isEditMode;
        }

        private async Task HandleGridRowDoubleClickAsync(int rowIndex)
        {
            if (_isBusy || rowIndex < 0 || rowIndex >= dgv_Movements.Rows.Count) return;

            var rowItem = dgv_Movements.Rows[rowIndex].DataBoundItem as AccountStatementDto;
            if (rowItem == null) return;

            // إذا كانت الشاشة بالفعل في وضع تعديل سند آخر، نطلب تأكيد إلغاء التعديل الحالي أولاً
            if (_editingVoucher != null)
            {
                var switchConfirm = MessageBox.Show(
                    $"أنت حالياً في وضع تعديل السند رقم ({_editingVoucher.VoucherNo}).\nهل تريد إلغاء التعديل الحالي وفتح السطر المختار؟",
                    "تبديل السند قيد التعديل",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (switchConfirm != DialogResult.Yes) return;
                await ReleaseActiveLockAsync();
                _editingVoucher = null;
            }

            try
            {
                _isBusy = true;

                var result = await _quickService.TryLoadEditableVoucherByJournalIdAsync(
                    rowItem.Source_ID,
                    txt_AccID.Text.Trim(),
                    GetEffectiveUserId(),
                    GetEffectiveUserName(),
                    _formInstanceId);

                if (!result.CanEdit)
                {
                    MessageBox.Show(result.Message, "تنبيه المراجعة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    SetEditModeButtonsVisibility(isEditMode: false, docTypeId: 0);
                    await LoadAccountMovementsCoreAsync();
                    return;
                }

                // حفظ عملة العرض الحالية قبل الدخول لوضع التعديل
                if (!_previousDisplayCurrencyId.HasValue && cmb_Currency.SelectedValue != null &&
                    int.TryParse(cmb_Currency.SelectedValue.ToString(), out int curDisplayId))
                {
                    _previousDisplayCurrencyId = curDisplayId;
                }

                _editingVoucher = result.Voucher;
                if (result.LockAcquired)
                {
                    _lockedVoucherId = _editingVoucher.VoucherID.ToString();
                    StartLockHeartbeat();
                }

                // 🌟 تضمين العملة التاريخية في القائمة حتى لو كانت موقوفة لاحقاً
                await LoadCurrenciesAsync(includeHistoricalCurId: _editingVoucher.CurID);

                if (dtp_TransDate != null)
                    dtp_TransDate.DateValue = _editingVoucher.VoucherDate;

                txt_CounterAccID.Text = _editingVoucher.BoxAccID;
                txt_CounterAccName.Text = result.CounterAccName;
                txt_CounterAccID.ReadOnly = true;

                _suppressCurrencyReload = true;
                cmb_Currency.SelectedValue = _editingVoucher.CurID;
                _suppressCurrencyReload = false;

                decimal displayAmount = (_editingVoucher.ExchangeRate != 1.0000m && _editingVoucher.AmountForeign > 0)
                    ? _editingVoucher.AmountForeign
                    : _editingVoucher.Amount;

                txt_Amount.Text = displayAmount.ToString("F2");
                txt_Notes.Text = _editingVoucher.Notes ?? string.Empty;

                SetEditModeButtonsVisibility(isEditMode: true, docTypeId: _editingVoucher.DocTypeID);
                txt_Amount.Focus();
                txt_Amount.SelectAll();
            }
            catch (Exception ex)
            {
                await ReleaseActiveLockAsync();
                _editingVoucher = null;
                SetEditModeButtonsVisibility(isEditMode: false, docTypeId: 0);
                GlobalExceptionHandler.LogError(ex, "Frm_QuickAccountReview_HandleGridRowDoubleClick");
                MessageBox.Show($"تعذر استدعاء السند للتعديل: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isBusy = false;
            }
        }

        private async Task ExitEditModeAndRefreshAsync()
        {
            await ReleaseActiveLockAsync();
            _editingVoucher = null;

            txt_Amount.Clear();
            txt_Notes.Clear();
            if (dtp_TransDate != null) dtp_TransDate.DateValue = DateTime.Now;

            ApplyFixedCounterAccountToUi();

            // إعادة تحميل العملات النشطة فقط بعد الخروج من العرض التاريخي للتعديل
            await LoadCurrenciesAsync(includeHistoricalCurId: null);

            if (_previousDisplayCurrencyId.HasValue)
            {
                _suppressCurrencyReload = true;
                cmb_Currency.SelectedValue = _previousDisplayCurrencyId.Value;
                _suppressCurrencyReload = false;
                _previousDisplayCurrencyId = null;
            }

            SetEditModeButtonsVisibility(isEditMode: false, docTypeId: 0);

            await LoadAccountMovementsCoreAsync();
            txt_Amount.Focus();
        }

        #endregion

        #region التهيئة والبحث (F9 / Esc) والتحقق من الحسابات

        private async Task LoadCurrenciesAsync(int? includeHistoricalCurId = null)
        {
            _suppressCurrencyReload = true;
            try
            {
                var currencies = await _quickService.GetActiveCurrenciesAsync(includeHistoricalCurId);
                cmb_Currency.DataSource = currencies;
                cmb_Currency.DisplayMember = "CurName";
                cmb_Currency.ValueMember = "CurId";

                if (includeHistoricalCurId.HasValue)
                {
                    cmb_Currency.SelectedValue = includeHistoricalCurId.Value;
                }
                else
                {
                    var defaultCur = currencies.FirstOrDefault(c => c.IsDefault);
                    if (defaultCur != null)
                        cmb_Currency.SelectedValue = defaultCur.CurId;
                }
            }
            finally
            {
                _suppressCurrencyReload = false;
            }
        }

        private async Task RestoreAndValidateFixedCounterAccountAsync()
        {
            int currentUserId = GetEffectiveUserId();

            // مسح الحساب المثبّت عند تبديل المستخدم
            if (_fixedCounterUserId != currentUserId)
            {
                _fixedCounterUserId = currentUserId;
                _fixedCounterAccId = string.Empty;
                _fixedCounterAccName = string.Empty;
            }

            if (!string.IsNullOrWhiteSpace(_fixedCounterAccId))
            {
                string verifiedName = await _quickService.GetActiveAccountNameAsync(_fixedCounterAccId);
                if (verifiedName == null)
                {
                    _fixedCounterAccId = string.Empty;
                    _fixedCounterAccName = string.Empty;
                }
                else
                {
                    _fixedCounterAccName = verifiedName;
                }
            }

            ApplyFixedCounterAccountToUi();
        }

        private void ApplyFixedCounterAccountToUi()
        {
            if (!string.IsNullOrWhiteSpace(_fixedCounterAccId))
            {
                txt_CounterAccID.Text = _fixedCounterAccId;
                txt_CounterAccName.Text = _fixedCounterAccName;
                txt_CounterAccID.ReadOnly = true;
                txt_CounterAccID.BackColor = Color.LightYellow;
            }
            else
            {
                txt_CounterAccID.Text = string.Empty;
                txt_CounterAccName.Text = string.Empty;
                txt_CounterAccID.ReadOnly = false;
                txt_CounterAccID.BackColor = SystemColors.Window;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape && _editingVoucher != null && !_isBusy)
            {
                _ = SafeRunUiActionAsync(ExitEditModeAndRefreshAsync, "Esc_CancelEdit");
                return true;
            }

            if (keyData == Keys.F9 && !_isBusy)
            {
                if (this.ActiveControl == txt_AccID && _editingVoucher == null)
                {
                    _ = SafeRunUiActionAsync(OpenTargetAccountSearchAsync, "F9_TargetAcc");
                    return true;
                }
                if (this.ActiveControl == txt_CounterAccID)
                {
                    OpenCounterAccountSearch(forceChange: _editingVoucher != null);
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private async Task OpenTargetAccountSearchAsync()
        {
            if (_isBusy || _editingVoucher != null) return;

            using (var search = new UniversalSearchForm("اختيار الحساب للمراجعة السريعة (F9)", _quickService.GetActiveAccountsSearchQuery()))
            {
                if (search.ShowDialog(this) == DialogResult.OK)
                {
                    txt_AccID.Text = search.المعرف_المختار;
                    txt_AccName.Text = search.الاسم_المختار;
                    await LoadAccountMovementsCoreAsync();

                    if (string.IsNullOrWhiteSpace(_fixedCounterAccId))
                        txt_CounterAccID.Focus();
                    else
                        txt_Amount.Focus();
                }
            }
        }

        private void OpenCounterAccountSearch(bool forceChange = false)
        {
            if (_isBusy) return;
            if (!forceChange && !string.IsNullOrWhiteSpace(_fixedCounterAccId))
                return;

            using (var search = new UniversalSearchForm("اختيار حساب طرف القيد الآخر (F9)", _quickService.GetActiveAccountsSearchQuery()))
            {
                if (search.ShowDialog(this) == DialogResult.OK)
                {
                    if (_editingVoucher != null)
                    {
                        txt_CounterAccID.Text = search.المعرف_المختار;
                        txt_CounterAccName.Text = search.الاسم_المختار;
                    }
                    else
                    {
                        _fixedCounterUserId = GetEffectiveUserId();
                        _fixedCounterAccId = search.المعرف_المختار;
                        _fixedCounterAccName = search.الاسم_المختار;
                        ApplyFixedCounterAccountToUi();
                    }
                    txt_Amount.Focus();
                }
            }
        }

        private async Task ValidateManualTargetAccountAsync()
        {
            if (_isBusy || _editingVoucher != null) return;

            string enteredId = txt_AccID.Text.Trim();
            if (string.IsNullOrWhiteSpace(enteredId))
            {
                txt_AccName.Clear();
                dgv_Movements.DataSource = null;
                lbl_NetBalance.Text = "الرصيد: 0.00";
                return;
            }

            string accName = await _quickService.GetActiveAccountNameAsync(enteredId);
            if (accName == null)
            {
                MessageBox.Show("رقم الحساب المدخل غير موجود أو موقوف أو حساب رئيسي لا يقبل القيد المباشر.", "تحقق من الحساب", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_AccID.Clear();
                txt_AccName.Clear();
                dgv_Movements.DataSource = null;
                lbl_NetBalance.Text = "الرصيد: 0.00";
                return;
            }

            txt_AccName.Text = accName;
            await LoadAccountMovementsCoreAsync();
        }

        private async Task ValidateManualCounterAccountAsync()
        {
            if (_isBusy || txt_CounterAccID.ReadOnly) return;

            string enteredId = txt_CounterAccID.Text.Trim();
            if (string.IsNullOrWhiteSpace(enteredId))
            {
                txt_CounterAccName.Clear();
                return;
            }

            string accName = await _quickService.GetActiveAccountNameAsync(enteredId);
            if (accName == null)
            {
                MessageBox.Show("رقم حساب طرف القيد الآخر غير موجود أو موقوف أو حساب رئيسي لا يقبل القيد المباشر.", "تحقق من الحساب", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_CounterAccID.Clear();
                txt_CounterAccName.Clear();
                return;
            }

            _fixedCounterUserId = GetEffectiveUserId();
            _fixedCounterAccId = enteredId;
            _fixedCounterAccName = accName;
            ApplyFixedCounterAccountToUi();
        }

        #endregion

        #region عرض الحركة وتنفيذ (الإضافة / التعديل / الحذف)

        private async Task LoadAccountMovementsCoreAsync()
        {
            string accId = txt_AccID.Text.Trim();
            if (string.IsNullOrWhiteSpace(accId))
            {
                dgv_Movements.DataSource = null;
                lbl_NetBalance.Text = "الرصيد: 0.00";
                return;
            }

            try
            {
                DateTime fromDate = dtp_FromDate != null ? dtp_FromDate.DateValue.Date : new DateTime(DateTime.Now.Year, 1, 1);
                DateTime toDate = dtp_ToDate != null ? dtp_ToDate.DateValue.Date.AddDays(1).AddSeconds(-1) : DateTime.Now;

                if (fromDate > toDate)
                {
                    MessageBox.Show("تاريخ البداية لا يمكن أن يكون أكبر من تاريخ النهاية.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int? selectedCurId = int.TryParse(cmb_Currency.SelectedValue?.ToString(), out int cid) ? cid : (int?)null;

                List<AccountStatementDto> movements = await _reportRepo.GetStatementAsync(
                    accId,
                    fromDate,
                    toDate,
                    true,
                    selectedCurId);

                dgv_Movements.DataSource = movements;
                ApplyGridFormattingAndHeaders();

                decimal netBalance = movements != null && movements.Count > 0
                    ? movements.Sum(m => m.Debit - m.Credit)
                    : 0m;

                string side = netBalance > 0 ? "مدين (عليه)" : (netBalance < 0 ? "دائن (له)" : "متزن");
                lbl_NetBalance.Text = $"الرصيد: {Math.Abs(netBalance):N2} {cmb_Currency.Text} ({side})";
                lbl_NetBalance.ForeColor = netBalance > 0 ? Color.DarkRed : (netBalance < 0 ? Color.DarkGreen : Color.DimGray);

                if (dgv_Movements.Rows.Count > 0)
                    dgv_Movements.FirstDisplayedScrollingRowIndex = dgv_Movements.Rows.Count - 1;
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_QuickAccountReview_LoadAccountMovements");
                MessageBox.Show($"تعذر جلب حركة الحساب: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task ExecuteCashActionAsync(int docTypeId)
        {
            if (_isBusy) return;

            bool isEdit = (_editingVoucher != null);
            if (isEdit && _editingVoucher.DocTypeID != docTypeId)
                return;

            if (string.IsNullOrWhiteSpace(txt_AccID.Text))
            {
                MessageBox.Show("يرجى اختيار الحساب أولاً (اضغط F9).", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_AccID.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txt_CounterAccID.Text))
            {
                MessageBox.Show("يرجى اختيار حساب طرف القيد الآخر أولاً (اضغط F9).", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_CounterAccID.Focus();
                return;
            }

            if (!decimal.TryParse(txt_Amount.Text.Trim(), out decimal amount) || amount <= 0)
            {
                MessageBox.Show("يرجى إدخال مبلغ صحيح أكبر من صفر.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_Amount.Focus();
                return;
            }

            if (cmb_Currency.SelectedValue == null || !int.TryParse(cmb_Currency.SelectedValue.ToString(), out int curId))
            {
                MessageBox.Show("يرجى اختيار العملة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🌟 الحفاظ على سعر الصرف التاريخي عند تعديل نفس عملة السند، وجلب السعر الحالي عند الإضافة أو تغيير العملة
            decimal effectiveRate = (isEdit && curId == _editingVoucher.CurID && _editingVoucher.ExchangeRate > 0)
                ? _editingVoucher.ExchangeRate
                : CurrencyHelper.GetExchangeRate(curId);

            DateTime transDate = dtp_TransDate != null ? dtp_TransDate.DateValue : DateTime.Now;
            string actionName = (docTypeId == 1) ? "سند قبض (له)" : "سند صرف (عليه)";
            string opVerb = isEdit ? $"حفظ تعديل {actionName} رقم ({_editingVoucher.VoucherNo})" : $"تنفيذ {actionName} سريع";

            string rateLine = (effectiveRate != 1.0000m)
                ? $"\n• سعر الصرف: {effectiveRate:F4} (المعادل المحلي: {Math.Round(amount * effectiveRate, 2):N2})"
                : string.Empty;

            var confirm = MessageBox.Show(
                $"تأكيد {opVerb}:\n\n" +
                $"• التاريخ: {transDate:yyyy/MM/dd}\n" +
                $"• الحساب: {txt_AccName.Text} ({txt_AccID.Text})\n" +
                $"• الطرف الآخر: {txt_CounterAccName.Text} ({txt_CounterAccID.Text})\n" +
                $"• المبلغ: {amount:N2} {cmb_Currency.Text}{rateLine}\n" +
                $"• البيان: {(string.IsNullOrWhiteSpace(txt_Notes.Text) ? actionName : txt_Notes.Text.Trim())}",
                $"تأكيد {actionName}",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _isBusy = true;
                btn_Receipt.Enabled = false;
                btn_Payment.Enabled = false;
                if (btn_DeleteVoucher != null) btn_DeleteVoucher.Enabled = false;

                var request = new QuickCashActionRequest
                {
                    VoucherId = isEdit ? _editingVoucher.VoucherID : 0,
                    ExistingVoucherNo = isEdit ? _editingVoucher.VoucherNo : string.Empty,
                    RowVersion = isEdit ? _editingVoucher.RowVersion : null,
                    OriginalSnapshot = isEdit ? _editingVoucher : null,
                    DocTypeId = docTypeId,
                    TargetAccId = txt_AccID.Text.Trim(),
                    TargetAccName = txt_AccName.Text.Trim(),
                    CounterAccId = txt_CounterAccID.Text.Trim(),
                    CounterAccName = txt_CounterAccName.Text.Trim(),
                    CurrencyId = curId,
                    EnteredAmount = amount,
                    ExchangeRate = effectiveRate,
                    Notes = txt_Notes.Text.Trim(),
                    TransDate = transDate,
                    UserId = GetEffectiveUserId(),
                    UserName = GetEffectiveUserName(),
                    FormInstanceId = _formInstanceId
                };

                string voucherNo = await _quickService.SaveQuickCashVoucherAsync(request);

                // تم تحرير القفل ذرياً داخل معاملة الحفظ
                StopLockHeartbeat();
                _lockedVoucherId = string.Empty;

                if (dtp_FromDate != null && transDate.Date < dtp_FromDate.DateValue.Date)
                    dtp_FromDate.DateValue = transDate.Date;
                if (dtp_ToDate != null && transDate.Date > dtp_ToDate.DateValue.Date)
                    dtp_ToDate.DateValue = transDate.Date;

                await ExitEditModeAndRefreshAsync();

                MessageBox.Show(
                    isEdit
                        ? $"تم تعديل {actionName} رقم ({voucherNo}) بنجاح وتحديث حركة الحساب."
                        : $"تم حفظ {actionName} بنجاح برقم ({voucherNo}) وتحديث حركة الحساب.",
                    "تم بنجاح",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (VoucherConcurrencyException ex)
            {
                // 🌟 تعافٍ تلقائي فوري عند اكتشاف حذف/تعديل/ترحيل السند من شاشة أخرى
                MessageBox.Show(ex.Message, "تضارب في التزامن", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                await ExitEditModeAndRefreshAsync();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_QuickAccountReview_ExecuteCashAction");
                MessageBox.Show($"فشل تنفيذ العملية: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetEditModeButtonsVisibility(isEditMode: _editingVoucher != null, docTypeId: _editingVoucher?.DocTypeID ?? 0);
            }
            finally
            {
                _isBusy = false;
                if (btn_DeleteVoucher != null) btn_DeleteVoucher.Enabled = true;
            }
        }

        private async Task ExecuteDeleteEditingVoucherAsync()
        {
            if (_isBusy || _editingVoucher == null) return;

            string actionName = (_editingVoucher.DocTypeID == 1) ? "سند القبض" : "سند الصرف";
            var confirm = MessageBox.Show(
                $"هل أنت متأكد من حذف {actionName} رقم ({_editingVoucher.VoucherNo}) نهائياً؟\n\n" +
                $"• التاريخ: {_editingVoucher.VoucherDate:yyyy/MM/dd}\n" +
                $"• المبلغ: {_editingVoucher.Amount:N2}\n\n" +
                "سيتم حذف السند وقيده المحاسبي وتوثيق الحذف في سجل الرقابة.",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                _isBusy = true;
                btn_Receipt.Enabled = false;
                btn_Payment.Enabled = false;
                if (btn_DeleteVoucher != null) btn_DeleteVoucher.Enabled = false;

                string deletedNo = _editingVoucher.VoucherNo;
                await _quickService.DeleteQuickCashVoucherAsync(
                    _editingVoucher,
                    GetEffectiveUserId(),
                    GetEffectiveUserName(),
                    _formInstanceId);

                StopLockHeartbeat();
                _lockedVoucherId = string.Empty;

                await ExitEditModeAndRefreshAsync();

                MessageBox.Show($"تم حذف {actionName} رقم ({deletedNo}) وتحديث حركة الحساب.", "تم الحذف", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (VoucherConcurrencyException ex)
            {
                MessageBox.Show(ex.Message, "تضارب في التزامن", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                await ExitEditModeAndRefreshAsync();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_QuickAccountReview_ExecuteDelete");
                MessageBox.Show($"فشل حذف السند: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetEditModeButtonsVisibility(isEditMode: _editingVoucher != null, docTypeId: _editingVoucher?.DocTypeID ?? 0);
            }
            finally
            {
                _isBusy = false;
                if (btn_DeleteVoucher != null) btn_DeleteVoucher.Enabled = true;
            }
        }

        #endregion
    }
}