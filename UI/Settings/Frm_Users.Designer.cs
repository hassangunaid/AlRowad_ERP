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
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.pnlToolBarHost = new System.Windows.Forms.Panel();
            this.alRowadToolBar1 = new AlRowad_ERP.UI.Controls.AlRowadToolBar();
            this.lblRoleBanner = new System.Windows.Forms.Label();
            this.tlpBody = new System.Windows.Forms.TableLayoutPanel();
            this.grpList = new System.Windows.Forms.GroupBox();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.colUserId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFullName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRole = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPasswordStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpDetails = new System.Windows.Forms.GroupBox();
            this.tlpFields = new System.Windows.Forms.TableLayoutPanel();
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
            this.flpActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblAuditInfo = new System.Windows.Forms.Label();
            this.tlpRoot.SuspendLayout();
            this.pnlToolBarHost.SuspendLayout();
            this.tlpBody.SuspendLayout();
            this.grpList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.grpDetails.SuspendLayout();
            this.tlpFields.SuspendLayout();
            this.flpActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpRoot
            // 
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.pnlToolBarHost, 0, 0);
            this.tlpRoot.Controls.Add(this.lblRoleBanner, 0, 1);
            this.tlpRoot.Controls.Add(this.tlpBody, 0, 2);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Location = new System.Drawing.Point(0, 0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Padding = new System.Windows.Forms.Padding(10);
            this.tlpRoot.RowCount = 3;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Size = new System.Drawing.Size(1160, 700);
            this.tlpRoot.TabIndex = 0;
            // 
            // pnlToolBarHost
            // 
            this.pnlToolBarHost.AutoScroll = false;
            this.pnlToolBarHost.Controls.Add(this.alRowadToolBar1);
            this.pnlToolBarHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlToolBarHost.Location = new System.Drawing.Point(13, 13);
            this.pnlToolBarHost.Margin = new System.Windows.Forms.Padding(3, 3, 3, 4);
            this.pnlToolBarHost.Name = "pnlToolBarHost";
            this.pnlToolBarHost.Size = new System.Drawing.Size(1134, 53);
            this.pnlToolBarHost.TabIndex = 0;
            // 
            // alRowadToolBar1
            // 
            this.alRowadToolBar1.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.alRowadToolBar1.BackColor = System.Drawing.Color.Transparent;
            this.alRowadToolBar1.Cursor = System.Windows.Forms.Cursors.PanNW;
            this.alRowadToolBar1.Dock = System.Windows.Forms.DockStyle.Left;
            this.alRowadToolBar1.Location = new System.Drawing.Point(0, 0);
            this.alRowadToolBar1.Name = "alRowadToolBar1";
            this.alRowadToolBar1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.alRowadToolBar1.Size = new System.Drawing.Size(984, 53);
            this.alRowadToolBar1.TabIndex = 0;
            // 
            // lblRoleBanner
            // 
            this.lblRoleBanner.BackColor = System.Drawing.Color.FromArgb(26, 58, 95);
            this.lblRoleBanner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRoleBanner.ForeColor = System.Drawing.Color.White;
            this.lblRoleBanner.Location = new System.Drawing.Point(13, 70);
            this.lblRoleBanner.Margin = new System.Windows.Forms.Padding(3, 0, 3, 6);
            this.lblRoleBanner.Name = "lblRoleBanner";
            this.lblRoleBanner.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblRoleBanner.Size = new System.Drawing.Size(1134, 34);
            this.lblRoleBanner.TabIndex = 1;
            this.lblRoleBanner.Tag = "THEME_IGNORE";
            this.lblRoleBanner.Text = "بيانات المستخدمين وإدارة كلمات المرور (PBKDF2-HMAC-SHA256)";
            this.lblRoleBanner.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tlpBody
            // 
            this.tlpBody.ColumnCount = 2;
            this.tlpBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.tlpBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.tlpBody.Controls.Add(this.grpList, 0, 0);
            this.tlpBody.Controls.Add(this.grpDetails, 1, 0);
            this.tlpBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBody.Location = new System.Drawing.Point(10, 110);
            this.tlpBody.Margin = new System.Windows.Forms.Padding(0);
            this.tlpBody.Name = "tlpBody";
            this.tlpBody.RowCount = 1;
            this.tlpBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBody.Size = new System.Drawing.Size(1140, 580);
            this.tlpBody.TabIndex = 2;
            // 
            // grpList
            // 
            this.grpList.Controls.Add(this.dgvUsers);
            this.grpList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpList.ForeColor = System.Drawing.Color.FromArgb(30, 50, 80);
            this.grpList.Location = new System.Drawing.Point(4, 4);
            this.grpList.Margin = new System.Windows.Forms.Padding(4);
            this.grpList.Name = "grpList";
            this.grpList.Padding = new System.Windows.Forms.Padding(8);
            this.grpList.Size = new System.Drawing.Size(630, 572);
            this.grpList.TabIndex = 0;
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
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(41, 79, 122);
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvUsers.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvUsers.ColumnHeadersHeight = 38;
            this.dgvUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colUserId,
            this.colUsername,
            this.colFullName,
            this.colRole,
            this.colStatus,
            this.colPasswordStatus});
            this.dgvUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUsers.EnableHeadersVisualStyles = false;
            this.dgvUsers.Location = new System.Drawing.Point(8, 28);
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.RowTemplate.Height = 32;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(614, 536);
            this.dgvUsers.TabIndex = 0;
            this.dgvUsers.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvUsers_CellFormatting);
            this.dgvUsers.SelectionChanged += new System.EventHandler(this.DgvUsers_SelectionChanged);
            // 
            // colUserId
            // 
            this.colUserId.DataPropertyName = "UserId";
            this.colUserId.FillWeight = 45F;
            this.colUserId.HeaderText = "المعرف";
            this.colUserId.MinimumWidth = 55;
            this.colUserId.Name = "colUserId";
            this.colUserId.ReadOnly = true;
            // 
            // colUsername
            // 
            this.colUsername.DataPropertyName = "Username";
            this.colUsername.FillWeight = 85F;
            this.colUsername.HeaderText = "اسم المستخدم";
            this.colUsername.MinimumWidth = 90;
            this.colUsername.Name = "colUsername";
            this.colUsername.ReadOnly = true;
            // 
            // colFullName
            // 
            this.colFullName.DataPropertyName = "FullName";
            this.colFullName.FillWeight = 120F;
            this.colFullName.HeaderText = "الاسم الكامل";
            this.colFullName.MinimumWidth = 110;
            this.colFullName.Name = "colFullName";
            this.colFullName.ReadOnly = true;
            // 
            // colRole
            // 
            this.colRole.DataPropertyName = "RoleText";
            this.colRole.FillWeight = 75F;
            this.colRole.HeaderText = "الصلاحية";
            this.colRole.MinimumWidth = 75;
            this.colRole.Name = "colRole";
            this.colRole.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.DataPropertyName = "StatusText";
            this.colStatus.FillWeight = 55F;
            this.colStatus.HeaderText = "الحالة";
            this.colStatus.MinimumWidth = 55;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // colPasswordStatus
            // 
            this.colPasswordStatus.DataPropertyName = "PasswordStatusText";
            this.colPasswordStatus.FillWeight = 100F;
            this.colPasswordStatus.HeaderText = "حالة كلمة المرور";
            this.colPasswordStatus.MinimumWidth = 100;
            this.colPasswordStatus.Name = "colPasswordStatus";
            this.colPasswordStatus.ReadOnly = true;
            // 
            // grpDetails
            // 
            this.grpDetails.Controls.Add(this.tlpFields);
            this.grpDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDetails.ForeColor = System.Drawing.Color.FromArgb(30, 50, 80);
            this.grpDetails.Location = new System.Drawing.Point(642, 4);
            this.grpDetails.Margin = new System.Windows.Forms.Padding(4);
            this.grpDetails.Name = "grpDetails";
            this.grpDetails.Padding = new System.Windows.Forms.Padding(10);
            this.grpDetails.Size = new System.Drawing.Size(494, 572);
            this.grpDetails.TabIndex = 1;
            this.grpDetails.TabStop = false;
            this.grpDetails.Text = "بيانات الحساب";
            // 
            // tlpFields
            // 
            this.tlpFields.AutoScroll = true;
            this.tlpFields.ColumnCount = 2;
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFields.Controls.Add(this.lblUserId, 0, 0);
            this.tlpFields.Controls.Add(this.txt_UserId, 1, 0);
            this.tlpFields.Controls.Add(this.lblUsername, 0, 1);
            this.tlpFields.Controls.Add(this.txtUsername, 1, 1);
            this.tlpFields.Controls.Add(this.lblFullName, 0, 2);
            this.tlpFields.Controls.Add(this.txtFullName, 1, 2);
            this.tlpFields.Controls.Add(this.lblPassword, 0, 3);
            this.tlpFields.Controls.Add(this.txtPassword, 1, 3);
            this.tlpFields.Controls.Add(this.lblConfirmPassword, 0, 4);
            this.tlpFields.Controls.Add(this.txtConfirmPassword, 1, 4);
            this.tlpFields.Controls.Add(this.chkShowPassword, 1, 5);
            this.tlpFields.SetColumnSpan(this.lblPasswordHint, 2);
            this.tlpFields.Controls.Add(this.lblPasswordHint, 0, 6);
            this.tlpFields.Controls.Add(this.chkIsActive, 1, 7);
            this.tlpFields.Controls.Add(this.chkIsSuperAdmin, 1, 8);
            this.tlpFields.Controls.Add(this.lblEncryptionTitle, 0, 9);
            this.tlpFields.Controls.Add(this.lblEncryptionBadge, 1, 9);
            this.tlpFields.SetColumnSpan(this.flpActions, 2);
            this.tlpFields.Controls.Add(this.flpActions, 0, 10);
            this.tlpFields.SetColumnSpan(this.lblAuditInfo, 2);
            this.tlpFields.Controls.Add(this.lblAuditInfo, 0, 11);
            this.tlpFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFields.Location = new System.Drawing.Point(10, 28);
            this.tlpFields.Name = "tlpFields";
            this.tlpFields.RowCount = 13;
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFields.Size = new System.Drawing.Size(474, 534);
            this.tlpFields.TabIndex = 0;
            // 
            // lblUserId
            // 
            this.lblUserId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUserId.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.lblUserId.Name = "lblUserId";
            this.lblUserId.Size = new System.Drawing.Size(144, 28);
            this.lblUserId.TabIndex = 0;
            this.lblUserId.Text = "رقم المستخدم:";
            this.lblUserId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_UserId
            // 
            this.txt_UserId.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_UserId.BackColor = System.Drawing.Color.FromArgb(238, 241, 245);
            this.txt_UserId.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txt_UserId.Name = "txt_UserId";
            this.txt_UserId.ReadOnly = true;
            this.txt_UserId.Size = new System.Drawing.Size(318, 28);
            this.txt_UserId.TabIndex = 1;
            this.txt_UserId.TabStop = false;
            // 
            // lblUsername
            // 
            this.lblUsername.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUsername.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(144, 28);
            this.lblUsername.TabIndex = 2;
            this.lblUsername.Text = "اسم المستخدم:";
            this.lblUsername.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtUsername
            // 
            this.txtUsername.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtUsername.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtUsername.MaxLength = 100;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(318, 28);
            this.txtUsername.TabIndex = 3;
            // 
            // lblFullName
            // 
            this.lblFullName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFullName.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(144, 28);
            this.lblFullName.TabIndex = 4;
            this.lblFullName.Text = "الاسم الكامل:";
            this.lblFullName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtFullName
            // 
            this.txtFullName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFullName.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtFullName.MaxLength = 250;
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(318, 28);
            this.txtFullName.TabIndex = 5;
            // 
            // lblPassword
            // 
            this.lblPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPassword.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(144, 28);
            this.lblPassword.TabIndex = 6;
            this.lblPassword.Text = "كلمة المرور:";
            this.lblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtPassword
            // 
            this.txtPassword.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPassword.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtPassword.MaxLength = 128;
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(318, 28);
            this.txtPassword.TabIndex = 7;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.TextChanged += new System.EventHandler(this.TxtPassword_TextChanged);
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConfirmPassword.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(144, 28);
            this.lblConfirmPassword.TabIndex = 8;
            this.lblConfirmPassword.Text = "تأكيد كلمة المرور:";
            this.lblConfirmPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtConfirmPassword.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtConfirmPassword.MaxLength = 128;
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(318, 28);
            this.txtConfirmPassword.TabIndex = 9;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            // 
            // chkShowPassword
            // 
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Size = new System.Drawing.Size(160, 28);
            this.chkShowPassword.TabIndex = 10;
            this.chkShowPassword.Text = "إظهار كلمة المرور";
            this.chkShowPassword.UseVisualStyleBackColor = true;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.ChkShowPassword_CheckedChanged);
            // 
            // lblPasswordHint
            // 
            this.lblPasswordHint.AutoSize = true;
            this.lblPasswordHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPasswordHint.ForeColor = System.Drawing.Color.FromArgb(95, 106, 119);
            this.lblPasswordHint.Margin = new System.Windows.Forms.Padding(3, 4, 3, 6);
            this.lblPasswordHint.Name = "lblPasswordHint";
            this.lblPasswordHint.Size = new System.Drawing.Size(468, 40);
            this.lblPasswordHint.TabIndex = 11;
            this.lblPasswordHint.Text = "عند التعديل: اترك كلمة المرور كما هي للإبقاء على الحالية، أو غيّرها (حرف أو رقم واحد على الأقل).";
            // 
            // chkIsActive
            // 
            this.chkIsActive.AutoSize = true;
            this.chkIsActive.Checked = true;
            this.chkIsActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIsActive.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.chkIsActive.Name = "chkIsActive";
            this.chkIsActive.Size = new System.Drawing.Size(222, 28);
            this.chkIsActive.TabIndex = 12;
            this.chkIsActive.Text = "الحساب نشط (يسمح بالدخول)";
            this.chkIsActive.UseVisualStyleBackColor = true;
            // 
            // chkIsSuperAdmin
            // 
            this.chkIsSuperAdmin.AutoSize = true;
            this.chkIsSuperAdmin.Margin = new System.Windows.Forms.Padding(3, 3, 3, 6);
            this.chkIsSuperAdmin.Name = "chkIsSuperAdmin";
            this.chkIsSuperAdmin.Size = new System.Drawing.Size(222, 28);
            this.chkIsSuperAdmin.TabIndex = 13;
            this.chkIsSuperAdmin.Text = "صلاحية مدير نظام (SuperAdmin)";
            this.chkIsSuperAdmin.UseVisualStyleBackColor = true;
            // 
            // lblEncryptionTitle
            // 
            this.lblEncryptionTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEncryptionTitle.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.lblEncryptionTitle.Name = "lblEncryptionTitle";
            this.lblEncryptionTitle.Size = new System.Drawing.Size(144, 32);
            this.lblEncryptionTitle.TabIndex = 14;
            this.lblEncryptionTitle.Text = "حالة التشفير:";
            this.lblEncryptionTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblEncryptionBadge
            // 
            this.lblEncryptionBadge.BackColor = System.Drawing.Color.FromArgb(232, 236, 241);
            this.lblEncryptionBadge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblEncryptionBadge.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEncryptionBadge.ForeColor = System.Drawing.Color.FromArgb(55, 65, 81);
            this.lblEncryptionBadge.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.lblEncryptionBadge.MinimumSize = new System.Drawing.Size(0, 32);
            this.lblEncryptionBadge.Name = "lblEncryptionBadge";
            this.lblEncryptionBadge.Size = new System.Drawing.Size(318, 32);
            this.lblEncryptionBadge.TabIndex = 15;
            this.lblEncryptionBadge.Tag = "THEME_IGNORE";
            this.lblEncryptionBadge.Text = "—";
            this.lblEncryptionBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flpActions
            // 
            this.flpActions.AutoSize = true;
            this.flpActions.Controls.Add(this.btnChangePassword);
            this.flpActions.Controls.Add(this.btnRefresh);
            this.flpActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpActions.Margin = new System.Windows.Forms.Padding(0, 10, 0, 6);
            this.flpActions.Name = "flpActions";
            this.flpActions.TabIndex = 16;
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.BackColor = System.Drawing.Color.FromArgb(142, 68, 173);
            this.btnChangePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangePassword.ForeColor = System.Drawing.Color.White;
            this.btnChangePassword.Margin = new System.Windows.Forms.Padding(3, 3, 8, 3);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(210, 40);
            this.btnChangePassword.TabIndex = 0;
            this.btnChangePassword.Tag = "THEME_IGNORE";
            this.btnChangePassword.Text = "تغيير كلمة المرور";
            this.btnChangePassword.UseVisualStyleBackColor = false;
            this.btnChangePassword.Click += new System.EventHandler(this.BtnChangePassword_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(3);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(140, 40);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Tag = "THEME_IGNORE";
            this.btnRefresh.Text = "تحديث القائمة";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.BtnRefresh_Click);
            // 
            // lblAuditInfo
            // 
            this.lblAuditInfo.AutoSize = true;
            this.lblAuditInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAuditInfo.ForeColor = System.Drawing.Color.FromArgb(90, 102, 115);
            this.lblAuditInfo.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.lblAuditInfo.Name = "lblAuditInfo";
            this.lblAuditInfo.Size = new System.Drawing.Size(468, 30);
            this.lblAuditInfo.TabIndex = 17;
            // 
            // Frm_Users
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(1160, 700);
            this.Controls.Add(this.tlpRoot);
            this.MinimumSize = new System.Drawing.Size(1020, 640);
            this.Name = "Frm_Users";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "بيانات المستخدمين وإدارة كلمات المرور";
            this.tlpRoot.ResumeLayout(false);
            this.pnlToolBarHost.ResumeLayout(false);
            this.tlpBody.ResumeLayout(false);
            this.grpList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.grpDetails.ResumeLayout(false);
            this.tlpFields.ResumeLayout(false);
            this.tlpFields.PerformLayout();
            this.flpActions.ResumeLayout(false);
            this.flpActions.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.Panel pnlToolBarHost;
        private AlRowad_ERP.UI.Controls.AlRowadToolBar alRowadToolBar1;
        private System.Windows.Forms.Label lblRoleBanner;
        private System.Windows.Forms.TableLayoutPanel tlpBody;
        private System.Windows.Forms.GroupBox grpList;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsername;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFullName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRole;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPasswordStatus;
        private System.Windows.Forms.GroupBox grpDetails;
        private System.Windows.Forms.TableLayoutPanel tlpFields;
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
        private System.Windows.Forms.FlowLayoutPanel flpActions;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblAuditInfo;
    }
}
