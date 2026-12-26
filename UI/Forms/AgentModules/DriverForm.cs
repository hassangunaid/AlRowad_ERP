using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data;
using AlRowad_ERP.HelpForms;
using AlRowad_ERP.Models;
using AlRowad_ERP.UI.Base;
using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

using AlRowad_ERP.Core.Security;

namespace AlRowad_ERP.Forms
{
    [ScreenPermission("نظام إدارة الوكلاء", "بيانات السائقين", SortOrder = 420)]
    public partial class DriverForm : BaseEntryForm
    {
        private readonly DriverRepository _driverRepo;

        private int _loadedDriverId = 0;
        private string _loadedStateSignature = string.Empty;
        private string _originalAuditSummary = string.Empty;
        private string _lastSavedAuditSummary = string.Empty;
        private bool _isBusy = false;

        private bool IsInDesignMode =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode;

        public DriverForm()
        {
            InitializeComponent();

            PrimaryIdFieldName = "txt_Driver_ID";
            MainTableName = SystemConstants.Tables.Drivers;
            _driverRepo = new DriverRepository();

            ConfigureFieldLimitsAndTabOrder();

            this.Load -= DriverForm_Load;
            this.Load += DriverForm_Load;
        }

        private void ConfigureFieldLimitsAndTabOrder()
        {
            if (label5 != null) label5.Text = "رقم الرخصة";

            if (txt_Driver_Name != null) { txt_Driver_Name.MaxLength = 150; txt_Driver_Name.TabIndex = 1; }
            if (txt_Phone_Number != null) { txt_Phone_Number.MaxLength = 50; txt_Phone_Number.TabIndex = 2; }
            if (txt_Vehicle_Type != null) { txt_Vehicle_Type.MaxLength = 100; txt_Vehicle_Type.TabIndex = 3; }
            if (txt_License_Number != null) { txt_License_Number.MaxLength = 50; txt_License_Number.TabIndex = 4; }
            if (txt_Notes != null) { txt_Notes.MaxLength = 300; txt_Notes.TabIndex = 5; }
            if (txt_Driver_ID != null) txt_Driver_ID.TabStop = false;
        }

        private void DriverForm_Load(object sender, EventArgs e)
        {
            if (IsInDesignMode) return;

            try
            {
                ChangeFormMode(FormMode.View);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "DriverForm_Load");
                MessageBox.Show($"خطأ أثناء تهيئة شاشة السائقين: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region إدارة الحالة وجلب البيانات

        protected override void LockControls(Control parent, bool isReadOnly)
        {
            base.LockControls(parent, isReadOnly);
            if (txt_Driver_ID != null) txt_Driver_ID.ReadOnly = true;
        }

        private void ResetToViewMode()
        {
            _loadedDriverId = 0;
            _loadedStateSignature = string.Empty;
            _originalAuditSummary = string.Empty;
            _lastSavedAuditSummary = string.Empty;

            ClearFormFields(this);
            ChangeFormMode(FormMode.View);
        }

        private async Task LoadDriverDataAsync(int driverId)
        {
            if (driverId <= 0) return;

            _isBusy = true;
            try
            {
                DataTable dt = await _driverRepo.GetDriverAsync(driverId);
                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "هذا السائق لم يعد موجوداً في قاعدة البيانات (ربما تم حذفه من شاشة أخرى).\nسيتم إرجاع الشاشة لوضع العرض.",
                        "سجل محذوف",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    await OnAfterDeleteAsync();
                    return;
                }

                DataRow row = dt.Rows[0];
                _loadedDriverId = Convert.ToInt32(row[SystemConstants.Columns.Driver_ID]);
                _loadedStateSignature = DriverRepository.BuildStateSignatureFromRow(row);

                txt_Driver_ID.Text = _loadedDriverId.ToString();
                txt_Driver_Name.Text = row[SystemConstants.Columns.Driver_Name] != DBNull.Value ? row[SystemConstants.Columns.Driver_Name].ToString() : string.Empty;
                txt_Phone_Number.Text = row[SystemConstants.Columns.Phone_Number] != DBNull.Value ? row[SystemConstants.Columns.Phone_Number].ToString() : string.Empty;
                txt_License_Number.Text = row[SystemConstants.Columns.License_Number] != DBNull.Value ? row[SystemConstants.Columns.License_Number].ToString() : string.Empty;
                txt_Vehicle_Type.Text = row[SystemConstants.Columns.Vehicle_Type] != DBNull.Value ? row[SystemConstants.Columns.Vehicle_Type].ToString() : string.Empty;
                txt_Notes.Text = row[SystemConstants.Columns.Notes] != DBNull.Value ? row[SystemConstants.Columns.Notes].ToString() : string.Empty;

                _originalAuditSummary = DriverRepository.BuildDriverAuditSummary(BuildModelFromForm());
                _lastSavedAuditSummary = string.Empty;

                ChangeFormMode(FormMode.RecordSelected);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "DriverForm.LoadDriverDataAsync");
                MessageBox.Show($"تعذّر تحميل بيانات السائق: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isBusy = false;
            }
        }

        protected override async void RefreshData()
        {
            try
            {
                await ReleaseActiveLockAsync();
                if (_loadedDriverId > 0)
                    await LoadDriverDataAsync(_loadedDriverId);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "DriverForm.RefreshData");
            }
        }

        private DriverSaveModel BuildModelFromForm()
        {
            return new DriverSaveModel
            {
                DriverId = _loadedDriverId,
                DriverName = txt_Driver_Name?.Text?.Trim() ?? string.Empty,
                PhoneNumber = txt_Phone_Number?.Text?.Trim() ?? string.Empty,
                LicenseNumber = txt_License_Number?.Text?.Trim() ?? string.Empty,
                VehicleType = txt_Vehicle_Type?.Text?.Trim() ?? string.Empty,
                Notes = txt_Notes?.Text?.Trim() ?? string.Empty,
                UserId = GetEffectiveUserId(),
                ExpectedStateSignature = _loadedStateSignature
            };
        }

        #endregion

        #region العمليات السيادية (CRUD) والقفل النشط والتدقيق المركزي

        protected override string GetCurrentRecordIdForLock()
        {
            return _loadedDriverId > 0 ? _loadedDriverId.ToString() : string.Empty;
        }

        protected override string GetCurrentRecordIdForAudit()
        {
            return _loadedDriverId > 0 ? _loadedDriverId.ToString() : string.Empty;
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
            if (actionType == "UPDATE") return "تعديل بطاقة سائق";
            if (actionType == "DELETE") return "حذف منطقي لبطاقة سائق";
            return base.GetAuditActionNotes(actionType);
        }

        public override async void OnNew()
        {
            if (_isBusy) return;

            try
            {
                await ReleaseActiveLockAsync();

                _loadedDriverId = 0;
                _loadedStateSignature = string.Empty;
                _originalAuditSummary = string.Empty;
                _lastSavedAuditSummary = string.Empty;

                base.OnNew();
                txt_Driver_ID.Text = "تلقائي";
                txt_Driver_Name?.Focus();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "DriverForm.OnNew");
            }
        }

        protected override async void OnAddFrom()
        {
            if (_isBusy) return;

            try
            {
                if (_loadedDriverId <= 0)
                {
                    MessageBox.Show("يرجى استعراض بطاقة السائق المراد النسخ منها أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                await ReleaseActiveLockAsync();

                _loadedDriverId = 0;
                _loadedStateSignature = string.Empty;
                _originalAuditSummary = string.Empty;
                _lastSavedAuditSummary = string.Empty;

                txt_Driver_ID.Text = "تلقائي";
                txt_Driver_Name.Text = (txt_Driver_Name.Text?.Trim() ?? string.Empty) + " - نسخة";
                txt_License_Number?.Clear();

                ChangeFormMode(FormMode.New);
                txt_Driver_Name?.Focus();
                txt_Driver_Name?.SelectAll();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "DriverForm.OnAddFrom");
                MessageBox.Show($"تعذّر نسخ بطاقة السائق: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public override async void OnEdit()
        {
            if (_isBusy) return;

            try
            {
                if (_loadedDriverId <= 0 || CurrentMode == FormMode.New)
                {
                    MessageBox.Show("يرجى استعراض السائق المراد تعديله عبر شاشة البحث أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // الطبقة الأولى: حجز القفل الحصري عبر RecordLockService
                if (!await TryAcquireEditLockAsync())
                    return;

                // الطبقة الثانية: فحص حي للوجود وبصمة الحالة بعد تأمين القفل
                var state = await _driverRepo.GetDriverConcurrencyStateAsync(_loadedDriverId);
                if (!state.Exists)
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show(
                        "لا يمكن التعديل: تم حذف هذا السائق مسبقاً من شاشة أخرى أو من قِبل مستخدم آخر.\nسيتم إرجاع الشاشة لوضع العرض.",
                        "سجل محذوف",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    await OnAfterDeleteAsync();
                    return;
                }

                if (!string.Equals(state.StateSignature, _loadedStateSignature, StringComparison.Ordinal))
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show(
                        "تنبيه تزامن: تم تعديل بيانات هذا السائق من قِبل مستخدم آخر أثناء استعراضك لها.\nتم تحديث الشاشة بأحدث بيانات محفوظة؛ يرجى مراجعتها ثم النقر على «تعديل» مجدداً.",
                        "تحديث البيانات",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    await LoadDriverDataAsync(_loadedDriverId);
                    return;
                }

                ChangeFormMode(FormMode.Edit);
                txt_Driver_Name?.Focus();
            }
            catch (Exception ex)
            {
                await ReleaseActiveLockAsync();
                GlobalExceptionHandler.LogError(ex, "DriverForm.OnEdit");
                MessageBox.Show($"خطأ أثناء التحقق من حالة السائق قبل التعديل: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public override async void OnCancel()
        {
            try
            {
                if (MessageBox.Show(
                    "هل أنت متأكد من التراجع وإلغاء التعديلات الحالية؟",
                    "تأكيد التراجع",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                {
                    return;
                }

                await ReleaseActiveLockAsync();

                if (_loadedDriverId > 0)
                    await LoadDriverDataAsync(_loadedDriverId);
                else
                    ResetToViewMode();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "DriverForm.OnCancel");
                MessageBox.Show($"حدث خطأ أثناء التراجع: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override bool ValidateFields(Control parent)
        {
            this.Validate();

            if (string.IsNullOrWhiteSpace(txt_Driver_Name?.Text))
            {
                MessageBox.Show("يجب إدخال اسم السائق.", "منع الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_Driver_Name?.Focus();
                return false;
            }

            return true;
        }

        protected override async Task<bool> ExecuteSaveToDatabaseAsync(SqlTransaction trans)
        {
            this.Validate();

            try
            {
                bool isNew = (CurrentMode == FormMode.New);
                DriverSaveModel model = BuildModelFromForm();

                int savedId = await _driverRepo.SaveDriverAsync(model, isNew, trans);
                if (savedId > 0)
                {
                    _loadedDriverId = savedId;
                    model.DriverId = savedId;
                    txt_Driver_ID.Text = savedId.ToString();
                    _lastSavedAuditSummary = DriverRepository.BuildDriverAuditSummary(model);
                    return true;
                }
                return false;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "حماية بيانات السائقين", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ أثناء حفظ بيانات السائق: {ex.Message}");
            }
        }

        protected override async Task<bool> ValidateDependenciesBeforeDeleteAsync()
        {
            if (_loadedDriverId <= 0)
            {
                MessageBox.Show("يرجى استعراض السائق المراد حذفه أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            var state = await _driverRepo.GetDriverConcurrencyStateAsync(_loadedDriverId);
            if (!state.Exists)
            {
                MessageBox.Show(
                    "تم حذف هذا السائق مسبقاً من شاشة أخرى أو من قِبل مستخدم آخر.\nسيتم إرجاع الشاشة لوضع العرض.",
                    "سجل محذوف",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                await OnAfterDeleteAsync();
                return false;
            }

            return true;
        }

        protected override async Task<bool> ExecuteDeleteFromDatabaseAsync(SqlTransaction trans)
        {
            if (_loadedDriverId <= 0 || CurrentMode == FormMode.New)
            {
                MessageBox.Show("لا يوجد سائق محفوظ للحذف.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                return await _driverRepo.ExecuteDeleteAsync(_loadedDriverId, GetEffectiveUserId(), trans);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "حماية بيانات السائقين", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
        }

        protected override async Task OnAfterDeleteAsync()
        {
            await ReleaseActiveLockAsync();
            ResetToViewMode();
        }

        public override async void OnSearch()
        {
            if (_isBusy) return;

            try
            {
                using (var search = new UniversalSearchForm("بحث عن السائقين (F9)", _driverRepo.GetSearchQuery()))
                {
                    if (search.ShowDialog(this) == DialogResult.OK &&
                        int.TryParse(search.المعرف_المختار, out int selectedId))
                    {
                        await LoadDriverDataAsync(selectedId);
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "DriverForm.OnSearch");
                MessageBox.Show($"حدث خطأ أثناء البحث عن السائقين: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
    }
}   