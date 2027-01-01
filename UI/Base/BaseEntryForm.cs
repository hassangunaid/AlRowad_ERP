using AlRowad_ERP.Controls;
using AlRowad_ERP.HelpForms;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using AlRowad_ERP.Core.Entities;
using AlRowad_ERP.UI.Base;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core;
using AlRowad_ERP.UI.Controls;

namespace AlRowad_ERP.UI.Base
{
    public enum DocumentStatus { Draft = 0, Pending = 1, Posted = 2 }
    public enum FormMode { New, Edit, View, RecordSelected }

    public class BaseEntryForm : BaseForm
    {
        // 🌟 دعم الشريطين معاً كخصائص سيادية محمية
        protected AlRowadToolBar MainToolBar { get; private set; }
        protected AlRowadSettingsToolBar SettingsToolBar { get; private set; }

        public FormMode CurrentMode { get; private set; } = FormMode.View;
        public DocumentStatus CurrentDocumentStatus { get; set; } = DocumentStatus.Draft;
        public virtual string PrimaryIdFieldName { get; set; } = "";
        public virtual string MainTableName { get; set; } = "";

        private readonly UserEntity _formOwnerUser;
        protected Dictionary<string, string> DeleteDependencies { get; private set; } = new Dictionary<string, string>();

        // 🌟 الذاكرة المؤقتة لربط الأدوات (Caching)
        private Dictionary<string, Control> _boundControlsCache = new Dictionary<string, Control>();
        private Dictionary<string, object> _originalValues = new Dictionary<string, object>();

        // 🌟 محرك القفل المركزي للسجلات النشطة (فريد لكل نافذة مفتوحة)
        private readonly string _formInstanceId = Guid.NewGuid().ToString("N");
        private string _lockedRecordId = string.Empty;
        private System.Windows.Forms.Timer _lockHeartbeatTimer;

        public BaseEntryForm()
        {
            this.KeyPreview = true;
            this.Load += BaseEntryForm_Load;
            this.FormClosing += BaseEntryForm_FormClosing;
            this.FormClosed += BaseEntryForm_FormClosed;
            _formOwnerUser = SystemConstants.CurrentUser;
        }

        protected UserEntity ActiveUser => _formOwnerUser;
        protected int CurrentUserId => _formOwnerUser?.UserID ?? 0;
        protected string CurrentUserName => _formOwnerUser?.Username ?? "System";
        protected string CurrentUserFullName => _formOwnerUser?.FullName ?? "مستخدم غير معروف";

        protected int GetEffectiveUserId()
        {
            return CurrentUserId;
        }

        protected string GetEffectiveUserName()
        {
            if (!string.IsNullOrWhiteSpace(CurrentUserFullName) && CurrentUserFullName != "مستخدم غير معروف")
                return CurrentUserFullName;
            return !string.IsNullOrWhiteSpace(CurrentUserName) ? CurrentUserName : "مستخدم";
        }

        #region محرك القفل النشط المركزي (Record Locking + Heartbeat)
        /// <summary>
        /// تفعيل القفل الحصري النشط عند التعديل والحذف (مفعّل افتراضياً لكل شاشات النظام).
        /// </summary>
        protected virtual bool EnableRecordLocking => true;

        /// <summary>
        /// معرّف السجل المستخدم في جدول الأقفال (يُطابق افتراضياً GetCurrentRecordIdForAudit).
        /// </summary>
        protected virtual string GetCurrentRecordIdForLock() => GetCurrentRecordIdForAudit();

        protected async Task<bool> TryAcquireEditLockAsync()
        {
            if (!EnableRecordLocking || string.IsNullOrWhiteSpace(MainTableName))
                return true;

            string recordId = GetCurrentRecordIdForLock();
            if (string.IsNullOrWhiteSpace(recordId))
                return true;

            var lockResult = await RecordLockService.AcquireLockAsync(
                MainTableName,
                recordId,
                GetEffectiveUserId(),
                GetEffectiveUserName(),
                _formInstanceId);

            if (!lockResult.IsAcquired)
            {
                MessageBox.Show(lockResult.Message, "السجل قيد التعديل", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            _lockedRecordId = recordId;
            StartLockHeartbeat();
            return true;
        }

        protected async Task ReleaseActiveLockAsync()
        {
            StopLockHeartbeat();

            if (string.IsNullOrWhiteSpace(_lockedRecordId) || string.IsNullOrWhiteSpace(MainTableName))
            {
                _lockedRecordId = string.Empty;
                return;
            }

            string recordIdToRelease = _lockedRecordId;
            _lockedRecordId = string.Empty;

            await RecordLockService.ReleaseLockAsync(MainTableName, recordIdToRelease, _formInstanceId);
        }

        private void StartLockHeartbeat()
        {
            if (_lockHeartbeatTimer == null)
            {
                _lockHeartbeatTimer = new System.Windows.Forms.Timer { Interval = 60000 }; // تجديد كل دقيقة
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
            if (CurrentMode == FormMode.Edit &&
                !string.IsNullOrWhiteSpace(_lockedRecordId) &&
                !string.IsNullOrWhiteSpace(MainTableName))
            {
                await RecordLockService.RenewLockAsync(MainTableName, _lockedRecordId, _formInstanceId);
            }
            else
            {
                StopLockHeartbeat();
            }
        }
        #endregion

        #region محرك الربط والذاكرة المؤقتة (Auto-Bind Engine)
        private void BuildControlsCache(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl == MainToolBar || ctrl == SettingsToolBar) continue;

                if (ctrl is TextBox || ctrl is ComboBox || ctrl is CheckBox || ctrl is DateTimePicker)
                {
                    string dbColumn = GetDbColumnName(ctrl);
                    if (!string.IsNullOrWhiteSpace(dbColumn) && !_boundControlsCache.ContainsKey(dbColumn))
                    {
                        _boundControlsCache[dbColumn] = ctrl;
                    }
                }
                if (ctrl.HasChildren) BuildControlsCache(ctrl);
            }
        }

        protected virtual string GetDbColumnName(Control ctrl)
        {
            if (ctrl.Tag != null && !string.IsNullOrWhiteSpace(ctrl.Tag.ToString())) return ctrl.Tag.ToString().Trim();
            string name = ctrl.Name;
            if (name.StartsWith("txt_") || name.StartsWith("cmb_") || name.StartsWith("chk_") || name.StartsWith("dtp_"))
                return name.Substring(4);
            return name;
        }

        protected virtual void AutoBindRecord(Dictionary<string, object> record)
        {
            if (record == null) return;

            foreach (var kvp in record)
            {
                if (_boundControlsCache.TryGetValue(kvp.Key, out Control ctrl) && kvp.Value != null && !Convert.IsDBNull(kvp.Value))
                {
                    if (ctrl is TextBox txt) txt.Text = kvp.Value.ToString();
                    else if (ctrl is CheckBox chk) chk.Checked = Convert.ToBoolean(kvp.Value);
                    else if (ctrl is ComboBox cmb) cmb.SelectedValue = kvp.Value;
                    else if (ctrl is DateTimePicker dtp) dtp.Value = Convert.ToDateTime(kvp.Value);
                }
            }

            if (_boundControlsCache.TryGetValue(SystemConstants.AuditFields.CreatedBy, out Control createdByCtrl))
            {
                record.TryGetValue(SystemConstants.AuditFields.CreatedBy, out object createdByObj);
                record.TryGetValue("CreatedByName", out object createdByNameObj);
                createdByCtrl.Text = FormatUserInfo(createdByObj, createdByNameObj);
            }
        }

        protected virtual string FormatUserInfo(object userIdObj, object userNameObj)
        {
            if (userIdObj == null || Convert.IsDBNull(userIdObj) || Convert.ToInt32(userIdObj) == 0) return "";
            string name = (userNameObj != null && !Convert.IsDBNull(userNameObj)) ? userNameObj.ToString() : "مجهول";
            return $"{name} || {userIdObj}";
        }

        protected virtual async Task<Dictionary<string, object>> LoadMainRecordDataAsync(string recordId)
        {
            if (string.IsNullOrWhiteSpace(MainTableName) || string.IsNullOrWhiteSpace(PrimaryIdFieldName)) return null;

            var controls = this.Controls.Find(PrimaryIdFieldName, true);
            if (controls.Length == 0) return null;

            string dbColumnName = GetDbColumnName(controls[0]);
            return await AlRowad_ERP.Data.SystemRepository.LoadRecordDictionaryByIdAsync(MainTableName, dbColumnName, recordId);
        }
        #endregion

        #region محرك الفحص والحذف الديناميكي والتدقيق المركزي
        protected virtual async Task<bool> ValidateDependenciesBeforeDeleteAsync()
        {
            if (DeleteDependencies.Count == 0) return true;

            var controls = this.Controls.Find(PrimaryIdFieldName, true);
            if (controls.Length == 0 || !(controls[0] is TextBox idField) || string.IsNullOrWhiteSpace(idField.Text)) return false;

            foreach (var dependency in DeleteDependencies)
            {
                if (await IsRecordUsedInTableAsync(dependency.Key, dependency.Value, idField.Text))
                {
                    MessageBox.Show($"منع أمني: لا يمكن حذف هذا السجل لارتباطه بحركات في جدول ({dependency.Key}).", "ارتباط مرجعي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
            }
            return true;
        }

        protected async Task<bool> IsRecordUsedInTableAsync(string tableName, string columnName, object idValue)
        {
            return await AlRowad_ERP.Data.SystemRepository.IsRecordUsedInTableAsync(tableName, columnName, idValue);
        }

        protected virtual bool EnableCentralizedAuditLog => true;

        protected virtual string GetCurrentRecordIdForAudit()
        {
            if (!string.IsNullOrWhiteSpace(PrimaryIdFieldName))
            {
                var controls = this.Controls.Find(PrimaryIdFieldName, true);
                if (controls.Length > 0) return controls[0].Text?.Trim() ?? string.Empty;
            }
            return string.Empty;
        }

        protected virtual string BuildAuditOldValues()
        {
            if (_originalValues != null && _originalValues.Count > 0)
            {
                return string.Join(" | ", _originalValues.Select(kv => $"{kv.Key}: {kv.Value}"));
            }
            return BuildControlsAuditSnapshot(this);
        }

        protected virtual string BuildAuditNewValues()
        {
            return BuildControlsAuditSnapshot(this);
        }

        protected virtual string GetAuditActionNotes(string actionType)
        {
            string title = string.IsNullOrWhiteSpace(this.Text) ? this.Name : this.Text.Trim();
            if (actionType == "DELETE") return $"حذف مستند - {title}";
            if (actionType == "UPDATE") return $"تعديل مستند - {title}";
            return $"{actionType} - {title}";
        }

        private string BuildControlsAuditSnapshot(Control parent)
        {
            var parts = new List<string>();
            CollectControlsAuditSnapshot(parent, parts);
            return string.Join(" | ", parts);
        }

        private void CollectControlsAuditSnapshot(Control parent, List<string> parts)
        {
            foreach (Control c in parent.Controls)
            {
                if (c == MainToolBar || c == SettingsToolBar) continue;

                string lowerName = c.Name.ToLower();
                bool isAuditMetaField = lowerName.Contains("createdby") || lowerName.Contains("updatedby") ||
                                        lowerName.Contains("createdat") || lowerName.Contains("updatedat");

                if (!isAuditMetaField)
                {
                    if (c is TextBox txt)
                    {
                        if (!txt.UseSystemPasswordChar && txt.PasswordChar == '\0')
                            parts.Add($"{GetDbColumnName(txt)}: {txt.Text?.Trim()}");
                    }
                    else if (c is ComboBox cmb)
                        parts.Add($"{GetDbColumnName(cmb)}: {cmb.Text?.Trim()}");
                    else if (c is CheckBox chk)
                        parts.Add($"{GetDbColumnName(chk)}: {(chk.Checked ? "نعم" : "لا")}");
                    else if (c is DateTimePicker dtp)
                        parts.Add($"{GetDbColumnName(dtp)}: {dtp.Value:yyyy/MM/dd}");
                }

                if (c.HasChildren) CollectControlsAuditSnapshot(c, parts);
            }
        }
        #endregion

        #region العقود السيادية (Async Contracts)
        protected virtual async Task<bool> ExecuteSaveToDatabaseAsync(SqlTransaction transaction)
        {
            return await Task.FromResult(false);
        }

        protected virtual async Task<bool> ExecuteDeleteFromDatabaseAsync(SqlTransaction transaction)
        {
            return await Task.FromResult(false);
        }

        protected virtual async Task OnAfterDeleteAsync()
        {
            await ReleaseActiveLockAsync();
            ClearFormFields(this);
            CurrentDocumentStatus = DocumentStatus.Draft;
            ChangeFormMode(FormMode.View);
        }

        protected virtual bool ValidateFields(Control parent) => true;

        /// <summary>
        /// عرض رسالة تنبيه وإعادة التركيز تلقائياً إلى الحقل الناقص أو غير الصحيح.
        /// </summary>
        protected bool FailValidation(Control target, string message, string title = "بيانات ناقصة")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            RefocusControlAsync(target);
            return false;
        }

        /// <summary>
        /// عرض رسالة تنبيه وإعادة التركيز تلقائياً إلى الخلية الناقصة أو غير الصحيحة داخل الشبكة.
        /// </summary>
        protected bool FailGridValidation(DataGridView grid, int rowIndex, string columnName, string message, string title = "بيانات ناقصة")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            RefocusGridCellAsync(grid, rowIndex, columnName);
            return false;
        }

        protected void RefocusControlAsync(Control target)
        {
            if (target == null || target.IsDisposed || !target.CanFocus) return;
            if (target.IsHandleCreated)
            {
                target.BeginInvoke(new Action(() =>
                {
                    if (target.IsDisposed || !target.CanFocus) return;
                    target.Focus();
                    if (target is TextBoxBase tb && !tb.ReadOnly) tb.SelectAll();
                }));
            }
            else
            {
                target.Focus();
                if (target is TextBoxBase tb && !tb.ReadOnly) tb.SelectAll();
            }
        }

        protected void RefocusGridCellAsync(DataGridView grid, int rowIndex, string columnName)
        {
            if (grid == null || grid.IsDisposed || string.IsNullOrWhiteSpace(columnName)) return;
            if (!grid.Columns.Contains(columnName) || rowIndex < 0 || rowIndex >= grid.Rows.Count) return;

            Action focusAction = () =>
            {
                if (grid.IsDisposed || !grid.Columns.Contains(columnName) || rowIndex < 0 || rowIndex >= grid.Rows.Count)
                    return;
                var col = grid.Columns[columnName];
                if (!col.Visible) return;
                grid.Focus();
                grid.CurrentCell = grid.Rows[rowIndex].Cells[col.Index];
            };

            if (grid.IsHandleCreated) grid.BeginInvoke(focusAction);
            else focusAction();
        }

        protected virtual string GetNextId() { return string.Empty; }
        protected virtual void RefreshData() { }
        internal virtual void OnF9Pressed() { }
        internal virtual void OnF8Pressed() { }
        internal virtual void OnF7Pressed() { }
        internal virtual void OnF3Pressed() { }
        internal virtual void OnF2Pressed() { }
        protected virtual void OnAddFrom() { }
        #endregion

        #region العمليات الأساسية مع دعم التزامن (CRUD Operations - Async) - مطابقة للدستور
        public virtual async void OnSave()
        {
            if (CurrentMode == FormMode.New && !HasScreenPermission(PermissionAction.Add))
            {
                MessageBox.Show("عذراً، لا تملك صلاحية الإضافة في هذه الشاشة.", "صلاحية غير متاحة", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (CurrentMode == FormMode.Edit && !HasScreenPermission(PermissionAction.Edit))
            {
                MessageBox.Show("عذراً، لا تملك صلاحية التعديل في هذه الشاشة.", "صلاحية غير متاحة", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (!ValidateFields(this)) return;

            FormMode modeBeforeSave = CurrentMode;
            string auditOldValues = (modeBeforeSave == FormMode.Edit) ? BuildAuditOldValues() : null;

            SetToolbarsEnabled(false);

            using (SqlConnection conn = await DatabaseHelper.GetConnectionAsync())
            {
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        bool isSaved = await ExecuteSaveToDatabaseAsync(transaction);

                        if (isSaved)
                        {
                            if (modeBeforeSave == FormMode.Edit &&
                                EnableCentralizedAuditLog &&
                                !string.IsNullOrWhiteSpace(MainTableName))
                            {
                                string recordId = GetCurrentRecordIdForAudit();
                                if (!string.IsNullOrWhiteSpace(recordId))
                                {
                                    string auditNewValues = BuildAuditNewValues();
                                    DatabaseHelper.LogAuditTransaction(
                                        transaction,
                                        MainTableName,
                                        recordId,
                                        "UPDATE",
                                        auditOldValues,
                                        auditNewValues,
                                        GetAuditActionNotes("UPDATE"),
                                        CurrentUserId);
                                }
                            }

                            // 🌟 تحرير قفل التعديل ذرياً داخل نفس المعاملة قبل Commit
                            if (!string.IsNullOrWhiteSpace(_lockedRecordId) && !string.IsNullOrWhiteSpace(MainTableName))
                            {
                                await RecordLockService.ReleaseLockInTransactionAsync(MainTableName, _lockedRecordId, _formInstanceId, transaction);
                            }

                            transaction.Commit();

                            StopLockHeartbeat();
                            _lockedRecordId = string.Empty;

                            ChangeFormMode(FormMode.RecordSelected);
                            MessageBox.Show(SystemConstants.Messages.SaveSuccess, "نظام الرواد ERP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            RefreshData();
                        }
                        else
                        {
                            transaction.Rollback();
                        }
                    }
                    catch (Exception ex)
                    {
                        transaction?.Rollback();
                        DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "UI_Save");
                        MessageBox.Show($"{SystemConstants.Messages.SaveFailed}\n{ex.Message}", "خطأ برمجي - نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        SetToolbarsEnabled(true);
                    }
                }
            }
        }

        protected virtual void OnPrint() { }

        public virtual async void OnDelete()
        {
            if (!HasScreenPermission(PermissionAction.Delete))
            {
                MessageBox.Show("عذراً، لا تملك صلاحية الحذف في هذه الشاشة.", "صلاحية غير متاحة", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (CurrentMode == FormMode.View || CurrentMode == FormMode.New)
            {
                MessageBox.Show("لا يوجد سجل محدد للحذف.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (this.CurrentDocumentStatus == DocumentStatus.Posted)
            {
                MessageBox.Show(SystemConstants.Messages.CannotDeletePosted, "حظر رقابي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            string lockRecordId = GetCurrentRecordIdForLock();

            // 🌟 1. فحص فوري قبل التأكيد: منع حذف سجل قيد التعديل حالياً في شاشة أو جهاز آخر
            if (EnableRecordLocking && !string.IsNullOrWhiteSpace(MainTableName) && !string.IsNullOrWhiteSpace(lockRecordId))
            {
                var lockCheck = await RecordLockService.CheckActiveLockAsync(
                    MainTableName, lockRecordId, GetEffectiveUserId(), _formInstanceId);

                if (lockCheck.IsLockedByOther)
                {
                    MessageBox.Show(lockCheck.Message, "منع الحذف - سجل قيد التعديل", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
            }

            if (!await ValidateDependenciesBeforeDeleteAsync()) return;

            if (MessageBox.Show(SystemConstants.Messages.ConfirmDelete, "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            // 🌟 2. حجز قفل لحظي قبل فتح معاملة الحذف لمنع فتح التعديل أثناء نافذة التأكيد
            bool acquiredDeleteLock = false;
            if (EnableRecordLocking && !string.IsNullOrWhiteSpace(MainTableName) && !string.IsNullOrWhiteSpace(lockRecordId))
            {
                var delLock = await RecordLockService.AcquireLockAsync(
                    MainTableName, lockRecordId, GetEffectiveUserId(), GetEffectiveUserName(), _formInstanceId);

                if (!delLock.IsAcquired)
                {
                    MessageBox.Show(delLock.Message, "منع الحذف - سجل قيد التعديل", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                acquiredDeleteLock = true;
            }

            string auditRecordId = GetCurrentRecordIdForAudit();
            string auditOldValues = BuildAuditOldValues();

            SetToolbarsEnabled(false);

            try
            {
                using (SqlConnection conn = await DatabaseHelper.GetConnectionAsync())
                {
                    using (SqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            if (await ExecuteDeleteFromDatabaseAsync(trans))
                            {
                                if (EnableCentralizedAuditLog &&
                                    !string.IsNullOrWhiteSpace(MainTableName) &&
                                    !string.IsNullOrWhiteSpace(auditRecordId))
                                {
                                    DatabaseHelper.LogAuditTransaction(
                                        trans,
                                        MainTableName,
                                        auditRecordId,
                                        "DELETE",
                                        auditOldValues,
                                        null,
                                        GetAuditActionNotes("DELETE"),
                                        CurrentUserId);
                                }

                                if (acquiredDeleteLock)
                                {
                                    await RecordLockService.ReleaseLockInTransactionAsync(MainTableName, lockRecordId, _formInstanceId, trans);
                                }

                                trans.Commit();
                                acquiredDeleteLock = false;

                                await OnAfterDeleteAsync();
                                MessageBox.Show(SystemConstants.Messages.DeleteSuccess, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                trans.Rollback();
                            }
                        }
                        catch (Exception ex)
                        {
                            trans?.Rollback();
                            DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "UI_Delete");
                            MessageBox.Show($"{SystemConstants.Messages.DeleteFailed}\n{ex.Message}", "حماية النظام", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            finally
            {
                if (acquiredDeleteLock)
                {
                    await RecordLockService.ReleaseLockAsync(MainTableName, lockRecordId, _formInstanceId);
                }
                SetToolbarsEnabled(true);
            }
        }
        #endregion

        #region إدارة الحالة والواجهة
        /// <summary>
        /// فتح شاشات الإدخال والحركة بملء الشاشة افتراضياً (نمط أونكس).
        /// يمكن للشاشات الحوارية أو شاشات الإعدادات الصغيرة تعطيل ذلك عبر override => false.
        /// </summary>
        protected virtual bool OpenMaximizedByDefault => true;

        private void BaseEntryForm_Load(object sender, EventArgs e)
        {
            if (!DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime
                && OpenMaximizedByDefault && !this.Modal && this.MdiParent == null)
            {
                this.WindowState = FormWindowState.Maximized;
            }

            MainToolBar = FindControlRecursive<AlRowadToolBar>(this);
            SettingsToolBar = FindControlRecursive<AlRowadSettingsToolBar>(this);

            if (MainToolBar != null)
            {
                MainToolBar.btn_New.Click += (s, ev) => OnNew();
                MainToolBar.btn_Edit.Click += (s, ev) => OnEdit();
                MainToolBar.btn_Save.Click += (s, ev) => OnSave();
                MainToolBar.btn_Cancel.Click += (s, ev) => OnCancel();
                MainToolBar.btn_Delete.Click += (s, ev) => OnDelete();
                MainToolBar.btn_Search.Click += (s, ev) => OnSearch();
                MainToolBar.btn_Close.Click += (s, ev) => OnClose();
                MainToolBar.btn_AddFrom.Click += (s, ev) => OnAddFrom();
                MainToolBar.btn_Print.Click += (s, ev) =>
                {
                    if (!HasScreenPermission(PermissionAction.Print))
                    {
                        MessageBox.Show("عذراً، لا تملك صلاحية الطباعة في هذه الشاشة.", "صلاحية غير متاحة", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }
                    OnPrint();
                };
                if (MainToolBar.btn_First != null) MainToolBar.btn_First.Click += (s, ev) => OnMoveFirst();
                if (MainToolBar.btn_Prev != null) MainToolBar.btn_Prev.Click += (s, ev) => OnMovePrevious();
                if (MainToolBar.btn_Next != null) MainToolBar.btn_Next.Click += (s, ev) => OnMoveNext();
                if (MainToolBar.btn_Last != null) MainToolBar.btn_Last.Click += (s, ev) => OnMoveLast();
            }
            if (MainToolBar != null && MainToolBar.tree_form != null)
            {
                MainToolBar.tree_form.Click -= OnTreeFormButtonClick;
                MainToolBar.tree_form.Click += OnTreeFormButtonClick;
            }

            if (SettingsToolBar != null)
            {
                SettingsToolBar.btn_Edit.Click += (s, ev) => OnEdit();
                SettingsToolBar.btn_Save.Click += (s, ev) => OnSave();
                SettingsToolBar.btn_Cancel.Click += (s, ev) => OnCancel();
                SettingsToolBar.btn_Close.Click += (s, ev) => OnClose();
            }

            BuildControlsCache(this);
            ApplySelectAllOnFocus(this.Controls);
            ChangeFormMode(FormMode.View);
        }

        public void ChangeFormMode(FormMode mode)
        {
            CurrentMode = mode;
            bool isFieldsReadOnly = (mode == FormMode.View || mode == FormMode.RecordSelected);

            if (MainToolBar != null)
            {
                switch (mode)
                {
                    case FormMode.View:
                        MainToolBar.btn_New.Enabled = true;
                        MainToolBar.btn_Search.Enabled = true;
                        MainToolBar.btn_Edit.Enabled = false;
                        MainToolBar.btn_Delete.Enabled = false;
                        MainToolBar.btn_Save.Enabled = false;
                        MainToolBar.btn_Cancel.Enabled = false;
                        MainToolBar.btn_Print.Enabled = false;
                        MainToolBar.btn_AddFrom.Enabled = false;
                        SetNavigationButtonsEnabled(true);
                        break;

                    case FormMode.RecordSelected:
                        MainToolBar.btn_New.Enabled = true;
                        MainToolBar.btn_Search.Enabled = true;
                        MainToolBar.btn_Edit.Enabled = true;
                        MainToolBar.btn_Delete.Enabled = true;
                        MainToolBar.btn_Save.Enabled = false;
                        MainToolBar.btn_Cancel.Enabled = false;
                        MainToolBar.btn_Print.Enabled = true;
                        MainToolBar.btn_AddFrom.Enabled = true;
                        SetNavigationButtonsEnabled(true);
                        break;

                    case FormMode.New:
                    case FormMode.Edit:
                        MainToolBar.btn_New.Enabled = false;
                        MainToolBar.btn_Search.Enabled = false;
                        MainToolBar.btn_Edit.Enabled = false;
                        MainToolBar.btn_Delete.Enabled = false;
                        MainToolBar.btn_Save.Enabled = true;
                        MainToolBar.btn_Cancel.Enabled = true;
                        MainToolBar.btn_Print.Enabled = false;
                        MainToolBar.btn_AddFrom.Enabled = false;
                        SetNavigationButtonsEnabled(false);
                        break;
                }
            }

            if (SettingsToolBar != null)
            {
                SettingsToolBar.UpdateButtonsState(mode);
            }

            ApplyPermissionRestrictionsToToolbars();

            LockControls(this, isFieldsReadOnly);
        }

        protected virtual bool EnforceScreenPermissions => true;
        protected virtual string PermissionCode => this.GetType().Name;

        protected bool HasScreenPermission(PermissionAction action)
        {
            if (!EnforceScreenPermissions)
                return true;

            if (UserSession.UserId <= 0 || UserSession.IsSuperAdmin)
                return true;

            return UserSession.HasPermission(PermissionCode, action);
        }

        private void ApplyPermissionRestrictionsToToolbars()
        {
            if (!EnforceScreenPermissions || UserSession.UserId <= 0 || UserSession.IsSuperAdmin)
                return;

            if (MainToolBar != null)
            {
                if (!UserSession.HasPermission(PermissionCode, PermissionAction.Add))
                {
                    MainToolBar.btn_New.Enabled = false;
                    MainToolBar.btn_AddFrom.Enabled = false;
                }
                if (!UserSession.HasPermission(PermissionCode, PermissionAction.Edit))
                {
                    MainToolBar.btn_Edit.Enabled = false;
                }
                if (!UserSession.HasPermission(PermissionCode, PermissionAction.Delete))
                {
                    MainToolBar.btn_Delete.Enabled = false;
                }
                if (!UserSession.HasPermission(PermissionCode, PermissionAction.Print))
                {
                    MainToolBar.btn_Print.Enabled = false;
                }
            }

            if (SettingsToolBar != null && !UserSession.HasPermission(PermissionCode, PermissionAction.Edit))
            {
                SettingsToolBar.btn_Edit.Enabled = false;
            }
        }

        private void SetToolbarsEnabled(bool enabled)
        {
            if (MainToolBar != null) MainToolBar.Enabled = enabled;
            if (SettingsToolBar != null) SettingsToolBar.Enabled = enabled;
        }

        private T FindControlRecursive<T>(Control parent) where T : Control
        {
            foreach (Control c in parent.Controls)
            {
                if (c is T match) return match;
                if (c.HasChildren)
                {
                    var found = FindControlRecursive<T>(c);
                    if (found != null) return found;
                }
            }
            return null;
        }

        private readonly Dictionary<string, System.Drawing.Color> _originalBackColors = new Dictionary<string, System.Drawing.Color>();

        protected virtual void LockControls(Control parent, bool isReadOnly)
        {
            bool finalReadOnlyStatus = isReadOnly;
            if (this.CurrentDocumentStatus == DocumentStatus.Posted) finalReadOnlyStatus = true;

            foreach (Control c in parent.Controls)
            {
                if (c == MainToolBar || c == SettingsToolBar) continue;

                if (c is TextBox txt)
                {
                    string name = txt.Name.ToLower();
                    bool fieldReadOnly = finalReadOnlyStatus ||
                        name.Contains("createdby") || name.Contains("updatedby") ||
                        name.Contains("createdat") || name.Contains("updatedat");

                    txt.ReadOnly = fieldReadOnly;

                    if (!_originalBackColors.ContainsKey(txt.Name))
                    {
                        _originalBackColors[txt.Name] = txt.BackColor;
                    }

                    bool isOnyxAuditBox = string.Equals(Convert.ToString(txt.Parent?.Tag), "ONYX_AUDIT_FOOTER", StringComparison.Ordinal);
                    txt.BackColor = isOnyxAuditBox
                        ? System.Drawing.Color.FromArgb(248, 250, 252)
                        : (fieldReadOnly
                            ? System.Drawing.SystemColors.Control
                            : _originalBackColors[txt.Name]);
                }
                else if (c is ComboBox || c is CheckBox || c is DateTimePicker || c is DataGridView)
                {
                    c.Enabled = !finalReadOnlyStatus;
                }

                if (c.HasChildren) LockControls(c, finalReadOnlyStatus);
            }
        }

        private void SetNavigationButtonsEnabled(bool enabled)
        {
            if (MainToolBar == null) return;
            if (MainToolBar.btn_First != null) MainToolBar.btn_First.Enabled = enabled;
            if (MainToolBar.btn_Prev != null) MainToolBar.btn_Prev.Enabled = enabled;
            if (MainToolBar.btn_Next != null) MainToolBar.btn_Next.Enabled = enabled;
            if (MainToolBar.btn_Last != null) MainToolBar.btn_Last.Enabled = enabled;
        }

        public enum RecordNavigationTarget { First, Previous, Next, Last }

        protected virtual string NavigationOrderColumn => null;
        protected virtual string NavigationWhereClause => null;

        public virtual void OnMoveFirst() => _ = NavigateRecordAsync(RecordNavigationTarget.First);
        public virtual void OnMovePrevious() => _ = NavigateRecordAsync(RecordNavigationTarget.Previous);
        public virtual void OnMoveNext() => _ = NavigateRecordAsync(RecordNavigationTarget.Next);
        public virtual void OnMoveLast() => _ = NavigateRecordAsync(RecordNavigationTarget.Last);

        protected virtual Task<bool> LoadRecordByIdAsync(object recordId) => Task.FromResult(false);

        private string ResolvePrimaryKeyColumnName()
        {
            if (!string.IsNullOrWhiteSpace(NavigationOrderColumn))
                return NavigationOrderColumn.Trim();

            if (!string.IsNullOrWhiteSpace(PrimaryIdFieldName))
            {
                var found = this.Controls.Find(PrimaryIdFieldName, true);
                if (found.Length > 0 && found[0].Tag is string tagName && !string.IsNullOrWhiteSpace(tagName))
                    return tagName.Trim();
                return PrimaryIdFieldName.Trim();
            }
            return string.Empty;
        }

        private string ReadCurrentPrimaryKeyText()
        {
            if (string.IsNullOrWhiteSpace(PrimaryIdFieldName)) return string.Empty;
            var found = this.Controls.Find(PrimaryIdFieldName, true);
            return found.Length > 0 ? (found[0].Text ?? string.Empty).Trim() : string.Empty;
        }

        protected async Task NavigateRecordAsync(RecordNavigationTarget target)
        {
            if (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit)
                return;

            string tableName = (MainTableName ?? string.Empty).Trim();
            string pkCol = ResolvePrimaryKeyColumnName();
            if (string.IsNullOrWhiteSpace(tableName) || string.IsNullOrWhiteSpace(pkCol))
                return;

            // حماية أسماء المعرفات (أحرف وأرقام و_ فقط)
            if (!System.Text.RegularExpressions.Regex.IsMatch(tableName, @"^[A-Za-z0-9_]+$") ||
                !System.Text.RegularExpressions.Regex.IsMatch(pkCol, @"^[A-Za-z0-9_]+$"))
                return;

            try
            {
                string currentVal = ReadCurrentPrimaryKeyText();
                object targetId = null;

                await Task.Run(() =>
                {
                    using (var conn = DatabaseHelper.GetConnection())
                    {
                        conn.Open();
                        string qTable = $"dbo.[{tableName}]";
                        string qCol = $"[{pkCol}]";
                        string baseWhere = string.IsNullOrWhiteSpace(NavigationWhereClause)
                            ? string.Empty
                            : $"({NavigationWhereClause})";
                        string sql;

                        using (var cmd = conn.CreateCommand())
                        {
                            if (target == RecordNavigationTarget.First ||
                                (target == RecordNavigationTarget.Next && string.IsNullOrWhiteSpace(currentVal)))
                            {
                                string w = string.IsNullOrEmpty(baseWhere) ? string.Empty : $"WHERE {baseWhere}";
                                sql = $"SELECT TOP 1 {qCol} FROM {qTable} {w} ORDER BY {qCol} ASC";
                            }
                            else if (target == RecordNavigationTarget.Last ||
                                     (target == RecordNavigationTarget.Previous && string.IsNullOrWhiteSpace(currentVal)))
                            {
                                string w = string.IsNullOrEmpty(baseWhere) ? string.Empty : $"WHERE {baseWhere}";
                                sql = $"SELECT TOP 1 {qCol} FROM {qTable} {w} ORDER BY {qCol} DESC";
                            }
                            else if (target == RecordNavigationTarget.Next)
                            {
                                string cond = $"{qCol} > @curr";
                                string w = string.IsNullOrEmpty(baseWhere) ? $"WHERE {cond}" : $"WHERE {baseWhere} AND {cond}";
                                sql = $"SELECT TOP 1 {qCol} FROM {qTable} {w} ORDER BY {qCol} ASC";
                                cmd.Parameters.AddWithValue("@curr", long.TryParse(currentVal, out long n) ? (object)n : currentVal);
                            }
                            else
                            {
                                string cond = $"{qCol} < @curr";
                                string w = string.IsNullOrEmpty(baseWhere) ? $"WHERE {cond}" : $"WHERE {baseWhere} AND {cond}";
                                sql = $"SELECT TOP 1 {qCol} FROM {qTable} {w} ORDER BY {qCol} DESC";
                                cmd.Parameters.AddWithValue("@curr", long.TryParse(currentVal, out long p) ? (object)p : currentVal);
                            }

                            cmd.CommandText = sql;
                            targetId = cmd.ExecuteScalar();
                        }
                    }
                });

                if (targetId == null || targetId == DBNull.Value)
                    return;

                await LoadRecordByIdAsync(targetId);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, $"{GetType().Name}.NavigateRecordAsync");
            }
        }

        protected virtual void OnTreeForm()
        {
            MainToolBar?.OpenQuickScreenNavigator();
        }

        private void OnTreeFormButtonClick(object sender, EventArgs e)
        {
            OnTreeForm();
        }

        public virtual void OnNew()
        {
            if (!HasScreenPermission(PermissionAction.Add))
            {
                MessageBox.Show("عذراً، لا تملك صلاحية الإضافة في هذه الشاشة.", "صلاحية غير متاحة", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            ClearFormFields(this);

            if (!string.IsNullOrEmpty(PrimaryIdFieldName))
            {
                var controls = this.Controls.Find(PrimaryIdFieldName, true);
                if (controls.Length > 0 && controls[0] is TextBox idField) idField.Text = GetNextId();
            }
            CurrentDocumentStatus = DocumentStatus.Draft;
            ChangeFormMode(FormMode.New);
        }

        public virtual async void OnEdit()
        {
            if (!HasScreenPermission(PermissionAction.Edit))
            {
                MessageBox.Show("عذراً، لا تملك صلاحية التعديل في هذه الشاشة.", "صلاحية غير متاحة", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (this.CurrentDocumentStatus == DocumentStatus.Posted)
            {
                MessageBox.Show("لا يمكن تعديل مستند مرحّل محاسبياً. يرجى فك الترحيل أولاً من إدارة الترحيل.", "حظر رقابي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (!await TryAcquireEditLockAsync())
                return;

            CaptureOriginalValues(this);
            ChangeFormMode(FormMode.Edit);
        }

        public virtual async void OnCancel()
        {
            DialogResult result = MessageBox.Show("هل أنت متأكد من إلغاء كافة التغييرات الحالية والتراجع؟", "تأكيد التراجع", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (result == DialogResult.No) return;

            await ReleaseActiveLockAsync();

            if (CurrentMode == FormMode.New)
            {
                ClearFormFields(this);
                ChangeFormMode(FormMode.View);
            }
            else if (CurrentMode == FormMode.Edit)
            {
                RestoreOriginalValues(this);
                ChangeFormMode(FormMode.RecordSelected);
            }
        }

        public virtual void OnSearch()
        {
            try
            {
                using (UniversalSearchForm searchForm = new UniversalSearchForm("البحث في النظام", ""))
                {
                    if (searchForm.ShowDialog(this) == DialogResult.OK)
                    {
                        ChangeFormMode(FormMode.RecordSelected);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء فتح نافذة البحث: " + ex.Message, "خطأ فني", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public virtual void OnClose() { this.Close(); }

        private void BaseEntryForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit)
            {
                DialogResult result = MessageBox.Show(
                    "الشاشة حالياً في وضع الإدخال أو التعديل ولم يتم حفظ التغييرات.\nهل تريد التراجع عن التغييرات ثم الخروج من الشاشة؟",
                    "تأكيد التراجع والخروج",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (result != DialogResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }

                ChangeFormMode(FormMode.View);
            }
        }

        private async void BaseEntryForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            StopLockHeartbeat();
            if (_lockHeartbeatTimer != null)
            {
                _lockHeartbeatTimer.Tick -= LockHeartbeatTimer_Tick;
                _lockHeartbeatTimer.Dispose();
                _lockHeartbeatTimer = null;
            }

            await ReleaseActiveLockAsync();
        }

        protected bool IsPeriodClosed(DateTime transactionDate)
        {
            return AlRowad_ERP.Data.SystemRepository.IsPeriodClosed(transactionDate);
        }

        protected bool ValidateFinancialPeriodBeforeSave(DateTime transactionDate)
        {
            if (IsPeriodClosed(transactionDate))
            {
                MessageBox.Show(SystemConstants.Messages.ClosedFinancialPeriod, "إقفال المحاسبة", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            return true;
        }

        protected virtual void CaptureOriginalValues(Control parent)
        {
            if (parent == this) _originalValues.Clear();
            foreach (Control c in parent.Controls)
            {
                if (c == MainToolBar || c == SettingsToolBar) continue;
                if (c is TextBox txt) _originalValues[c.Name] = txt.Text;
                else if (c is CheckBox chk) _originalValues[c.Name] = chk.Checked;
                else if (c is ComboBox cmb) _originalValues[c.Name] = cmb.SelectedIndex;
                else if (c is DateTimePicker dtp) _originalValues[c.Name] = dtp.Value;
                if (c.HasChildren) CaptureOriginalValues(c);
            }
        }

        protected virtual void RestoreOriginalValues(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c == MainToolBar || c == SettingsToolBar) continue;
                if (_originalValues.ContainsKey(c.Name))
                {
                    if (c is TextBox txt) txt.Text = _originalValues[c.Name]?.ToString();
                    else if (c is CheckBox chk) chk.Checked = Convert.ToBoolean(_originalValues[c.Name]);
                    else if (c is ComboBox cmb) cmb.SelectedIndex = Convert.ToInt32(_originalValues[c.Name]);
                    else if (c is DateTimePicker dtp) dtp.Value = Convert.ToDateTime(_originalValues[c.Name]);
                }
                if (c.HasChildren) RestoreOriginalValues(c);
            }
        }

        private void ApplySelectAllOnFocus(Control.ControlCollection controls)
        {
            foreach (Control ctrl in controls)
            {
                if (ctrl is TextBox txt)
                {
                    txt.Enter += (sender, e) => { txt.BeginInvoke(new Action(() => txt.SelectAll())); };
                    txt.MouseClick += (sender, e) => { if (txt.SelectionLength == 0) txt.SelectAll(); };
                }
                if (ctrl.HasChildren) ApplySelectAllOnFocus(ctrl.Controls);
            }
        }

        #region إدارة الاختصارات المركزية
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (AlRowad_ERP.UI.Helpers.ShortcutManager.HandleCommandKey(this, MainToolBar, ref msg, keyData))
            {
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
        #endregion

        #endregion

        #region التغذية الراجعة المرئية (Async UI Feedback)
        protected virtual void ShowLoading()
        {
            this.UseWaitCursor = true;
            Application.DoEvents();
        }

        protected virtual void HideLoading()
        {
            this.UseWaitCursor = false;
        }
        #endregion

        protected void LogError(Exception ex)
        {
            MessageBox.Show(ex.Message, "خطأ في النظام", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #region محرك قائمة الشبكة السياقية
        protected ContextMenuStrip gridContextMenu;
        private DataGridView _activeGridForMenu;
        private int _clickedRowIndex = -1;

        protected void AttachContextMenuToGrid(DataGridView grid)
        {
            if (gridContextMenu == null)
            {
                gridContextMenu = new ContextMenuStrip { RightToLeft = RightToLeft.Yes };
                var deleteOption = new ToolStripMenuItem("حذف السطر الحالي");
                deleteOption.Click += DeleteRowOption_Click;
                gridContextMenu.Items.Add(deleteOption);
            }

            grid.CellMouseDown += (sender, e) =>
            {
                if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    var clickedGrid = sender as DataGridView;
                    if (clickedGrid == null ||
                        this.CurrentMode == FormMode.View ||
                        this.CurrentMode == FormMode.RecordSelected ||
                        clickedGrid.ReadOnly ||
                        clickedGrid.Rows[e.RowIndex].IsNewRow)
                        return;

                    clickedGrid.ClearSelection();
                    clickedGrid.Rows[e.RowIndex].Selected = true;
                    clickedGrid.CurrentCell = clickedGrid.Rows[e.RowIndex].Cells[e.ColumnIndex];

                    _activeGridForMenu = clickedGrid;
                    _clickedRowIndex = e.RowIndex;
                    gridContextMenu.Show(Cursor.Position);
                }
            };
        }

        private void DeleteRowOption_Click(object sender, EventArgs e)
        {
            if (this.CurrentMode == FormMode.View ||
                this.CurrentMode == FormMode.RecordSelected ||
                _activeGridForMenu == null ||
                _activeGridForMenu.ReadOnly ||
                _clickedRowIndex < 0)
                return;

            if (MessageBox.Show("هل أنت متأكد من حذف هذا السطر؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _activeGridForMenu.Rows.RemoveAt(_clickedRowIndex);
                OnGridRowDeleted(_activeGridForMenu);
            }
        }

        protected virtual void OnGridRowDeleted(DataGridView grid) { }
        #endregion

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.BackColor = System.Drawing.Color.DarkBlue;
            this.ClientSize = new System.Drawing.Size(1082, 396);
            this.Name = "BaseEntryForm";
            this.ResumeLayout(false);
        }
    }
}