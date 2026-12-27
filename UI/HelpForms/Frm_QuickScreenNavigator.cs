using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Core.Security;
using AlRowad_ERP.Models;
using AlRowad_ERP.Services;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Windows.Forms;

namespace AlRowad_ERP.HelpForms
{
    /// <summary>
    /// نافذة الانتقال السريع الآمنة للمستخدم في بيئتي التطوير والإنتاج (Debug / Release).
    /// - مستقلة كلياً عن DevelopmentLauncherForm.
    /// - تخضع لنظام الصلاحيات الفعلي (UserSession.HasPermission) عند العرض وعند الفتح.
    /// - تعرض فقط الشاشات التشغيلية الموسومة بـ [ScreenPermission] بأسمائها العربية.
    /// - لا تحتوي على SQL أو DataTable/DataRow، ومصمّمها مفصول بالكامل في Frm_QuickScreenNavigator.Designer.cs.
    /// </summary>
    public partial class Frm_QuickScreenNavigator : BaseForm
    {
        private List<QuickScreenItemDto> _allowedScreens = new List<QuickScreenItemDto>();
        private List<QuickScreenItemDto> _filteredScreens = new List<QuickScreenItemDto>();
        private bool _isBinding = false;
        private bool _isOpening = false;

        private bool IsInDesignMode =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode;

        public Frm_QuickScreenNavigator()
        {
            InitializeComponent();
            this.ShowInTaskbar = false;
            this.Load -= Frm_QuickScreenNavigator_Load;
            this.Load += Frm_QuickScreenNavigator_Load;
        }

        private void Frm_QuickScreenNavigator_Load(object sender, EventArgs e)
        {
            if (IsInDesignMode)
                return;

            // بوابة أمان الجلسة: منع الفتح بدون تسجيل دخول صالح
            if (SystemConstants.CurrentUser == null || UserSession.UserId <= 0)
            {
                MessageBox.Show(
                    "انتهت جلسة المستخدم أو لم يتم تسجيل الدخول. يرجى إعادة الدخول للنظام.",
                    "حماية الجلسة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);
                this.Close();
                return;
            }

            LoadAllowedScreens();
            txtSearch.Focus();
        }

        private void LoadAllowedScreens()
        {
            _isBinding = true;
            try
            {
                _allowedScreens = QuickScreenNavigationService.DiscoverAllowedOperationalScreens(Assembly.GetExecutingAssembly());

                var moduleOptions = QuickScreenNavigationService.GetModuleOptions(_allowedScreens);
                cmbModule.DataSource = moduleOptions;
                cmbModule.SelectedIndex = 0;

                ApplyFilter();
            }
            finally
            {
                _isBinding = false;
            }
        }

        private void ApplyFilter()
        {
            string selectedModule = cmbModule.SelectedItem as string ?? QuickScreenNavigationService.AllModulesOption;
            _filteredScreens = QuickScreenNavigationService.FilterScreens(_allowedScreens, selectedModule, txtSearch.Text);

            dgvScreens.DataSource = null;
            dgvScreens.DataSource = _filteredScreens;

            if (_filteredScreens.Count > 0)
            {
                dgvScreens.ClearSelection();
                dgvScreens.Rows[0].Selected = true;
                dgvScreens.CurrentCell = dgvScreens.Rows[0].Cells[0];
            }

            btnOpen.Enabled = _filteredScreens.Count > 0;
            lblCount.Text = _allowedScreens.Count == 0
                ? "لا توجد شاشات مصرّح لك بفتحها حالياً."
                : $"الشاشات المتاحة: {_filteredScreens.Count} من أصل {_allowedScreens.Count}";
        }

        private void FilterControls_Changed(object sender, EventArgs e)
        {
            if (_isBinding)
                return;
            ApplyFilter();
        }

        private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down && dgvScreens.Rows.Count > 0)
            {
                dgvScreens.Focus();
                e.Handled = true;
            }
        }

        private void DgvScreens_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                OpenSelectedScreen();
            }
        }

        private void DgvScreens_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                OpenSelectedScreen();
        }

        private void BtnOpen_Click(object sender, EventArgs e)
        {
            OpenSelectedScreen();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void OpenSelectedScreen()
        {
            if (_isOpening || dgvScreens.CurrentRow == null)
                return;

            var item = dgvScreens.CurrentRow.DataBoundItem as QuickScreenItemDto;
            if (item == null || item.FormType == null)
                return;

            // إعادة التحقق من الجلسة والصلاحية لحظة التنفيذ (Defense in Depth)
            if (SystemConstants.CurrentUser == null || UserSession.UserId <= 0)
            {
                MessageBox.Show(
                    "انتهت جلسة المستخدم. يرجى إعادة تسجيل الدخول.",
                    "حماية الجلسة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);
                this.Close();
                return;
            }

            if (!UserSession.HasPermission(item.PermissionCode, PermissionAction.View))
            {
                MessageBox.Show(
                    $"عذراً، لا تملك صلاحية فتح شاشة ({item.DisplayName}).",
                    "صلاحية غير متاحة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Stop);
                return;
            }

            try
            {
                _isOpening = true;
                this.UseWaitCursor = true;

                Form frm = (Form)Activator.CreateInstance(item.FormType);
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.ShowInTaskbar = true;

                FormMonitor.راقب_الشاشة(frm);

                frm.Show();
                frm.BringToFront();
                frm.Activate();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                Exception realEx = (ex is TargetInvocationException tie && tie.InnerException != null)
                    ? tie.InnerException
                    : ex;

                var info = ErrorCatalog.Resolve(realEx, "QuickScreenNavigator.Open");
                DatabaseHelper.LogSystemError(
                    $"[{info.ErrorCode}] Screen={item.PermissionCode} | {realEx.Message}",
                    realEx.StackTrace,
                    "QuickScreenNavigator.Open");

                MessageBox.Show(
                    ErrorCatalog.FormatUserMessage(info),
                    "خطأ في فتح الشاشة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                this.UseWaitCursor = false;
                _isOpening = false;
            }
        }
    }
}
