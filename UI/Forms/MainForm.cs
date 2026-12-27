using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace AlRowad_ERP.Forms
{
    public partial class MainForm : BaseForm
    {
        private static readonly Dictionary<string, Type> _formTypeCache =
            new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);

        private static readonly CultureInfo _arabicCulture = ResolveArabicCulture();

        private bool _isOpeningForm = false;
        private bool _isSwitchingUser = false;
        private Image _externalBackgroundImage;

        private bool IsInDesignMode =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode;

        protected override CreateParams CreateParams
        {
            get
            {
                // تقليل الوميض عند رسم صورة الخلفية الممدّدة مع العناصر الأبناء
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED
                return cp;
            }
        }

        public MainForm()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            this.SetStyle(
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint,
                true);
            this.UpdateStyles();

            EnableDoubleBuffering(panel1);
            TryLoadExternalBackgroundImage();

            // منع تكرار ربط الحدث حتى لو أعيد توليده من المصمم
            this.Load -= MainForm_Load;
            this.Load += MainForm_Load;
        }

        /// <summary>
        /// يحاول تحميل خلفية الشاشة الرئيسية من ملف خارجي اختياري بجانب الملف التنفيذي
        /// لتسهيل تخصيص الهوية البصرية دون إعادة بناء البرنامج، مع بقاء المورد المدمج كاحتياطي.
        /// </summary>
        private void TryLoadExternalBackgroundImage()
        {
            if (IsInDesignMode || panel1 == null) return;

            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string[] candidates =
                {
                    Path.Combine(baseDir, "Assets", "MainForm.jpg"),
                    Path.Combine(baseDir, "Assets", "MainForm.png"),
                    Path.Combine(baseDir, "PHOTO", "MainForm.jpg"),
                    Path.Combine(baseDir, "PHOTO", "MianForm.jpg")
                };

                string foundPath = candidates.FirstOrDefault(File.Exists);
                if (string.IsNullOrEmpty(foundPath)) return;

                byte[] bytes = File.ReadAllBytes(foundPath);
                using (var ms = new MemoryStream(bytes))
                using (var loaded = Image.FromStream(ms))
                {
                    var clone = new Bitmap(loaded);
                    var previous = _externalBackgroundImage;
                    _externalBackgroundImage = clone;
                    panel1.BackgroundImage = clone;
                    panel1.BackgroundImageLayout = ImageLayout.Stretch;
                    previous?.Dispose();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"External MainForm background skipped: {ex.Message}");
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            try
            {
                if (_externalBackgroundImage != null)
                {
                    if (panel1 != null && ReferenceEquals(panel1.BackgroundImage, _externalBackgroundImage))
                        panel1.BackgroundImage = null;
                    _externalBackgroundImage.Dispose();
                    _externalBackgroundImage = null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"MainForm background dispose skipped: {ex.Message}");
            }
            base.OnFormClosed(e);
        }

        private static void EnableDoubleBuffering(Control control)
        {
            if (control == null) return;
            try
            {
                typeof(Control)
                    .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                    ?.SetValue(control, true, null);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DoubleBuffered skip: {ex.Message}");
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            if (IsInDesignMode || this.IsDisposed) return;

            try
            {
                var appIcon = AlRowad_ERP.UI.Infrastructure.SystemIconProvider.GetAppIcon();
                if (appIcon != null)
                    this.Icon = appIcon;
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "MainForm.OnShown.Icon");
            }
        }
        private static CultureInfo ResolveArabicCulture()
        {
            try { return new CultureInfo("ar-YE"); }
            catch
            {
                try { return new CultureInfo("ar-SA"); }
                catch { return CultureInfo.CurrentCulture; }
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (IsInDesignMode) return;

            try
            {
                if (this.WindowState != FormWindowState.Maximized)
                    this.WindowState = FormWindowState.Maximized;

                if (Uesr_Name != null)
                {
                    Uesr_Name.ReadOnly = true;
                    Uesr_Name.TabStop = false;
                }

                ApplyEnvironmentIndicator();

                if (!BindCurrentUserData())
                    return;

                تحديث_التاريخ_الحالي();

                if (time_day != null)
                    time_day.Start();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "MainForm_Load");
                MessageBox.Show("حدث خطأ أثناء تهيئة الشاشة الرئيسية: " + ex.Message,
                                "نظام الرواد ERP", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyEnvironmentIndicator()
        {
            try
            {
                this.Text = "نظام الرواد ERP - الشاشة الرئيسية";
                string currentEnv = DatabaseHelper.GetCurrentEnvironmentName();

                if (string.Equals(currentEnv, "DEV", StringComparison.OrdinalIgnoreCase))
                {
                    this.Text += "  [*** بيئة التطوير التجريبية - DEV ***]";
                    if (data_day != null)
                    {
                        data_day.BackColor = Color.FromArgb(255, 243, 205);
                        data_day.ForeColor = Color.DarkRed;
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "MainForm.ApplyEnvironmentIndicator");
            }
        }

        #region إدارة شجرة الشاشات والمحرك الديناميكي المحصّن

        private static bool IsGroupNode(TreeNode node)
        {
            if (node == null) return true;
            if (node.Nodes.Count > 0) return true;
            if (!string.IsNullOrWhiteSpace(node.Name) &&
                node.Name.StartsWith("sec_", StringComparison.OrdinalIgnoreCase))
                return true;

            return string.IsNullOrWhiteSpace(node.Tag?.ToString());
        }

        private void tree_الشاشات_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node == null || IsGroupNode(e.Node))
                return;

            string formName = e.Node.Tag.ToString().Trim();
            this.BeginInvoke(new Action(() => فتح_الشاشة_ديناميقيا(formName)));
        }

        private void treeView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            e.SuppressKeyPress = true;

            if (!(sender is TreeView tree) || tree.SelectedNode == null)
                return;

            TreeNode selectedNode = tree.SelectedNode;

            if (IsGroupNode(selectedNode))
            {
                if (selectedNode.Nodes.Count > 0)
                {
                    if (selectedNode.IsExpanded)
                        selectedNode.Collapse();
                    else
                        selectedNode.Expand();
                }
                return;
            }

            string formName = selectedNode.Tag.ToString().Trim();
            فتح_الشاشة_ديناميقيا(formName);
        }

        private static Type ResolveFormType(string formName)
        {
            if (string.IsNullOrWhiteSpace(formName)) return null;

            if (_formTypeCache.TryGetValue(formName, out Type cachedType))
                return cachedType;

            Type foundType = Assembly.GetExecutingAssembly()
                .GetTypes()
                .FirstOrDefault(t =>
                    typeof(Form).IsAssignableFrom(t) &&
                    !t.IsAbstract &&
                    (string.Equals(t.Name, formName, StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(t.FullName, formName, StringComparison.OrdinalIgnoreCase)));

            if (foundType != null)
                _formTypeCache[formName] = foundType;

            return foundType;
        }

        private void فتح_الشاشة_ديناميقيا(string formName)
        {
            if (_isOpeningForm || string.IsNullOrWhiteSpace(formName))
                return;

            if (SystemConstants.CurrentUser == null)
            {
                MessageBox.Show("انتهت جلسة المستخدم أو لم يتم تسجيل الدخول. يرجى إعادة الدخول للنظام.",
                                "حماية الجلسة", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            try
            {
                _isOpeningForm = true;
                this.UseWaitCursor = true;

                Type formType = ResolveFormType(formName);
                if (formType == null)
                {
                    MessageBox.Show($"الشاشة المطلوبة ({formName}) غير معرّفة داخل النظام.",
                                    "تنبيه النظام", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!UserSession.HasPermission(formType.Name, PermissionAction.View))
                {
                    MessageBox.Show(
                        $"عذراً، لا تملك صلاحية فتح شاشة ({formType.Name}).\nيرجى التواصل مع مدير النظام لمنحك الصلاحية.",
                        "صلاحية غير متاحة",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Stop);
                    return;
                }

                Form frm = (Form)Activator.CreateInstance(formType);
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.ShowInTaskbar = true;

                FormMonitor.راقب_الشاشة(frm);

                frm.Show();
                frm.BringToFront();
                frm.Activate();
            }
            catch (Exception ex)
            {
                Exception realEx = (ex is TargetInvocationException tie && tie.InnerException != null)
                    ? tie.InnerException
                    : ex;

                GlobalExceptionHandler.LogError(realEx, $"MainForm.OpenForm({formName})");
                MessageBox.Show($"تعذّر فتح الشاشة ({formName}).\nالتفاصيل: {realEx.Message}",
                                "خطأ نظام - نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.UseWaitCursor = false;
                _isOpeningForm = false;
            }
        }

        #endregion

        #region إدارة حالة المستخدم والوقت والإغلاق الآمن

        private bool BindCurrentUserData()
        {
            if (SystemConstants.CurrentUser != null)
            {
                string displayName = !string.IsNullOrWhiteSpace(SystemConstants.CurrentUser.FullName)
                    ? SystemConstants.CurrentUser.FullName.Trim()
                    : SystemConstants.CurrentUser.Username;

                if (Uesr_Name != null)
                    Uesr_Name.Text = displayName;

                return true;
            }

            if (Uesr_Name != null)
                Uesr_Name.Text = "مستخدم غير مصرح";

            MessageBox.Show("تم اكتشاف وصول غير مصرح به. سيتم إغلاق النظام.",
                            "خرق أمني", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            Application.Exit();
            return false;
        }

        private void تحديث_التاريخ_الحالي()
        {
            if (this.IsDisposed || data_day == null || data_day.IsDisposed)
                return;

            try
            {
                string dateTimeText = DateTime.Now.ToString("dddd، dd MMMM yyyy\nhh:mm:ss tt", _arabicCulture);
                if (data_day.Text != dateTimeText)
                    data_day.Text = dateTimeText;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"خطأ في تحديث الوقت: {ex.Message}");
            }
        }

        private void time_day_Tick(object sender, EventArgs e)
        {
            تحديث_التاريخ_الحالي();
        }

        private void butend_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!IsInDesignMode && !_isSwitchingUser && e.CloseReason == CloseReason.UserClosing)
            {
                var activeEditingForms = Application.OpenForms
                    .OfType<BaseEntryForm>()
                    .Where(f => !f.IsDisposed && (f.CurrentMode == FormMode.New || f.CurrentMode == FormMode.Edit))
                    .ToList();

                if (activeEditingForms.Count > 0)
                {
                    DialogResult warn = MessageBox.Show(
                        $"تنبيه: توجد ({activeEditingForms.Count}) شاشة إدخال/تعديل مفتوحة ولم تُحفظ بعد.\nهل تريد إغلاق الشاشة الرئيسية فقط والإبقاء عليها مفتوحة؟",
                        "تأكيد الإغلاق",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning,
                        MessageBoxDefaultButton.Button2);

                    if (warn != DialogResult.Yes)
                    {
                        e.Cancel = true;
                        return;
                    }
                }
            }

            if (time_day != null)
                time_day.Stop();

            base.OnFormClosing(e);
        }

        private void BtnSwitchUser_Click(object sender, EventArgs e)
        {
            if (_isSwitchingUser) return;

            try
            {
                _isSwitchingUser = true;
                if (BtnSwitchUser != null) BtnSwitchUser.Enabled = false;

                using (var loginForm = new LongUesr())
                {
                    if (loginForm.ShowDialog(this) == DialogResult.OK)
                    {
                        if (time_day != null) time_day.Stop();

                        MainForm newMain = new MainForm();
                        FormMonitor.راقب_الشاشة(newMain);
                        newMain.Show();

                        this.Close();
                        return;
                    }
                }

                _isSwitchingUser = false;
                if (BtnSwitchUser != null && !BtnSwitchUser.IsDisposed)
                    BtnSwitchUser.Enabled = true;
            }
            catch (Exception ex)
            {
                _isSwitchingUser = false;
                if (BtnSwitchUser != null && !BtnSwitchUser.IsDisposed)
                    BtnSwitchUser.Enabled = true;

                GlobalExceptionHandler.LogError(ex, "MainForm.BtnSwitchUser_Click");
                MessageBox.Show("حدث خطأ أثناء تبديل المستخدم: " + ex.Message,
                                "نظام الرواد ERP", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
    }
}