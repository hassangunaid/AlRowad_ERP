using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data;
using AlRowad_ERP.UI.Base;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.Forms
{
    public partial class AgencySettingsForm : BaseEntryForm
    {
        private readonly AgencySettingsRepository _agencyRepo;
        private bool _hasSingleRecord = false;
        private bool _hasFinancialMovements = false;

        public AgencySettingsForm()
        {
            InitializeComponent();
            PrimaryIdFieldName = "txt_Agency_ID";
            MainTableName = SystemConstants.Tables.Agency_Settings;
            _agencyRepo = new AgencySettingsRepository();
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            try
            {
                InitializeDiscountTypeComboBoxes();
                WireAccountLookupEvents();
                await InitializeSingleAgencyRecordAsync();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AgencySettingsForm_OnLoad");
            }
        }

        private void InitializeDiscountTypeComboBoxes()
        {
            // تبويب الحراجات
            BindTypeComboBox(cmb_Farmer_Comm_Type, "PERCENT");
            BindTypeComboBox(cmb_Buyer_Fee_Type, "FIXED");
            BindTypeComboBox(cmb_Office_Fee_Type, "FIXED");

            // تبويب الوكيل المسوق
            BindTypeComboBox(cmb_Marketer_Agency_Disc_Type, "PERCENT");
            BindTypeComboBox(cmb_Marketer_Office_Disc_Type, "FIXED");
            BindTypeComboBox(cmb_Marketer_Other_Disc_Type, "FIXED");
            BindTypeComboBox(cmb_Marketer_Buyer_Commission_Type, "FIXED");

            // تبويب الإعدادات العامة
            BindTypeComboBox(cmb_Marketer_Extra_Disc1_Type, "FIXED");
            BindTypeComboBox(cmb_Marketer_Extra_Disc2_Type, "FIXED");
            BindTypeComboBox(cmb_Zakat_Type, "PERCENT");
        }

        private void BindTypeComboBox(ComboBox cmb, string defaultCode)
        {
            if (cmb == null) return;

            DataTable dt = new DataTable();
            dt.Columns.Add("Code", typeof(string));
            dt.Columns.Add("Name", typeof(string));
            dt.Rows.Add("PERCENT", "نسبة مئوية (%)");
            dt.Rows.Add("FIXED", "مبلغ ثابت");

            cmb.DataSource = dt;
            cmb.DisplayMember = "Name";
            cmb.ValueMember = "Code";
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.SelectedValue = defaultCode;
        }

        private void SetComboTypeValue(ComboBox cmb, DataRow row, string colName, string defaultCode)
        {
            if (cmb == null) return;
            string val = GetSafeValue(row, colName);
            cmb.SelectedValue = string.Equals(val, "PERCENT", StringComparison.OrdinalIgnoreCase) ? "PERCENT" :
                                string.Equals(val, "FIXED", StringComparison.OrdinalIgnoreCase) ? "FIXED" : defaultCode;
        }

        private string GetComboTypeValue(ComboBox cmb, string fallback)
        {
            string val = cmb?.SelectedValue?.ToString();
            return string.IsNullOrWhiteSpace(val) ? fallback : val;
        }

        private void WireAccountLookupEvents()
        {
            foreach (var txtId in GetAllLinkedAccountIdTextBoxes())
            {
                if (txtId == null) continue;
                txtId.DoubleClick -= LinkedAccountTextBox_DoubleClick;
                txtId.DoubleClick += LinkedAccountTextBox_DoubleClick;
            }
        }

        private void LinkedAccountTextBox_DoubleClick(object sender, EventArgs e)
        {
            if (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit) return;
            if (sender is TextBox txtId && !txtId.ReadOnly)
            {
                OpenAccountSearchForm(txtId);
            }
        }

        private async Task InitializeSingleAgencyRecordAsync()
        {
            DataTable dtAll = await _agencyRepo.GetAllAgenciesAsync();
            if (dtAll != null && dtAll.Rows.Count > 0)
            {
                _hasSingleRecord = true;
                int firstAgencyId = Convert.ToInt32(dtAll.Rows[0][SystemConstants.Columns.Agency_ID]);
                await LoadSingleAgencyAsync(firstAgencyId);
            }
            else
            {
                _hasSingleRecord = false;
                ChangeFormMode(FormMode.View);
                ApplySingleRecordToolbarPolicy();
            }
        }

        private void ApplySingleRecordToolbarPolicy()
        {
            var toolBar = this.MainToolBar ?? this.alRowadToolBar1;
            if (toolBar == null) return;

            if (_hasSingleRecord)
            {
                if (toolBar.btn_New != null)
                {
                    toolBar.btn_New.Visible = true;
                    toolBar.btn_New.Enabled = false;
                }
                if (toolBar.btn_Delete != null)
                {
                    toolBar.btn_Delete.Visible = true;
                    toolBar.btn_Delete.Enabled = false;
                }
            }
            else
            {
                if (toolBar.btn_New != null)
                {
                    toolBar.btn_New.Visible = true;
                    toolBar.btn_New.Enabled = (CurrentMode == FormMode.View);
                }
                if (toolBar.btn_Delete != null)
                {
                    toolBar.btn_Delete.Visible = true;
                    toolBar.btn_Delete.Enabled = false;
                }
            }
        }

        protected new void ChangeFormMode(FormMode mode)
        {
            base.ChangeFormMode(mode);
            ApplySingleRecordToolbarPolicy();
        }

        private string FormatUserInfo(object userIdObj, object userNameObj)
        {
            if (userIdObj == null || userIdObj == DBNull.Value || Convert.ToInt32(userIdObj) == 0) return string.Empty;
            string name = (userNameObj != null && userNameObj != DBNull.Value) ? userNameObj.ToString() : "مجهول";
            return $"{name} || {userIdObj}";
        }

        private string GetSafeValue(DataRow row, params string[] columnNames)
        {
            if (row == null) return string.Empty;

            foreach (string col in columnNames)
            {
                if (!string.IsNullOrWhiteSpace(col) &&
                    row.Table.Columns.Contains(col) &&
                    row[col] != DBNull.Value)
                {
                    return row[col].ToString().Trim();
                }
            }
            return string.Empty;
        }

        private string GetSafeDecimalText(DataRow row, string columnName, string format = "F2")
        {
            if (row == null || !row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                return 0m.ToString(format);
            return Convert.ToDecimal(row[columnName]).ToString(format);
        }

        private decimal ParseDecimalOrZero(TextBox txt)
        {
            if (txt == null || string.IsNullOrWhiteSpace(txt.Text)) return 0m;
            return decimal.TryParse(txt.Text.Trim(), out decimal val) ? val : 0m;
        }

        private TextBox[] GetAllLinkedAccountIdTextBoxes()
        {
            return new[]
            {
                txt_AccFarmerID,
                txt_AccBuyerID,
                txt_AccOfficeID,
                txt_Acc_Marketer_Trading_ID,
                txt_Acc_Marketer_Agency_Discount_ID,
                txt_Acc_Marketer_Office_Discount_ID,
                txt_Acc_Marketer_Other_Discount_ID,
                txt_Acc_Marketer_Buyer_Commission_ID,
                txt_Acc_Marketer_Extra_Discount_1_ID,
                txt_Acc_Marketer_Extra_Discount_2_ID,
                txt_Acc_Zakat_ID
            };
        }

        private TextBox[] GetAllLinkedAccountNameTextBoxes()
        {
            return new[]
            {
                txt_AccFarmerName,
                txt_AccBuyerName,
                txt_AccOfficeName,
                txt_Acc_Marketer_Trading_Name,
                txt_Acc_Marketer_Agency_Discount_Name,
                txt_Acc_Marketer_Office_Discount_Name,
                txt_Acc_Marketer_Other_Discount_Name,
                txt_Acc_Marketer_Buyer_Commission_Name,
                txt_Acc_Marketer_Extra_Discount_1_Name,
                txt_Acc_Marketer_Extra_Discount_2_Name,
                txt_Acc_Zakat_Name
            };
        }

        private TextBox ResolveAccountNameTextBox(TextBox txtId)
        {
            if (txtId == null) return null;
            if (txtId == txt_AccFarmerID) return txt_AccFarmerName;
            if (txtId == txt_AccBuyerID) return txt_AccBuyerName;
            if (txtId == txt_AccOfficeID) return txt_AccOfficeName;
            if (txtId == txt_Acc_Marketer_Trading_ID) return txt_Acc_Marketer_Trading_Name;
            if (txtId == txt_Acc_Marketer_Agency_Discount_ID) return txt_Acc_Marketer_Agency_Discount_Name;
            if (txtId == txt_Acc_Marketer_Office_Discount_ID) return txt_Acc_Marketer_Office_Discount_Name;
            if (txtId == txt_Acc_Marketer_Other_Discount_ID) return txt_Acc_Marketer_Other_Discount_Name;
            if (txtId == txt_Acc_Marketer_Buyer_Commission_ID) return txt_Acc_Marketer_Buyer_Commission_Name;
            if (txtId == txt_Acc_Marketer_Extra_Discount_1_ID) return txt_Acc_Marketer_Extra_Discount_1_Name;
            if (txtId == txt_Acc_Marketer_Extra_Discount_2_ID) return txt_Acc_Marketer_Extra_Discount_2_Name;
            if (txtId == txt_Acc_Zakat_ID) return txt_Acc_Zakat_Name;
            return null;
        }

        private void PopulateAllFieldsFromRow(DataRow row)
        {
            if (row == null) return;

            // البيانات الأساسية
            if (txt_Agency_ID != null) txt_Agency_ID.Text = GetSafeValue(row, SystemConstants.Columns.Agency_ID, "Agency_ID");
            if (txt_Agency_Name != null) txt_Agency_Name.Text = GetSafeValue(row, SystemConstants.Columns.Agency_Name, "Agency_Name");
            if (Eng_Agency_Name != null) Eng_Agency_Name.Text = GetSafeValue(row, SystemConstants.Columns.Eng_Agency_Name, "Eng_Agency_Name");

            if (txt_Phone1 != null) txt_Phone1.Text = GetSafeValue(row, SystemConstants.Columns.Agency_Phone1, "Agency_Phone1");
            if (txt_Phone2 != null) txt_Phone2.Text = GetSafeValue(row, SystemConstants.Columns.Agency_Phone2, "Agency_Phone2");

            if (txt_Address != null) txt_Address.Text = GetSafeValue(row, SystemConstants.Columns.Agency_Address, "Agency_Address");
            if (Eng_txt_Address != null) Eng_txt_Address.Text = GetSafeValue(row, SystemConstants.Columns.Eng_Agency_Address, "Eng_Agency_Address");

            if (txt_Notes != null) txt_Notes.Text = GetSafeValue(row, SystemConstants.Columns.Agency_Notes, "Agency_Notes");
            if (Eng_txt_Notes != null) Eng_txt_Notes.Text = GetSafeValue(row, SystemConstants.Columns.Eng_Agency_Notes, "Eng_Agency_Notes");

            // تبويب الحراجات
            if (num_FarmerComm != null) num_FarmerComm.Text = GetSafeDecimalText(row, SystemConstants.Columns.Farmer_Commission_Percent);
            SetComboTypeValue(cmb_Farmer_Comm_Type, row, "Farmer_Commission_Type", "PERCENT");

            if (num_BuyerFee != null) num_BuyerFee.Text = GetSafeDecimalText(row, SystemConstants.Columns.Buyer_Fee_Per_Package);
            SetComboTypeValue(cmb_Buyer_Fee_Type, row, "Buyer_Fee_Type", "FIXED");

            if (num_OfficeFee != null) num_OfficeFee.Text = GetSafeDecimalText(row, SystemConstants.Columns.Office_Service_Fee);
            SetComboTypeValue(cmb_Office_Fee_Type, row, "Office_Service_Fee_Type", "FIXED");

            if (chk_AllowOverride != null)
            {
                string allowStr = GetSafeValue(row, SystemConstants.Columns.Allow_Override_In_Invoice, "Allow_Override_In_Invoice");
                chk_AllowOverride.Checked = bool.TryParse(allowStr, out bool bVal) ? bVal : (allowStr == "1");
            }

            if (txt_AccFarmerID != null) txt_AccFarmerID.Text = GetSafeValue(row, SystemConstants.Columns.Acc_Farmer_Commission, "Acc_Farmer_ID");
            if (txt_AccFarmerName != null) txt_AccFarmerName.Text = GetSafeValue(row, "FarmerAccName");

            if (txt_AccBuyerID != null) txt_AccBuyerID.Text = GetSafeValue(row, SystemConstants.Columns.Acc_Buyer_Fee, "Acc_Buyer_ID");
            if (txt_AccBuyerName != null) txt_AccBuyerName.Text = GetSafeValue(row, "BuyerAccName");

            if (txt_AccOfficeID != null) txt_AccOfficeID.Text = GetSafeValue(row, SystemConstants.Columns.Acc_Additional_Discount, "Acc_Office_ID");
            if (txt_AccOfficeName != null) txt_AccOfficeName.Text = GetSafeValue(row, "OfficeAccName");

            // تبويب الوكيل المسوق
            if (txt_Marketer_Agency_Discount != null)
                txt_Marketer_Agency_Discount.Text = GetSafeDecimalText(row, "Marketer_Agency_Discount");
            SetComboTypeValue(cmb_Marketer_Agency_Disc_Type, row, "Marketer_Agency_Discount_Type", "PERCENT");

            if (txt_Marketer_Office_Service_Discount != null)
                txt_Marketer_Office_Service_Discount.Text = GetSafeDecimalText(row, "Marketer_Office_Service_Discount");
            SetComboTypeValue(cmb_Marketer_Office_Disc_Type, row, "Marketer_Office_Service_Discount_Type", "FIXED");

            if (txt_Marketer_Other_Discount != null)
                txt_Marketer_Other_Discount.Text = GetSafeDecimalText(row, "Marketer_Other_Discount");
            SetComboTypeValue(cmb_Marketer_Other_Disc_Type, row, "Marketer_Other_Discount_Type", "FIXED");

            if (txt_Marketer_Buyer_Commission != null)
                txt_Marketer_Buyer_Commission.Text = GetSafeDecimalText(row, "Marketer_Buyer_Commission");
            SetComboTypeValue(cmb_Marketer_Buyer_Commission_Type, row, "Marketer_Buyer_Commission_Type", "FIXED");

            if (txt_Acc_Marketer_Trading_ID != null)
                txt_Acc_Marketer_Trading_ID.Text = GetSafeValue(row, "Marketer_Trading_Acc_ID");
            if (txt_Acc_Marketer_Trading_Name != null)
                txt_Acc_Marketer_Trading_Name.Text = GetSafeValue(row, "MarketerTradingAccName");

            if (txt_Acc_Marketer_Agency_Discount_ID != null)
                txt_Acc_Marketer_Agency_Discount_ID.Text = GetSafeValue(row, "Marketer_Agency_Discount_Acc_ID");
            if (txt_Acc_Marketer_Agency_Discount_Name != null)
                txt_Acc_Marketer_Agency_Discount_Name.Text = GetSafeValue(row, "MarketerAgencyDiscAccName");

            if (txt_Acc_Marketer_Office_Discount_ID != null)
                txt_Acc_Marketer_Office_Discount_ID.Text = GetSafeValue(row, "Marketer_Office_Discount_Acc_ID");
            if (txt_Acc_Marketer_Office_Discount_Name != null)
                txt_Acc_Marketer_Office_Discount_Name.Text = GetSafeValue(row, "MarketerOfficeDiscAccName");

            if (txt_Acc_Marketer_Other_Discount_ID != null)
                txt_Acc_Marketer_Other_Discount_ID.Text = GetSafeValue(row, "Marketer_Other_Discount_Acc_ID");
            if (txt_Acc_Marketer_Other_Discount_Name != null)
                txt_Acc_Marketer_Other_Discount_Name.Text = GetSafeValue(row, "MarketerOtherDiscAccName");

            if (txt_Acc_Marketer_Buyer_Commission_ID != null)
                txt_Acc_Marketer_Buyer_Commission_ID.Text = GetSafeValue(row, "Marketer_Buyer_Commission_Acc_ID");
            if (txt_Acc_Marketer_Buyer_Commission_Name != null)
                txt_Acc_Marketer_Buyer_Commission_Name.Text = GetSafeValue(row, "MarketerBuyerCommAccName");

            // تبويب الإعدادات العامة (الخصومات الإضافية + الزكاة)
            if (txt_Marketer_Extra_Discount_1 != null)
                txt_Marketer_Extra_Discount_1.Text = GetSafeDecimalText(row, "Marketer_Extra_Discount_1");
            SetComboTypeValue(cmb_Marketer_Extra_Disc1_Type, row, "Marketer_Extra_Discount_1_Type", "FIXED");
            if (txt_Acc_Marketer_Extra_Discount_1_ID != null)
                txt_Acc_Marketer_Extra_Discount_1_ID.Text = GetSafeValue(row, "Marketer_Extra_Discount_1_Acc_ID");
            if (txt_Acc_Marketer_Extra_Discount_1_Name != null)
                txt_Acc_Marketer_Extra_Discount_1_Name.Text = GetSafeValue(row, "MarketerExtraDisc1AccName");

            if (txt_Marketer_Extra_Discount_2 != null)
                txt_Marketer_Extra_Discount_2.Text = GetSafeDecimalText(row, "Marketer_Extra_Discount_2");
            SetComboTypeValue(cmb_Marketer_Extra_Disc2_Type, row, "Marketer_Extra_Discount_2_Type", "FIXED");
            if (txt_Acc_Marketer_Extra_Discount_2_ID != null)
                txt_Acc_Marketer_Extra_Discount_2_ID.Text = GetSafeValue(row, "Marketer_Extra_Discount_2_Acc_ID");
            if (txt_Acc_Marketer_Extra_Discount_2_Name != null)
                txt_Acc_Marketer_Extra_Discount_2_Name.Text = GetSafeValue(row, "MarketerExtraDisc2AccName");

            if (num_Zakat_Percent != null)
                num_Zakat_Percent.Text = GetSafeDecimalText(row, "Zakat_Percent");
            SetComboTypeValue(cmb_Zakat_Type, row, "Zakat_Type", "PERCENT");
            if (txt_Acc_Zakat_ID != null)
                txt_Acc_Zakat_ID.Text = GetSafeValue(row, "Zakat_Acc_ID");
            if (txt_Acc_Zakat_Name != null)
                txt_Acc_Zakat_Name.Text = GetSafeValue(row, "ZakatAccName");

            // حقول الرقابة السفلية
            Control[] cBy = this.Controls.Find("txt_CreatedBy", true);
            if (cBy.Length > 0 && row.Table.Columns.Contains(SystemConstants.Columns.Created_By))
                cBy[0].Text = FormatUserInfo(row[SystemConstants.Columns.Created_By], row.Table.Columns.Contains("CreatedByName") ? row["CreatedByName"] : null);

            Control[] cAt = this.Controls.Find("txt_CreatedAt", true);
            if (cAt.Length > 0 && row.Table.Columns.Contains(SystemConstants.Columns.Created_At))
                cAt[0].Text = row[SystemConstants.Columns.Created_At] != DBNull.Value ? Convert.ToDateTime(row[SystemConstants.Columns.Created_At]).ToString("yyyy/MM/dd hh:mm tt") : string.Empty;

            Control[] uBy = this.Controls.Find("txt_UpdatedBy", true);
            if (uBy.Length > 0 && row.Table.Columns.Contains(SystemConstants.Columns.Updated_By))
                uBy[0].Text = FormatUserInfo(row[SystemConstants.Columns.Updated_By], row.Table.Columns.Contains("UpdatedByName") ? row["UpdatedByName"] : null);

            Control[] uAt = this.Controls.Find("txt_UpdatedAt", true);
            if (uAt.Length > 0 && row.Table.Columns.Contains(SystemConstants.Columns.Updated_At))
                uAt[0].Text = row[SystemConstants.Columns.Updated_At] != DBNull.Value ? Convert.ToDateTime(row[SystemConstants.Columns.Updated_At]).ToString("yyyy/MM/dd hh:mm tt") : string.Empty;
        }

        private async Task LoadSingleAgencyAsync(int agencyId)
        {
            DataTable dt = await _agencyRepo.GetAgencyByIdAsync(agencyId);
            if (dt != null && dt.Rows.Count > 0)
            {
                _hasSingleRecord = true;
                PopulateAllFieldsFromRow(dt.Rows[0]);
                ChangeFormMode(FormMode.RecordSelected);
            }
        }

        public override async void OnNew()
        {
            try
            {
                if (_hasSingleRecord)
                {
                    MessageBox.Show("يُسمح بسجل إعدادات واحد فقط للنظام؛ يرجى استخدام زر التعديل.", "تنبيه النظام", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ApplySingleRecordToolbarPolicy();
                    return;
                }

                base.OnNew();

                int nextId = await _agencyRepo.GetNextAgencyIdAsync();
                txt_Agency_ID.Text = nextId.ToString();

                num_FarmerComm.Text = "5.00";
                num_BuyerFee.Text = "0.00";
                num_OfficeFee.Text = "0.00";
                chk_AllowOverride.Checked = true;
                _hasFinancialMovements = false;

                if (cmb_Farmer_Comm_Type != null) cmb_Farmer_Comm_Type.SelectedValue = "PERCENT";
                if (cmb_Buyer_Fee_Type != null) cmb_Buyer_Fee_Type.SelectedValue = "FIXED";
                if (cmb_Office_Fee_Type != null) cmb_Office_Fee_Type.SelectedValue = "FIXED";

                if (txt_Marketer_Agency_Discount != null) txt_Marketer_Agency_Discount.Text = "0.00";
                if (txt_Marketer_Office_Service_Discount != null) txt_Marketer_Office_Service_Discount.Text = "0.00";
                if (txt_Marketer_Other_Discount != null) txt_Marketer_Other_Discount.Text = "0.00";
                if (txt_Marketer_Buyer_Commission != null) txt_Marketer_Buyer_Commission.Text = "0.00";
                if (txt_Marketer_Extra_Discount_1 != null) txt_Marketer_Extra_Discount_1.Text = "0.00";
                if (txt_Marketer_Extra_Discount_2 != null) txt_Marketer_Extra_Discount_2.Text = "0.00";
                if (num_Zakat_Percent != null) num_Zakat_Percent.Text = "0.00";

                if (cmb_Marketer_Agency_Disc_Type != null) cmb_Marketer_Agency_Disc_Type.SelectedValue = "PERCENT";
                if (cmb_Marketer_Office_Disc_Type != null) cmb_Marketer_Office_Disc_Type.SelectedValue = "FIXED";
                if (cmb_Marketer_Other_Disc_Type != null) cmb_Marketer_Other_Disc_Type.SelectedValue = "FIXED";
                if (cmb_Marketer_Buyer_Commission_Type != null) cmb_Marketer_Buyer_Commission_Type.SelectedValue = "FIXED";
                if (cmb_Marketer_Extra_Disc1_Type != null) cmb_Marketer_Extra_Disc1_Type.SelectedValue = "FIXED";
                if (cmb_Marketer_Extra_Disc2_Type != null) cmb_Marketer_Extra_Disc2_Type.SelectedValue = "FIXED";
                if (cmb_Zakat_Type != null) cmb_Zakat_Type.SelectedValue = "PERCENT";

                foreach (var accIdTxt in GetAllLinkedAccountIdTextBoxes())
                    if (accIdTxt != null) accIdTxt.Clear();

                foreach (var accNameTxt in GetAllLinkedAccountNameTextBoxes())
                    if (accNameTxt != null) accNameTxt.Clear();

                Control[] cBy = this.Controls.Find("txt_CreatedBy", true); if (cBy.Length > 0) cBy[0].Text = string.Empty;
                Control[] cAt = this.Controls.Find("txt_CreatedAt", true); if (cAt.Length > 0) cAt[0].Text = string.Empty;
                Control[] uBy = this.Controls.Find("txt_UpdatedBy", true); if (uBy.Length > 0) uBy[0].Text = string.Empty;
                Control[] uAt = this.Controls.Find("txt_UpdatedAt", true); if (uAt.Length > 0) uAt[0].Text = string.Empty;

                txt_Agency_Name.Focus();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AgencySettingsForm_OnNew");
            }
        }

        protected override async Task<bool> ExecuteSaveToDatabaseAsync(SqlTransaction transaction)
        {
            if (string.IsNullOrWhiteSpace(txt_Agency_Name.Text))
            {
                MessageBox.Show("يجب إدخال اسم الوكالة (عربي).", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txt_AccFarmerID.Text) || string.IsNullOrWhiteSpace(txt_AccBuyerID.Text))
            {
                MessageBox.Show("يجب ربط الحسابات عبر الضغط على F9 أو النقر المزدوج في تبويب السياسات.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            int.TryParse(txt_Agency_ID.Text, out int agencyId);
            decimal farmerComm = ParseDecimalOrZero(num_FarmerComm);
            decimal buyerFee = ParseDecimalOrZero(num_BuyerFee);
            decimal officeFee = ParseDecimalOrZero(num_OfficeFee);

            decimal marketerAgencyDisc = ParseDecimalOrZero(txt_Marketer_Agency_Discount);
            decimal marketerOfficeDisc = ParseDecimalOrZero(txt_Marketer_Office_Service_Discount);
            decimal marketerOtherDisc = ParseDecimalOrZero(txt_Marketer_Other_Discount);
            decimal marketerBuyerComm = ParseDecimalOrZero(txt_Marketer_Buyer_Commission);
            decimal marketerExtraDisc1 = ParseDecimalOrZero(txt_Marketer_Extra_Discount_1);
            decimal marketerExtraDisc2 = ParseDecimalOrZero(txt_Marketer_Extra_Discount_2);
            decimal zakatPercent = ParseDecimalOrZero(num_Zakat_Percent);

            bool isNew = (CurrentMode == FormMode.New);

            int savedId = await _agencyRepo.SaveAgencySettingsAsync(
                agencyId: agencyId,
                agencyName: txt_Agency_Name.Text.Trim(),
                engAgencyName: Eng_Agency_Name.Text.Trim(),
                phone1: txt_Phone1.Text,
                phone2: txt_Phone2.Text,
                address: txt_Address.Text.Trim(),
                engAddress: Eng_txt_Address.Text.Trim(),
                notes: txt_Notes.Text.Trim(),
                engNotes: Eng_txt_Notes.Text.Trim(),
                farmerComm: farmerComm,
                farmerCommType: GetComboTypeValue(cmb_Farmer_Comm_Type, "PERCENT"),
                buyerFee: buyerFee,
                buyerFeeType: GetComboTypeValue(cmb_Buyer_Fee_Type, "FIXED"),
                officeFee: officeFee,
                officeFeeType: GetComboTypeValue(cmb_Office_Fee_Type, "FIXED"),
                allowOverride: chk_AllowOverride.Checked,
                accFarmerId: txt_AccFarmerID.Text.Trim(),
                accBuyerId: txt_AccBuyerID.Text.Trim(),
                accOfficeId: txt_AccOfficeID.Text.Trim(),
                marketerAgencyDiscount: marketerAgencyDisc,
                marketerAgencyDiscountType: GetComboTypeValue(cmb_Marketer_Agency_Disc_Type, "PERCENT"),
                marketerOfficeServiceDiscount: marketerOfficeDisc,
                marketerOfficeServiceDiscountType: GetComboTypeValue(cmb_Marketer_Office_Disc_Type, "FIXED"),
                marketerOtherDiscount: marketerOtherDisc,
                marketerOtherDiscountType: GetComboTypeValue(cmb_Marketer_Other_Disc_Type, "FIXED"),
                marketerBuyerCommission: marketerBuyerComm,
                marketerBuyerCommissionType: GetComboTypeValue(cmb_Marketer_Buyer_Commission_Type, "FIXED"),
                marketerExtraDiscount1: marketerExtraDisc1,
                marketerExtraDiscount1Type: GetComboTypeValue(cmb_Marketer_Extra_Disc1_Type, "FIXED"),
                marketerExtraDiscount2: marketerExtraDisc2,
                marketerExtraDiscount2Type: GetComboTypeValue(cmb_Marketer_Extra_Disc2_Type, "FIXED"),
                marketerTradingAccId: txt_Acc_Marketer_Trading_ID?.Text?.Trim() ?? string.Empty,
                marketerAgencyDiscountAccId: txt_Acc_Marketer_Agency_Discount_ID?.Text?.Trim() ?? string.Empty,
                marketerOfficeDiscountAccId: txt_Acc_Marketer_Office_Discount_ID?.Text?.Trim() ?? string.Empty,
                marketerOtherDiscountAccId: txt_Acc_Marketer_Other_Discount_ID?.Text?.Trim() ?? string.Empty,
                marketerBuyerCommissionAccId: txt_Acc_Marketer_Buyer_Commission_ID?.Text?.Trim() ?? string.Empty,
                marketerExtraDiscount1AccId: txt_Acc_Marketer_Extra_Discount_1_ID?.Text?.Trim() ?? string.Empty,
                marketerExtraDiscount2AccId: txt_Acc_Marketer_Extra_Discount_2_ID?.Text?.Trim() ?? string.Empty,
                zakatPercent: zakatPercent,
                zakatType: GetComboTypeValue(cmb_Zakat_Type, "PERCENT"),
                zakatAccId: txt_Acc_Zakat_ID?.Text?.Trim() ?? string.Empty,
                userId: this.CurrentUserId,
                isNew: isNew,
                transaction: transaction);

            if (savedId > 0)
            {
                txt_Agency_ID.Text = savedId.ToString();
                _hasSingleRecord = true;
                _hasFinancialMovements = false;
                ApplySingleRecordToolbarPolicy();
                return true;
            }
            return false;
        }

        protected override void RefreshData()
        {
            if (int.TryParse(txt_Agency_ID.Text, out int currentId) && currentId > 0)
            {
                _ = LoadSingleAgencyAsync(currentId);
            }
            else
            {
                _ = InitializeSingleAgencyRecordAsync();
            }
        }

        #region 1. محرك البحث (F9) - المطيع للحالة
        private Control GetDeepestActiveControl()
        {
            Control active = this.ActiveControl;
            while (active is ContainerControl container && container.ActiveControl != null)
            {
                active = container.ActiveControl;
            }
            return active;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F9)
            {
                if (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit)
                {
                    if (GetDeepestActiveControl() is TextBox activeTxt && !activeTxt.ReadOnly)
                    {
                        foreach (var accIdTxt in GetAllLinkedAccountIdTextBoxes())
                        {
                            if (accIdTxt != null && activeTxt == accIdTxt)
                            {
                                OpenAccountSearchForm(activeTxt);
                                return true;
                            }
                        }
                    }
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void OpenAccountSearchForm(TextBox txtId)
        {
            TextBox txtName = ResolveAccountNameTextBox(txtId);

            string query = $@"
                SELECT {SystemConstants.Columns.Acc_ID} AS [رقم الحساب], 
                       {SystemConstants.Columns.Acc_Name} AS [اسم الحساب] 
                FROM {SystemConstants.Tables.Accounts} 
                WHERE Is_Stopped = 0";

            using (var search = new AlRowad_ERP.HelpForms.UniversalSearchForm("دليل الحسابات (F9)", query))
            {
                if (search.ShowDialog(this) == DialogResult.OK)
                {
                    txtId.Text = search.المعرف_المختار;
                    if (txtName != null) txtName.Text = search.الاسم_المختار;
                }
            }
        }
        #endregion

        #region 2. العمليات السيادية (إدارة التجميد والفتح)
        protected override void LockControls(Control parent, bool isReadOnly)
        {
            base.LockControls(parent, isReadOnly);

            if (txt_Agency_ID != null) txt_Agency_ID.ReadOnly = true;

            foreach (var nameTxt in GetAllLinkedAccountNameTextBoxes())
            {
                if (nameTxt != null) nameTxt.ReadOnly = true;
            }
        }

        private async Task<bool> DoesAccountHaveMovementsAsync(string accountId)
        {
            if (string.IsNullOrWhiteSpace(accountId))
                return false;

            string query = @"
                SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM dbo.Journal_Details WHERE Acc_ID = @AccId
                ) THEN 1 ELSE 0 END";

            SqlParameter[] parameters =
            {
                new SqlParameter("@AccId", SqlDbType.NVarChar, 200) { Value = accountId.Trim() }
            };

            object result = await DatabaseHelper.ExecuteScalarAsync(query, parameters);
            return result != null && result != DBNull.Value && Convert.ToInt32(result) == 1;
        }

        public override async void OnEdit()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txt_Agency_ID.Text) || txt_Agency_ID.Text == "تلقائي") return;

                int agencyId = int.Parse(txt_Agency_ID.Text);
                _hasFinancialMovements = await _agencyRepo.CheckIfAgencyHasMovementsAsync(agencyId);

                base.OnEdit();
                ApplySingleRecordToolbarPolicy();

                if (_hasFinancialMovements)
                {
                    bool anyAccountFrozen = false;

                    foreach (var idTxt in GetAllLinkedAccountIdTextBoxes())
                    {
                        if (idTxt == null) continue;

                        string accId = idTxt.Text?.Trim();
                        bool hasMovement = !string.IsNullOrWhiteSpace(accId) && await DoesAccountHaveMovementsAsync(accId);
                        idTxt.ReadOnly = hasMovement;

                        if (hasMovement)
                            anyAccountFrozen = true;
                    }

                    MessageBox.Show(
                        anyAccountFrozen
                            ? "تم تجميد حقول الحسابات التي تحتوي على حركات مالية سابقة فقط؛ الحسابات غير المستخدمة وبقية الإعدادات متاحة للتعديل."
                            : "تم تجميد حسابات الربط المربوطة مسبقاً لاحتواء الوكالة على حركات مالية؛ الحسابات الفارغة وبقية الإعدادات متاحة للتعديل.",
                        "النظام الرقابي",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                txt_Agency_Name.Focus();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AgencySettingsForm_OnEdit");
            }
        }
        #endregion

        #region 3. البحث العام في الشاشة (OnSearch)
        public override void OnSearch()
        {
            if (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit)
            {
                MessageBox.Show("لا يمكن البحث عن وكالة أخرى أثناء عملية الإضافة أو التعديل.\nالرجاء الحفظ أو التراجع أولاً.", "تنبيه النظام", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string searchQuery = $@"
                SELECT {SystemConstants.Columns.Agency_ID} AS [رقم الوكالة], 
                       {SystemConstants.Columns.Agency_Name} AS [اسم الوكالة],
                       {SystemConstants.Columns.Eng_Agency_Name} AS [الاسم الأجنبي]
                FROM {SystemConstants.Tables.Agency_Settings}";

            using (var search = new AlRowad_ERP.HelpForms.UniversalSearchForm("البحث عن وكالة مسجلة", searchQuery))
            {
                if (search.ShowDialog(this) == DialogResult.OK)
                {
                    txt_Agency_ID.Text = search.المعرف_المختار;
                    _ = LoadSingleAgencyAsync(Convert.ToInt32(search.المعرف_المختار));
                }
            }
        }
        #endregion
    }
}