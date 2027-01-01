namespace AlRowad_ERP.Forms
{
    partial class ShipmentEvaluationForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label label4;
            System.Windows.Forms.Label label3;
            System.Windows.Forms.Label label2;
            System.Windows.Forms.Label label5;
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dtp_Receipt_Date = new AlRowad_ERP.UI.Controls.AlRowadDateTextBox();
            this.txt_Shipment_ID = new System.Windows.Forms.TextBox();
            this.رقم_المستند = new System.Windows.Forms.Label();
            this.Status_Code = new System.Windows.Forms.ComboBox();
            this.اسم_السائق = new System.Windows.Forms.Label();
            this.التاريخ = new System.Windows.Forms.Label();
            this.حالة_المستند = new System.Windows.Forms.Label();
            this.txt_Shipment_Code = new System.Windows.Forms.TextBox();
            this.رقم_لوحة_المركبة = new System.Windows.Forms.Label();
            this.txt_Vehicle_Number = new System.Windows.Forms.TextBox();
            this.txt_Notes = new System.Windows.Forms.TextBox();
            this.ملاحظات = new System.Windows.Forms.Label();
            this.txt_UpdatedAt = new System.Windows.Forms.TextBox();
            this.txt_UpdatedBy = new System.Windows.Forms.TextBox();
            this.txt_CreatedBy = new System.Windows.Forms.TextBox();
            this.txt_CreatedAt = new System.Windows.Forms.TextBox();
            this.txt_Driver_Name = new System.Windows.Forms.TextBox();
            this.txt_Driver_Phone = new System.Windows.Forms.TextBox();
            this.Total_Actual_Value = new System.Windows.Forms.TextBox();
            this.AlRowadToolBar = new AlRowad_ERP.UI.Controls.AlRowadToolBar();
            this.dgv_Details = new AlRowad_ERP.UI.Controls.AlRowadDataGridView();
            this.pnlTotalsBar = new System.Windows.Forms.Panel();
            this.pnlAuditBar = new System.Windows.Forms.Panel();
            this.lblTotalActual = new System.Windows.Forms.Label();
            this.Col_Serial = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Farmer_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Farmer_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Item_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Item_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Unit_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Unit_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Quantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Discount_Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Estimated_Price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Actual_Price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Actual_Total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Agency_Discount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Zakat_Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Net_Amount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Notes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            label4 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Details)).BeginInit();
            this.pnlTotalsBar.SuspendLayout();
            this.pnlAuditBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // label4
            // 
            label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            label4.Location = new System.Drawing.Point(680, 31);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(96, 22);
            label4.TabIndex = 78;
            label4.Text = "تاريخ التعديل:";
            label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            label3.Location = new System.Drawing.Point(1070, 6);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(94, 22);
            label3.TabIndex = 77;
            label3.Text = "مدخل السجل:";
            label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            label2.Location = new System.Drawing.Point(680, 6);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(96, 22);
            label2.TabIndex = 76;
            label2.Text = "معدل السجل:";
            label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            label5.Location = new System.Drawing.Point(1070, 31);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(94, 22);
            label5.TabIndex = 75;
            label5.Text = "تاريخ الإدخال:";
            label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtp_Receipt_Date
            // 
            this.dtp_Receipt_Date.DateValue = new System.DateTime(2026, 12, 9, 0, 0, 0, 0);
            this.dtp_Receipt_Date.Location = new System.Drawing.Point(318, 60);
            this.dtp_Receipt_Date.MaxLength = 10;
            this.dtp_Receipt_Date.Name = "dtp_Receipt_Date";
            this.dtp_Receipt_Date.Size = new System.Drawing.Size(136, 24);
            this.dtp_Receipt_Date.TabIndex = 0;
            this.dtp_Receipt_Date.Text = "09/12/2026";
            this.dtp_Receipt_Date.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Shipment_ID
            // 
            this.txt_Shipment_ID.Location = new System.Drawing.Point(104, 60);
            this.txt_Shipment_ID.Name = "txt_Shipment_ID";
            this.txt_Shipment_ID.Size = new System.Drawing.Size(90, 24);
            this.txt_Shipment_ID.TabIndex = 2;
            this.txt_Shipment_ID.Visible = false;
            // 
            // رقم_المستند
            // 
            this.رقم_المستند.Location = new System.Drawing.Point(16, 62);
            this.رقم_المستند.Name = "رقم_المستند";
            this.رقم_المستند.Size = new System.Drawing.Size(84, 22);
            this.رقم_المستند.TabIndex = 3;
            this.رقم_المستند.Text = "رقم المستند:";
            this.رقم_المستند.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Status_Code
            // 
            this.Status_Code.FormattingEnabled = true;
            this.Status_Code.Location = new System.Drawing.Point(826, 60);
            this.Status_Code.Name = "Status_Code";
            this.Status_Code.Size = new System.Drawing.Size(170, 24);
            this.Status_Code.TabIndex = 4;
            // 
            // اسم_السائق
            // 
            this.اسم_السائق.Location = new System.Drawing.Point(16, 92);
            this.اسم_السائق.Name = "اسم_السائق";
            this.اسم_السائق.Size = new System.Drawing.Size(84, 22);
            this.اسم_السائق.TabIndex = 5;
            this.اسم_السائق.Text = "اسم السائق:";
            this.اسم_السائق.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // التاريخ
            // 
            this.التاريخ.Location = new System.Drawing.Point(258, 62);
            this.التاريخ.Name = "التاريخ";
            this.التاريخ.Size = new System.Drawing.Size(56, 22);
            this.التاريخ.TabIndex = 6;
            this.التاريخ.Text = "التاريخ:";
            this.التاريخ.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // حالة_المستند
            // 
            this.حالة_المستند.Location = new System.Drawing.Point(736, 62);
            this.حالة_المستند.Name = "حالة_المستند";
            this.حالة_المستند.Size = new System.Drawing.Size(86, 22);
            this.حالة_المستند.TabIndex = 7;
            this.حالة_المستند.Text = "حالة المستند:";
            this.حالة_المستند.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Shipment_Code
            // 
            this.txt_Shipment_Code.Location = new System.Drawing.Point(104, 60);
            this.txt_Shipment_Code.Name = "txt_Shipment_Code";
            this.txt_Shipment_Code.Size = new System.Drawing.Size(140, 24);
            this.txt_Shipment_Code.TabIndex = 8;
            this.txt_Shipment_Code.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // رقم_لوحة_المركبة
            // 
            this.رقم_لوحة_المركبة.Location = new System.Drawing.Point(468, 62);
            this.رقم_لوحة_المركبة.Name = "رقم_لوحة_المركبة";
            this.رقم_لوحة_المركبة.Size = new System.Drawing.Size(110, 22);
            this.رقم_لوحة_المركبة.TabIndex = 10;
            this.رقم_لوحة_المركبة.Text = "رقم لوحة المركبة:";
            this.رقم_لوحة_المركبة.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Vehicle_Number
            // 
            this.txt_Vehicle_Number.Location = new System.Drawing.Point(582, 60);
            this.txt_Vehicle_Number.Name = "txt_Vehicle_Number";
            this.txt_Vehicle_Number.Size = new System.Drawing.Size(140, 24);
            this.txt_Vehicle_Number.TabIndex = 9;
            // 
            // txt_Notes
            // 
            this.txt_Notes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_Notes.Location = new System.Drawing.Point(550, 90);
            this.txt_Notes.Name = "txt_Notes";
            this.txt_Notes.Size = new System.Drawing.Size(614, 24);
            this.txt_Notes.TabIndex = 12;
            // 
            // ملاحظات
            // 
            this.ملاحظات.Location = new System.Drawing.Point(468, 92);
            this.ملاحظات.Name = "ملاحظات";
            this.ملاحظات.Size = new System.Drawing.Size(78, 22);
            this.ملاحظات.TabIndex = 11;
            this.ملاحظات.Text = "ملاحظات:";
            this.ملاحظات.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_UpdatedAt
            // 
            this.txt_UpdatedAt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_UpdatedAt.Location = new System.Drawing.Point(412, 31);
            this.txt_UpdatedAt.Name = "txt_UpdatedAt";
            this.txt_UpdatedAt.ReadOnly = true;
            this.txt_UpdatedAt.Size = new System.Drawing.Size(262, 22);
            this.txt_UpdatedAt.TabIndex = 74;
            this.txt_UpdatedAt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_UpdatedBy
            // 
            this.txt_UpdatedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_UpdatedBy.Location = new System.Drawing.Point(412, 5);
            this.txt_UpdatedBy.Name = "txt_UpdatedBy";
            this.txt_UpdatedBy.ReadOnly = true;
            this.txt_UpdatedBy.Size = new System.Drawing.Size(262, 22);
            this.txt_UpdatedBy.TabIndex = 73;
            this.txt_UpdatedBy.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_CreatedBy
            // 
            this.txt_CreatedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_CreatedBy.Location = new System.Drawing.Point(802, 5);
            this.txt_CreatedBy.Name = "txt_CreatedBy";
            this.txt_CreatedBy.ReadOnly = true;
            this.txt_CreatedBy.Size = new System.Drawing.Size(262, 22);
            this.txt_CreatedBy.TabIndex = 72;
            this.txt_CreatedBy.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_CreatedAt
            // 
            this.txt_CreatedAt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_CreatedAt.Location = new System.Drawing.Point(802, 31);
            this.txt_CreatedAt.Name = "txt_CreatedAt";
            this.txt_CreatedAt.ReadOnly = true;
            this.txt_CreatedAt.Size = new System.Drawing.Size(262, 22);
            this.txt_CreatedAt.TabIndex = 71;
            this.txt_CreatedAt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Driver_Name
            // 
            this.txt_Driver_Name.Location = new System.Drawing.Point(104, 90);
            this.txt_Driver_Name.Name = "txt_Driver_Name";
            this.txt_Driver_Name.Size = new System.Drawing.Size(210, 24);
            this.txt_Driver_Name.TabIndex = 79;
            // 
            // txt_Driver_Phone
            // 
            this.txt_Driver_Phone.Location = new System.Drawing.Point(318, 90);
            this.txt_Driver_Phone.Name = "txt_Driver_Phone";
            this.txt_Driver_Phone.Size = new System.Drawing.Size(136, 24);
            this.txt_Driver_Phone.TabIndex = 80;
            // 
            // lblTotalActual
            // 
            this.lblTotalActual.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalActual.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblTotalActual.Location = new System.Drawing.Point(1030, 8);
            this.lblTotalActual.Name = "lblTotalActual";
            this.lblTotalActual.Size = new System.Drawing.Size(134, 22);
            this.lblTotalActual.TabIndex = 81;
            this.lblTotalActual.Text = "صافي التقييم الفعلي:";
            this.lblTotalActual.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Total_Actual_Value
            // 
            this.Total_Actual_Value.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Total_Actual_Value.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.Total_Actual_Value.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.Total_Actual_Value.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.Total_Actual_Value.Location = new System.Drawing.Point(842, 7);
            this.Total_Actual_Value.Name = "Total_Actual_Value";
            this.Total_Actual_Value.ReadOnly = true;
            this.Total_Actual_Value.Size = new System.Drawing.Size(182, 24);
            this.Total_Actual_Value.TabIndex = 82;
            this.Total_Actual_Value.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // AlRowadToolBar
            // 
            this.AlRowadToolBar.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.AlRowadToolBar.BackColor = System.Drawing.Color.Transparent;
            this.AlRowadToolBar.Cursor = System.Windows.Forms.Cursors.Default;
            this.AlRowadToolBar.Location = new System.Drawing.Point(98, 6);
            this.AlRowadToolBar.Name = "AlRowadToolBar";
            this.AlRowadToolBar.Size = new System.Drawing.Size(984, 48);
            this.AlRowadToolBar.TabIndex = 84;
            // 
            // dgv_Details
            // 
            this.dgv_Details.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_Details.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_Details.BackgroundColor = System.Drawing.Color.White;
            this.dgv_Details.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgv_Details.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            this.dgv_Details.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_Details.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_Details.ColumnHeadersHeight = 32;
            this.dgv_Details.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_Details.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_Serial,
            this.Col_Farmer_Name,
            this.Col_Farmer_ID,
            this.Col_Item_Name,
            this.Col_Item_ID,
            this.Col_Unit_ID,
            this.Col_Unit_Name,
            this.Col_Quantity,
            this.Col_Discount_Value,
            this.Col_Estimated_Price,
            this.Col_Actual_Price,
            this.Col_Actual_Total,
            this.Col_Agency_Discount,
            this.Col_Zakat_Amount,
            this.Col_Net_Amount,
            this.Col_Notes});
            this.dgv_Details.EnableHeadersVisualStyles = false;
            this.dgv_Details.Location = new System.Drawing.Point(16, 124);
            this.dgv_Details.Name = "dgv_Details";
            this.dgv_Details.RowHeadersVisible = false;
            this.dgv_Details.RowHeadersWidth = 42;
            this.dgv_Details.RowTemplate.Height = 25;
            this.dgv_Details.Size = new System.Drawing.Size(1148, 454);
            this.dgv_Details.TabIndex = 83;
            // 
            // Col_Serial
            // 
            this.Col_Serial.FillWeight = 28F;
            this.Col_Serial.HeaderText = "▣";
            this.Col_Serial.MinimumWidth = 34;
            this.Col_Serial.Name = "Col_Serial";
            // 
            // Col_Farmer_Name
            // 
            this.Col_Farmer_Name.FillWeight = 120F;
            this.Col_Farmer_Name.HeaderText = "اسم المزارع";
            this.Col_Farmer_Name.MinimumWidth = 90;
            this.Col_Farmer_Name.Name = "Col_Farmer_Name";
            // 
            // Col_Farmer_ID
            // 
            this.Col_Farmer_ID.HeaderText = "";
            this.Col_Farmer_ID.MinimumWidth = 8;
            this.Col_Farmer_ID.Name = "Col_Farmer_ID";
            this.Col_Farmer_ID.Visible = false;
            this.Col_Farmer_ID.Width = 150;
            // 
            // Col_Item_Name
            // 
            this.Col_Item_Name.FillWeight = 95F;
            this.Col_Item_Name.HeaderText = "الصنف";
            this.Col_Item_Name.MinimumWidth = 75;
            this.Col_Item_Name.Name = "Col_Item_Name";
            // 
            // Col_Item_ID
            // 
            this.Col_Item_ID.HeaderText = "";
            this.Col_Item_ID.MinimumWidth = 8;
            this.Col_Item_ID.Name = "Col_Item_ID";
            this.Col_Item_ID.Visible = false;
            this.Col_Item_ID.Width = 150;
            // 
            // Col_Unit_ID
            // 
            this.Col_Unit_ID.HeaderText = "";
            this.Col_Unit_ID.MinimumWidth = 8;
            this.Col_Unit_ID.Name = "Col_Unit_ID";
            this.Col_Unit_ID.Visible = false;
            this.Col_Unit_ID.Width = 150;
            // 
            // Col_Unit_Name
            // 
            this.Col_Unit_Name.FillWeight = 65F;
            this.Col_Unit_Name.HeaderText = "الوحدة";
            this.Col_Unit_Name.MinimumWidth = 58;
            this.Col_Unit_Name.Name = "Col_Unit_Name";
            // 
            // Col_Quantity
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.Format = "N2";
            this.Col_Quantity.DefaultCellStyle = dataGridViewCellStyle2;
            this.Col_Quantity.FillWeight = 60F;
            this.Col_Quantity.HeaderText = "الكمية";
            this.Col_Quantity.MinimumWidth = 54;
            this.Col_Quantity.Name = "Col_Quantity";
            // 
            // Col_Discount_Value
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Format = "N2";
            this.Col_Discount_Value.DefaultCellStyle = dataGridViewCellStyle3;
            this.Col_Discount_Value.FillWeight = 68F;
            this.Col_Discount_Value.HeaderText = "خصم[فعلي]";
            this.Col_Discount_Value.MinimumWidth = 62;
            this.Col_Discount_Value.Name = "Col_Discount_Value";
            // 
            // Col_Estimated_Price
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Format = "N2";
            this.Col_Estimated_Price.DefaultCellStyle = dataGridViewCellStyle4;
            this.Col_Estimated_Price.FillWeight = 75F;
            this.Col_Estimated_Price.HeaderText = "السعر [التقديري]";
            this.Col_Estimated_Price.MinimumWidth = 68;
            this.Col_Estimated_Price.Name = "Col_Estimated_Price";
            // 
            // Col_Actual_Price
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.Format = "N2";
            this.Col_Actual_Price.DefaultCellStyle = dataGridViewCellStyle5;
            this.Col_Actual_Price.FillWeight = 75F;
            this.Col_Actual_Price.HeaderText = "السعر [الفعلي]";
            this.Col_Actual_Price.MinimumWidth = 68;
            this.Col_Actual_Price.Name = "Col_Actual_Price";
            // 
            // Col_Actual_Total
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(249)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle6.Format = "N2";
            this.Col_Actual_Total.DefaultCellStyle = dataGridViewCellStyle6;
            this.Col_Actual_Total.FillWeight = 80F;
            this.Col_Actual_Total.HeaderText = "الإجمالي [فعلي]";
            this.Col_Actual_Total.MinimumWidth = 72;
            this.Col_Actual_Total.Name = "Col_Actual_Total";
            // 
            // Col_Agency_Discount
            // 
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.Format = "N2";
            this.Col_Agency_Discount.DefaultCellStyle = dataGridViewCellStyle7;
            this.Col_Agency_Discount.FillWeight = 68F;
            this.Col_Agency_Discount.HeaderText = "الوكالة";
            this.Col_Agency_Discount.MinimumWidth = 60;
            this.Col_Agency_Discount.Name = "Col_Agency_Discount";
            // 
            // Col_Zakat_Amount
            // 
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.Format = "N2";
            this.Col_Zakat_Amount.DefaultCellStyle = dataGridViewCellStyle8;
            this.Col_Zakat_Amount.FillWeight = 68F;
            this.Col_Zakat_Amount.HeaderText = "الزكاة";
            this.Col_Zakat_Amount.MinimumWidth = 60;
            this.Col_Zakat_Amount.Name = "Col_Zakat_Amount";
            // 
            // Col_Net_Amount
            // 
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.LightYellow;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle9.Format = "N2";
            this.Col_Net_Amount.DefaultCellStyle = dataGridViewCellStyle9;
            this.Col_Net_Amount.FillWeight = 78F;
            this.Col_Net_Amount.HeaderText = "الصافي";
            this.Col_Net_Amount.MinimumWidth = 68;
            this.Col_Net_Amount.Name = "Col_Net_Amount";
            // 
            // Col_Notes
            // 
            this.Col_Notes.FillWeight = 90F;
            this.Col_Notes.HeaderText = "ملاحظات السطر";
            this.Col_Notes.MinimumWidth = 75;
            this.Col_Notes.Name = "Col_Notes";
            // 
            // pnlTotalsBar
            // 
            this.pnlTotalsBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTotalsBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlTotalsBar.Controls.Add(this.Total_Actual_Value);
            this.pnlTotalsBar.Controls.Add(this.lblTotalActual);
            this.pnlTotalsBar.Location = new System.Drawing.Point(0, 584);
            this.pnlTotalsBar.Name = "pnlTotalsBar";
            this.pnlTotalsBar.Size = new System.Drawing.Size(1180, 38);
            this.pnlTotalsBar.TabIndex = 85;
            this.pnlTotalsBar.Tag = "ONYX_TOTALS_BAR";
            // 
            // pnlAuditBar
            // 
            this.pnlAuditBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlAuditBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this.pnlAuditBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAuditBar.Controls.Add(label4);
            this.pnlAuditBar.Controls.Add(label3);
            this.pnlAuditBar.Controls.Add(label2);
            this.pnlAuditBar.Controls.Add(label5);
            this.pnlAuditBar.Controls.Add(this.txt_UpdatedAt);
            this.pnlAuditBar.Controls.Add(this.txt_UpdatedBy);
            this.pnlAuditBar.Controls.Add(this.txt_CreatedBy);
            this.pnlAuditBar.Controls.Add(this.txt_CreatedAt);
            this.pnlAuditBar.Location = new System.Drawing.Point(0, 622);
            this.pnlAuditBar.Name = "pnlAuditBar";
            this.pnlAuditBar.Size = new System.Drawing.Size(1180, 58);
            this.pnlAuditBar.TabIndex = 86;
            this.pnlAuditBar.Tag = "ONYX_AUDIT_FOOTER";
            // 
            // ShipmentEvaluationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1180, 680);
            this.Controls.Add(this.pnlAuditBar);
            this.Controls.Add(this.pnlTotalsBar);
            this.Controls.Add(this.AlRowadToolBar);
            this.Controls.Add(this.dgv_Details);
            this.Controls.Add(this.txt_Driver_Phone);
            this.Controls.Add(this.txt_Driver_Name);
            this.Controls.Add(this.txt_Notes);
            this.Controls.Add(this.ملاحظات);
            this.Controls.Add(this.رقم_لوحة_المركبة);
            this.Controls.Add(this.txt_Vehicle_Number);
            this.Controls.Add(this.txt_Shipment_Code);
            this.Controls.Add(this.حالة_المستند);
            this.Controls.Add(this.التاريخ);
            this.Controls.Add(this.اسم_السائق);
            this.Controls.Add(this.Status_Code);
            this.Controls.Add(this.رقم_المستند);
            this.Controls.Add(this.txt_Shipment_ID);
            this.Controls.Add(this.dtp_Receipt_Date);
            this.MinimumSize = new System.Drawing.Size(1060, 560);
            this.Name = "ShipmentEvaluationForm";
            this.Text = "التقييم الفعلي للحمولة";
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Details)).EndInit();
            this.pnlTotalsBar.ResumeLayout(false);
            this.pnlTotalsBar.PerformLayout();
            this.pnlAuditBar.ResumeLayout(false);
            this.pnlAuditBar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private UI.Controls.AlRowadDateTextBox dtp_Receipt_Date;
        private System.Windows.Forms.TextBox txt_Shipment_ID;
        private System.Windows.Forms.Label رقم_المستند;
        private System.Windows.Forms.ComboBox Status_Code;
        private System.Windows.Forms.Label اسم_السائق;
        private System.Windows.Forms.Label التاريخ;
        private System.Windows.Forms.Label حالة_المستند;
        private System.Windows.Forms.TextBox txt_Shipment_Code;
        private System.Windows.Forms.Label رقم_لوحة_المركبة;
        private System.Windows.Forms.TextBox txt_Vehicle_Number;
        private System.Windows.Forms.TextBox txt_Notes;
        private System.Windows.Forms.Label ملاحظات;
        private System.Windows.Forms.TextBox txt_UpdatedAt;
        private System.Windows.Forms.TextBox txt_UpdatedBy;
        private System.Windows.Forms.TextBox txt_CreatedBy;
        private System.Windows.Forms.TextBox txt_CreatedAt;
        private System.Windows.Forms.TextBox txt_Driver_Name;
        private System.Windows.Forms.TextBox txt_Driver_Phone;
        private System.Windows.Forms.TextBox Total_Actual_Value;
        private System.Windows.Forms.Label lblTotalActual;
        private System.Windows.Forms.Panel pnlTotalsBar;
        private System.Windows.Forms.Panel pnlAuditBar;
        private UI.Controls.AlRowadToolBar AlRowadToolBar;
        private UI.Controls.AlRowadDataGridView dgv_Details;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Serial;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Farmer_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Farmer_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Item_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Item_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Unit_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Unit_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Quantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Discount_Value;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Estimated_Price;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Actual_Price;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Actual_Total;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Agency_Discount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Zakat_Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Net_Amount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Notes;
    }
}