namespace AlRowad_ERP.Forms
{
    partial class Suppliers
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
            System.Windows.Forms.Label supp_IDLabel;
            System.Windows.Forms.Label supp_NameLabel;
            System.Windows.Forms.Label supp_PhoneLabel;
            System.Windows.Forms.Label supp_AddressLabel;
            System.Windows.Forms.Label acc_IDLabel;
            System.Windows.Forms.Label label4;
            System.Windows.Forms.Label label3;
            System.Windows.Forms.Label label2;
            System.Windows.Forms.Label label1;
            System.Windows.Forms.Label label5;
            System.Windows.Forms.Panel pnlAuditBar = new System.Windows.Forms.Panel();
            this.txt_Supp_ID = new System.Windows.Forms.TextBox();
            this.txt_Supp_Name = new System.Windows.Forms.TextBox();
            this.txt_Supp_Phone = new System.Windows.Forms.TextBox();
            this.txt_Supp_Address = new System.Windows.Forms.TextBox();
            this.txt_Acc_ID = new System.Windows.Forms.TextBox();
            this.alRowadToolBar1 = new AlRowad_ERP.UI.Controls.AlRowadToolBar();
            this.GrBox_currencies = new System.Windows.Forms.GroupBox();
            this.dgv_currencies = new System.Windows.Forms.DataGridView();
            this.Is_Active = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Cur_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Is_Default = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Is_Frozen = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Cur_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmb_parent_ID = new System.Windows.Forms.ComboBox();
            this.txt_Updated_At = new System.Windows.Forms.TextBox();
            this.txt_UpdatedByName = new System.Windows.Forms.TextBox();
            this.txt_CreatedByName = new System.Windows.Forms.TextBox();
            this.txt_Created_At = new System.Windows.Forms.TextBox();
            this.chk_Is_Farmer = new System.Windows.Forms.CheckBox();
            supp_IDLabel = new System.Windows.Forms.Label();
            supp_NameLabel = new System.Windows.Forms.Label();
            supp_PhoneLabel = new System.Windows.Forms.Label();
            supp_AddressLabel = new System.Windows.Forms.Label();
            acc_IDLabel = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            this.GrBox_currencies.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_currencies)).BeginInit();
            pnlAuditBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // alRowadToolBar1
            // 
            this.alRowadToolBar1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.alRowadToolBar1.BackColor = System.Drawing.Color.Transparent;
            this.alRowadToolBar1.Location = new System.Drawing.Point(98, 6);
            this.alRowadToolBar1.Name = "alRowadToolBar1";
            this.alRowadToolBar1.Size = new System.Drawing.Size(984, 53);
            this.alRowadToolBar1.TabIndex = 0;
            // 
            // label5
            // 
            label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            label5.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            label5.Location = new System.Drawing.Point(14, 73);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(92, 20);
            label5.TabIndex = 1;
            label5.Text = "حساب الأب:";
            label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmb_parent_ID
            // 
            this.cmb_parent_ID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cmb_parent_ID.FormattingEnabled = true;
            this.cmb_parent_ID.Location = new System.Drawing.Point(112, 70);
            this.cmb_parent_ID.Name = "cmb_parent_ID";
            this.cmb_parent_ID.Size = new System.Drawing.Size(220, 24);
            this.cmb_parent_ID.TabIndex = 2;
            // 
            // acc_IDLabel
            // 
            acc_IDLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            acc_IDLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            acc_IDLabel.Location = new System.Drawing.Point(360, 73);
            acc_IDLabel.Name = "acc_IDLabel";
            acc_IDLabel.Size = new System.Drawing.Size(112, 20);
            acc_IDLabel.TabIndex = 3;
            acc_IDLabel.Text = "رقم الحساب:";
            acc_IDLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Acc_ID
            // 
            this.txt_Acc_ID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txt_Acc_ID.Location = new System.Drawing.Point(478, 70);
            this.txt_Acc_ID.Name = "txt_Acc_ID";
            this.txt_Acc_ID.Size = new System.Drawing.Size(190, 24);
            this.txt_Acc_ID.TabIndex = 4;
            // 
            // supp_IDLabel
            // 
            supp_IDLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            supp_IDLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            supp_IDLabel.Location = new System.Drawing.Point(14, 105);
            supp_IDLabel.Name = "supp_IDLabel";
            supp_IDLabel.Size = new System.Drawing.Size(92, 20);
            supp_IDLabel.TabIndex = 5;
            supp_IDLabel.Text = "رقم المورد:";
            supp_IDLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Supp_ID
            // 
            this.txt_Supp_ID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txt_Supp_ID.Location = new System.Drawing.Point(112, 102);
            this.txt_Supp_ID.Name = "txt_Supp_ID";
            this.txt_Supp_ID.Size = new System.Drawing.Size(140, 24);
            this.txt_Supp_ID.TabIndex = 6;
            // 
            // supp_NameLabel
            // 
            supp_NameLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            supp_NameLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            supp_NameLabel.Location = new System.Drawing.Point(360, 105);
            supp_NameLabel.Name = "supp_NameLabel";
            supp_NameLabel.Size = new System.Drawing.Size(112, 20);
            supp_NameLabel.TabIndex = 7;
            supp_NameLabel.Text = "اسم المورد:";
            supp_NameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Supp_Name
            // 
            this.txt_Supp_Name.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txt_Supp_Name.Location = new System.Drawing.Point(478, 102);
            this.txt_Supp_Name.Name = "txt_Supp_Name";
            this.txt_Supp_Name.Size = new System.Drawing.Size(340, 24);
            this.txt_Supp_Name.TabIndex = 8;
            // 
            // supp_PhoneLabel
            // 
            supp_PhoneLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            supp_PhoneLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            supp_PhoneLabel.Location = new System.Drawing.Point(14, 137);
            supp_PhoneLabel.Name = "supp_PhoneLabel";
            supp_PhoneLabel.Size = new System.Drawing.Size(92, 20);
            supp_PhoneLabel.TabIndex = 9;
            supp_PhoneLabel.Text = "رقم التلفون:";
            supp_PhoneLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Supp_Phone
            // 
            this.txt_Supp_Phone.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txt_Supp_Phone.Location = new System.Drawing.Point(112, 134);
            this.txt_Supp_Phone.Name = "txt_Supp_Phone";
            this.txt_Supp_Phone.Size = new System.Drawing.Size(220, 24);
            this.txt_Supp_Phone.TabIndex = 10;
            // 
            // supp_AddressLabel
            // 
            supp_AddressLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            supp_AddressLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            supp_AddressLabel.Location = new System.Drawing.Point(360, 137);
            supp_AddressLabel.Name = "supp_AddressLabel";
            supp_AddressLabel.Size = new System.Drawing.Size(112, 20);
            supp_AddressLabel.TabIndex = 11;
            supp_AddressLabel.Text = "العنوان:";
            supp_AddressLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Supp_Address
            // 
            this.txt_Supp_Address.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txt_Supp_Address.Location = new System.Drawing.Point(478, 134);
            this.txt_Supp_Address.Name = "txt_Supp_Address";
            this.txt_Supp_Address.Size = new System.Drawing.Size(340, 24);
            this.txt_Supp_Address.TabIndex = 12;
            // 
            // chk_Is_Farmer
            // 
            this.chk_Is_Farmer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.chk_Is_Farmer.AutoSize = true;
            this.chk_Is_Farmer.Location = new System.Drawing.Point(850, 102);
            this.chk_Is_Farmer.Name = "chk_Is_Farmer";
            this.chk_Is_Farmer.Size = new System.Drawing.Size(130, 24);
            this.chk_Is_Farmer.TabIndex = 13;
            this.chk_Is_Farmer.Tag = "Is_Farmer";
            this.chk_Is_Farmer.Text = "حساب مزارع";
            this.chk_Is_Farmer.UseVisualStyleBackColor = true;
            // 
            // GrBox_currencies
            // 
            this.GrBox_currencies.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.GrBox_currencies.Controls.Add(this.dgv_currencies);
            this.GrBox_currencies.Location = new System.Drawing.Point(14, 172);
            this.GrBox_currencies.Name = "GrBox_currencies";
            this.GrBox_currencies.Padding = new System.Windows.Forms.Padding(4);
            this.GrBox_currencies.Size = new System.Drawing.Size(1152, 442);
            this.GrBox_currencies.TabIndex = 45;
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
            this.Cur_Name.HeaderText = "اسم العملة";
            this.Cur_Name.MinimumWidth = 8;
            this.Cur_Name.Name = "Cur_Name";
            // 
            // Is_Default
            // 
            this.Is_Default.HeaderText = "العملة الافتراضية ";
            this.Is_Default.MinimumWidth = 8;
            this.Is_Default.Name = "Is_Default";
            this.Is_Default.Width = 150;
            // 
            // Is_Frozen
            // 
            this.Is_Frozen.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Is_Frozen.HeaderText = "توقيف";
            this.Is_Frozen.MinimumWidth = 8;
            this.Is_Frozen.Name = "Is_Frozen";
            this.Is_Frozen.Width = 70;
            // 
            // Cur_ID
            // 
            this.Cur_ID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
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
            pnlAuditBar.Controls.Add(this.txt_CreatedByName);
            pnlAuditBar.Controls.Add(label1);
            pnlAuditBar.Controls.Add(this.txt_Created_At);
            pnlAuditBar.Controls.Add(label2);
            pnlAuditBar.Controls.Add(this.txt_UpdatedByName);
            pnlAuditBar.Controls.Add(label4);
            pnlAuditBar.Controls.Add(this.txt_Updated_At);
            pnlAuditBar.Location = new System.Drawing.Point(0, 622);
            pnlAuditBar.Margin = new System.Windows.Forms.Padding(0);
            pnlAuditBar.Name = "pnlAuditBar";
            pnlAuditBar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            pnlAuditBar.Size = new System.Drawing.Size(1180, 58);
            pnlAuditBar.TabIndex = 65;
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
            // txt_CreatedByName
            // 
            this.txt_CreatedByName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_CreatedByName.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txt_CreatedByName.Location = new System.Drawing.Point(802, 5);
            this.txt_CreatedByName.Name = "txt_CreatedByName";
            this.txt_CreatedByName.ReadOnly = true;
            this.txt_CreatedByName.Size = new System.Drawing.Size(262, 22);
            this.txt_CreatedByName.TabIndex = 1;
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
            // txt_Created_At
            // 
            this.txt_Created_At.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_Created_At.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txt_Created_At.Location = new System.Drawing.Point(802, 31);
            this.txt_Created_At.Name = "txt_Created_At";
            this.txt_Created_At.ReadOnly = true;
            this.txt_Created_At.Size = new System.Drawing.Size(262, 22);
            this.txt_Created_At.TabIndex = 3;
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
            // txt_UpdatedByName
            // 
            this.txt_UpdatedByName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_UpdatedByName.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txt_UpdatedByName.Location = new System.Drawing.Point(412, 5);
            this.txt_UpdatedByName.Name = "txt_UpdatedByName";
            this.txt_UpdatedByName.ReadOnly = true;
            this.txt_UpdatedByName.Size = new System.Drawing.Size(262, 22);
            this.txt_UpdatedByName.TabIndex = 5;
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
            // txt_Updated_At
            // 
            this.txt_Updated_At.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_Updated_At.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txt_Updated_At.Location = new System.Drawing.Point(412, 31);
            this.txt_Updated_At.Name = "txt_Updated_At";
            this.txt_Updated_At.ReadOnly = true;
            this.txt_Updated_At.Size = new System.Drawing.Size(262, 22);
            this.txt_Updated_At.TabIndex = 7;
            // 
            // Suppliers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1180, 680);
            this.Controls.Add(pnlAuditBar);
            this.Controls.Add(label5);
            this.Controls.Add(this.chk_Is_Farmer);
            this.Controls.Add(this.cmb_parent_ID);
            this.Controls.Add(this.GrBox_currencies);
            this.Controls.Add(this.alRowadToolBar1);
            this.Controls.Add(supp_IDLabel);
            this.Controls.Add(this.txt_Supp_ID);
            this.Controls.Add(supp_NameLabel);
            this.Controls.Add(this.txt_Supp_Name);
            this.Controls.Add(supp_PhoneLabel);
            this.Controls.Add(this.txt_Supp_Phone);
            this.Controls.Add(supp_AddressLabel);
            this.Controls.Add(this.txt_Supp_Address);
            this.Controls.Add(acc_IDLabel);
            this.Controls.Add(this.txt_Acc_ID);
            this.Margin = new System.Windows.Forms.Padding(3);
            this.MinimumSize = new System.Drawing.Size(1060, 560);
            this.Name = "Suppliers";
            this.Text = "بيانات الموردين";
            this.Load += new System.EventHandler(this.Suppliers_Load);
            this.GrBox_currencies.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_currencies)).EndInit();
            pnlAuditBar.ResumeLayout(false);
            pnlAuditBar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
        private System.Windows.Forms.TextBox txt_Supp_ID;
        private System.Windows.Forms.TextBox txt_Supp_Name;
        private System.Windows.Forms.TextBox txt_Supp_Phone;
        private System.Windows.Forms.TextBox txt_Supp_Address;
        private System.Windows.Forms.TextBox txt_Acc_ID;
        private AlRowad_ERP.UI.Controls.AlRowadToolBar alRowadToolBar1;
        private System.Windows.Forms.GroupBox GrBox_currencies;
        private System.Windows.Forms.DataGridView dgv_currencies;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Is_Active;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cur_Name;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Is_Default;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Is_Frozen;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cur_ID;
        private System.Windows.Forms.ComboBox cmb_parent_ID;
        private System.Windows.Forms.TextBox txt_Updated_At;
        private System.Windows.Forms.TextBox txt_UpdatedByName;
        private System.Windows.Forms.TextBox txt_CreatedByName;
        private System.Windows.Forms.TextBox txt_Created_At;
        private System.Windows.Forms.CheckBox chk_Is_Farmer;
    }
}