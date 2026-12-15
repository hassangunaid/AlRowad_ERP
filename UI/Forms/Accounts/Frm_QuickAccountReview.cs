using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data;
using AlRowad_ERP.Data.Reports;
using AlRowad_ERP.HelpForms;
using AlRowad_ERP.Models;
using AlRowad_ERP.Models.Reports;
using AlRowad_ERP.Services;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.Forms
{
    public partial class Frm_QuickAccountReview : BaseForm
    {
        // تثبيت حساب طرف القيد الآخر طوال الجلسة بمجرد اختياره للمرة الأولى
        private static string _fixedCounterAccId = string.Empty;
        private static string _fixedCounterAccName = string.Empty;

        private readonly QuickVoucherService _quickService;
        private readonly ReportAccountRepository _reportRepo;
        private bool _isBusy = false;

        public Frm_QuickAccountReview()
        {
            InitializeComponent();
            _quickService = new QuickVoucherService();
            _reportRepo = new ReportAccountRepository();
            this.Load += Frm_QuickAccountReview_Load;
        }

        private async void Frm_QuickAccountReview_Load(object sender, EventArgs e)
        {
            try
            {
                UIHelper.FormatGridColumns(dgv_Movements, NumericCategory.AccountingAmount,
                    "Debit", "Credit", "Running_Balance");

                await LoadCurrenciesAsync();
                RestoreFixedCounterAccount();

                btn_SearchAcc.Click += async (s, ev) => await OpenTargetAccountSearchAsync();
                txt_AccID.DoubleClick += async (s, ev) => await OpenTargetAccountSearchAsync();

                txt_CounterAccID.DoubleClick += (s, ev) => OpenCounterAccountSearch();
                btn_ChangeCounterAcc.Click += (s, ev) => OpenCounterAccountSearch(forceChange: true);

                btn_Refresh.Click += async (s, ev) => await LoadAccountMovementsAsync();
                btn_Receipt.Click += async (s, ev) => await ExecuteCashActionAsync(docTypeId: 1);
                btn_Payment.Click += async (s, ev) => await ExecuteCashActionAsync(docTypeId: 2);

                cmb_Currency.SelectedIndexChanged += async (s, ev) =>
                {
                    if (!string.IsNullOrWhiteSpace(txt_AccID.Text))
                        await LoadAccountMovementsAsync();
                };

                txt_AccID.Focus();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_QuickAccountReview_Load");
            }
        }

        private async Task LoadCurrenciesAsync()
        {
            var currencies = await _quickService.GetActiveCurrenciesAsync();
            cmb_Currency.DataSource = currencies;
            cmb_Currency.DisplayMember = "CurName";
            cmb_Currency.ValueMember = "CurId";

            var defaultCur = currencies.FirstOrDefault(c => c.IsDefault);
            if (defaultCur != null)
                cmb_Currency.SelectedValue = defaultCur.CurId;
        }

        private void RestoreFixedCounterAccount()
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
                txt_CounterAccID.ReadOnly = false;
                txt_CounterAccID.BackColor = SystemColors.Window;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F9)
            {
                if (this.ActiveControl == txt_AccID)
                {
                    _ = OpenTargetAccountSearchAsync();
                    return true;
                }
                if (this.ActiveControl == txt_CounterAccID)
                {
                    OpenCounterAccountSearch();
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private async Task OpenTargetAccountSearchAsync()
        {
            string query = $@"
                SELECT {SystemConstants.Columns.Acc_ID} AS [رقم الحساب],
                       {SystemConstants.Columns.Acc_Name} AS [اسم الحساب]
                FROM {SystemConstants.Tables.Accounts}
                WHERE ISNULL(Is_Stopped, 0) = 0";

            using (var search = new UniversalSearchForm("اختيار الحساب للمراجعة السريعة (F9)", query))
            {
                if (search.ShowDialog(this) == DialogResult.OK)
                {
                    txt_AccID.Text = search.المعرف_المختار;
                    txt_AccName.Text = search.الاسم_المختار;
                    await LoadAccountMovementsAsync();

                    if (string.IsNullOrWhiteSpace(_fixedCounterAccId))
                        txt_CounterAccID.Focus();
                    else
                        txt_Amount.Focus();
                }
            }
        }

        private void OpenCounterAccountSearch(bool forceChange = false)
        {
            if (!forceChange && !string.IsNullOrWhiteSpace(_fixedCounterAccId))
                return;

            string query = $@"
                SELECT {SystemConstants.Columns.Acc_ID} AS [رقم الحساب],
                       {SystemConstants.Columns.Acc_Name} AS [اسم الحساب]
                FROM {SystemConstants.Tables.Accounts}
                WHERE ISNULL(Is_Stopped, 0) = 0";

            using (var search = new UniversalSearchForm("اختيار حساب طرف القيد الآخر (F9)", query))
            {
                if (search.ShowDialog(this) == DialogResult.OK)
                {
                    _fixedCounterAccId = search.المعرف_المختار;
                    _fixedCounterAccName = search.الاسم_المختار;
                    RestoreFixedCounterAccount();
                    txt_Amount.Focus();
                }
            }
        }

        private async Task LoadAccountMovementsAsync()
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
                int? selectedCurId = int.TryParse(cmb_Currency.SelectedValue?.ToString(), out int cid) ? cid : (int?)null;

                List<AccountStatementDto> movements = await _reportRepo.GetStatementAsync(
                    accId,
                    new DateTime(DateTime.Now.Year, 1, 1),
                    DateTime.Now,
                    true,
                    selectedCurId);

                dgv_Movements.DataSource = movements;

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

            string actionName = (docTypeId == 1) ? "سند قبض" : "سند صرف";
            var confirm = MessageBox.Show(
                $"تأكيد تنفيذ {actionName} سريع:\n\n" +
                $"• الحساب: {txt_AccName.Text} ({txt_AccID.Text})\n" +
                $"• الطرف الآخر: {txt_CounterAccName.Text} ({txt_CounterAccID.Text})\n" +
                $"• المبلغ: {amount:N2} {cmb_Currency.Text}\n" +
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

                var request = new QuickCashActionRequest
                {
                    DocTypeId = docTypeId,
                    TargetAccId = txt_AccID.Text.Trim(),
                    TargetAccName = txt_AccName.Text.Trim(),
                    CounterAccId = txt_CounterAccID.Text.Trim(),
                    CounterAccName = txt_CounterAccName.Text.Trim(),
                    CurrencyId = curId,
                    EnteredAmount = amount,
                    ExchangeRate = CurrencyHelper.GetExchangeRate(curId),
                    Notes = txt_Notes.Text.Trim(),
                    TransDate = DateTime.Now,
                    UserId = UserSession.UserId
                };

                string voucherNo = await _quickService.ExecuteQuickCashVoucherAsync(request);

                // يبقى طرف القيد الآخر ثابتاً، وتُفرغ فقط خانة المبلغ والبيان مع تحديث الحركة فوراً
                txt_Amount.Clear();
                txt_Notes.Clear();
                await LoadAccountMovementsAsync();

                MessageBox.Show($"تم حفظ {actionName} بنجاح برقم ({voucherNo}) وتحديث حركة الحساب.", "تم بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_Amount.Focus();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_QuickAccountReview_ExecuteCashAction");
                MessageBox.Show($"فشل تنفيذ العملية: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isBusy = false;
                btn_Receipt.Enabled = true;
                btn_Payment.Enabled = true;
            }
        }
    }
}