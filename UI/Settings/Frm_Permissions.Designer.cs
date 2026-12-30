namespace AlRowad_ERP.UI.Settings
{
    partial class Frm_Permissions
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
            this.settingsToolBar = new AlRowad_ERP.Controls.AlRowadSettingsToolBar();
            this.lblHeaderBanner = new System.Windows.Forms.Label();
            this.lblUser = new System.Windows.Forms.Label();
            this.cmbUsers = new System.Windows.Forms.ComboBox();
            this.btnSyncScreens = new System.Windows.Forms.Button();
            this.btnGrantAll = new System.Windows.Forms.Button();
            this.btnClearAll = new System.Windows.Forms.Button();
            this.lblSuperAdminNote = new System.Windows.Forms.Label();
            this.tabPermissions = new System.Windows.Forms.TabControl();
            this.tpScreens = new System.Windows.Forms.TabPage();
            this.tvModules = new System.Windows.Forms.TreeView();
            this.dgvPermissions = new AlRowad_ERP.UI.Controls.AlRowadDataGridView();
            this.colModuleName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDisplayName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPermissionCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCanView = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colCanAdd = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colCanEdit = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colCanDelete = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colCanPrint = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.tpOperations = new System.Windows.Forms.TabPage();
            this.lblOpsHint = new System.Windows.Forms.Label();
            this.pnlOperations = new System.Windows.Forms.Panel();
            this.tabPermissions.SuspendLayout();
            this.tpScreens.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPermissions)).BeginInit();
            this.tpOperations.SuspendLayout();
            this.SuspendLayout();

            // settingsToolBar
            this.settingsToolBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.settingsToolBar.Location = new System.Drawing.Point(12, 8);
            this.settingsToolBar.Name = "settingsToolBar";
            this.settingsToolBar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.settingsToolBar.Size = new System.Drawing.Size(1156, 50);
            this.settingsToolBar.TabIndex = 0;

            // lblHeaderBanner
            this.lblHeaderBanner.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHeaderBanner.BackColor = System.Drawing.Color.FromArgb(26, 58, 95);
            this.lblHeaderBanner.ForeColor = System.Drawing.Color.White;
            this.lblHeaderBanner.Location = new System.Drawing.Point(12, 62);
            this.lblHeaderBanner.Name = "lblHeaderBanner";
            this.lblHeaderBanner.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblHeaderBanner.Size = new System.Drawing.Size(1156, 28);
            this.lblHeaderBanner.TabIndex = 1;
            this.lblHeaderBanner.Tag = "THEME_IGNORE";
            this.lblHeaderBanner.Text = "إدارة الصلاحيات والأمان — فصل صلاحيات الشاشات عن صلاحيات العمليات (السماح)";
            this.lblHeaderBanner.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // lblUser
            this.lblUser.Location = new System.Drawing.Point(12, 98);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(74, 24);
            this.lblUser.TabIndex = 2;
            this.lblUser.Text = "المستخدم:";
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // cmbUsers
            this.cmbUsers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUsers.FormattingEnabled = true;
            this.cmbUsers.Location = new System.Drawing.Point(90, 96);
            this.cmbUsers.Name = "cmbUsers";
            this.cmbUsers.Size = new System.Drawing.Size(260, 26);
            this.cmbUsers.TabIndex = 3;
            this.cmbUsers.SelectedIndexChanged += new System.EventHandler(this.CmbUsers_SelectedIndexChanged);

            // btnSyncScreens
            this.btnSyncScreens.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.btnSyncScreens.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSyncScreens.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSyncScreens.ForeColor = System.Drawing.Color.White;
            this.btnSyncScreens.Location = new System.Drawing.Point(362, 95);
            this.btnSyncScreens.Name = "btnSyncScreens";
            this.btnSyncScreens.Size = new System.Drawing.Size(185, 28);
            this.btnSyncScreens.TabIndex = 4;
            this.btnSyncScreens.Tag = "THEME_IGNORE";
            this.btnSyncScreens.Text = "مزامنة الشاشات تلقائياً";
            this.btnSyncScreens.UseVisualStyleBackColor = false;
            this.btnSyncScreens.Click += new System.EventHandler(this.BtnSyncScreens_Click);

            // btnGrantAll
            this.btnGrantAll.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnGrantAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGrantAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGrantAll.ForeColor = System.Drawing.Color.White;
            this.btnGrantAll.Location = new System.Drawing.Point(559, 95);
            this.btnGrantAll.Name = "btnGrantAll";
            this.btnGrantAll.Size = new System.Drawing.Size(110, 28);
            this.btnGrantAll.TabIndex = 5;
            this.btnGrantAll.Tag = "THEME_IGNORE";
            this.btnGrantAll.Text = "تحديد الكل";
            this.btnGrantAll.UseVisualStyleBackColor = false;
            this.btnGrantAll.Click += new System.EventHandler(this.BtnGrantAll_Click);

            // btnClearAll
            this.btnClearAll.BackColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.btnClearAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearAll.ForeColor = System.Drawing.Color.White;
            this.btnClearAll.Location = new System.Drawing.Point(677, 95);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.Size = new System.Drawing.Size(110, 28);
            this.btnClearAll.TabIndex = 6;
            this.btnClearAll.Tag = "THEME_IGNORE";
            this.btnClearAll.Text = "إلغاء الكل";
            this.btnClearAll.UseVisualStyleBackColor = false;
            this.btnClearAll.Click += new System.EventHandler(this.BtnClearAll_Click);

            // lblSuperAdminNote
            this.lblSuperAdminNote.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSuperAdminNote.BackColor = System.Drawing.Color.FromArgb(212, 239, 223);
            this.lblSuperAdminNote.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSuperAdminNote.ForeColor = System.Drawing.Color.FromArgb(20, 90, 50);
            this.lblSuperAdminNote.Location = new System.Drawing.Point(799, 96);
            this.lblSuperAdminNote.Name = "lblSuperAdminNote";
            this.lblSuperAdminNote.Size = new System.Drawing.Size(369, 26);
            this.lblSuperAdminNote.TabIndex = 7;
            this.lblSuperAdminNote.Tag = "THEME_IGNORE";
            this.lblSuperAdminNote.Text = "مدير النظام (SuperAdmin) يملك جميع الصلاحيات تلقائياً";
            this.lblSuperAdminNote.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSuperAdminNote.Visible = false;

            // tabPermissions
            this.tabPermissions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.tabPermissions.Controls.Add(this.tpScreens);
            this.tabPermissions.Controls.Add(this.tpOperations);
            this.tabPermissions.Location = new System.Drawing.Point(12, 132);
            this.tabPermissions.Name = "tabPermissions";
            this.tabPermissions.SelectedIndex = 0;
            this.tabPermissions.Size = new System.Drawing.Size(1156, 476);
            this.tabPermissions.TabIndex = 8;

            // tpScreens
            this.tpScreens.BackColor = System.Drawing.Color.White;
            this.tpScreens.Controls.Add(this.dgvPermissions);
            this.tpScreens.Controls.Add(this.tvModules);
            this.tpScreens.Location = new System.Drawing.Point(4, 29);
            this.tpScreens.Name = "tpScreens";
            this.tpScreens.Size = new System.Drawing.Size(1148, 443);
            this.tpScreens.TabIndex = 0;
            this.tpScreens.Text = "صلاحيات الشاشات";

            // tvModules (شجرة الأنظمة والوحدات لفلترة الشاشات على غرار الأونكس)
            this.tvModules.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.tvModules.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.tvModules.FullRowSelect = true;
            this.tvModules.HideSelection = false;
            this.tvModules.Location = new System.Drawing.Point(8, 8);
            this.tvModules.Name = "tvModules";
            this.tvModules.Size = new System.Drawing.Size(240, 427);
            this.tvModules.TabIndex = 0;
            this.tvModules.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TvModules_AfterSelect);

            // dgvPermissions
            this.dgvPermissions.AllowUserToAddRows = false;
            this.dgvPermissions.AllowUserToDeleteRows = false;
            this.dgvPermissions.AllowUserToResizeRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(247, 250, 253);
            this.dgvPermissions.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvPermissions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPermissions.AutoGenerateColumns = false;
            this.dgvPermissions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPermissions.BackgroundColor = System.Drawing.Color.White;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(41, 79, 122);
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvPermissions.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvPermissions.ColumnHeadersHeight = 34;
            this.dgvPermissions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPermissions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colModuleName,
            this.colDisplayName,
            this.colPermissionCode,
            this.colCanView,
            this.colCanAdd,
            this.colCanEdit,
            this.colCanDelete,
            this.colCanPrint});
            this.dgvPermissions.EnableHeadersVisualStyles = false;
            this.dgvPermissions.Location = new System.Drawing.Point(256, 8);
            this.dgvPermissions.MultiSelect = false;
            this.dgvPermissions.Name = "dgvPermissions";
            this.dgvPermissions.RowHeadersVisible = false;
            this.dgvPermissions.RowTemplate.Height = 26;
            this.dgvPermissions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPermissions.Size = new System.Drawing.Size(884, 427);
            this.dgvPermissions.TabIndex = 1;

            this.colModuleName.DataPropertyName = "ModuleName";
            this.colModuleName.FillWeight = 105F;
            this.colModuleName.HeaderText = "الإدارة / الوحدة";
            this.colModuleName.MinimumWidth = 95;
            this.colModuleName.Name = "colModuleName";
            this.colModuleName.ReadOnly = true;

            this.colDisplayName.DataPropertyName = "DisplayName";
            this.colDisplayName.FillWeight = 145F;
            this.colDisplayName.HeaderText = "اسم الشاشة";
            this.colDisplayName.MinimumWidth = 130;
            this.colDisplayName.Name = "colDisplayName";
            this.colDisplayName.ReadOnly = true;

            this.colPermissionCode.DataPropertyName = "PermissionCode";
            this.colPermissionCode.FillWeight = 105F;
            this.colPermissionCode.HeaderText = "المعرّف البرمجي";
            this.colPermissionCode.MinimumWidth = 95;
            this.colPermissionCode.Name = "colPermissionCode";
            this.colPermissionCode.ReadOnly = true;

            this.colCanView.DataPropertyName = "CanView";
            this.colCanView.FillWeight = 52F;
            this.colCanView.HeaderText = "عرض";
            this.colCanView.MinimumWidth = 50;
            this.colCanView.Name = "colCanView";

            this.colCanAdd.DataPropertyName = "CanAdd";
            this.colCanAdd.FillWeight = 52F;
            this.colCanAdd.HeaderText = "إضافة";
            this.colCanAdd.MinimumWidth = 50;
            this.colCanAdd.Name = "colCanAdd";

            this.colCanEdit.DataPropertyName = "CanEdit";
            this.colCanEdit.FillWeight = 52F;
            this.colCanEdit.HeaderText = "تعديل";
            this.colCanEdit.MinimumWidth = 50;
            this.colCanEdit.Name = "colCanEdit";

            this.colCanDelete.DataPropertyName = "CanDelete";
            this.colCanDelete.FillWeight = 52F;
            this.colCanDelete.HeaderText = "حذف";
            this.colCanDelete.MinimumWidth = 50;
            this.colCanDelete.Name = "colCanDelete";

            this.colCanPrint.DataPropertyName = "CanPrint";
            this.colCanPrint.FillWeight = 52F;
            this.colCanPrint.HeaderText = "طباعة";
            this.colCanPrint.MinimumWidth = 50;
            this.colCanPrint.Name = "colCanPrint";

            // tpOperations
            this.tpOperations.BackColor = System.Drawing.Color.FromArgb(250, 250, 245);
            this.tpOperations.Controls.Add(this.pnlOperations);
            this.tpOperations.Controls.Add(this.lblOpsHint);
            this.tpOperations.Location = new System.Drawing.Point(4, 29);
            this.tpOperations.Name = "tpOperations";
            this.tpOperations.Size = new System.Drawing.Size(1148, 443);
            this.tpOperations.TabIndex = 1;
            this.tpOperations.Text = "صلاحيات العمليات (السماح)";

            // lblOpsHint
            this.lblOpsHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOpsHint.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblOpsHint.Location = new System.Drawing.Point(12, 10);
            this.lblOpsHint.Name = "lblOpsHint";
            this.lblOpsHint.Size = new System.Drawing.Size(1124, 24);
            this.lblOpsHint.TabIndex = 0;
            this.lblOpsHint.Text = "صلاحيات العمليات الخاصة وسياسات السماح للمستخدم المحدد (مفصولة عن صلاحيات الشاشات):";
            this.lblOpsHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // pnlOperations
            this.pnlOperations.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlOperations.AutoScroll = true;
            this.pnlOperations.BackColor = System.Drawing.Color.White;
            this.pnlOperations.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOperations.Location = new System.Drawing.Point(12, 40);
            this.pnlOperations.Name = "pnlOperations";
            this.pnlOperations.Size = new System.Drawing.Size(1124, 393);
            this.pnlOperations.TabIndex = 1;

            // Frm_Permissions
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(1180, 620);
            this.Controls.Add(this.tabPermissions);
            this.Controls.Add(this.lblSuperAdminNote);
            this.Controls.Add(this.btnClearAll);
            this.Controls.Add(this.btnGrantAll);
            this.Controls.Add(this.btnSyncScreens);
            this.Controls.Add(this.cmbUsers);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.lblHeaderBanner);
            this.Controls.Add(this.settingsToolBar);
            this.MinimumSize = new System.Drawing.Size(1020, 540);
            this.Name = "Frm_Permissions";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "إدارة صلاحيات المستخدمين";
            this.tabPermissions.ResumeLayout(false);
            this.tpScreens.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPermissions)).EndInit();
            this.tpOperations.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private AlRowad_ERP.Controls.AlRowadSettingsToolBar settingsToolBar;
        private System.Windows.Forms.Label lblHeaderBanner;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.ComboBox cmbUsers;
        private System.Windows.Forms.Button btnSyncScreens;
        private System.Windows.Forms.Button btnGrantAll;
        private System.Windows.Forms.Button btnClearAll;
        private System.Windows.Forms.Label lblSuperAdminNote;
        private System.Windows.Forms.TabControl tabPermissions;
        private System.Windows.Forms.TabPage tpScreens;
        private System.Windows.Forms.TreeView tvModules;
        private AlRowad_ERP.UI.Controls.AlRowadDataGridView dgvPermissions;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModuleName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDisplayName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPermissionCode;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colCanView;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colCanAdd;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colCanEdit;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colCanDelete;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colCanPrint;
        private System.Windows.Forms.TabPage tpOperations;
        private System.Windows.Forms.Label lblOpsHint;
        private System.Windows.Forms.Panel pnlOperations;
    }
}
