namespace AlRowad_ERP.UI.Forms.Settings
{
    partial class FrmBackupSettings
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
            this.settingsToolBar = new AlRowad_ERP.Controls.AlRowadSettingsToolBar();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabBackup = new System.Windows.Forms.TabPage();
            this.pnlBackupScroll = new System.Windows.Forms.Panel();
            this.grpBackupConfig = new System.Windows.Forms.GroupBox();
            this.lblFilesUnit = new System.Windows.Forms.Label();
            this.numMaxFiles = new System.Windows.Forms.NumericUpDown();
            this.lblFiles = new System.Windows.Forms.Label();
            this.lblHoursUnit = new System.Windows.Forms.Label();
            this.numIntervalHours = new System.Windows.Forms.NumericUpDown();
            this.lblInterval = new System.Windows.Forms.Label();
            this.chkAutoBackup = new System.Windows.Forms.CheckBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.txt_BackupPath = new System.Windows.Forms.TextBox();
            this.lblPath = new System.Windows.Forms.Label();
            this.grpCloud = new System.Windows.Forms.GroupBox();
            this.btnBrowseCloud = new System.Windows.Forms.Button();
            this.txt_CloudPath = new System.Windows.Forms.TextBox();
            this.lblCloudPath = new System.Windows.Forms.Label();
            this.chkCloudBackup = new System.Windows.Forms.CheckBox();
            this.grpStatus = new System.Windows.Forms.GroupBox();
            this.lblLastBackup = new System.Windows.Forms.Label();
            this.btnBackupNow = new System.Windows.Forms.Button();
            this.tabRestore = new System.Windows.Forms.TabPage();
            this.tlpRestore = new System.Windows.Forms.TableLayoutPanel();
            this.lblRestoreBanner = new System.Windows.Forms.Label();
            this.flpRestoreActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRefreshBackups = new System.Windows.Forms.Button();
            this.btnBrowseBackupFile = new System.Windows.Forms.Button();
            this.btnVerifyBackup = new System.Windows.Forms.Button();
            this.btnTestRestore = new System.Windows.Forms.Button();
            this.btnDropTestDb = new System.Windows.Forms.Button();
            this.btnLiveRestore = new System.Windows.Forms.Button();
            this.lblSelectedBackup = new System.Windows.Forms.Label();
            this.dgvBackups = new System.Windows.Forms.DataGridView();
            this.colBackupFileName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBackupSource = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBackupSizeMB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBackupDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBackupFullPath = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpRestoreLog = new System.Windows.Forms.GroupBox();
            this.txtRestoreLog = new System.Windows.Forms.TextBox();
            this.tlpRoot.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabBackup.SuspendLayout();
            this.pnlBackupScroll.SuspendLayout();
            this.grpBackupConfig.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxFiles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numIntervalHours)).BeginInit();
            this.grpCloud.SuspendLayout();
            this.grpStatus.SuspendLayout();
            this.tabRestore.SuspendLayout();
            this.tlpRestore.SuspendLayout();
            this.flpRestoreActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBackups)).BeginInit();
            this.grpRestoreLog.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpRoot
            // 
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.settingsToolBar, 0, 0);
            this.tlpRoot.Controls.Add(this.tabMain, 0, 1);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Location = new System.Drawing.Point(0, 0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Padding = new System.Windows.Forms.Padding(10);
            this.tlpRoot.RowCount = 2;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Size = new System.Drawing.Size(1120, 720);
            this.tlpRoot.TabIndex = 0;
            // 
            // settingsToolBar
            // 
            this.settingsToolBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsToolBar.Location = new System.Drawing.Point(13, 13);
            this.settingsToolBar.Margin = new System.Windows.Forms.Padding(3, 3, 3, 6);
            this.settingsToolBar.Name = "settingsToolBar";
            this.settingsToolBar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.settingsToolBar.Size = new System.Drawing.Size(1094, 59);
            this.settingsToolBar.TabIndex = 0;
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabBackup);
            this.tabMain.Controls.Add(this.tabRestore);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(13, 81);
            this.tabMain.Name = "tabMain";
            this.tabMain.RightToLeftLayout = true;
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1094, 626);
            this.tabMain.TabIndex = 1;
            // 
            // tabBackup
            // 
            this.tabBackup.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.tabBackup.Controls.Add(this.pnlBackupScroll);
            this.tabBackup.Location = new System.Drawing.Point(4, 34);
            this.tabBackup.Name = "tabBackup";
            this.tabBackup.Padding = new System.Windows.Forms.Padding(6);
            this.tabBackup.Size = new System.Drawing.Size(1086, 588);
            this.tabBackup.TabIndex = 0;
            this.tabBackup.Text = "إعدادات النسخ الاحتياطي";
            // 
            // pnlBackupScroll
            // 
            this.pnlBackupScroll.AutoScroll = true;
            this.pnlBackupScroll.Controls.Add(this.grpStatus);
            this.pnlBackupScroll.Controls.Add(this.grpCloud);
            this.pnlBackupScroll.Controls.Add(this.grpBackupConfig);
            this.pnlBackupScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBackupScroll.Location = new System.Drawing.Point(6, 6);
            this.pnlBackupScroll.Name = "pnlBackupScroll";
            this.pnlBackupScroll.Size = new System.Drawing.Size(1074, 576);
            this.pnlBackupScroll.TabIndex = 0;
            // 
            // grpBackupConfig
            // 
            this.grpBackupConfig.Controls.Add(this.lblFilesUnit);
            this.grpBackupConfig.Controls.Add(this.numMaxFiles);
            this.grpBackupConfig.Controls.Add(this.lblFiles);
            this.grpBackupConfig.Controls.Add(this.lblHoursUnit);
            this.grpBackupConfig.Controls.Add(this.numIntervalHours);
            this.grpBackupConfig.Controls.Add(this.lblInterval);
            this.grpBackupConfig.Controls.Add(this.chkAutoBackup);
            this.grpBackupConfig.Controls.Add(this.btnBrowse);
            this.grpBackupConfig.Controls.Add(this.txt_BackupPath);
            this.grpBackupConfig.Controls.Add(this.lblPath);
            this.grpBackupConfig.Location = new System.Drawing.Point(14, 10);
            this.grpBackupConfig.Margin = new System.Windows.Forms.Padding(5);
            this.grpBackupConfig.Name = "grpBackupConfig";
            this.grpBackupConfig.Padding = new System.Windows.Forms.Padding(5);
            this.grpBackupConfig.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpBackupConfig.Size = new System.Drawing.Size(1036, 250);
            this.grpBackupConfig.TabIndex = 0;
            this.grpBackupConfig.TabStop = false;
            this.grpBackupConfig.Text = "إعدادات المسار المحلي والجدولة";
            // 
            // lblFilesUnit
            // 
            this.lblFilesUnit.AutoSize = true;
            this.lblFilesUnit.Location = new System.Drawing.Point(497, 200);
            this.lblFilesUnit.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblFilesUnit.Name = "lblFilesUnit";
            this.lblFilesUnit.Size = new System.Drawing.Size(66, 25);
            this.lblFilesUnit.TabIndex = 9;
            this.lblFilesUnit.Text = "نسخ فقط";
            // 
            // numMaxFiles
            // 
            this.numMaxFiles.Location = new System.Drawing.Point(626, 197);
            this.numMaxFiles.Margin = new System.Windows.Forms.Padding(5);
            this.numMaxFiles.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            this.numMaxFiles.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numMaxFiles.Name = "numMaxFiles";
            this.numMaxFiles.Size = new System.Drawing.Size(137, 30);
            this.numMaxFiles.TabIndex = 8;
            this.numMaxFiles.Value = new decimal(new int[] { 7, 0, 0, 0 });
            // 
            // lblFiles
            // 
            this.lblFiles.AutoSize = true;
            this.lblFiles.Location = new System.Drawing.Point(797, 200);
            this.lblFiles.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblFiles.Name = "lblFiles";
            this.lblFiles.Size = new System.Drawing.Size(118, 25);
            this.lblFiles.TabIndex = 7;
            this.lblFiles.Text = "الاحتفاظ بأحدث:";
            // 
            // lblHoursUnit
            // 
            this.lblHoursUnit.AutoSize = true;
            this.lblHoursUnit.Location = new System.Drawing.Point(540, 148);
            this.lblHoursUnit.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblHoursUnit.Name = "lblHoursUnit";
            this.lblHoursUnit.Size = new System.Drawing.Size(47, 25);
            this.lblHoursUnit.TabIndex = 6;
            this.lblHoursUnit.Text = "ساعة";
            // 
            // numIntervalHours
            // 
            this.numIntervalHours.Location = new System.Drawing.Point(626, 145);
            this.numIntervalHours.Margin = new System.Windows.Forms.Padding(5);
            this.numIntervalHours.Maximum = new decimal(new int[] { 72, 0, 0, 0 });
            this.numIntervalHours.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numIntervalHours.Name = "numIntervalHours";
            this.numIntervalHours.Size = new System.Drawing.Size(137, 30);
            this.numIntervalHours.TabIndex = 5;
            this.numIntervalHours.Value = new decimal(new int[] { 24, 0, 0, 0 });
            // 
            // lblInterval
            // 
            this.lblInterval.AutoSize = true;
            this.lblInterval.Location = new System.Drawing.Point(797, 148);
            this.lblInterval.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblInterval.Name = "lblInterval";
            this.lblInterval.Size = new System.Drawing.Size(134, 25);
            this.lblInterval.TabIndex = 4;
            this.lblInterval.Text = "التكرار الزمني كل:";
            // 
            // chkAutoBackup
            // 
            this.chkAutoBackup.AutoSize = true;
            this.chkAutoBackup.Location = new System.Drawing.Point(609, 98);
            this.chkAutoBackup.Margin = new System.Windows.Forms.Padding(5);
            this.chkAutoBackup.Name = "chkAutoBackup";
            this.chkAutoBackup.Size = new System.Drawing.Size(281, 29);
            this.chkAutoBackup.TabIndex = 3;
            this.chkAutoBackup.Text = "تفعيل النسخ الاحتياطي التلقائي الدوري";
            this.chkAutoBackup.UseVisualStyleBackColor = true;
            // 
            // btnBrowse
            // 
            this.btnBrowse.Location = new System.Drawing.Point(26, 40);
            this.btnBrowse.Margin = new System.Windows.Forms.Padding(5);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(146, 44);
            this.btnBrowse.TabIndex = 2;
            this.btnBrowse.Text = "استعراض...";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.BtnBrowse_Click);
            // 
            // txt_BackupPath
            // 
            this.txt_BackupPath.Location = new System.Drawing.Point(189, 43);
            this.txt_BackupPath.Margin = new System.Windows.Forms.Padding(5);
            this.txt_BackupPath.Name = "txt_BackupPath";
            this.txt_BackupPath.ReadOnly = true;
            this.txt_BackupPath.Size = new System.Drawing.Size(666, 30);
            this.txt_BackupPath.TabIndex = 1;
            // 
            // lblPath
            // 
            this.lblPath.AutoSize = true;
            this.lblPath.Location = new System.Drawing.Point(874, 48);
            this.lblPath.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblPath.Name = "lblPath";
            this.lblPath.Size = new System.Drawing.Size(108, 25);
            this.lblPath.TabIndex = 0;
            this.lblPath.Text = "المسار المحلي:";
            // 
            // grpCloud
            // 
            this.grpCloud.Controls.Add(this.btnBrowseCloud);
            this.grpCloud.Controls.Add(this.txt_CloudPath);
            this.grpCloud.Controls.Add(this.lblCloudPath);
            this.grpCloud.Controls.Add(this.chkCloudBackup);
            this.grpCloud.Location = new System.Drawing.Point(14, 272);
            this.grpCloud.Margin = new System.Windows.Forms.Padding(5);
            this.grpCloud.Name = "grpCloud";
            this.grpCloud.Padding = new System.Windows.Forms.Padding(5);
            this.grpCloud.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpCloud.Size = new System.Drawing.Size(1036, 165);
            this.grpCloud.TabIndex = 1;
            this.grpCloud.TabStop = false;
            this.grpCloud.Text = "المزامنة السحابية / الشبكية (Google Drive / OneDrive / Network)";
            // 
            // btnBrowseCloud
            // 
            this.btnBrowseCloud.Location = new System.Drawing.Point(26, 95);
            this.btnBrowseCloud.Margin = new System.Windows.Forms.Padding(5);
            this.btnBrowseCloud.Name = "btnBrowseCloud";
            this.btnBrowseCloud.Size = new System.Drawing.Size(146, 44);
            this.btnBrowseCloud.TabIndex = 3;
            this.btnBrowseCloud.Text = "استعراض...";
            this.btnBrowseCloud.UseVisualStyleBackColor = true;
            this.btnBrowseCloud.Click += new System.EventHandler(this.BtnBrowseCloud_Click);
            // 
            // txt_CloudPath
            // 
            this.txt_CloudPath.Location = new System.Drawing.Point(189, 98);
            this.txt_CloudPath.Margin = new System.Windows.Forms.Padding(5);
            this.txt_CloudPath.Name = "txt_CloudPath";
            this.txt_CloudPath.ReadOnly = true;
            this.txt_CloudPath.Size = new System.Drawing.Size(666, 30);
            this.txt_CloudPath.TabIndex = 2;
            // 
            // lblCloudPath
            // 
            this.lblCloudPath.AutoSize = true;
            this.lblCloudPath.Location = new System.Drawing.Point(874, 102);
            this.lblCloudPath.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblCloudPath.Name = "lblCloudPath";
            this.lblCloudPath.Size = new System.Drawing.Size(105, 25);
            this.lblCloudPath.TabIndex = 1;
            this.lblCloudPath.Text = "مسار السحابة:";
            // 
            // chkCloudBackup
            // 
            this.chkCloudBackup.AutoSize = true;
            this.chkCloudBackup.Location = new System.Drawing.Point(531, 44);
            this.chkCloudBackup.Margin = new System.Windows.Forms.Padding(5);
            this.chkCloudBackup.Name = "chkCloudBackup";
            this.chkCloudBackup.Size = new System.Drawing.Size(363, 29);
            this.chkCloudBackup.TabIndex = 0;
            this.chkCloudBackup.Text = "تفعيل مزامنة نسخة إضافية إلى مسار سحابي/شبكي";
            this.chkCloudBackup.UseVisualStyleBackColor = true;
            this.chkCloudBackup.CheckedChanged += new System.EventHandler(this.ChkCloudBackup_CheckedChanged);
            // 
            // grpStatus
            // 
            this.grpStatus.Controls.Add(this.lblLastBackup);
            this.grpStatus.Controls.Add(this.btnBackupNow);
            this.grpStatus.Location = new System.Drawing.Point(14, 448);
            this.grpStatus.Margin = new System.Windows.Forms.Padding(5);
            this.grpStatus.Name = "grpStatus";
            this.grpStatus.Padding = new System.Windows.Forms.Padding(5);
            this.grpStatus.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpStatus.Size = new System.Drawing.Size(1036, 112);
            this.grpStatus.TabIndex = 2;
            this.grpStatus.TabStop = false;
            this.grpStatus.Text = "الحالة والتشغيل المباشر";
            // 
            // lblLastBackup
            // 
            this.lblLastBackup.AutoSize = true;
            this.lblLastBackup.Location = new System.Drawing.Point(360, 48);
            this.lblLastBackup.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblLastBackup.Name = "lblLastBackup";
            this.lblLastBackup.Size = new System.Drawing.Size(262, 22);
            this.lblLastBackup.TabIndex = 0;
            this.lblLastBackup.Text = "آخر عملية نسخ: لا يوجد بيانات";
            // 
            // btnBackupNow
            // 
            this.btnBackupNow.Location = new System.Drawing.Point(26, 32);
            this.btnBackupNow.Margin = new System.Windows.Forms.Padding(5);
            this.btnBackupNow.Name = "btnBackupNow";
            this.btnBackupNow.Size = new System.Drawing.Size(283, 56);
            this.btnBackupNow.TabIndex = 1;
            this.btnBackupNow.Text = "أخذ نسخة يدوية فوراً";
            this.btnBackupNow.UseVisualStyleBackColor = true;
            this.btnBackupNow.Click += new System.EventHandler(this.BtnBackupNow_Click);
            // 
            // tabRestore
            // 
            this.tabRestore.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.tabRestore.Controls.Add(this.tlpRestore);
            this.tabRestore.Location = new System.Drawing.Point(4, 34);
            this.tabRestore.Name = "tabRestore";
            this.tabRestore.Padding = new System.Windows.Forms.Padding(8);
            this.tabRestore.Size = new System.Drawing.Size(1086, 588);
            this.tabRestore.TabIndex = 1;
            this.tabRestore.Text = "فحص واختبار الاستعادة";
            // 
            // tlpRestore
            // 
            this.tlpRestore.ColumnCount = 1;
            this.tlpRestore.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRestore.Controls.Add(this.lblRestoreBanner, 0, 0);
            this.tlpRestore.Controls.Add(this.flpRestoreActions, 0, 1);
            this.tlpRestore.Controls.Add(this.lblSelectedBackup, 0, 2);
            this.tlpRestore.Controls.Add(this.dgvBackups, 0, 3);
            this.tlpRestore.Controls.Add(this.grpRestoreLog, 0, 4);
            this.tlpRestore.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRestore.Location = new System.Drawing.Point(8, 8);
            this.tlpRestore.Name = "tlpRestore";
            this.tlpRestore.RowCount = 5;
            this.tlpRestore.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpRestore.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRestore.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRestore.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.tlpRestore.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tlpRestore.Size = new System.Drawing.Size(1070, 572);
            this.tlpRestore.TabIndex = 0;
            // 
            // lblRestoreBanner
            // 
            this.lblRestoreBanner.BackColor = System.Drawing.Color.FromArgb(26, 58, 95);
            this.lblRestoreBanner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRestoreBanner.ForeColor = System.Drawing.Color.White;
            this.lblRestoreBanner.Location = new System.Drawing.Point(3, 0);
            this.lblRestoreBanner.Margin = new System.Windows.Forms.Padding(3, 0, 3, 6);
            this.lblRestoreBanner.Name = "lblRestoreBanner";
            this.lblRestoreBanner.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblRestoreBanner.Size = new System.Drawing.Size(1064, 36);
            this.lblRestoreBanner.TabIndex = 0;
            this.lblRestoreBanner.Tag = "THEME_IGNORE";
            this.lblRestoreBanner.Text = "وضع الأمان: اختبار الاستعادة يتم على قاعدة مؤقتة مستقلة (*_RestoreTest) ولا يمس قاعدة البيانات النشطة إطلاقاً.";
            this.lblRestoreBanner.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flpRestoreActions
            // 
            this.flpRestoreActions.AutoSize = true;
            this.flpRestoreActions.Controls.Add(this.btnRefreshBackups);
            this.flpRestoreActions.Controls.Add(this.btnBrowseBackupFile);
            this.flpRestoreActions.Controls.Add(this.btnVerifyBackup);
            this.flpRestoreActions.Controls.Add(this.btnTestRestore);
            this.flpRestoreActions.Controls.Add(this.btnDropTestDb);
            this.flpRestoreActions.Controls.Add(this.btnLiveRestore);
            this.flpRestoreActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpRestoreActions.Location = new System.Drawing.Point(3, 45);
            this.flpRestoreActions.Margin = new System.Windows.Forms.Padding(3, 3, 3, 4);
            this.flpRestoreActions.Name = "flpRestoreActions";
            this.flpRestoreActions.Size = new System.Drawing.Size(1064, 46);
            this.flpRestoreActions.TabIndex = 1;
            this.flpRestoreActions.WrapContents = true;
            // 
            // btnRefreshBackups
            // 
            this.btnRefreshBackups.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnRefreshBackups.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefreshBackups.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshBackups.ForeColor = System.Drawing.Color.White;
            this.btnRefreshBackups.Margin = new System.Windows.Forms.Padding(3, 3, 6, 3);
            this.btnRefreshBackups.Name = "btnRefreshBackups";
            this.btnRefreshBackups.Size = new System.Drawing.Size(140, 38);
            this.btnRefreshBackups.TabIndex = 0;
            this.btnRefreshBackups.Tag = "THEME_IGNORE";
            this.btnRefreshBackups.Text = "تحديث القائمة";
            this.btnRefreshBackups.UseVisualStyleBackColor = false;
            this.btnRefreshBackups.Click += new System.EventHandler(this.BtnRefreshBackups_Click);
            // 
            // btnBrowseBackupFile
            // 
            this.btnBrowseBackupFile.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.btnBrowseBackupFile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrowseBackupFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowseBackupFile.ForeColor = System.Drawing.Color.White;
            this.btnBrowseBackupFile.Margin = new System.Windows.Forms.Padding(3, 3, 6, 3);
            this.btnBrowseBackupFile.Name = "btnBrowseBackupFile";
            this.btnBrowseBackupFile.Size = new System.Drawing.Size(185, 38);
            this.btnBrowseBackupFile.TabIndex = 1;
            this.btnBrowseBackupFile.Tag = "THEME_IGNORE";
            this.btnBrowseBackupFile.Text = "اختيار ملف .bak آخر...";
            this.btnBrowseBackupFile.UseVisualStyleBackColor = false;
            this.btnBrowseBackupFile.Click += new System.EventHandler(this.BtnBrowseBackupFile_Click);
            // 
            // btnVerifyBackup
            // 
            this.btnVerifyBackup.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.btnVerifyBackup.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVerifyBackup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerifyBackup.ForeColor = System.Drawing.Color.White;
            this.btnVerifyBackup.Margin = new System.Windows.Forms.Padding(3, 3, 6, 3);
            this.btnVerifyBackup.Name = "btnVerifyBackup";
            this.btnVerifyBackup.Size = new System.Drawing.Size(215, 38);
            this.btnVerifyBackup.TabIndex = 2;
            this.btnVerifyBackup.Tag = "THEME_IGNORE";
            this.btnVerifyBackup.Text = "فحص السلامة (VERIFYONLY)";
            this.btnVerifyBackup.UseVisualStyleBackColor = false;
            this.btnVerifyBackup.Click += new System.EventHandler(this.BtnVerifyBackup_Click);
            // 
            // btnTestRestore
            // 
            this.btnTestRestore.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnTestRestore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTestRestore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTestRestore.ForeColor = System.Drawing.Color.White;
            this.btnTestRestore.Margin = new System.Windows.Forms.Padding(3, 3, 6, 3);
            this.btnTestRestore.Name = "btnTestRestore";
            this.btnTestRestore.Size = new System.Drawing.Size(225, 38);
            this.btnTestRestore.TabIndex = 3;
            this.btnTestRestore.Tag = "THEME_IGNORE";
            this.btnTestRestore.Text = "اختبار الاستعادة (قاعدة مؤقتة)";
            this.btnTestRestore.UseVisualStyleBackColor = false;
            this.btnTestRestore.Click += new System.EventHandler(this.BtnTestRestore_Click);
            // 
            // btnDropTestDb
            // 
            this.btnDropTestDb.BackColor = System.Drawing.Color.FromArgb(211, 84, 0);
            this.btnDropTestDb.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDropTestDb.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDropTestDb.ForeColor = System.Drawing.Color.White;
            this.btnDropTestDb.Margin = new System.Windows.Forms.Padding(3, 3, 6, 3);
            this.btnDropTestDb.Name = "btnDropTestDb";
            this.btnDropTestDb.Size = new System.Drawing.Size(175, 38);
            this.btnDropTestDb.TabIndex = 4;
            this.btnDropTestDb.Tag = "THEME_IGNORE";
            this.btnDropTestDb.Text = "حذف قاعدة الاختبار";
            this.btnDropTestDb.UseVisualStyleBackColor = false;
            this.btnDropTestDb.Click += new System.EventHandler(this.BtnDropTestDb_Click);
            // 
            // btnLiveRestore
            // 
            this.btnLiveRestore.BackColor = System.Drawing.Color.FromArgb(146, 43, 33);
            this.btnLiveRestore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLiveRestore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLiveRestore.ForeColor = System.Drawing.Color.White;
            this.btnLiveRestore.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.btnLiveRestore.Name = "btnLiveRestore";
            this.btnLiveRestore.Size = new System.Drawing.Size(245, 38);
            this.btnLiveRestore.TabIndex = 5;
            this.btnLiveRestore.Tag = "THEME_IGNORE";
            this.btnLiveRestore.Text = "استعادة فعلية (كلمة سر المصنّع)";
            this.btnLiveRestore.UseVisualStyleBackColor = false;
            this.btnLiveRestore.Click += new System.EventHandler(this.BtnLiveRestore_Click);
            // 
            // lblSelectedBackup
            // 
            this.lblSelectedBackup.AutoSize = true;
            this.lblSelectedBackup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSelectedBackup.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblSelectedBackup.Location = new System.Drawing.Point(3, 98);
            this.lblSelectedBackup.Margin = new System.Windows.Forms.Padding(3, 3, 3, 6);
            this.lblSelectedBackup.Name = "lblSelectedBackup";
            this.lblSelectedBackup.Size = new System.Drawing.Size(1064, 24);
            this.lblSelectedBackup.TabIndex = 2;
            this.lblSelectedBackup.Text = "الملف المختار: —";
            this.lblSelectedBackup.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            headerStyle.BackColor = System.Drawing.Color.FromArgb(41, 79, 122);
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvBackups.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvBackups.ColumnHeadersHeight = 36;
            this.dgvBackups.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colBackupFileName,
            this.colBackupSource,
            this.colBackupSizeMB,
            this.colBackupDate,
            this.colBackupFullPath});
            this.dgvBackups.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBackups.EnableHeadersVisualStyles = false;
            this.dgvBackups.Location = new System.Drawing.Point(3, 131);
            this.dgvBackups.Margin = new System.Windows.Forms.Padding(3, 3, 3, 6);
            this.dgvBackups.MultiSelect = false;
            this.dgvBackups.Name = "dgvBackups";
            this.dgvBackups.ReadOnly = true;
            this.dgvBackups.RowHeadersVisible = false;
            this.dgvBackups.RowTemplate.Height = 30;
            this.dgvBackups.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBackups.Size = new System.Drawing.Size(1064, 267);
            this.dgvBackups.TabIndex = 3;
            this.dgvBackups.SelectionChanged += new System.EventHandler(this.DgvBackups_SelectionChanged);
            // 
            // colBackupFileName
            // 
            this.colBackupFileName.DataPropertyName = "FileName";
            this.colBackupFileName.FillWeight = 240F;
            this.colBackupFileName.HeaderText = "اسم الملف";
            this.colBackupFileName.MinimumWidth = 280;
            this.colBackupFileName.Name = "colBackupFileName";
            this.colBackupFileName.ReadOnly = true;
            // 
            // colBackupSource
            // 
            this.colBackupSource.DataPropertyName = "SourceLabel";
            this.colBackupSource.FillWeight = 55F;
            this.colBackupSource.HeaderText = "المصدر";
            this.colBackupSource.MinimumWidth = 70;
            this.colBackupSource.Name = "colBackupSource";
            this.colBackupSource.ReadOnly = true;
            // 
            // colBackupSizeMB
            // 
            this.colBackupSizeMB.DataPropertyName = "SizeMB";
            this.colBackupSizeMB.FillWeight = 65F;
            this.colBackupSizeMB.HeaderText = "الحجم (MB)";
            this.colBackupSizeMB.MinimumWidth = 80;
            this.colBackupSizeMB.Name = "colBackupSizeMB";
            this.colBackupSizeMB.ReadOnly = true;
            // 
            // colBackupDate
            // 
            this.colBackupDate.DataPropertyName = "LastWriteTime";
            this.colBackupDate.FillWeight = 95F;
            this.colBackupDate.HeaderText = "تاريخ النسخة";
            this.colBackupDate.MinimumWidth = 120;
            this.colBackupDate.Name = "colBackupDate";
            this.colBackupDate.ReadOnly = true;
            // 
            // colBackupFullPath
            // 
            this.colBackupFullPath.DataPropertyName = "FullPath";
            this.colBackupFullPath.FillWeight = 135F;
            this.colBackupFullPath.HeaderText = "المسار الكامل";
            this.colBackupFullPath.MinimumWidth = 180;
            this.colBackupFullPath.Name = "colBackupFullPath";
            this.colBackupFullPath.ReadOnly = true;
            // 
            // grpRestoreLog
            // 
            this.grpRestoreLog.Controls.Add(this.txtRestoreLog);
            this.grpRestoreLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpRestoreLog.Location = new System.Drawing.Point(3, 407);
            this.grpRestoreLog.Name = "grpRestoreLog";
            this.grpRestoreLog.Padding = new System.Windows.Forms.Padding(8);
            this.grpRestoreLog.Size = new System.Drawing.Size(1064, 162);
            this.grpRestoreLog.TabIndex = 4;
            this.grpRestoreLog.TabStop = false;
            this.grpRestoreLog.Text = "سجل الفحص والاستعادة (الاستعادة الفعلية تتطلب SuperAdmin + كلمة سر الشركة المصنّعة + نسخة أمان إلزامية)";
            // 
            // txtRestoreLog
            // 
            this.txtRestoreLog.BackColor = System.Drawing.Color.White;
            this.txtRestoreLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRestoreLog.Location = new System.Drawing.Point(8, 28);
            this.txtRestoreLog.Multiline = true;
            this.txtRestoreLog.Name = "txtRestoreLog";
            this.txtRestoreLog.ReadOnly = true;
            this.txtRestoreLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRestoreLog.Size = new System.Drawing.Size(1048, 126);
            this.txtRestoreLog.TabIndex = 0;
            // 
            // FrmBackupSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1120, 720);
            this.Controls.Add(this.tlpRoot);
            this.Margin = new System.Windows.Forms.Padding(5);
            this.MinimumSize = new System.Drawing.Size(960, 620);
            this.Name = "FrmBackupSettings";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "النسخ الاحتياطي وفحص واختبار الاستعادة";
            this.tlpRoot.ResumeLayout(false);
            this.tabMain.ResumeLayout(false);
            this.tabBackup.ResumeLayout(false);
            this.pnlBackupScroll.ResumeLayout(false);
            this.grpBackupConfig.ResumeLayout(false);
            this.grpBackupConfig.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxFiles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numIntervalHours)).EndInit();
            this.grpCloud.ResumeLayout(false);
            this.grpCloud.PerformLayout();
            this.grpStatus.ResumeLayout(false);
            this.grpStatus.PerformLayout();
            this.tabRestore.ResumeLayout(false);
            this.tlpRestore.ResumeLayout(false);
            this.tlpRestore.PerformLayout();
            this.flpRestoreActions.ResumeLayout(false);
            this.flpRestoreActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBackups)).EndInit();
            this.grpRestoreLog.ResumeLayout(false);
            this.grpRestoreLog.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabBackup;
        private System.Windows.Forms.Panel pnlBackupScroll;
        private System.Windows.Forms.GroupBox grpBackupConfig;
        private System.Windows.Forms.Label lblPath;
        private System.Windows.Forms.TextBox txt_BackupPath;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.CheckBox chkAutoBackup;
        private System.Windows.Forms.Label lblInterval;
        private System.Windows.Forms.NumericUpDown numIntervalHours;
        private System.Windows.Forms.Label lblHoursUnit;
        private System.Windows.Forms.Label lblFiles;
        private System.Windows.Forms.NumericUpDown numMaxFiles;
        private System.Windows.Forms.Label lblFilesUnit;
        private System.Windows.Forms.GroupBox grpCloud;
        private System.Windows.Forms.CheckBox chkCloudBackup;
        private System.Windows.Forms.Label lblCloudPath;
        private System.Windows.Forms.TextBox txt_CloudPath;
        private System.Windows.Forms.Button btnBrowseCloud;
        private System.Windows.Forms.GroupBox grpStatus;
        private System.Windows.Forms.Label lblLastBackup;
        private System.Windows.Forms.Button btnBackupNow;
        private System.Windows.Forms.TabPage tabRestore;
        private System.Windows.Forms.TableLayoutPanel tlpRestore;
        private System.Windows.Forms.Label lblRestoreBanner;
        private System.Windows.Forms.FlowLayoutPanel flpRestoreActions;
        private System.Windows.Forms.Button btnRefreshBackups;
        private System.Windows.Forms.Button btnBrowseBackupFile;
        private System.Windows.Forms.Button btnVerifyBackup;
        private System.Windows.Forms.Button btnTestRestore;
        private System.Windows.Forms.Button btnDropTestDb;
        private System.Windows.Forms.Button btnLiveRestore;
        private System.Windows.Forms.Label lblSelectedBackup;
        private System.Windows.Forms.DataGridView dgvBackups;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBackupFileName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBackupSource;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBackupSizeMB;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBackupDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBackupFullPath;
        private System.Windows.Forms.GroupBox grpRestoreLog;
        private System.Windows.Forms.TextBox txtRestoreLog;
        private AlRowad_ERP.Controls.AlRowadSettingsToolBar settingsToolBar;
    }
}