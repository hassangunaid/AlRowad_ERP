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
            this.settingsToolBar = new AlRowad_ERP.Controls.AlRowadSettingsToolBar();
            this.lblHeaderBanner = new System.Windows.Forms.Label();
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
            ((System.ComponentModel.ISupportInitialize)(this.dgvPermissions)).BeginInit();
            this.SuspendLayout();
            // 
            // settingsToolBar
            // 
            this.settingsToolBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.settingsToolBar.Location = new System.Drawing.Point(16, 10);
            this.settingsToolBar.Margin = new System.Windows.Forms.Padding(5);
            this.settingsToolBar.Name = "settingsToolBar";
            this.settingsToolBar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.settingsToolBar.Size = new System.Drawing.Size(992, 56);
            this.settingsToolBar.TabIndex = 0;
            // 
            // lblHeaderBanner
            // 
            this.lblHeaderBanner.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHeaderBanner.BackColor = System.Drawing.Color.FromArgb(26, 58, 95);
            this.lblHeaderBanner.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderBanner.ForeColor = System.Drawing.Color.White;
            this.lblHeaderBanner.Location = new System.Drawing.Point(16, 72);
            this.lblHeaderBanner.Name = "lblHeaderBanner";
            this.lblHeaderBanner.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblHeaderBanner.Size = new System.Drawing.Size(992, 32);
            this.lblHeaderBanner.TabIndex = 1;
            this.lblHeaderBanner.Text = "إدارة صلاحيات المستخدمين مع اكتشاف ومزامنة تلقائية لأي شاشة جديدة في النظام";
            this.lblHeaderBanner.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUser.Location = new System.Drawing.Point(16, 120);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(75, 21);
            this.lblUser.TabIndex = 2;
            this.lblUser.Text = "المستخدم:";
            // 
            // cmbUsers
            // 
            this.cmbUsers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUsers.FormattingEnabled = true;
            this.cmbUsers.Location = new System.Drawing.Point(100, 116);
            this.cmbUsers.Name = "cmbUsers";
            this.cmbUsers.Size = new System.Drawing.Size(280, 29);
            this.cmbUsers.TabIndex = 3;
            this.cmbUsers.SelectedIndexChanged += new System.EventHandler(this.CmbUsers_SelectedIndexChanged);
            // 
            // btnSyncScreens
            // 
            this.btnSyncScreens.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.btnSyncScreens.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSyncScreens.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSyncScreens.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSyncScreens.ForeColor = System.Drawing.Color.White;
            this.btnSyncScreens.Location = new System.Drawing.Point(400, 114);
            this.btnSyncScreens.Name = "btnSyncScreens";
            this.btnSyncScreens.Size = new System.Drawing.Size(185, 34);
            this.btnSyncScreens.TabIndex = 4;
            this.btnSyncScreens.Text = "مزامنة الشاشات تلقائياً";
            this.btnSyncScreens.UseVisualStyleBackColor = false;
            this.btnSyncScreens.Click += new System.EventHandler(this.BtnSyncScreens_Click);
            // 
            // btnGrantAll
            // 
            this.btnGrantAll.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnGrantAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGrantAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGrantAll.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGrantAll.ForeColor = System.Drawing.Color.White;
            this.btnGrantAll.Location = new System.Drawing.Point(600, 114);
            this.btnGrantAll.Name = "btnGrantAll";
            this.btnGrantAll.Size = new System.Drawing.Size(110, 34);
            this.btnGrantAll.TabIndex = 5;
            this.btnGrantAll.Text = "تحديد الكل";
            this.btnGrantAll.UseVisualStyleBackColor = false;
            this.btnGrantAll.Click += new System.EventHandler(this.BtnGrantAll_Click);
            // 
            // btnClearAll
            // 
            this.btnClearAll.BackColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.btnClearAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearAll.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearAll.ForeColor = System.Drawing.Color.White;
            this.btnClearAll.Location = new System.Drawing.Point(720, 114);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.Size = new System.Drawing.Size(110, 34);
            this.btnClearAll.TabIndex = 6;
            this.btnClearAll.Text = "إلغاء الكل";
            this.btnClearAll.UseVisualStyleBackColor = false;
            this.btnClearAll.Click += new System.EventHandler(this.BtnClearAll_Click);
            // 
            // lblSuperAdminNote
            // 
            this.lblSuperAdminNote.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSuperAdminNote.BackColor = System.Drawing.Color.FromArgb(212, 239, 223);
            this.lblSuperAdminNote.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSuperAdminNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSuperAdminNote.ForeColor = System.Drawing.Color.FromArgb(20, 90, 50);
            this.lblSuperAdminNote.Location = new System.Drawing.Point(16, 156);
            this.lblSuperAdminNote.Name = "lblSuperAdminNote";
            this.lblSuperAdminNote.Size = new System.Drawing.Size(992, 28);
            this.lblSuperAdminNote.TabIndex = 7;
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
            this.dgvPermissions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPermissions.AutoGenerateColumns = false;
            this.dgvPermissions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPermissions.BackgroundColor = System.Drawing.Color.White;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(41, 79, 122);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvPermissions.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvPermissions.ColumnHeadersHeight = 36;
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
            this.dgvPermissions.Location = new System.Drawing.Point(16, 192);
            this.dgvPermissions.MultiSelect = false;
            this.dgvPermissions.Name = "dgvPermissions";
            this.dgvPermissions.RowHeadersVisible = false;
            this.dgvPermissions.RowTemplate.Height = 30;
            this.dgvPermissions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPermissions.Size = new System.Drawing.Size(992, 392);
            this.dgvPermissions.TabIndex = 8;
            // 
            // colModuleName
            // 
            this.colModuleName.DataPropertyName = "ModuleName";
            this.colModuleName.FillWeight = 110F;
            this.colModuleName.HeaderText = "الإدارة / الوحدة";
            this.colModuleName.Name = "colModuleName";
            this.colModuleName.ReadOnly = true;
            // 
            // colDisplayName
            // 
            this.colDisplayName.DataPropertyName = "DisplayName";
            this.colDisplayName.FillWeight = 140F;
            this.colDisplayName.HeaderText = "اسم الشاشة";
            this.colDisplayName.Name = "colDisplayName";
            this.colDisplayName.ReadOnly = true;
            // 
            // colPermissionCode
            // 
            this.colPermissionCode.DataPropertyName = "PermissionCode";
            this.colPermissionCode.FillWeight = 110F;
            this.colPermissionCode.HeaderText = "المعرّف البرمجي";
            this.colPermissionCode.Name = "colPermissionCode";
            this.colPermissionCode.ReadOnly = true;
            // 
            // colCanView
            // 
            this.colCanView.DataPropertyName = "CanView";
            this.colCanView.FillWeight = 55F;
            this.colCanView.HeaderText = "عرض";
            this.colCanView.Name = "colCanView";
            // 
            // colCanAdd
            // 
            this.colCanAdd.DataPropertyName = "CanAdd";
            this.colCanAdd.FillWeight = 55F;
            this.colCanAdd.HeaderText = "إضافة";
            this.colCanAdd.Name = "colCanAdd";
            // 
            // colCanEdit
            // 
            this.colCanEdit.DataPropertyName = "CanEdit";
            this.colCanEdit.FillWeight = 55F;
            this.colCanEdit.HeaderText = "تعديل";
            this.colCanEdit.Name = "colCanEdit";
            // 
            // colCanDelete
            // 
            this.colCanDelete.DataPropertyName = "CanDelete";
            this.colCanDelete.FillWeight = 55F;
            this.colCanDelete.HeaderText = "حذف";
            this.colCanDelete.Name = "colCanDelete";
            // 
            // colCanPrint
            // 
            this.colCanPrint.DataPropertyName = "CanPrint";
            this.colCanPrint.FillWeight = 55F;
            this.colCanPrint.HeaderText = "طباعة";
            this.colCanPrint.Name = "colCanPrint";
            // 
            // Frm_Permissions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(1024, 600);
            this.Controls.Add(this.dgvPermissions);
            this.Controls.Add(this.lblSuperAdminNote);
            this.Controls.Add(this.btnClearAll);
            this.Controls.Add(this.btnGrantAll);
            this.Controls.Add(this.btnSyncScreens);
            this.Controls.Add(this.cmbUsers);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.lblHeaderBanner);
            this.Controls.Add(this.settingsToolBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(960, 520);
            this.Name = "Frm_Permissions";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "إدارة صلاحيات المستخدمين";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPermissions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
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
