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
            System.Windows.Forms.TreeNode treeNode9 = new System.Windows.Forms.TreeNode("إدارة النظام", new System.Windows.Forms.TreeNode[] {
            treeNode1,
            treeNode2,
            treeNode3,
            treeNode4,
            treeNode5,
            treeNode6,
            treeNode7,
            treeNode8});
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
            this.BtnSwitchUser = new System.Windows.Forms.Button();
            this.Uesr_Name = new System.Windows.Forms.TextBox();
            this.butend = new System.Windows.Forms.Button();
            this.data_day = new System.Windows.Forms.Label();
            this.time_day = new System.Windows.Forms.Timer(this.components);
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
            this.treeView.Size = new System.Drawing.Size(391, 954);
            this.treeView.TabIndex = 0;
            this.treeView.NodeMouseDoubleClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.tree_الشاشات_NodeMouseDoubleClick);
            this.treeView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.treeView_KeyDown);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.BtnSwitchUser);
            this.panel1.Controls.Add(this.Uesr_Name);
            this.panel1.Controls.Add(this.butend);
            this.panel1.Controls.Add(this.data_day);
            this.panel1.Controls.Add(this.treeView);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.ForeColor = System.Drawing.Color.Black;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1898, 1024);
            this.panel1.TabIndex = 2;
            // 
            // BtnSwitchUser
            // 
            this.BtnSwitchUser.BackColor = System.Drawing.SystemColors.Info;
            this.BtnSwitchUser.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.BtnSwitchUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnSwitchUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSwitchUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.BtnSwitchUser.ForeColor = System.Drawing.Color.Black;
            this.BtnSwitchUser.Location = new System.Drawing.Point(815, 38);
            this.BtnSwitchUser.Name = "BtnSwitchUser";
            this.BtnSwitchUser.Size = new System.Drawing.Size(99, 48);
            this.BtnSwitchUser.TabIndex = 3;
            this.BtnSwitchUser.Text = "تبديل";
            this.BtnSwitchUser.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BtnSwitchUser.UseVisualStyleBackColor = false;
            this.BtnSwitchUser.Click += new System.EventHandler(this.BtnSwitchUser_Click);
            // 
            // Uesr_Name
            // 
            this.Uesr_Name.Location = new System.Drawing.Point(1652, 110);
            this.Uesr_Name.Name = "Uesr_Name";
            this.Uesr_Name.ReadOnly = true;
            this.Uesr_Name.Size = new System.Drawing.Size(234, 30);
            this.Uesr_Name.TabIndex = 2;
            this.Uesr_Name.TabStop = false;
            // 
            // butend
            // 
            this.butend.BackColor = System.Drawing.SystemColors.Info;
            this.butend.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.butend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.butend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.butend.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.butend.ForeColor = System.Drawing.Color.Black;
            this.butend.Location = new System.Drawing.Point(697, 38);
            this.butend.Name = "butend";
            this.butend.Size = new System.Drawing.Size(99, 48);
            this.butend.TabIndex = 1;
            this.butend.Text = "خــروج";
            this.butend.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.butend.UseVisualStyleBackColor = false;
            this.butend.Click += new System.EventHandler(this.butend_Click);
            // 
            // data_day
            // 
            this.data_day.BackColor = System.Drawing.Color.White;
            this.data_day.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.data_day.Location = new System.Drawing.Point(1655, 40);
            this.data_day.Name = "data_day";
            this.data_day.Size = new System.Drawing.Size(231, 46);
            this.data_day.TabIndex = 0;
            this.data_day.Text = "التاريخ والوقت";
            this.data_day.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MainForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Text = "نظام الرواد ERP - الشاشة الرئيسية";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TreeView treeView;
        private Panel panel1;
        private Label data_day;
        private Timer time_day;
        private Button butend;
        private TextBox Uesr_Name;
        private Button BtnSwitchUser;
    }
}