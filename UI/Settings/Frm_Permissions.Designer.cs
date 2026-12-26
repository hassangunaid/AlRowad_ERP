namespace AlRowad_ERP.UI.Settings
{
    partial class Frm_Permissions
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.settingsToolBar = new AlRowad_ERP.Controls.AlRowadSettingsToolBar();
            this.lblHeaderBanner = new System.Windows.Forms.Label();
            this.flpToolbarActions = new System.Windows.Forms.FlowLayoutPanel();
            this.lblUser = new System.Windows.Forms.Label();
            this.cmbUsers = new System.Windows.Forms.ComboBox();
            this.btnSyncScreens = new System.Windows.Forms.Button();
            this.btnGrantAll = new System.Windows.Forms.Button();
            this.btnClearAll = new System.Windows.Forms.Button();
            this.lblSuperAdminNote = new System.Windows.Forms.Label();
            this.dgvPermissions = new System.Windows.Forms.DataGridView();
            this.colModuleName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDisplayName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPermissionCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCanView = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colCanAdd = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colCanEdit = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colCanDelete = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colCanPrint = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.tlpRoot.SuspendLayout();
            this.flpToolbarActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPermissions)).BeginInit();
            this.SuspendLayout();
            // 
            // tlpRoot
            // 
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.settingsToolBar, 0, 0);
            this.tlpRoot.Controls.Add(this.lblHeaderBanner, 0, 1);
            this.tlpRoot.Controls.Add(this.flpToolbarActions, 0, 2);
            this.tlpRoot.Controls.Add(this.lblSuperAdminNote, 0, 3);
            this.tlpRoot.Controls.Add(this.dgvPermissions, 0, 4);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Location = new System.Drawing.Point(0, 0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Padding = new System.Windows.Forms.Padding(10);
            this.tlpRoot.RowCount = 5;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Size = new System.Drawing.Size(1100, 640);
            this.tlpRoot.TabIndex = 0;
            // 
            // settingsToolBar
            // 
            this.settingsToolBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsToolBar.Location = new System.Drawing.Point(13, 13);
            this.settingsToolBar.Margin = new System.Windows.Forms.Padding(3, 3, 3, 6);
            this.settingsToolBar.Name = "settingsToolBar";
            this.settingsToolBar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.settingsToolBar.Size = new System.Drawing.Size(1074, 59);
            this.settingsToolBar.TabIndex = 0;
            // 
            // lblHeaderBanner
            // 
            this.lblHeaderBanner.BackColor = System.Drawing.Color.FromArgb(26, 58, 95);
            this.lblHeaderBanner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHeaderBanner.ForeColor = System.Drawing.Color.White;
            this.lblHeaderBanner.Location = new System.Drawing.Point(13, 78);
            this.lblHeaderBanner.Margin = new System.Windows.Forms.Padding(3, 0, 3, 6);
            this.lblHeaderBanner.Name = "lblHeaderBanner";
            this.lblHeaderBanner.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblHeaderBanner.Size = new System.Drawing.Size(1074, 34);
            this.lblHeaderBanner.TabIndex = 1;
            this.lblHeaderBanner.Tag = "THEME_IGNORE";
            this.lblHeaderBanner.Text = "إدارة صلاحيات المستخدمين مع اكتشاف ومزامنة تلقائية لأي شاشة جديدة في النظام";
            this.lblHeaderBanner.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flpToolbarActions
            // 
            this.flpToolbarActions.AutoSize = true;
            this.flpToolbarActions.Controls.Add(this.lblUser);
            this.flpToolbarActions.Controls.Add(this.cmbUsers);
            this.flpToolbarActions.Controls.Add(this.btnSyncScreens);
            this.flpToolbarActions.Controls.Add(this.btnGrantAll);
            this.flpToolbarActions.Controls.Add(this.btnClearAll);
            this.flpToolbarActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpToolbarActions.Location = new System.Drawing.Point(13, 121);
            this.flpToolbarActions.Margin = new System.Windows.Forms.Padding(3, 3, 3, 6);
            this.flpToolbarActions.Name = "flpToolbarActions";
            this.flpToolbarActions.Padding = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.flpToolbarActions.Size = new System.Drawing.Size(1074, 48);
            this.flpToolbarActions.TabIndex = 2;
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Margin = new System.Windows.Forms.Padding(4, 10, 6, 4);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(80, 22);
            this.lblUser.TabIndex = 0;
            this.lblUser.Text = "المستخدم:";
            // 
            // cmbUsers
            // 
            this.cmbUsers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUsers.FormattingEnabled = true;
            this.cmbUsers.Margin = new System.Windows.Forms.Padding(4, 6, 12, 4);
            this.cmbUsers.Name = "cmbUsers";
            this.cmbUsers.Size = new System.Drawing.Size(280, 30);
            this.cmbUsers.TabIndex = 1;
            this.cmbUsers.SelectedIndexChanged += new System.EventHandler(this.CmbUsers_SelectedIndexChanged);
            // 
            // btnSyncScreens
            // 
            this.btnSyncScreens.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.btnSyncScreens.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSyncScreens.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSyncScreens.ForeColor = System.Drawing.Color.White;
            this.btnSyncScreens.Margin = new System.Windows.Forms.Padding(4, 3, 8, 3);
            this.btnSyncScreens.Name = "btnSyncScreens";
            this.btnSyncScreens.Size = new System.Drawing.Size(205, 36);
            this.btnSyncScreens.TabIndex = 2;
            this.btnSyncScreens.Tag = "THEME_IGNORE";
            this.btnSyncScreens.Text = "مزامنة الشاشات تلقائياً";
            this.btnSyncScreens.UseVisualStyleBackColor = false;
            this.btnSyncScreens.Click += new System.EventHandler(this.BtnSyncScreens_Click);
            // 
            // btnGrantAll
            // 
            this.btnGrantAll.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnGrantAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGrantAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGrantAll.ForeColor = System.Drawing.Color.White;
            this.btnGrantAll.Margin = new System.Windows.Forms.Padding(4, 3, 6, 3);
            this.btnGrantAll.Name = "btnGrantAll";
            this.btnGrantAll.Size = new System.Drawing.Size(120, 36);
            this.btnGrantAll.TabIndex = 3;
            this.btnGrantAll.Tag = "THEME_IGNORE";
            this.btnGrantAll.Text = "تحديد الكل";
            this.btnGrantAll.UseVisualStyleBackColor = false;
            this.btnGrantAll.Click += new System.EventHandler(this.BtnGrantAll_Click);
            // 
            // btnClearAll
            // 
            this.btnClearAll.BackColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.btnClearAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearAll.ForeColor = System.Drawing.Color.White;
            this.btnClearAll.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.Size = new System.Drawing.Size(120, 36);
            this.btnClearAll.TabIndex = 4;
            this.btnClearAll.Tag = "THEME_IGNORE";
            this.btnClearAll.Text = "إلغاء الكل";
            this.btnClearAll.UseVisualStyleBackColor = false;
            this.btnClearAll.Click += new System.EventHandler(this.BtnClearAll_Click);
            // 
            // lblSuperAdminNote
            // 
            this.lblSuperAdminNote.BackColor = System.Drawing.Color.FromArgb(212, 239, 223);
            this.lblSuperAdminNote.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSuperAdminNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSuperAdminNote.ForeColor = System.Drawing.Color.FromArgb(20, 90, 50);
            this.lblSuperAdminNote.Location = new System.Drawing.Point(13, 178);
            this.lblSuperAdminNote.Margin = new System.Windows.Forms.Padding(3, 0, 3, 6);
            this.lblSuperAdminNote.MinimumSize = new System.Drawing.Size(0, 32);
            this.lblSuperAdminNote.Name = "lblSuperAdminNote";
            this.lblSuperAdminNote.Size = new System.Drawing.Size(1074, 32);
            this.lblSuperAdminNote.TabIndex = 3;
            this.lblSuperAdminNote.Tag = "THEME_IGNORE";
            this.lblSuperAdminNote.Text = "ملاحظة: مدير النظام الكامل (SuperAdmin) يملك جميع الصلاحيات تلقائياً دائماً.";
            this.lblSuperAdminNote.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSuperAdminNote.Visible = false;
            // 
            // dgvPermissions
            // 
            this.dgvPermissions.AllowUserToAddRows = false;
            this.dgvPermissions.AllowUserToDeleteRows = false;
            this.dgvPermissions.AllowUserToResizeRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(247, 250, 253);
            this.dgvPermissions.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvPermissions.AutoGenerateColumns = false;
            this.dgvPermissions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPermissions.BackgroundColor = System.Drawing.Color.White;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(41, 79, 122);
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvPermissions.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvPermissions.ColumnHeadersHeight = 38;
            this.dgvPermissions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colModuleName,
            this.colDisplayName,
            this.colPermissionCode,
            this.colCanView,
            this.colCanAdd,
            this.colCanEdit,
            this.colCanDelete,
            this.colCanPrint});
            this.dgvPermissions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPermissions.EnableHeadersVisualStyles = false;
            this.dgvPermissions.Location = new System.Drawing.Point(13, 219);
            this.dgvPermissions.Margin = new System.Windows.Forms.Padding(3);
            this.dgvPermissions.MultiSelect = false;
            this.dgvPermissions.Name = "dgvPermissions";
            this.dgvPermissions.RowHeadersVisible = false;
            this.dgvPermissions.RowTemplate.Height = 32;
            this.dgvPermissions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPermissions.Size = new System.Drawing.Size(1074, 408);
            this.dgvPermissions.TabIndex = 4;
            // 
            // colModuleName
            // 
            this.colModuleName.DataPropertyName = "ModuleName";
            this.colModuleName.FillWeight = 110F;
            this.colModuleName.HeaderText = "الإدارة / الوحدة";
            this.colModuleName.MinimumWidth = 100;
            this.colModuleName.Name = "colModuleName";
            this.colModuleName.ReadOnly = true;
            // 
            // colDisplayName
            // 
            this.colDisplayName.DataPropertyName = "DisplayName";
            this.colDisplayName.FillWeight = 140F;
            this.colDisplayName.HeaderText = "اسم الشاشة";
            this.colDisplayName.MinimumWidth = 130;
            this.colDisplayName.Name = "colDisplayName";
            this.colDisplayName.ReadOnly = true;
            // 
            // colPermissionCode
            // 
            this.colPermissionCode.DataPropertyName = "PermissionCode";
            this.colPermissionCode.FillWeight = 110F;
            this.colPermissionCode.HeaderText = "المعرّف البرمجي";
            this.colPermissionCode.MinimumWidth = 100;
            this.colPermissionCode.Name = "colPermissionCode";
            this.colPermissionCode.ReadOnly = true;
            // 
            // colCanView
            // 
            this.colCanView.DataPropertyName = "CanView";
            this.colCanView.FillWeight = 55F;
            this.colCanView.HeaderText = "عرض";
            this.colCanView.MinimumWidth = 55;
            this.colCanView.Name = "colCanView";
            // 
            // colCanAdd
            // 
            this.colCanAdd.DataPropertyName = "CanAdd";
            this.colCanAdd.FillWeight = 55F;
            this.colCanAdd.HeaderText = "إضافة";
            this.colCanAdd.MinimumWidth = 55;
            this.colCanAdd.Name = "colCanAdd";
            // 
            // colCanEdit
            // 
            this.colCanEdit.DataPropertyName = "CanEdit";
            this.colCanEdit.FillWeight = 55F;
            this.colCanEdit.HeaderText = "تعديل";
            this.colCanEdit.MinimumWidth = 55;
            this.colCanEdit.Name = "colCanEdit";
            // 
            // colCanDelete
            // 
            this.colCanDelete.DataPropertyName = "CanDelete";
            this.colCanDelete.FillWeight = 55F;
            this.colCanDelete.HeaderText = "حذف";
            this.colCanDelete.MinimumWidth = 55;
            this.colCanDelete.Name = "colCanDelete";
            // 
            // colCanPrint
            // 
            this.colCanPrint.DataPropertyName = "CanPrint";
            this.colCanPrint.FillWeight = 55F;
            this.colCanPrint.HeaderText = "طباعة";
            this.colCanPrint.MinimumWidth = 55;
            this.colCanPrint.Name = "colCanPrint";
            // 
            // Frm_Permissions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Controls.Add(this.tlpRoot);
            this.MinimumSize = new System.Drawing.Size(960, 560);
            this.Name = "Frm_Permissions";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "إدارة صلاحيات المستخدمين";
            this.tlpRoot.ResumeLayout(false);
            this.tlpRoot.PerformLayout();
            this.flpToolbarActions.ResumeLayout(false);
            this.flpToolbarActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPermissions)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private AlRowad_ERP.Controls.AlRowadSettingsToolBar settingsToolBar;
        private System.Windows.Forms.Label lblHeaderBanner;
        private System.Windows.Forms.FlowLayoutPanel flpToolbarActions;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.ComboBox cmbUsers;
        private System.Windows.Forms.Button btnSyncScreens;
        private System.Windows.Forms.Button btnGrantAll;
        private System.Windows.Forms.Button btnClearAll;
        private System.Windows.Forms.Label lblSuperAdminNote;
        private System.Windows.Forms.DataGridView dgvPermissions;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModuleName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDisplayName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPermissionCode;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colCanView;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colCanAdd;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colCanEdit;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colCanDelete;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colCanPrint;
    }
}
