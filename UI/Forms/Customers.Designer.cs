namespace AlRowad_ERP.Forms
{
    partial class Customers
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
            System.Windows.Forms.Label acc_IDLabel;
            System.Windows.Forms.Label cust_AddressLabel;
            System.Windows.Forms.Label cust_PhoneLabel;
            System.Windows.Forms.Label cust_NameLabel;
            System.Windows.Forms.Label cust_IDLabel;
            System.Windows.Forms.Label parent_IDLabel;
            System.Windows.Forms.Label label4;
            System.Windows.Forms.Label label3;
            System.Windows.Forms.Label label2;
            System.Windows.Forms.Label label1;
            System.Windows.Forms.Panel pnlAuditBar = new System.Windows.Forms.Panel();
            this.acc_ID = new System.Windows.Forms.TextBox();
            this.cust_Address = new System.Windows.Forms.TextBox();
            this.cust_Phone = new System.Windows.Forms.TextBox();
            this.cust_Name = new System.Windows.Forms.TextBox();
            this.cust_ID = new System.Windows.Forms.TextBox();
            this.alRowadToolBar = new AlRowad_ERP.UI.Controls.AlRowadToolBar();
            this.cmb_parent_ID = new System.Windows.Forms.ComboBox();
            this.GrBox_currencies = new System.Windows.Forms.GroupBox();
            this.dgv_currencies = new System.Windows.Forms.DataGridView();
            this.Is_Active = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Cur_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Is_Default = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Is_Frozen = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Cur_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txt_UpdatedAt = new System.Windows.Forms.TextBox();
            this.txt_UpdatedBy = new System.Windows.Forms.TextBox();
            this.txt_CreatedBy = new System.Windows.Forms.TextBox();
            this.txt_CreatedAt = new System.Windows.Forms.TextBox();
            this.chk_IsAuctionBuyer = new System.Windows.Forms.CheckBox();
            acc_IDLabel = new System.Windows.Forms.Label();
            cust_AddressLabel = new System.Windows.Forms.Label();
            cust_PhoneLabel = new System.Windows.Forms.Label();
            cust_NameLabel = new System.Windows.Forms.Label();
            cust_IDLabel = new System.Windows.Forms.Label();
            parent_IDLabel = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            this.GrBox_currencies.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_currencies)).BeginInit();
            pnlAuditBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // alRowadToolBar
            // 
            this.alRowadToolBar.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.alRowadToolBar.BackColor = System.Drawing.Color.Transparent;
            this.alRowadToolBar.Location = new System.Drawing.Point(98, 6);
            this.alRowadToolBar.Name = "alRowadToolBar";
            this.alRowadToolBar.Size = new System.Drawing.Size(984, 53);
            this.alRowadToolBar.TabIndex = 0;
            // 
            // parent_IDLabel
            // 
            parent_IDLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            parent_IDLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            parent_IDLabel.Location = new System.Drawing.Point(14, 73);
            parent_IDLabel.Name = "parent_IDLabel";
            parent_IDLabel.Size = new System.Drawing.Size(92, 20);
            parent_IDLabel.TabIndex = 1;
            parent_IDLabel.Text = "حساب الأب:";
            parent_IDLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmb_parent_ID
            // 
            this.cmb_parent_ID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cmb_parent_ID.FormattingEnabled = true;
            this.cmb_parent_ID.Location = new System.Drawing.Point(112, 70);
            this.cmb_parent_ID.Name = "cmb_parent_ID";
            this.cmb_parent_ID.Size = new System.Drawing.Size(220, 24);
            this.cmb_parent_ID.TabIndex = 2;
            this.cmb_parent_ID.SelectedIndexChanged += new System.EventHandler(this.cmb_parent_ID_SelectedIndexChanged);
            // 
            // acc_IDLabel
            // 
            acc_IDLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            acc_IDLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            acc_IDLabel.Location = new System.Drawing.Point(360, 73);
            acc_IDLabel.Name = "acc_IDLabel";
            acc_IDLabel.Size = new System.Drawing.Size(112, 20);
            acc_IDLabel.TabIndex = 3;
            acc_IDLabel.Text = "رقم حساب العميل:";
            acc_IDLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // acc_ID
            // 
            this.acc_ID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.acc_ID.Location = new System.Drawing.Point(478, 70);
            this.acc_ID.Name = "acc_ID";
            this.acc_ID.Size = new System.Drawing.Size(190, 24);
            this.acc_ID.TabIndex = 4;
            this.acc_ID.Tag = "Acc_ID";
            // 
            // cust_IDLabel
            // 
            cust_IDLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            cust_IDLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cust_IDLabel.Location = new System.Drawing.Point(14, 105);
            cust_IDLabel.Name = "cust_IDLabel";
            cust_IDLabel.Size = new System.Drawing.Size(92, 20);
            cust_IDLabel.TabIndex = 5;
            cust_IDLabel.Text = "رقم العميل:";
            cust_IDLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cust_ID
            // 
            this.cust_ID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cust_ID.Location = new System.Drawing.Point(112, 102);
            this.cust_ID.Name = "cust_ID";
            this.cust_ID.Size = new System.Drawing.Size(140, 24);
            this.cust_ID.TabIndex = 6;
            this.cust_ID.Tag = "Cust_ID";
            // 
            // cust_NameLabel
            // 
            cust_NameLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            cust_NameLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cust_NameLabel.Location = new System.Drawing.Point(360, 105);
            cust_NameLabel.Name = "cust_NameLabel";
            cust_NameLabel.Size = new System.Drawing.Size(112, 20);
            cust_NameLabel.TabIndex = 7;
            cust_NameLabel.Text = "اسم العميل:";
            cust_NameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cust_Name
            // 
            this.cust_Name.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cust_Name.Location = new System.Drawing.Point(478, 102);
            this.cust_Name.Name = "cust_Name";
            this.cust_Name.Size = new System.Drawing.Size(340, 24);
            this.cust_Name.TabIndex = 8;
            this.cust_Name.Tag = "Cust_Name";
            // 
            // cust_PhoneLabel
            // 
            cust_PhoneLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            cust_PhoneLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cust_PhoneLabel.Location = new System.Drawing.Point(14, 137);
            cust_PhoneLabel.Name = "cust_PhoneLabel";
            cust_PhoneLabel.Size = new System.Drawing.Size(92, 20);
            cust_PhoneLabel.TabIndex = 9;
            cust_PhoneLabel.Text = "رقم التلفون:";
            cust_PhoneLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cust_Phone
            // 
            this.cust_Phone.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cust_Phone.Location = new System.Drawing.Point(112, 134);
            this.cust_Phone.Name = "cust_Phone";
            this.cust_Phone.Size = new System.Drawing.Size(220, 24);
            this.cust_Phone.TabIndex = 10;
            this.cust_Phone.Tag = "Cust_Phone";
            // 
            // cust_AddressLabel
            // 
            cust_AddressLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            cust_AddressLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            cust_AddressLabel.Location = new System.Drawing.Point(360, 137);
            cust_AddressLabel.Name = "cust_AddressLabel";
            cust_AddressLabel.Size = new System.Drawing.Size(112, 20);
            cust_AddressLabel.TabIndex = 11;
            cust_AddressLabel.Text = "عنوان العميل:";
            cust_AddressLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cust_Address
            // 
            this.cust_Address.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cust_Address.Location = new System.Drawing.Point(478, 134);
            this.cust_Address.Name = "cust_Address";
            this.cust_Address.Size = new System.Drawing.Size(340, 24);
            this.cust_Address.TabIndex = 12;
            this.cust_Address.Tag = "Cust_Address";
            // 
            // chk_IsAuctionBuyer
            // 
            this.chk_IsAuctionBuyer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.chk_IsAuctionBuyer.AutoSize = true;
            this.chk_IsAuctionBuyer.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chk_IsAuctionBuyer.Location = new System.Drawing.Point(850, 102);
            this.chk_IsAuctionBuyer.Name = "chk_IsAuctionBuyer";
            this.chk_IsAuctionBuyer.Size = new System.Drawing.Size(210, 24);
            this.chk_IsAuctionBuyer.TabIndex = 13;
            this.chk_IsAuctionBuyer.Tag = "Is_Auction_Buyer";
            this.chk_IsAuctionBuyer.Text = "عميل مزاد (وحدة الوكالات)";
            this.chk_IsAuctionBuyer.UseVisualStyleBackColor = true;
            // 
            // GrBox_currencies
            // 
            this.GrBox_currencies.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.GrBox_currencies.Controls.Add(this.dgv_currencies);
            this.GrBox_currencies.Location = new System.Drawing.Point(14, 172);
            this.GrBox_currencies.Name = "GrBox_currencies";
            this.GrBox_currencies.Padding = new System.Windows.Forms.Padding(4);
            this.GrBox_currencies.Size = new System.Drawing.Size(1152, 442);
            this.GrBox_currencies.TabIndex = 44;
            this.GrBox_currencies.TabStop = false;
            this.GrBox_currencies.Text = "العملات";
            // 
            // dgv_currencies
            // 
            this.dgv_currencies.AllowUserToAddRows = false;
            this.dgv_currencies.ColumnHeadersHeight = 32;
            this.dgv_currencies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_currencies.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Is_Active,
            this.Cur_Name,
            this.Is_Default,
            this.Is_Frozen,
            this.Cur_ID});
            this.dgv_currencies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_currencies.Location = new System.Drawing.Point(4, 20);
            this.dgv_currencies.Name = "dgv_currencies";
            this.dgv_currencies.RowHeadersVisible = false;
            this.dgv_currencies.RowHeadersWidth = 42;
            this.dgv_currencies.RowTemplate.Height = 26;
            this.dgv_currencies.Size = new System.Drawing.Size(1144, 418);
            this.dgv_currencies.TabIndex = 1;
            // 
            // Is_Active
            // 
            this.Is_Active.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Is_Active.DataPropertyName = "Is_Active";
            this.Is_Active.HeaderText = "▣";
            this.Is_Active.MinimumWidth = 8;
            this.Is_Active.Name = "Is_Active";
            this.Is_Active.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Is_Active.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Is_Active.Width = 65;
            // 
            // Cur_Name
            // 
            this.Cur_Name.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Cur_Name.DataPropertyName = "Cur_Name";
            this.Cur_Name.HeaderText = "اسم العملة";
            this.Cur_Name.MinimumWidth = 8;
            this.Cur_Name.Name = "Cur_Name";
            // 
            // Is_Default
            // 
            this.Is_Default.DataPropertyName = "Is_Default";
            this.Is_Default.HeaderText = "العملة الافتراضية ";
            this.Is_Default.MinimumWidth = 8;
            this.Is_Default.Name = "Is_Default";
            this.Is_Default.Width = 150;
            // 
            // Is_Frozen
            // 
            this.Is_Frozen.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Is_Frozen.DataPropertyName = "Is_Frozen";
            this.Is_Frozen.HeaderText = "توقيف";
            this.Is_Frozen.MinimumWidth = 8;
            this.Is_Frozen.Name = "Is_Frozen";
            this.Is_Frozen.Width = 70;
            // 
            // Cur_ID
            // 
            this.Cur_ID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Cur_ID.DataPropertyName = "Cur_ID";
            this.Cur_ID.HeaderText = "رقم العملة";
            this.Cur_ID.MinimumWidth = 8;
            this.Cur_ID.Name = "Cur_ID";
            this.Cur_ID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Cur_ID.Visible = false;
            this.Cur_ID.Width = 150;
            // 
            // pnlAuditBar
            // 
            pnlAuditBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            pnlAuditBar.BackColor = System.Drawing.Color.FromArgb(238, 242, 247);
            pnlAuditBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlAuditBar.Controls.Add(label3);
            pnlAuditBar.Controls.Add(this.txt_CreatedBy);
            pnlAuditBar.Controls.Add(label1);
            pnlAuditBar.Controls.Add(this.txt_CreatedAt);
            pnlAuditBar.Controls.Add(label2);
            pnlAuditBar.Controls.Add(this.txt_UpdatedBy);
            pnlAuditBar.Controls.Add(label4);
            pnlAuditBar.Controls.Add(this.txt_UpdatedAt);
            pnlAuditBar.Location = new System.Drawing.Point(0, 622);
            pnlAuditBar.Margin = new System.Windows.Forms.Padding(0);
            pnlAuditBar.Name = "pnlAuditBar";
            pnlAuditBar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            pnlAuditBar.Size = new System.Drawing.Size(1180, 58);
            pnlAuditBar.TabIndex = 64;
            pnlAuditBar.Tag = "ONYX_AUDIT_FOOTER";
            // 
            // label3 (CreatedBy)
            // 
            label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            label3.Location = new System.Drawing.Point(1070, 8);
            label3.Name = "label3";
            label3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            label3.Size = new System.Drawing.Size(94, 22);
            label3.TabIndex = 0;
            label3.Text = "مدخل السجل";
            label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_CreatedBy
            // 
            this.txt_CreatedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_CreatedBy.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txt_CreatedBy.Location = new System.Drawing.Point(802, 5);
            this.txt_CreatedBy.Name = "txt_CreatedBy";
            this.txt_CreatedBy.ReadOnly = true;
            this.txt_CreatedBy.Size = new System.Drawing.Size(262, 22);
            this.txt_CreatedBy.TabIndex = 1;
            this.txt_CreatedBy.Tag = "Created_By";
            // 
            // label1 (CreatedAt)
            // 
            label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            label1.Location = new System.Drawing.Point(1070, 34);
            label1.Name = "label1";
            label1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            label1.Size = new System.Drawing.Size(94, 22);
            label1.TabIndex = 2;
            label1.Text = "تاريخ الإدخال";
            label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_CreatedAt
            // 
            this.txt_CreatedAt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_CreatedAt.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txt_CreatedAt.Location = new System.Drawing.Point(802, 31);
            this.txt_CreatedAt.Name = "txt_CreatedAt";
            this.txt_CreatedAt.ReadOnly = true;
            this.txt_CreatedAt.Size = new System.Drawing.Size(262, 22);
            this.txt_CreatedAt.TabIndex = 3;
            this.txt_CreatedAt.Tag = "Created_At";
            // 
            // label2 (UpdatedBy)
            // 
            label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            label2.Location = new System.Drawing.Point(680, 8);
            label2.Name = "label2";
            label2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            label2.Size = new System.Drawing.Size(96, 22);
            label2.TabIndex = 4;
            label2.Text = "معدل السجل";
            label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_UpdatedBy
            // 
            this.txt_UpdatedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_UpdatedBy.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txt_UpdatedBy.Location = new System.Drawing.Point(412, 5);
            this.txt_UpdatedBy.Name = "txt_UpdatedBy";
            this.txt_UpdatedBy.ReadOnly = true;
            this.txt_UpdatedBy.Size = new System.Drawing.Size(262, 22);
            this.txt_UpdatedBy.TabIndex = 5;
            this.txt_UpdatedBy.Tag = "Updated_By";
            // 
            // label4 (UpdatedAt)
            // 
            label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            label4.Location = new System.Drawing.Point(680, 34);
            label4.Name = "label4";
            label4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            label4.Size = new System.Drawing.Size(96, 22);
            label4.TabIndex = 6;
            label4.Text = "تاريخ التعديل";
            label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_UpdatedAt
            // 
            this.txt_UpdatedAt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_UpdatedAt.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txt_UpdatedAt.Location = new System.Drawing.Point(412, 31);
            this.txt_UpdatedAt.Name = "txt_UpdatedAt";
            this.txt_UpdatedAt.ReadOnly = true;
            this.txt_UpdatedAt.Size = new System.Drawing.Size(262, 22);
            this.txt_UpdatedAt.TabIndex = 7;
            this.txt_UpdatedAt.Tag = "Updated_At";
            // 
            // Customers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1180, 680);
            this.Controls.Add(pnlAuditBar);
            this.Controls.Add(this.chk_IsAuctionBuyer);
            this.Controls.Add(this.GrBox_currencies);
            this.Controls.Add(parent_IDLabel);
            this.Controls.Add(this.cmb_parent_ID);
            this.Controls.Add(this.alRowadToolBar);
            this.Controls.Add(cust_IDLabel);
            this.Controls.Add(this.cust_ID);
            this.Controls.Add(cust_NameLabel);
            this.Controls.Add(this.cust_Name);
            this.Controls.Add(cust_PhoneLabel);
            this.Controls.Add(this.cust_Phone);
            this.Controls.Add(cust_AddressLabel);
            this.Controls.Add(this.cust_Address);
            this.Controls.Add(acc_IDLabel);
            this.Controls.Add(this.acc_ID);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Margin = new System.Windows.Forms.Padding(3);
            this.MinimumSize = new System.Drawing.Size(1060, 560);
            this.Name = "Customers";
            this.Text = "تهيئة العملاء";
            this.Load += new System.EventHandler(this.Customers_Load);
            this.GrBox_currencies.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_currencies)).EndInit();
            pnlAuditBar.ResumeLayout(false);
            pnlAuditBar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
        private System.Windows.Forms.TextBox acc_ID;
        private System.Windows.Forms.TextBox cust_Address;
        private System.Windows.Forms.TextBox cust_Phone;
        private System.Windows.Forms.TextBox cust_Name;
        private System.Windows.Forms.TextBox cust_ID;
        private AlRowad_ERP.UI.Controls.AlRowadToolBar alRowadToolBar;
        private System.Windows.Forms.ComboBox cmb_parent_ID;
        private System.Windows.Forms.GroupBox GrBox_currencies;
        private System.Windows.Forms.DataGridView dgv_currencies;
        private System.Windows.Forms.TextBox txt_UpdatedAt;
        private System.Windows.Forms.TextBox txt_UpdatedBy;
        private System.Windows.Forms.TextBox txt_CreatedBy;
        private System.Windows.Forms.TextBox txt_CreatedAt;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Is_Active;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cur_Name;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Is_Default;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Is_Frozen;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cur_ID;
        private System.Windows.Forms.CheckBox chk_IsAuctionBuyer;
    }
}