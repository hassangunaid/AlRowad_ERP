namespace AlRowad_ERP.UI.Settings
{
    partial class Frm_FavoriteScreens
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

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.dgvScreens = new AlRowad_ERP.UI.Controls.AlRowadDataGridView();
            this.colIsFavorite = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colModuleName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDisplayName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPermissionCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScreens)).BeginInit();
            this.SuspendLayout();

            this.lblHeader.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHeader.BackColor = System.Drawing.Color.FromArgb(26, 58, 95);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(12, 10);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(756, 30);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Tag = "THEME_IGNORE";
            this.lblHeader.Text = "تحديد الشاشات المفضلة للمستخدم الحالي (تظهر في لوحة الوصول السريع بالشاشة الرئيسية)";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblSearch.Location = new System.Drawing.Point(12, 50);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(105, 28);
            this.lblSearch.TabIndex = 1;
            this.lblSearch.Text = "بحث سريع:";
            this.lblSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Location = new System.Drawing.Point(122, 50);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(646, 28);
            this.txtSearch.TabIndex = 2;

            altRowStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.dgvScreens.AllowUserToAddRows = false;
            this.dgvScreens.AllowUserToDeleteRows = false;
            this.dgvScreens.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvScreens.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvScreens.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvScreens.BackgroundColor = System.Drawing.Color.White;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(41, 79, 122);
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvScreens.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvScreens.ColumnHeadersHeight = 34;
            this.dgvScreens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvScreens.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colIsFavorite,
            this.colModuleName,
            this.colDisplayName,
            this.colPermissionCode});
            this.dgvScreens.EnableHeadersVisualStyles = false;
            this.dgvScreens.Location = new System.Drawing.Point(12, 88);
            this.dgvScreens.MultiSelect = false;
            this.dgvScreens.Name = "dgvScreens";
            this.dgvScreens.RowHeadersVisible = false;
            this.dgvScreens.RowTemplate.Height = 28;
            this.dgvScreens.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvScreens.Size = new System.Drawing.Size(756, 376);
            this.dgvScreens.TabIndex = 3;

            this.colIsFavorite.FillWeight = 45F;
            this.colIsFavorite.HeaderText = "مفضلة";
            this.colIsFavorite.MinimumWidth = 55;
            this.colIsFavorite.Name = "colIsFavorite";

            this.colModuleName.FillWeight = 110F;
            this.colModuleName.HeaderText = "الإدارة / الوحدة";
            this.colModuleName.MinimumWidth = 100;
            this.colModuleName.Name = "colModuleName";
            this.colModuleName.ReadOnly = true;

            this.colDisplayName.FillWeight = 140F;
            this.colDisplayName.HeaderText = "اسم الشاشة";
            this.colDisplayName.MinimumWidth = 140;
            this.colDisplayName.Name = "colDisplayName";
            this.colDisplayName.ReadOnly = true;

            this.colPermissionCode.FillWeight = 100F;
            this.colPermissionCode.HeaderText = "المعرّف";
            this.colPermissionCode.MinimumWidth = 90;
            this.colPermissionCode.Name = "colPermissionCode";
            this.colPermissionCode.ReadOnly = true;

            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(12, 474);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(150, 34);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "حفظ المفضلة";
            this.btnSave.UseVisualStyleBackColor = false;

            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(648, 474);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(120, 34);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "إغلاق";
            this.btnClose.UseVisualStyleBackColor = false;

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(780, 520);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.dgvScreens);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.lblHeader);
            this.MinimumSize = new System.Drawing.Size(680, 440);
            this.Name = "Frm_FavoriteScreens";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "تحديد الشاشات المفضلة - إدارة النظام";
            ((System.ComponentModel.ISupportInitialize)(this.dgvScreens)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private AlRowad_ERP.UI.Controls.AlRowadDataGridView dgvScreens;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colIsFavorite;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModuleName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDisplayName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPermissionCode;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
    }
}
