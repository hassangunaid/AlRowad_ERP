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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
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
            this.Col_Line_Gross = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Agency_Discount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Zakat_Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Net_Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Notes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTotalsBar = new System.Windows.Forms.Panel();
            this.pnlAuditBar = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_InvoiceDetails)).BeginInit();
            this.pnlTotalsBar.SuspendLayout();
            this.pnlAuditBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // alRowadToolBar1
            // 
            this.alRowadToolBar1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.alRowadToolBar1.BackColor = System.Drawing.Color.Transparent;
            this.alRowadToolBar1.Cursor = System.Windows.Forms.Cursors.Default;
            this.alRowadToolBar1.Location = new System.Drawing.Point(98, 6);
            this.alRowadToolBar1.Name = "alRowadToolBar1";
            this.alRowadToolBar1.Size = new System.Drawing.Size(984, 48);
            this.alRowadToolBar1.TabIndex = 0;
            // 
            // lbl_Invoice_ID
            // 
            this.lbl_Invoice_ID.Location = new System.Drawing.Point(16, 62);
            this.lbl_Invoice_ID.Name = "lbl_Invoice_ID";
            this.lbl_Invoice_ID.Size = new System.Drawing.Size(70, 22);
            this.lbl_Invoice_ID.TabIndex = 0;
            this.lbl_Invoice_ID.Text = "المعرف";
            this.lbl_Invoice_ID.Visible = false;
            // 
            // txt_Invoice_ID
            // 
            this.txt_Invoice_ID.Location = new System.Drawing.Point(110, 60);
            this.txt_Invoice_ID.Name = "txt_Invoice_ID";
            this.txt_Invoice_ID.ReadOnly = true;
            this.txt_Invoice_ID.Size = new System.Drawing.Size(90, 24);
            this.txt_Invoice_ID.TabIndex = 18;
            this.txt_Invoice_ID.Visible = false;
            // 
            // lbl_Invoice_Code
            // 
            this.lbl_Invoice_Code.Location = new System.Drawing.Point(16, 62);
            this.lbl_Invoice_Code.Name = "lbl_Invoice_Code";
            this.lbl_Invoice_Code.Size = new System.Drawing.Size(90, 22);
            this.lbl_Invoice_Code.TabIndex = 21;
            this.lbl_Invoice_Code.Text = "رقم الفاتورة:";
            this.lbl_Invoice_Code.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Invoice_Code
            // 
            this.txt_Invoice_Code.Location = new System.Drawing.Point(110, 60);
            this.txt_Invoice_Code.Name = "txt_Invoice_Code";
            this.txt_Invoice_Code.Size = new System.Drawing.Size(140, 24);
            this.txt_Invoice_Code.TabIndex = 1;
            this.txt_Invoice_Code.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_Invoice_Date
            // 
            this.lbl_Invoice_Date.Location = new System.Drawing.Point(264, 62);
            this.lbl_Invoice_Date.Name = "lbl_Invoice_Date";
            this.lbl_Invoice_Date.Size = new System.Drawing.Size(54, 22);
            this.lbl_Invoice_Date.TabIndex = 20;
            this.lbl_Invoice_Date.Text = "التاريخ:";
            this.lbl_Invoice_Date.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtp_Invoice_Date
            // 
            this.dtp_Invoice_Date.DateValue = new System.DateTime(2026, 12, 11, 0, 22, 3, 600);
            this.dtp_Invoice_Date.Location = new System.Drawing.Point(322, 60);
            this.dtp_Invoice_Date.MaxLength = 10;
            this.dtp_Invoice_Date.Name = "dtp_Invoice_Date";
            this.dtp_Invoice_Date.Size = new System.Drawing.Size(130, 24);
            this.dtp_Invoice_Date.TabIndex = 2;
            this.dtp_Invoice_Date.Text = "11/12/2026";
            this.dtp_Invoice_Date.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_Farmer
            // 
            this.lbl_Farmer.Location = new System.Drawing.Point(16, 92);
            this.lbl_Farmer.Name = "lbl_Farmer";
            this.lbl_Farmer.Size = new System.Drawing.Size(90, 22);
            this.lbl_Farmer.TabIndex = 17;
            this.lbl_Farmer.Text = "المزارع:";
            this.lbl_Farmer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Farmer_ID
            // 
            this.txt_Farmer_ID.Location = new System.Drawing.Point(110, 90);
            this.txt_Farmer_ID.Name = "txt_Farmer_ID";
            this.txt_Farmer_ID.ReadOnly = true;
            this.txt_Farmer_ID.Size = new System.Drawing.Size(90, 24);
            this.txt_Farmer_ID.TabIndex = 4;
            this.txt_Farmer_ID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Farmer_Name
            // 
            this.txt_Farmer_Name.Location = new System.Drawing.Point(206, 90);
            this.txt_Farmer_Name.Name = "txt_Farmer_Name";
            this.txt_Farmer_Name.ReadOnly = true;
            this.txt_Farmer_Name.Size = new System.Drawing.Size(246, 24);
            this.txt_Farmer_Name.TabIndex = 5;
            // 
            // lbl_Journal_ID
            // 
            this.lbl_Journal_ID.Location = new System.Drawing.Point(734, 62);
            this.lbl_Journal_ID.Name = "lbl_Journal_ID";
            this.lbl_Journal_ID.Size = new System.Drawing.Size(70, 22);
            this.lbl_Journal_ID.TabIndex = 19;
            this.lbl_Journal_ID.Text = "رقم القيد:";
            this.lbl_Journal_ID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Ledger_Journal_ID
            // 
            this.txt_Ledger_Journal_ID.Location = new System.Drawing.Point(808, 60);
            this.txt_Ledger_Journal_ID.Name = "txt_Ledger_Journal_ID";
            this.txt_Ledger_Journal_ID.ReadOnly = true;
            this.txt_Ledger_Journal_ID.Size = new System.Drawing.Size(140, 24);
            this.txt_Ledger_Journal_ID.TabIndex = 3;
            this.txt_Ledger_Journal_ID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_Notes
            // 
            this.lbl_Notes.Location = new System.Drawing.Point(466, 92);
            this.lbl_Notes.Name = "lbl_Notes";
            this.lbl_Notes.Size = new System.Drawing.Size(68, 22);
            this.lbl_Notes.TabIndex = 16;
            this.lbl_Notes.Text = "ملاحظات:";
            this.lbl_Notes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Notes
            // 
            this.txt_Notes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_Notes.Location = new System.Drawing.Point(538, 90);
            this.txt_Notes.Name = "txt_Notes";
            this.txt_Notes.Size = new System.Drawing.Size(626, 24);
            this.txt_Notes.TabIndex = 6;
            // 
            // dgv_InvoiceDetails
            // 
            this.dgv_InvoiceDetails.AllowUserToAddRows = false;
            this.dgv_InvoiceDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_InvoiceDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_InvoiceDetails.BackgroundColor = System.Drawing.Color.White;
            this.dgv_InvoiceDetails.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgv_InvoiceDetails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            this.dgv_InvoiceDetails.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.Format = "N2";
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_InvoiceDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_InvoiceDetails.ColumnHeadersHeight = 32;
            this.dgv_InvoiceDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_InvoiceDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_Source_Shipment_Detail_ID,
            this.Col_Item_ID,
            this.Col_Unit_ID,
            this.Col_Driver_Name,
            this.Col_Vehicle_Number,
            this.Col_Quantity,
            this.Col_Discount_Value,
            this.Col_Actual_Price,
            this.Col_Line_Gross,
            this.Col_Agency_Discount,
            this.Col_Zakat_Amount,
            this.Col_Net_Amount,
            this.Col_Notes});
            this.dgv_InvoiceDetails.EnableHeadersVisualStyles = false;
            this.dgv_InvoiceDetails.Location = new System.Drawing.Point(16, 124);
            this.dgv_InvoiceDetails.Name = "dgv_InvoiceDetails";
            this.dgv_InvoiceDetails.RowHeadersVisible = false;
            this.dgv_InvoiceDetails.RowHeadersWidth = 42;
            this.dgv_InvoiceDetails.RowTemplate.Height = 25;
            this.dgv_InvoiceDetails.Size = new System.Drawing.Size(1148, 454);
            this.dgv_InvoiceDetails.TabIndex = 7;
            // 
            // lbl_Total_Gross
            // 
            this.lbl_Total_Gross.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_Total_Gross.Location = new System.Drawing.Point(1100, 8);
            this.lbl_Total_Gross.Name = "lbl_Total_Gross";
            this.lbl_Total_Gross.Size = new System.Drawing.Size(66, 22);
            this.lbl_Total_Gross.TabIndex = 15;
            this.lbl_Total_Gross.Text = "الإجمالي:";
            this.lbl_Total_Gross.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Total_Gross
            // 
            this.txt_Total_Gross.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_Total_Gross.Location = new System.Drawing.Point(996, 7);
            this.txt_Total_Gross.Name = "txt_Total_Gross";
            this.txt_Total_Gross.ReadOnly = true;
            this.txt_Total_Gross.Size = new System.Drawing.Size(100, 24);
            this.txt_Total_Gross.TabIndex = 14;
            this.txt_Total_Gross.Text = "0.00";
            this.txt_Total_Gross.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_Total_Discounts
            // 
            this.lbl_Total_Discounts.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_Total_Discounts.Location = new System.Drawing.Point(926, 8);
            this.lbl_Total_Discounts.Name = "lbl_Total_Discounts";
            this.lbl_Total_Discounts.Size = new System.Drawing.Size(62, 22);
            this.lbl_Total_Discounts.TabIndex = 13;
            this.lbl_Total_Discounts.Text = "الوكالة:";
            this.lbl_Total_Discounts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Total_Discounts
            // 
            this.txt_Total_Discounts.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_Total_Discounts.Location = new System.Drawing.Point(826, 7);
            this.txt_Total_Discounts.Name = "txt_Total_Discounts";
            this.txt_Total_Discounts.ReadOnly = true;
            this.txt_Total_Discounts.Size = new System.Drawing.Size(96, 24);
            this.txt_Total_Discounts.TabIndex = 12;
            this.txt_Total_Discounts.Text = "0.00";
            this.txt_Total_Discounts.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_Total_Expenses
            // 
            this.lbl_Total_Expenses.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_Total_Expenses.Location = new System.Drawing.Point(764, 8);
            this.lbl_Total_Expenses.Name = "lbl_Total_Expenses";
            this.lbl_Total_Expenses.Size = new System.Drawing.Size(54, 22);
            this.lbl_Total_Expenses.TabIndex = 11;
            this.lbl_Total_Expenses.Text = "الزكاة:";
            this.lbl_Total_Expenses.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Total_Expenses
            // 
            this.txt_Total_Expenses.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_Total_Expenses.Location = new System.Drawing.Point(664, 7);
            this.txt_Total_Expenses.Name = "txt_Total_Expenses";
            this.txt_Total_Expenses.ReadOnly = true;
            this.txt_Total_Expenses.Size = new System.Drawing.Size(96, 24);
            this.txt_Total_Expenses.TabIndex = 10;
            this.txt_Total_Expenses.Text = "0.00";
            this.txt_Total_Expenses.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_Net_Payable
            // 
            this.lbl_Net_Payable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_Net_Payable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lbl_Net_Payable.Location = new System.Drawing.Point(194, 8);
            this.lbl_Net_Payable.Name = "lbl_Net_Payable";
            this.lbl_Net_Payable.Size = new System.Drawing.Size(104, 22);
            this.lbl_Net_Payable.TabIndex = 9;
            this.lbl_Net_Payable.Text = "الصافي المستحق:";
            this.lbl_Net_Payable.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Net_Payable
            // 
            this.txt_Net_Payable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_Net_Payable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.txt_Net_Payable.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txt_Net_Payable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.txt_Net_Payable.Location = new System.Drawing.Point(74, 7);
            this.txt_Net_Payable.Name = "txt_Net_Payable";
            this.txt_Net_Payable.ReadOnly = true;
            this.txt_Net_Payable.Size = new System.Drawing.Size(116, 24);
            this.txt_Net_Payable.TabIndex = 8;
            this.txt_Net_Payable.Text = "0.00";
            this.txt_Net_Payable.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_Created_By
            // 
            this.lbl_Created_By.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_Created_By.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lbl_Created_By.Location = new System.Drawing.Point(1070, 6);
            this.lbl_Created_By.Name = "lbl_Created_By";
            this.lbl_Created_By.Size = new System.Drawing.Size(94, 22);
            this.lbl_Created_By.TabIndex = 7;
            this.lbl_Created_By.Text = "مدخل السجل:";
            this.lbl_Created_By.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_CreatedBy
            // 
            this.txt_CreatedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_CreatedBy.Location = new System.Drawing.Point(802, 5);
            this.txt_CreatedBy.Name = "txt_CreatedBy";
            this.txt_CreatedBy.ReadOnly = true;
            this.txt_CreatedBy.Size = new System.Drawing.Size(262, 22);
            this.txt_CreatedBy.TabIndex = 6;
            this.txt_CreatedBy.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_Created_At
            // 
            this.lbl_Created_At.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_Created_At.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lbl_Created_At.Location = new System.Drawing.Point(1070, 31);
            this.lbl_Created_At.Name = "lbl_Created_At";
            this.lbl_Created_At.Size = new System.Drawing.Size(94, 22);
            this.lbl_Created_At.TabIndex = 5;
            this.lbl_Created_At.Text = "تاريخ الإدخال:";
            this.lbl_Created_At.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_CreatedAt
            // 
            this.txt_CreatedAt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_CreatedAt.Location = new System.Drawing.Point(802, 31);
            this.txt_CreatedAt.Name = "txt_CreatedAt";
            this.txt_CreatedAt.ReadOnly = true;
            this.txt_CreatedAt.Size = new System.Drawing.Size(262, 22);
            this.txt_CreatedAt.TabIndex = 4;
            this.txt_CreatedAt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_Updated_By
            // 
            this.lbl_Updated_By.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_Updated_By.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lbl_Updated_By.Location = new System.Drawing.Point(680, 6);
            this.lbl_Updated_By.Name = "lbl_Updated_By";
            this.lbl_Updated_By.Size = new System.Drawing.Size(96, 22);
            this.lbl_Updated_By.TabIndex = 3;
            this.lbl_Updated_By.Text = "معدل السجل:";
            this.lbl_Updated_By.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_UpdatedBy
            // 
            this.txt_UpdatedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_UpdatedBy.Location = new System.Drawing.Point(412, 5);
            this.txt_UpdatedBy.Name = "txt_UpdatedBy";
            this.txt_UpdatedBy.ReadOnly = true;
            this.txt_UpdatedBy.Size = new System.Drawing.Size(262, 22);
            this.txt_UpdatedBy.TabIndex = 2;
            this.txt_UpdatedBy.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_Updated_At
            // 
            this.lbl_Updated_At.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_Updated_At.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lbl_Updated_At.Location = new System.Drawing.Point(680, 31);
            this.lbl_Updated_At.Name = "lbl_Updated_At";
            this.lbl_Updated_At.Size = new System.Drawing.Size(96, 22);
            this.lbl_Updated_At.TabIndex = 1;
            this.lbl_Updated_At.Text = "تاريخ التعديل:";
            this.lbl_Updated_At.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_UpdatedAt
            // 
            this.txt_UpdatedAt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_UpdatedAt.Location = new System.Drawing.Point(412, 31);
            this.txt_UpdatedAt.Name = "txt_UpdatedAt";
            this.txt_UpdatedAt.ReadOnly = true;
            this.txt_UpdatedAt.Size = new System.Drawing.Size(262, 22);
            this.txt_UpdatedAt.TabIndex = 0;
            this.txt_UpdatedAt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Import_Shipment
            // 
            this.txt_Import_Shipment.Location = new System.Drawing.Point(560, 60);
            this.txt_Import_Shipment.Name = "txt_Import_Shipment";
            this.txt_Import_Shipment.Size = new System.Drawing.Size(160, 24);
            this.txt_Import_Shipment.TabIndex = 22;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(466, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 22);
            this.label1.TabIndex = 23;
            this.label1.Text = "إنزال الحمولة:";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Other_Discount
            // 
            this.txt_Other_Discount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_Other_Discount.Location = new System.Drawing.Point(304, 7);
            this.txt_Other_Discount.Name = "txt_Other_Discount";
            this.txt_Other_Discount.Size = new System.Drawing.Size(96, 24);
            this.txt_Other_Discount.TabIndex = 24;
            this.txt_Other_Discount.Text = "0.00";
            this.txt_Other_Discount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.Location = new System.Drawing.Point(404, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 22);
            this.label2.TabIndex = 25;
            this.label2.Text = "خصم آخر:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Office_Discount
            // 
            this.txt_Office_Discount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_Office_Discount.Location = new System.Drawing.Point(474, 7);
            this.txt_Office_Discount.Name = "txt_Office_Discount";
            this.txt_Office_Discount.Size = new System.Drawing.Size(96, 24);
            this.txt_Office_Discount.TabIndex = 26;
            this.txt_Office_Discount.Text = "0.00";
            this.txt_Office_Discount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.Location = new System.Drawing.Point(574, 8);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 22);
            this.label3.TabIndex = 27;
            this.label3.Text = "خدمات المكتب:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            this.Col_Item_ID.FillWeight = 95F;
            this.Col_Item_ID.HeaderText = "الصنف";
            this.Col_Item_ID.MinimumWidth = 75;
            this.Col_Item_ID.Name = "Col_Item_ID";
            this.Col_Item_ID.ReadOnly = true;
            // 
            // Col_Unit_ID
            // 
            this.Col_Unit_ID.FillWeight = 68F;
            this.Col_Unit_ID.HeaderText = "الوحدة";
            this.Col_Unit_ID.MinimumWidth = 58;
            this.Col_Unit_ID.Name = "Col_Unit_ID";
            this.Col_Unit_ID.ReadOnly = true;
            // 
            // Col_Driver_Name
            // 
            this.Col_Driver_Name.FillWeight = 110F;
            this.Col_Driver_Name.HeaderText = "اسم السائق";
            this.Col_Driver_Name.MinimumWidth = 85;
            this.Col_Driver_Name.Name = "Col_Driver_Name";
            this.Col_Driver_Name.ReadOnly = true;
            // 
            // Col_Vehicle_Number
            // 
            this.Col_Vehicle_Number.FillWeight = 85F;
            this.Col_Vehicle_Number.HeaderText = "رقم المركبة";
            this.Col_Vehicle_Number.MinimumWidth = 72;
            this.Col_Vehicle_Number.Name = "Col_Vehicle_Number";
            this.Col_Vehicle_Number.ReadOnly = true;
            // 
            // Col_Quantity
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.Format = "N2";
            this.Col_Quantity.DefaultCellStyle = dataGridViewCellStyle2;
            this.Col_Quantity.FillWeight = 62F;
            this.Col_Quantity.HeaderText = "الكمية";
            this.Col_Quantity.MinimumWidth = 56;
            this.Col_Quantity.Name = "Col_Quantity";
            this.Col_Quantity.ReadOnly = true;
            // 
            // Col_Discount_Value
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Format = "N2";
            this.Col_Discount_Value.DefaultCellStyle = dataGridViewCellStyle3;
            this.Col_Discount_Value.FillWeight = 62F;
            this.Col_Discount_Value.HeaderText = "الخصم";
            this.Col_Discount_Value.MinimumWidth = 56;
            this.Col_Discount_Value.Name = "Col_Discount_Value";
            // 
            // Col_Actual_Price
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Format = "#,##0.####";
            this.Col_Actual_Price.DefaultCellStyle = dataGridViewCellStyle4;
            this.Col_Actual_Price.FillWeight = 76F;
            this.Col_Actual_Price.HeaderText = "السعر الفعلي";
            this.Col_Actual_Price.MinimumWidth = 68;
            this.Col_Actual_Price.Name = "Col_Actual_Price";
            this.Col_Actual_Price.ReadOnly = true;
            // 
            // Col_Line_Gross
            // 
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(240, 249, 255);
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle8.Format = "N2";
            this.Col_Line_Gross.DefaultCellStyle = dataGridViewCellStyle8;
            this.Col_Line_Gross.FillWeight = 82F;
            this.Col_Line_Gross.HeaderText = "الإجمالي";
            this.Col_Line_Gross.MinimumWidth = 70;
            this.Col_Line_Gross.Name = "Col_Line_Gross";
            // 
            // Col_Agency_Discount
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.Format = "N2";
            this.Col_Agency_Discount.DefaultCellStyle = dataGridViewCellStyle5;
            this.Col_Agency_Discount.FillWeight = 70F;
            this.Col_Agency_Discount.HeaderText = "الوكالة";
            this.Col_Agency_Discount.MinimumWidth = 62;
            this.Col_Agency_Discount.Name = "Col_Agency_Discount";
            this.Col_Agency_Discount.ReadOnly = true;
            // 
            // Col_Zakat_Amount
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.Format = "N2";
            this.Col_Zakat_Amount.DefaultCellStyle = dataGridViewCellStyle6;
            this.Col_Zakat_Amount.FillWeight = 70F;
            this.Col_Zakat_Amount.HeaderText = "الزكاة";
            this.Col_Zakat_Amount.MinimumWidth = 62;
            this.Col_Zakat_Amount.Name = "Col_Zakat_Amount";
            this.Col_Zakat_Amount.ReadOnly = true;
            // 
            // Col_Net_Amount
            // 
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.LightYellow;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle7.Format = "N2";
            this.Col_Net_Amount.DefaultCellStyle = dataGridViewCellStyle7;
            this.Col_Net_Amount.FillWeight = 86F;
            this.Col_Net_Amount.HeaderText = "الصافي المستحق";
            this.Col_Net_Amount.MinimumWidth = 76;
            this.Col_Net_Amount.Name = "Col_Net_Amount";
            this.Col_Net_Amount.ReadOnly = true;
            // 
            // Col_Notes
            // 
            this.Col_Notes.FillWeight = 90F;
            this.Col_Notes.HeaderText = "ملاحظات";
            this.Col_Notes.MinimumWidth = 72;
            this.Col_Notes.Name = "Col_Notes";
            // 
            // pnlTotalsBar
            // 
            this.pnlTotalsBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTotalsBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlTotalsBar.Controls.Add(this.txt_Net_Payable);
            this.pnlTotalsBar.Controls.Add(this.lbl_Net_Payable);
            this.pnlTotalsBar.Controls.Add(this.txt_Other_Discount);
            this.pnlTotalsBar.Controls.Add(this.label2);
            this.pnlTotalsBar.Controls.Add(this.txt_Office_Discount);
            this.pnlTotalsBar.Controls.Add(this.label3);
            this.pnlTotalsBar.Controls.Add(this.txt_Total_Expenses);
            this.pnlTotalsBar.Controls.Add(this.lbl_Total_Expenses);
            this.pnlTotalsBar.Controls.Add(this.txt_Total_Discounts);
            this.pnlTotalsBar.Controls.Add(this.lbl_Total_Discounts);
            this.pnlTotalsBar.Controls.Add(this.txt_Total_Gross);
            this.pnlTotalsBar.Controls.Add(this.lbl_Total_Gross);
            this.pnlTotalsBar.Location = new System.Drawing.Point(0, 584);
            this.pnlTotalsBar.Name = "pnlTotalsBar";
            this.pnlTotalsBar.Size = new System.Drawing.Size(1180, 38);
            this.pnlTotalsBar.TabIndex = 8;
            this.pnlTotalsBar.Tag = "ONYX_TOTALS_BAR";
            // 
            // pnlAuditBar
            // 
            this.pnlAuditBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlAuditBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this.pnlAuditBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAuditBar.Controls.Add(this.txt_UpdatedAt);
            this.pnlAuditBar.Controls.Add(this.lbl_Updated_At);
            this.pnlAuditBar.Controls.Add(this.txt_UpdatedBy);
            this.pnlAuditBar.Controls.Add(this.lbl_Updated_By);
            this.pnlAuditBar.Controls.Add(this.txt_CreatedAt);
            this.pnlAuditBar.Controls.Add(this.lbl_Created_At);
            this.pnlAuditBar.Controls.Add(this.txt_CreatedBy);
            this.pnlAuditBar.Controls.Add(this.lbl_Created_By);
            this.pnlAuditBar.Location = new System.Drawing.Point(0, 622);
            this.pnlAuditBar.Name = "pnlAuditBar";
            this.pnlAuditBar.Size = new System.Drawing.Size(1180, 58);
            this.pnlAuditBar.TabIndex = 9;
            this.pnlAuditBar.Tag = "ONYX_AUDIT_FOOTER";
            // 
            // FarmerInvoiceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1180, 680);
            this.Controls.Add(this.pnlAuditBar);
            this.Controls.Add(this.pnlTotalsBar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_Import_Shipment);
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
            this.MinimumSize = new System.Drawing.Size(1060, 560);
            this.Name = "FarmerInvoiceForm";
            this.Text = "فاتورة شراء مزارع";
            ((System.ComponentModel.ISupportInitialize)(this.dgv_InvoiceDetails)).EndInit();
            this.pnlTotalsBar.ResumeLayout(false);
            this.pnlTotalsBar.PerformLayout();
            this.pnlAuditBar.ResumeLayout(false);
            this.pnlAuditBar.PerformLayout();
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
        private System.Windows.Forms.Panel pnlTotalsBar;
        private System.Windows.Forms.Panel pnlAuditBar;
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
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Line_Gross;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Agency_Discount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Zakat_Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Net_Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Notes;
    }
}