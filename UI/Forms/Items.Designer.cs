namespace AlRowad_ERP.Forms
{
    partial class Items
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
            System.Windows.Forms.Label item_IDLabel;
            System.Windows.Forms.Label item_NameLabel;
            System.Windows.Forms.Label base_Unit_IDLabel;
            System.Windows.Forms.Label default_PriceLabel;
            System.Windows.Forms.Label label4;
            System.Windows.Forms.Label label3;
            System.Windows.Forms.Label label2;
            System.Windows.Forms.Label label1;
            System.Windows.Forms.Panel pnlAuditBar = new System.Windows.Forms.Panel();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.item_IDTextBox = new System.Windows.Forms.TextBox();
            this.item_NameTextBox = new System.Windows.Forms.TextBox();
            this.default_PriceTextBox = new System.Windows.Forms.TextBox();
            this.alRowadToolBar1 = new AlRowad_ERP.UI.Controls.AlRowadToolBar();
            this.cmb_BaseUnit = new System.Windows.Forms.ComboBox();
            this.txt_UpdatedAt = new System.Windows.Forms.TextBox();
            this.txt_UpdatedBy = new System.Windows.Forms.TextBox();
            this.txt_CreatedBy = new System.Windows.Forms.TextBox();
            this.txt_CreatedAt = new System.Windows.Forms.TextBox();
            this.dgv_ItemUnits = new AlRowad_ERP.UI.Controls.AlRowadDataGridView();
            this.Unit_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Unit_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Conversion_Factor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Barcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Sales_Price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Is_Default_Sale = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Is_Default_Purchase = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Is_Active = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            item_IDLabel = new System.Windows.Forms.Label();
            item_NameLabel = new System.Windows.Forms.Label();
            base_Unit_IDLabel = new System.Windows.Forms.Label();
            default_PriceLabel = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_ItemUnits)).BeginInit();
            pnlAuditBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // alRowadToolBar1
            // 
            this.alRowadToolBar1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.alRowadToolBar1.BackColor = System.Drawing.Color.Transparent;
            this.alRowadToolBar1.Cursor = System.Windows.Forms.Cursors.PanNW;
            this.alRowadToolBar1.Location = new System.Drawing.Point(98, 6);
            this.alRowadToolBar1.Name = "alRowadToolBar1";
            this.alRowadToolBar1.Size = new System.Drawing.Size(984, 53);
            this.alRowadToolBar1.TabIndex = 0;
            // 
            // item_IDLabel
            // 
            item_IDLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            item_IDLabel.Location = new System.Drawing.Point(14, 73);
            item_IDLabel.Name = "item_IDLabel";
            item_IDLabel.Size = new System.Drawing.Size(86, 20);
            item_IDLabel.TabIndex = 2;
            item_IDLabel.Text = "رقم الصنف:";
            item_IDLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // item_IDTextBox
            // 
            this.item_IDTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.item_IDTextBox.Location = new System.Drawing.Point(106, 70);
            this.item_IDTextBox.Name = "item_IDTextBox";
            this.item_IDTextBox.Size = new System.Drawing.Size(160, 24);
            this.item_IDTextBox.TabIndex = 3;
            // 
            // default_PriceLabel
            // 
            default_PriceLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            default_PriceLabel.Location = new System.Drawing.Point(440, 73);
            default_PriceLabel.Name = "default_PriceLabel";
            default_PriceLabel.Size = new System.Drawing.Size(130, 20);
            default_PriceLabel.TabIndex = 8;
            default_PriceLabel.Text = "سعر الصنف:";
            default_PriceLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // default_PriceTextBox
            // 
            this.default_PriceTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.default_PriceTextBox.Location = new System.Drawing.Point(576, 70);
            this.default_PriceTextBox.Name = "default_PriceTextBox";
            this.default_PriceTextBox.Size = new System.Drawing.Size(170, 24);
            this.default_PriceTextBox.TabIndex = 9;
            // 
            // item_NameLabel
            // 
            item_NameLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            item_NameLabel.Location = new System.Drawing.Point(14, 105);
            item_NameLabel.Name = "item_NameLabel";
            item_NameLabel.Size = new System.Drawing.Size(86, 20);
            item_NameLabel.TabIndex = 4;
            item_NameLabel.Text = "اسم الصنف:";
            item_NameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // item_NameTextBox
            // 
            this.item_NameTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.item_NameTextBox.Location = new System.Drawing.Point(106, 102);
            this.item_NameTextBox.Name = "item_NameTextBox";
            this.item_NameTextBox.Size = new System.Drawing.Size(314, 24);
            this.item_NameTextBox.TabIndex = 5;
            // 
            // base_Unit_IDLabel
            // 
            base_Unit_IDLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            base_Unit_IDLabel.Location = new System.Drawing.Point(440, 105);
            base_Unit_IDLabel.Name = "base_Unit_IDLabel";
            base_Unit_IDLabel.Size = new System.Drawing.Size(130, 20);
            base_Unit_IDLabel.TabIndex = 6;
            base_Unit_IDLabel.Text = "وحدة الصنف الرئيسية:";
            base_Unit_IDLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmb_BaseUnit
            // 
            this.cmb_BaseUnit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.cmb_BaseUnit.FormattingEnabled = true;
            this.cmb_BaseUnit.Location = new System.Drawing.Point(576, 102);
            this.cmb_BaseUnit.Name = "cmb_BaseUnit";
            this.cmb_BaseUnit.Size = new System.Drawing.Size(170, 24);
            this.cmb_BaseUnit.TabIndex = 11;
            // 
            // dgv_ItemUnits
            // 
            this.dgv_ItemUnits.AllowUserToDeleteRows = false;
            this.dgv_ItemUnits.AllowUserToOrderColumns = true;
            this.dgv_ItemUnits.AllowUserToResizeColumns = false;
            this.dgv_ItemUnits.AllowUserToResizeRows = false;
            this.dgv_ItemUnits.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_ItemUnits.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleVertical;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_ItemUnits.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_ItemUnits.ColumnHeadersHeight = 34;
            this.dgv_ItemUnits.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_ItemUnits.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Unit_ID,
            this.Unit_Name,
            this.Conversion_Factor,
            this.Barcode,
            this.Sales_Price,
            this.Is_Default_Sale,
            this.Is_Default_Purchase,
            this.Is_Active});
            this.dgv_ItemUnits.Cursor = System.Windows.Forms.Cursors.Default;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_ItemUnits.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_ItemUnits.EnableHeadersVisualStyles = false;
            this.dgv_ItemUnits.Location = new System.Drawing.Point(14, 140);
            this.dgv_ItemUnits.Name = "dgv_ItemUnits";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_ItemUnits.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_ItemUnits.RowHeadersVisible = false;
            this.dgv_ItemUnits.RowHeadersWidth = 42;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
            this.dgv_ItemUnits.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgv_ItemUnits.RowTemplate.Height = 26;
            this.dgv_ItemUnits.Size = new System.Drawing.Size(1152, 474);
            this.dgv_ItemUnits.TabIndex = 63;
            // 
            // Unit_ID
            // 
            this.Unit_ID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Unit_ID.HeaderText = "رقم الوحدة";
            this.Unit_ID.MinimumWidth = 8;
            this.Unit_ID.Name = "Unit_ID";
            this.Unit_ID.Visible = false;
            // 
            // Unit_Name
            // 
            this.Unit_Name.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Unit_Name.HeaderText = "الوحدة";
            this.Unit_Name.MinimumWidth = 8;
            this.Unit_Name.Name = "Unit_Name";
            // 
            // Conversion_Factor
            // 
            this.Conversion_Factor.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Conversion_Factor.HeaderText = "العبوة";
            this.Conversion_Factor.MinimumWidth = 8;
            this.Conversion_Factor.Name = "Conversion_Factor";
            // 
            // Barcode
            // 
            this.Barcode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Barcode.HeaderText = "الباركود";
            this.Barcode.MinimumWidth = 8;
            this.Barcode.Name = "Barcode";
            // 
            // Sales_Price
            // 
            this.Sales_Price.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Sales_Price.HeaderText = "سعر البيع";
            this.Sales_Price.MinimumWidth = 8;
            this.Sales_Price.Name = "Sales_Price";
            // 
            // Is_Default_Sale
            // 
            this.Is_Default_Sale.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Is_Default_Sale.HeaderText = "وحدة البيع";
            this.Is_Default_Sale.MinimumWidth = 8;
            this.Is_Default_Sale.Name = "Is_Default_Sale";
            this.Is_Default_Sale.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Is_Default_Sale.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Is_Default_Purchase
            // 
            this.Is_Default_Purchase.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Is_Default_Purchase.HeaderText = "وحدة الشراء";
            this.Is_Default_Purchase.MinimumWidth = 8;
            this.Is_Default_Purchase.Name = "Is_Default_Purchase";
            this.Is_Default_Purchase.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Is_Default_Purchase.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Is_Active
            // 
            this.Is_Active.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Is_Active.HeaderText = "ايقاف";
            this.Is_Active.MinimumWidth = 8;
            this.Is_Active.Name = "Is_Active";
            this.Is_Active.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Is_Active.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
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
            // Items
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1180, 680);
            this.Controls.Add(pnlAuditBar);
            this.Controls.Add(this.dgv_ItemUnits);
            this.Controls.Add(this.cmb_BaseUnit);
            this.Controls.Add(this.alRowadToolBar1);
            this.Controls.Add(item_IDLabel);
            this.Controls.Add(this.item_IDTextBox);
            this.Controls.Add(item_NameLabel);
            this.Controls.Add(this.item_NameTextBox);
            this.Controls.Add(base_Unit_IDLabel);
            this.Controls.Add(default_PriceLabel);
            this.Controls.Add(this.default_PriceTextBox);
            this.Margin = new System.Windows.Forms.Padding(3);
            this.MinimumSize = new System.Drawing.Size(1060, 560);
            this.Name = "Items";
            this.Text = "بيانات الأصناف";
            this.Load += new System.EventHandler(this.Items_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_ItemUnits)).EndInit();
            pnlAuditBar.ResumeLayout(false);
            pnlAuditBar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox item_IDTextBox;
        private System.Windows.Forms.TextBox item_NameTextBox;
        private System.Windows.Forms.TextBox default_PriceTextBox;
        private AlRowad_ERP.UI. Controls.AlRowadToolBar alRowadToolBar1;
        private System.Windows.Forms.ComboBox cmb_BaseUnit;
        private System.Windows.Forms.TextBox txt_UpdatedAt;
        private System.Windows.Forms.TextBox txt_UpdatedBy;
        private System.Windows.Forms.TextBox txt_CreatedBy;
        private System.Windows.Forms.TextBox txt_CreatedAt;
        private AlRowad_ERP.UI.Controls.AlRowadDataGridView dgv_ItemUnits;
        private System.Windows.Forms.DataGridViewTextBoxColumn Unit_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Unit_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Conversion_Factor;
        private System.Windows.Forms.DataGridViewTextBoxColumn Barcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn Sales_Price;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Is_Default_Sale;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Is_Default_Purchase;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Is_Active;
    }
}