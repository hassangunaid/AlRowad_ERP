namespace AlRowad_ERP.Forms
{
    partial class Currencies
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
            System.Windows.Forms.Label cur_IDLabel;
            System.Windows.Forms.Label cur_NameLabel;
            System.Windows.Forms.Label cur_SymbolLabel;
            System.Windows.Forms.Label label1;
            System.Windows.Forms.Label label2;
            System.Windows.Forms.Label label4;
            System.Windows.Forms.Label label3;
            System.Windows.Forms.Label label5;
            System.Windows.Forms.Label label6;
            System.Windows.Forms.Panel pnlAuditBar = new System.Windows.Forms.Panel();
            this.iconToolStripButton1 = new FontAwesome.Sharp.IconToolStripButton();
            this.currenciesDataGridView = new System.Windows.Forms.DataGridView();
            this.Cur_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Exchange_Rate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Min_Exchange_Rate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Max_Exchange_Rate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Change_Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Modified_By_Col = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cur_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cur_IDTextBox = new System.Windows.Forms.TextBox();
            this.cur_NameTextBox = new System.Windows.Forms.TextBox();
            this.exchange_RateTextBox = new System.Windows.Forms.TextBox();
            this.cur_SymbolTextBox = new System.Windows.Forms.TextBox();
            this.is_ActiveCheckBox = new System.Windows.Forms.CheckBox();
            this.alRowadToolBar1 = new AlRowad_ERP.UI.Controls.AlRowadToolBar();
            this.iconToolStripButton2 = new FontAwesome.Sharp.IconToolStripButton();
            this.max_RateTextBox = new System.Windows.Forms.TextBox();
            this.min_RateTextBox = new System.Windows.Forms.TextBox();
            this.chk_IsBaseCurrency = new System.Windows.Forms.CheckBox();
            this.chk_IsLocalCurrency = new System.Windows.Forms.CheckBox();
            this.txt_UpdatedAt = new System.Windows.Forms.TextBox();
            this.txt_UpdatedBy = new System.Windows.Forms.TextBox();
            this.txt_CreatedBy = new System.Windows.Forms.TextBox();
            this.txt_CreatedAt = new System.Windows.Forms.TextBox();
            cur_IDLabel = new System.Windows.Forms.Label();
            cur_NameLabel = new System.Windows.Forms.Label();
            cur_SymbolLabel = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            label6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.currenciesDataGridView)).BeginInit();
            pnlAuditBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // alRowadToolBar1
            // 
            this.alRowadToolBar1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.alRowadToolBar1.BackColor = System.Drawing.Color.Transparent;
            this.alRowadToolBar1.Cursor = System.Windows.Forms.Cursors.PanNW;
            this.alRowadToolBar1.Location = new System.Drawing.Point(98, 6);
            this.alRowadToolBar1.Margin = new System.Windows.Forms.Padding(3);
            this.alRowadToolBar1.Name = "alRowadToolBar1";
            this.alRowadToolBar1.Size = new System.Drawing.Size(984, 53);
            this.alRowadToolBar1.TabIndex = 0;
            // 
            // cur_IDLabel
            // 
            cur_IDLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            cur_IDLabel.Location = new System.Drawing.Point(14, 73);
            cur_IDLabel.Name = "cur_IDLabel";
            cur_IDLabel.Size = new System.Drawing.Size(88, 20);
            cur_IDLabel.TabIndex = 1;
            cur_IDLabel.Text = "رقم العملة:";
            cur_IDLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cur_IDTextBox
            // 
            this.cur_IDTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cur_IDTextBox.Location = new System.Drawing.Point(108, 70);
            this.cur_IDTextBox.Name = "cur_IDTextBox";
            this.cur_IDTextBox.Size = new System.Drawing.Size(120, 24);
            this.cur_IDTextBox.TabIndex = 2;
            // 
            // chk_IsBaseCurrency
            // 
            this.chk_IsBaseCurrency.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.chk_IsBaseCurrency.AutoSize = true;
            this.chk_IsBaseCurrency.Location = new System.Drawing.Point(250, 71);
            this.chk_IsBaseCurrency.Name = "chk_IsBaseCurrency";
            this.chk_IsBaseCurrency.Size = new System.Drawing.Size(140, 24);
            this.chk_IsBaseCurrency.TabIndex = 16;
            this.chk_IsBaseCurrency.Text = "العملة الافتراضية";
            this.chk_IsBaseCurrency.UseVisualStyleBackColor = true;
            // 
            // chk_IsLocalCurrency
            // 
            this.chk_IsLocalCurrency.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.chk_IsLocalCurrency.AutoSize = true;
            this.chk_IsLocalCurrency.Location = new System.Drawing.Point(410, 71);
            this.chk_IsLocalCurrency.Name = "chk_IsLocalCurrency";
            this.chk_IsLocalCurrency.Size = new System.Drawing.Size(80, 24);
            this.chk_IsLocalCurrency.TabIndex = 17;
            this.chk_IsLocalCurrency.Text = "محلية";
            this.chk_IsLocalCurrency.UseVisualStyleBackColor = true;
            // 
            // is_ActiveCheckBox
            // 
            this.is_ActiveCheckBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.is_ActiveCheckBox.AutoSize = true;
            this.is_ActiveCheckBox.Location = new System.Drawing.Point(510, 71);
            this.is_ActiveCheckBox.Name = "is_ActiveCheckBox";
            this.is_ActiveCheckBox.Size = new System.Drawing.Size(80, 24);
            this.is_ActiveCheckBox.TabIndex = 10;
            this.is_ActiveCheckBox.Text = "إيقاف";
            this.is_ActiveCheckBox.UseVisualStyleBackColor = true;
            // 
            // cur_NameLabel
            // 
            cur_NameLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            cur_NameLabel.Location = new System.Drawing.Point(14, 105);
            cur_NameLabel.Name = "cur_NameLabel";
            cur_NameLabel.Size = new System.Drawing.Size(88, 20);
            cur_NameLabel.TabIndex = 3;
            cur_NameLabel.Text = "اسم العملة:";
            cur_NameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cur_NameTextBox
            // 
            this.cur_NameTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cur_NameTextBox.Location = new System.Drawing.Point(108, 102);
            this.cur_NameTextBox.Name = "cur_NameTextBox";
            this.cur_NameTextBox.Size = new System.Drawing.Size(170, 24);
            this.cur_NameTextBox.TabIndex = 4;
            // 
            // cur_SymbolLabel
            // 
            cur_SymbolLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            cur_SymbolLabel.Location = new System.Drawing.Point(296, 105);
            cur_SymbolLabel.Name = "cur_SymbolLabel";
            cur_SymbolLabel.Size = new System.Drawing.Size(84, 20);
            cur_SymbolLabel.TabIndex = 5;
            cur_SymbolLabel.Text = "رمز العملة:";
            cur_SymbolLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cur_SymbolTextBox
            // 
            this.cur_SymbolTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cur_SymbolTextBox.Location = new System.Drawing.Point(386, 102);
            this.cur_SymbolTextBox.Name = "cur_SymbolTextBox";
            this.cur_SymbolTextBox.Size = new System.Drawing.Size(120, 24);
            this.cur_SymbolTextBox.TabIndex = 8;
            // 
            // exchange_RateTextBox
            // 
            this.exchange_RateTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.exchange_RateTextBox.Location = new System.Drawing.Point(524, 102);
            this.exchange_RateTextBox.Name = "exchange_RateTextBox";
            this.exchange_RateTextBox.Size = new System.Drawing.Size(160, 24);
            this.exchange_RateTextBox.TabIndex = 6;
            // 
            // label2 (Min Rate)
            // 
            label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            label2.Location = new System.Drawing.Point(14, 137);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(88, 20);
            label2.TabIndex = 11;
            label2.Text = "الحد الأدنى:";
            label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // min_RateTextBox
            // 
            this.min_RateTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.min_RateTextBox.Location = new System.Drawing.Point(108, 134);
            this.min_RateTextBox.Name = "min_RateTextBox";
            this.min_RateTextBox.Size = new System.Drawing.Size(170, 24);
            this.min_RateTextBox.TabIndex = 13;
            // 
            // label1 (Max Rate)
            // 
            label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            label1.Location = new System.Drawing.Point(296, 137);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(84, 20);
            label1.TabIndex = 9;
            label1.Text = "الحد الأعلى:";
            label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // max_RateTextBox
            // 
            this.max_RateTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.max_RateTextBox.Location = new System.Drawing.Point(386, 134);
            this.max_RateTextBox.Name = "max_RateTextBox";
            this.max_RateTextBox.Size = new System.Drawing.Size(170, 24);
            this.max_RateTextBox.TabIndex = 12;
            // 
            // currenciesDataGridView
            // 
            this.currenciesDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.currenciesDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.currenciesDataGridView.ColumnHeadersHeight = 34;
            this.currenciesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.currenciesDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Cur_Name,
            this.Exchange_Rate,
            this.Min_Exchange_Rate,
            this.Max_Exchange_Rate,
            this.Change_Date,
            this.Modified_By_Col,
            this.Cur_ID});
            this.currenciesDataGridView.EnableHeadersVisualStyles = false;
            this.currenciesDataGridView.Location = new System.Drawing.Point(14, 172);
            this.currenciesDataGridView.Margin = new System.Windows.Forms.Padding(3);
            this.currenciesDataGridView.Name = "currenciesDataGridView";
            this.currenciesDataGridView.RowHeadersVisible = false;
            this.currenciesDataGridView.RowHeadersWidth = 42;
            this.currenciesDataGridView.RowTemplate.Height = 26;
            this.currenciesDataGridView.Size = new System.Drawing.Size(1152, 442);
            this.currenciesDataGridView.TabIndex = 0;
            // 
            // Cur_Name
            // 
            this.Cur_Name.HeaderText = "اسم العملة";
            this.Cur_Name.MinimumWidth = 8;
            this.Cur_Name.Name = "Cur_Name";
            // 
            // Exchange_Rate
            // 
            this.Exchange_Rate.HeaderText = "سعر الصرف";
            this.Exchange_Rate.MinimumWidth = 8;
            this.Exchange_Rate.Name = "Exchange_Rate";
            // 
            // Min_Exchange_Rate
            // 
            this.Min_Exchange_Rate.HeaderText = "الحد الأدنى لسعر الصرف";
            this.Min_Exchange_Rate.MinimumWidth = 8;
            this.Min_Exchange_Rate.Name = "Min_Exchange_Rate";
            // 
            // Max_Exchange_Rate
            // 
            this.Max_Exchange_Rate.HeaderText = "الحد الأعلى لسعر الصرف";
            this.Max_Exchange_Rate.MinimumWidth = 8;
            this.Max_Exchange_Rate.Name = "Max_Exchange_Rate";
            // 
            // Change_Date
            // 
            this.Change_Date.HeaderText = "تاريخ التعديل";
            this.Change_Date.MinimumWidth = 8;
            this.Change_Date.Name = "Change_Date";
            // 
            // Modified_By_Col
            // 
            this.Modified_By_Col.DataPropertyName = "ModifiedBy";
            this.Modified_By_Col.HeaderText = "اسم المستخدم";
            this.Modified_By_Col.MinimumWidth = 8;
            this.Modified_By_Col.Name = "Modified_By_Col";
            // 
            // Cur_ID
            // 
            this.Cur_ID.HeaderText = "رقم العملة";
            this.Cur_ID.MinimumWidth = 8;
            this.Cur_ID.Name = "Cur_ID";
            this.Cur_ID.Visible = false;
            // 
            // iconToolStripButton1
            // 
            this.iconToolStripButton1.IconChar = FontAwesome.Sharp.IconChar.None;
            this.iconToolStripButton1.IconColor = System.Drawing.Color.Black;
            this.iconToolStripButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconToolStripButton1.Name = "iconToolStripButton1";
            this.iconToolStripButton1.Size = new System.Drawing.Size(23, 23);
            this.iconToolStripButton1.Text = "iconToolStripButton1";
            // 
            // iconToolStripButton2
            // 
            this.iconToolStripButton2.IconChar = FontAwesome.Sharp.IconChar.None;
            this.iconToolStripButton2.IconColor = System.Drawing.Color.Black;
            this.iconToolStripButton2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconToolStripButton2.Name = "iconToolStripButton2";
            this.iconToolStripButton2.Size = new System.Drawing.Size(23, 23);
            this.iconToolStripButton2.Text = "iconToolStripButton2";
            // 
            // pnlAuditBar
            // 
            pnlAuditBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            pnlAuditBar.BackColor = System.Drawing.Color.FromArgb(238, 242, 247);
            pnlAuditBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlAuditBar.Controls.Add(label3);
            pnlAuditBar.Controls.Add(this.txt_CreatedBy);
            pnlAuditBar.Controls.Add(label6);
            pnlAuditBar.Controls.Add(this.txt_CreatedAt);
            pnlAuditBar.Controls.Add(label5);
            pnlAuditBar.Controls.Add(this.txt_UpdatedBy);
            pnlAuditBar.Controls.Add(label4);
            pnlAuditBar.Controls.Add(this.txt_UpdatedAt);
            pnlAuditBar.Location = new System.Drawing.Point(0, 622);
            pnlAuditBar.Margin = new System.Windows.Forms.Padding(0);
            pnlAuditBar.Name = "pnlAuditBar";
            pnlAuditBar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            pnlAuditBar.Size = new System.Drawing.Size(1180, 58);
            pnlAuditBar.TabIndex = 63;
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
            // 
            // label6 (CreatedAt)
            // 
            label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            label6.Location = new System.Drawing.Point(1070, 34);
            label6.Name = "label6";
            label6.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            label6.Size = new System.Drawing.Size(94, 22);
            label6.TabIndex = 2;
            label6.Text = "تاريخ الإدخال";
            label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            // 
            // label5 (UpdatedBy)
            // 
            label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            label5.Location = new System.Drawing.Point(680, 8);
            label5.Name = "label5";
            label5.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            label5.Size = new System.Drawing.Size(96, 22);
            label5.TabIndex = 4;
            label5.Text = "معدل السجل";
            label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            // 
            // Currencies
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1180, 680);
            this.Controls.Add(pnlAuditBar);
            this.Controls.Add(this.chk_IsLocalCurrency);
            this.Controls.Add(this.chk_IsBaseCurrency);
            this.Controls.Add(label2);
            this.Controls.Add(label1);
            this.Controls.Add(this.min_RateTextBox);
            this.Controls.Add(this.max_RateTextBox);
            this.Controls.Add(this.alRowadToolBar1);
            this.Controls.Add(cur_IDLabel);
            this.Controls.Add(this.cur_IDTextBox);
            this.Controls.Add(cur_NameLabel);
            this.Controls.Add(this.cur_NameTextBox);
            this.Controls.Add(this.exchange_RateTextBox);
            this.Controls.Add(cur_SymbolLabel);
            this.Controls.Add(this.cur_SymbolTextBox);
            this.Controls.Add(this.is_ActiveCheckBox);
            this.Controls.Add(this.currenciesDataGridView);
            this.Margin = new System.Windows.Forms.Padding(3);
            this.MinimumSize = new System.Drawing.Size(1060, 560);
            this.Name = "Currencies";
            this.Text = "تهيئة العملات";
            this.Load += new System.EventHandler(this.CurrenciesForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.currenciesDataGridView)).EndInit();
            pnlAuditBar.ResumeLayout(false);
            pnlAuditBar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private FontAwesome.Sharp.IconToolStripButton iconToolStripButton1;
        private System.Windows.Forms.DataGridView currenciesDataGridView;
        private System.Windows.Forms.TextBox cur_IDTextBox;
        private System.Windows.Forms.TextBox cur_NameTextBox;
        private System.Windows.Forms.TextBox exchange_RateTextBox;
        private System.Windows.Forms.TextBox cur_SymbolTextBox;
        private System.Windows.Forms.CheckBox is_ActiveCheckBox;
        private AlRowad_ERP.UI.Controls.AlRowadToolBar alRowadToolBar1;
        private FontAwesome.Sharp.IconToolStripButton iconToolStripButton2;
        private System.Windows.Forms.TextBox max_RateTextBox;
        private System.Windows.Forms.TextBox min_RateTextBox;
        private System.Windows.Forms.CheckBox chk_IsBaseCurrency;
        private System.Windows.Forms.CheckBox chk_IsLocalCurrency;
        private System.Windows.Forms.TextBox txt_UpdatedAt;
        private System.Windows.Forms.TextBox txt_UpdatedBy;
        private System.Windows.Forms.TextBox txt_CreatedBy;
        private System.Windows.Forms.TextBox txt_CreatedAt;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cur_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Exchange_Rate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Min_Exchange_Rate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Max_Exchange_Rate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Change_Date;
        private System.Windows.Forms.DataGridViewTextBoxColumn Modified_By_Col;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cur_ID;
    }
}