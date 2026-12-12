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
            this.dgv_AvailableLines = new System.Windows.Forms.DataGridView();
            this.Col_Select = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Col_SourceDetailID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_ShipmentCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            this.btn_OK = new System.Windows.Forms.Button();
            this.btn_Cancel = new System.Windows.Forms.Button();
            this.chk_SelectAll = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_AvailableLines)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_AvailableLines
            // 
            this.dgv_AvailableLines.AllowUserToAddRows = false;
            this.dgv_AvailableLines.AllowUserToDeleteRows = false;
            this.dgv_AvailableLines.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_AvailableLines.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgv_AvailableLines.ColumnHeadersHeight = 34;
            this.dgv_AvailableLines.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_Select,
            this.Col_SourceDetailID,
            this.Col_ShipmentCode,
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
            this.dgv_AvailableLines.Location = new System.Drawing.Point(12, 40);
            this.dgv_AvailableLines.Name = "dgv_AvailableLines";
            this.dgv_AvailableLines.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgv_AvailableLines.RowHeadersVisible = false;
            this.dgv_AvailableLines.RowHeadersWidth = 62;
            this.dgv_AvailableLines.RowTemplate.Height = 29;
            this.dgv_AvailableLines.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_AvailableLines.Size = new System.Drawing.Size(1060, 450);
            this.dgv_AvailableLines.TabIndex = 0;
            // 
            // Col_Select
            // 
            this.Col_Select.HeaderText = "اختيار";
            this.Col_Select.MinimumWidth = 8;
            this.Col_Select.Name = "Col_Select";
            this.Col_Select.Width = 50;
            // 
            // Col_SourceDetailID
            // 
            this.Col_SourceDetailID.HeaderText = "رقم المصدر";
            this.Col_SourceDetailID.MinimumWidth = 8;
            this.Col_SourceDetailID.Name = "Col_SourceDetailID";
            this.Col_SourceDetailID.Visible = false;
            this.Col_SourceDetailID.Width = 150;
            // 
            // Col_ShipmentCode
            // 
            this.Col_ShipmentCode.HeaderText = "رقم الحمولة";
            this.Col_ShipmentCode.MinimumWidth = 8;
            this.Col_ShipmentCode.Name = "Col_ShipmentCode";
            this.Col_ShipmentCode.ReadOnly = true;
            this.Col_ShipmentCode.Width = 120;
            // 
            // Col_Driver
            // 
            this.Col_Driver.HeaderText = "السائق";
            this.Col_Driver.MinimumWidth = 8;
            this.Col_Driver.Name = "Col_Driver";
            this.Col_Driver.ReadOnly = true;
            this.Col_Driver.Width = 140;
            // 
            // Col_Vehicle
            // 
            this.Col_Vehicle.HeaderText = "المركبة";
            this.Col_Vehicle.MinimumWidth = 8;
            this.Col_Vehicle.Name = "Col_Vehicle";
            this.Col_Vehicle.ReadOnly = true;
            // 
            // Col_ItemName
            // 
            this.Col_ItemName.HeaderText = "الصنف";
            this.Col_ItemName.MinimumWidth = 8;
            this.Col_ItemName.Name = "Col_ItemName";
            this.Col_ItemName.ReadOnly = true;
            this.Col_ItemName.Width = 150;
            // 
            // Col_ItemID
            // 
            this.Col_ItemID.HeaderText = "رمز الصنف";
            this.Col_ItemID.MinimumWidth = 8;
            this.Col_ItemID.Name = "Col_ItemID";
            this.Col_ItemID.Visible = false;
            this.Col_ItemID.Width = 150;
            // 
            // Col_UnitName
            // 
            this.Col_UnitName.HeaderText = "الوحدة";
            this.Col_UnitName.MinimumWidth = 8;
            this.Col_UnitName.Name = "Col_UnitName";
            this.Col_UnitName.ReadOnly = true;
            // 
            // Col_UnitID
            // 
            this.Col_UnitID.HeaderText = "رمز الوحدة";
            this.Col_UnitID.MinimumWidth = 8;
            this.Col_UnitID.Name = "Col_UnitID";
            this.Col_UnitID.Visible = false;
            this.Col_UnitID.Width = 150;
            // 
            // Col_Quantity
            // 
            dataGridViewCellStyle1.Format = "N2";
            this.Col_Quantity.DefaultCellStyle = dataGridViewCellStyle1;
            this.Col_Quantity.HeaderText = "الكمية";
            this.Col_Quantity.MinimumWidth = 8;
            this.Col_Quantity.Name = "Col_Quantity";
            this.Col_Quantity.ReadOnly = true;
            this.Col_Quantity.Width = 90;
            // 
            // Col_ActualPrice
            // 
            this.Col_ActualPrice.DefaultCellStyle = dataGridViewCellStyle1;
            this.Col_ActualPrice.HeaderText = "السعر";
            this.Col_ActualPrice.MinimumWidth = 8;
            this.Col_ActualPrice.Name = "Col_ActualPrice";
            this.Col_ActualPrice.ReadOnly = true;
            this.Col_ActualPrice.Width = 90;
            // 
            // Col_Discount
            // 
            this.Col_Discount.DefaultCellStyle = dataGridViewCellStyle1;
            this.Col_Discount.HeaderText = "الخصم";
            this.Col_Discount.MinimumWidth = 8;
            this.Col_Discount.Name = "Col_Discount";
            this.Col_Discount.ReadOnly = true;
            this.Col_Discount.Width = 90;
            // 
            // Col_Expense
            // 
            this.Col_Expense.DefaultCellStyle = dataGridViewCellStyle1;
            this.Col_Expense.HeaderText = "مصاريف";
            this.Col_Expense.MinimumWidth = 8;
            this.Col_Expense.Name = "Col_Expense";
            this.Col_Expense.ReadOnly = true;
            this.Col_Expense.Width = 90;
            // 
            // Col_Net
            // 
            this.Col_Net.DefaultCellStyle = dataGridViewCellStyle1;
            this.Col_Net.HeaderText = "الصافي";
            this.Col_Net.MinimumWidth = 8;
            this.Col_Net.Name = "Col_Net";
            this.Col_Net.ReadOnly = true;
            this.Col_Net.Width = 110;
            // 
            // btn_OK
            // 
            this.btn_OK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_OK.Location = new System.Drawing.Point(952, 505);
            this.btn_OK.Name = "btn_OK";
            this.btn_OK.Size = new System.Drawing.Size(120, 40);
            this.btn_OK.TabIndex = 1;
            this.btn_OK.Text = "اعتماد";
            this.btn_OK.UseVisualStyleBackColor = true;
            this.btn_OK.Click += new System.EventHandler(this.btn_OK_Click);
            // 
            // btn_Cancel
            // 
            this.btn_Cancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Cancel.Location = new System.Drawing.Point(826, 505);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(120, 40);
            this.btn_Cancel.TabIndex = 2;
            this.btn_Cancel.Text = "إلغاء";
            this.btn_Cancel.UseVisualStyleBackColor = true;
            this.btn_Cancel.Click += new System.EventHandler(this.btn_Cancel_Click);
            // 
            // chk_SelectAll
            // 
            this.chk_SelectAll.AutoSize = true;
            this.chk_SelectAll.Location = new System.Drawing.Point(12, 12);
            this.chk_SelectAll.Name = "chk_SelectAll";
            this.chk_SelectAll.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chk_SelectAll.Size = new System.Drawing.Size(120, 33);
            this.chk_SelectAll.TabIndex = 3;
            this.chk_SelectAll.Text = "تحديد الكل";
            this.chk_SelectAll.UseVisualStyleBackColor = true;
            this.chk_SelectAll.CheckedChanged += new System.EventHandler(this.chk_SelectAll_CheckedChanged);
            // 
            // Frm_FarmerInvoiceSourceDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(15F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 561);
            this.Controls.Add(this.chk_SelectAll);
            this.Controls.Add(this.btn_Cancel);
            this.Controls.Add(this.btn_OK);
            this.Controls.Add(this.dgv_AvailableLines);
            this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Frm_FarmerInvoiceSourceDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "استدعاء حمولات مقيّمة لفوترتها";
            this.Load += new System.EventHandler(this.Frm_FarmerInvoiceSourceDialog_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_AvailableLines)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.DataGridView dgv_AvailableLines;
        private System.Windows.Forms.Button btn_OK;
        private System.Windows.Forms.Button btn_Cancel;
        private System.Windows.Forms.CheckBox chk_SelectAll;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Col_Select;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_SourceDetailID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ShipmentCode;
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