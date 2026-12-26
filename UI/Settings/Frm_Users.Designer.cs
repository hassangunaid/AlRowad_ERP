namespace AlRowad_ERP.UI.Settings
{
    partial class Frm_Users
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
            this.alRowadToolBar1 = new AlRowad_ERP.UI.Controls.AlRowadToolBar();
            this.lblRoleBanner = new System.Windows.Forms.Label();
            this.grpList = new System.Windows.Forms.GroupBox();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.colUserId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRole = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPasswordStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpDetails = new System.Windows.Forms.GroupBox();
            this.lblUserId = new System.Windows.Forms.Label();
            this.txt_UserId = new System.Windows.Forms.TextBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.lblPasswordHint = new System.Windows.Forms.Label();
            this.chkIsActive = new System.Windows.Forms.CheckBox();
            this.chkIsSuperAdmin = new System.Windows.Forms.CheckBox();
            this.lblEncryptionTitle = new System.Windows.Forms.Label();
            this.lblEncryptionBadge = new System.Windows.Forms.Label();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblAuditInfo = new System.Windows.Forms.Label();
            this.grpList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.grpDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // alRowadToolBar1
            // 
            this.alRowadToolBar1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.alRowadToolBar1.BackColor = System.Drawing.Color.Transparent;
            this.alRowadToolBar1.Cursor = System.Windows.Forms.Cursors.PanNW;
            this.alRowadToolBar1.Location = new System.Drawing.Point(20, 10);
            this.alRowadToolBar1.Name = "alRowadToolBar1";
            this.alRowadToolBar1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.alRowadToolBar1.Size = new System.Drawing.Size(984, 53);
            this.alRowadToolBar1.TabIndex = 0;
            // 
            // lblRoleBanner
            // 
            this.lblRoleBanner.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRoleBanner.BackColor = System.Drawing.Color.FromArgb(26, 58, 95);
            this.lblRoleBanner.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoleBanner.ForeColor = System.Drawing.Color.White;
            this.lblRoleBanner.Location = new System.Drawing.Point(16, 70);
            this.lblRoleBanner.Name = "lblRoleBanner";
            this.lblRoleBanner.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblRoleBanner.Size = new System.Drawing.Size(992, 32);
            this.lblRoleBanner.TabIndex = 1;
            this.lblRoleBanner.Text = "بيانات المستخدمين وإدارة كلمات المرور (PBKDF2-HMAC-SHA256)";
            this.lblRoleBanner.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpList
            // 
            this.grpList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpList.Controls.Add(this.dgvUsers);
            this.grpList.ForeColor = System.Drawing.Color.FromArgb(30, 50, 80);
            this.grpList.Location = new System.Drawing.Point(16, 112);
            this.grpList.Name = "grpList";
            this.grpList.Padding = new System.Windows.Forms.Padding(8);
            this.grpList.Size = new System.Drawing.Size(570, 472);
            this.grpList.TabIndex = 2;
            this.grpList.TabStop = false;
            this.grpList.Text = "قائمة المستخدمين وحالة تشفير كلمات المرور";
            // 
            // dgvUsers
            // 
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.AllowUserToResizeRows = false;
            this.dgvUsers.AutoGenerateColumns = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(247, 250, 253);
            this.dgvUsers.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(41, 79, 122);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvUsers.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvUsers.ColumnHeadersHeight = 34;
            this.dgvUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colUserId,
            this.colUsername,
            this.colFullName,
            this.colRole,
            this.colStatus,
            this.colPasswordStatus});
            this.dgvUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUsers.EnableHeadersVisualStyles = false;
            this.dgvUsers.Location = new System.Drawing.Point(8, 25);
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.RowTemplate.Height = 30;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(554, 439);
            this.dgvUsers.TabIndex = 0;
            this.dgvUsers.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvUsers_CellFormatting);
            this.dgvUsers.SelectionChanged += new System.EventHandler(this.DgvUsers_SelectionChanged);
            // 
            // colUserId
            // 
            this.colUserId.DataPropertyName = "UserId";
            this.colUserId.FillWeight = 45F;
            this.colUserId.HeaderText = "المعرف";
            this.colUserId.Name = "colUserId";
            this.colUserId.ReadOnly = true;
            // 
            // colUsername
            // 
            this.colUsername.DataPropertyName = "Username";
            this.colUsername.FillWeight = 85F;
            this.colUsername.HeaderText = "اسم المستخدم";
            this.colUsername.Name = "colUsername";
            this.colUsername.ReadOnly = true;
            // 
            // colFullName
            // 
            this.colFullName.DataPropertyName = "FullName";
            this.colFullName.FillWeight = 120F;
            this.colFullName.HeaderText = "الاسم الكامل";
            this.colFullName.Name = "colFullName";
            this.colFullName.ReadOnly = true;
            // 
            // colRole
            // 
            this.colRole.DataPropertyName = "RoleText";
            this.colRole.FillWeight = 70F;
            this.colRole.HeaderText = "الصلاحية";
            this.colRole.Name = "colRole";
            this.colRole.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.DataPropertyName = "StatusText";
            this.colStatus.FillWeight = 55F;
            this.colStatus.HeaderText = "الحالة";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // colPasswordStatus
            // 
            this.colPasswordStatus.DataPropertyName = "PasswordStatusText";
            this.colPasswordStatus.FillWeight = 100F;
            this.colPasswordStatus.HeaderText = "حالة كلمة المرور";
            this.colPasswordStatus.Name = "colPasswordStatus";
            this.colPasswordStatus.ReadOnly = true;
            // 
            // grpDetails
            // 
            this.grpDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDetails.Controls.Add(this.lblAuditInfo);
            this.grpDetails.Controls.Add(this.btnRefresh);
            this.grpDetails.Controls.Add(this.btnChangePassword);
            this.grpDetails.Controls.Add(this.lblEncryptionBadge);
            this.grpDetails.Controls.Add(this.lblEncryptionTitle);
            this.grpDetails.Controls.Add(this.chkIsSuperAdmin);
            this.grpDetails.Controls.Add(this.chkIsActive);
            this.grpDetails.Controls.Add(this.lblPasswordHint);
            this.grpDetails.Controls.Add(this.chkShowPassword);
            this.grpDetails.Controls.Add(this.txtConfirmPassword);
            this.grpDetails.Controls.Add(this.lblConfirmPassword);
            this.grpDetails.Controls.Add(this.txtPassword);
            this.grpDetails.Controls.Add(this.lblPassword);
            this.grpDetails.Controls.Add(this.txtFullName);
            this.grpDetails.Controls.Add(this.lblFullName);
            this.grpDetails.Controls.Add(this.txtUsername);
            this.grpDetails.Controls.Add(this.lblUsername);
            this.grpDetails.Controls.Add(this.txt_UserId);
            this.grpDetails.Controls.Add(this.lblUserId);
            this.grpDetails.ForeColor = System.Drawing.Color.FromArgb(30, 50, 80);
            this.grpDetails.Location = new System.Drawing.Point(598, 112);
            this.grpDetails.Name = "grpDetails";
            this.grpDetails.Size = new System.Drawing.Size(410, 496);
            this.grpDetails.TabIndex = 3;
            this.grpDetails.TabStop = false;
            this.grpDetails.Text = "بيانات الحساب";
            // 
            // lblUserId
            // 
            this.lblUserId.AutoSize = true;
            this.lblUserId.Location = new System.Drawing.Point(16, 36);
            this.lblUserId.Name = "lblUserId";
            this.lblUserId.Size = new System.Drawing.Size(96, 20);
            this.lblUserId.TabIndex = 0;
            this.lblUserId.Text = "رقم المستخدم:";
            // 
            // txt_UserId
            // 
            this.txt_UserId.BackColor = System.Drawing.Color.FromArgb(238, 241, 245);
            this.txt_UserId.Location = new System.Drawing.Point(138, 32);
            this.txt_UserId.Name = "txt_UserId";
            this.txt_UserId.ReadOnly = true;
            this.txt_UserId.Size = new System.Drawing.Size(120, 26);
            this.txt_UserId.TabIndex = 1;
            this.txt_UserId.TabStop = false;
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(16, 72);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(98, 20);
            this.lblUsername.TabIndex = 2;
            this.lblUsername.Text = "اسم المستخدم:";
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(138, 68);
            this.txtUsername.MaxLength = 100;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(252, 26);
            this.txtUsername.TabIndex = 3;
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Location = new System.Drawing.Point(16, 108);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(89, 20);
            this.lblFullName.TabIndex = 4;
            this.lblFullName.Text = "الاسم الكامل:";
            // 
            // txtFullName
            // 
            this.txtFullName.Location = new System.Drawing.Point(138, 104);
            this.txtFullName.MaxLength = 250;
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(252, 26);
            this.txtFullName.TabIndex = 5;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(16, 144);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(84, 20);
            this.lblPassword.TabIndex = 6;
            this.lblPassword.Text = "كلمة المرور:";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(138, 140);
            this.txtPassword.MaxLength = 128;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(252, 26);
            this.txtPassword.TabIndex = 7;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.TextChanged += new System.EventHandler(this.TxtPassword_TextChanged);
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Location = new System.Drawing.Point(16, 182);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(113, 20);
            this.lblConfirmPassword.TabIndex = 8;
            this.lblConfirmPassword.Text = "تأكيد كلمة المرور:";
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.Location = new System.Drawing.Point(138, 178);
            this.txtConfirmPassword.MaxLength = 128;
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(252, 26);
            this.txtConfirmPassword.TabIndex = 9;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // chkShowPassword
            // 
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Location = new System.Drawing.Point(138, 212);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Size = new System.Drawing.Size(126, 24);
            this.chkShowPassword.TabIndex = 10;
            this.chkShowPassword.Text = "إظهار كلمة المرور";
            this.chkShowPassword.UseVisualStyleBackColor = true;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.ChkShowPassword_CheckedChanged);
            // 
            // lblPasswordHint
            // 
            this.lblPasswordHint.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPasswordHint.ForeColor = System.Drawing.Color.FromArgb(95, 106, 119);
            this.lblPasswordHint.Location = new System.Drawing.Point(16, 242);
            this.lblPasswordHint.Name = "lblPasswordHint";
            this.lblPasswordHint.Size = new System.Drawing.Size(374, 42);
            this.lblPasswordHint.TabIndex = 11;
            this.lblPasswordHint.Text = "عند التعديل: اترك كلمة المرور كما هي للإبقاء على الحالية، أو غيّرها (حرف أو رقم واحد على الأقل).";
            // 
            // chkIsActive
            // 
            this.chkIsActive.AutoSize = true;
            this.chkIsActive.Checked = true;
            this.chkIsActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIsActive.Location = new System.Drawing.Point(138, 290);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Size = new System.Drawing.Size(222, 24);
            this.chkIsActive.TabIndex = 12;
            this.chkIsActive.Text = "الحساب نشط (يسمح بالدخول)";
            this.chkIsActive.UseVisualStyleBackColor = true;
            // 
            // chkIsSuperAdmin
            // 
            this.chkIsSuperAdmin.AutoSize = true;
            this.chkIsSuperAdmin.Location = new System.Drawing.Point(138, 320);
            this.chkIsSuperAdmin.Name = "chkIsSuperAdmin";
            this.chkIsSuperAdmin.Size = new System.Drawing.Size(222, 24);
            this.chkIsSuperAdmin.TabIndex = 13;
            this.chkIsSuperAdmin.Text = "صلاحية مدير نظام (SuperAdmin)";
            this.chkIsSuperAdmin.UseVisualStyleBackColor = true;
            // 
            // lblEncryptionTitle
            // 
            this.lblEncryptionTitle.AutoSize = true;
            this.lblEncryptionTitle.Location = new System.Drawing.Point(16, 360);
            this.lblEncryptionTitle.Name = "lblEncryptionTitle";
            this.lblEncryptionTitle.Size = new System.Drawing.Size(87, 20);
            this.lblEncryptionTitle.TabIndex = 14;
            this.lblEncryptionTitle.Text = "حالة التشفير:";
            // 
            // lblEncryptionBadge
            // 
            this.lblEncryptionBadge.BackColor = System.Drawing.Color.FromArgb(232, 236, 241);
            this.lblEncryptionBadge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblEncryptionBadge.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEncryptionBadge.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblEncryptionBadge.Location = new System.Drawing.Point(116, 354);
            this.lblEncryptionBadge.Name = "lblEncryptionBadge";
            this.lblEncryptionBadge.Size = new System.Drawing.Size(274, 30);
            this.lblEncryptionBadge.TabIndex = 15;
            this.lblEncryptionBadge.Text = "—";
            this.lblEncryptionBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.BackColor = System.Drawing.Color.FromArgb(142, 68, 173);
            this.btnChangePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangePassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChangePassword.ForeColor = System.Drawing.Color.White;
            this.btnChangePassword.Location = new System.Drawing.Point(16, 396);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(244, 36);
            this.btnChangePassword.TabIndex = 16;
            this.btnChangePassword.Text = "تغيير كلمة المرور";
            this.btnChangePassword.UseVisualStyleBackColor = false;
            this.btnChangePassword.Click += new System.EventHandler(this.BtnChangePassword_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(270, 396);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 36);
            this.btnRefresh.TabIndex = 17;
            this.btnRefresh.Text = "تحديث القائمة";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            // 
            // lblAuditInfo
            // 
            this.lblAuditInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAuditInfo.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAuditInfo.ForeColor = System.Drawing.Color.FromArgb(90, 102, 115);
            this.lblAuditInfo.Location = new System.Drawing.Point(16, 440);
            this.lblAuditInfo.Name = "lblAuditInfo";
            this.lblAuditInfo.Size = new System.Drawing.Size(374, 40);
            this.lblAuditInfo.TabIndex = 18;
            // 
            // Frm_Users
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(1024, 624);
            this.Controls.Add(this.grpDetails);
            this.Controls.Add(this.grpList);
            this.Controls.Add(this.lblRoleBanner);
            this.Controls.Add(this.alRowadToolBar1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(960, 584);
            this.Name = "Frm_Users";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "بيانات المستخدمين وإدارة كلمات المرور";
            this.grpList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.grpDetails.ResumeLayout(false);
            this.grpDetails.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private AlRowad_ERP.UI.Controls.AlRowadToolBar alRowadToolBar1;
        private System.Windows.Forms.Label lblRoleBanner;
        private System.Windows.Forms.GroupBox grpList;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsername;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRole;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPasswordStatus;
        private System.Windows.Forms.GroupBox grpDetails;
        private System.Windows.Forms.Label lblUserId;
        private System.Windows.Forms.TextBox txt_UserId;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Label lblPasswordHint;
        private System.Windows.Forms.CheckBox chkIsActive;
        private System.Windows.Forms.CheckBox chkIsSuperAdmin;
        private System.Windows.Forms.Label lblEncryptionTitle;
        private System.Windows.Forms.Label lblEncryptionBadge;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblAuditInfo;
    }
}
