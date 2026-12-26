using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data;
using AlRowad_ERP.HelpForms;
using AlRowad_ERP.Models;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

using AlRowad_ERP.Core.Security;

namespace AlRowad_ERP.Forms
{
    [ScreenPermission("نظام إدارة الوكلاء", "إعدادات نظام الوكلاء", SortOrder = 410)]
    public partial class AgencySettingsForm : BaseEntryForm
    {
        private readonly AgencySettingsRepository _agencyRepo;

        private int _loadedAgencyId = 0;
        private byte[] _currentRowVersion;
        private bool _hasSingleRecord = false;
        private bool _hasFinancialMovements = false;
        private bool _isBusy = false;
        private bool _isLoadingData = false;

        private string _originalAuditSummary = string.Empty;
        private string _lastSavedAuditSummary = string.Empty;

        // الحقول التي تحتوي على حسابات مرتبطة بحركات مالية سابقة وتُجمّد أثناء التعديل
        private readonly HashSet<TextBox> _frozenAccountFields = new HashSet<TextBox>();

        private bool IsInDesignMode =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode;

        public AgencySettingsForm()
        {
            InitializeComponent();

            PrimaryIdFieldName = "txt_Agency_ID";
            MainTableName = SystemConstants.Tables.Agency_Settings;
            _agencyRepo = new AgencySettingsRepository();

            // تصحيح العناوين الإملائية برمجياً دون الحاجة لتعديل المصمم
            this.Text = "إدارة نظام الوكلاء";
            if (tabPage2 != null) tabPage2.Text = "تهيئة الحراجات";
            if (tabPage3 != null) tabPage3.Text = "تهيئة الوكيل المسوّق";
            if (tabPage4 != null) tabPage4.Text = "الإعدادات العامة";

            ApplyFieldLimits();
        }

        private void ApplyFieldLimits()
        {
            if (txt_Agency_Name != null) txt_Agency_Name.MaxLength = 150;
            if (Eng_Agency_Name != null) Eng_Agency_Name.MaxLength = 255;
            if (txt_Phone1 != null) txt_Phone1.MaxLength = 50;
            if (txt_Phone2 != null) txt_Phone2.MaxLength = 50;
            if (txt_Address != null) txt_Address.MaxLength = 255;
            if (Eng_txt_Address != null) Eng_txt_Address.MaxLength = 255;

            if (txt_AccFarmerID != null) txt_AccFarmerID.MaxLength = 50;
            if (txt_AccBuyerID != null) txt_AccBuyerID.MaxLength = 50;
            if (txt_AccOfficeID != null) txt_AccOfficeID.MaxLength = 50;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (IsInDesignMode) return;

            try
            {
                InitializeDiscountTypeComboBoxes();
                WireInputAndLookupEvents();
                await InitializeSingleAgencyRecordAsync();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AgencySettingsForm_OnLoad");
                MessageBox.Show($"خطأ أثناء تحميل شاشة إعدادات الوكلاء: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region تهيئة القوائم المنسدلة وأحداث الإدخال والبحث

        private void InitializeDiscountTypeComboBoxes()
        {
            // تبويب الحراجات
            BindTypeComboBox(cmb_Farmer_Comm_Type, "PERCENT");
            BindTypeComboBox(cmb_Buyer_Fee_Type, "FIXED");
            BindTypeComboBox(cmb_Office_Fee_Type, "FIXED");

            // تبويب الوكيل المسوّق
            BindTypeComboBox(cmb_Marketer_Agency_Disc_Type, "PERCENT");
            BindTypeComboBox(cmb_Marketer_Office_Disc_Type, "FIXED");
            BindTypeComboBox(cmb_Marketer_Other_Disc_Type, "FIXED");
            BindTypeComboBox(cmb_Marketer_Buyer_Commission_Type, "FIXED");

            // تبويب الإعدادات العامة
            BindTypeComboBox(cmb_Marketer_Extra_Disc1_Type, "FIXED");
            BindTypeComboBox(cmb_Marketer_Extra_Disc2_Type, "FIXED");
            BindTypeComboBox(cmb_Zakat_Type, "PERCENT");
        }

        private static void BindTypeComboBox(ComboBox cmb, string defaultCode)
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
            cmb.SelectedValue = AgencySettingsRepository.NormalizeType(val, defaultCode);
        }

        private static string GetComboTypeValue(ComboBox cmb, string fallback)
        {
            return AgencySettingsRepository.NormalizeType(cmb?.SelectedValue?.ToString(), fallback);
        }

        private void WireInputAndLookupEvents()
        {
            foreach (var txtId in GetAllLinkedAccountIdTextBoxes())
            {
                if (txtId == null) continue;

                txtId.DoubleClick -= LinkedAccountTextBox_DoubleClick;
                txtId.DoubleClick += LinkedAccountTextBox_DoubleClick;

                txtId.TextChanged -= LinkedAccountTextBox_TextChanged;
                txtId.TextChanged += LinkedAccountTextBox_TextChanged;

                txtId.Leave -= LinkedAccountTextBox_Leave;
                txtId.Leave += LinkedAccountTextBox_Leave;
            }

            foreach (var numTxt in GetAllNumericPolicyTextBoxes())
            {
                if (numTxt == null) continue;
                numTxt.KeyPress -= NumericDecimal_KeyPress;
                numTxt.KeyPress += NumericDecimal_KeyPress;
            }
        }

        private void NumericDecimal_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;

            if (sender is TextBox txt && e.KeyChar == '.' && txt.Text.IndexOf('.') > -1)
                e.Handled = true;
        }

        private void LinkedAccountTextBox_DoubleClick(object sender, EventArgs e)
        {
            if (_isBusy || (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit)) return;
            if (sender is TextBox txtId && !txtId.ReadOnly && !_frozenAccountFields.Contains(txtId))
                OpenAccountSearchForm(txtId);
        }

        private void LinkedAccountTextBox_TextChanged(object sender, EventArgs e)
        {
            if (_isLoadingData || (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit)) return;
            if (sender is TextBox txtId)
            {
                TextBox txtName = ResolveAccountNameTextBox(txtId);
                if (txtName != null) txtName.Clear();
            }
        }

        private async void LinkedAccountTextBox_Leave(object sender, EventArgs e)
        {
            if (_isLoadingData || _isBusy || (CurrentMode != FormMode.New && CurrentMode != FormMode.Edit)) return;
            if (!(sender is TextBox txtId) || txtId.ReadOnly || _frozenAccountFields.Contains(txtId)) return;

            string accId = txtId.Text?.Trim() ?? string.Empty;
            TextBox txtName = ResolveAccountNameTextBox(txtId);
            if (string.IsNullOrWhiteSpace(accId))
            {
                if (txtName != null) txtName.Clear();
                return;
            }

            try
            {
                var info = await _agencyRepo.GetAccountInfoAsync(accId);
                if (info.Exists && !info.IsStopped)
                {
                    _isLoadingData = true;
                    try
                    {
                        txtId.Text = info.AccId;
                        if (txtName != null) txtName.Text = info.AccName;
                    }
                    finally { _isLoadingData = false; }
                }
                else if (info.Exists && info.IsStopped)
                {
                    if (txtName != null) txtName.Text = $"{info.AccName} (موقوف)";
                    MessageBox.Show($"الحساب [{info.AccId} - {info.AccName}] موقوف ولا يمكن اعتماده.", "تنبيه حساب موقوف", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    if (txtName != null) txtName.Clear();
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AgencySettingsForm.LinkedAccountTextBox_Leave");
            }
        }

        private TextBox[] GetAllNumericPolicyTextBoxes()
        {
            return new[]
            {
                num_FarmerComm,
                num_BuyerFee,
                num_OfficeFee,
                txt_Marketer_Agency_Discount,
                txt_Marketer_Office_Service_Discount,
                txt_Marketer_Other_Discount,
                txt_Marketer_Buyer_Commission,
                txt_Marketer_Extra_Discount_1,
                txt_Marketer_Extra_Discount_2,
                num_Zakat_Percent
            };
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

        #endregion

        #region التحميل والعرض وسياسة السجل الوحيد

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
                _loadedAgencyId = 0;
                _currentRowVersion = null;
                _frozenAccountFields.Clear();
                ChangeFormMode(FormMode.View);
            }
        }

        private void ApplySingleRecordToolbarPolicy()
        {
            var toolBar = this.MainToolBar ?? this.alRowadToolBar1;
            if (toolBar == null) return;

            if (toolBar.btn_Delete != null) toolBar.btn_Delete.Enabled = false;
            if (toolBar.btn_AddFrom != null) toolBar.btn_AddFrom.Enabled = false;

            if (toolBar.btn_New != null)
            {
                toolBar.btn_New.Visible = true;
                toolBar.btn_New.Enabled = !_hasSingleRecord && CurrentMode == FormMode.View;
            }
        }

        protected override void LockControls(Control parent, bool isReadOnly)
        {
            base.LockControls(parent, isReadOnly);

            if (txt_Agency_ID != null) txt_Agency_ID.ReadOnly = true;

            foreach (var nameTxt in GetAllLinkedAccountNameTextBoxes())
            {
                if (nameTxt != null)
                {
                    nameTxt.ReadOnly = true;
                    nameTxt.BackColor = SystemColors.Control;
                }
            }

            if (txt_CreatedBy != null) txt_CreatedBy.ReadOnly = true;
            if (txt_CreatedAt != null) txt_CreatedAt.ReadOnly = true;
            if (txt_UpdatedBy != null) txt_UpdatedBy.ReadOnly = true;
            if (txt_UpdatedAt != null) txt_UpdatedAt.ReadOnly = true;

            // إعادة تثبيت التجميد الانتقائي للحسابات ذات الحركات في وضع التعديل
            if (!isReadOnly && CurrentMode == FormMode.Edit && _frozenAccountFields.Count > 0)
            {
                foreach (var frozenTxt in _frozenAccountFields)
                {
                    if (frozenTxt != null)
                    {
                        frozenTxt.ReadOnly = true;
                        frozenTxt.BackColor = SystemColors.Control;
                    }
                }
            }

            ApplySingleRecordToolbarPolicy();
        }

        private async Task LoadSingleAgencyAsync(int agencyId)
        {
            if (agencyId <= 0) return;

            _isBusy = true;
            _isLoadingData = true;
            try
            {
                DataTable dt = await _agencyRepo.GetAgencyByIdAsync(agencyId);
                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    _hasSingleRecord = true;
                    _loadedAgencyId = Convert.ToInt32(row[SystemConstants.Columns.Agency_ID]);
                    _currentRowVersion = (dt.Columns.Contains("RowVersion") && row["RowVersion"] != DBNull.Value)
                        ? (byte[])row["RowVersion"]
                        : null;
                    _frozenAccountFields.Clear();

                    PopulateAllFieldsFromRow(row);

                    _originalAuditSummary = AgencySettingsRepository.BuildAgencyAuditSummary(BuildModelFromForm());
                    _lastSavedAuditSummary = string.Empty;

                    ChangeFormMode(FormMode.RecordSelected);
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AgencySettingsForm.LoadSingleAgencyAsync");
                MessageBox.Show($"تعذّر تحميل بيانات الوكالة: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingData = false;
                _isBusy = false;
            }
        }

        private static string GetSafeValue(DataRow row, params string[] columnNames)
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

        private static string GetSafeDecimalText(DataRow row, string columnName, string format = "F2")
        {
            if (row == null || !row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                return 0m.ToString(format);
            return Convert.ToDecimal(row[columnName]).ToString(format);
        }

        private void PopulateAllFieldsFromRow(DataRow row)
        {
            if (row == null) return;

            // البيانات الأساسية
            txt_Agency_ID.Text = GetSafeValue(row, SystemConstants.Columns.Agency_ID, "Agency_ID");
            txt_Agency_Name.Text = GetSafeValue(row, SystemConstants.Columns.Agency_Name, "Agency_Name");
            Eng_Agency_Name.Text = GetSafeValue(row, SystemConstants.Columns.Eng_Agency_Name, "Eng_Agency_Name");
            txt_Phone1.Text = GetSafeValue(row, SystemConstants.Columns.Agency_Phone1, "Agency_Phone1");
            txt_Phone2.Text = GetSafeValue(row, SystemConstants.Columns.Agency_Phone2, "Agency_Phone2");
            txt_Address.Text = GetSafeValue(row, SystemConstants.Columns.Agency_Address, "Agency_Address");
            Eng_txt_Address.Text = GetSafeValue(row, SystemConstants.Columns.Eng_Agency_Address, "Eng_Agency_Address");
            txt_Notes.Text = GetSafeValue(row, SystemConstants.Columns.Agency_Notes, "Agency_Notes");
            Eng_txt_Notes.Text = GetSafeValue(row, SystemConstants.Columns.Eng_Agency_Notes, "Eng_Agency_Notes");

            // تبويب الحراجات
            num_FarmerComm.Text = GetSafeDecimalText(row, SystemConstants.Columns.Farmer_Commission_Percent);
            SetComboTypeValue(cmb_Farmer_Comm_Type, row, "Farmer_Commission_Type", "PERCENT");

            num_BuyerFee.Text = GetSafeDecimalText(row, SystemConstants.Columns.Buyer_Fee_Per_Package);
            SetComboTypeValue(cmb_Buyer_Fee_Type, row, "Buyer_Fee_Type", "FIXED");

            num_OfficeFee.Text = GetSafeDecimalText(row, SystemConstants.Columns.Office_Service_Fee);
            SetComboTypeValue(cmb_Office_Fee_Type, row, "Office_Service_Fee_Type", "FIXED");

            string allowStr = GetSafeValue(row, SystemConstants.Columns.Allow_Override_In_Invoice, "Allow_Override_In_Invoice");
            chk_AllowOverride.Checked = bool.TryParse(allowStr, out bool bVal) ? bVal : (allowStr == "1");

            txt_AccFarmerID.Text = GetSafeValue(row, SystemConstants.Columns.Acc_Farmer_Commission);
            txt_AccFarmerName.Text = GetSafeValue(row, "FarmerAccName");

            txt_AccBuyerID.Text = GetSafeValue(row, SystemConstants.Columns.Acc_Buyer_Fee);
            txt_AccBuyerName.Text = GetSafeValue(row, "BuyerAccName");

            txt_AccOfficeID.Text = GetSafeValue(row, SystemConstants.Columns.Acc_Additional_Discount);
            txt_AccOfficeName.Text = GetSafeValue(row, "OfficeAccName");

            // تبويب الوكيل المسوّق
            txt_Marketer_Agency_Discount.Text = GetSafeDecimalText(row, "Marketer_Agency_Discount");
            SetComboTypeValue(cmb_Marketer_Agency_Disc_Type, row, "Marketer_Agency_Discount_Type", "PERCENT");

            txt_Marketer_Office_Service_Discount.Text = GetSafeDecimalText(row, "Marketer_Office_Service_Discount");
            SetComboTypeValue(cmb_Marketer_Office_Disc_Type, row, "Marketer_Office_Service_Discount_Type", "FIXED");

            txt_Marketer_Other_Discount.Text = GetSafeDecimalText(row, "Marketer_Other_Discount");
            SetComboTypeValue(cmb_Marketer_Other_Disc_Type, row, "Marketer_Other_Discount_Type", "FIXED");

            txt_Marketer_Buyer_Commission.Text = GetSafeDecimalText(row, "Marketer_Buyer_Commission");
            SetComboTypeValue(cmb_Marketer_Buyer_Commission_Type, row, "Marketer_Buyer_Commission_Type", "FIXED");

            txt_Acc_Marketer_Trading_ID.Text = GetSafeValue(row, "Marketer_Trading_Acc_ID");
            txt_Acc_Marketer_Trading_Name.Text = GetSafeValue(row, "MarketerTradingAccName");

            txt_Acc_Marketer_Agency_Discount_ID.Text = GetSafeValue(row, "Marketer_Agency_Discount_Acc_ID");
            txt_Acc_Marketer_Agency_Discount_Name.Text = GetSafeValue(row, "MarketerAgencyDiscAccName");

            txt_Acc_Marketer_Office_Discount_ID.Text = GetSafeValue(row, "Marketer_Office_Discount_Acc_ID");
            txt_Acc_Marketer_Office_Discount_Name.Text = GetSafeValue(row, "MarketerOfficeDiscAccName");

            txt_Acc_Marketer_Other_Discount_ID.Text = GetSafeValue(row, "Marketer_Other_Discount_Acc_ID");
            txt_Acc_Marketer_Other_Discount_Name.Text = GetSafeValue(row, "MarketerOtherDiscAccName");

            txt_Acc_Marketer_Buyer_Commission_ID.Text = GetSafeValue(row, "Marketer_Buyer_Commission_Acc_ID");
            txt_Acc_Marketer_Buyer_Commission_Name.Text = GetSafeValue(row, "MarketerBuyerCommAccName");

            // تبويب الإعدادات العامة
            txt_Marketer_Extra_Discount_1.Text = GetSafeDecimalText(row, "Marketer_Extra_Discount_1");
            SetComboTypeValue(cmb_Marketer_Extra_Disc1_Type, row, "Marketer_Extra_Discount_1_Type", "FIXED");
            txt_Acc_Marketer_Extra_Discount_1_ID.Text = GetSafeValue(row, "Marketer_Extra_Discount_1_Acc_ID");
            txt_Acc_Marketer_Extra_Discount_1_Name.Text = GetSafeValue(row, "MarketerExtraDisc1AccName");

            txt_Marketer_Extra_Discount_2.Text = GetSafeDecimalText(row, "Marketer_Extra_Discount_2");
            SetComboTypeValue(cmb_Marketer_Extra_Disc2_Type, row, "Marketer_Extra_Discount_2_Type", "FIXED");
            txt_Acc_Marketer_Extra_Discount_2_ID.Text = GetSafeValue(row, "Marketer_Extra_Discount_2_Acc_ID");
            txt_Acc_Marketer_Extra_Discount_2_Name.Text = GetSafeValue(row, "MarketerExtraDisc2AccName");

            num_Zakat_Percent.Text = GetSafeDecimalText(row, "Zakat_Percent");
            SetComboTypeValue(cmb_Zakat_Type, row, "Zakat_Type", "PERCENT");
            txt_Acc_Zakat_ID.Text = GetSafeValue(row, "Zakat_Acc_ID");
            txt_Acc_Zakat_Name.Text = GetSafeValue(row, "ZakatAccName");

            // حقول الرقابة السفلية (باستخدام FormatUserInfo الموروثة من BaseEntryForm)
            if (txt_CreatedBy != null && row.Table.Columns.Contains(SystemConstants.Columns.Created_By))
                txt_CreatedBy.Text = FormatUserInfo(row[SystemConstants.Columns.Created_By], row.Table.Columns.Contains("CreatedByName") ? row["CreatedByName"] : null);

            if (txt_CreatedAt != null && row.Table.Columns.Contains(SystemConstants.Columns.Created_At))
                txt_CreatedAt.Text = row[SystemConstants.Columns.Created_At] != DBNull.Value
                    ? Convert.ToDateTime(row[SystemConstants.Columns.Created_At]).ToString("yyyy/MM/dd  hh:mm tt")
                    : string.Empty;

            if (txt_UpdatedBy != null && row.Table.Columns.Contains(SystemConstants.Columns.Updated_By))
                txt_UpdatedBy.Text = FormatUserInfo(row[SystemConstants.Columns.Updated_By], row.Table.Columns.Contains("UpdatedByName") ? row["UpdatedByName"] : null);

            if (txt_UpdatedAt != null && row.Table.Columns.Contains(SystemConstants.Columns.Updated_At))
                txt_UpdatedAt.Text = row[SystemConstants.Columns.Updated_At] != DBNull.Value
                    ? Convert.ToDateTime(row[SystemConstants.Columns.Updated_At]).ToString("yyyy/MM/dd  hh:mm tt")
                    : string.Empty;
        }

        private AgencySettingsSaveModel BuildModelFromForm()
        {
            decimal.TryParse(num_FarmerComm?.Text?.Trim(), out decimal farmerComm);
            decimal.TryParse(num_BuyerFee?.Text?.Trim(), out decimal buyerFee);
            decimal.TryParse(num_OfficeFee?.Text?.Trim(), out decimal officeFee);
            decimal.TryParse(txt_Marketer_Agency_Discount?.Text?.Trim(), out decimal mktAgency);
            decimal.TryParse(txt_Marketer_Office_Service_Discount?.Text?.Trim(), out decimal mktOffice);
            decimal.TryParse(txt_Marketer_Other_Discount?.Text?.Trim(), out decimal mktOther);
            decimal.TryParse(txt_Marketer_Buyer_Commission?.Text?.Trim(), out decimal mktBuyer);
            decimal.TryParse(txt_Marketer_Extra_Discount_1?.Text?.Trim(), out decimal mktEx1);
            decimal.TryParse(txt_Marketer_Extra_Discount_2?.Text?.Trim(), out decimal mktEx2);
            decimal.TryParse(num_Zakat_Percent?.Text?.Trim(), out decimal zakat);

            return new AgencySettingsSaveModel
            {
                AgencyId = _loadedAgencyId,
                RowVersion = _currentRowVersion,
                UserId = GetEffectiveUserId(),

                AgencyName = txt_Agency_Name?.Text?.Trim() ?? string.Empty,
                EngAgencyName = Eng_Agency_Name?.Text?.Trim() ?? string.Empty,
                Phone1 = txt_Phone1?.Text?.Trim() ?? string.Empty,
                Phone2 = txt_Phone2?.Text?.Trim() ?? string.Empty,
                Address = txt_Address?.Text?.Trim() ?? string.Empty,
                EngAddress = Eng_txt_Address?.Text?.Trim() ?? string.Empty,
                Notes = txt_Notes?.Text?.Trim() ?? string.Empty,
                EngNotes = Eng_txt_Notes?.Text?.Trim() ?? string.Empty,

                FarmerCommission = farmerComm,
                FarmerCommissionType = GetComboTypeValue(cmb_Farmer_Comm_Type, "PERCENT"),
                AccFarmerId = txt_AccFarmerID?.Text?.Trim() ?? string.Empty,

                BuyerFee = buyerFee,
                BuyerFeeType = GetComboTypeValue(cmb_Buyer_Fee_Type, "FIXED"),
                AccBuyerId = txt_AccBuyerID?.Text?.Trim() ?? string.Empty,

                OfficeFee = officeFee,
                OfficeFeeType = GetComboTypeValue(cmb_Office_Fee_Type, "FIXED"),
                AccOfficeId = txt_AccOfficeID?.Text?.Trim() ?? string.Empty,

                AllowOverrideInInvoice = chk_AllowOverride != null && chk_AllowOverride.Checked,

                MarketerTradingAccId = txt_Acc_Marketer_Trading_ID?.Text?.Trim() ?? string.Empty,

                MarketerAgencyDiscount = mktAgency,
                MarketerAgencyDiscountType = GetComboTypeValue(cmb_Marketer_Agency_Disc_Type, "PERCENT"),
                MarketerAgencyDiscountAccId = txt_Acc_Marketer_Agency_Discount_ID?.Text?.Trim() ?? string.Empty,

                MarketerOfficeServiceDiscount = mktOffice,
                MarketerOfficeServiceDiscountType = GetComboTypeValue(cmb_Marketer_Office_Disc_Type, "FIXED"),
                MarketerOfficeDiscountAccId = txt_Acc_Marketer_Office_Discount_ID?.Text?.Trim() ?? string.Empty,

                MarketerOtherDiscount = mktOther,
                MarketerOtherDiscountType = GetComboTypeValue(cmb_Marketer_Other_Disc_Type, "FIXED"),
                MarketerOtherDiscountAccId = txt_Acc_Marketer_Other_Discount_ID?.Text?.Trim() ?? string.Empty,

                MarketerBuyerCommission = mktBuyer,
                MarketerBuyerCommissionType = GetComboTypeValue(cmb_Marketer_Buyer_Commission_Type, "FIXED"),
                MarketerBuyerCommissionAccId = txt_Acc_Marketer_Buyer_Commission_ID?.Text?.Trim() ?? string.Empty,

                ZakatPercent = zakat,
                ZakatType = GetComboTypeValue(cmb_Zakat_Type, "PERCENT"),
                ZakatAccId = txt_Acc_Zakat_ID?.Text?.Trim() ?? string.Empty,

                MarketerExtraDiscount1 = mktEx1,
                MarketerExtraDiscount1Type = GetComboTypeValue(cmb_Marketer_Extra_Disc1_Type, "FIXED"),
                MarketerExtraDiscount1AccId = txt_Acc_Marketer_Extra_Discount_1_ID?.Text?.Trim() ?? string.Empty,

                MarketerExtraDiscount2 = mktEx2,
                MarketerExtraDiscount2Type = GetComboTypeValue(cmb_Marketer_Extra_Disc2_Type, "FIXED"),
                MarketerExtraDiscount2AccId = txt_Acc_Marketer_Extra_Discount_2_ID?.Text?.Trim() ?? string.Empty
            };
        }

        #endregion

        #region القفل النشط والتدقيق المركزي والعمليات السيادية (CRUD)

        protected override string GetCurrentRecordIdForLock()
        {
            return _loadedAgencyId > 0 ? _loadedAgencyId.ToString() : "AGENCY_SINGLETON";
        }

        protected override string GetCurrentRecordIdForAudit()
        {
            return _loadedAgencyId > 0 ? _loadedAgencyId.ToString() : string.Empty;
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
            if (actionType == "UPDATE") return "تعديل إعدادات وسياسات وحسابات نظام الوكلاء";
            return base.GetAuditActionNotes(actionType);
        }

        public override async void OnNew()
        {
            if (_isBusy) return;

            try
            {
                if (_hasSingleRecord)
                {
                    MessageBox.Show("يُسمح بسجل إعدادات واحد فقط لنظام الوكلاء؛ يرجى استخدام زر «تعديل».", "سياسة السجل الوحيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ApplySingleRecordToolbarPolicy();
                    return;
                }

                await ReleaseActiveLockAsync();

                _loadedAgencyId = 0;
                _currentRowVersion = null;
                _hasFinancialMovements = false;
                _frozenAccountFields.Clear();
                _originalAuditSummary = string.Empty;
                _lastSavedAuditSummary = string.Empty;

                _isLoadingData = true;
                try
                {
                    ClearFormFields(this);
                    int nextId = await _agencyRepo.GetNextAgencyIdAsync();
                    txt_Agency_ID.Text = nextId.ToString();

                    num_FarmerComm.Text = "5.00";
                    num_BuyerFee.Text = "0.00";
                    num_OfficeFee.Text = "0.00";
                    chk_AllowOverride.Checked = true;

                    txt_Marketer_Agency_Discount.Text = "0.00";
                    txt_Marketer_Office_Service_Discount.Text = "0.00";
                    txt_Marketer_Other_Discount.Text = "0.00";
                    txt_Marketer_Buyer_Commission.Text = "0.00";
                    txt_Marketer_Extra_Discount_1.Text = "0.00";
                    txt_Marketer_Extra_Discount_2.Text = "0.00";
                    num_Zakat_Percent.Text = "0.00";

                    InitializeDiscountTypeComboBoxes();

                    foreach (var accIdTxt in GetAllLinkedAccountIdTextBoxes()) accIdTxt?.Clear();
                    foreach (var accNameTxt in GetAllLinkedAccountNameTextBoxes()) accNameTxt?.Clear();
                }
                finally { _isLoadingData = false; }

                ChangeFormMode(FormMode.New);
                if (tabControl1 != null && tabPage1 != null) tabControl1.SelectedTab = tabPage1;
                txt_Agency_Name?.Focus();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AgencySettingsForm.OnNew");
                MessageBox.Show($"حدث خطأ أثناء تهيئة الإعدادات: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnAddFrom()
        {
            MessageBox.Show("حظر سيادي: يُسمح بسجل إعدادات واحد فقط لنظام الوكلاء ولا يمكن نسخه.", "سياسة السجل الوحيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public override void OnDelete()
        {
            MessageBox.Show("حظر سيادي: لا يمكن حذف سجل إعدادات نظام الوكلاء.", "حماية النظام", MessageBoxButtons.OK, MessageBoxIcon.Stop);
        }

        public override async void OnEdit()
        {
            if (_isBusy) return;

            try
            {
                if (_loadedAgencyId <= 0 || CurrentMode == FormMode.New)
                {
                    MessageBox.Show("لا يوجد سجل إعدادات محفوظ للتعديل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // الطبقة الأولى: حجز القفل الحصري عبر RecordLockService
                if (!await TryAcquireEditLockAsync())
                    return;

                // الطبقة الثانية: فحص حي للوجود ونسخة RowVersion بعد تأمين القفل
                var state = await _agencyRepo.GetAgencyConcurrencyStateAsync(_loadedAgencyId);
                if (!state.Exists)
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show("لم يعد سجل الإعدادات موجوداً؛ سيتم إعادة تحميل الشاشة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    await InitializeSingleAgencyRecordAsync();
                    return;
                }

                if (!AgencySettingsRepository.AreRowVersionsEqual(_currentRowVersion, state.RowVersion))
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show(
                        "تنبيه تزامن: تم تعديل إعدادات الوكالة من قِبل مستخدم آخر أثناء استعراضك لها.\nتم تحديث الشاشة بأحدث بيانات محفوظة؛ يرجى مراجعتها ثم النقر على «تعديل» مجدداً.",
                        "تحديث البيانات",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    await LoadSingleAgencyAsync(_loadedAgencyId);
                    return;
                }

                // فحص مجمّع لحركات الوكالة والحسابات المرتبطة (استعلام واحد بدل 11)
                _frozenAccountFields.Clear();
                _hasFinancialMovements = await _agencyRepo.CheckIfAgencyHasMovementsAsync(_loadedAgencyId);

                if (_hasFinancialMovements)
                {
                    var allAccIds = GetAllLinkedAccountIdTextBoxes()
                        .Where(t => t != null && !string.IsNullOrWhiteSpace(t.Text))
                        .Select(t => t.Text.Trim())
                        .ToList();

                    var movedAccounts = await _agencyRepo.GetAccountsWithMovementsAsync(allAccIds);

                    foreach (var idTxt in GetAllLinkedAccountIdTextBoxes())
                    {
                        if (idTxt == null) continue;
                        string accId = idTxt.Text?.Trim();
                        if (!string.IsNullOrWhiteSpace(accId) && movedAccounts.Contains(accId))
                            _frozenAccountFields.Add(idTxt);
                    }
                }

                ChangeFormMode(FormMode.Edit);

                if (_hasFinancialMovements)
                {
                    MessageBox.Show(
                        _frozenAccountFields.Count > 0
                            ? $"تم تجميد ({_frozenAccountFields.Count}) حساب ربط لوجود حركات مالية سابقة عليها؛ الحسابات غير المستخدمة وبقية السياسات متاحة للتعديل."
                            : "توجد حركات وكالة مسجلة، وجميع حسابات الربط الحالية خالية من قيود مباشرة أو متاحة للتعديل وفق الضوابط الرقابية.",
                        "النظام الرقابي",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                txt_Agency_Name?.Focus();
            }
            catch (Exception ex)
            {
                await ReleaseActiveLockAsync();
                GlobalExceptionHandler.LogError(ex, "AgencySettingsForm.OnEdit");
                MessageBox.Show($"خطأ أثناء فتح التعديل: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                _frozenAccountFields.Clear();

                if (_loadedAgencyId > 0)
                    await LoadSingleAgencyAsync(_loadedAgencyId);
                else
                    await InitializeSingleAgencyRecordAsync();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AgencySettingsForm.OnCancel");
                MessageBox.Show($"حدث خطأ أثناء التراجع: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override bool ValidateFields(Control parent)
        {
            this.Validate();

            if (string.IsNullOrWhiteSpace(txt_Agency_Name?.Text))
            {
                FocusControlInTab(txt_Agency_Name, tabPage1);
                MessageBox.Show("يجب إدخال اسم الوكالة (عربي).", "منع الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txt_AccFarmerID?.Text))
            {
                FocusControlInTab(txt_AccFarmerID, tabPage2);
                MessageBox.Show("يجب ربط حساب «وكالة الرعوي» في تبويب تهيئة الحراجات (اضغط F9 أو انقر نقراً مزدوجاً).", "منع الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txt_AccBuyerID?.Text))
            {
                FocusControlInTab(txt_AccBuyerID, tabPage2);
                MessageBox.Show("يجب ربط حساب «وكالة المشتري» في تبويب تهيئة الحراجات (اضغط F9 أو انقر نقراً مزدوجاً).", "منع الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // التحقق من جميع حقول النسب والمبالغ وربط حساباتها عند كون القيمة > 0
            if (!ValidatePolicyRow("وكالة الرعوي (الحراجات)", num_FarmerComm, cmb_Farmer_Comm_Type, txt_AccFarmerID, tabPage2, requireAccountWhenPositive: true)) return false;
            if (!ValidatePolicyRow("وكالة المشتري (الحراجات)", num_BuyerFee, cmb_Buyer_Fee_Type, txt_AccBuyerID, tabPage2, requireAccountWhenPositive: true)) return false;
            if (!ValidatePolicyRow("خصم إضافي (الحراجات)", num_OfficeFee, cmb_Office_Fee_Type, txt_AccOfficeID, tabPage2, requireAccountWhenPositive: true)) return false;

            if (!ValidatePolicyRow("خصم الوكالة (المسوّق)", txt_Marketer_Agency_Discount, cmb_Marketer_Agency_Disc_Type, txt_Acc_Marketer_Agency_Discount_ID, tabPage3, requireAccountWhenPositive: true)) return false;
            if (!ValidatePolicyRow("خدمة مكتب (المسوّق)", txt_Marketer_Office_Service_Discount, cmb_Marketer_Office_Disc_Type, txt_Acc_Marketer_Office_Discount_ID, tabPage3, requireAccountWhenPositive: true)) return false;
            if (!ValidatePolicyRow("خصم آخر (المسوّق)", txt_Marketer_Other_Discount, cmb_Marketer_Other_Disc_Type, txt_Acc_Marketer_Other_Discount_ID, tabPage3, requireAccountWhenPositive: true)) return false;
            if (!ValidatePolicyRow("وكالة المشتري (المسوّق)", txt_Marketer_Buyer_Commission, cmb_Marketer_Buyer_Commission_Type, txt_Acc_Marketer_Buyer_Commission_ID, tabPage3, requireAccountWhenPositive: true)) return false;

            if (!ValidatePolicyRow("الزكاة (الإعدادات العامة)", num_Zakat_Percent, cmb_Zakat_Type, txt_Acc_Zakat_ID, tabPage4, requireAccountWhenPositive: true)) return false;
            if (!ValidatePolicyRow("خصم إضافي 1 (الإعدادات العامة)", txt_Marketer_Extra_Discount_1, cmb_Marketer_Extra_Disc1_Type, txt_Acc_Marketer_Extra_Discount_1_ID, tabPage4, requireAccountWhenPositive: true)) return false;
            if (!ValidatePolicyRow("خصم إضافي 2 (الإعدادات العامة)", txt_Marketer_Extra_Discount_2, cmb_Marketer_Extra_Disc2_Type, txt_Acc_Marketer_Extra_Discount_2_ID, tabPage4, requireAccountWhenPositive: true)) return false;

            return true;
        }

        private bool ValidatePolicyRow(
            string label,
            TextBox txtValue,
            ComboBox cmbType,
            TextBox txtAccId,
            TabPage ownerTab,
            bool requireAccountWhenPositive)
        {
            string raw = txtValue?.Text?.Trim() ?? string.Empty;
            decimal value = 0m;

            if (!string.IsNullOrWhiteSpace(raw) && !decimal.TryParse(raw, out value))
            {
                FocusControlInTab(txtValue, ownerTab);
                MessageBox.Show($"يرجى إدخال قيمة رقمية صحيحة في حقل «{label}».", "إدخال غير صالح", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (value < 0m)
            {
                FocusControlInTab(txtValue, ownerTab);
                MessageBox.Show($"قيمة «{label}» لا يمكن أن تكون سالبة.", "إدخال غير صالح", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string typeCode = GetComboTypeValue(cmbType, "FIXED");
            if (string.Equals(typeCode, "PERCENT", StringComparison.OrdinalIgnoreCase) && value > 100m)
            {
                FocusControlInTab(txtValue, ownerTab);
                MessageBox.Show($"النسبة المئوية في «{label}» ({value:F2}%) لا يمكن أن تتجاوز 100%.", "تجاوز النسبة", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            if (requireAccountWhenPositive && value > 0m && string.IsNullOrWhiteSpace(txtAccId?.Text))
            {
                FocusControlInTab(txtAccId, ownerTab);
                MessageBox.Show($"بما أن قيمة «{label}» أكبر من صفر، يجب ربط الحساب المقابل لها (اضغط F9 أو انقر نقراً مزدوجاً).", "ربط حساب إجباري", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void FocusControlInTab(Control ctrl, TabPage ownerTab)
        {
            if (tabControl1 != null && ownerTab != null && tabControl1.SelectedTab != ownerTab)
                tabControl1.SelectedTab = ownerTab;

            ctrl?.Focus();
            if (ctrl is TextBox txt) txt.SelectAll();
        }

        protected override async Task<bool> ExecuteSaveToDatabaseAsync(SqlTransaction transaction)
        {
            this.Validate();

            try
            {
                bool isNew = (CurrentMode == FormMode.New);
                AgencySettingsSaveModel model = BuildModelFromForm();

                int savedId = await _agencyRepo.SaveAgencySettingsAsync(model, isNew, transaction);
                if (savedId > 0)
                {
                    _loadedAgencyId = savedId;
                    _hasSingleRecord = true;
                    model.AgencyId = savedId;
                    txt_Agency_ID.Text = savedId.ToString();
                    _lastSavedAuditSummary = AgencySettingsRepository.BuildAgencyAuditSummary(model);
                    return true;
                }
                return false;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "حماية إعدادات الوكلاء", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ أثناء حفظ إعدادات الوكلاء: {ex.Message}");
            }
        }

        protected override async void RefreshData()
        {
            try
            {
                await ReleaseActiveLockAsync();
                _frozenAccountFields.Clear();

                if (_loadedAgencyId > 0)
                    await LoadSingleAgencyAsync(_loadedAgencyId);
                else
                    await InitializeSingleAgencyRecordAsync();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AgencySettingsForm.RefreshData");
                MessageBox.Show($"تعذّر تحديث الشاشة: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        #endregion

        #region البحث (F9 والبحث العام)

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
            if (keyData == Keys.F9 && !_isBusy && (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit))
            {
                if (GetDeepestActiveControl() is TextBox activeTxt &&
                    !activeTxt.ReadOnly &&
                    !_frozenAccountFields.Contains(activeTxt) &&
                    GetAllLinkedAccountIdTextBoxes().Contains(activeTxt))
                {
                    OpenAccountSearchForm(activeTxt);
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void OpenAccountSearchForm(TextBox txtId)
        {
            TextBox txtName = ResolveAccountNameTextBox(txtId);

            using (var search = new UniversalSearchForm("دليل الحسابات (F9)", _agencyRepo.GetAccountsLookupQuery()))
            {
                if (search.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(search.المعرف_المختار))
                {
                    _isLoadingData = true;
                    try
                    {
                        txtId.Text = search.المعرف_المختار.Trim();
                        if (txtName != null) txtName.Text = search.الاسم_المختار?.Trim() ?? string.Empty;
                    }
                    finally { _isLoadingData = false; }
                }
            }
        }

        public override async void OnSearch()
        {
            if (_isBusy) return;

            if (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit)
            {
                MessageBox.Show("لا يمكن البحث أثناء عملية الإضافة أو التعديل. يرجى الحفظ أو التراجع أولاً.", "تنبيه النظام", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (var search = new UniversalSearchForm("البحث عن وكالة مسجلة", _agencyRepo.GetAgenciesSearchQuery()))
                {
                    if (search.ShowDialog(this) == DialogResult.OK && int.TryParse(search.المعرف_المختار, out int id))
                    {
                        await LoadSingleAgencyAsync(id);
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AgencySettingsForm.OnSearch");
                MessageBox.Show($"خطأ أثناء فتح البحث: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
    }
}