using System;
using System.Windows.Forms;

namespace AlRowad_ERP.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("تهيئة الوحدات");
            System.Windows.Forms.TreeNode treeNode2 = new System.Windows.Forms.TreeNode("تهيئة العملات");
            System.Windows.Forms.TreeNode treeNode3 = new System.Windows.Forms.TreeNode("إدارة الشاشات");
            System.Windows.Forms.TreeNode treeNode4 = new System.Windows.Forms.TreeNode("بيانات المؤسسة");
            System.Windows.Forms.TreeNode treeNode5 = new System.Windows.Forms.TreeNode("النسخ الاحتياطي");
            System.Windows.Forms.TreeNode treeNode6 = new System.Windows.Forms.TreeNode("بيانات المستخدمين");
            System.Windows.Forms.TreeNode treeNode7 = new System.Windows.Forms.TreeNode("متغيرات الإدارات والأرقام");
            System.Windows.Forms.TreeNode treeNode8 = new System.Windows.Forms.TreeNode("إدارة الصلاحيات");
            System.Windows.Forms.TreeNode treeNode43 = new System.Windows.Forms.TreeNode("تحديد الشاشات المفضلة");
            System.Windows.Forms.TreeNode treeNode44 = new System.Windows.Forms.TreeNode("التنبيهات الرقابية والمحاسبية");
            System.Windows.Forms.TreeNode treeNode9 = new System.Windows.Forms.TreeNode("إدارة النظام", new System.Windows.Forms.TreeNode[] {
            treeNode1,
            treeNode2,
            treeNode3,
            treeNode4,
            treeNode5,
            treeNode6,
            treeNode7,
            treeNode8,
            treeNode43,
            treeNode44});
            System.Windows.Forms.TreeNode treeNode10 = new System.Windows.Forms.TreeNode("الأرصدة الافتتاحية");
            System.Windows.Forms.TreeNode treeNode11 = new System.Windows.Forms.TreeNode("دليل الحسابات");
            System.Windows.Forms.TreeNode treeNode12 = new System.Windows.Forms.TreeNode("بيانات العملاء");
            System.Windows.Forms.TreeNode treeNode13 = new System.Windows.Forms.TreeNode("مدخلات إدارة الحسابات", new System.Windows.Forms.TreeNode[] {
            treeNode10,
            treeNode11,
            treeNode12});
            System.Windows.Forms.TreeNode treeNode14 = new System.Windows.Forms.TreeNode("سند صرف");
            System.Windows.Forms.TreeNode treeNode15 = new System.Windows.Forms.TreeNode("سند قبض");
            System.Windows.Forms.TreeNode treeNode16 = new System.Windows.Forms.TreeNode("عمليات إدارة الحسابات", new System.Windows.Forms.TreeNode[] {
            treeNode14,
            treeNode15});
            System.Windows.Forms.TreeNode treeNode17 = new System.Windows.Forms.TreeNode("تقرير كشف حساب");
            System.Windows.Forms.TreeNode treeNode18 = new System.Windows.Forms.TreeNode("شاشة التدخل السريع");
            System.Windows.Forms.TreeNode treeNode19 = new System.Windows.Forms.TreeNode("كشف حساب");
            System.Windows.Forms.TreeNode treeNode20 = new System.Windows.Forms.TreeNode("تقارير إدارة الحسابات", new System.Windows.Forms.TreeNode[] {
            treeNode17,
            treeNode18,
            treeNode19});
            System.Windows.Forms.TreeNode treeNode21 = new System.Windows.Forms.TreeNode("إدارة الحسابات", new System.Windows.Forms.TreeNode[] {
            treeNode13,
            treeNode16,
            treeNode20});
            System.Windows.Forms.TreeNode treeNode22 = new System.Windows.Forms.TreeNode("بيانات العملاء");
            System.Windows.Forms.TreeNode treeNode23 = new System.Windows.Forms.TreeNode("إدارة المبيعات", new System.Windows.Forms.TreeNode[] {
            treeNode22});
            System.Windows.Forms.TreeNode treeNode24 = new System.Windows.Forms.TreeNode("بيانات الموردين");
            System.Windows.Forms.TreeNode treeNode25 = new System.Windows.Forms.TreeNode("إدارة المشتريات", new System.Windows.Forms.TreeNode[] {
            treeNode24});
            System.Windows.Forms.TreeNode treeNode26 = new System.Windows.Forms.TreeNode("بيانات الأصناف");
            System.Windows.Forms.TreeNode treeNode27 = new System.Windows.Forms.TreeNode("إدارة المخازن", new System.Windows.Forms.TreeNode[] {
            treeNode26});
            System.Windows.Forms.TreeNode treeNode28 = new System.Windows.Forms.TreeNode("إدارة نظام الوكلاء");
            System.Windows.Forms.TreeNode treeNode29 = new System.Windows.Forms.TreeNode("بيانات السائقين");
            System.Windows.Forms.TreeNode treeNode30 = new System.Windows.Forms.TreeNode("فاتورة الحراج الفوري");
            System.Windows.Forms.TreeNode treeNode31 = new System.Windows.Forms.TreeNode("تجميع الحراجات");
            System.Windows.Forms.TreeNode treeNode41 = new System.Windows.Forms.TreeNode("تسوية المزارعين (الحراجات)");
            System.Windows.Forms.TreeNode treeNode32 = new System.Windows.Forms.TreeNode("إدارة الوكيل وسيط", new System.Windows.Forms.TreeNode[] {
            treeNode30,
            treeNode31,
            treeNode41});
            System.Windows.Forms.TreeNode treeNode33 = new System.Windows.Forms.TreeNode("بيانات الحمولة");
            System.Windows.Forms.TreeNode treeNode34 = new System.Windows.Forms.TreeNode("تقييم الحمولات");
            System.Windows.Forms.TreeNode treeNode42 = new System.Windows.Forms.TreeNode("مساعد التقييم الفعلي");
            System.Windows.Forms.TreeNode treeNode35 = new System.Windows.Forms.TreeNode("فاتورة شراء");
            System.Windows.Forms.TreeNode treeNode36 = new System.Windows.Forms.TreeNode("تقارير الحمولات");
            System.Windows.Forms.TreeNode treeNode37 = new System.Windows.Forms.TreeNode("إدارة الوكيل مسوق", new System.Windows.Forms.TreeNode[] {
            treeNode33,
            treeNode34,
            treeNode42,
            treeNode35,
            treeNode36});
            System.Windows.Forms.TreeNode treeNode38 = new System.Windows.Forms.TreeNode("نـظـام إدارة الـوكـلاء", new System.Windows.Forms.TreeNode[] {
            treeNode28,
            treeNode29,
            treeNode32,
            treeNode37});
            System.Windows.Forms.TreeNode treeNode39 = new System.Windows.Forms.TreeNode("ادارة ومراجعة الحمولات");
            System.Windows.Forms.TreeNode treeNode40 = new System.Windows.Forms.TreeNode("وحدة المراجعة والمعلومات", new System.Windows.Forms.TreeNode[] {
            treeNode39});
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.treeView = new System.Windows.Forms.TreeView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlRightSidebar = new System.Windows.Forms.Panel();
            this.pnlSidebarActions = new System.Windows.Forms.Panel();
            this.btnAlertsShortcut = new System.Windows.Forms.Button();
            this.btnAboutSystem = new System.Windows.Forms.Button();
            this.btnLockSystem = new System.Windows.Forms.Button();
            this.btnFavorites = new System.Windows.Forms.Button();
            this.btnRefreshWorkspace = new System.Windows.Forms.Button();
            this.BtnSwitchUser = new System.Windows.Forms.Button();
            this.butend = new System.Windows.Forms.Button();
            this.mainToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.pnlUserHeader = new System.Windows.Forms.Panel();
            this.Uesr_Name = new System.Windows.Forms.TextBox();
            this.data_day = new System.Windows.Forms.Label();
            this.pnlTreeSearch = new System.Windows.Forms.Panel();
            this.txtTreeSearch = new System.Windows.Forms.TextBox();
            this.btnExpandAll = new System.Windows.Forms.Button();
            this.btnCollapseAll = new System.Windows.Forms.Button();
            this.pnlAlertsFooter = new System.Windows.Forms.Panel();
            this.lnkAlerts = new System.Windows.Forms.LinkLabel();
            this.pnlFavoritesDock = new AlRowad_ERP.UI.Controls.TransparentPanel();
            this.pnlFavHeader = new System.Windows.Forms.Panel();
            this.lblFavTitle = new System.Windows.Forms.Label();
            this.btnManageFavorites = new System.Windows.Forms.Button();
            this.flpFavorites = new System.Windows.Forms.FlowLayoutPanel();
            this.time_day = new System.Windows.Forms.Timer(this.components);
            this.pnlRightSidebar.SuspendLayout();
            this.pnlSidebarActions.SuspendLayout();
            this.pnlUserHeader.SuspendLayout();
            this.pnlTreeSearch.SuspendLayout();
            this.pnlAlertsFooter.SuspendLayout();
            this.pnlFavoritesDock.SuspendLayout();
            this.pnlFavHeader.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // treeView
            // 
            this.treeView.BackColor = System.Drawing.SystemColors.Window;
            this.treeView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.treeView.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.treeView.LineColor = System.Drawing.Color.Brown;
            this.treeView.Location = new System.Drawing.Point(20, 57);
            this.treeView.Margin = new System.Windows.Forms.Padding(4);
            this.treeView.Name = "treeView";
            treeNode1.Name = "Unitsform";
            treeNode1.Tag = "UnitsForm";
            treeNode1.Text = "تهيئة الوحدات";
            treeNode2.Name = "Currencies";
            treeNode2.Tag = "Currencies";
            treeNode2.Text = "تهيئة العملات";
            treeNode3.Name = "Frm_ThemeManager";
            treeNode3.Tag = "Frm_ThemeManager";
            treeNode3.Text = "إدارة الشاشات";
            treeNode4.Name = "Frm_CompanyInfo";
            treeNode4.Tag = "Frm_CompanyInfo";
            treeNode4.Text = "بيانات المؤسسة";
            treeNode5.Name = "FrmBackupSettings";
            treeNode5.Tag = "FrmBackupSettings";
            treeNode5.Text = "النسخ الاحتياطي";
            treeNode6.Name = "Frm_Users";
            treeNode6.Tag = "Frm_Users";
            treeNode6.Text = "بيانات المستخدمين";
            treeNode7.Name = "Frm_ModuleSettings";
            treeNode7.Tag = "Frm_ModuleSettings";
            treeNode7.Text = "متغيرات الإدارات والأرقام";
            treeNode8.Name = "Frm_Permissions";
            treeNode8.Tag = "Frm_Permissions";
            treeNode8.Text = "إدارة الصلاحيات";
            treeNode43.Name = "Frm_FavoriteScreens";
            treeNode43.Tag = "Frm_FavoriteScreens";
            treeNode43.Text = "تحديد الشاشات المفضلة";
            treeNode44.Name = "Frm_SystemAlerts";
            treeNode44.Tag = "Frm_SystemAlerts";
            treeNode44.Text = "التنبيهات الرقابية والمحاسبية";
            treeNode9.Name = "sec_SysAdmin";
            treeNode9.Text = "إدارة النظام";
            treeNode10.Name = "Frm_OpeningBalances";
            treeNode10.Tag = "Frm_OpeningBalances";
            treeNode10.Text = "الأرصدة الافتتاحية";
            treeNode11.Name = "AccountsForm";
            treeNode11.Tag = "AccountsForm";
            treeNode11.Text = "دليل الحسابات";
            treeNode12.Name = "Customers";
            treeNode12.Tag = "Customers";
            treeNode12.Text = "بيانات العملاء";
            treeNode13.Name = "sec_AccInputs";
            treeNode13.Text = "مدخلات إدارة الحسابات";
            treeNode14.Name = "PaymentVoucher";
            treeNode14.Tag = "PaymentVoucher";
            treeNode14.Text = "سند صرف";
            treeNode15.Name = "ReceiptVoucher";
            treeNode15.Tag = "ReceiptVoucher";
            treeNode15.Text = "سند قبض";
            treeNode16.Name = "sec_AccOperations";
            treeNode16.Text = "عمليات إدارة الحسابات";
            treeNode17.Name = "Frm_AccountStatement";
            treeNode17.Tag = "Frm_AccountStatement";
            treeNode17.Text = "تقرير كشف حساب";
            treeNode18.Name = "Frm_QuickAccountReview";
            treeNode18.Tag = "Frm_QuickAccountReview";
            treeNode18.Text = "شاشة التدخل السريع";
            treeNode19.Name = "Frm_AccountStatementOptionsDialog";
            treeNode19.Tag = "Frm_AccountStatementOptionsDialog";
            treeNode19.Text = "كشف حساب";
            treeNode20.Name = "sec_AccReports";
            treeNode20.Text = "تقارير إدارة الحسابات";
            treeNode21.Name = "sec_AccManagement";
            treeNode21.Text = "إدارة الحسابات";
            treeNode22.Name = "Customers_Sales";
            treeNode22.Tag = "Customers";
            treeNode22.Text = "بيانات العملاء";
            treeNode23.Name = "sec_SalesManagement";
            treeNode23.Text = "إدارة المبيعات";
            treeNode24.Name = "Suppliers";
            treeNode24.Tag = "Suppliers";
            treeNode24.Text = "بيانات الموردين";
            treeNode25.Name = "sec_PurchasesManagement";
            treeNode25.Text = "إدارة المشتريات";
            treeNode26.Name = "Items";
            treeNode26.Tag = "Items";
            treeNode26.Text = "بيانات الأصناف";
            treeNode27.Name = "sec_InventoryManagement";
            treeNode27.Text = "إدارة المخازن";
            treeNode28.Name = "AgencySettingsForm";
            treeNode28.Tag = "AgencySettingsForm";
            treeNode28.Text = "إدارة نظام الوكلاء";
            treeNode29.Name = "DriverForm";
            treeNode29.Tag = "DriverForm";
            treeNode29.Text = "بيانات السائقين";
            treeNode30.Name = "AuctionReceiptForm";
            treeNode30.Tag = "AuctionReceiptForm";
            treeNode30.Text = "فاتورة الحراج الفوري";
            treeNode31.Name = "AuctionSalesDetails";
            treeNode31.Tag = "AuctionSalesDetails";
            treeNode31.Text = "تجميع الحراجات";
            treeNode41.Name = "AuctionFarmerSettlementForm";
            treeNode41.Tag = "AuctionFarmerSettlementForm";
            treeNode41.Text = "تسوية المزارعين (الحراجات)";
            treeNode32.Name = "sec_BrokerAgent";
            treeNode32.Text = "إدارة الوكيل وسيط";
            treeNode33.Name = "ShipmentReceiptForm";
            treeNode33.Tag = "ShipmentReceiptForm";
            treeNode33.Text = "بيانات الحمولة";
            treeNode34.Name = "ShipmentEvaluationForm";
            treeNode34.Tag = "ShipmentEvaluationForm";
            treeNode34.Text = "تقييم الحمولات";
            treeNode42.Name = "ShipmentEvaluationAssistantForm";
            treeNode42.Tag = "ShipmentEvaluationAssistantForm";
            treeNode42.Text = "مساعد التقييم الفعلي";
            treeNode35.Name = "FarmerInvoiceForm";
            treeNode35.Tag = "FarmerInvoiceForm";
            treeNode35.Text = "فاتورة شراء";
            treeNode36.Name = "Frm_MarketerOperationsReport";
            treeNode36.Tag = "Frm_MarketerOperationsReport";
            treeNode36.Text = "تقارير الحمولات";
            treeNode37.Name = "sec_MarketerAgent";
            treeNode37.Text = "إدارة الوكيل مسوق";
            treeNode38.Name = "sec_AgentsManagement";
            treeNode38.Tag = "";
            treeNode38.Text = "نـظـام إدارة الـوكـلاء";
            treeNode39.Name = "Frm_ShipmentHelperEngine";
            treeNode39.Tag = "Frm_ShipmentHelperEngine";
            treeNode39.Text = "ادارة ومراجعة الحمولات";
            treeNode40.Name = "Node0";
            treeNode40.Text = "وحدة المراجعة والمعلومات";
            this.treeView.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode9,
            treeNode21,
            treeNode23,
            treeNode25,
            treeNode27,
            treeNode38,
            treeNode40});
            this.treeView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeView.ItemHeight = 24;
            this.treeView.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.treeView.RightToLeftLayout = true;
            this.treeView.TabIndex = 0;
            this.treeView.NodeMouseDoubleClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.tree_الشاشات_NodeMouseDoubleClick);
            this.treeView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.treeView_KeyDown);
            // 
            // pnlRightSidebar
            // 
            this.pnlRightSidebar.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlRightSidebar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRightSidebar.Controls.Add(this.treeView);
            this.pnlRightSidebar.Controls.Add(this.pnlAlertsFooter);
            this.pnlRightSidebar.Controls.Add(this.pnlTreeSearch);
            this.pnlRightSidebar.Controls.Add(this.pnlUserHeader);
            this.pnlRightSidebar.Controls.Add(this.pnlSidebarActions);
            this.pnlRightSidebar.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlRightSidebar.Location = new System.Drawing.Point(1528, 0);
            this.pnlRightSidebar.Name = "pnlRightSidebar";
            this.pnlRightSidebar.Size = new System.Drawing.Size(370, 1024);
            this.pnlRightSidebar.TabIndex = 3;
            // 
            // pnlSidebarActions
            // 
            this.pnlSidebarActions.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlSidebarActions.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSidebarActions.Controls.Add(this.btnAlertsShortcut);
            this.pnlSidebarActions.Controls.Add(this.btnFavorites);
            this.pnlSidebarActions.Controls.Add(this.btnRefreshWorkspace);
            this.pnlSidebarActions.Controls.Add(this.btnLockSystem);
            this.pnlSidebarActions.Controls.Add(this.BtnSwitchUser);
            this.pnlSidebarActions.Controls.Add(this.butend);
            this.pnlSidebarActions.Controls.Add(this.btnAboutSystem);
            this.pnlSidebarActions.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSidebarActions.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebarActions.Name = "pnlSidebarActions";
            this.pnlSidebarActions.Size = new System.Drawing.Size(368, 44);
            this.pnlSidebarActions.TabIndex = 0;
            // 
            // btnAboutSystem
            // 
            this.btnAboutSystem.BackColor = System.Drawing.Color.White;
            this.btnAboutSystem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAboutSystem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnAboutSystem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAboutSystem.Location = new System.Drawing.Point(4, 4);
            this.btnAboutSystem.Name = "btnAboutSystem";
            this.btnAboutSystem.Size = new System.Drawing.Size(48, 34);
            this.btnAboutSystem.TabIndex = 0;
            this.btnAboutSystem.Tag = "THEME_IGNORE";
            this.mainToolTip.SetToolTip(this.btnAboutSystem, "حول النظام");
            this.btnAboutSystem.UseVisualStyleBackColor = false;
            // 
            // butend
            // 
            this.butend.BackColor = System.Drawing.Color.White;
            this.butend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.butend.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.butend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.butend.Location = new System.Drawing.Point(56, 4);
            this.butend.Name = "butend";
            this.butend.Size = new System.Drawing.Size(48, 34);
            this.butend.TabIndex = 1;
            this.butend.Tag = "THEME_IGNORE";
            this.mainToolTip.SetToolTip(this.butend, "خروج من النظام");
            this.butend.UseVisualStyleBackColor = false;
            this.butend.Click += new System.EventHandler(this.butend_Click);
            // 
            // BtnSwitchUser
            // 
            this.BtnSwitchUser.BackColor = System.Drawing.Color.White;
            this.BtnSwitchUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnSwitchUser.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.BtnSwitchUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSwitchUser.Location = new System.Drawing.Point(108, 4);
            this.BtnSwitchUser.Name = "BtnSwitchUser";
            this.BtnSwitchUser.Size = new System.Drawing.Size(48, 34);
            this.BtnSwitchUser.TabIndex = 2;
            this.BtnSwitchUser.Tag = "THEME_IGNORE";
            this.mainToolTip.SetToolTip(this.BtnSwitchUser, "تبديل المستخدم");
            this.BtnSwitchUser.UseVisualStyleBackColor = false;
            this.BtnSwitchUser.Click += new System.EventHandler(this.BtnSwitchUser_Click);
            // 
            // btnLockSystem
            // 
            this.btnLockSystem.BackColor = System.Drawing.Color.White;
            this.btnLockSystem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLockSystem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnLockSystem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLockSystem.Location = new System.Drawing.Point(160, 4);
            this.btnLockSystem.Name = "btnLockSystem";
            this.btnLockSystem.Size = new System.Drawing.Size(48, 34);
            this.btnLockSystem.TabIndex = 3;
            this.btnLockSystem.Tag = "THEME_IGNORE";
            this.mainToolTip.SetToolTip(this.btnLockSystem, "تأمين النظام (قفل الشاشة)");
            this.btnLockSystem.UseVisualStyleBackColor = false;
            // 
            // btnRefreshWorkspace
            // 
            this.btnRefreshWorkspace.BackColor = System.Drawing.Color.White;
            this.btnRefreshWorkspace.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshWorkspace.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnRefreshWorkspace.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshWorkspace.Location = new System.Drawing.Point(212, 4);
            this.btnRefreshWorkspace.Name = "btnRefreshWorkspace";
            this.btnRefreshWorkspace.Size = new System.Drawing.Size(48, 34);
            this.btnRefreshWorkspace.TabIndex = 4;
            this.btnRefreshWorkspace.Tag = "THEME_IGNORE";
            this.mainToolTip.SetToolTip(this.btnRefreshWorkspace, "تحديث المفضلة والتنبيهات");
            this.btnRefreshWorkspace.UseVisualStyleBackColor = false;
            // 
            // btnFavorites
            // 
            this.btnFavorites.BackColor = System.Drawing.Color.White;
            this.btnFavorites.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFavorites.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnFavorites.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFavorites.Location = new System.Drawing.Point(264, 4);
            this.btnFavorites.Name = "btnFavorites";
            this.btnFavorites.Size = new System.Drawing.Size(48, 34);
            this.btnFavorites.TabIndex = 5;
            this.btnFavorites.Tag = "THEME_IGNORE";
            this.mainToolTip.SetToolTip(this.btnFavorites, "تحديد الشاشات المفضلة");
            this.btnFavorites.UseVisualStyleBackColor = false;
            // 
            // btnAlertsShortcut
            // 
            this.btnAlertsShortcut.BackColor = System.Drawing.Color.White;
            this.btnAlertsShortcut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAlertsShortcut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnAlertsShortcut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlertsShortcut.Location = new System.Drawing.Point(316, 4);
            this.btnAlertsShortcut.Name = "btnAlertsShortcut";
            this.btnAlertsShortcut.Size = new System.Drawing.Size(48, 34);
            this.btnAlertsShortcut.TabIndex = 6;
            this.btnAlertsShortcut.Tag = "THEME_IGNORE";
            this.mainToolTip.SetToolTip(this.btnAlertsShortcut, "عرض التنبيهات الرقابية والمحاسبية");
            this.btnAlertsShortcut.UseVisualStyleBackColor = false;
            // 
            // pnlUserHeader
            // 
            this.pnlUserHeader.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlUserHeader.Controls.Add(this.Uesr_Name);
            this.pnlUserHeader.Controls.Add(this.data_day);
            this.pnlUserHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUserHeader.Location = new System.Drawing.Point(0, 44);
            this.pnlUserHeader.Name = "pnlUserHeader";
            this.pnlUserHeader.Size = new System.Drawing.Size(368, 72);
            this.pnlUserHeader.TabIndex = 1;
            // 
            // Uesr_Name
            // 
            this.Uesr_Name.BackColor = System.Drawing.Color.White;
            this.Uesr_Name.Location = new System.Drawing.Point(8, 6);
            this.Uesr_Name.Name = "Uesr_Name";
            this.Uesr_Name.ReadOnly = true;
            this.Uesr_Name.Size = new System.Drawing.Size(352, 26);
            this.Uesr_Name.TabIndex = 0;
            this.Uesr_Name.TabStop = false;
            this.Uesr_Name.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // data_day
            // 
            this.data_day.BackColor = System.Drawing.Color.White;
            this.data_day.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.data_day.Location = new System.Drawing.Point(8, 36);
            this.data_day.Name = "data_day";
            this.data_day.Size = new System.Drawing.Size(352, 32);
            this.data_day.TabIndex = 1;
            this.data_day.Text = "التاريخ والوقت";
            this.data_day.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlTreeSearch
            // 
            this.pnlTreeSearch.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pnlTreeSearch.Controls.Add(this.btnCollapseAll);
            this.pnlTreeSearch.Controls.Add(this.btnExpandAll);
            this.pnlTreeSearch.Controls.Add(this.txtTreeSearch);
            this.pnlTreeSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTreeSearch.Location = new System.Drawing.Point(0, 116);
            this.pnlTreeSearch.Name = "pnlTreeSearch";
            this.pnlTreeSearch.Size = new System.Drawing.Size(368, 36);
            this.pnlTreeSearch.TabIndex = 2;
            // 
            // btnCollapseAll
            // 
            this.btnCollapseAll.BackColor = System.Drawing.Color.White;
            this.btnCollapseAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCollapseAll.Location = new System.Drawing.Point(8, 5);
            this.btnCollapseAll.Name = "btnCollapseAll";
            this.btnCollapseAll.Size = new System.Drawing.Size(30, 26);
            this.btnCollapseAll.TabIndex = 0;
            this.btnCollapseAll.Text = "-";
            this.btnCollapseAll.UseVisualStyleBackColor = false;
            // 
            // btnExpandAll
            // 
            this.btnExpandAll.BackColor = System.Drawing.Color.White;
            this.btnExpandAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExpandAll.Location = new System.Drawing.Point(42, 5);
            this.btnExpandAll.Name = "btnExpandAll";
            this.btnExpandAll.Size = new System.Drawing.Size(30, 26);
            this.btnExpandAll.TabIndex = 1;
            this.btnExpandAll.Text = "+";
            this.btnExpandAll.UseVisualStyleBackColor = false;
            // 
            // txtTreeSearch
            // 
            this.txtTreeSearch.Location = new System.Drawing.Point(78, 5);
            this.txtTreeSearch.Name = "txtTreeSearch";
            this.txtTreeSearch.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtTreeSearch.Size = new System.Drawing.Size(282, 26);
            this.txtTreeSearch.TabIndex = 2;
            // 
            // pnlAlertsFooter
            // 
            this.pnlAlertsFooter.BackColor = System.Drawing.Color.FromArgb(254, 242, 242);
            this.pnlAlertsFooter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAlertsFooter.Controls.Add(this.lnkAlerts);
            this.pnlAlertsFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAlertsFooter.Location = new System.Drawing.Point(0, 986);
            this.pnlAlertsFooter.Name = "pnlAlertsFooter";
            this.pnlAlertsFooter.Size = new System.Drawing.Size(368, 36);
            this.pnlAlertsFooter.TabIndex = 3;
            // 
            // lnkAlerts
            // 
            this.lnkAlerts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lnkAlerts.LinkColor = System.Drawing.Color.FromArgb(153, 27, 27);
            this.lnkAlerts.Location = new System.Drawing.Point(0, 0);
            this.lnkAlerts.Name = "lnkAlerts";
            this.lnkAlerts.Size = new System.Drawing.Size(366, 34);
            this.lnkAlerts.TabIndex = 0;
            this.lnkAlerts.TabStop = true;
            this.lnkAlerts.Text = "عرض التنبيهات..<<";
            this.lnkAlerts.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlFavoritesDock
            // 
            this.pnlFavoritesDock.BackColor = System.Drawing.Color.Transparent;
            this.pnlFavoritesDock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFavoritesDock.Controls.Add(this.flpFavorites);
            this.pnlFavoritesDock.Controls.Add(this.pnlFavHeader);
            this.pnlFavoritesDock.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlFavoritesDock.GlassColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlFavoritesDock.Location = new System.Drawing.Point(0, 0);
            this.pnlFavoritesDock.Name = "pnlFavoritesDock";
            this.pnlFavoritesDock.Opacity = 135;
            this.pnlFavoritesDock.Size = new System.Drawing.Size(235, 1024);
            this.pnlFavoritesDock.TabIndex = 4;
            this.pnlFavoritesDock.Tag = "THEME_IGNORE";
            // 
            // pnlFavHeader
            // 
            this.pnlFavHeader.BackColor = System.Drawing.Color.FromArgb(26, 58, 95);
            this.pnlFavHeader.Controls.Add(this.btnManageFavorites);
            this.pnlFavHeader.Controls.Add(this.lblFavTitle);
            this.pnlFavHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFavHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlFavHeader.Name = "pnlFavHeader";
            this.pnlFavHeader.Size = new System.Drawing.Size(233, 44);
            this.pnlFavHeader.TabIndex = 0;
            this.pnlFavHeader.Tag = "THEME_IGNORE";
            // 
            // btnManageFavorites
            // 
            this.btnManageFavorites.BackColor = System.Drawing.Color.FromArgb(202, 138, 4);
            this.btnManageFavorites.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageFavorites.ForeColor = System.Drawing.Color.White;
            this.btnManageFavorites.Location = new System.Drawing.Point(6, 7);
            this.btnManageFavorites.Name = "btnManageFavorites";
            this.btnManageFavorites.Size = new System.Drawing.Size(60, 30);
            this.btnManageFavorites.TabIndex = 0;
            this.btnManageFavorites.Text = "تخصيص";
            this.btnManageFavorites.UseVisualStyleBackColor = false;
            // 
            // lblFavTitle
            // 
            this.lblFavTitle.ForeColor = System.Drawing.Color.White;
            this.lblFavTitle.Location = new System.Drawing.Point(70, 7);
            this.lblFavTitle.Name = "lblFavTitle";
            this.lblFavTitle.Size = new System.Drawing.Size(157, 30);
            this.lblFavTitle.TabIndex = 1;
            this.lblFavTitle.Text = "الشاشات المفضلة";
            this.lblFavTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flpFavorites
            // 
            this.flpFavorites.AutoScroll = true;
            this.flpFavorites.BackColor = System.Drawing.Color.Transparent;
            this.flpFavorites.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpFavorites.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpFavorites.Location = new System.Drawing.Point(0, 44);
            this.flpFavorites.Name = "flpFavorites";
            this.flpFavorites.Padding = new System.Windows.Forms.Padding(8);
            this.flpFavorites.Size = new System.Drawing.Size(233, 978);
            this.flpFavorites.TabIndex = 1;
            this.flpFavorites.Tag = "THEME_IGNORE";
            this.flpFavorites.WrapContents = false;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.pnlFavoritesDock);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.ForeColor = System.Drawing.Color.Black;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1528, 1024);
            this.panel1.TabIndex = 2;
            // 
            // time_day
            // 
            this.time_day.Interval = 1000;
            this.time_day.Tick += new System.EventHandler(this.time_day_Tick);
            // 
            // MainForm
            // 
            this.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(1898, 1024);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlRightSidebar);
            this.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MainForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Text = "نظام الرواد ERP - الشاشة الرئيسية";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlRightSidebar.ResumeLayout(false);
            this.pnlSidebarActions.ResumeLayout(false);
            this.pnlUserHeader.ResumeLayout(false);
            this.pnlUserHeader.PerformLayout();
            this.pnlTreeSearch.ResumeLayout(false);
            this.pnlTreeSearch.PerformLayout();
            this.pnlAlertsFooter.ResumeLayout(false);
            this.pnlFavoritesDock.ResumeLayout(false);
            this.pnlFavHeader.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TreeView treeView;
        private Panel panel1;
        private Panel pnlRightSidebar;
        private Panel pnlSidebarActions;
        private Button btnAlertsShortcut;
        private Button btnAboutSystem;
        private Button btnLockSystem;
        private Button btnFavorites;
        private Button btnRefreshWorkspace;
        private Button BtnSwitchUser;
        private Button butend;
        private ToolTip mainToolTip;
        private Panel pnlUserHeader;
        private TextBox Uesr_Name;
        private Label data_day;
        private Panel pnlTreeSearch;
        private TextBox txtTreeSearch;
        private Button btnExpandAll;
        private Button btnCollapseAll;
        private Panel pnlAlertsFooter;
        private LinkLabel lnkAlerts;
        private AlRowad_ERP.UI.Controls.TransparentPanel pnlFavoritesDock;
        private Panel pnlFavHeader;
        private Label lblFavTitle;
        private Button btnManageFavorites;
        private FlowLayoutPanel flpFavorites;
        private Timer time_day;
    }
}