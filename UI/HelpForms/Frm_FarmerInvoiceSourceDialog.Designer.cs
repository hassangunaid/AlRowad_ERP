namespace AlRowad_ERP.Forms
{
    partial class Frm_FarmerInvoiceSourceDialog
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lbl_GroupBy = new System.Windows.Forms.Label();
            this.cmb_GroupBy = new System.Windows.Forms.ComboBox();
            this.lbl_ItemFilter = new System.Windows.Forms.Label();
            this.cmb_ItemFilter = new System.Windows.Forms.ComboBox();
            this.chk_UseDateFilter = new System.Windows.Forms.CheckBox();
            this.dtp_FromDate = new AlRowad_ERP.UI.Controls.AlRowadDateTextBox();
            this.lbl_ToDate = new System.Windows.Forms.Label();
            this.dtp_ToDate = new AlRowad_ERP.UI.Controls.AlRowadDateTextBox();
            this.chk_SelectAll = new System.Windows.Forms.CheckBox();
            this.dgv_AvailableLines = new AlRowad_ERP.UI.Controls.AlRowadDataGridView();
            this.Col_Select = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Col_SourceDetailID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_ShipmentCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_ReceiptDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Driver = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Vehicle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_ItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_ItemID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_UnitName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_UnitID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Quantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_ActualPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Discount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Expense = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Net = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lbl_Summary = new System.Windows.Forms.Label();
            this.btn_OK = new System.Windows.Forms.Button();
            this.btn_Cancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_AvailableLines)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_GroupBy
            // 
            this.lbl_GroupBy.Location = new System.Drawing.Point(12, 14);
            this.lbl_GroupBy.Name = "lbl_GroupBy";
            this.lbl_GroupBy.Size = new System.Drawing.Size(88, 32);
            this.lbl_GroupBy.TabIndex = 0;
            this.lbl_GroupBy.Text = "تجميع حسب:";
            this.lbl_GroupBy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmb_GroupBy
            // 
            this.cmb_GroupBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_GroupBy.FormattingEnabled = true;
            this.cmb_GroupBy.Location = new System.Drawing.Point(104, 14);
            this.cmb_GroupBy.Name = "cmb_GroupBy";
            this.cmb_GroupBy.Size = new System.Drawing.Size(175, 32);
            this.cmb_GroupBy.TabIndex = 1;
            // 
            // lbl_ItemFilter
            // 
            this.lbl_ItemFilter.Location = new System.Drawing.Point(288, 14);
            this.lbl_ItemFilter.Name = "lbl_ItemFilter";
            this.lbl_ItemFilter.Size = new System.Drawing.Size(58, 32);
            this.lbl_ItemFilter.TabIndex = 2;
            this.lbl_ItemFilter.Text = "الصنف:";
            this.lbl_ItemFilter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmb_ItemFilter
            // 
            this.cmb_ItemFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_ItemFilter.FormattingEnabled = true;
            this.cmb_ItemFilter.Location = new System.Drawing.Point(350, 14);
            this.cmb_ItemFilter.Name = "cmb_ItemFilter";
            this.cmb_ItemFilter.Size = new System.Drawing.Size(190, 32);
            this.cmb_ItemFilter.TabIndex = 3;
            // 
            // chk_UseDateFilter
            // 
            this.chk_UseDateFilter.Location = new System.Drawing.Point(550, 14);
            this.chk_UseDateFilter.Name = "chk_UseDateFilter";
            this.chk_UseDateFilter.Size = new System.Drawing.Size(120, 32);
            this.chk_UseDateFilter.TabIndex = 4;
            this.chk_UseDateFilter.Text = "تصفية تاريخ:";
            this.chk_UseDateFilter.UseVisualStyleBackColor = true;
            // 
            // dtp_FromDate
            // 
            this.dtp_FromDate.Location = new System.Drawing.Point(674, 14);
            this.dtp_FromDate.Name = "dtp_FromDate";
            this.dtp_FromDate.Size = new System.Drawing.Size(130, 32);
            this.dtp_FromDate.TabIndex = 5;
            this.dtp_FromDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_ToDate
            // 
            this.lbl_ToDate.Location = new System.Drawing.Point(808, 14);
            this.lbl_ToDate.Name = "lbl_ToDate";
            this.lbl_ToDate.Size = new System.Drawing.Size(34, 32);
            this.lbl_ToDate.TabIndex = 6;
            this.lbl_ToDate.Text = "إلى";
            this.lbl_ToDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtp_ToDate
            // 
            this.dtp_ToDate.Location = new System.Drawing.Point(846, 14);
            this.dtp_ToDate.Name = "dtp_ToDate";
            this.dtp_ToDate.Size = new System.Drawing.Size(130, 32);
            this.dtp_ToDate.TabIndex = 7;
            this.dtp_ToDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // chk_SelectAll
            // 
            this.chk_SelectAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chk_SelectAll.Location = new System.Drawing.Point(988, 14);
            this.chk_SelectAll.Name = "chk_SelectAll";
            this.chk_SelectAll.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chk_SelectAll.Size = new System.Drawing.Size(140, 32);
            this.chk_SelectAll.TabIndex = 8;
            this.chk_SelectAll.Text = "تحديد الكل الظاهر";
            this.chk_SelectAll.UseVisualStyleBackColor = true;
            this.chk_SelectAll.CheckedChanged += new System.EventHandler(this.chk_SelectAll_CheckedChanged);
            // 
            // dgv_AvailableLines
            // 
            this.dgv_AvailableLines.AllowUserToAddRows = false;
            this.dgv_AvailableLines.AllowUserToDeleteRows = false;
            this.dgv_AvailableLines.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_AvailableLines.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_AvailableLines.BackgroundColor = System.Drawing.Color.White;
            this.dgv_AvailableLines.ColumnHeadersHeight = 38;
            this.dgv_AvailableLines.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_Select,
            this.Col_SourceDetailID,
            this.Col_ShipmentCode,
            this.Col_ReceiptDate,
            this.Col_Driver,
            this.Col_Vehicle,
            this.Col_ItemName,
            this.Col_ItemID,
            this.Col_UnitName,
            this.Col_UnitID,
            this.Col_Quantity,
            this.Col_ActualPrice,
            this.Col_Discount,
            this.Col_Expense,
            this.Col_Net});
            this.dgv_AvailableLines.Location = new System.Drawing.Point(12, 56);
            this.dgv_AvailableLines.Name = "dgv_AvailableLines";
            this.dgv_AvailableLines.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgv_AvailableLines.RowHeadersVisible = false;
            this.dgv_AvailableLines.RowTemplate.Height = 32;
            this.dgv_AvailableLines.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_AvailableLines.Size = new System.Drawing.Size(1116, 514);
            this.dgv_AvailableLines.TabIndex = 9;
            // 
            // Col_Select
            // 
            this.Col_Select.FillWeight = 48F;
            this.Col_Select.HeaderText = "اختيار";
            this.Col_Select.MinimumWidth = 48;
            this.Col_Select.Name = "Col_Select";
            // 
            // Col_SourceDetailID
            // 
            this.Col_SourceDetailID.HeaderText = "رقم المصدر";
            this.Col_SourceDetailID.Name = "Col_SourceDetailID";
            this.Col_SourceDetailID.Visible = false;
            // 
            // Col_ShipmentCode
            // 
            this.Col_ShipmentCode.FillWeight = 80F;
            this.Col_ShipmentCode.HeaderText = "رقم الحمولة";
            this.Col_ShipmentCode.MinimumWidth = 70;
            this.Col_ShipmentCode.Name = "Col_ShipmentCode";
            this.Col_ShipmentCode.ReadOnly = true;
            // 
            // Col_ReceiptDate
            // 
            this.Col_ReceiptDate.FillWeight = 85F;
            this.Col_ReceiptDate.HeaderText = "التاريخ";
            this.Col_ReceiptDate.MinimumWidth = 75;
            this.Col_ReceiptDate.Name = "Col_ReceiptDate";
            this.Col_ReceiptDate.ReadOnly = true;
            // 
            // Col_Driver
            // 
            this.Col_Driver.FillWeight = 115F;
            this.Col_Driver.HeaderText = "السائق";
            this.Col_Driver.MinimumWidth = 85;
            this.Col_Driver.Name = "Col_Driver";
            this.Col_Driver.ReadOnly = true;
            // 
            // Col_Vehicle
            // 
            this.Col_Vehicle.FillWeight = 80F;
            this.Col_Vehicle.HeaderText = "المركبة";
            this.Col_Vehicle.MinimumWidth = 65;
            this.Col_Vehicle.Name = "Col_Vehicle";
            this.Col_Vehicle.ReadOnly = true;
            // 
            // Col_ItemName
            // 
            this.Col_ItemName.FillWeight = 115F;
            this.Col_ItemName.HeaderText = "الصنف";
            this.Col_ItemName.MinimumWidth = 85;
            this.Col_ItemName.Name = "Col_ItemName";
            this.Col_ItemName.ReadOnly = true;
            // 
            // Col_ItemID
            // 
            this.Col_ItemID.HeaderText = "رمز الصنف";
            this.Col_ItemID.Name = "Col_ItemID";
            this.Col_ItemID.Visible = false;
            // 
            // Col_UnitName
            // 
            this.Col_UnitName.FillWeight = 75F;
            this.Col_UnitName.HeaderText = "الوحدة";
            this.Col_UnitName.MinimumWidth = 60;
            this.Col_UnitName.Name = "Col_UnitName";
            this.Col_UnitName.ReadOnly = true;
            // 
            // Col_UnitID
            // 
            this.Col_UnitID.HeaderText = "رمز الوحدة";
            this.Col_UnitID.Name = "Col_UnitID";
            this.Col_UnitID.Visible = false;
            // 
            // Col_Quantity
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.Format = "N2";
            this.Col_Quantity.DefaultCellStyle = dataGridViewCellStyle1;
            this.Col_Quantity.FillWeight = 72F;
            this.Col_Quantity.HeaderText = "الكمية";
            this.Col_Quantity.MinimumWidth = 60;
            this.Col_Quantity.Name = "Col_Quantity";
            this.Col_Quantity.ReadOnly = true;
            // 
            // Col_ActualPrice
            // 
            this.Col_ActualPrice.DefaultCellStyle = dataGridViewCellStyle1;
            this.Col_ActualPrice.FillWeight = 76F;
            this.Col_ActualPrice.HeaderText = "السعر";
            this.Col_ActualPrice.MinimumWidth = 64;
            this.Col_ActualPrice.Name = "Col_ActualPrice";
            this.Col_ActualPrice.ReadOnly = true;
            // 
            // Col_Discount
            // 
            this.Col_Discount.DefaultCellStyle = dataGridViewCellStyle1;
            this.Col_Discount.FillWeight = 66F;
            this.Col_Discount.HeaderText = "الخصم";
            this.Col_Discount.MinimumWidth = 56;
            this.Col_Discount.Name = "Col_Discount";
            this.Col_Discount.ReadOnly = true;
            // 
            // Col_Expense
            // 
            this.Col_Expense.DefaultCellStyle = dataGridViewCellStyle1;
            this.Col_Expense.FillWeight = 72F;
            this.Col_Expense.HeaderText = "مصاريف";
            this.Col_Expense.MinimumWidth = 58;
            this.Col_Expense.Name = "Col_Expense";
            this.Col_Expense.ReadOnly = true;
            // 
            // Col_Net
            // 
            this.Col_Net.DefaultCellStyle = dataGridViewCellStyle1;
            this.Col_Net.FillWeight = 95F;
            this.Col_Net.HeaderText = "الصافي";
            this.Col_Net.MinimumWidth = 78;
            this.Col_Net.Name = "Col_Net";
            this.Col_Net.ReadOnly = true;
            // 
            // lbl_Summary
            // 
            this.lbl_Summary.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbl_Summary.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbl_Summary.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.lbl_Summary.Location = new System.Drawing.Point(12, 586);
            this.lbl_Summary.Name = "lbl_Summary";
            this.lbl_Summary.Size = new System.Drawing.Size(760, 34);
            this.lbl_Summary.TabIndex = 10;
            this.lbl_Summary.Text = "المحدد: 0 سطر | الصافي: 0.00";
            this.lbl_Summary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_OK
            // 
            this.btn_OK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_OK.BackColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btn_OK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_OK.ForeColor = System.Drawing.Color.White;
            this.btn_OK.Location = new System.Drawing.Point(856, 582);
            this.btn_OK.Name = "btn_OK";
            this.btn_OK.Size = new System.Drawing.Size(136, 40);
            this.btn_OK.TabIndex = 11;
            this.btn_OK.Text = "اعتماد";
            this.btn_OK.UseVisualStyleBackColor = false;
            this.btn_OK.Click += new System.EventHandler(this.btn_OK_Click);
            // 
            // btn_Cancel
            // 
            this.btn_Cancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Cancel.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btn_Cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Cancel.ForeColor = System.Drawing.Color.White;
            this.btn_Cancel.Location = new System.Drawing.Point(1002, 582);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(126, 40);
            this.btn_Cancel.TabIndex = 12;
            this.btn_Cancel.Text = "إلغاء";
            this.btn_Cancel.UseVisualStyleBackColor = false;
            this.btn_Cancel.Click += new System.EventHandler(this.btn_Cancel_Click);
            // 
            // Frm_FarmerInvoiceSourceDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1140, 640);
            this.Controls.Add(this.lbl_GroupBy);
            this.Controls.Add(this.cmb_GroupBy);
            this.Controls.Add(this.lbl_ItemFilter);
            this.Controls.Add(this.cmb_ItemFilter);
            this.Controls.Add(this.chk_UseDateFilter);
            this.Controls.Add(this.dtp_FromDate);
            this.Controls.Add(this.lbl_ToDate);
            this.Controls.Add(this.dtp_ToDate);
            this.Controls.Add(this.chk_SelectAll);
            this.Controls.Add(this.dgv_AvailableLines);
            this.Controls.Add(this.lbl_Summary);
            this.Controls.Add(this.btn_OK);
            this.Controls.Add(this.btn_Cancel);
            this.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.Name = "Frm_FarmerInvoiceSourceDialog";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "استدعاء حمولات مقيّمة لفوترتها";
            this.Load += new System.EventHandler(this.Frm_FarmerInvoiceSourceDialog_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_AvailableLines)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lbl_GroupBy;
        private System.Windows.Forms.ComboBox cmb_GroupBy;
        private System.Windows.Forms.Label lbl_ItemFilter;
        private System.Windows.Forms.ComboBox cmb_ItemFilter;
        private System.Windows.Forms.CheckBox chk_UseDateFilter;
        private AlRowad_ERP.UI.Controls.AlRowadDateTextBox dtp_FromDate;
        private System.Windows.Forms.Label lbl_ToDate;
        private AlRowad_ERP.UI.Controls.AlRowadDateTextBox dtp_ToDate;
        private AlRowad_ERP.UI.Controls.AlRowadDataGridView dgv_AvailableLines;
        private System.Windows.Forms.Label lbl_Summary;
        private System.Windows.Forms.Button btn_OK;
        private System.Windows.Forms.Button btn_Cancel;
        private System.Windows.Forms.CheckBox chk_SelectAll;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Col_Select;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_SourceDetailID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ShipmentCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ReceiptDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Driver;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Vehicle;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ItemID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_UnitName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_UnitID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Quantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ActualPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Discount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Expense;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Net;
    }
}