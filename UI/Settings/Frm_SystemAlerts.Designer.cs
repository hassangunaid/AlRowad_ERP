namespace AlRowad_ERP.UI.Settings
{
    partial class Frm_SystemAlerts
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
            this.dgvAlerts = new AlRowad_ERP.UI.Controls.AlRowadDataGridView();
            this.colSeverity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMessage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDetails = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTargetScreen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnOpenScreen = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlerts)).BeginInit();
            this.SuspendLayout();

            this.lblHeader.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHeader.BackColor = System.Drawing.Color.FromArgb(153, 27, 27);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(12, 10);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(936, 30);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Tag = "THEME_IGNORE";
            this.lblHeader.Text = "تنبيهات النظام الرقابية والمحاسبية (الحسابات الوسيطة المعلقة، المستندات غير المسوّاة، والقيود المسودة)";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            altRowStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.dgvAlerts.AllowUserToAddRows = false;
            this.dgvAlerts.AllowUserToDeleteRows = false;
            this.dgvAlerts.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvAlerts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAlerts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAlerts.BackgroundColor = System.Drawing.Color.White;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(41, 79, 122);
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvAlerts.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvAlerts.ColumnHeadersHeight = 34;
            this.dgvAlerts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAlerts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSeverity,
            this.colCategory,
            this.colMessage,
            this.colDetails,
            this.colTargetScreen});
            this.dgvAlerts.EnableHeadersVisualStyles = false;
            this.dgvAlerts.Location = new System.Drawing.Point(12, 48);
            this.dgvAlerts.MultiSelect = false;
            this.dgvAlerts.Name = "dgvAlerts";
            this.dgvAlerts.ReadOnly = true;
            this.dgvAlerts.RowHeadersVisible = false;
            this.dgvAlerts.RowTemplate.Height = 30;
            this.dgvAlerts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAlerts.Size = new System.Drawing.Size(936, 376);
            this.dgvAlerts.TabIndex = 1;

            this.colSeverity.FillWeight = 45F;
            this.colSeverity.HeaderText = "الأهمية";
            this.colSeverity.MinimumWidth = 60;
            this.colSeverity.Name = "colSeverity";
            this.colSeverity.ReadOnly = true;

            this.colCategory.FillWeight = 90F;
            this.colCategory.HeaderText = "التصنيف";
            this.colCategory.MinimumWidth = 100;
            this.colCategory.Name = "colCategory";
            this.colCategory.ReadOnly = true;

            this.colMessage.FillWeight = 160F;
            this.colMessage.HeaderText = "التنبيه";
            this.colMessage.MinimumWidth = 160;
            this.colMessage.Name = "colMessage";
            this.colMessage.ReadOnly = true;

            this.colDetails.FillWeight = 160F;
            this.colDetails.HeaderText = "التفاصيل والإجراء المقترح";
            this.colDetails.MinimumWidth = 160;
            this.colDetails.Name = "colDetails";
            this.colDetails.ReadOnly = true;

            this.colTargetScreen.FillWeight = 95F;
            this.colTargetScreen.HeaderText = "الشاشة المرتبطة";
            this.colTargetScreen.MinimumWidth = 100;
            this.colTargetScreen.Name = "colTargetScreen";
            this.colTargetScreen.ReadOnly = true;

            this.btnOpenScreen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOpenScreen.BackColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnOpenScreen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenScreen.ForeColor = System.Drawing.Color.White;
            this.btnOpenScreen.Location = new System.Drawing.Point(12, 434);
            this.btnOpenScreen.Name = "btnOpenScreen";
            this.btnOpenScreen.Size = new System.Drawing.Size(175, 34);
            this.btnOpenScreen.TabIndex = 2;
            this.btnOpenScreen.Text = "فتح الشاشة المرتبطة";
            this.btnOpenScreen.UseVisualStyleBackColor = false;

            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(198, 434);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(130, 34);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "تحديث الفحص";
            this.btnRefresh.UseVisualStyleBackColor = false;

            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(828, 434);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(120, 34);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "إغلاق";
            this.btnClose.UseVisualStyleBackColor = false;

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(960, 480);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnOpenScreen);
            this.Controls.Add(this.dgvAlerts);
            this.Controls.Add(this.lblHeader);
            this.MinimumSize = new System.Drawing.Size(800, 420);
            this.Name = "Frm_SystemAlerts";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "التنبيهات الرقابية والمحاسبية - نظام الرواد ERP";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlerts)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblHeader;
        private AlRowad_ERP.UI.Controls.AlRowadDataGridView dgvAlerts;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSeverity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMessage;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTargetScreen;
        private System.Windows.Forms.Button btnOpenScreen;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnClose;
    }
}
