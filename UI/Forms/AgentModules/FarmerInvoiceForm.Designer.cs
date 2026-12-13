namespace AlRowad_ERP.Forms
{
    partial class FarmerInvoiceForm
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            this.alRowadToolBar1 = new AlRowad_ERP.UI.Controls.AlRowadToolBar();
            this.lbl_Invoice_ID = new System.Windows.Forms.Label();
            this.txt_Invoice_ID = new System.Windows.Forms.TextBox();
            this.lbl_Invoice_Code = new System.Windows.Forms.Label();
            this.txt_Invoice_Code = new System.Windows.Forms.TextBox();
            this.lbl_Invoice_Date = new System.Windows.Forms.Label();
            this.dtp_Invoice_Date = new AlRowad_ERP.UI.Controls.AlRowadDateTextBox();
            this.lbl_Farmer = new System.Windows.Forms.Label();
            this.txt_Farmer_ID = new System.Windows.Forms.TextBox();
            this.txt_Farmer_Name = new System.Windows.Forms.TextBox();
            this.lbl_Journal_ID = new System.Windows.Forms.Label();
            this.txt_Ledger_Journal_ID = new System.Windows.Forms.TextBox();
            this.lbl_Notes = new System.Windows.Forms.Label();
            this.txt_Notes = new System.Windows.Forms.TextBox();
            this.dgv_InvoiceDetails = new AlRowad_ERP.UI.Controls.AlRowadDataGridView();
            this.lbl_Total_Gross = new System.Windows.Forms.Label();
            this.txt_Total_Gross = new System.Windows.Forms.TextBox();
            this.lbl_Total_Discounts = new System.Windows.Forms.Label();
            this.txt_Total_Discounts = new System.Windows.Forms.TextBox();
            this.lbl_Total_Expenses = new System.Windows.Forms.Label();
            this.txt_Total_Expenses = new System.Windows.Forms.TextBox();
            this.lbl_Net_Payable = new System.Windows.Forms.Label();
            this.txt_Net_Payable = new System.Windows.Forms.TextBox();
            this.lbl_Created_By = new System.Windows.Forms.Label();
            this.txt_CreatedBy = new System.Windows.Forms.TextBox();
            this.lbl_Created_At = new System.Windows.Forms.Label();
            this.txt_CreatedAt = new System.Windows.Forms.TextBox();
            this.lbl_Updated_By = new System.Windows.Forms.Label();
            this.txt_UpdatedBy = new System.Windows.Forms.TextBox();
            this.lbl_Updated_At = new System.Windows.Forms.Label();
            this.txt_UpdatedAt = new System.Windows.Forms.TextBox();
            this.txt_Import_Shipment = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_Other_Discount = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_Office_Discount = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.Col_Source_Shipment_Detail_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Item_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Unit_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Driver_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Vehicle_Number = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Quantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Discount_Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Actual_Price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Agency_Discount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Zakat_Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Net_Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Notes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_InvoiceDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // alRowadToolBar1
            // 
            this.alRowadToolBar1.BackColor = System.Drawing.Color.Transparent;
            this.alRowadToolBar1.Cursor = System.Windows.Forms.Cursors.PanNW;
            this.alRowadToolBar1.Location = new System.Drawing.Point(285, 15);
            this.alRowadToolBar1.Name = "alRowadToolBar1";
            this.alRowadToolBar1.Size = new System.Drawing.Size(984, 53);
            this.alRowadToolBar1.TabIndex = 0;
            // 
            // lbl_Invoice_ID
            // 
            this.lbl_Invoice_ID.Location = new System.Drawing.Point(1430, 65);
            this.lbl_Invoice_ID.Name = "lbl_Invoice_ID";
            this.lbl_Invoice_ID.Size = new System.Drawing.Size(100, 23);
            this.lbl_Invoice_ID.TabIndex = 0;
            this.lbl_Invoice_ID.Text = "المعرف";
            this.lbl_Invoice_ID.Visible = false;
            // 
            // txt_Invoice_ID
            // 
            this.txt_Invoice_ID.Location = new System.Drawing.Point(1430, 90);
            this.txt_Invoice_ID.Name = "txt_Invoice_ID";
            this.txt_Invoice_ID.ReadOnly = true;
            this.txt_Invoice_ID.Size = new System.Drawing.Size(120, 30);
            this.txt_Invoice_ID.TabIndex = 18;
            this.txt_Invoice_ID.Visible = false;
            // 
            // lbl_Invoice_Code
            // 
            this.lbl_Invoice_Code.AutoSize = true;
            this.lbl_Invoice_Code.Location = new System.Drawing.Point(117, 92);
            this.lbl_Invoice_Code.Name = "lbl_Invoice_Code";
            this.lbl_Invoice_Code.Size = new System.Drawing.Size(86, 25);
            this.lbl_Invoice_Code.TabIndex = 21;
            this.lbl_Invoice_Code.Text = "رقم الفاتورة";
            // 
            // txt_Invoice_Code
            // 
            this.txt_Invoice_Code.Location = new System.Drawing.Point(209, 90);
            this.txt_Invoice_Code.Name = "txt_Invoice_Code";
            this.txt_Invoice_Code.Size = new System.Drawing.Size(185, 30);
            this.txt_Invoice_Code.TabIndex = 1;
            // 
            // lbl_Invoice_Date
            // 
            this.lbl_Invoice_Date.AutoSize = true;
            this.lbl_Invoice_Date.Location = new System.Drawing.Point(415, 92);
            this.lbl_Invoice_Date.Name = "lbl_Invoice_Date";
            this.lbl_Invoice_Date.Size = new System.Drawing.Size(56, 25);
            this.lbl_Invoice_Date.TabIndex = 20;
            this.lbl_Invoice_Date.Text = "التاريخ";
            // 
            // dtp_Invoice_Date
            // 
            this.dtp_Invoice_Date.DateValue = new System.DateTime(2026, 12, 11, 0, 22, 3, 600);
            this.dtp_Invoice_Date.Location = new System.Drawing.Point(477, 90);
            this.dtp_Invoice_Date.MaxLength = 10;
            this.dtp_Invoice_Date.Name = "dtp_Invoice_Date";
            this.dtp_Invoice_Date.Size = new System.Drawing.Size(185, 30);
            this.dtp_Invoice_Date.TabIndex = 2;
            this.dtp_Invoice_Date.Text = "11/12/2026";
            this.dtp_Invoice_Date.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_Farmer
            // 
            this.lbl_Farmer.AutoSize = true;
            this.lbl_Farmer.Location = new System.Drawing.Point(280, 142);
            this.lbl_Farmer.Name = "lbl_Farmer";
            this.lbl_Farmer.Size = new System.Drawing.Size(63, 25);
            this.lbl_Farmer.TabIndex = 17;
            this.lbl_Farmer.Text = "المزارع";
            // 
            // txt_Farmer_ID
            // 
            this.txt_Farmer_ID.Location = new System.Drawing.Point(340, 142);
            this.txt_Farmer_ID.Name = "txt_Farmer_ID";
            this.txt_Farmer_ID.ReadOnly = true;
            this.txt_Farmer_ID.Size = new System.Drawing.Size(155, 30);
            this.txt_Farmer_ID.TabIndex = 4;
            // 
            // txt_Farmer_Name
            // 
            this.txt_Farmer_Name.Location = new System.Drawing.Point(501, 142);
            this.txt_Farmer_Name.Name = "txt_Farmer_Name";
            this.txt_Farmer_Name.ReadOnly = true;
            this.txt_Farmer_Name.Size = new System.Drawing.Size(320, 30);
            this.txt_Farmer_Name.TabIndex = 5;
            // 
            // lbl_Journal_ID
            // 
            this.lbl_Journal_ID.AutoSize = true;
            this.lbl_Journal_ID.Location = new System.Drawing.Point(1110, 92);
            this.lbl_Journal_ID.Name = "lbl_Journal_ID";
            this.lbl_Journal_ID.Size = new System.Drawing.Size(64, 25);
            this.lbl_Journal_ID.TabIndex = 19;
            this.lbl_Journal_ID.Text = "رقم القيد";
            // 
            // txt_Ledger_Journal_ID
            // 
            this.txt_Ledger_Journal_ID.Location = new System.Drawing.Point(1201, 90);
            this.txt_Ledger_Journal_ID.Name = "txt_Ledger_Journal_ID";
            this.txt_Ledger_Journal_ID.ReadOnly = true;
            this.txt_Ledger_Journal_ID.Size = new System.Drawing.Size(140, 30);
            this.txt_Ledger_Journal_ID.TabIndex = 3;
            // 
            // lbl_Notes
            // 
            this.lbl_Notes.AutoSize = true;
            this.lbl_Notes.Location = new System.Drawing.Point(900, 143);
            this.lbl_Notes.Name = "lbl_Notes";
            this.lbl_Notes.Size = new System.Drawing.Size(74, 25);
            this.lbl_Notes.TabIndex = 16;
            this.lbl_Notes.Text = "ملاحظات";
            // 
            // txt_Notes
            // 
            this.txt_Notes.Location = new System.Drawing.Point(990, 140);
            this.txt_Notes.Name = "txt_Notes";
            this.txt_Notes.Size = new System.Drawing.Size(560, 30);
            this.txt_Notes.TabIndex = 6;
            // 
            // dgv_InvoiceDetails
            // 
            this.dgv_InvoiceDetails.AllowUserToAddRows = false;
            this.dgv_InvoiceDetails.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgv_InvoiceDetails.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_InvoiceDetails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            this.dgv_InvoiceDetails.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.Format = "N2";
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_InvoiceDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_InvoiceDetails.ColumnHeadersHeight = 34;
            this.dgv_InvoiceDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_Source_Shipment_Detail_ID,
            this.Col_Item_ID,
            this.Col_Unit_ID,
            this.Col_Driver_Name,
            this.Col_Vehicle_Number,
            this.Col_Quantity,
            this.Col_Discount_Value,
            this.Col_Actual_Price,
            this.Col_Agency_Discount,
            this.Col_Zakat_Amount,
            this.Col_Net_Amount,
            this.Col_Notes});
            this.dgv_InvoiceDetails.EnableHeadersVisualStyles = false;
            this.dgv_InvoiceDetails.Location = new System.Drawing.Point(65, 190);
            this.dgv_InvoiceDetails.Name = "dgv_InvoiceDetails";
            this.dgv_InvoiceDetails.RowHeadersVisible = false;
            this.dgv_InvoiceDetails.RowHeadersWidth = 62;
            this.dgv_InvoiceDetails.RowTemplate.Height = 29;
            this.dgv_InvoiceDetails.Size = new System.Drawing.Size(1536, 462);
            this.dgv_InvoiceDetails.TabIndex = 7;
            // 
            // lbl_Total_Gross
            // 
            this.lbl_Total_Gross.AutoSize = true;
            this.lbl_Total_Gross.Location = new System.Drawing.Point(1292, 671);
            this.lbl_Total_Gross.Name = "lbl_Total_Gross";
            this.lbl_Total_Gross.Size = new System.Drawing.Size(100, 25);
            this.lbl_Total_Gross.TabIndex = 15;
            this.lbl_Total_Gross.Text = "الإجمالي العام";
            // 
            // txt_Total_Gross
            // 
            this.txt_Total_Gross.Location = new System.Drawing.Point(1398, 668);
            this.txt_Total_Gross.Name = "txt_Total_Gross";
            this.txt_Total_Gross.ReadOnly = true;
            this.txt_Total_Gross.Size = new System.Drawing.Size(190, 30);
            this.txt_Total_Gross.TabIndex = 14;
            this.txt_Total_Gross.Text = "0.00";
            this.txt_Total_Gross.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_Total_Discounts
            // 
            this.lbl_Total_Discounts.AutoSize = true;
            this.lbl_Total_Discounts.Location = new System.Drawing.Point(1290, 707);
            this.lbl_Total_Discounts.Name = "lbl_Total_Discounts";
            this.lbl_Total_Discounts.Size = new System.Drawing.Size(102, 25);
            this.lbl_Total_Discounts.TabIndex = 13;
            this.lbl_Total_Discounts.Text = "اجمالي الوكالة";
            // 
            // txt_Total_Discounts
            // 
            this.txt_Total_Discounts.Location = new System.Drawing.Point(1398, 704);
            this.txt_Total_Discounts.Name = "txt_Total_Discounts";
            this.txt_Total_Discounts.ReadOnly = true;
            this.txt_Total_Discounts.Size = new System.Drawing.Size(190, 30);
            this.txt_Total_Discounts.TabIndex = 12;
            this.txt_Total_Discounts.Text = "0.00";
            this.txt_Total_Discounts.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_Total_Expenses
            // 
            this.lbl_Total_Expenses.AutoSize = true;
            this.lbl_Total_Expenses.Location = new System.Drawing.Point(1294, 745);
            this.lbl_Total_Expenses.Name = "lbl_Total_Expenses";
            this.lbl_Total_Expenses.Size = new System.Drawing.Size(98, 25);
            this.lbl_Total_Expenses.TabIndex = 11;
            this.lbl_Total_Expenses.Text = "اجمالي الزكاة";
            // 
            // txt_Total_Expenses
            // 
            this.txt_Total_Expenses.Location = new System.Drawing.Point(1398, 742);
            this.txt_Total_Expenses.Name = "txt_Total_Expenses";
            this.txt_Total_Expenses.ReadOnly = true;
            this.txt_Total_Expenses.Size = new System.Drawing.Size(190, 30);
            this.txt_Total_Expenses.TabIndex = 10;
            this.txt_Total_Expenses.Text = "0.00";
            this.txt_Total_Expenses.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_Net_Payable
            // 
            this.lbl_Net_Payable.AutoSize = true;
            this.lbl_Net_Payable.Location = new System.Drawing.Point(1273, 856);
            this.lbl_Net_Payable.Name = "lbl_Net_Payable";
            this.lbl_Net_Payable.Size = new System.Drawing.Size(119, 25);
            this.lbl_Net_Payable.TabIndex = 9;
            this.lbl_Net_Payable.Text = "الصافي المستحق";
            // 
            // txt_Net_Payable
            // 
            this.txt_Net_Payable.BackColor = System.Drawing.Color.LightYellow;
            this.txt_Net_Payable.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.txt_Net_Payable.Location = new System.Drawing.Point(1398, 852);
            this.txt_Net_Payable.Name = "txt_Net_Payable";
            this.txt_Net_Payable.ReadOnly = true;
            this.txt_Net_Payable.Size = new System.Drawing.Size(190, 32);
            this.txt_Net_Payable.TabIndex = 8;
            this.txt_Net_Payable.Text = "0.00";
            this.txt_Net_Payable.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_Created_By
            // 
            this.lbl_Created_By.AutoSize = true;
            this.lbl_Created_By.Location = new System.Drawing.Point(779, 851);
            this.lbl_Created_By.Name = "lbl_Created_By";
            this.lbl_Created_By.Size = new System.Drawing.Size(85, 25);
            this.lbl_Created_By.TabIndex = 7;
            this.lbl_Created_By.Text = "المستخدم : ";
            // 
            // txt_CreatedBy
            // 
            this.txt_CreatedBy.Location = new System.Drawing.Point(870, 848);
            this.txt_CreatedBy.Name = "txt_CreatedBy";
            this.txt_CreatedBy.ReadOnly = true;
            this.txt_CreatedBy.Size = new System.Drawing.Size(336, 30);
            this.txt_CreatedBy.TabIndex = 6;
            // 
            // lbl_Created_At
            // 
            this.lbl_Created_At.AutoSize = true;
            this.lbl_Created_At.Location = new System.Drawing.Point(271, 851);
            this.lbl_Created_At.Name = "lbl_Created_At";
            this.lbl_Created_At.Size = new System.Drawing.Size(108, 25);
            this.lbl_Created_At.TabIndex = 5;
            this.lbl_Created_At.Text = "تاريخ الانشاء :";
            // 
            // txt_CreatedAt
            // 
            this.txt_CreatedAt.Location = new System.Drawing.Point(385, 848);
            this.txt_CreatedAt.Name = "txt_CreatedAt";
            this.txt_CreatedAt.ReadOnly = true;
            this.txt_CreatedAt.Size = new System.Drawing.Size(336, 30);
            this.txt_CreatedAt.TabIndex = 4;
            // 
            // lbl_Updated_By
            // 
            this.lbl_Updated_By.AutoSize = true;
            this.lbl_Updated_By.Location = new System.Drawing.Point(779, 896);
            this.lbl_Updated_By.Name = "lbl_Updated_By";
            this.lbl_Updated_By.Size = new System.Drawing.Size(85, 25);
            this.lbl_Updated_By.TabIndex = 3;
            this.lbl_Updated_By.Text = "المستخدم : ";
            // 
            // txt_UpdatedBy
            // 
            this.txt_UpdatedBy.Location = new System.Drawing.Point(870, 893);
            this.txt_UpdatedBy.Name = "txt_UpdatedBy";
            this.txt_UpdatedBy.ReadOnly = true;
            this.txt_UpdatedBy.Size = new System.Drawing.Size(336, 30);
            this.txt_UpdatedBy.TabIndex = 2;
            // 
            // lbl_Updated_At
            // 
            this.lbl_Updated_At.AutoSize = true;
            this.lbl_Updated_At.Location = new System.Drawing.Point(271, 896);
            this.lbl_Updated_At.Name = "lbl_Updated_At";
            this.lbl_Updated_At.Size = new System.Drawing.Size(107, 25);
            this.lbl_Updated_At.TabIndex = 1;
            this.lbl_Updated_At.Text = "تاريخ التعديل :";
            // 
            // txt_UpdatedAt
            // 
            this.txt_UpdatedAt.Location = new System.Drawing.Point(385, 893);
            this.txt_UpdatedAt.Name = "txt_UpdatedAt";
            this.txt_UpdatedAt.ReadOnly = true;
            this.txt_UpdatedAt.Size = new System.Drawing.Size(336, 30);
            this.txt_UpdatedAt.TabIndex = 0;
            // 
            // txt_Import_Shipment
            // 
            this.txt_Import_Shipment.Location = new System.Drawing.Point(809, 90);
            this.txt_Import_Shipment.Name = "txt_Import_Shipment";
            this.txt_Import_Shipment.Size = new System.Drawing.Size(187, 30);
            this.txt_Import_Shipment.TabIndex = 22;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(706, 93);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 25);
            this.label1.TabIndex = 23;
            this.label1.Text = "انزال الحمولة";
            // 
            // txt_Other_Discount
            // 
            this.txt_Other_Discount.Location = new System.Drawing.Point(1398, 816);
            this.txt_Other_Discount.Name = "txt_Other_Discount";
            this.txt_Other_Discount.Size = new System.Drawing.Size(190, 30);
            this.txt_Other_Discount.TabIndex = 24;
            this.txt_Other_Discount.Text = "0.00";
            this.txt_Other_Discount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(1315, 819);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 25);
            this.label2.TabIndex = 25;
            this.label2.Text = "خصم اخر";
            // 
            // txt_Office_Discount
            // 
            this.txt_Office_Discount.Location = new System.Drawing.Point(1398, 778);
            this.txt_Office_Discount.Name = "txt_Office_Discount";
            this.txt_Office_Discount.Size = new System.Drawing.Size(190, 30);
            this.txt_Office_Discount.TabIndex = 26;
            this.txt_Office_Discount.Text = "0.00";
            this.txt_Office_Discount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(1287, 781);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(105, 25);
            this.label3.TabIndex = 27;
            this.label3.Text = "خدمات المكتب";
            // 
            // Col_Source_Shipment_Detail_ID
            // 
            this.Col_Source_Shipment_Detail_ID.HeaderText = "مرجع سطر الحمولة";
            this.Col_Source_Shipment_Detail_ID.MinimumWidth = 8;
            this.Col_Source_Shipment_Detail_ID.Name = "Col_Source_Shipment_Detail_ID";
            this.Col_Source_Shipment_Detail_ID.ReadOnly = true;
            this.Col_Source_Shipment_Detail_ID.Visible = false;
            this.Col_Source_Shipment_Detail_ID.Width = 150;
            // 
            // Col_Item_ID
            // 
            this.Col_Item_ID.HeaderText = "رقم الصنف";
            this.Col_Item_ID.MinimumWidth = 8;
            this.Col_Item_ID.Name = "Col_Item_ID";
            this.Col_Item_ID.ReadOnly = true;
            this.Col_Item_ID.Width = 140;
            // 
            // Col_Unit_ID
            // 
            this.Col_Unit_ID.HeaderText = "رقم الوحدة";
            this.Col_Unit_ID.MinimumWidth = 8;
            this.Col_Unit_ID.Name = "Col_Unit_ID";
            this.Col_Unit_ID.ReadOnly = true;
            this.Col_Unit_ID.Width = 130;
            // 
            // Col_Driver_Name
            // 
            this.Col_Driver_Name.HeaderText = "اسم السائق";
            this.Col_Driver_Name.MinimumWidth = 8;
            this.Col_Driver_Name.Name = "Col_Driver_Name";
            this.Col_Driver_Name.ReadOnly = true;
            this.Col_Driver_Name.Width = 220;
            // 
            // Col_Vehicle_Number
            // 
            this.Col_Vehicle_Number.HeaderText = "رقم المركبة";
            this.Col_Vehicle_Number.MinimumWidth = 8;
            this.Col_Vehicle_Number.Name = "Col_Vehicle_Number";
            this.Col_Vehicle_Number.ReadOnly = true;
            this.Col_Vehicle_Number.Width = 160;
            // 
            // Col_Quantity
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.Format = "N2";
            this.Col_Quantity.DefaultCellStyle = dataGridViewCellStyle2;
            this.Col_Quantity.HeaderText = "الكمية";
            this.Col_Quantity.MinimumWidth = 8;
            this.Col_Quantity.Name = "Col_Quantity";
            this.Col_Quantity.ReadOnly = true;
            this.Col_Quantity.Width = 160;
            // 
            // Col_Discount_Value
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Format = "N2";
            this.Col_Discount_Value.DefaultCellStyle = dataGridViewCellStyle3;
            this.Col_Discount_Value.HeaderText = "الخصم";
            this.Col_Discount_Value.MinimumWidth = 8;
            this.Col_Discount_Value.Name = "Col_Discount_Value";
            this.Col_Discount_Value.Width = 150;
            // 
            // Col_Actual_Price
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.Format = "N2";
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.Col_Actual_Price.DefaultCellStyle = dataGridViewCellStyle4;
            this.Col_Actual_Price.HeaderText = "السعر الفعلي";
            this.Col_Actual_Price.MinimumWidth = 8;
            this.Col_Actual_Price.Name = "Col_Actual_Price";
            this.Col_Actual_Price.ReadOnly = true;
            this.Col_Actual_Price.Width = 170;
            // 
            // Col_Agency_Discount
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.Format = "N2";
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.Col_Agency_Discount.DefaultCellStyle = dataGridViewCellStyle5;
            this.Col_Agency_Discount.HeaderText = "الوكالة";
            this.Col_Agency_Discount.MinimumWidth = 8;
            this.Col_Agency_Discount.Name = "Col_Agency_Discount";
            this.Col_Agency_Discount.ReadOnly = true;
            this.Col_Agency_Discount.Width = 160;
            // 
            // Col_Zakat_Amount
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.Format = "N2";
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.Col_Zakat_Amount.DefaultCellStyle = dataGridViewCellStyle6;
            this.Col_Zakat_Amount.HeaderText = "الزكاة";
            this.Col_Zakat_Amount.MinimumWidth = 8;
            this.Col_Zakat_Amount.Name = "Col_Zakat_Amount";
            this.Col_Zakat_Amount.ReadOnly = true;
            this.Col_Zakat_Amount.Width = 170;
            // 
            // Col_Net_Amount
            // 
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.Format = "N2";
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.Col_Net_Amount.DefaultCellStyle = dataGridViewCellStyle7;
            this.Col_Net_Amount.HeaderText = "الصافي المستحق";
            this.Col_Net_Amount.MinimumWidth = 8;
            this.Col_Net_Amount.Name = "Col_Net_Amount";
            this.Col_Net_Amount.ReadOnly = true;
            this.Col_Net_Amount.Width = 190;
            // 
            // Col_Notes
            // 
            this.Col_Notes.HeaderText = "ملاحظات";
            this.Col_Notes.MinimumWidth = 8;
            this.Col_Notes.Name = "Col_Notes";
            this.Col_Notes.Width = 150;
            // 
            // FarmerInvoiceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1613, 960);
            this.Controls.Add(this.txt_Other_Discount);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_Office_Discount);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_Import_Shipment);
            this.Controls.Add(this.txt_UpdatedAt);
            this.Controls.Add(this.lbl_Updated_At);
            this.Controls.Add(this.txt_UpdatedBy);
            this.Controls.Add(this.lbl_Updated_By);
            this.Controls.Add(this.txt_CreatedAt);
            this.Controls.Add(this.lbl_Created_At);
            this.Controls.Add(this.txt_CreatedBy);
            this.Controls.Add(this.lbl_Created_By);
            this.Controls.Add(this.txt_Net_Payable);
            this.Controls.Add(this.lbl_Net_Payable);
            this.Controls.Add(this.txt_Total_Expenses);
            this.Controls.Add(this.lbl_Total_Expenses);
            this.Controls.Add(this.txt_Total_Discounts);
            this.Controls.Add(this.lbl_Total_Discounts);
            this.Controls.Add(this.txt_Total_Gross);
            this.Controls.Add(this.lbl_Total_Gross);
            this.Controls.Add(this.dgv_InvoiceDetails);
            this.Controls.Add(this.txt_Notes);
            this.Controls.Add(this.lbl_Notes);
            this.Controls.Add(this.txt_Farmer_Name);
            this.Controls.Add(this.txt_Farmer_ID);
            this.Controls.Add(this.lbl_Farmer);
            this.Controls.Add(this.txt_Invoice_ID);
            this.Controls.Add(this.txt_Ledger_Journal_ID);
            this.Controls.Add(this.lbl_Journal_ID);
            this.Controls.Add(this.dtp_Invoice_Date);
            this.Controls.Add(this.lbl_Invoice_Date);
            this.Controls.Add(this.txt_Invoice_Code);
            this.Controls.Add(this.lbl_Invoice_Code);
            this.Controls.Add(this.alRowadToolBar1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FarmerInvoiceForm";
            this.Text = "فاتورة شراء مزارع";
            ((System.ComponentModel.ISupportInitialize)(this.dgv_InvoiceDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private UI.Controls.AlRowadToolBar alRowadToolBar1;
        private System.Windows.Forms.Label lbl_Invoice_ID;
        private System.Windows.Forms.TextBox txt_Invoice_ID;
        private System.Windows.Forms.Label lbl_Invoice_Code;
        private System.Windows.Forms.TextBox txt_Invoice_Code;
        private System.Windows.Forms.Label lbl_Invoice_Date;
        private UI.Controls.AlRowadDateTextBox dtp_Invoice_Date;
        private System.Windows.Forms.Label lbl_Farmer;
        private System.Windows.Forms.TextBox txt_Farmer_ID;
        private System.Windows.Forms.TextBox txt_Farmer_Name;
        private System.Windows.Forms.Label lbl_Journal_ID;
        private System.Windows.Forms.TextBox txt_Ledger_Journal_ID;
        private System.Windows.Forms.Label lbl_Notes;
        private System.Windows.Forms.TextBox txt_Notes;
        private UI.Controls.AlRowadDataGridView dgv_InvoiceDetails;
        private System.Windows.Forms.Label lbl_Total_Gross;
        private System.Windows.Forms.TextBox txt_Total_Gross;
        private System.Windows.Forms.Label lbl_Total_Discounts;
        private System.Windows.Forms.TextBox txt_Total_Discounts;
        private System.Windows.Forms.Label lbl_Total_Expenses;
        private System.Windows.Forms.TextBox txt_Total_Expenses;
        private System.Windows.Forms.Label lbl_Net_Payable;
        private System.Windows.Forms.TextBox txt_Net_Payable;
        private System.Windows.Forms.Label lbl_Created_By;
        private System.Windows.Forms.TextBox txt_CreatedBy;
        private System.Windows.Forms.Label lbl_Created_At;
        private System.Windows.Forms.TextBox txt_CreatedAt;
        private System.Windows.Forms.Label lbl_Updated_By;
        private System.Windows.Forms.TextBox txt_UpdatedBy;
        private System.Windows.Forms.Label lbl_Updated_At;
        private System.Windows.Forms.TextBox txt_UpdatedAt;
        private System.Windows.Forms.TextBox txt_Import_Shipment;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_Other_Discount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_Office_Discount;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Source_Shipment_Detail_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Item_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Unit_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Driver_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Vehicle_Number;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Quantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Discount_Value;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Actual_Price;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Agency_Discount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Zakat_Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Net_Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Notes;
    }
}