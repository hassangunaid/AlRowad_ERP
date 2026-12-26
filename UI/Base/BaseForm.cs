using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.ComponentModel; // مطلوب لـ LicenseManager
using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.UI.Engines;
using AlRowad_ERP.UI.Infrastructure;

namespace AlRowad_ERP.UI.Base
{
    public class BaseForm : Form
    {
        protected Label lblShortcutBar;
        private Font _themeFont;

        public BaseForm()
        {
            
            this.Resize += BaseForm_Resize;
            // إعدادات واجهة المستخدم الافتراضية للرواد (RTL والخط القياسي)
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            _themeFont = new Font("Cairo", 10F);
            this.Font = _themeFont;

            // ==================================================
            // دستور الرواد المعماري: سلوك مجلدات وتطبيقات ويندوز
            // ==================================================

            // 1. جعل النافذة تفتح في موقع شلالي متزحزح تلقائياً لمنع تطابق وتراكم النوافذ
            this.StartPosition = FormStartPosition.WindowsDefaultLocation;

            // 2. إظهار أيقونة مستقلة لكل نافذة في شريط مهام الويندوز (Taskbar) للتنقل الحر بـ Alt+Tab
            this.ShowInTaskbar = true;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            try
            {
                await RefreshThemeAsync();
            }
            catch (Exception ex)
            {
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "Theme_Apply");
            }

            EnsureFormFitsWorkingArea();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            EnsureFormFitsWorkingArea();
        }

        protected virtual bool ClampToWorkingArea => true;

        /// <summary>
        /// يمنع تجاوز حدود النوافذ لمساحة العمل المتاحة (WorkingArea) حتى لا تختفي الأزرار السفلية خلف شريط المهام
        /// أو يصعد شريط العنوان أعلى الشاشة على الشاشات الصغيرة أو عند استخدام تكبير DPI.
        /// </summary>
        protected void EnsureFormFitsWorkingArea()
        {
            if (!ClampToWorkingArea || IsDisposed || Disposing || IsMdiChild)
                return;

            if (WindowState != FormWindowState.Normal)
                return;

            Rectangle workArea = Screen.FromControl(this).WorkingArea;
            if (workArea.Width <= 0 || workArea.Height <= 0)
                return;

            // السماح بتصغير الشاشة عند تجاوز MinimumSize لمساحة العمل الفعلية
            if (MinimumSize.Width > workArea.Width || MinimumSize.Height > workArea.Height)
            {
                MinimumSize = new Size(
                    Math.Min(MinimumSize.Width, workArea.Width),
                    Math.Min(MinimumSize.Height, workArea.Height));
            }

            bool wasShrunk = false;
            int targetWidth = Width;
            int targetHeight = Height;

            if (targetWidth > workArea.Width)
            {
                targetWidth = workArea.Width;
                wasShrunk = true;
            }
            if (targetHeight > workArea.Height)
            {
                targetHeight = workArea.Height;
                wasShrunk = true;
            }

            if (wasShrunk)
            {
                AutoScroll = true;
                Size = new Size(targetWidth, targetHeight);
            }

            int targetLeft = Left;
            int targetTop = Top;

            if (targetLeft + Width > workArea.Right)
                targetLeft = workArea.Right - Width;
            if (targetTop + Height > workArea.Bottom)
                targetTop = workArea.Bottom - Height;
            if (targetLeft < workArea.Left)
                targetLeft = workArea.Left;
            if (targetTop < workArea.Top)
                targetTop = workArea.Top;

            if (targetLeft != Left || targetTop != Top)
                Location = new Point(targetLeft, targetTop);
        }

        public async Task RefreshThemeAsync()
        {
            if (IsDisposed || Disposing)
                return;

            Font previousFont = _themeFont;
            _themeFont = await ThemeManager.ApplyThemeToFormAsync(this);

            if (previousFont != null && !ReferenceEquals(previousFont, _themeFont))
                previousFont.Dispose();
        }

        protected override void Dispose(bool disposing)
        {
            Font themeFont = _themeFont;
            _themeFont = null;
            base.Dispose(disposing);
            if (disposing)
                themeFont?.Dispose();
        }

        // هذا الحدث يعمل تلقائياً في كل مرة يقوم فيها المستخدم بتكبير، تصغير، أو سحب الشاشة
        private void BaseForm_Resize(object sender, EventArgs e)
        {
            AdjustBarScale();
        }

        // الدالة السحرية لحساب أبعاد الشريط وحجم الخط ديناميكياً
        private void AdjustBarScale()
        {
            // التأكد من أن أداة الشريط موجودة ولها أبعاد حقيقية لمنع أخطاء الحسابات
            if (lblShortcutBar == null || this.Width <= 0 || this.Height <= 0) return;

            // =========================================================
            // 1. ضبط الارتفاع (الطول الرأسي) للشريط نسبياً
            // =========================================================
            int calculatedHeight = (int)(this.Height * 0.05);
            lblShortcutBar.Height = Math.Max(38, Math.Min(calculatedHeight, 55));

            // =========================================================
            // 2. الحساب الذكي لحجم الخط ليتناسب مع عرض الشاشة تماماً
            // =========================================================
            string textToMeasure = "الاضافة (F6)   |   التعديل (F5)   |   التراجع (F4)   |   الحفظ (F10)   |   الحذف (Ctrl+D)   |   البحث (F9)   |   قائمة العملاء (F7)   |   قائمة الموردين (F8)";
            lblShortcutBar.Text = textToMeasure;

            // نبدأ بأكبر حجم خط مسموح به ومريح للعين
            float startingFontSize = 14f;
            Font testFont = new Font("Segoe UI", startingFontSize, FontStyle.Bold);

            // نترك مسافة أمان (Margin) على أطراف الشاشة لكي لا يلتصق النص بالحواف
            int availableWidth = this.Width - 40;

            // استخدام كائن الجرافيكس لقياس الطول الفعلي للنص بالبكسل
            using (Graphics g = lblShortcutBar.CreateGraphics())
            {
                // قياس طول النص الحالي بناءً على الخط الافتراضي
                SizeF textSize = g.MeasureString(textToMeasure, testFont);

                // حلقة ذكية: طالما أن طول النص بالبكسل أكبر من عرض الشاشة، قم بتصغير الخط بمقدار 0.5
                while (textSize.Width > availableWidth && startingFontSize > 8f)
                {
                    startingFontSize -= 0.5f; // تصغير الخط تدريجياً
                    testFont.Dispose(); // التخلص من الخط القديم لتوفير الذاكرة
                    testFont = new Font("Segoe UI", startingFontSize, FontStyle.Bold);

                    // إعادة قياس النص بالحجم الجديد
                    textSize = g.MeasureString(textToMeasure, testFont);
                }
            }

            // تطبيق الخط النهائي المحسوب بدقة والذي يضمن احتواء النص بنسبة 100%
            lblShortcutBar.Font = testFont;
        }


        // 3. فرض التركيز: إجبار النافذة الحرة لتكون دائماً في المقدمة فور تفعيلها
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            if (this.DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            try
            {
                var appIcon = SystemIconProvider.GetAppIcon();
                if (appIcon != null)
                    this.Icon = appIcon;
            }
            catch { }

            AttachGlobalGridErrorHandlers(this);

            this.Activate();
            this.BringToFront();
        }

        private bool _gridErrorNoticeShown = false;

        private void AttachGlobalGridErrorHandlers(Control root)
        {
            if (root == null) return;

            foreach (Control ctrl in root.Controls)
            {
                if (ctrl is DataGridView dgv)
                {
                    dgv.DataError -= GlobalDataGridView_DataError;
                    dgv.DataError += GlobalDataGridView_DataError;
                }

                if (ctrl.HasChildren)
                {
                    AttachGlobalGridErrorHandlers(ctrl);
                }
            }
        }

        private void GlobalDataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            var info = ErrorCatalog.Resolve(e.Exception, "DataGridView.DataError");
            DatabaseHelper.LogSystemError(
                $"[{info.ErrorCode}] Grid={((Control)sender)?.Name} Row={e.RowIndex} Col={e.ColumnIndex} | {e.Exception?.Message}",
                e.Exception?.StackTrace,
                "DataGridView.DataError");

            if (!_gridErrorNoticeShown && !this.IsDisposed)
            {
                _gridErrorNoticeShown = true;
                MessageBox.Show(
                    ErrorCatalog.FormatUserMessage(info),
                    SystemConstants.Messages.SystemProtectionTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
        protected void ClearFormFields(Control container = null)
        {
            if (container == null) container = this;

            foreach (Control ctrl in container.Controls)
            {
                // 1. تفريغ صناديق النصوص
                if (ctrl is TextBox txt)
                {
                    txt.Clear();
                }
                // 2. إلغاء تحديد صناديق الاختيار
                else if (ctrl is CheckBox chk)
                {
                    chk.Checked = false;
                }
                // 3. إعادة القوائم المنسدلة للوضع الافتراضي الفارغ
                else if (ctrl is ComboBox cmb)
                {
                    if (cmb.Items.Count > 0) cmb.SelectedIndex = -1;
                    else cmb.Text = string.Empty;
                }
                // 4. تصفير الخيارات الدائرية
                else if (ctrl is RadioButton rdo)
                {
                    rdo.Checked = false;
                }
                // 5. الغوص داخل الحاويات والألواح (GroupBox, Panel, TableLayoutPanel) لتطهير ما بداخلها
                else if (ctrl.HasChildren)
                {
                    ClearFormFields(ctrl);
                }
            }
        }

        // معالج الإغلاق الآمن لتحرير موارد قاعدة البيانات
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 💡 حظر استدعاء قاعدة البيانات أثناء التصميم لمنع انهيار الـ Designer
            if (this.DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                base.OnFormClosing(e);
                return;
            }

            try
            {
                }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"خطأ عند إغلاق الاتصال: {ex.Message}");
            }
            base.OnFormClosing(e);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // BaseForm
            // 
            this.ClientSize = new System.Drawing.Size(278, 244);
            this.Name = "BaseForm";
            this.ResumeLayout(false);

        }
    }
}