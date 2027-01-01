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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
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
            this.dgvPermissions = new AlRowad_ERP.UI.Controls.AlRowadDataGridView();
            this.tvModules = new System.Windows.Forms.TreeView();
            this.tpOperations = new System.Windows.Forms.TabPage();
            this.pnlOperations = new System.Windows.Forms.Panel();
            this.lblOpsHint = new System.Windows.Forms.Label();
            this.tabPermissions.SuspendLayout();
            this.tpScreens.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPermissions)).BeginInit();
            this.tpOperations.SuspendLayout();
            this.SuspendLayout();
            // 
            // settingsToolBar
            // 
            this.settingsToolBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.settingsToolBar.Location = new System.Drawing.Point(12, -3);
            this.settingsToolBar.Margin = new System.Windows.Forms.Padding(4);
            this.settingsToolBar.Name = "settingsToolBar";
            this.settingsToolBar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.settingsToolBar.Size = new System.Drawing.Size(1156, 61);
            this.settingsToolBar.TabIndex = 0;
            // 
            // lblHeaderBanner
            // 
            this.lblHeaderBanner.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHeaderBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.lblHeaderBanner.ForeColor = System.Drawing.Color.White;
            this.lblHeaderBanner.Location = new System.Drawing.Point(12, 62);
            this.lblHeaderBanner.Name = "lblHeaderBanner";
            this.lblHeaderBanner.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblHeaderBanner.Size = new System.Drawing.Size(1156, 28);
            this.lblHeaderBanner.TabIndex = 1;
            this.lblHeaderBanner.Tag = "THEME_IGNORE";
            this.lblHeaderBanner.Text = "إدارة الصلاحيات والأمان — فصل صلاحيات الشاشات عن صلاحيات العمليات (السماح)";
            this.lblHeaderBanner.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblUser
            // 
            this.lblUser.Location = new System.Drawing.Point(12, 98);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(74, 24);
            this.lblUser.TabIndex = 2;
            this.lblUser.Text = "المستخدم:";
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbUsers
            // 
            this.cmbUsers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUsers.FormattingEnabled = true;
            this.cmbUsers.Location = new System.Drawing.Point(90, 96);
            this.cmbUsers.Name = "cmbUsers";
            this.cmbUsers.Size = new System.Drawing.Size(260, 33);
            this.cmbUsers.TabIndex = 3;
            this.cmbUsers.SelectedIndexChanged += new System.EventHandler(this.CmbUsers_SelectedIndexChanged);
            // 
            // btnSyncScreens
            // 
            this.btnSyncScreens.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.btnSyncScreens.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSyncScreens.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSyncScreens.ForeColor = System.Drawing.Color.White;
            this.btnSyncScreens.Location = new System.Drawing.Point(362, 95);
            this.btnSyncScreens.Name = "btnSyncScreens";
            this.btnSyncScreens.Size = new System.Drawing.Size(185, 34);
            this.btnSyncScreens.TabIndex = 4;
            this.btnSyncScreens.Tag = "THEME_IGNORE";
            this.btnSyncScreens.Text = "مزامنة الشاشات تلقائياً";
            this.btnSyncScreens.UseVisualStyleBackColor = false;
            this.btnSyncScreens.Click += new System.EventHandler(this.BtnSyncScreens_Click);
            // 
            // btnGrantAll
            // 
            this.btnGrantAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnGrantAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGrantAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGrantAll.ForeColor = System.Drawing.Color.White;
            this.btnGrantAll.Location = new System.Drawing.Point(559, 95);
            this.btnGrantAll.Name = "btnGrantAll";
            this.btnGrantAll.Size = new System.Drawing.Size(110, 34);
            this.btnGrantAll.TabIndex = 5;
            this.btnGrantAll.Tag = "THEME_IGNORE";
            this.btnGrantAll.Text = "تحديد الكل";
            this.btnGrantAll.UseVisualStyleBackColor = false;
            this.btnGrantAll.Click += new System.EventHandler(this.BtnGrantAll_Click);
            // 
            // btnClearAll
            // 
            this.btnClearAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(140)))), ((int)(((byte)(141)))));
            this.btnClearAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearAll.ForeColor = System.Drawing.Color.White;
            this.btnClearAll.Location = new System.Drawing.Point(677, 95);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.Size = new System.Drawing.Size(110, 34);
            this.btnClearAll.TabIndex = 6;
            this.btnClearAll.Tag = "THEME_IGNORE";
            this.btnClearAll.Text = "إلغاء الكل";
            this.btnClearAll.UseVisualStyleBackColor = false;
            this.btnClearAll.Click += new System.EventHandler(this.BtnClearAll_Click);
            // 
            // lblSuperAdminNote
            // 
            this.lblSuperAdminNote.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSuperAdminNote.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(239)))), ((int)(((byte)(223)))));
            this.lblSuperAdminNote.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSuperAdminNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(90)))), ((int)(((byte)(50)))));
            this.lblSuperAdminNote.Location = new System.Drawing.Point(799, 96);
            this.lblSuperAdminNote.Name = "lblSuperAdminNote";
            this.lblSuperAdminNote.Size = new System.Drawing.Size(369, 33);
            this.lblSuperAdminNote.TabIndex = 7;
            this.lblSuperAdminNote.Tag = "THEME_IGNORE";
            this.lblSuperAdminNote.Text = "مدير النظام (SuperAdmin) يملك جميع الصلاحيات تلقائياً";
            this.lblSuperAdminNote.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSuperAdminNote.Visible = false;
            // 
            // tabPermissions
            // 
            this.tabPermissions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabPermissions.Controls.Add(this.tpScreens);
            this.tabPermissions.Controls.Add(this.tpOperations);
            this.tabPermissions.Location = new System.Drawing.Point(12, 132);
            this.tabPermissions.Name = "tabPermissions";
            this.tabPermissions.SelectedIndex = 0;
            this.tabPermissions.Size = new System.Drawing.Size(1156, 476);
            this.tabPermissions.TabIndex = 8;
            // 
            // tpScreens
            // 
            this.tpScreens.BackColor = System.Drawing.Color.White;
            this.tpScreens.Controls.Add(this.dgvPermissions);
            this.tpScreens.Controls.Add(this.tvModules);
            this.tpScreens.Location = new System.Drawing.Point(4, 34);
            this.tpScreens.Name = "tpScreens";
            this.tpScreens.Size = new System.Drawing.Size(1148, 438);
            this.tpScreens.TabIndex = 0;
            this.tpScreens.Text = "صلاحيات الشاشات";
            // 
            // dgvPermissions
            // 
            this.dgvPermissions.AllowUserToAddRows = false;
            this.dgvPermissions.AllowUserToDeleteRows = false;
            this.dgvPermissions.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(250)))), ((int)(((byte)(253)))));
            this.dgvPermissions.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvPermissions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPermissions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPermissions.BackgroundColor = System.Drawing.Color.White;
            this.dgvPermissions.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvPermissions.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            this.dgvPermissions.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(79)))), ((int)(((byte)(122)))));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            this.dgvPermissions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvPermissions.ColumnHeadersHeight = 34;
            this.dgvPermissions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPermissions.EnableHeadersVisualStyles = false;
            this.dgvPermissions.Location = new System.Drawing.Point(256, 8);
            this.dgvPermissions.MultiSelect = false;
            this.dgvPermissions.Name = "dgvPermissions";
            this.dgvPermissions.RowHeadersVisible = false;
            this.dgvPermissions.RowHeadersWidth = 62;
            this.dgvPermissions.RowTemplate.Height = 26;
            this.dgvPermissions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPermissions.Size = new System.Drawing.Size(884, 422);
            this.dgvPermissions.TabIndex = 1;
            // 
            // tvModules
            // 
            this.tvModules.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.tvModules.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.tvModules.FullRowSelect = true;
            this.tvModules.HideSelection = false;
            this.tvModules.Location = new System.Drawing.Point(8, 8);
            this.tvModules.Name = "tvModules";
            this.tvModules.Size = new System.Drawing.Size(240, 422);
            this.tvModules.TabIndex = 0;
            this.tvModules.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TvModules_AfterSelect);
            // 
            // tpOperations
            // 
            this.tpOperations.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(245)))));
            this.tpOperations.Controls.Add(this.pnlOperations);
            this.tpOperations.Controls.Add(this.lblOpsHint);
            this.tpOperations.Location = new System.Drawing.Point(4, 34);
            this.tpOperations.Name = "tpOperations";
            this.tpOperations.Size = new System.Drawing.Size(1148, 438);
            this.tpOperations.TabIndex = 1;
            this.tpOperations.Text = "صلاحيات العمليات (السماح)";
            // 
            // pnlOperations
            // 
            this.pnlOperations.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlOperations.AutoScroll = true;
            this.pnlOperations.BackColor = System.Drawing.Color.White;
            this.pnlOperations.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOperations.Location = new System.Drawing.Point(12, 40);
            this.pnlOperations.Name = "pnlOperations";
            this.pnlOperations.Size = new System.Drawing.Size(1124, 388);
            this.pnlOperations.TabIndex = 1;
            // 
            // lblOpsHint
            // 
            this.lblOpsHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOpsHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblOpsHint.Location = new System.Drawing.Point(12, 10);
            this.lblOpsHint.Name = "lblOpsHint";
            this.lblOpsHint.Size = new System.Drawing.Size(1124, 24);
            this.lblOpsHint.TabIndex = 0;
            this.lblOpsHint.Text = "صلاحيات العمليات الخاصة وسياسات السماح للمستخدم المحدد (مفصولة عن صلاحيات الشاشات" +
    "):";
            this.lblOpsHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Frm_Permissions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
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
