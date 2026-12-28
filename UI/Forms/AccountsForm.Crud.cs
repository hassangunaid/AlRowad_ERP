using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data;
using AlRowad_ERP.HelpForms;
using AlRowad_ERP.Models;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

using AlRowad_ERP.Core.Security;


namespace AlRowad_ERP.Forms
{
    public partial class AccountsForm
    {
        #region العمليات السيادية (CRUD) والتدقيق والقفل المركزي

        private AccountSaveModel BuildModelFromForm()
        {
            int.TryParse(acc_Type?.SelectedValue?.ToString(), out int typeVal);
            int.TryParse(acc_Nature?.SelectedValue?.ToString(), out int natureVal);
            int.TryParse(report_Type?.SelectedValue?.ToString(), out int reportVal);

            var model = new AccountSaveModel
            {
                AccId = acc_ID?.Text?.Trim() ?? string.Empty,
                AccName = acc_Name?.Text?.Trim() ?? string.Empty,
                AccNameEn = acc_Name_En?.Text?.Trim() ?? string.Empty,
                ParentId = parent_ID?.Text?.Trim() ?? string.Empty,
                AccountLevel = CurrentAccountLevel,
                AccType = typeVal,
                AccNature = natureVal,
                ReportType = reportVal,
                IsStopped = is_Stopped?.Checked ?? false,
                UserId = GetEffectiveUserId(),
                RowVersion = _currentRowVersion
            };

            if ((model.AccountLevel == 4 || model.AccountLevel == 5) && dgv_currencies != null)
            {
                foreach (DataGridViewRow row in dgv_currencies.Rows)
                {
                    if (row.IsNewRow || row.Cells[4].Value == null) continue;

                    model.Currencies.Add(new AccountCurrencyItem
                    {
                        CurId = Convert.ToInt32(row.Cells[4].Value),
                        CurName = row.Cells[1].Value?.ToString() ?? string.Empty,
                        IsActive = Convert.ToBoolean(row.Cells[0].Value ?? false),
                        IsDefault = Convert.ToBoolean(row.Cells[2].Value ?? false),
                        IsFrozen = Convert.ToBoolean(row.Cells[3].Value ?? false)
                    });
                }
            }

            return model;
        }

        protected override string GetCurrentRecordIdForLock()
        {
            return !string.IsNullOrWhiteSpace(_loadedAccountId)
                ? _loadedAccountId
                : acc_ID?.Text?.Trim() ?? string.Empty;
        }

        protected override string GetCurrentRecordIdForAudit()
        {
            return !string.IsNullOrWhiteSpace(_loadedAccountId)
                ? _loadedAccountId
                : acc_ID?.Text?.Trim() ?? string.Empty;
        }

        protected override string BuildAuditOldValues()
        {
            return !string.IsNullOrWhiteSpace(_originalAuditSummary)
                ? _originalAuditSummary
                : base.BuildAuditOldValues();
        }

        protected override string BuildAuditNewValues()
        {
            return !string.IsNullOrWhiteSpace(_lastSavedAuditSummary)
                ? _lastSavedAuditSummary
                : base.BuildAuditNewValues();
        }

        protected override string GetAuditActionNotes(string actionType)
        {
            if (actionType == "UPDATE") return "تعديل بطاقة حساب في الدليل المحاسبي";
            if (actionType == "DELETE") return "حذف حساب من الدليل المحاسبي";
            return base.GetAuditActionNotes(actionType);
        }

        public override async void OnNew()
        {
            if (_isBusy) return;

            try
            {
                if (treeAccounts?.SelectedNode == null)
                {
                    MessageBox.Show("يرجى تحديد الحساب الأب من الشجرة أولاً لإضافة حساب فرعي.", "توجيه إجباري", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                await ReleaseActiveLockAsync();

                TreeNode selectedNode = treeAccounts.SelectedNode;
                int selectedNodeLevel = selectedNode.Level + 1;
                string parentIdValue = (selectedNodeLevel >= 5)
                    ? (selectedNode.Parent != null ? selectedNode.Parent.Tag.ToString().Trim() : parent_ID.Text.Trim())
                    : selectedNode.Tag.ToString().Trim();

                int calculatedLevel = (selectedNodeLevel >= 5) ? 5 : selectedNodeLevel + 1;

                _currentRowVersion = null;
                _originalAuditSummary = string.Empty;
                _lastSavedAuditSummary = string.Empty;

                parent_ID.TextChanged -= parent_ID_TextChanged;
                ClearFormFields(this);
                parent_ID.Text = parentIdValue;
                parent_ID.TextChanged += parent_ID_TextChanged;

                account_Level.Text = calculatedLevel.ToString();

                if (!string.IsNullOrWhiteSpace(parentIdValue))
                {
                    string nextId = await AccountRepository.GetNextAccountIDAsync(parentIdValue);
                    acc_ID.Text = nextId;
                    _autoGeneratedAccId = nextId;

                    // وراثة الطبيعة ونوع التقرير من الحساب الأب تلقائياً لتسريع الإدخال
                    AccountDetailsDto parentDto = await AccountRepository.GetAccountDetailsDtoAsync(parentIdValue);
                    if (parentDto != null)
                    {
                        if (acc_Nature != null && parentDto.AccNature.HasValue) acc_Nature.SelectedValue = parentDto.AccNature.Value;
                        if (report_Type != null && parentDto.ReportType.HasValue) report_Type.SelectedValue = parentDto.ReportType.Value;
                    }
                    else
                    {
                        if (acc_Nature != null && acc_Nature.Items.Count > 0) acc_Nature.SelectedIndex = 0;
                        if (report_Type != null && report_Type.Items.Count > 0) report_Type.SelectedIndex = 0;
                    }
                }

                if (acc_Type != null && acc_Type.Items.Count > 0) acc_Type.SelectedIndex = 0;
                if (is_Stopped != null) is_Stopped.Checked = false;

                ChangeFormMode(FormMode.New);

                if (CurrentAccountLevel == 4 || CurrentAccountLevel == 5)
                {
                    await تحميل_عملات_الحساب_بالجدول_Async(acc_ID.Text.Trim(), parentIdValue, CurrentAccountLevel);
                }
                else
                {
                    ClearCurrenciesGridSafe();
                }

                acc_Name.Focus();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AccountsForm.OnNew");
                MessageBox.Show("خطأ أثناء تهيئة حساب جديد: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override async void OnAddFrom()
        {
            if (_isBusy) return;

            try
            {
                if (string.IsNullOrWhiteSpace(_loadedAccountId))
                {
                    MessageBox.Show("يرجى اختيار الحساب المراد النسخ منه من الشجرة أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                await ReleaseActiveLockAsync();

                _currentRowVersion = null;
                _originalAuditSummary = string.Empty;
                _lastSavedAuditSummary = string.Empty;

                string nextId = await AccountRepository.GetNextAccountIDAsync(parent_ID.Text.Trim());
                acc_ID.Text = nextId;
                _autoGeneratedAccId = nextId;
                acc_Name.Text += " - نسخة";
                is_Stopped.Checked = false;

                if (txt_CreatedBy != null) txt_CreatedBy.Clear();
                if (txt_CreatedAt != null) txt_CreatedAt.Clear();
                if (txt_UpdatedBy != null) txt_UpdatedBy.Clear();
                if (txt_UpdatedAt != null) txt_UpdatedAt.Clear();

                // إلغاء تفعيل أي عملة موقوفة سيادياً في النسخة الجديدة
                if (dgv_currencies != null)
                {
                    _isUpdatingCurrencyGrid = true;
                    try
                    {
                        foreach (DataGridViewRow row in dgv_currencies.Rows)
                        {
                            if (row.IsNewRow) continue;
                            bool isGloballyActive = Convert.ToBoolean(row.Tag ?? true);
                            if (!isGloballyActive)
                            {
                                row.Cells[0].Value = false;
                                row.Cells[2].Value = false;
                                row.Cells[3].Value = false;
                            }
                        }
                    }
                    finally
                    {
                        _isUpdatingCurrencyGrid = false;
                    }
                }

                ChangeFormMode(FormMode.New);
                acc_Name.Focus();
                acc_Name.SelectAll();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AccountsForm.OnAddFrom");
                MessageBox.Show("خطأ أثناء نسخ الحساب: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public override async void OnEdit()
        {
            if (_isBusy) return;

            try
            {
                if (string.IsNullOrWhiteSpace(_loadedAccountId) || CurrentMode == FormMode.New)
                {
                    MessageBox.Show("يرجى اختيار الحساب المراد تعديله من الشجرة أو عبر البحث أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // الطبقة الأولى: حجز القفل الحصري عبر RecordLockService
                if (!await TryAcquireEditLockAsync())
                    return;

                // الطبقة الثانية: فحص حي للوجود ونسخة RowVersion بعد تأمين القفل
                var state = await AccountRepository.GetAccountConcurrencyStateAsync(_loadedAccountId);
                if (!state.Exists)
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show(
                        "لا يمكن التعديل: تم حذف هذا الحساب مسبقاً من شاشة أخرى أو من قِبل مستخدم آخر.\nسيتم تحديث الشجرة وإرجاع الشاشة لوضع العرض.",
                        "حساب محذوف",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    await OnAfterDeleteAsync();
                    return;
                }

                if (!AccountRepository.AreRowVersionsEqual(_currentRowVersion, state.RowVersion))
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show(
                        "تنبيه تزامن: تم تعديل بيانات هذا الحساب من قِبل مستخدم آخر أثناء استعراضك له.\nتم تحديث الشاشة بأحدث بيانات محفوظة؛ يرجى مراجعتها ثم النقر على «تعديل» مجدداً.",
                        "تحديث البيانات",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    await LoadAccountDetailsDataAsync(_loadedAccountId);
                    return;
                }

                ChangeFormMode(FormMode.Edit);
                acc_Name.Focus();
            }
            catch (Exception ex)
            {
                await ReleaseActiveLockAsync();
                GlobalExceptionHandler.LogError(ex, "AccountsForm.OnEdit");
                MessageBox.Show("خطأ أثناء التحقق من حالة الحساب قبل التعديل: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public override async void OnSearch()
        {
            if (_isBusy) return;

            try
            {
                using (var search = new UniversalSearchForm("بحث في الدليل المحاسبي", AccountRepository.GetAccountSearchQuery()))
                {
                    if (search.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(search.المعرف_المختار))
                    {
                        await LoadAccountDetailsDataAsync(search.المعرف_المختار.Trim());
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AccountsForm.OnSearch");
                MessageBox.Show("خطأ أثناء البحث في الدليل المحاسبي: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public override async void OnCancel()
        {
            try
            {
                if (MessageBox.Show(
                    "هل أنت متأكد من التراجع وإلغاء التعديلات الحالية؟",
                    "تنبيه التراجع",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                {
                    return;
                }

                await ReleaseActiveLockAsync();

                if (!string.IsNullOrWhiteSpace(_loadedAccountId))
                {
                    await LoadAccountDetailsDataAsync(_loadedAccountId);
                }
                else
                {
                    ResetToViewMode();
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AccountsForm.OnCancel");
                MessageBox.Show("حدث خطأ أثناء التراجع: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override bool ValidateFields(Control parent)
        {
            this.Validate();
            if (dgv_currencies != null) dgv_currencies.EndEdit();

            if (string.IsNullOrWhiteSpace(acc_ID?.Text) || string.IsNullOrWhiteSpace(acc_Name?.Text))
            {
                MessageBox.Show("يرجى ملء رقم الحساب واسم الحساب قبل الحفظ.", "تحقق أمني", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (CurrentAccountLevel == 4 || CurrentAccountLevel == 5)
            {
                bool hasActiveCurrency = false;
                bool hasDefaultCurrency = false;

                foreach (DataGridViewRow row in dgv_currencies.Rows)
                {
                    if (row.IsNewRow) continue;

                    bool act = Convert.ToBoolean(row.Cells[0].Value ?? false);
                    bool isDef = Convert.ToBoolean(row.Cells[2].Value ?? false);
                    bool frz = Convert.ToBoolean(row.Cells[3].Value ?? false);

                    if (isDef && frz)
                    {
                        MessageBox.Show("منع الحفظ: تناقض منطقي في العملة؛ لا يمكن أن تكون «افتراضية» و«مجمدة» معاً.", "خطأ منطقي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }

                    if (isDef && !act)
                    {
                        MessageBox.Show("منع الحفظ: يجب أن تكون العملة الافتراضية مفعّلة للحساب.", "خطأ منطقي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }

                    if (act)
                    {
                        hasActiveCurrency = true;
                        if (isDef) hasDefaultCurrency = true;
                    }
                }

                if (!hasActiveCurrency || !hasDefaultCurrency)
                {
                    MessageBox.Show("يرجى تفعيل عملة واحدة على الأقل وتحديد العملة الافتراضية للحساب.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }

            return true;
        }

        protected override async Task<bool> ExecuteSaveToDatabaseAsync(SqlTransaction trans)
        {
            this.Validate();
            if (dgv_currencies != null) dgv_currencies.EndEdit();

            try
            {
                AccountSaveModel model = BuildModelFromForm();
                bool allowAutoNext = (CurrentMode == FormMode.New) &&
                                     !string.IsNullOrWhiteSpace(_autoGeneratedAccId) &&
                                     string.Equals(model.AccId, _autoGeneratedAccId, StringComparison.OrdinalIgnoreCase);

                string savedAccId = await AccountRepository.SaveAccountAsync(model, CurrentMode, allowAutoNext, trans);
                model.AccId = savedAccId;

                if (acc_ID != null && acc_ID.Text != savedAccId)
                    acc_ID.Text = savedAccId;

                _loadedAccountId = savedAccId;
                _autoGeneratedAccId = string.Empty;
                _lastSavedAuditSummary = AccountRepository.BuildAccountAuditSummary(model);
                return true;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "حماية الدليل المحاسبي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في عملية حفظ الحساب: {ex.Message}");
            }
        }

        protected override async Task<bool> ValidateDependenciesBeforeDeleteAsync()
        {
            if (string.IsNullOrWhiteSpace(_loadedAccountId))
            {
                MessageBox.Show("يرجى استعراض الحساب المراد حذفه أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            var state = await AccountRepository.GetAccountConcurrencyStateAsync(_loadedAccountId);
            if (!state.Exists)
            {
                MessageBox.Show(
                    "تم حذف هذا الحساب مسبقاً من شاشة أخرى أو من قِبل مستخدم آخر.\nسيتم تحديث الشجرة وإرجاع الشاشة لوضع العرض.",
                    "حساب محذوف",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                await OnAfterDeleteAsync();
                return false;
            }

            var check = await AccountRepository.CheckAccountDeleteDependenciesAsync(_loadedAccountId);
            if (!check.CanDelete)
            {
                MessageBox.Show(check.BlockingReason, "ارتباط مالي / مرجعي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            return true;
        }

        protected override async Task<bool> ExecuteDeleteFromDatabaseAsync(SqlTransaction trans)
        {
            if (string.IsNullOrWhiteSpace(_loadedAccountId) || CurrentMode == FormMode.New)
            {
                MessageBox.Show("لا يوجد حساب محفوظ للحذف.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                await AccountRepository.DeleteAccountInTransactionAsync(_loadedAccountId, trans);
                return true;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "حماية الدليل المحاسبي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
        }

        protected override async Task OnAfterDeleteAsync()
        {
            await ReleaseActiveLockAsync();
            ResetToViewMode();
            await BuildAccountsTreeStructureAsync();
        }

        private async void parent_ID_TextChanged(object sender, EventArgs e)
        {
            if (CurrentMode != FormMode.New || string.IsNullOrWhiteSpace(parent_ID?.Text)) return;

            try
            {
                string pId = parent_ID.Text.Trim();
                int parentLevel = await AccountRepository.GetAccountLevelAsync(pId);
                if (parentLevel > 0 && parentLevel < 5)
                {
                    int calculatedLevel = parentLevel + 1;
                    account_Level.Text = calculatedLevel.ToString();

                    if (calculatedLevel == 4 || calculatedLevel == 5)
                    {
                        dgv_currencies.ReadOnly = false;
                        await تحميل_عملات_الحساب_بالجدول_Async(acc_ID.Text.Trim(), pId, calculatedLevel);
                    }
                    else
                    {
                        dgv_currencies.ReadOnly = true;
                        ClearCurrenciesGridSafe();
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AccountsForm.parent_ID_TextChanged");
            }
        }

        private void btnCollapseAll_Click(object sender, EventArgs e)
        {
            if (treeAccounts != null) treeAccounts.CollapseAll();
        }

        private void btnExpandAll_Click(object sender, EventArgs e)
        {
            if (treeAccounts != null) treeAccounts.ExpandAll();
        }

        private async void Refresh_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;
            await BuildAccountsTreeStructureAsync(_loadedAccountId);
        }

        #endregion
    }
}
