using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data;
using AlRowad_ERP.HelpForms;
using AlRowad_ERP.Models;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

using AlRowad_ERP.Core.Security;

namespace AlRowad_ERP.Forms
{
    [ScreenPermission("المخازن", "بيانات الأصناف", SortOrder = 310)]
    public partial class Items : BaseEntryForm
    {
        private readonly ItemRepository _itemRepo;

        private int _loadedItemId = 0;
        private byte[] _currentRowVersion;
        private string _originalAuditSummary = string.Empty;
        private string _lastSavedAuditSummary = string.Empty;

        private bool _isBusy = false;
        private bool _isSyncingBaseUnit = false;
        private bool _isLoadingItemData = false;
        private bool _isValidatingUnitCell = false;
        private bool _isUpdatingGridFlags = false;
        private bool _isGridConfigured = false;

        public Items()
        {
            InitializeComponent();
            PrimaryIdFieldName = "item_IDTextBox";
            MainTableName = SystemConstants.Tables.Items;
            _itemRepo = new ItemRepository();

            // منع تكرار حدث Load المربوط في المصمم
            this.Load -= Items_Load;
            this.Load += Items_Load;
        }

        private async void Items_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadUnitsDropdownAsync();
                ConfigureItemUnitsGridOnce();

                if (cmb_BaseUnit != null)
                {
                    cmb_BaseUnit.SelectedIndexChanged -= Cmb_BaseUnit_SelectedIndexChanged;
                    cmb_BaseUnit.SelectedIndexChanged += Cmb_BaseUnit_SelectedIndexChanged;
                }

                if (default_PriceTextBox != null)
                {
                    default_PriceTextBox.KeyPress -= NumericTextBox_KeyPress;
                    default_PriceTextBox.KeyPress += NumericTextBox_KeyPress;
                }

                ChangeFormMode(FormMode.View);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Items_Load");
                MessageBox.Show("حدث خطأ أثناء تحميل شاشة الأصناف: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F9 && (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit) &&
                dgv_ItemUnits != null && dgv_ItemUnits.CurrentCell != null &&
                (dgv_ItemUnits.Focused || dgv_ItemUnits.ContainsFocus))
            {
                string colName = dgv_ItemUnits.Columns[dgv_ItemUnits.CurrentCell.ColumnIndex].Name;
                if (colName == "Unit_Name" || colName == "Unit_ID")
                {
                    OpenUnitSearchForGridRow(dgv_ItemUnits.CurrentCell.RowIndex);
                    return true;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        #region إعداد وتنسيق شبكة العبوات (لمرة واحدة)

        private void ConfigureItemUnitsGridOnce()
        {
            if (dgv_ItemUnits == null || _isGridConfigured) return;

            dgv_ItemUnits.AutoGenerateColumns = false;
            dgv_ItemUnits.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgv_ItemUnits.AllowUserToResizeColumns = false;
            dgv_ItemUnits.AllowUserToOrderColumns = false;
            dgv_ItemUnits.AllowUserToResizeRows = false;
            dgv_ItemUnits.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            if (dgv_ItemUnits.Columns.Contains("Unit_ID"))
                dgv_ItemUnits.Columns["Unit_ID"].Visible = false;

            if (!dgv_ItemUnits.Columns.Contains("Unit_Name"))
            {
                var unitNameCol = new DataGridViewTextBoxColumn
                {
                    Name = "Unit_Name",
                    HeaderText = "الوحدة",
                    Width = 140
                };
                int insertIndex = dgv_ItemUnits.Columns.Contains("Unit_ID") ? dgv_ItemUnits.Columns["Unit_ID"].Index + 1 : 0;
                dgv_ItemUnits.Columns.Insert(insertIndex, unitNameCol);
            }

            var fixedWidths = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
            {
                { "Unit_Name", 140 },
                { "Conversion_Factor", 110 },
                { "Barcode", 160 },
                { "Sales_Price", 120 },
                { "Is_Default_Sale", 95 },
                { "Is_Default_Purchase", 95 },
                { "Is_Active", 90 }
            };

            foreach (DataGridViewColumn col in dgv_ItemUnits.Columns)
            {
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                col.Resizable = DataGridViewTriState.False;
                if (fixedWidths.TryGetValue(col.Name, out int w))
                    col.Width = w;
            }

            UIHelper.FormatGridColumns(dgv_ItemUnits, NumericCategory.AccountingAmount, "Sales_Price");

            dgv_ItemUnits.DataError -= dgv_ItemUnits_DataError;
            dgv_ItemUnits.DataError += dgv_ItemUnits_DataError;

            dgv_ItemUnits.CurrentCellDirtyStateChanged -= dgv_ItemUnits_CurrentCellDirtyStateChanged;
            dgv_ItemUnits.CurrentCellDirtyStateChanged += dgv_ItemUnits_CurrentCellDirtyStateChanged;

            dgv_ItemUnits.CellValueChanged -= dgv_ItemUnits_CellValueChanged;
            dgv_ItemUnits.CellValueChanged += dgv_ItemUnits_CellValueChanged;

            dgv_ItemUnits.CellValidating -= dgv_ItemUnits_CellValidating;
            dgv_ItemUnits.CellValidating += dgv_ItemUnits_CellValidating;

            dgv_ItemUnits.CellEndEdit -= dgv_ItemUnits_CellEndEdit;
            dgv_ItemUnits.CellEndEdit += dgv_ItemUnits_CellEndEdit;

            dgv_ItemUnits.EditingControlShowing -= dgv_ItemUnits_EditingControlShowing;
            dgv_ItemUnits.EditingControlShowing += dgv_ItemUnits_EditingControlShowing;

            dgv_ItemUnits.UserDeletingRow -= dgv_ItemUnits_UserDeletingRow;
            dgv_ItemUnits.UserDeletingRow += dgv_ItemUnits_UserDeletingRow;

            dgv_ItemUnits.CellDoubleClick -= dgv_ItemUnits_CellDoubleClick;
            dgv_ItemUnits.CellDoubleClick += dgv_ItemUnits_CellDoubleClick;

            _isGridConfigured = true;
        }

        private void dgv_ItemUnits_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            e.Cancel = true;
        }

        private void dgv_ItemUnits_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            // التثبيت الفوري لأعمدة الـ CheckBox فقط لمنع إرباك الكتابة النصية والرقمية
            if (dgv_ItemUnits != null && dgv_ItemUnits.IsCurrentCellDirty &&
                dgv_ItemUnits.CurrentCell is DataGridViewCheckBoxCell)
            {
                dgv_ItemUnits.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgv_ItemUnits_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgv_ItemUnits?.CurrentCell == null || !(e.Control is TextBox txt)) return;

            txt.KeyPress -= NumericTextBox_KeyPress;
            string colName = dgv_ItemUnits.Columns[dgv_ItemUnits.CurrentCell.ColumnIndex].Name;
            if (colName == "Conversion_Factor" || colName == "Sales_Price")
            {
                txt.KeyPress += NumericTextBox_KeyPress;
            }
        }

        private void NumericTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;

            if (sender is TextBox txt && e.KeyChar == '.' && txt.Text.IndexOf('.') > -1)
                e.Handled = true;
        }

        private void dgv_ItemUnits_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (e.Row == null || e.Row.IsNewRow) return;

            int baseUnitId = GetSelectedBaseUnitId();
            if (baseUnitId > 0 && GetRowUnitId(e.Row) == baseUnitId)
            {
                MessageBox.Show("لا يمكن حذف سطر الوحدة الأساسية للصنف من جدول العبوات.", "حماية الوحدة الأساسية", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                e.Cancel = true;
            }
        }

        private void dgv_ItemUnits_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if ((CurrentMode != FormMode.New && CurrentMode != FormMode.Edit) || dgv_ItemUnits == null || e.RowIndex < 0) return;

            string colName = dgv_ItemUnits.Columns[e.ColumnIndex].Name;
            if (colName == "Unit_Name" || colName == "Unit_ID")
                OpenUnitSearchForGridRow(e.RowIndex);
        }

        private void dgv_ItemUnits_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_isLoadingItemData || _isValidatingUnitCell || _isUpdatingGridFlags || _isSyncingBaseUnit || dgv_ItemUnits == null) return;
            if (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit) return;
            if (e.RowIndex < 0 || e.RowIndex >= dgv_ItemUnits.Rows.Count || e.ColumnIndex < 0) return;

            var changedRow = dgv_ItemUnits.Rows[e.RowIndex];
            if (changedRow.IsNewRow) return;

            string colName = dgv_ItemUnits.Columns[e.ColumnIndex].Name;

            if (colName == "Is_Default_Sale" || colName == "Is_Default_Purchase")
            {
                bool isChecked = changedRow.Cells[colName]?.Value != null && Convert.ToBoolean(changedRow.Cells[colName].Value);
                if (!isChecked) return;

                _isUpdatingGridFlags = true;
                try
                {
                    foreach (DataGridViewRow row in dgv_ItemUnits.Rows)
                    {
                        if (row.IsNewRow || row.Index == e.RowIndex) continue;
                        row.Cells[colName].Value = false;
                    }
                }
                finally
                {
                    _isUpdatingGridFlags = false;
                }
            }
            else if (colName == "Is_Active")
            {
                // عمود Is_Active عنوانه في الواجهة «ايقاف»: مؤشّر (true) = موقوف، غير مؤشّر (false) = نشط
                ApplyRowVisualState(changedRow);
            }
        }

        private void ApplyRowVisualState(DataGridViewRow row)
        {
            if (row == null || row.IsNewRow || dgv_ItemUnits == null) return;

            bool isStopped = row.Cells["Is_Active"]?.Value != null && Convert.ToBoolean(row.Cells["Is_Active"].Value);
            row.DefaultCellStyle.BackColor = isStopped ? Color.FromArgb(240, 240, 240) : Color.White;

            bool isEditable = (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit);
            int baseUnitId = GetSelectedBaseUnitId();
            bool isBaseRow = (baseUnitId > 0 && GetRowUnitId(row) == baseUnitId);

            if (isEditable && dgv_ItemUnits.Columns.Contains("Conversion_Factor"))
            {
                row.Cells["Conversion_Factor"].ReadOnly = isBaseRow;
                row.Cells["Conversion_Factor"].Style.BackColor = isBaseRow ? Color.FromArgb(230, 230, 230) : row.DefaultCellStyle.BackColor;
            }
        }

        private void ApplyVisualStateToAllRows()
        {
            if (dgv_ItemUnits == null) return;
            foreach (DataGridViewRow row in dgv_ItemUnits.Rows)
            {
                if (!row.IsNewRow) ApplyRowVisualState(row);
            }
        }

        private void OpenUnitSearchForGridRow(int rowIndex)
        {
            if (dgv_ItemUnits == null || rowIndex < 0 || rowIndex >= dgv_ItemUnits.Rows.Count) return;

            int baseUnitId = GetSelectedBaseUnitId();
            if (rowIndex < dgv_ItemUnits.Rows.Count && !dgv_ItemUnits.Rows[rowIndex].IsNewRow &&
                baseUnitId > 0 && GetRowUnitId(dgv_ItemUnits.Rows[rowIndex]) == baseUnitId)
            {
                MessageBox.Show("لتغيير الوحدة الأساسية للصنف، استخدم قائمة «وحدة الصنف الرئيسية» في الأعلى.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var search = new UniversalSearchForm("دليل الوحدات (F9)", _itemRepo.GetUnitsSearchQuery()))
            {
                if (search.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(search.المعرف_المختار))
                {
                    int selectedUnitId = Convert.ToInt32(search.المعرف_المختار);
                    string selectedUnitName = search.الاسم_المختار?.ToString() ?? string.Empty;

                    if (IsUnitDuplicateInGrid(selectedUnitId, rowIndex))
                    {
                        MessageBox.Show("لا يمكن تكرار نفس الوحدة لنفس الصنف داخل جدول العبوات.", "منع التكرار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    _isValidatingUnitCell = true;
                    try
                    {
                        var row = dgv_ItemUnits.Rows[rowIndex];
                        if (row.IsNewRow)
                        {
                            int newIdx = dgv_ItemUnits.Rows.Add();
                            row = dgv_ItemUnits.Rows[newIdx];
                        }

                        row.Cells["Unit_ID"].Value = selectedUnitId;
                        row.Cells["Unit_Name"].Value = selectedUnitName;
                        if (row.Cells["Is_Active"].Value == null)
                            row.Cells["Is_Active"].Value = false; // غير مؤشّر على «ايقاف» = نشط

                        ApplyRowVisualState(row);
                    }
                    finally
                    {
                        _isValidatingUnitCell = false;
                    }
                }
            }
        }

        // التحقق المتزامن فقط في CellValidating حتى يعمل e.Cancel = true بكفاءة 100% في WinForms
        private void dgv_ItemUnits_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (_isLoadingItemData || _isValidatingUnitCell || _isSyncingBaseUnit || dgv_ItemUnits == null) return;
            if (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit) return;
            if (e.RowIndex < 0 || e.RowIndex >= dgv_ItemUnits.Rows.Count) return;

            var row = dgv_ItemUnits.Rows[e.RowIndex];
            if (row.IsNewRow) return;

            string colName = dgv_ItemUnits.Columns[e.ColumnIndex].Name;
            string formatted = e.FormattedValue?.ToString()?.Trim() ?? string.Empty;

            if (colName == "Conversion_Factor")
            {
                if (string.IsNullOrWhiteSpace(formatted)) return;

                int baseUnitId = GetSelectedBaseUnitId();
                int rowUnitId = GetRowUnitId(row);

                if (!decimal.TryParse(formatted, out decimal factor) || factor <= 0m)
                {
                    MessageBox.Show("يجب إدخال معامل تحويل صحيح أكبر من الصفر.", "تحقق من المعامل", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                    return;
                }

                if (baseUnitId > 0 && rowUnitId == baseUnitId && factor != 1m)
                {
                    MessageBox.Show("معامل الوحدة الرئيسية ثابت ويساوي 1 ولا يمكن تغييره.", "تحقق من المعامل", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                    return;
                }

                if (rowUnitId > 0 && rowUnitId != baseUnitId && factor == 1m)
                {
                    MessageBox.Show("معامل التحويل (1) مخصص للوحدة الرئيسية فقط ولا يجوز إعطاؤه لوحدة أخرى.", "تحقق من المعامل", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                }
            }
            else if (colName == "Sales_Price")
            {
                if (string.IsNullOrWhiteSpace(formatted)) return;

                if (!decimal.TryParse(formatted, out decimal price) || price < 0m)
                {
                    MessageBox.Show("يجب إدخال سعر بيع صحيح غير سالب.", "تحقق من السعر", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                }
            }
        }

        // التحقق اللامتزامن من اسم الوحدة في CellEndEdit (آمن 100% مع async/await)
        private async void dgv_ItemUnits_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (_isLoadingItemData || _isValidatingUnitCell || _isSyncingBaseUnit || dgv_ItemUnits == null) return;
            if (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit) return;
            if (e.RowIndex < 0 || e.RowIndex >= dgv_ItemUnits.Rows.Count) return;

            var row = dgv_ItemUnits.Rows[e.RowIndex];
            if (row.IsNewRow) return;

            if (dgv_ItemUnits.Columns[e.ColumnIndex].Name != "Unit_Name") return;

            try
            {
                string enteredText = row.Cells["Unit_Name"].Value?.ToString()?.Trim() ?? string.Empty;
                var idCell = row.Cells["Unit_ID"];
                var nameCell = row.Cells["Unit_Name"];

                if (string.IsNullOrWhiteSpace(enteredText))
                {
                    idCell.Value = DBNull.Value;
                    return;
                }

                _isValidatingUnitCell = true;
                DataTable dtUnit = await _itemRepo.GetUnitByNameAsync(enteredText);

                if (dtUnit != null && dtUnit.Rows.Count > 0)
                {
                    int foundUnitId = Convert.ToInt32(dtUnit.Rows[0][SystemConstants.Columns.Unit_ID]);
                    string canonicalUnitName = dtUnit.Rows[0][SystemConstants.Columns.Unit_Name].ToString();

                    if (IsUnitDuplicateInGrid(foundUnitId, e.RowIndex))
                    {
                        MessageBox.Show("لا يمكن تكرار نفس الوحدة لنفس الصنف داخل جدول العبوات.", "منع التكرار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        idCell.Value = DBNull.Value;
                        nameCell.Value = string.Empty;
                        return;
                    }

                    idCell.Value = foundUnitId;
                    nameCell.Value = canonicalUnitName;
                    if (row.Cells["Is_Active"].Value == null)
                        row.Cells["Is_Active"].Value = false; // نشط افتراضياً

                    ApplyRowVisualState(row);
                }
                else
                {
                    MessageBox.Show("هذه الوحدة غير متوفرة في دليل الوحدات (اضغط F9 للبحث).", "تحقق من الوحدة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    idCell.Value = DBNull.Value;
                    nameCell.Value = string.Empty;
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Items.dgv_ItemUnits_CellEndEdit");
                MessageBox.Show("خطأ أثناء التحقق من الوحدة: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isValidatingUnitCell = false;
            }
        }

        private int GetRowUnitId(DataGridViewRow row)
        {
            if (row == null || row.IsNewRow || row.DataGridView == null || !row.DataGridView.Columns.Contains("Unit_ID"))
                return 0;

            var val = row.Cells["Unit_ID"]?.Value;
            if (val != null && val != DBNull.Value && int.TryParse(val.ToString(), out int unitId) && unitId > 0)
                return unitId;

            return 0;
        }

        private bool IsUnitDuplicateInGrid(int unitId, int excludeRowIndex)
        {
            if (dgv_ItemUnits == null || unitId <= 0) return false;

            foreach (DataGridViewRow row in dgv_ItemUnits.Rows)
            {
                if (row.IsNewRow || row.Index == excludeRowIndex) continue;
                if (GetRowUnitId(row) == unitId) return true;
            }
            return false;
        }

        private void Cmb_BaseUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingItemData || _isSyncingBaseUnit) return;
            if (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit) return;

            int baseUnitId = GetSelectedBaseUnitId();
            string baseUnitName = cmb_BaseUnit?.Text?.Trim() ?? string.Empty;
            if (baseUnitId > 0)
            {
                EnsureBaseUnitRowInGrid(baseUnitId, baseUnitName);
            }
        }

        private int GetSelectedBaseUnitId()
        {
            if (cmb_BaseUnit != null && cmb_BaseUnit.SelectedValue != null &&
                !(cmb_BaseUnit.SelectedValue is DataRowView) &&
                int.TryParse(cmb_BaseUnit.SelectedValue.ToString(), out int unitId) && unitId > 0)
            {
                return unitId;
            }
            return 0;
        }

        private void EnsureBaseUnitRowInGrid(int baseUnitId, string baseUnitName)
        {
            if (dgv_ItemUnits == null || baseUnitId <= 0) return;

            _isSyncingBaseUnit = true;
            try
            {
                decimal.TryParse(default_PriceTextBox?.Text, out decimal defaultPrice);
                DataGridViewRow existingBaseRow = null;

                foreach (DataGridViewRow row in dgv_ItemUnits.Rows)
                {
                    if (row.IsNewRow) continue;
                    if (GetRowUnitId(row) == baseUnitId)
                    {
                        existingBaseRow = row;
                        break;
                    }
                }

                if (existingBaseRow != null)
                {
                    existingBaseRow.Cells["Unit_ID"].Value = baseUnitId;
                    existingBaseRow.Cells["Unit_Name"].Value = baseUnitName;
                    existingBaseRow.Cells["Conversion_Factor"].Value = 1m;
                    if (existingBaseRow.Cells["Is_Active"].Value == null)
                        existingBaseRow.Cells["Is_Active"].Value = false; // غير موقوف = نشط
                }
                else
                {
                    int newIdx = dgv_ItemUnits.Rows.Add();
                    var newRow = dgv_ItemUnits.Rows[newIdx];
                    newRow.Cells["Unit_ID"].Value = baseUnitId;
                    newRow.Cells["Unit_Name"].Value = baseUnitName;
                    newRow.Cells["Conversion_Factor"].Value = 1m;
                    newRow.Cells["Barcode"].Value = string.Empty;
                    newRow.Cells["Sales_Price"].Value = defaultPrice;
                    newRow.Cells["Is_Default_Sale"].Value = true;
                    newRow.Cells["Is_Default_Purchase"].Value = true;
                    newRow.Cells["Is_Active"].Value = false; // غير موقوف = نشط
                }

                ApplyVisualStateToAllRows();
            }
            finally
            {
                _isSyncingBaseUnit = false;
            }
        }

        #endregion

        #region التحميل والبحث وإدارة الحالة

        private async Task LoadUnitsDropdownAsync()
        {
            if (cmb_BaseUnit != null)
            {
                DataTable dtUnits = await _itemRepo.GetUnitsForDropdownAsync();
                cmb_BaseUnit.DataSource = dtUnits;
                cmb_BaseUnit.DisplayMember = "Unit_Name";
                cmb_BaseUnit.ValueMember = "Unit_ID";
                cmb_BaseUnit.SelectedIndex = -1;
            }
        }

        private void ResetToViewMode()
        {
            _loadedItemId = 0;
            _currentRowVersion = null;
            _originalAuditSummary = string.Empty;
            _lastSavedAuditSummary = string.Empty;

            _isLoadingItemData = true;
            try
            {
                ClearFormFields(this);
                if (cmb_BaseUnit != null) cmb_BaseUnit.SelectedIndex = -1;
                if (dgv_ItemUnits != null) dgv_ItemUnits.Rows.Clear();
            }
            finally
            {
                _isLoadingItemData = false;
            }

            ChangeFormMode(FormMode.View);
        }

        private async Task LoadSingleItemDataAsync(int itemId)
        {
            _isBusy = true;
            _isLoadingItemData = true;
            try
            {
                DataTable dt = await _itemRepo.GetItemByIdAsync(itemId);
                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "هذا الصنف لم يعد موجوداً في قاعدة البيانات (ربما تم حذفه من شاشة أخرى).\nسيتم إرجاع الشاشة لوضع العرض.",
                        "صنف محذوف",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    await OnAfterDeleteAsync();
                    return;
                }

                DataRow row = dt.Rows[0];
                _loadedItemId = Convert.ToInt32(row[SystemConstants.Columns.Item_ID]);
                _currentRowVersion = (dt.Columns.Contains("RowVersion") && row["RowVersion"] != DBNull.Value)
                    ? (byte[])row["RowVersion"]
                    : null;

                item_IDTextBox.Text = _loadedItemId.ToString();
                item_NameTextBox.Text = row[SystemConstants.Columns.Item_Name]?.ToString() ?? string.Empty;
                default_PriceTextBox.Text = row[SystemConstants.Columns.Default_Price] != DBNull.Value
                    ? Convert.ToDecimal(row[SystemConstants.Columns.Default_Price]).ToString("F2")
                    : "0.00";

                if (cmb_BaseUnit != null)
                {
                    if (row[SystemConstants.Columns.Base_Unit_ID] != DBNull.Value)
                        cmb_BaseUnit.SelectedValue = row[SystemConstants.Columns.Base_Unit_ID];
                    else
                        cmb_BaseUnit.SelectedIndex = -1;
                }

                if (txt_CreatedBy != null) txt_CreatedBy.Text = FormatUserInfo(row[SystemConstants.Columns.Created_By], row["CreatedByName"]);
                if (txt_CreatedAt != null) txt_CreatedAt.Text = row[SystemConstants.Columns.Created_At] != DBNull.Value ? Convert.ToDateTime(row[SystemConstants.Columns.Created_At]).ToString("yyyy/MM/dd  hh:mm tt") : string.Empty;
                if (txt_UpdatedBy != null) txt_UpdatedBy.Text = FormatUserInfo(row[SystemConstants.Columns.Updated_By], row["UpdatedByName"]);
                if (txt_UpdatedAt != null) txt_UpdatedAt.Text = row[SystemConstants.Columns.Updated_At] != DBNull.Value ? Convert.ToDateTime(row[SystemConstants.Columns.Updated_At]).ToString("yyyy/MM/dd  hh:mm tt") : string.Empty;

                if (dgv_ItemUnits != null)
                {
                    dgv_ItemUnits.Rows.Clear();
                    DataTable dtUnits = await _itemRepo.GetItemUnitsByItemIdAsync(_loadedItemId);
                    if (dtUnits != null)
                    {
                        foreach (DataRow dr in dtUnits.Rows)
                        {
                            int idx = dgv_ItemUnits.Rows.Add();
                            var gRow = dgv_ItemUnits.Rows[idx];
                            gRow.Cells["Unit_ID"].Value = dr["Unit_ID"] != DBNull.Value ? Convert.ToInt32(dr["Unit_ID"]) : 0;
                            gRow.Cells["Unit_Name"].Value = dr["Unit_Name"] != DBNull.Value ? dr["Unit_Name"].ToString() : string.Empty;
                            gRow.Cells["Conversion_Factor"].Value = dr["Conversion_Factor"] != DBNull.Value ? Convert.ToDecimal(dr["Conversion_Factor"]) : 1m;
                            gRow.Cells["Barcode"].Value = dr["Barcode"] != DBNull.Value ? dr["Barcode"].ToString() : string.Empty;
                            gRow.Cells["Sales_Price"].Value = dr["Sales_Price"] != DBNull.Value ? Convert.ToDecimal(dr["Sales_Price"]) : 0m;
                            gRow.Cells["Is_Default_Sale"].Value = dr["Is_Default_Sale"] != DBNull.Value && Convert.ToBoolean(dr["Is_Default_Sale"]);
                            gRow.Cells["Is_Default_Purchase"].Value = dr["Is_Default_Purchase"] != DBNull.Value && Convert.ToBoolean(dr["Is_Default_Purchase"]);

                            // عكس المنطق بدقة: في DB (Is_Active = 1 نشط) -> في عمود «ايقاف» بالواجهة (false غير موقوف)
                            bool isActiveDb = dr["Is_Active"] == DBNull.Value || Convert.ToBoolean(dr["Is_Active"]);
                            gRow.Cells["Is_Active"].Value = !isActiveDb;
                        }
                    }
                }

                _originalAuditSummary = ItemRepository.BuildItemAuditSummary(BuildModelFromForm());
                _lastSavedAuditSummary = string.Empty;

                ChangeFormMode(FormMode.RecordSelected);
                ApplyVisualStateToAllRows();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Items.LoadSingleItemDataAsync");
                MessageBox.Show("حدث خطأ أثناء تحميل بيانات الصنف: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingItemData = false;
                _isBusy = false;
            }
        }

        protected override void LockControls(Control parent, bool isReadOnly)
        {
            base.LockControls(parent, isReadOnly);

            if (item_IDTextBox != null) item_IDTextBox.ReadOnly = true;

            if (dgv_ItemUnits != null)
            {
                dgv_ItemUnits.Enabled = true;
                dgv_ItemUnits.ReadOnly = isReadOnly;
                dgv_ItemUnits.AllowUserToAddRows = !isReadOnly;
                dgv_ItemUnits.AllowUserToDeleteRows = !isReadOnly;
                ApplyVisualStateToAllRows();
            }

            if (txt_CreatedBy != null) txt_CreatedBy.ReadOnly = true;
            if (txt_CreatedAt != null) txt_CreatedAt.ReadOnly = true;
            if (txt_UpdatedBy != null) txt_UpdatedBy.ReadOnly = true;
            if (txt_UpdatedAt != null) txt_UpdatedAt.ReadOnly = true;
        }

        #endregion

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
