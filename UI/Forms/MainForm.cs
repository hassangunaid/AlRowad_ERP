using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data;
using AlRowad_ERP.UI.Base;
using AlRowad_ERP.UI.Infrastructure;
using AlRowad_ERP.UI.Settings;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.Forms
{
    public partial class MainForm : BaseForm
    {
        private static readonly Dictionary<string, Type> _formTypeCache =
            new Dictionary<string, Type>(StringComparer.OrdinalIgnoreCase);

        private static readonly CultureInfo _arabicCulture = ResolveArabicCulture();

        private readonly SystemWorkspaceRepository _workspaceRepo = new SystemWorkspaceRepository();
        private readonly List<TreeNode> _originalTreeNodes = new List<TreeNode>();
        private readonly List<Image> _disposableIcons = new List<Image>();
        private ImageList _treeImageList;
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
            InitializeOnyxIcons();
            CaptureOriginalTreeNodes();
            WireWorkspaceEvents();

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

        private async void MainForm_Load(object sender, EventArgs e)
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

                await LoadFavoritesAsync();
                await RefreshAlertsBadgeAsync();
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

        #region واجهة الأونكس: المفضلة، التنبيهات، التأمين، وحول النظام

        private void InitializeOnyxIcons()
        {
            if (IsInDesignMode) return;

            AssignButtonIcon(btnAboutSystem, OnyxIconFactory.CreateAboutIcon(24));
            AssignButtonIcon(butend, OnyxIconFactory.CreateExitIcon(24));
            AssignButtonIcon(BtnSwitchUser, OnyxIconFactory.CreateSwitchUserIcon(24));
            AssignButtonIcon(btnLockSystem, OnyxIconFactory.CreateLockIcon(24));
            AssignButtonIcon(btnRefreshWorkspace, OnyxIconFactory.CreateRefreshIcon(24));
            AssignButtonIcon(btnFavorites, OnyxIconFactory.CreateFavoritesStarIcon(24));
            AssignButtonIcon(btnAlertsShortcut, OnyxIconFactory.CreateAlertsIcon(24));

            _treeImageList = new ImageList
            {
                ColorDepth = ColorDepth.Depth32Bit,
                ImageSize = new Size(18, 18)
            };
            _treeImageList.Images.Add("module", OnyxIconFactory.CreateTreeBookIcon(isSubGroup: false, size: 18));
            _treeImageList.Images.Add("group", OnyxIconFactory.CreateTreeBookIcon(isSubGroup: true, size: 18));
            _treeImageList.Images.Add("screen", OnyxIconFactory.CreateTreeScreenIcon(size: 18));

            if (treeView != null)
            {
                treeView.ImageList = _treeImageList;
                treeView.ItemHeight = 24;
                ApplyTreeNodeIcons(treeView.Nodes, 0);
            }
        }

        private void AssignButtonIcon(Button btn, Image icon)
        {
            if (btn == null || icon == null) return;
            _disposableIcons.Add(icon);
            btn.Text = string.Empty;
            btn.Image = icon;
            btn.ImageAlign = ContentAlignment.MiddleCenter;
        }

        private static void ApplyTreeNodeIcons(TreeNodeCollection nodes, int depth)
        {
            if (nodes == null) return;
            foreach (TreeNode node in nodes)
            {
                bool isGroup = IsGroupNode(node);
                string key = isGroup ? (depth == 0 ? "module" : "group") : "screen";
                node.ImageKey = key;
                node.SelectedImageKey = key;
                if (node.Nodes.Count > 0)
                    ApplyTreeNodeIcons(node.Nodes, depth + 1);
            }
        }

        private void WireWorkspaceEvents()
        {
            if (btnAboutSystem != null) btnAboutSystem.Click += async (s, e) => await ShowAboutSystemAsync();
            if (btnLockSystem != null) btnLockSystem.Click += (s, e) => LockSystemWorkspace();
            if (btnFavorites != null) btnFavorites.Click += async (s, e) => await OpenFavoritesManagerAsync();
            if (btnManageFavorites != null) btnManageFavorites.Click += async (s, e) => await OpenFavoritesManagerAsync();
            if (btnAlertsShortcut != null) btnAlertsShortcut.Click += async (s, e) => await OpenSystemAlertsAsync();
            if (btnRefreshWorkspace != null) btnRefreshWorkspace.Click += async (s, e) =>
            {
                await LoadFavoritesAsync();
                await RefreshAlertsBadgeAsync();
            };
            if (lnkAlerts != null) lnkAlerts.LinkClicked += async (s, e) => await OpenSystemAlertsAsync();
            if (btnExpandAll != null) btnExpandAll.Click += (s, e) => treeView?.ExpandAll();
            if (btnCollapseAll != null) btnCollapseAll.Click += (s, e) => treeView?.CollapseAll();
            if (txtTreeSearch != null) txtTreeSearch.TextChanged += (s, e) => FilterTreeByText(txtTreeSearch.Text);
            if (flpFavorites != null) flpFavorites.SizeChanged += (s, e) => CenterFavoritesLayout();
        }

        private void CaptureOriginalTreeNodes()
        {
            _originalTreeNodes.Clear();
            if (treeView == null) return;
            foreach (TreeNode node in treeView.Nodes)
                _originalTreeNodes.Add((TreeNode)node.Clone());
        }

        private void FilterTreeByText(string query)
        {
            if (treeView == null) return;
            string q = (query ?? string.Empty).Trim();
            treeView.BeginUpdate();
            try
            {
                treeView.Nodes.Clear();
                if (string.IsNullOrEmpty(q))
                {
                    foreach (var n in _originalTreeNodes)
                        treeView.Nodes.Add((TreeNode)n.Clone());
                    ApplyTreeNodeIcons(treeView.Nodes, 0);
                    return;
                }

                foreach (var root in _originalTreeNodes)
                {
                    var cloned = CloneMatchingNode(root, q);
                    if (cloned != null)
                        treeView.Nodes.Add(cloned);
                }
                ApplyTreeNodeIcons(treeView.Nodes, 0);
                treeView.ExpandAll();
            }
            finally
            {
                treeView.EndUpdate();
            }
        }

        private static TreeNode CloneMatchingNode(TreeNode source, string query)
        {
            bool selfMatches = source.Text.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
            var matchingChildren = new List<TreeNode>();
            foreach (TreeNode child in source.Nodes)
            {
                var matchedChild = CloneMatchingNode(child, query);
                if (matchedChild != null)
                    matchingChildren.Add(matchedChild);
            }

            if (!selfMatches && matchingChildren.Count == 0)
                return null;

            var copy = new TreeNode(source.Text)
            {
                Name = source.Name,
                Tag = source.Tag
            };
            if (matchingChildren.Count > 0)
                copy.Nodes.AddRange(matchingChildren.ToArray());
            else if (selfMatches)
            {
                foreach (TreeNode child in source.Nodes)
                    copy.Nodes.Add((TreeNode)child.Clone());
            }
            return copy;
        }

        private async Task LoadFavoritesAsync()
        {
            if (flpFavorites == null) return;
            try
            {
                var favs = await _workspaceRepo.GetUserFavoritesAsync(UserSession.UserId);
                flpFavorites.SuspendLayout();
                flpFavorites.Controls.Clear();

                int itemWidth = Math.Max(180, flpFavorites.ClientSize.Width - 24);
                bool hasVisibleFav = false;

                foreach (var fav in favs)
                {
                    if (!UserSession.IsSuperAdmin && !UserSession.HasPermission(fav.PermissionCode, PermissionAction.View))
                        continue;

                    hasVisibleFav = true;
                    var lnk = new LinkLabel
                    {
                        Text = fav.DisplayName,
                        Tag = fav.PermissionCode,
                        AutoSize = false,
                        Size = new Size(itemWidth, 28),
                        BackColor = Color.Transparent,
                        LinkColor = Color.FromArgb(15, 23, 42),
                        ActiveLinkColor = Color.FromArgb(29, 78, 216),
                        VisitedLinkColor = Color.FromArgb(15, 23, 42),
                        LinkBehavior = LinkBehavior.AlwaysUnderline,
                        Font = new Font("Tahoma", 9.5F, FontStyle.Bold),
                        TextAlign = ContentAlignment.MiddleCenter,
                        Cursor = Cursors.Hand,
                        Margin = new Padding(0, 2, 0, 2)
                    };
                    if (mainToolTip != null)
                        mainToolTip.SetToolTip(lnk, $"فتح {fav.DisplayName}");
                    lnk.LinkClicked += (s, e) =>
                    {
                        if (s is LinkLabel l && l.Tag is string code)
                            فتح_الشاشة_ديناميقيا(code);
                    };
                    flpFavorites.Controls.Add(lnk);
                }

                if (!hasVisibleFav)
                {
                    var emptyLbl = new Label
                    {
                        Text = "لا توجد شاشات مفضلة.\nاضغط «تخصيص» لإضافة شاشاتك.",
                        Size = new Size(itemWidth, 56),
                        BackColor = Color.Transparent,
                        ForeColor = Color.FromArgb(71, 85, 105),
                        TextAlign = ContentAlignment.MiddleCenter,
                        Margin = new Padding(0)
                    };
                    flpFavorites.Controls.Add(emptyLbl);
                }

                CenterFavoritesLayout();
                flpFavorites.ResumeLayout();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "MainForm.LoadFavoritesAsync");
            }
        }

        private void CenterFavoritesLayout()
        {
            if (flpFavorites == null || flpFavorites.Controls.Count == 0) return;

            int itemWidth = Math.Max(180, flpFavorites.ClientSize.Width - 24);
            int totalHeight = 0;
            foreach (Control c in flpFavorites.Controls)
            {
                c.Width = itemWidth;
                totalHeight += c.Height + c.Margin.Top + c.Margin.Bottom;
            }

            int topPad = Math.Max(12, (flpFavorites.ClientSize.Height - totalHeight) / 2);
            flpFavorites.Padding = new Padding(10, topPad, 10, 12);
        }

        private async Task RefreshAlertsBadgeAsync()
        {
            if (lnkAlerts == null || pnlAlertsFooter == null) return;
            try
            {
                var alerts = await _workspaceRepo.GetSystemAlertsAsync();
                if (alerts.Count > 0)
                {
                    lnkAlerts.Text = $"عرض التنبيهات ({alerts.Count})..<<";
                    lnkAlerts.LinkColor = Color.FromArgb(153, 27, 27);
                    pnlAlertsFooter.BackColor = Color.FromArgb(254, 226, 226);
                }
                else
                {
                    lnkAlerts.Text = "التنبيهات: لا توجد تنبيهات..<<";
                    lnkAlerts.LinkColor = Color.FromArgb(21, 128, 61);
                    pnlAlertsFooter.BackColor = Color.FromArgb(236, 253, 245);
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "MainForm.RefreshAlertsBadgeAsync");
            }
        }

        private async Task OpenFavoritesManagerAsync()
        {
            using (var frm = new Frm_FavoriteScreens())
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                    await LoadFavoritesAsync();
            }
        }

        private async Task OpenSystemAlertsAsync()
        {
            using (var frm = new Frm_SystemAlerts())
            {
                if (frm.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(frm.SelectedScreenCode))
                {
                    فتح_الشاشة_ديناميقيا(frm.SelectedScreenCode);
                }
            }
            await RefreshAlertsBadgeAsync();
        }

        private async Task ShowAboutSystemAsync()
        {
            try
            {
                var info = await _workspaceRepo.GetSystemInfoAsync();
                string msg =
                    $"{info.SystemNameAr}\n" +
                    $"{info.SystemNameEn}\n\n" +
                    $"رقم الإصدار: {info.VersionNumber}\n" +
                    $"تاريخ الإصدار: {info.ReleaseDate:yyyy/MM/dd}\n" +
                    $"الشركة المطوّرة: {info.VendorName}\n" +
                    (string.IsNullOrWhiteSpace(info.LicenseInfo) ? string.Empty : $"الترخيص: {info.LicenseInfo}\n") +
                    (string.IsNullOrWhiteSpace(info.SupportPhone) ? string.Empty : $"الدعم الفني: {info.SupportPhone}\n") +
                    (string.IsNullOrWhiteSpace(info.SupportEmail) ? string.Empty : $"البريد: {info.SupportEmail}\n") +
                    (string.IsNullOrWhiteSpace(info.ReleaseNotes) ? string.Empty : $"\nملاحظات الإصدار:\n{info.ReleaseNotes}");

                MessageBox.Show(msg, "حول النظام", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "MainForm.ShowAboutSystemAsync");
                MessageBox.Show("تعذر تحميل معلومات النظام: " + ex.Message, "حول النظام", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LockSystemWorkspace()
        {
            string username = SystemConstants.CurrentUser?.Username ?? UserSession.Username;
            int userId = UserSession.UserId;
            if (userId <= 0) return;

            using (var lockDlg = new Form())
            {
                lockDlg.Text = "تأمين النظام";
                lockDlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                lockDlg.MaximizeBox = false;
                lockDlg.MinimizeBox = false;
                lockDlg.ControlBox = false;
                lockDlg.StartPosition = FormStartPosition.CenterParent;
                lockDlg.ClientSize = new Size(380, 170);
                lockDlg.RightToLeft = RightToLeft.Yes;
                lockDlg.RightToLeftLayout = true;

                var lblInfo = new Label
                {
                    Text = $"الجلسة مؤمّنة للمستخدم: {username}\nأدخل كلمة المرور للمتابعة:",
                    Location = new Point(16, 14),
                    Size = new Size(348, 42),
                    TextAlign = ContentAlignment.MiddleLeft
                };
                var txtPwd = new TextBox
                {
                    Location = new Point(16, 64),
                    Size = new Size(348, 28),
                    UseSystemPasswordChar = true
                };
                var btnUnlock = new Button
                {
                    Text = "فتح القفل",
                    Location = new Point(16, 110),
                    Size = new Size(165, 34),
                    BackColor = Color.FromArgb(21, 128, 61),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                var btnExitApp = new Button
                {
                    Text = "خروج من النظام",
                    Location = new Point(199, 110),
                    Size = new Size(165, 34),
                    BackColor = Color.FromArgb(185, 28, 28),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };

                btnUnlock.Click += async (s, e) =>
                {
                    btnUnlock.Enabled = false;
                    try
                    {
                        bool ok = await _workspaceRepo.VerifyUserPasswordAsync(userId, txtPwd.Text);
                        if (ok)
                        {
                            lockDlg.DialogResult = DialogResult.OK;
                            lockDlg.Close();
                        }
                        else
                        {
                            MessageBox.Show("كلمة المرور غير صحيحة.", "تأمين النظام", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtPwd.SelectAll();
                            txtPwd.Focus();
                        }
                    }
                    finally
                    {
                        if (!lockDlg.IsDisposed) btnUnlock.Enabled = true;
                    }
                };

                btnExitApp.Click += (s, e) =>
                {
                    lockDlg.DialogResult = DialogResult.Abort;
                    lockDlg.Close();
                };

                lockDlg.AcceptButton = btnUnlock;
                lockDlg.Controls.AddRange(new Control[] { lblInfo, txtPwd, btnUnlock, btnExitApp });

                var res = lockDlg.ShowDialog(this);
                if (res == DialogResult.Abort)
                    Application.Exit();
            }
        }

        #endregion
    }
}