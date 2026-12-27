namespace AlRowad_ERP.HelpForms
{
    partial class Frm_QuickScreenNavigator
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
            this.lblHeader = new System.Windows.Forms.Label();
            this.tlpFilter = new System.Windows.Forms.TableLayoutPanel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblModule = new System.Windows.Forms.Label();
            this.cmbModule = new System.Windows.Forms.ComboBox();
            this.dgvScreens = new System.Windows.Forms.DataGridView();
            this.colModuleName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDisplayName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tlpFooter = new System.Windows.Forms.TableLayoutPanel();
            this.lblCount = new System.Windows.Forms.Label();
            this.flpButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnOpen = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.tlpRoot.SuspendLayout();
            this.tlpFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScreens)).BeginInit();
            this.tlpFooter.SuspendLayout();
            this.flpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpRoot
            // 
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.lblHeader, 0, 0);
            this.tlpRoot.Controls.Add(this.tlpFilter, 0, 1);
            this.tlpRoot.Controls.Add(this.dgvScreens, 0, 2);
            this.tlpRoot.Controls.Add(this.tlpFooter, 0, 3);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Location = new System.Drawing.Point(0, 0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Padding = new System.Windows.Forms.Padding(12);
            this.tlpRoot.RowCount = 4;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRoot.Size = new System.Drawing.Size(760, 520);
            this.tlpRoot.TabIndex = 0;
            // 
            // lblHeader
            // 
            this.lblHeader.BackColor = System.Drawing.Color.FromArgb(26, 58, 95);
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(15, 15);
            this.lblHeader.Margin = new System.Windows.Forms.Padding(3, 3, 3, 6);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblHeader.Size = new System.Drawing.Size(730, 33);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Tag = "THEME_IGNORE";
            this.lblHeader.Text = "الانتقال السريع — تظهر الشاشات المصرّح لك بفتحها فقط";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tlpFilter
            // 
            this.tlpFilter.AutoSize = true;
            this.tlpFilter.ColumnCount = 4;
            this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFilter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpFilter.Controls.Add(this.lblSearch, 0, 0);
            this.tlpFilter.Controls.Add(this.txtSearch, 1, 0);
            this.tlpFilter.Controls.Add(this.lblModule, 2, 0);
            this.tlpFilter.Controls.Add(this.cmbModule, 3, 0);
            this.tlpFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFilter.Location = new System.Drawing.Point(15, 57);
            this.tlpFilter.Margin = new System.Windows.Forms.Padding(3, 3, 3, 8);
            this.tlpFilter.Name = "tlpFilter";
            this.tlpFilter.RowCount = 1;
            this.tlpFilter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFilter.Size = new System.Drawing.Size(730, 38);
            this.tlpFilter.TabIndex = 1;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSearch.Margin = new System.Windows.Forms.Padding(4, 6, 6, 4);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(48, 28);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "بحث:";
            this.lblSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSearch
            // 
            this.txtSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4, 5, 10, 4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(320, 30);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtSearch_KeyDown);
            this.txtSearch.TextChanged += new System.EventHandler(this.FilterControls_Changed);
            // 
            // lblModule
            // 
            this.lblModule.AutoSize = true;
            this.lblModule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblModule.Margin = new System.Windows.Forms.Padding(6, 6, 6, 4);
            this.lblModule.Name = "lblModule";
            this.lblModule.Size = new System.Drawing.Size(58, 28);
            this.lblModule.TabIndex = 2;
            this.lblModule.Text = "الإدارة:";
            this.lblModule.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbModule
            // 
            this.cmbModule.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbModule.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbModule.FormattingEnabled = true;
            this.cmbModule.Margin = new System.Windows.Forms.Padding(4, 5, 4, 4);
            this.cmbModule.Name = "cmbModule";
            this.cmbModule.Size = new System.Drawing.Size(230, 30);
            this.cmbModule.TabIndex = 3;
            this.cmbModule.SelectedIndexChanged += new System.EventHandler(this.FilterControls_Changed);
            // 
            // dgvScreens
            // 
            this.dgvScreens.AllowUserToAddRows = false;
            this.dgvScreens.AllowUserToDeleteRows = false;
            this.dgvScreens.AllowUserToResizeRows = false;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(247, 250, 253);
            this.dgvScreens.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvScreens.AutoGenerateColumns = false;
            this.dgvScreens.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvScreens.BackgroundColor = System.Drawing.Color.White;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(41, 79, 122);
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvScreens.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvScreens.ColumnHeadersHeight = 36;
            this.dgvScreens.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colModuleName,
            this.colDisplayName});
            this.dgvScreens.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvScreens.EnableHeadersVisualStyles = false;
            this.dgvScreens.Location = new System.Drawing.Point(15, 106);
            this.dgvScreens.Margin = new System.Windows.Forms.Padding(3, 3, 3, 8);
            this.dgvScreens.MultiSelect = false;
            this.dgvScreens.Name = "dgvScreens";
            this.dgvScreens.ReadOnly = true;
            this.dgvScreens.RowHeadersVisible = false;
            this.dgvScreens.RowTemplate.Height = 34;
            this.dgvScreens.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvScreens.Size = new System.Drawing.Size(730, 342);
            this.dgvScreens.TabIndex = 2;
            this.dgvScreens.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvScreens_CellDoubleClick);
            this.dgvScreens.KeyDown += new System.Windows.Forms.KeyEventHandler(this.DgvScreens_KeyDown);
            // 
            // colModuleName
            // 
            this.colModuleName.DataPropertyName = "ModuleName";
            this.colModuleName.FillWeight = 38F;
            this.colModuleName.HeaderText = "الإدارة / الوحدة";
            this.colModuleName.MinimumWidth = 140;
            this.colModuleName.Name = "colModuleName";
            this.colModuleName.ReadOnly = true;
            // 
            // colDisplayName
            // 
            this.colDisplayName.DataPropertyName = "DisplayName";
            this.colDisplayName.FillWeight = 62F;
            this.colDisplayName.HeaderText = "اسم الشاشة";
            this.colDisplayName.MinimumWidth = 220;
            this.colDisplayName.Name = "colDisplayName";
            this.colDisplayName.ReadOnly = true;
            // 
            // tlpFooter
            // 
            this.tlpFooter.AutoSize = true;
            this.tlpFooter.ColumnCount = 2;
            this.tlpFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpFooter.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFooter.Controls.Add(this.lblCount, 0, 0);
            this.tlpFooter.Controls.Add(this.flpButtons, 1, 0);
            this.tlpFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFooter.Location = new System.Drawing.Point(15, 459);
            this.tlpFooter.Margin = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.tlpFooter.Name = "tlpFooter";
            this.tlpFooter.RowCount = 1;
            this.tlpFooter.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpFooter.Size = new System.Drawing.Size(730, 46);
            this.tlpFooter.TabIndex = 3;
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(90, 102, 115);
            this.lblCount.Margin = new System.Windows.Forms.Padding(3, 8, 3, 3);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(430, 35);
            this.lblCount.TabIndex = 0;
            this.lblCount.Text = "الشاشات المتاحة: 0";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flpButtons
            // 
            this.flpButtons.AutoSize = true;
            this.flpButtons.Controls.Add(this.btnOpen);
            this.flpButtons.Controls.Add(this.btnClose);
            this.flpButtons.Margin = new System.Windows.Forms.Padding(0);
            this.flpButtons.Name = "flpButtons";
            this.flpButtons.Size = new System.Drawing.Size(294, 46);
            this.flpButtons.TabIndex = 1;
            // 
            // btnOpen
            // 
            this.btnOpen.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnOpen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOpen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpen.ForeColor = System.Drawing.Color.White;
            this.btnOpen.Margin = new System.Windows.Forms.Padding(4, 3, 8, 3);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(160, 40);
            this.btnOpen.TabIndex = 0;
            this.btnOpen.Tag = "THEME_IGNORE";
            this.btnOpen.Text = "فتح الشاشة";
            this.btnOpen.UseVisualStyleBackColor = false;
            this.btnOpen.Click += new System.EventHandler(this.BtnOpen_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(112, 40);
            this.btnClose.TabIndex = 1;
            this.btnClose.Tag = "THEME_IGNORE";
            this.btnClose.Text = "إغلاق";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // Frm_QuickScreenNavigator
            // 
            this.AcceptButton = this.btnOpen;
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(760, 520);
            this.Controls.Add(this.tlpRoot);
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(600, 420);
            this.Name = "Frm_QuickScreenNavigator";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "الانتقال السريع بين الشاشات";
            this.tlpRoot.ResumeLayout(false);
            this.tlpRoot.PerformLayout();
            this.tlpFilter.ResumeLayout(false);
            this.tlpFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScreens)).EndInit();
            this.tlpFooter.ResumeLayout(false);
            this.tlpFooter.PerformLayout();
            this.flpButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.TableLayoutPanel tlpFilter;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblModule;
        private System.Windows.Forms.ComboBox cmbModule;
        private System.Windows.Forms.DataGridView dgvScreens;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModuleName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDisplayName;
        private System.Windows.Forms.TableLayoutPanel tlpFooter;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.FlowLayoutPanel flpButtons;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Button btnClose;
    }
}
