namespace AlRowad_ERP.UI.Forms.Maintenance
{
    partial class Frm_VendorMaintenanceConsole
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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHeader = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblEnvBadge = new System.Windows.Forms.Label();
            this.tabMaintenance = new System.Windows.Forms.TabControl();
            this.tabRestore = new System.Windows.Forms.TabPage();
            this.tlpRestore = new System.Windows.Forms.TableLayoutPanel();
            this.lblRestoreWarning = new System.Windows.Forms.Label();
            this.flpRestoreActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnBrowseFile = new System.Windows.Forms.Button();
            this.btnVerify = new System.Windows.Forms.Button();
            this.btnLiveRestore = new System.Windows.Forms.Button();
            this.lblSelectedFile = new System.Windows.Forms.Label();
            this.dgvBackups = new System.Windows.Forms.DataGridView();
            this.colFileName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSource = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSizeMB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFullPath = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpLog = new System.Windows.Forms.GroupBox();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.tabAccountsEval = new System.Windows.Forms.TabPage();
            this.grpAccountsRoadmap = new System.Windows.Forms.GroupBox();
            this.lblAccountsRoadmap = new System.Windows.Forms.Label();
            this.tabInventoryEval = new System.Windows.Forms.TabPage();
            this.grpInventoryRoadmap = new System.Windows.Forms.GroupBox();
            this.lblInventoryRoadmap = new System.Windows.Forms.Label();
            this.tabSecurity = new System.Windows.Forms.TabPage();
            this.tlpSecurity = new System.Windows.Forms.TableLayoutPanel();
            this.grpConnInfo = new System.Windows.Forms.GroupBox();
            this.lblConnInfoValue = new System.Windows.Forms.Label();
            this.grpHashRotation = new System.Windows.Forms.GroupBox();
            this.tlpHash = new System.Windows.Forms.TableLayoutPanel();
            this.lblHashStatusCaption = new System.Windows.Forms.Label();
            this.lblHashStatusValue = new System.Windows.Forms.Label();
            this.lblNewPwd = new System.Windows.Forms.Label();
            this.txtNewVendorPwd = new System.Windows.Forms.TextBox();
            this.lblConfirmPwd = new System.Windows.Forms.Label();
            this.txtConfirmVendorPwd = new System.Windows.Forms.TextBox();
            this.flpHashActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnGenerateHash = new System.Windows.Forms.Button();
            this.btnCopyHash = new System.Windows.Forms.Button();
            this.btnSaveHashToConfig = new System.Windows.Forms.Button();
            this.txtGeneratedConfigLine = new System.Windows.Forms.TextBox();
            this.pnlFooter = new System.Windows.Forms.TableLayoutPanel();
            this.lblIsolationNote = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.tlpRoot.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.tabMaintenance.SuspendLayout();
            this.tabRestore.SuspendLayout();
            this.tlpRestore.SuspendLayout();
            this.flpRestoreActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBackups)).BeginInit();
            this.grpLog.SuspendLayout();
            this.tabAccountsEval.SuspendLayout();
            this.grpAccountsRoadmap.SuspendLayout();
            this.tabInventoryEval.SuspendLayout();
            this.grpInventoryRoadmap.SuspendLayout();
            this.tabSecurity.SuspendLayout();
            this.tlpSecurity.SuspendLayout();
            this.grpConnInfo.SuspendLayout();
            this.grpHashRotation.SuspendLayout();
            this.tlpHash.SuspendLayout();
            this.flpHashActions.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpRoot
            // 
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.pnlHeader, 0, 0);
            this.tlpRoot.Controls.Add(this.tabMaintenance, 0, 1);
            this.tlpRoot.Controls.Add(this.pnlFooter, 0, 2);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Location = new System.Drawing.Point(0, 0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Padding = new System.Windows.Forms.Padding(10);
            this.tlpRoot.RowCount = 3;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpRoot.Size = new System.Drawing.Size(1140, 700);
            this.tlpRoot.TabIndex = 0;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(28, 40, 51);
            this.pnlHeader.ColumnCount = 2;
            this.pnlHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.pnlHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.pnlHeader.Controls.Add(this.lblTitle, 0, 0);
            this.pnlHeader.Controls.Add(this.lblEnvBadge, 1, 0);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Location = new System.Drawing.Point(13, 13);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(14, 6, 14, 6);
            this.pnlHeader.RowCount = 1;
            this.pnlHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlHeader.Size = new System.Drawing.Size(1114, 52);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Tag = "THEME_IGNORE";
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(473, 6);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(624, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Tag = "THEME_IGNORE";
            this.lblTitle.Text = "وحدة الصيانة الفنية والإعدادات السيادية — خاص بالشركة المصنّعة";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblEnvBadge
            // 
            this.lblEnvBadge.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEnvBadge.Font = new System.Drawing.Font("Consolas", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEnvBadge.ForeColor = System.Drawing.Color.FromArgb(247, 220, 111);
            this.lblEnvBadge.Location = new System.Drawing.Point(17, 6);
            this.lblEnvBadge.Name = "lblEnvBadge";
            this.lblEnvBadge.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblEnvBadge.Size = new System.Drawing.Size(450, 40);
            this.lblEnvBadge.TabIndex = 1;
            this.lblEnvBadge.Tag = "THEME_IGNORE";
            this.lblEnvBadge.Text = "الخادم: — | القاعدة: —";
            this.lblEnvBadge.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabMaintenance
            // 
            this.tabMaintenance.Controls.Add(this.tabRestore);
            this.tabMaintenance.Controls.Add(this.tabAccountsEval);
            this.tabMaintenance.Controls.Add(this.tabInventoryEval);
            this.tabMaintenance.Controls.Add(this.tabSecurity);
            this.tabMaintenance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMaintenance.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.tabMaintenance.Location = new System.Drawing.Point(13, 71);
            this.tabMaintenance.Name = "tabMaintenance";
            this.tabMaintenance.SelectedIndex = 0;
            this.tabMaintenance.Size = new System.Drawing.Size(1114, 568);
            this.tabMaintenance.TabIndex = 1;
            // 
            // tabRestore
            // 
            this.tabRestore.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.tabRestore.Controls.Add(this.tlpRestore);
            this.tabRestore.Location = new System.Drawing.Point(4, 34);
            this.tabRestore.Name = "tabRestore";
            this.tabRestore.Padding = new System.Windows.Forms.Padding(8);
            this.tabRestore.Size = new System.Drawing.Size(1106, 530);
            this.tabRestore.TabIndex = 0;
            this.tabRestore.Text = "الاستعادة الفعلية للبيانات";
            // 
            // tlpRestore
            // 
            this.tlpRestore.ColumnCount = 1;
            this.tlpRestore.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRestore.Controls.Add(this.lblRestoreWarning, 0, 0);
            this.tlpRestore.Controls.Add(this.flpRestoreActions, 0, 1);
            this.tlpRestore.Controls.Add(this.lblSelectedFile, 0, 2);
            this.tlpRestore.Controls.Add(this.dgvBackups, 0, 3);
            this.tlpRestore.Controls.Add(this.grpLog, 0, 4);
            this.tlpRestore.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRestore.Location = new System.Drawing.Point(8, 8);
            this.tlpRestore.Name = "tlpRestore";
            this.tlpRestore.RowCount = 5;
            this.tlpRestore.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpRestore.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRestore.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRestore.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpRestore.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpRestore.Size = new System.Drawing.Size(1090, 514);
            this.tlpRestore.TabIndex = 0;
            // 
            // lblRestoreWarning
            // 
            this.lblRestoreWarning.BackColor = System.Drawing.Color.FromArgb(146, 43, 33);
            this.lblRestoreWarning.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRestoreWarning.ForeColor = System.Drawing.Color.White;
            this.lblRestoreWarning.Location = new System.Drawing.Point(3, 0);
            this.lblRestoreWarning.Margin = new System.Windows.Forms.Padding(3, 0, 3, 6);
            this.lblRestoreWarning.Name = "lblRestoreWarning";
            this.lblRestoreWarning.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblRestoreWarning.Size = new System.Drawing.Size(1084, 36);
            this.lblRestoreWarning.TabIndex = 0;
            this.lblRestoreWarning.Tag = "THEME_IGNORE";
            this.lblRestoreWarning.Text = "تنبيه سيادي: الاستعادة الفعلية تستبدل قاعدة البيانات الحية ببيانات النسخة المختارة — ويتم أخذ نسخة أمان إلزامية (*_BeforeRestore_*.bak) قبل الاستبدال تلقائياً.";
            this.lblRestoreWarning.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flpRestoreActions
            // 
            this.flpRestoreActions.AutoSize = true;
            this.flpRestoreActions.Controls.Add(this.btnRefresh);
            this.flpRestoreActions.Controls.Add(this.btnBrowseFile);
            this.flpRestoreActions.Controls.Add(this.btnVerify);
            this.flpRestoreActions.Controls.Add(this.btnLiveRestore);
            this.flpRestoreActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpRestoreActions.Location = new System.Drawing.Point(3, 45);
            this.flpRestoreActions.Name = "flpRestoreActions";
            this.flpRestoreActions.Size = new System.Drawing.Size(1084, 44);
            this.flpRestoreActions.TabIndex = 1;
            this.flpRestoreActions.WrapContents = true;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(3, 3, 6, 3);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(150, 38);
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Tag = "THEME_IGNORE";
            this.btnRefresh.Text = "تحديث القائمة";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            // 
            // btnBrowseFile
            // 
            this.btnBrowseFile.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.btnBrowseFile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrowseFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowseFile.ForeColor = System.Drawing.Color.White;
            this.btnBrowseFile.Margin = new System.Windows.Forms.Padding(3, 3, 6, 3);
            this.btnBrowseFile.Name = "btnBrowseFile";
            this.btnBrowseFile.Size = new System.Drawing.Size(200, 38);
            this.btnBrowseFile.TabIndex = 1;
            this.btnBrowseFile.Tag = "THEME_IGNORE";
            this.btnBrowseFile.Text = "اختيار ملف .bak آخر...";
            this.btnBrowseFile.UseVisualStyleBackColor = false;
            this.btnBrowseFile.Click += new System.EventHandler(this.BtnBrowseFile_Click);
            // 
            // btnVerify
            // 
            this.btnVerify.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.btnVerify.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVerify.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerify.ForeColor = System.Drawing.Color.White;
            this.btnVerify.Margin = new System.Windows.Forms.Padding(3, 3, 6, 3);
            this.btnVerify.Name = "btnVerify";
            this.btnVerify.Size = new System.Drawing.Size(225, 38);
            this.btnVerify.TabIndex = 2;
            this.btnVerify.Tag = "THEME_IGNORE";
            this.btnVerify.Text = "فحص السلامة (VERIFYONLY)";
            this.btnVerify.UseVisualStyleBackColor = false;
            this.btnVerify.Click += new System.EventHandler(this.BtnVerify_Click);
            // 
            // btnLiveRestore
            // 
            this.btnLiveRestore.BackColor = System.Drawing.Color.FromArgb(146, 43, 33);
            this.btnLiveRestore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLiveRestore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLiveRestore.ForeColor = System.Drawing.Color.White;
            this.btnLiveRestore.Margin = new System.Windows.Forms.Padding(3);
            this.btnLiveRestore.Name = "btnLiveRestore";
            this.btnLiveRestore.Size = new System.Drawing.Size(280, 38);
            this.btnLiveRestore.TabIndex = 3;
            this.btnLiveRestore.Tag = "THEME_IGNORE";
            this.btnLiveRestore.Text = "استعادة فعلية (استبدال القاعدة الحية)";
            this.btnLiveRestore.UseVisualStyleBackColor = false;
            this.btnLiveRestore.Click += new System.EventHandler(this.BtnLiveRestore_Click);
            // 
            // lblSelectedFile
            // 
            this.lblSelectedFile.AutoSize = true;
            this.lblSelectedFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSelectedFile.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSelectedFile.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblSelectedFile.Location = new System.Drawing.Point(3, 95);
            this.lblSelectedFile.Margin = new System.Windows.Forms.Padding(3, 3, 3, 6);
            this.lblSelectedFile.Name = "lblSelectedFile";
            this.lblSelectedFile.Size = new System.Drawing.Size(1084, 24);
            this.lblSelectedFile.TabIndex = 2;
            this.lblSelectedFile.Text = "الملف المختار: —";
            this.lblSelectedFile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvBackups
            // 
            this.dgvBackups.AllowUserToAddRows = false;
            this.dgvBackups.AllowUserToDeleteRows = false;
            this.dgvBackups.AllowUserToResizeRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(247, 250, 253);
            this.dgvBackups.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvBackups.AutoGenerateColumns = false;
            this.dgvBackups.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBackups.BackgroundColor = System.Drawing.Color.White;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(28, 40, 51);
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvBackups.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvBackups.ColumnHeadersHeight = 36;
            this.dgvBackups.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFileName,
            this.colSource,
            this.colSizeMB,
            this.colDate,
            this.colFullPath});
            this.dgvBackups.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBackups.EnableHeadersVisualStyles = false;
            this.dgvBackups.Location = new System.Drawing.Point(3, 128);
            this.dgvBackups.Margin = new System.Windows.Forms.Padding(3, 3, 3, 6);
            this.dgvBackups.MultiSelect = false;
            this.dgvBackups.Name = "dgvBackups";
            this.dgvBackups.ReadOnly = true;
            this.dgvBackups.RowHeadersVisible = false;
            this.dgvBackups.RowTemplate.Height = 30;
            this.dgvBackups.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBackups.Size = new System.Drawing.Size(1084, 224);
            this.dgvBackups.TabIndex = 3;
            this.dgvBackups.SelectionChanged += new System.EventHandler(this.DgvBackups_SelectionChanged);
            // 
            // colFileName
            // 
            this.colFileName.DataPropertyName = "FileName";
            this.colFileName.FillWeight = 240F;
            this.colFileName.HeaderText = "اسم الملف";
            this.colFileName.MinimumWidth = 280;
            this.colFileName.Name = "colFileName";
            this.colFileName.ReadOnly = true;
            // 
            // colSource
            // 
            this.colSource.DataPropertyName = "SourceLabel";
            this.colSource.FillWeight = 55F;
            this.colSource.HeaderText = "المصدر";
            this.colSource.MinimumWidth = 70;
            this.colSource.Name = "colSource";
            this.colSource.ReadOnly = true;
            // 
            // colSizeMB
            // 
            this.colSizeMB.DataPropertyName = "SizeMB";
            this.colSizeMB.FillWeight = 65F;
            this.colSizeMB.HeaderText = "الحجم (MB)";
            this.colSizeMB.MinimumWidth = 80;
            this.colSizeMB.Name = "colSizeMB";
            this.colSizeMB.ReadOnly = true;
            // 
            // colDate
            // 
            this.colDate.DataPropertyName = "LastWriteTime";
            this.colDate.FillWeight = 95F;
            this.colDate.HeaderText = "تاريخ النسخة";
            this.colDate.MinimumWidth = 120;
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            // 
            // colFullPath
            // 
            this.colFullPath.DataPropertyName = "FullPath";
            this.colFullPath.FillWeight = 135F;
            this.colFullPath.HeaderText = "المسار الكامل";
            this.colFullPath.MinimumWidth = 180;
            this.colFullPath.Name = "colFullPath";
            this.colFullPath.ReadOnly = true;
            // 
            // grpLog
            // 
            this.grpLog.Controls.Add(this.txtLog);
            this.grpLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpLog.Location = new System.Drawing.Point(3, 361);
            this.grpLog.Name = "grpLog";
            this.grpLog.Padding = new System.Windows.Forms.Padding(8);
            this.grpLog.Size = new System.Drawing.Size(1084, 150);
            this.grpLog.TabIndex = 4;
            this.grpLog.TabStop = false;
            this.grpLog.Text = "سجل عمليات الصيانة والاستعادة";
            // 
            // txtLog
            // 
            this.txtLog.BackColor = System.Drawing.Color.White;
            this.txtLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLog.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtLog.Location = new System.Drawing.Point(8, 26);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(1068, 116);
            this.txtLog.TabIndex = 0;
            // 
            // tabAccountsEval
            // 
            this.tabAccountsEval.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.tabAccountsEval.Controls.Add(this.grpAccountsRoadmap);
            this.tabAccountsEval.Location = new System.Drawing.Point(4, 34);
            this.tabAccountsEval.Name = "tabAccountsEval";
            this.tabAccountsEval.Padding = new System.Windows.Forms.Padding(16);
            this.tabAccountsEval.Size = new System.Drawing.Size(1106, 530);
            this.tabAccountsEval.TabIndex = 1;
            this.tabAccountsEval.Text = "تقييم ومطابقة الحسابات";
            // 
            // grpAccountsRoadmap
            // 
            this.grpAccountsRoadmap.Controls.Add(this.lblAccountsRoadmap);
            this.grpAccountsRoadmap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpAccountsRoadmap.Location = new System.Drawing.Point(16, 16);
            this.grpAccountsRoadmap.Name = "grpAccountsRoadmap";
            this.grpAccountsRoadmap.Padding = new System.Windows.Forms.Padding(20);
            this.grpAccountsRoadmap.Size = new System.Drawing.Size(1074, 498);
            this.grpAccountsRoadmap.TabIndex = 0;
            this.grpAccountsRoadmap.TabStop = false;
            this.grpAccountsRoadmap.Text = "وحدة تقييم ومطابقة الحسابات (مهيّأة للتوسعة القادمة)";
            // 
            // lblAccountsRoadmap
            // 
            this.lblAccountsRoadmap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAccountsRoadmap.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblAccountsRoadmap.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblAccountsRoadmap.Location = new System.Drawing.Point(20, 38);
            this.lblAccountsRoadmap.Name = "lblAccountsRoadmap";
            this.lblAccountsRoadmap.Size = new System.Drawing.Size(1034, 440);
            this.lblAccountsRoadmap.TabIndex = 0;
            this.lblAccountsRoadmap.Text = "تم حجز هذه الوحدة لإجراءات الصيانة المحاسبية المتقدمة (بأسلوب أنظمة يمن سوفت / الأونكس)، وتشمل لاحقاً:\r\n\r\n  • إعادة احتساب أرصدة الحسابات وميزان المراجعة ومطابقة الأستاذ العام.\r\n  • فحص وكشف القيود غير المتوازنة أو القيود المسوّدة/المعلّقة.\r\n  • إعادة بناء ملخصات الحركة المالية حسب السنة والفترة المالية.\r\n  • التحقق من تسلسل أرقام السندات والفواتير وكشف الفجوات أو التكرارات.\r\n  • توثيق جميع إجراءات إعادة التقييم في سجل التدقيق السيادي.";
            // 
            // tabInventoryEval
            // 
            this.tabInventoryEval.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.tabInventoryEval.Controls.Add(this.grpInventoryRoadmap);
            this.tabInventoryEval.Location = new System.Drawing.Point(4, 34);
            this.tabInventoryEval.Name = "tabInventoryEval";
            this.tabInventoryEval.Padding = new System.Windows.Forms.Padding(16);
            this.tabInventoryEval.Size = new System.Drawing.Size(1106, 530);
            this.tabInventoryEval.TabIndex = 2;
            this.tabInventoryEval.Text = "التقييم المخزني والتكاليف";
            // 
            // grpInventoryRoadmap
            // 
            this.grpInventoryRoadmap.Controls.Add(this.lblInventoryRoadmap);
            this.grpInventoryRoadmap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpInventoryRoadmap.Location = new System.Drawing.Point(16, 16);
            this.grpInventoryRoadmap.Name = "grpInventoryRoadmap";
            this.grpInventoryRoadmap.Padding = new System.Windows.Forms.Padding(20);
            this.grpInventoryRoadmap.Size = new System.Drawing.Size(1074, 498);
            this.grpInventoryRoadmap.TabIndex = 0;
            this.grpInventoryRoadmap.TabStop = false;
            this.grpInventoryRoadmap.Text = "وحدة التقييم المخزني والتكاليف (مهيّأة للتوسعة القادمة)";
            // 
            // lblInventoryRoadmap
            // 
            this.lblInventoryRoadmap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInventoryRoadmap.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblInventoryRoadmap.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblInventoryRoadmap.Location = new System.Drawing.Point(20, 38);
            this.lblInventoryRoadmap.Name = "lblInventoryRoadmap";
            this.lblInventoryRoadmap.Size = new System.Drawing.Size(1034, 440);
            this.lblInventoryRoadmap.TabIndex = 0;
            this.lblInventoryRoadmap.Text = "تم حجز هذه الوحدة لإجراءات صيانة المخازن وإعادة التقييم (بأسلوب أنظمة يمن سوفت / الأونكس)، وتشمل لاحقاً:\r\n\r\n  • إعادة احتساب متوسط التكلفة المرجح (Weighted Average) أو الوارد أولاً يُصرف أولاً (FIFO).\r\n  • مطابقة كرت الصنف وحركات الوارد والمنصرف مع أرصدة المخازن الفعلية.\r\n  • إعادة بناء وترحيل الأرصدة المخزنية الافتتاحية للسنوات المالية.\r\n  • كشف ومعالجة الكميات السالبة أو فروقات التكلفة والربط المحاسبي.\r\n  • تنفيذ جميع العمليات داخل SqlTransaction مع نسخة أمان إلزامية قبل التعديل.";
            // 
            // tabSecurity
            // 
            this.tabSecurity.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.tabSecurity.Controls.Add(this.tlpSecurity);
            this.tabSecurity.Location = new System.Drawing.Point(4, 34);
            this.tabSecurity.Name = "tabSecurity";
            this.tabSecurity.Padding = new System.Windows.Forms.Padding(12);
            this.tabSecurity.Size = new System.Drawing.Size(1106, 530);
            this.tabSecurity.TabIndex = 3;
            this.tabSecurity.Text = "إعدادات الصيانة والأمان";
            // 
            // tlpSecurity
            // 
            this.tlpSecurity.ColumnCount = 1;
            this.tlpSecurity.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSecurity.Controls.Add(this.grpConnInfo, 0, 0);
            this.tlpSecurity.Controls.Add(this.grpHashRotation, 0, 1);
            this.tlpSecurity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSecurity.Location = new System.Drawing.Point(12, 12);
            this.tlpSecurity.Name = "tlpSecurity";
            this.tlpSecurity.RowCount = 2;
            this.tlpSecurity.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tlpSecurity.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSecurity.Size = new System.Drawing.Size(1082, 506);
            this.tlpSecurity.TabIndex = 0;
            // 
            // grpConnInfo
            // 
            this.grpConnInfo.Controls.Add(this.lblConnInfoValue);
            this.grpConnInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpConnInfo.Location = new System.Drawing.Point(3, 3);
            this.grpConnInfo.Margin = new System.Windows.Forms.Padding(3, 3, 3, 10);
            this.grpConnInfo.Name = "grpConnInfo";
            this.grpConnInfo.Padding = new System.Windows.Forms.Padding(12);
            this.grpConnInfo.Size = new System.Drawing.Size(1076, 117);
            this.grpConnInfo.TabIndex = 0;
            this.grpConnInfo.TabStop = false;
            this.grpConnInfo.Text = "معلومات بيئة الاتصال الحالية (بدون عرض أي بيانات دخول حساسة)";
            // 
            // lblConnInfoValue
            // 
            this.lblConnInfoValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConnInfoValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblConnInfoValue.Location = new System.Drawing.Point(12, 30);
            this.lblConnInfoValue.Name = "lblConnInfoValue";
            this.lblConnInfoValue.Size = new System.Drawing.Size(1052, 75);
            this.lblConnInfoValue.TabIndex = 0;
            this.lblConnInfoValue.Text = "—";
            // 
            // grpHashRotation
            // 
            this.grpHashRotation.Controls.Add(this.tlpHash);
            this.grpHashRotation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpHashRotation.Location = new System.Drawing.Point(3, 133);
            this.grpHashRotation.Name = "grpHashRotation";
            this.grpHashRotation.Padding = new System.Windows.Forms.Padding(12);
            this.grpHashRotation.Size = new System.Drawing.Size(1076, 370);
            this.grpHashRotation.TabIndex = 1;
            this.grpHashRotation.TabStop = false;
            this.grpHashRotation.Text = "إدارة وتغيير كلمة سر الصيانة الفنية (PBKDF2-HMAC-SHA256)";
            // 
            // tlpHash
            // 
            this.tlpHash.ColumnCount = 2;
            this.tlpHash.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 220F));
            this.tlpHash.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHash.Controls.Add(this.lblHashStatusCaption, 0, 0);
            this.tlpHash.Controls.Add(this.lblHashStatusValue, 1, 0);
            this.tlpHash.Controls.Add(this.lblNewPwd, 0, 1);
            this.tlpHash.Controls.Add(this.txtNewVendorPwd, 1, 1);
            this.tlpHash.Controls.Add(this.lblConfirmPwd, 0, 2);
            this.tlpHash.Controls.Add(this.txtConfirmVendorPwd, 1, 2);
            this.tlpHash.Controls.Add(this.flpHashActions, 1, 3);
            this.tlpHash.Controls.Add(this.txtGeneratedConfigLine, 0, 4);
            this.tlpHash.SetColumnSpan(this.txtGeneratedConfigLine, 2);
            this.tlpHash.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHash.Location = new System.Drawing.Point(12, 30);
            this.tlpHash.Name = "tlpHash";
            this.tlpHash.RowCount = 5;
            this.tlpHash.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpHash.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpHash.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpHash.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tlpHash.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpHash.Size = new System.Drawing.Size(1052, 328);
            this.tlpHash.TabIndex = 0;
            // 
            // lblHashStatusCaption
            // 
            this.lblHashStatusCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHashStatusCaption.Location = new System.Drawing.Point(835, 0);
            this.lblHashStatusCaption.Name = "lblHashStatusCaption";
            this.lblHashStatusCaption.Size = new System.Drawing.Size(214, 36);
            this.lblHashStatusCaption.TabIndex = 0;
            this.lblHashStatusCaption.Text = "حالة كلمة سر الصيانة:";
            this.lblHashStatusCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHashStatusValue
            // 
            this.lblHashStatusValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHashStatusValue.Location = new System.Drawing.Point(3, 0);
            this.lblHashStatusValue.Name = "lblHashStatusValue";
            this.lblHashStatusValue.Size = new System.Drawing.Size(826, 36);
            this.lblHashStatusValue.TabIndex = 1;
            this.lblHashStatusValue.Tag = "THEME_IGNORE";
            this.lblHashStatusValue.Text = "—";
            this.lblHashStatusValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblNewPwd
            // 
            this.lblNewPwd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNewPwd.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNewPwd.Location = new System.Drawing.Point(835, 36);
            this.lblNewPwd.Name = "lblNewPwd";
            this.lblNewPwd.Size = new System.Drawing.Size(214, 42);
            this.lblNewPwd.TabIndex = 2;
            this.lblNewPwd.Text = "كلمة السر الجديدة:";
            this.lblNewPwd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtNewVendorPwd
            // 
            this.txtNewVendorPwd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNewVendorPwd.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNewVendorPwd.Location = new System.Drawing.Point(3, 43);
            this.txtNewVendorPwd.Name = "txtNewVendorPwd";
            this.txtNewVendorPwd.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtNewVendorPwd.Size = new System.Drawing.Size(826, 28);
            this.txtNewVendorPwd.TabIndex = 3;
            this.txtNewVendorPwd.UseSystemPasswordChar = true;
            // 
            // lblConfirmPwd
            // 
            this.lblConfirmPwd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConfirmPwd.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblConfirmPwd.Location = new System.Drawing.Point(835, 78);
            this.lblConfirmPwd.Name = "lblConfirmPwd";
            this.lblConfirmPwd.Size = new System.Drawing.Size(214, 42);
            this.lblConfirmPwd.TabIndex = 4;
            this.lblConfirmPwd.Text = "تأكيد كلمة السر الجديدة:";
            this.lblConfirmPwd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtConfirmVendorPwd
            // 
            this.txtConfirmVendorPwd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtConfirmVendorPwd.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtConfirmVendorPwd.Location = new System.Drawing.Point(3, 85);
            this.txtConfirmVendorPwd.Name = "txtConfirmVendorPwd";
            this.txtConfirmVendorPwd.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtConfirmVendorPwd.Size = new System.Drawing.Size(826, 28);
            this.txtConfirmVendorPwd.TabIndex = 5;
            this.txtConfirmVendorPwd.UseSystemPasswordChar = true;
            // 
            // flpHashActions
            // 
            this.flpHashActions.Controls.Add(this.btnGenerateHash);
            this.flpHashActions.Controls.Add(this.btnCopyHash);
            this.flpHashActions.Controls.Add(this.btnSaveHashToConfig);
            this.flpHashActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpHashActions.Location = new System.Drawing.Point(3, 123);
            this.flpHashActions.Name = "flpHashActions";
            this.flpHashActions.Size = new System.Drawing.Size(826, 46);
            this.flpHashActions.TabIndex = 6;
            // 
            // btnGenerateHash
            // 
            this.btnGenerateHash.BackColor = System.Drawing.Color.FromArgb(28, 40, 51);
            this.btnGenerateHash.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerateHash.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateHash.ForeColor = System.Drawing.Color.White;
            this.btnGenerateHash.Margin = new System.Windows.Forms.Padding(3, 3, 6, 3);
            this.btnGenerateHash.Name = "btnGenerateHash";
            this.btnGenerateHash.Size = new System.Drawing.Size(175, 36);
            this.btnGenerateHash.TabIndex = 0;
            this.btnGenerateHash.Tag = "THEME_IGNORE";
            this.btnGenerateHash.Text = "توليد بصمة PBKDF2";
            this.btnGenerateHash.UseVisualStyleBackColor = false;
            this.btnGenerateHash.Click += new System.EventHandler(this.BtnGenerateHash_Click);
            // 
            // btnCopyHash
            // 
            this.btnCopyHash.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.btnCopyHash.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCopyHash.Enabled = false;
            this.btnCopyHash.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopyHash.ForeColor = System.Drawing.Color.White;
            this.btnCopyHash.Margin = new System.Windows.Forms.Padding(3, 3, 6, 3);
            this.btnCopyHash.Name = "btnCopyHash";
            this.btnCopyHash.Size = new System.Drawing.Size(145, 36);
            this.btnCopyHash.TabIndex = 1;
            this.btnCopyHash.Tag = "THEME_IGNORE";
            this.btnCopyHash.Text = "نسخ السطر";
            this.btnCopyHash.UseVisualStyleBackColor = false;
            this.btnCopyHash.Click += new System.EventHandler(this.BtnCopyHash_Click);
            // 
            // btnSaveHashToConfig
            // 
            this.btnSaveHashToConfig.BackColor = System.Drawing.Color.FromArgb(30, 132, 73);
            this.btnSaveHashToConfig.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveHashToConfig.Enabled = false;
            this.btnSaveHashToConfig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveHashToConfig.ForeColor = System.Drawing.Color.White;
            this.btnSaveHashToConfig.Margin = new System.Windows.Forms.Padding(3);
            this.btnSaveHashToConfig.Name = "btnSaveHashToConfig";
            this.btnSaveHashToConfig.Size = new System.Drawing.Size(250, 36);
            this.btnSaveHashToConfig.TabIndex = 2;
            this.btnSaveHashToConfig.Tag = "THEME_IGNORE";
            this.btnSaveHashToConfig.Text = "حفظ في ملف إعدادات البرنامج";
            this.btnSaveHashToConfig.UseVisualStyleBackColor = false;
            this.btnSaveHashToConfig.Click += new System.EventHandler(this.BtnSaveHashToConfig_Click);
            // 
            // txtGeneratedConfigLine
            // 
            this.txtGeneratedConfigLine.BackColor = System.Drawing.Color.White;
            this.txtGeneratedConfigLine.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtGeneratedConfigLine.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtGeneratedConfigLine.Location = new System.Drawing.Point(3, 175);
            this.txtGeneratedConfigLine.Multiline = true;
            this.txtGeneratedConfigLine.Name = "txtGeneratedConfigLine";
            this.txtGeneratedConfigLine.ReadOnly = true;
            this.txtGeneratedConfigLine.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtGeneratedConfigLine.Size = new System.Drawing.Size(1046, 150);
            this.txtGeneratedConfigLine.TabIndex = 7;
            // 
            // pnlFooter
            // 
            this.pnlFooter.ColumnCount = 2;
            this.pnlFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.pnlFooter.Controls.Add(this.lblIsolationNote, 0, 0);
            this.pnlFooter.Controls.Add(this.btnClose, 1, 0);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFooter.Location = new System.Drawing.Point(13, 645);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.RowCount = 1;
            this.pnlFooter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlFooter.Size = new System.Drawing.Size(1114, 42);
            this.pnlFooter.TabIndex = 2;
            // 
            // lblIsolationNote
            // 
            this.lblIsolationNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIsolationNote.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblIsolationNote.ForeColor = System.Drawing.Color.FromArgb(95, 106, 106);
            this.lblIsolationNote.Location = new System.Drawing.Point(183, 0);
            this.lblIsolationNote.Name = "lblIsolationNote";
            this.lblIsolationNote.Size = new System.Drawing.Size(928, 42);
            this.lblIsolationNote.TabIndex = 0;
            this.lblIsolationNote.Text = "وضع معزول: عند إغلاق وحدة الصيانة الفنية ستعود مباشرة إلى شاشة تسجيل الدخول دون فتح أي جلسة مستخدم.";
            this.lblIsolationNote.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(3, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(174, 36);
            this.btnClose.TabIndex = 1;
            this.btnClose.Tag = "THEME_IGNORE";
            this.btnClose.Text = "إغلاق والعودة للدخول";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // Frm_VendorMaintenanceConsole
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1140, 700);
            this.Controls.Add(this.tlpRoot);
            this.MinimumSize = new System.Drawing.Size(960, 620);
            this.Name = "Frm_VendorMaintenanceConsole";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "وحدة الصيانة الفنية والإعدادات السيادية — نظام الرواد ERP";
            this.tlpRoot.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.tabMaintenance.ResumeLayout(false);
            this.tabRestore.ResumeLayout(false);
            this.tlpRestore.ResumeLayout(false);
            this.tlpRestore.PerformLayout();
            this.flpRestoreActions.ResumeLayout(false);
            this.flpRestoreActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBackups)).EndInit();
            this.grpLog.ResumeLayout(false);
            this.grpLog.PerformLayout();
            this.tabAccountsEval.ResumeLayout(false);
            this.grpAccountsRoadmap.ResumeLayout(false);
            this.tabInventoryEval.ResumeLayout(false);
            this.grpInventoryRoadmap.ResumeLayout(false);
            this.tabSecurity.ResumeLayout(false);
            this.tlpSecurity.ResumeLayout(false);
            this.grpConnInfo.ResumeLayout(false);
            this.grpHashRotation.ResumeLayout(false);
            this.tlpHash.ResumeLayout(false);
            this.tlpHash.PerformLayout();
            this.flpHashActions.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.TableLayoutPanel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblEnvBadge;
        private System.Windows.Forms.TabControl tabMaintenance;
        private System.Windows.Forms.TabPage tabRestore;
        private System.Windows.Forms.TableLayoutPanel tlpRestore;
        private System.Windows.Forms.Label lblRestoreWarning;
        private System.Windows.Forms.FlowLayoutPanel flpRestoreActions;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnBrowseFile;
        private System.Windows.Forms.Button btnVerify;
        private System.Windows.Forms.Button btnLiveRestore;
        private System.Windows.Forms.Label lblSelectedFile;
        private System.Windows.Forms.DataGridView dgvBackups;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFileName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSizeMB;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFullPath;
        private System.Windows.Forms.GroupBox grpLog;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.TabPage tabAccountsEval;
        private System.Windows.Forms.GroupBox grpAccountsRoadmap;
        private System.Windows.Forms.Label lblAccountsRoadmap;
        private System.Windows.Forms.TabPage tabInventoryEval;
        private System.Windows.Forms.GroupBox grpInventoryRoadmap;
        private System.Windows.Forms.Label lblInventoryRoadmap;
        private System.Windows.Forms.TabPage tabSecurity;
        private System.Windows.Forms.TableLayoutPanel tlpSecurity;
        private System.Windows.Forms.GroupBox grpConnInfo;
        private System.Windows.Forms.Label lblConnInfoValue;
        private System.Windows.Forms.GroupBox grpHashRotation;
        private System.Windows.Forms.TableLayoutPanel tlpHash;
        private System.Windows.Forms.Label lblHashStatusCaption;
        private System.Windows.Forms.Label lblHashStatusValue;
        private System.Windows.Forms.Label lblNewPwd;
        private System.Windows.Forms.TextBox txtNewVendorPwd;
        private System.Windows.Forms.Label lblConfirmPwd;
        private System.Windows.Forms.TextBox txtConfirmVendorPwd;
        private System.Windows.Forms.FlowLayoutPanel flpHashActions;
        private System.Windows.Forms.Button btnGenerateHash;
        private System.Windows.Forms.Button btnCopyHash;
        private System.Windows.Forms.Button btnSaveHashToConfig;
        private System.Windows.Forms.TextBox txtGeneratedConfigLine;
        private System.Windows.Forms.TableLayoutPanel pnlFooter;
        private System.Windows.Forms.Label lblIsolationNote;
        private System.Windows.Forms.Button btnClose;
    }
}
