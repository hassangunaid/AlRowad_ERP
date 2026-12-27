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
    public partial class Items
    {
        #region العمليات السيادية (CRUD) والقفل والتدقيق المركزي

        private ItemSaveModel BuildModelFromForm()
        {
            decimal.TryParse(default_PriceTextBox?.Text?.Trim(), out decimal defPrice);
            int baseUnitId = GetSelectedBaseUnitId();

            var model = new ItemSaveModel
            {
                ItemId = _loadedItemId,
                ItemName = item_NameTextBox?.Text?.Trim() ?? string.Empty,
                BaseUnitId = baseUnitId,
                BaseUnitName = cmb_BaseUnit?.Text?.Trim() ?? string.Empty,
                DefaultPrice = defPrice,
                UserId = GetEffectiveUserId(),
                RowVersion = _currentRowVersion
            };

            if (dgv_ItemUnits != null)
            {
                foreach (DataGridViewRow row in dgv_ItemUnits.Rows)
                {
                    if (row.IsNewRow) continue;
                    int uId = GetRowUnitId(row);
                    if (uId <= 0) continue;

                    decimal.TryParse(row.Cells["Conversion_Factor"]?.Value?.ToString(), out decimal factor);
                    decimal.TryParse(row.Cells["Sales_Price"]?.Value?.ToString(), out decimal salePrice);
                    string barcode = row.Cells["Barcode"]?.Value?.ToString()?.Trim() ?? string.Empty;
                    bool defSale = row.Cells["Is_Default_Sale"]?.Value != null && Convert.ToBoolean(row.Cells["Is_Default_Sale"].Value);
                    bool defPur = row.Cells["Is_Default_Purchase"]?.Value != null && Convert.ToBoolean(row.Cells["Is_Default_Purchase"].Value);

                    // عمود «ايقاف» في الواجهة: مؤشّر = موقوف (IsActive = false)، غير مؤشّر = نشط (IsActive = true)
                    bool isStopped = row.Cells["Is_Active"]?.Value != null && Convert.ToBoolean(row.Cells["Is_Active"].Value);

                    model.Units.Add(new ItemUnitModel
                    {
                        UnitId = uId,
                        UnitName = row.Cells["Unit_Name"]?.Value?.ToString()?.Trim() ?? string.Empty,
                        ConversionFactor = (uId == baseUnitId) ? 1m : factor,
                        Barcode = barcode,
                        SalesPrice = salePrice,
                        IsDefaultSale = defSale,
                        IsDefaultPurchase = defPur,
                        IsActive = !isStopped
                    });
                }
            }

            return model;
        }

        protected override string GetCurrentRecordIdForLock()
        {
            return _loadedItemId > 0 ? _loadedItemId.ToString() : string.Empty;
        }

        protected override string GetCurrentRecordIdForAudit()
        {
            return _loadedItemId > 0 ? _loadedItemId.ToString() : string.Empty;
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
            if (actionType == "UPDATE") return "تعديل بطاقة صنف وعبواته";
            if (actionType == "DELETE") return "حذف بطاقة صنف وإيقاف عبواته";
            return base.GetAuditActionNotes(actionType);
        }

        public override async void OnSearch()
        {
            if (_isBusy) return;

            try
            {
                using (var search = new UniversalSearchForm("بحث في دليل الأصناف (F9)", _itemRepo.GetItemsSearchQuery()))
                {
                    if (search.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(search.المعرف_المختار))
                    {
                        await LoadSingleItemDataAsync(Convert.ToInt32(search.المعرف_المختار));
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Items.OnSearch");
                MessageBox.Show("حدث خطأ أثناء فتح نافذة البحث: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public override async void OnNew()
        {
            if (_isBusy) return;

            try
            {
                await ReleaseActiveLockAsync();

                _loadedItemId = 0;
                _currentRowVersion = null;
                _originalAuditSummary = string.Empty;
                _lastSavedAuditSummary = string.Empty;

                _isLoadingItemData = true;
                try
                {
                    ClearFormFields(this);
                    item_IDTextBox.Text = "تلقائي";
                    default_PriceTextBox.Text = "0.00";

                    if (cmb_BaseUnit != null) cmb_BaseUnit.SelectedIndex = -1;
                    if (dgv_ItemUnits != null) dgv_ItemUnits.Rows.Clear();
                }
                finally
                {
                    _isLoadingItemData = false;
                }

                ChangeFormMode(FormMode.New);
                item_NameTextBox.Focus();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Items.OnNew");
                MessageBox.Show("حدث خطأ أثناء تهيئة صنف جديد: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override async void OnAddFrom()
        {
            if (_isBusy) return;

            try
            {
                if (_loadedItemId <= 0)
                {
                    MessageBox.Show("يرجى استعراض الصنف المراد النسخ منه أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                await ReleaseActiveLockAsync();

                _loadedItemId = 0;
                _currentRowVersion = null;
                _originalAuditSummary = string.Empty;
                _lastSavedAuditSummary = string.Empty;

                item_IDTextBox.Text = "تلقائي";
                item_NameTextBox.Text = (item_NameTextBox.Text?.Trim() ?? string.Empty) + " - نسخة";

                if (txt_CreatedBy != null) txt_CreatedBy.Clear();
                if (txt_CreatedAt != null) txt_CreatedAt.Clear();
                if (txt_UpdatedBy != null) txt_UpdatedBy.Clear();
                if (txt_UpdatedAt != null) txt_UpdatedAt.Clear();

                // تفريغ الباركود في النسخة الجديدة لمنع تضارب الباركود مع الصنف الأصلي
                if (dgv_ItemUnits != null)
                {
                    foreach (DataGridViewRow row in dgv_ItemUnits.Rows)
                    {
                        if (!row.IsNewRow) row.Cells["Barcode"].Value = string.Empty;
                    }
                }

                ChangeFormMode(FormMode.New);
                item_NameTextBox.Focus();
                item_NameTextBox.SelectAll();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Items.OnAddFrom");
                MessageBox.Show("حدث خطأ أثناء نسخ بيانات الصنف: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public override async void OnEdit()
        {
            if (_isBusy) return;

            try
            {
                if (_loadedItemId <= 0 || CurrentMode == FormMode.New)
                {
                    MessageBox.Show("يرجى استعراض صنف محفوظ للتعديل أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // الطبقة الأولى: حجز القفل الحصري عبر RecordLockService
                if (!await TryAcquireEditLockAsync())
                    return;

                // الطبقة الثانية: فحص حي للوجود ونسخة RowVersion بعد تأمين القفل
                var state = await _itemRepo.GetItemConcurrencyStateAsync(_loadedItemId);
                if (!state.Exists)
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show(
                        "لا يمكن التعديل: تم حذف هذا الصنف مسبقاً من شاشة أخرى أو من قِبل مستخدم آخر.\nسيتم إرجاع الشاشة لوضع العرض.",
                        "صنف محذوف",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    await OnAfterDeleteAsync();
                    return;
                }

                if (!ItemRepository.AreRowVersionsEqual(_currentRowVersion, state.RowVersion))
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show(
                        "تنبيه تزامن: تم تعديل هذا الصنف من قِبل مستخدم آخر أثناء استعراضك له.\nتم تحديث الشاشة بأحدث بيانات محفوظة؛ يرجى مراجعتها ثم النقر على «تعديل» مجدداً.",
                        "تحديث البيانات",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    await LoadSingleItemDataAsync(_loadedItemId);
                    return;
                }

                ChangeFormMode(FormMode.Edit);
                item_NameTextBox.Focus();
            }
            catch (Exception ex)
            {
                await ReleaseActiveLockAsync();
                GlobalExceptionHandler.LogError(ex, "Items.OnEdit");
                MessageBox.Show("خطأ أثناء التحقق من حالة الصنف قبل التعديل: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

                if (_loadedItemId > 0)
                    await LoadSingleItemDataAsync(_loadedItemId);
                else
                    ResetToViewMode();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Items.OnCancel");
                MessageBox.Show("حدث خطأ أثناء التراجع: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override bool ValidateFields(Control parent)
        {
            this.Validate();
            if (dgv_ItemUnits != null) dgv_ItemUnits.EndEdit();

            if (string.IsNullOrWhiteSpace(item_NameTextBox?.Text))
            {
                MessageBox.Show("يجب إدخال اسم الصنف.", "تحقق أمني", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                item_NameTextBox?.Focus();
                return false;
            }

            if (GetSelectedBaseUnitId() <= 0)
            {
                MessageBox.Show("يجب اختيار الوحدة الأساسية للصنف.", "تحقق أمني", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmb_BaseUnit?.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(default_PriceTextBox?.Text) &&
                (!decimal.TryParse(default_PriceTextBox.Text.Trim(), out decimal defPrice) || defPrice < 0m))
            {
                MessageBox.Show("يجب إدخال سعر افتراضي صحيح غير سالب.", "تحقق أمني", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                default_PriceTextBox?.Focus();
                return false;
            }

            return true;
        }

        protected override async Task<bool> ExecuteSaveToDatabaseAsync(SqlTransaction transaction)
        {
            this.Validate();
            if (dgv_ItemUnits != null) dgv_ItemUnits.EndEdit();

            int baseUnitId = GetSelectedBaseUnitId();
            string baseUnitName = cmb_BaseUnit?.Text?.Trim() ?? string.Empty;
            decimal.TryParse(default_PriceTextBox?.Text?.Trim(), out decimal defaultPrice);

            var seenUnits = new HashSet<int>();
            var unitsList = new List<ItemUnitModel>();
            bool hasBaseUnitRow = false;
            decimal? previousSubUnitFactor = null;
            bool hasAssignedDefaultSale = false;
            bool hasAssignedDefaultPurchase = false;

            if (dgv_ItemUnits != null)
            {
                foreach (DataGridViewRow row in dgv_ItemUnits.Rows)
                {
                    if (row.IsNewRow) continue;

                    int uId = GetRowUnitId(row);
                    string unitName = row.Cells["Unit_Name"]?.Value?.ToString()?.Trim() ?? string.Empty;
                    string barcode = row.Cells["Barcode"]?.Value?.ToString()?.Trim() ?? string.Empty;
                    decimal.TryParse(row.Cells["Conversion_Factor"]?.Value?.ToString(), out decimal factor);
                    decimal.TryParse(row.Cells["Sales_Price"]?.Value?.ToString(), out decimal salePrice);

                    if (uId <= 0)
                    {
                        if (!string.IsNullOrWhiteSpace(unitName) || !string.IsNullOrWhiteSpace(barcode) || factor > 0m || salePrice > 0m)
                        {
                            MessageBox.Show("يوجد سطر في جدول العبوات يحتوي على بيانات دون اختيار وحدة صحيحة (اضغط F9 أو احذف السطر).", "منع الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return false;
                        }
                        continue;
                    }

                    if (!seenUnits.Add(uId))
                    {
                        MessageBox.Show("لا يمكن تكرار نفس الوحدة لنفس الصنف داخل جدول العبوات.", "منع التكرار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    if (factor <= 0m)
                    {
                        MessageBox.Show($"يجب أن يكون معامل التحويل للوحدة [{unitName}] أكبر من الصفر.", "تحقق من المعامل", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    if (salePrice < 0m)
                    {
                        MessageBox.Show($"لا يمكن أن يكون سعر البيع للوحدة [{unitName}] قيمة سالبة.", "تحقق من السعر", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    bool isBaseRow = (uId == baseUnitId);
                    if (isBaseRow)
                    {
                        hasBaseUnitRow = true;
                        factor = 1m;
                    }
                    else
                    {
                        if (factor == 1m)
                        {
                            MessageBox.Show("معامل التحويل (1) مخصص للوحدة الرئيسية فقط ولا يجوز إعطاؤه لوحدة أخرى.", "تحقق من المعامل", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }

                        if (previousSubUnitFactor.HasValue && factor < previousSubUnitFactor.Value)
                        {
                            MessageBox.Show("لا يمكن أن يكون معامل التحويل لوحدة أقل من معامل الوحدة السابقة لها.", "تحقق من المعامل", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return false;
                        }
                        previousSubUnitFactor = factor;
                    }

                    bool defSale = row.Cells["Is_Default_Sale"]?.Value != null && Convert.ToBoolean(row.Cells["Is_Default_Sale"].Value);
                    bool defPur = row.Cells["Is_Default_Purchase"]?.Value != null && Convert.ToBoolean(row.Cells["Is_Default_Purchase"].Value);
                    bool isStopped = row.Cells["Is_Active"]?.Value != null && Convert.ToBoolean(row.Cells["Is_Active"].Value);

                    if (defSale)
                    {
                        if (hasAssignedDefaultSale) defSale = false;
                        else hasAssignedDefaultSale = true;
                    }

                    if (defPur)
                    {
                        if (hasAssignedDefaultPurchase) defPur = false;
                        else hasAssignedDefaultPurchase = true;
                    }

                    unitsList.Add(new ItemUnitModel
                    {
                        UnitId = uId,
                        UnitName = unitName,
                        ConversionFactor = factor,
                        Barcode = barcode,
                        SalesPrice = salePrice,
                        IsDefaultSale = defSale,
                        IsDefaultPurchase = defPur,
                        IsActive = !isStopped // عكس «ايقاف» إلى Is_Active الحقيقي في قاعدة البيانات
                    });
                }
            }

            if (!hasBaseUnitRow)
            {
                unitsList.Insert(0, new ItemUnitModel
                {
                    UnitId = baseUnitId,
                    UnitName = baseUnitName,
                    ConversionFactor = 1m,
                    Barcode = string.Empty,
                    SalesPrice = defaultPrice,
                    IsDefaultSale = !hasAssignedDefaultSale,
                    IsDefaultPurchase = !hasAssignedDefaultPurchase,
                    IsActive = true
                });
            }

            var model = new ItemSaveModel
            {
                ItemId = _loadedItemId,
                ItemName = item_NameTextBox.Text.Trim(),
                BaseUnitId = baseUnitId,
                BaseUnitName = baseUnitName,
                DefaultPrice = defaultPrice,
                UserId = GetEffectiveUserId(),
                RowVersion = _currentRowVersion,
                Units = unitsList
            };

            try
            {
                bool isNew = (CurrentMode == FormMode.New);
                int savedId = await _itemRepo.SaveItemWithUnitsTransactionAsync(model, isNew, transaction);

                if (savedId > 0)
                {
                    _loadedItemId = savedId;
                    model.ItemId = savedId;
                    item_IDTextBox.Text = savedId.ToString();
                    _lastSavedAuditSummary = ItemRepository.BuildItemAuditSummary(model);
                    return true;
                }
                return false;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "حماية دليل الأصناف", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"حدث خطأ أثناء حفظ الصنف: {ex.Message}");
            }
        }

        protected override async Task<bool> ValidateDependenciesBeforeDeleteAsync()
        {
            if (_loadedItemId <= 0)
            {
                MessageBox.Show("يرجى استعراض الصنف المراد حذفه أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            var state = await _itemRepo.GetItemConcurrencyStateAsync(_loadedItemId);
            if (!state.Exists)
            {
                MessageBox.Show(
                    "تم حذف هذا الصنف مسبقاً من شاشة أخرى أو من قِبل مستخدم آخر.\nسيتم إرجاع الشاشة لوضع العرض.",
                    "صنف محذوف",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                await OnAfterDeleteAsync();
                return false;
            }

            var check = await _itemRepo.CheckItemDeleteDependenciesAsync(_loadedItemId);
            if (!check.CanDelete)
            {
                MessageBox.Show(check.BlockingReason, "ارتباط مخزني / مرجعي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            return true;
        }

        protected override async Task<bool> ExecuteDeleteFromDatabaseAsync(SqlTransaction transaction)
        {
            if (_loadedItemId <= 0 || CurrentMode == FormMode.New)
            {
                MessageBox.Show("لا يوجد صنف محفوظ للحذف.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                return await _itemRepo.DeleteItemAsync(_loadedItemId, GetEffectiveUserId(), transaction);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "حماية دليل الأصناف", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
        }

        protected override async Task OnAfterDeleteAsync()
        {
            await ReleaseActiveLockAsync();
            ResetToViewMode();
        }

        protected override async void RefreshData()
        {
            try
            {
                if (_loadedItemId > 0)
                    await LoadSingleItemDataAsync(_loadedItemId);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Items.RefreshData");
                MessageBox.Show("تعذر تحديث بيانات الصنف: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        #endregion
    }
}
