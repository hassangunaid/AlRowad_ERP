using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Core.Security;
using AlRowad_ERP.Data;
using AlRowad_ERP.Models;
using AlRowad_ERP.UI.Base;
using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.UI.Settings
{
    /// <summary>
    /// شاشة متغيرات الإدارات (الحسابات، المبيعات، المخازن) للتحكم المركزي في عدد الأصفار بعد الفاصلة العشرية.
    /// التصميم مفصول بالكامل في Frm_ModuleSettings.Designer.cs وتستخدم شريط AlRowadSettingsToolBar الموحد.
    /// </summary>
    [ScreenPermission("إدارة النظام", "متغيرات الإدارات والأرقام", SortOrder = 55)]
    public partial class Frm_ModuleSettings : BaseEntryForm
    {
        private readonly SystemSettingsRepository _settingsRepo = new SystemSettingsRepository();
        private bool _isBinding = false;

        private bool IsInDesignMode =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode;

        // التسجيل الرقابي يتم داخل SystemSettingsRepository
        protected override bool EnableCentralizedAuditLog => false;
        protected override bool OpenMaximizedByDefault => false;

        public Frm_ModuleSettings()
        {
            InitializeComponent();

            MainTableName = SystemConstants.Tables.System_Settings;
            this.Load -= Frm_ModuleSettings_Load;
            this.Load += Frm_ModuleSettings_Load;
        }

        private async void Frm_ModuleSettings_Load(object sender, EventArgs e)
        {
            if (IsInDesignMode) return;
            await LoadSettingsAsync();
        }

        private async Task LoadSettingsAsync()
        {
            try
            {
                _isBinding = true;
                ShowLoading();

                ModuleDecimalSettingsDto dto = await _settingsRepo.GetDecimalSettingsAsync();
                numAccDecimals.Value = SystemSettingsHelper.ClampDecimals(dto.AccountingDecimals);
                numFxDecimals.Value = SystemSettingsHelper.ClampDecimals(dto.ExchangeRateDecimals);
                numSalesPriceDecimals.Value = SystemSettingsHelper.ClampDecimals(dto.SalesPriceDecimals);
                numSalesQtyDecimals.Value = SystemSettingsHelper.ClampDecimals(dto.SalesQuantityDecimals);
                numSalesDiscDecimals.Value = SystemSettingsHelper.ClampDecimals(dto.SalesDiscountDecimals);
                numInvPriceDecimals.Value = SystemSettingsHelper.ClampDecimals(dto.InventoryPriceDecimals);
                numInvQtyDecimals.Value = SystemSettingsHelper.ClampDecimals(dto.InventoryQuantityDecimals);

                UpdatePreviews();
                ChangeFormMode(FormMode.RecordSelected);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_ModuleSettings.LoadSettingsAsync");
                MessageBox.Show($"تعذر تحميل متغيرات الإدارات:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isBinding = false;
                HideLoading();
            }
        }

        private void NumericDecimals_ValueChanged(object sender, EventArgs e)
        {
            if (_isBinding) return;
            UpdatePreviews();
        }

        private void UpdatePreviews()
        {
            lblAccPreview.Text = "معاينة: " + (1250m).ToString(SystemSettingsHelper.GetFormatString((int)numAccDecimals.Value));
            lblFxPreview.Text = "معاينة: " + (530.5m).ToString(SystemSettingsHelper.GetFormatString((int)numFxDecimals.Value));
            lblSalesPricePreview.Text = "معاينة: " + (250m).ToString(SystemSettingsHelper.GetFormatString((int)numSalesPriceDecimals.Value));
            lblSalesQtyPreview.Text = "معاينة: " + (15m).ToString(SystemSettingsHelper.GetFormatString((int)numSalesQtyDecimals.Value));
            lblSalesDiscPreview.Text = "معاينة: " + (5m).ToString(SystemSettingsHelper.GetFormatString((int)numSalesDiscDecimals.Value)) + " %";
            lblInvPricePreview.Text = "معاينة: " + (120m).ToString(SystemSettingsHelper.GetFormatString((int)numInvPriceDecimals.Value));
            lblInvQtyPreview.Text = "معاينة: " + (30m).ToString(SystemSettingsHelper.GetFormatString((int)numInvQtyDecimals.Value));
        }

        protected override void LockControls(Control parent, bool isReadOnly)
        {
            bool isAdmin = ActiveUser != null && ActiveUser.IsSuperAdmin;
            bool editable = !isReadOnly && isAdmin;

            numAccDecimals.Enabled = editable;
            numFxDecimals.Enabled = editable;
            numSalesPriceDecimals.Enabled = editable;
            numSalesQtyDecimals.Enabled = editable;
            numSalesDiscDecimals.Enabled = editable;
            numInvPriceDecimals.Enabled = editable;
            numInvQtyDecimals.Enabled = editable;

            if (SettingsToolBar != null && !isAdmin)
            {
                SettingsToolBar.btn_Edit.Enabled = false;
                SettingsToolBar.btn_Save.Enabled = false;
                SettingsToolBar.btn_Cancel.Enabled = false;
            }
        }

        public override void OnEdit()
        {
            if (ActiveUser == null || !ActiveUser.IsSuperAdmin)
            {
                MessageBox.Show("تعديل متغيرات الإدارات متاح لمدير النظام فقط.", "صلاحية مقيّدة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ChangeFormMode(FormMode.Edit);
        }

        public override async void OnCancel()
        {
            await LoadSettingsAsync();
        }

        public override void OnDelete()
        {
            MessageBox.Show("متغيرات الإدارات الأساسية محمية ولا يمكن حذفها.", "قيد سيادي", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        protected override async Task<bool> ExecuteSaveToDatabaseAsync(SqlTransaction transaction)
        {
            var dto = new ModuleDecimalSettingsDto
            {
                AccountingDecimals = (int)numAccDecimals.Value,
                ExchangeRateDecimals = (int)numFxDecimals.Value,
                SalesPriceDecimals = (int)numSalesPriceDecimals.Value,
                SalesQuantityDecimals = (int)numSalesQtyDecimals.Value,
                SalesDiscountDecimals = (int)numSalesDiscDecimals.Value,
                InventoryPriceDecimals = (int)numInvPriceDecimals.Value,
                InventoryQuantityDecimals = (int)numInvQtyDecimals.Value
            };

            await _settingsRepo.SaveDecimalSettingsAsync(dto, GetEffectiveUserId(), transaction);
            return true;
        }

        protected override async void RefreshData()
        {
            await _settingsRepo.LoadIntoHelperAsync();
            await LoadSettingsAsync();
        }
    }
}
