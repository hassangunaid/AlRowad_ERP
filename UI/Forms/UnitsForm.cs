using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data;
using AlRowad_ERP.HelpForms;
using AlRowad_ERP.Models;
using AlRowad_ERP.UI.Base;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

using AlRowad_ERP.Core.Security;

namespace AlRowad_ERP.Forms
{
    [ScreenPermission("إدارة النظام", "تهيئة الوحدات", SortOrder = 10)]
    public partial class UnitsForm : BaseEntryForm
    {
        private readonly UnitRepository _unitRepo;

        private int _loadedUnitId = 0;
        private string _loadedStateSignature = string.Empty;
        private string _originalAuditSummary = string.Empty;
        private string _lastSavedAuditSummary = string.Empty;
        private bool _isBusy = false;

        public UnitsForm()
        {
            InitializeComponent();
            PrimaryIdFieldName = "unit_IDTextBox";
            MainTableName = SystemConstants.Tables.Units;
            _unitRepo = new UnitRepository();

            // منع تكرار حدث Load المربوط أصلاً في المصمم
            this.Load -= UnitsForm_Load;
            this.Load += UnitsForm_Load;
        }

        private async void UnitsForm_Load(object sender, EventArgs e)
        {
            try
            {
                ConfigureUnitsGrid();

                if (conversion_FactorTextBox != null)
                {
                    conversion_FactorTextBox.KeyPress -= NumericDecimal_KeyPress;
                    conversion_FactorTextBox.KeyPress += NumericDecimal_KeyPress;
                }

                await LoadAllDataAsync();
                ChangeFormMode(FormMode.View);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "UnitsForm_Load");
                MessageBox.Show("حدث خطأ أثناء تحميل شاشة الوحدات: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region إعداد الشبكة وحماية الإدخال الرقمي

        private void ConfigureUnitsGrid()
        {
            if (unitsDataGridView == null) return;

            unitsDataGridView.AutoGenerateColumns = false;
            unitsDataGridView.AllowUserToAddRows = false;
            unitsDataGridView.AllowUserToDeleteRows = false;
            unitsDataGridView.ReadOnly = true;
            unitsDataGridView.RowHeadersVisible = false;
            unitsDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            unitsDataGridView.MultiSelect = false;

            unitsDataGridView.Columns.Clear();
            unitsDataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Unit_ID",
                DataPropertyName = SystemConstants.Columns.Unit_ID,
                HeaderText = "رقم الوحدة",
                Width = 90
            });
            unitsDataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Unit_Name",
                DataPropertyName = SystemConstants.Columns.Unit_Name,
                HeaderText = "اسم الوحدة",
                Width = 180
            });
            unitsDataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Conversion_Factor",
                DataPropertyName = SystemConstants.Columns.Conversion_Factor,
                HeaderText = "معامل التحويل",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N4",
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });
            unitsDataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CreatedInfo",
                DataPropertyName = "CreatedInfo",
                HeaderText = "المضيف وتاريخ الإضافة",
                Width = 230
            });
            unitsDataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "UpdatedInfo",
                DataPropertyName = "UpdatedInfo",
                HeaderText = "المعدل وتاريخ التعديل",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            unitsDataGridView.CellDoubleClick -= UnitsDataGridView_CellDoubleClick;
            unitsDataGridView.CellDoubleClick += UnitsDataGridView_CellDoubleClick;
        }

        private void NumericDecimal_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;

            if (sender is TextBox txt && e.KeyChar == '.' && txt.Text.IndexOf('.') > -1)
                e.Handled = true;
        }

        #endregion

        #region التحميل والبحث وإدارة الحالة

        private async Task LoadAllDataAsync()
        {
            if (unitsDataGridView == null) return;
            DataTable dtUnits = await _unitRepo.GetAllActiveUnitsAsync();
            unitsDataGridView.DataSource = dtUnits;
        }

        private void ResetToViewMode()
        {
            _loadedUnitId = 0;
            _loadedStateSignature = string.Empty;
            _originalAuditSummary = string.Empty;
            _lastSavedAuditSummary = string.Empty;

            ClearFormFields(this);
            ChangeFormMode(FormMode.View);
        }

        private async Task LoadSingleUnitDataAsync(int unitId)
        {
            if (unitId <= 0) return;

            _isBusy = true;
            try
            {
                DataTable dt = await _unitRepo.GetUnitByIdAsync(unitId);
                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "هذه الوحدة لم تعد موجودة في قاعدة البيانات (ربما تم حذفها من شاشة أخرى).\nسيتم تحديث القائمة وإرجاع الشاشة لوضع العرض.",
                        "وحدة محذوفة",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    await OnAfterDeleteAsync();
                    return;
                }

                DataRow row = dt.Rows[0];
                _loadedUnitId = Convert.ToInt32(row[SystemConstants.Columns.Unit_ID]);
                _loadedStateSignature = UnitRepository.BuildStateSignatureFromRow(row);

                unit_IDTextBox.Text = _loadedUnitId.ToString();
                unit_NameTextBox.Text = row[SystemConstants.Columns.Unit_Name]?.ToString() ?? string.Empty;

                decimal factor = row[SystemConstants.Columns.Conversion_Factor] != DBNull.Value
                    ? Convert.ToDecimal(row[SystemConstants.Columns.Conversion_Factor])
                    : 1.0000m;
                conversion_FactorTextBox.Text = factor.ToString("F4");

                if (txt_CreatedBy != null) txt_CreatedBy.Text = FormatUserInfo(row[SystemConstants.Columns.Created_By], row["CreatedByName"]);
                if (txt_CreatedAt != null) txt_CreatedAt.Text = row[SystemConstants.Columns.Created_At] != DBNull.Value ? Convert.ToDateTime(row[SystemConstants.Columns.Created_At]).ToString("yyyy/MM/dd  hh:mm tt") : string.Empty;
                if (txt_UpdatedBy != null) txt_UpdatedBy.Text = FormatUserInfo(row[SystemConstants.Columns.Updated_By], row["UpdatedByName"]);
                if (txt_UpdatedAt != null) txt_UpdatedAt.Text = row[SystemConstants.Columns.Updated_At] != DBNull.Value ? Convert.ToDateTime(row[SystemConstants.Columns.Updated_At]).ToString("yyyy/MM/dd  hh:mm tt") : string.Empty;

                _originalAuditSummary = UnitRepository.BuildUnitAuditSummary(BuildModelFromForm());
                _lastSavedAuditSummary = string.Empty;

                ChangeFormMode(FormMode.RecordSelected);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "UnitsForm.LoadSingleUnitDataAsync");
                MessageBox.Show("حدث خطأ أثناء تحميل بيانات الوحدة: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isBusy = false;
            }
        }

        private async void UnitsDataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (_isBusy || e.RowIndex < 0 || (CurrentMode != FormMode.View && CurrentMode != FormMode.RecordSelected))
                return;

            try
            {
                object val = unitsDataGridView.Rows[e.RowIndex].Cells["Unit_ID"]?.Value;
                if (val == null || val == DBNull.Value) return;

                int unitId = Convert.ToInt32(val);
                await LoadSingleUnitDataAsync(unitId);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "UnitsForm.UnitsDataGridView_CellDoubleClick");
                MessageBox.Show("حدث خطأ أثناء فتح سجل الوحدة: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void LockControls(Control parent, bool isReadOnly)
        {
            base.LockControls(parent, isReadOnly);

            if (unit_IDTextBox != null) unit_IDTextBox.ReadOnly = true;

            // إتاحة التصفح والاختيار من الشبكة في وضعي العرض فقط، ومنع تبديل السجل أثناء الإدخال/التعديل
            if (unitsDataGridView != null)
            {
                unitsDataGridView.Enabled = isReadOnly;
                unitsDataGridView.ReadOnly = true;
            }

            if (txt_CreatedBy != null) txt_CreatedBy.ReadOnly = true;
            if (txt_CreatedAt != null) txt_CreatedAt.ReadOnly = true;
            if (txt_UpdatedBy != null) txt_UpdatedBy.ReadOnly = true;
            if (txt_UpdatedAt != null) txt_UpdatedAt.ReadOnly = true;
        }

        #endregion

        #region العمليات السيادية (CRUD) والقفل النشط والتدقيق المركزي

        private UnitSaveModel BuildModelFromForm()
        {
            decimal.TryParse(conversion_FactorTextBox?.Text?.Trim(), out decimal factor);

            return new UnitSaveModel
            {
                UnitId = _loadedUnitId,
                UnitName = unit_NameTextBox?.Text?.Trim() ?? string.Empty,
                ConversionFactor = factor,
                UserId = GetEffectiveUserId(),
                ExpectedStateSignature = _loadedStateSignature
            };
        }

        protected override string GetCurrentRecordIdForLock()
        {
            return _loadedUnitId > 0 ? _loadedUnitId.ToString() : string.Empty;
        }

        protected override string GetCurrentRecordIdForAudit()
        {
            return _loadedUnitId > 0 ? _loadedUnitId.ToString() : string.Empty;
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
            if (actionType == "UPDATE") return "تعديل بطاقة وحدة قياس";
            if (actionType == "DELETE") return "حذف وحدة قياس";
            return base.GetAuditActionNotes(actionType);
        }

        public override async void OnSearch()
        {
            if (_isBusy) return;

            try
            {
                using (var search = new UniversalSearchForm("بحث في دليل الوحدات (F9)", _unitRepo.GetUnitsSearchQuery()))
                {
                    if (search.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(search.المعرف_المختار))
                    {
                        await LoadSingleUnitDataAsync(Convert.ToInt32(search.المعرف_المختار));
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "UnitsForm.OnSearch");
                MessageBox.Show("حدث خطأ أثناء فتح نافذة البحث: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public override async void OnNew()
        {
            if (_isBusy) return;

            try
            {
                await ReleaseActiveLockAsync();

                _loadedUnitId = 0;
                _loadedStateSignature = string.Empty;
                _originalAuditSummary = string.Empty;
                _lastSavedAuditSummary = string.Empty;

                ClearFormFields(this);
                unit_IDTextBox.Text = "تلقائي";
                conversion_FactorTextBox.Text = "1.0000";

                ChangeFormMode(FormMode.New);
                unit_NameTextBox.Focus();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "UnitsForm.OnNew");
                MessageBox.Show("حدث خطأ أثناء تهيئة وحدة جديدة: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override async void OnAddFrom()
        {
            if (_isBusy) return;

            try
            {
                if (_loadedUnitId <= 0)
                {
                    MessageBox.Show("يرجى استعراض الوحدة المراد النسخ منها أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                await ReleaseActiveLockAsync();

                _loadedUnitId = 0;
                _loadedStateSignature = string.Empty;
                _originalAuditSummary = string.Empty;
                _lastSavedAuditSummary = string.Empty;

                unit_IDTextBox.Text = "تلقائي";
                unit_NameTextBox.Text = (unit_NameTextBox.Text?.Trim() ?? string.Empty) + " - نسخة";

                if (txt_CreatedBy != null) txt_CreatedBy.Clear();
                if (txt_CreatedAt != null) txt_CreatedAt.Clear();
                if (txt_UpdatedBy != null) txt_UpdatedBy.Clear();
                if (txt_UpdatedAt != null) txt_UpdatedAt.Clear();

                ChangeFormMode(FormMode.New);
                unit_NameTextBox.Focus();
                unit_NameTextBox.SelectAll();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "UnitsForm.OnAddFrom");
                MessageBox.Show("حدث خطأ أثناء نسخ بيانات الوحدة: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public override async void OnEdit()
        {
            if (_isBusy) return;

            try
            {
                if (_loadedUnitId <= 0 || CurrentMode == FormMode.New)
                {
                    MessageBox.Show("يرجى اختيار وحدة للتعديل أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // الطبقة الأولى: حجز القفل الحصري عبر RecordLockService
                if (!await TryAcquireEditLockAsync())
                    return;

                // الطبقة الثانية: فحص حي للوجود وبصمة الحالة لمنع الكتابة الفوقية
                var state = await _unitRepo.GetUnitConcurrencyStateAsync(_loadedUnitId);
                if (!state.Exists)
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show(
                        "لا يمكن التعديل: تم حذف هذه الوحدة مسبقاً من شاشة أخرى أو من قِبل مستخدم آخر.\nسيتم تحديث القائمة وإرجاع الشاشة لوضع العرض.",
                        "وحدة محذوفة",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    await OnAfterDeleteAsync();
                    return;
                }

                if (!string.Equals(state.StateSignature, _loadedStateSignature, StringComparison.Ordinal))
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show(
                        "تنبيه تزامن: تم تعديل بيانات هذه الوحدة من قِبل مستخدم آخر أثناء استعراضك لها.\nتم تحديث الشاشة بأحدث بيانات محفوظة؛ يرجى مراجعتها ثم النقر على «تعديل» مجدداً.",
                        "تحديث البيانات",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    await LoadAllDataAsync();
                    await LoadSingleUnitDataAsync(_loadedUnitId);
                    return;
                }

                ChangeFormMode(FormMode.Edit);
                unit_NameTextBox.Focus();
            }
            catch (Exception ex)
            {
                await ReleaseActiveLockAsync();
                GlobalExceptionHandler.LogError(ex, "UnitsForm.OnEdit");
                MessageBox.Show("خطأ أثناء التحقق من حالة الوحدة قبل التعديل: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

                if (_loadedUnitId > 0)
                    await LoadSingleUnitDataAsync(_loadedUnitId);
                else
                    ResetToViewMode();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "UnitsForm.OnCancel");
                MessageBox.Show("حدث خطأ أثناء التراجع: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override bool ValidateFields(Control parent)
        {
            this.Validate();

            if (string.IsNullOrWhiteSpace(unit_NameTextBox?.Text))
            {
                MessageBox.Show("يجب إدخال اسم الوحدة.", "تحقق أمني", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                unit_NameTextBox?.Focus();
                return false;
            }

            if (!decimal.TryParse(conversion_FactorTextBox?.Text?.Trim(), out decimal factor) || factor <= 0m)
            {
                MessageBox.Show("يجب إدخال معامل تحويل رقمي صحيح أكبر من الصفر.", "تحقق أمني", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                conversion_FactorTextBox?.Focus();
                return false;
            }

            return true;
        }

        protected override async Task<bool> ExecuteSaveToDatabaseAsync(SqlTransaction transaction)
        {
            this.Validate();

            try
            {
                UnitSaveModel model = BuildModelFromForm();
                bool isNew = (CurrentMode == FormMode.New);

                int savedId = await _unitRepo.SaveUnitAsync(model, isNew, transaction);
                if (savedId > 0)
                {
                    _loadedUnitId = savedId;
                    model.UnitId = savedId;
                    unit_IDTextBox.Text = savedId.ToString();
                    _lastSavedAuditSummary = UnitRepository.BuildUnitAuditSummary(model);
                    return true;
                }
                return false;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "حماية دليل الوحدات", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"حدث خطأ أثناء حفظ الوحدة: {ex.Message}");
            }
        }

        protected override async Task<bool> ValidateDependenciesBeforeDeleteAsync()
        {
            if (_loadedUnitId <= 0)
            {
                MessageBox.Show("يرجى استعراض الوحدة المراد حذفها أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            var state = await _unitRepo.GetUnitConcurrencyStateAsync(_loadedUnitId);
            if (!state.Exists)
            {
                MessageBox.Show(
                    "تم حذف هذه الوحدة مسبقاً من شاشة أخرى أو من قِبل مستخدم آخر.\nسيتم تحديث القائمة وإرجاع الشاشة لوضع العرض.",
                    "وحدة محذوفة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                await OnAfterDeleteAsync();
                return false;
            }

            var check = await _unitRepo.CheckUnitDeleteDependenciesAsync(_loadedUnitId);
            if (!check.CanDelete)
            {
                MessageBox.Show(check.BlockingReason, "ارتباط مرجعي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            return true;
        }

        protected override async Task<bool> ExecuteDeleteFromDatabaseAsync(SqlTransaction transaction)
        {
            if (_loadedUnitId <= 0 || CurrentMode == FormMode.New)
            {
                MessageBox.Show("لا توجد وحدة محفوظة للحذف.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                return await _unitRepo.DeleteUnitAsync(_loadedUnitId, GetEffectiveUserId(), transaction);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "حماية دليل الوحدات", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
        }

        protected override async Task OnAfterDeleteAsync()
        {
            await ReleaseActiveLockAsync();
            ResetToViewMode();
            await LoadAllDataAsync();
        }

        protected override async void RefreshData()
        {
            try
            {
                await LoadAllDataAsync();

                if (_loadedUnitId > 0)
                {
                    await LoadSingleUnitDataAsync(_loadedUnitId);
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "UnitsForm.RefreshData");
                MessageBox.Show("تعذر تحديث بيانات الوحدات: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        #endregion
    }
}