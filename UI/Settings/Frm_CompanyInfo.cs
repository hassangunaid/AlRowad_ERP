using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Models;
using AlRowad_ERP.Repositories;
using AlRowad_ERP.UI.Base;
using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Windows.Forms;

using AlRowad_ERP.Core.Security;

namespace AlRowad_ERP.UI.Settings
{
    [ScreenPermission("إدارة النظام", "بيانات المؤسسة", SortOrder = 40)]
    public partial class Frm_CompanyInfo : BaseEntryForm
    {
        private readonly CompanyRepository _companyRepo;

        private int _loadedCompanyId = 0;
        private string _loadedStateSignature = "EMPTY";
        private string _originalAuditSummary = string.Empty;
        private string _lastSavedAuditSummary = string.Empty;
        private byte[] _logoBytes = null;
        private bool _isBusy = false;

        private ContextMenuStrip _logoContextMenu;

        protected override bool OpenMaximizedByDefault => false;

        private bool IsInDesignMode =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode;

        public Frm_CompanyInfo()
        {
            InitializeComponent();

            MainTableName = SystemConstants.Tables.Company_Info;
            _companyRepo = new CompanyRepository();

            ConfigureFieldLimitsAndEvents();
        }

        private void ConfigureFieldLimitsAndEvents()
        {
            if (txtCompanyNameAr != null) txtCompanyNameAr.MaxLength = 250;
            if (txtCompanyNameEn != null) txtCompanyNameEn.MaxLength = 250;
            if (txtTaxNumber != null) txtTaxNumber.MaxLength = 50;
            if (txtCommercialRecord != null) txtCommercialRecord.MaxLength = 50;
            if (txtAddress != null) txtAddress.MaxLength = 500;
            if (txtPhone != null) txtPhone.MaxLength = 50;
            if (txtEmail != null) txtEmail.MaxLength = 100;
            if (txtActivityDesc != null) txtActivityDesc.MaxLength = 500;

            if (btnBrowseLogo != null)
            {
                btnBrowseLogo.Click -= btnBrowseLogo_Click;
                btnBrowseLogo.Click += btnBrowseLogo_Click;
            }

            // قائمة سياقية على مربع الشعار لإزالة الشعار عند التعديل
            if (picLogo != null)
            {
                _logoContextMenu = new ContextMenuStrip { RightToLeft = RightToLeft.Yes };
                var removeItem = new ToolStripMenuItem("إزالة الشعار");
                removeItem.Click += (s, ev) =>
                {
                    if (CurrentMode != FormMode.Edit && CurrentMode != FormMode.New) return;
                    SetLogoPreview(null);
                };
                _logoContextMenu.Items.Add(removeItem);

                picLogo.MouseDown += (s, ev) =>
                {
                    if (ev.Button == MouseButtons.Right &&
                        (CurrentMode == FormMode.Edit || CurrentMode == FormMode.New) &&
                        _logoBytes != null && _logoBytes.Length > 0)
                    {
                        _logoContextMenu.Show(Cursor.Position);
                    }
                };
            }
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (IsInDesignMode) return;

            await LoadDataAsync();
            ChangeFormMode(FormMode.View);
        }

        #region إدارة الحالة والعرض والشعار الآمن (GDI+ Safe)

        protected override void LockControls(Control parent, bool isReadOnly)
        {
            base.LockControls(parent, isReadOnly);

            if (btnBrowseLogo != null)
                btnBrowseLogo.Enabled = !isReadOnly;
        }

        private void SetLogoPreview(byte[] imageBytes)
        {
            _logoBytes = (imageBytes != null && imageBytes.Length > 0) ? imageBytes : null;

            if (picLogo == null) return;

            Image previousImage = picLogo.Image;
            picLogo.Image = null;
            previousImage?.Dispose();

            if (_logoBytes == null) return;

            // إنشاء نسخة مستقلة (Bitmap) داخل الذاكرة لتجنب خطأ GDI+ بعد إغلاق MemoryStream
            using (var ms = new MemoryStream(_logoBytes))
            using (var tempImg = Image.FromStream(ms))
            {
                picLogo.Image = new Bitmap(tempImg);
            }
        }

        private async Task LoadDataAsync()
        {
            if (_isBusy) return;

            _isBusy = true;
            try
            {
                var state = await _companyRepo.GetConcurrencyStateAsync();
                _loadedCompanyId = state.CompanyId;
                _loadedStateSignature = state.StateSignature;

                if (state.Exists && state.Data != null)
                {
                    var company = state.Data;
                    txtCompanyNameAr.Text = company.Company_Name_Ar ?? string.Empty;
                    txtCompanyNameEn.Text = company.Company_Name_En ?? string.Empty;
                    txtTaxNumber.Text = company.Tax_Number ?? string.Empty;
                    txtCommercialRecord.Text = company.Commercial_Record ?? string.Empty;
                    txtAddress.Text = company.Address ?? string.Empty;
                    txtPhone.Text = company.Phone ?? string.Empty;
                    txtEmail.Text = company.Email ?? string.Empty;
                    if (txtActivityDesc != null)
                        txtActivityDesc.Text = company.Company_Activity_Desc ?? string.Empty;

                    SetLogoPreview(company.Logo);
                    _originalAuditSummary = CompanyRepository.BuildCompanyAuditSummary(company);
                }
                else
                {
                    ClearControls();
                    _originalAuditSummary = "إدخال أولي لبيانات المؤسسة";
                }

                _lastSavedAuditSummary = string.Empty;
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_CompanyInfo.LoadDataAsync");
                MessageBox.Show($"حدث خطأ أثناء تحميل بيانات المؤسسة: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isBusy = false;
            }
        }

        private void btnBrowseLogo_Click(object sender, EventArgs e)
        {
            if (CurrentMode != FormMode.Edit && CurrentMode != FormMode.New)
                return;

            using (var openDlg = new OpenFileDialog())
            {
                openDlg.Title = "اختر شعار المؤسسة";
                openDlg.Filter = "ملفات الصور (*.png; *.jpg; *.jpeg; *.bmp)|*.png;*.jpg;*.jpeg;*.bmp";

                if (openDlg.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    var fileInfo = new FileInfo(openDlg.FileName);
                    if (fileInfo.Length > CompanyRepository.MaxLogoSizeBytes)
                    {
                        MessageBox.Show(
                            "حجم الصورة المختارة يتجاوز الحد الأقصى المسموح (2 ميجابايت).\nيرجى اختيار صورة بحجم أصغر لضمان سرعة التقارير.",
                            "حجم الشعار كبير",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    byte[] bytes = File.ReadAllBytes(openDlg.FileName);
                    SetLogoPreview(bytes);
                }
                catch (Exception ex)
                {
                    GlobalExceptionHandler.LogError(ex, "Frm_CompanyInfo.BrowseLogo");
                    MessageBox.Show($"تعذّر تحميل ملف الصورة؛ تأكد من أنها صورة صالحة.\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearControls()
        {
            txtCompanyNameAr?.Clear();
            txtCompanyNameEn?.Clear();
            txtTaxNumber?.Clear();
            txtCommercialRecord?.Clear();
            txtAddress?.Clear();
            txtPhone?.Clear();
            txtEmail?.Clear();
            txtActivityDesc?.Clear();
            SetLogoPreview(null);
        }

        #endregion

        #region العمليات السيادية والقفل النشط والتدقيق المركزي

        private CompanyInfoDto BuildDtoFromForm()
        {
            return new CompanyInfoDto
            {
                Company_ID = _loadedCompanyId,
                Company_Name_Ar = txtCompanyNameAr?.Text?.Trim() ?? string.Empty,
                Company_Name_En = txtCompanyNameEn?.Text?.Trim() ?? string.Empty,
                Tax_Number = txtTaxNumber?.Text?.Trim() ?? string.Empty,
                Commercial_Record = txtCommercialRecord?.Text?.Trim() ?? string.Empty,
                Address = txtAddress?.Text?.Trim() ?? string.Empty,
                Phone = txtPhone?.Text?.Trim() ?? string.Empty,
                Email = txtEmail?.Text?.Trim() ?? string.Empty,
                Company_Activity_Desc = txtActivityDesc?.Text?.Trim() ?? string.Empty,
                Logo = _logoBytes
            };
        }

        protected override string GetCurrentRecordIdForLock()
        {
            return _loadedCompanyId > 0 ? _loadedCompanyId.ToString() : "COMPANY_SINGLETON";
        }

        protected override string GetCurrentRecordIdForAudit()
        {
            return _loadedCompanyId > 0 ? _loadedCompanyId.ToString() : "1";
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
            if (actionType == "UPDATE") return "تعديل البيانات الأساسية للمؤسسة والشعار";
            return base.GetAuditActionNotes(actionType);
        }

        public override void OnNew()
        {
            // شاشة إعدادات المؤسسة تحتوي على سجل سيادي واحد فقط؛ يُفتح للتعديل
            OnEdit();
        }

        public override void OnDelete()
        {
            MessageBox.Show("حظر سيادي: لا يمكن حذف سجل بيانات المؤسسة الأساسية.", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Stop);
        }

        public override async void OnEdit()
        {
            if (_isBusy) return;

            try
            {
                // الطبقة الأولى: حجز القفل الحصري عبر RecordLockService
                if (!await TryAcquireEditLockAsync())
                    return;

                // الطبقة الثانية: فحص حي لبصمة البيانات لمنع الكتابة الفوقية
                var liveState = await _companyRepo.GetConcurrencyStateAsync();
                if (!string.Equals(liveState.StateSignature, _loadedStateSignature, StringComparison.Ordinal))
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show(
                        "تنبيه تزامن: تم تعديل بيانات المؤسسة من قِبل مستخدم آخر أثناء استعراضك لها.\nتم تحديث الشاشة بأحدث بيانات محفوظة؛ يرجى مراجعتها ثم النقر على «تعديل» مجدداً.",
                        "تحديث البيانات",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    await LoadDataAsync();
                    return;
                }

                ChangeFormMode(FormMode.Edit);
                txtCompanyNameAr?.Focus();
            }
            catch (Exception ex)
            {
                await ReleaseActiveLockAsync();
                GlobalExceptionHandler.LogError(ex, "Frm_CompanyInfo.OnEdit");
                MessageBox.Show("خطأ أثناء فتح وضع التعديل: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                await LoadDataAsync();
                ChangeFormMode(FormMode.View);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_CompanyInfo.OnCancel");
                MessageBox.Show("حدث خطأ أثناء التراجع: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override bool ValidateFields(Control parent)
        {
            this.Validate();

            if (string.IsNullOrWhiteSpace(txtCompanyNameAr?.Text))
            {
                MessageBox.Show("اسم المؤسسة بالعربي حقل إجباري.", "تحقق أمني", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCompanyNameAr?.Focus();
                return false;
            }

            string email = txtEmail?.Text?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(email))
            {
                try
                {
                    var addr = new MailAddress(email);
                    if (!string.Equals(addr.Address, email, StringComparison.OrdinalIgnoreCase))
                        throw new FormatException();
                }
                catch
                {
                    MessageBox.Show("صيغة البريد الإلكتروني غير صحيحة.", "تحقق أمني", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail?.Focus();
                    return false;
                }
            }

            return true;
        }

        protected override async Task<bool> ExecuteSaveToDatabaseAsync(SqlTransaction transaction)
        {
            this.Validate();

            try
            {
                CompanyInfoDto company = BuildDtoFromForm();
                int savedId = await _companyRepo.SaveCompanyInfoAsync(company, _loadedStateSignature, transaction);

                if (savedId > 0)
                {
                    _loadedCompanyId = savedId;
                    company.Company_ID = savedId;
                    _lastSavedAuditSummary = CompanyRepository.BuildCompanyAuditSummary(company);
                    return true;
                }
                return false;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "حماية بيانات المؤسسة", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"فشل حفظ بيانات المؤسسة: {ex.Message}");
            }
        }

        protected override async void RefreshData()
        {
            try
            {
                await ReleaseActiveLockAsync();
                await LoadDataAsync();
                ChangeFormMode(FormMode.View);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_CompanyInfo.RefreshData");
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            SetLogoPreview(null);
            _logoContextMenu?.Dispose();
            base.OnFormClosed(e);
        }

        #endregion
    }
}