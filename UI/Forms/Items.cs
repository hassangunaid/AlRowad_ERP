using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Data;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.Forms
{
    public partial class Items : BaseEntryForm
    {
        private readonly ItemRepository _itemRepo;
        private bool _isSyncingBaseUnit = false;
        private bool _isLoadingItemData = false;
        private bool _isValidatingUnitCell = false;

        public Items()
        {
            InitializeComponent();
            PrimaryIdFieldName = "item_IDTextBox";
            MainTableName = SystemConstants.Tables.Items;
            _itemRepo = new ItemRepository();
        }

        private async void Items_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadUnitsDropdownAsync();
                ConfigureItemUnitsGrid();

                if (cmb_BaseUnit != null)
                {
                    cmb_BaseUnit.SelectedIndexChanged -= Cmb_BaseUnit_SelectedIndexChanged;
                    cmb_BaseUnit.SelectedIndexChanged += Cmb_BaseUnit_SelectedIndexChanged;
                }

                ChangeFormMode(FormMode.View);
            }
            catch (Exception ex)
            {
                LogError(ex);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F9 && (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit) &&
                dgv_ItemUnits != null && dgv_ItemUnits.Focused && dgv_ItemUnits.CurrentCell != null)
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

        private void ConfigureItemUnitsGrid()
        {
            if (dgv_ItemUnits == null) return;

            dgv_ItemUnits.AutoGenerateColumns = false;
            dgv_ItemUnits.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgv_ItemUnits.AllowUserToResizeColumns = false;
            dgv_ItemUnits.AllowUserToOrderColumns = false;
            dgv_ItemUnits.AllowUserToResizeRows = false;
            dgv_ItemUnits.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv_ItemUnits.CellValueChanged -= dgv_ItemUnits_CellValueChanged;
            dgv_ItemUnits.CellValueChanged += dgv_ItemUnits_CellValueChanged;

            if (dgv_ItemUnits.Columns.Contains("Unit_ID"))
            {
                dgv_ItemUnits.Columns["Unit_ID"].Visible = false;
            }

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

            Dictionary<string, int> fixedWidths = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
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
                {
                    col.Width = w;
                }
            }

            dgv_ItemUnits.CellValidating -= dgv_ItemUnits_CellValidating;
            dgv_ItemUnits.CellValidating += dgv_ItemUnits_CellValidating;

            dgv_ItemUnits.CurrentCellDirtyStateChanged -= dgv_ItemUnits_CurrentCellDirtyStateChanged;
            dgv_ItemUnits.CurrentCellDirtyStateChanged += dgv_ItemUnits_CurrentCellDirtyStateChanged;
        }

        private void dgv_ItemUnits_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgv_ItemUnits != null && dgv_ItemUnits.IsCurrentCellDirty)
            {
                dgv_ItemUnits.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }
        private bool _isUpdatingDefaultFlags = false;

        private void dgv_ItemUnits_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_isLoadingItemData || _isValidatingUnitCell || _isUpdatingDefaultFlags || dgv_ItemUnits == null) return;
            if (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit) return;
            if (e.RowIndex < 0 || e.RowIndex >= dgv_ItemUnits.Rows.Count || e.ColumnIndex < 0) return;

            var changedRow = dgv_ItemUnits.Rows[e.RowIndex];
            if (changedRow.IsNewRow) return;

            string colName = dgv_ItemUnits.Columns[e.ColumnIndex].Name;
            if (colName != "Is_Default_Sale" && colName != "Is_Default_Purchase") return;

            bool isChecked = changedRow.Cells[colName]?.Value != null && Convert.ToBoolean(changedRow.Cells[colName].Value);
            if (!isChecked) return;

            _isUpdatingDefaultFlags = true;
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
                _isUpdatingDefaultFlags = false;
            }
        }
        private void OpenUnitSearchForGridRow(int rowIndex)
        {
            if (dgv_ItemUnits == null || rowIndex < 0 || rowIndex >= dgv_ItemUnits.Rows.Count) return;

            string query = $@"SELECT {SystemConstants.Columns.Unit_ID} AS [رقم الوحدة],
                                    {SystemConstants.Columns.Unit_Name} AS [اسم الوحدة]
                             FROM {SystemConstants.Tables.Units}
                             WHERE {SystemConstants.Columns.Is_Deleted} = 0";

            using (var search = new AlRowad_ERP.HelpForms.UniversalSearchForm("دليل الوحدات (F9)", query))
            {
                if (search.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(search.المعرف_المختار))
                {
                    int selectedUnitId = Convert.ToInt32(search.المعرف_المختار);
                    string selectedUnitName = search.الاسم_المختار?.ToString() ?? string.Empty;

                    if (IsUnitDuplicateInGrid(selectedUnitId, rowIndex))
                    {
                        MessageBox.Show("لا يمكن تكرار نفس الوحدة لنفس الصنف داخل جدول العبوات.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    _isValidatingUnitCell = true;
                    try
                    {
                        var row = dgv_ItemUnits.Rows[rowIndex];
                        row.Cells["Unit_ID"].Value = selectedUnitId;
                        row.Cells["Unit_Name"].Value = selectedUnitName;
                    }
                    finally
                    {
                        _isValidatingUnitCell = false;
                    }
                }
            }
        }

        private async void dgv_ItemUnits_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (_isLoadingItemData || _isValidatingUnitCell || dgv_ItemUnits == null) return;
            if (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit) return;
            if (e.RowIndex < 0 || e.RowIndex >= dgv_ItemUnits.Rows.Count) return;

            var row = dgv_ItemUnits.Rows[e.RowIndex];
            if (row.IsNewRow) return;

            string colName = dgv_ItemUnits.Columns[e.ColumnIndex].Name;

            if (colName == "Unit_Name")
            {
                string enteredText = e.FormattedValue?.ToString()?.Trim() ?? string.Empty;
                var idCell = row.Cells["Unit_ID"];
                var nameCell = row.Cells["Unit_Name"];

                if (string.IsNullOrWhiteSpace(enteredText))
                {
                    idCell.Value = DBNull.Value;
                    return;
                }

                int currentUnitId = GetRowUnitId(row);
                if (currentUnitId > 0 && string.Equals(nameCell.Value?.ToString()?.Trim(), enteredText, StringComparison.OrdinalIgnoreCase))
                {
                    if (IsUnitDuplicateInGrid(currentUnitId, e.RowIndex))
                    {
                        MessageBox.Show("لا يمكن تكرار نفس الوحدة لنفس الصنف داخل جدول العبوات.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        e.Cancel = true;
                    }
                    return;
                }

                _isValidatingUnitCell = true;
                try
                {
                    DataTable dtUnit = await _itemRepo.GetUnitByNameAsync(enteredText);
                    if (dtUnit != null && dtUnit.Rows.Count > 0)
                    {
                        int foundUnitId = Convert.ToInt32(dtUnit.Rows[0][SystemConstants.Columns.Unit_ID]);
                        string canonicalUnitName = dtUnit.Rows[0][SystemConstants.Columns.Unit_Name].ToString();

                        if (IsUnitDuplicateInGrid(foundUnitId, e.RowIndex))
                        {
                            MessageBox.Show("لا يمكن تكرار نفس الوحدة لنفس الصنف داخل جدول العبوات.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            idCell.Value = DBNull.Value;
                            nameCell.Value = string.Empty;
                            e.Cancel = true;
                            return;
                        }

                        idCell.Value = foundUnitId;
                        nameCell.Value = canonicalUnitName;
                    }
                    else
                    {
                        MessageBox.Show("هذه الوحدة غير متوفرة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        idCell.Value = DBNull.Value;
                        nameCell.Value = string.Empty;
                        e.Cancel = true;
                    }
                }
                finally
                {
                    _isValidatingUnitCell = false;
                }
            }
            else if (colName == "Conversion_Factor")
            {
                int baseUnitId = GetSelectedBaseUnitId();
                int rowUnitId = GetRowUnitId(row);

                if (!decimal.TryParse(e.FormattedValue?.ToString(), out decimal factor) || factor <= 0m)
                {
                    MessageBox.Show("يجب إدخال معامل تحويل صحيح أكبر من الصفر.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                    return;
                }

                if (baseUnitId > 0 && rowUnitId == baseUnitId && factor != 1m)
                {
                    MessageBox.Show("معامل الوحدة الرئيسية ثابت ويساوي 1 ولا يمكن تغييره.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                    return;
                }

                if (rowUnitId != baseUnitId && factor == 1m)
                {
                    MessageBox.Show("معامل التحويل (1) مخصص للوحدة الرئيسية فقط ولا يجوز إعطاؤه لوحدة أخرى.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.Cancel = true;
                }
            }
        }

        private int GetRowUnitId(DataGridViewRow row)
        {
            if (row == null || row.IsNewRow || !row.DataGridView.Columns.Contains("Unit_ID")) return 0;
            var val = row.Cells["Unit_ID"]?.Value;
            if (val != null && val != DBNull.Value && int.TryParse(val.ToString(), out int unitId) && unitId > 0)
            {
                return unitId;
            }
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
                        existingBaseRow.Cells["Is_Active"].Value = true;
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
                    newRow.Cells["Is_Active"].Value = true;
                }
            }
            finally
            {
                _isSyncingBaseUnit = false;
            }
        }

        private string FormatUserInfo(object userIdObj, object userNameObj)
        {
            if (userIdObj == null || userIdObj == DBNull.Value || Convert.ToInt32(userIdObj) == 0) return "";
            string name = (userNameObj != null && userNameObj != DBNull.Value) ? userNameObj.ToString() : "مجهول";
            return $"{name} || {userIdObj}";
        }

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

        private async Task LoadSingleItemDataAsync(int itemId)
        {
            _isLoadingItemData = true;
            try
            {
                DataTable dt = await _itemRepo.GetItemByIdAsync(itemId);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    item_IDTextBox.Text = row[SystemConstants.Columns.Item_ID].ToString();
                    item_NameTextBox.Text = row[SystemConstants.Columns.Item_Name].ToString();
                    default_PriceTextBox.Text = Convert.ToDecimal(row[SystemConstants.Columns.Default_Price]).ToString("F2");

                    if (cmb_BaseUnit != null && row[SystemConstants.Columns.Base_Unit_ID] != DBNull.Value)
                    {
                        cmb_BaseUnit.SelectedValue = row[SystemConstants.Columns.Base_Unit_ID];
                    }

                    Control[] cBy = this.Controls.Find("txt_CreatedBy", true); if (cBy.Length > 0) cBy[0].Text = FormatUserInfo(row[SystemConstants.Columns.Created_By], row["CreatedByName"]);
                    Control[] cAt = this.Controls.Find("txt_CreatedAt", true); if (cAt.Length > 0) cAt[0].Text = row[SystemConstants.Columns.Created_At] != DBNull.Value ? Convert.ToDateTime(row[SystemConstants.Columns.Created_At]).ToString("yyyy/MM/dd hh:mm tt") : "";
                    Control[] uBy = this.Controls.Find("txt_UpdatedBy", true); if (uBy.Length > 0) uBy[0].Text = FormatUserInfo(row[SystemConstants.Columns.Updated_By], row["UpdatedByName"]);
                    Control[] uAt = this.Controls.Find("txt_UpdatedAt", true); if (uAt.Length > 0) uAt[0].Text = row[SystemConstants.Columns.Updated_At] != DBNull.Value ? Convert.ToDateTime(row[SystemConstants.Columns.Updated_At]).ToString("yyyy/MM/dd hh:mm tt") : "";

                    if (dgv_ItemUnits != null)
                    {
                        dgv_ItemUnits.Rows.Clear();
                        DataTable dtUnits = await _itemRepo.GetItemUnitsByItemIdAsync(itemId);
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
                                gRow.Cells["Is_Active"].Value = dr["Is_Active"] == DBNull.Value || Convert.ToBoolean(dr["Is_Active"]);
                            }
                        }
                    }

                    ChangeFormMode(FormMode.RecordSelected);
                }
            }
            finally
            {
                _isLoadingItemData = false;
            }
        }

        public override async void OnSearch()
        {
            try
            {
                string query = $"SELECT {SystemConstants.Columns.Item_ID} AS [رقم الصنف], {SystemConstants.Columns.Item_Name} AS [اسم الصنف] FROM {SystemConstants.Tables.Items} WHERE {SystemConstants.Columns.Is_Deleted} = 0";

                using (var search = new AlRowad_ERP.HelpForms.UniversalSearchForm("بحث في دليل الأصناف (F9)", query))
                {
                    if (search.ShowDialog(this) == DialogResult.OK)
                    {
                        string selectedId = search.المعرف_المختار;
                        if (!string.IsNullOrWhiteSpace(selectedId))
                        {
                            await LoadSingleItemDataAsync(Convert.ToInt32(selectedId));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء فتح نافذة البحث: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public override void OnNew()
        {
            _isLoadingItemData = true;
            try
            {
                base.OnNew();
                item_IDTextBox.Text = "تلقائي";
                default_PriceTextBox.Text = "0.00";

                if (cmb_BaseUnit != null) cmb_BaseUnit.SelectedIndex = -1;
                if (dgv_ItemUnits != null) dgv_ItemUnits.Rows.Clear();

                Control[] cBy = this.Controls.Find("txt_CreatedBy", true); if (cBy.Length > 0) cBy[0].Text = "";
                Control[] cAt = this.Controls.Find("txt_CreatedAt", true); if (cAt.Length > 0) cAt[0].Text = "";
                Control[] uBy = this.Controls.Find("txt_UpdatedBy", true); if (uBy.Length > 0) uBy[0].Text = "";
                Control[] uAt = this.Controls.Find("txt_UpdatedAt", true); if (uAt.Length > 0) uAt[0].Text = "";

                item_NameTextBox.Focus();
            }
            finally
            {
                _isLoadingItemData = false;
            }
        }

        public override void OnEdit()
        {
            if (string.IsNullOrWhiteSpace(item_IDTextBox.Text) || item_IDTextBox.Text == "تلقائي")
            {
                MessageBox.Show("يرجى اختيار صنف للتعديل أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            base.OnEdit();
            item_NameTextBox.Focus();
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
                ConfigureItemUnitsGrid();
            }

            Control[] cBy = this.Controls.Find("txt_CreatedBy", true); if (cBy.Length > 0) ((TextBox)cBy[0]).ReadOnly = true;
            Control[] cAt = this.Controls.Find("txt_CreatedAt", true); if (cAt.Length > 0) ((TextBox)cAt[0]).ReadOnly = true;
            Control[] uBy = this.Controls.Find("txt_UpdatedBy", true); if (uBy.Length > 0) ((TextBox)uBy[0]).ReadOnly = true;
            Control[] uAt = this.Controls.Find("txt_UpdatedAt", true); if (uAt.Length > 0) ((TextBox)uAt[0]).ReadOnly = true;
        }

        protected override async Task<bool> ExecuteSaveToDatabaseAsync(SqlTransaction transaction)
        {
            if (string.IsNullOrWhiteSpace(item_NameTextBox.Text))
            {
                MessageBox.Show("يجب إدخال اسم الصنف.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            int baseUnitId = GetSelectedBaseUnitId();
            if (baseUnitId <= 0)
            {
                MessageBox.Show("يجب اختيار الوحدة الأساسية للصنف.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            HashSet<int> seenUnits = new HashSet<int>();
            DataTable unitsTable = new DataTable();
            unitsTable.Columns.Add("Unit_ID", typeof(int));
            unitsTable.Columns.Add("Conversion_Factor", typeof(decimal));
            unitsTable.Columns.Add("Barcode", typeof(string));
            unitsTable.Columns.Add("Sales_Price", typeof(decimal));
            unitsTable.Columns.Add("Is_Default_Sale", typeof(bool));
            unitsTable.Columns.Add("Is_Default_Purchase", typeof(bool));
            unitsTable.Columns.Add("Is_Active", typeof(bool));

            bool hasBaseUnitRow = false;
            decimal? previousSubUnitFactor = null;
            bool hasAssignedDefaultSale = false;
            bool hasAssignedDefaultPurchase = false;

            foreach (DataGridViewRow row in dgv_ItemUnits.Rows)
            {
                if (row.IsNewRow) continue;
                int uId = GetRowUnitId(row);
                if (uId <= 0) continue;

                if (!seenUnits.Add(uId))
                {
                    MessageBox.Show("لا يمكن تكرار نفس الوحدة لنفس الصنف داخل جدول العبوات.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                decimal.TryParse(row.Cells["Conversion_Factor"]?.Value?.ToString(), out decimal factor);
                if (factor <= 0m)
                {
                    MessageBox.Show("يجب أن يكون معامل التحويل أكبر من الصفر.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                        MessageBox.Show("معامل التحويل (1) مخصص للوحدة الرئيسية فقط ولا يجوز إعطاؤه لوحدة أخرى.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    if (previousSubUnitFactor.HasValue && factor < previousSubUnitFactor.Value)
                    {
                        MessageBox.Show("لا يمكن أن يكون معامل التحويل لوحدة أقل من معامل الوحدة السابقة لها.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                    previousSubUnitFactor = factor;
                }

                decimal.TryParse(row.Cells["Sales_Price"]?.Value?.ToString(), out decimal salePrice);
                string barcode = row.Cells["Barcode"]?.Value?.ToString()?.Trim() ?? string.Empty;

                bool defSale = row.Cells["Is_Default_Sale"]?.Value != null && Convert.ToBoolean(row.Cells["Is_Default_Sale"].Value);
                bool defPur = row.Cells["Is_Default_Purchase"]?.Value != null && Convert.ToBoolean(row.Cells["Is_Default_Purchase"].Value);
                // خاصية الإيقاف مستقلة تماماً ولا يتم تعديلها أو تقييدها تلقائياً
                bool isActive = row.Cells["Is_Active"]?.Value != null && Convert.ToBoolean(row.Cells["Is_Active"].Value);

                if (defSale)
                {
                    if (hasAssignedDefaultSale)
                        defSale = false;
                    else
                        hasAssignedDefaultSale = true;
                }

                if (defPur)
                {
                    if (hasAssignedDefaultPurchase)
                        defPur = false;
                    else
                        hasAssignedDefaultPurchase = true;
                }

                DataRow dr = unitsTable.NewRow();
                dr["Unit_ID"] = uId;
                dr["Conversion_Factor"] = factor;
                dr["Barcode"] = barcode;
                dr["Sales_Price"] = salePrice;
                dr["Is_Default_Sale"] = defSale;
                dr["Is_Default_Purchase"] = defPur;
                dr["Is_Active"] = isActive;
                unitsTable.Rows.Add(dr);
            }

            if (!hasBaseUnitRow)
            {
                decimal.TryParse(default_PriceTextBox?.Text, out decimal defPrice);
                DataRow baseDr = unitsTable.NewRow();
                baseDr["Unit_ID"] = baseUnitId;
                baseDr["Conversion_Factor"] = 1m;
                baseDr["Barcode"] = string.Empty;
                baseDr["Sales_Price"] = defPrice;
                baseDr["Is_Default_Sale"] = !hasAssignedDefaultSale;
                baseDr["Is_Default_Purchase"] = !hasAssignedDefaultPurchase;
                baseDr["Is_Active"] = true;
                unitsTable.Rows.InsertAt(baseDr, 0);
            }

            int.TryParse(item_IDTextBox.Text, out int itemId);
            decimal.TryParse(default_PriceTextBox.Text, out decimal defaultPrice);

            bool isNew = (CurrentMode == FormMode.New);

            int savedId = await _itemRepo.SaveItemAsync(itemId, item_NameTextBox.Text.Trim(), baseUnitId, defaultPrice, this.CurrentUserId, isNew, transaction);

            if (savedId > 0)
            {
                await _itemRepo.SaveItemUnitsAsync(savedId, unitsTable, transaction);
                item_IDTextBox.Text = savedId.ToString();
                return true;
            }
            return false;
        }
        protected override async Task<bool> ExecuteDeleteFromDatabaseAsync(SqlTransaction transaction)
        {
            if (string.IsNullOrWhiteSpace(item_IDTextBox.Text) || item_IDTextBox.Text == "تلقائي") return false;
            int itemId = int.Parse(item_IDTextBox.Text);

            return await _itemRepo.DeleteItemAsync(itemId, this.CurrentUserId, transaction);
        }

        protected override void RefreshData()
        {
            if (int.TryParse(item_IDTextBox.Text, out int currentId) && currentId > 0)
            {
                _ = LoadSingleItemDataAsync(currentId);
            }
        }
    }
}