namespace AlRowad_ERP.Forms
{
    partial class ShipmentReceiptForm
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
            this.txt_Total_Estimated = new System.Windows.Forms.TextBox();
            this.dgv_Details = new AlRowad_ERP.UI.Controls.AlRowadDataGridView();
            this.AlRowadToolBar = new AlRowad_ERP.UI.Controls.AlRowadToolBar();
            this.pnlTotalsBar = new System.Windows.Forms.Panel();
            this.pnlAuditBar = new System.Windows.Forms.Panel();
            this.lblTotalEstimated = new System.Windows.Forms.Label();
            this.Col_Serial = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Farmer_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Farmer_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Item_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Item_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Unit_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Unit_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Quantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Estimated_Discount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Estimated_Price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Estimated_Total = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            this.dtp_Receipt_Date.DateValue = new System.DateTime(2026, 10, 5, 0, 0, 0, 0);
            this.dtp_Receipt_Date.Location = new System.Drawing.Point(318, 60);
            this.dtp_Receipt_Date.Margin = new System.Windows.Forms.Padding(4);
            this.dtp_Receipt_Date.MaxLength = 10;
            this.dtp_Receipt_Date.Name = "dtp_Receipt_Date";
            this.dtp_Receipt_Date.Size = new System.Drawing.Size(136, 24);
            this.dtp_Receipt_Date.TabIndex = 0;
            this.dtp_Receipt_Date.Text = "05/10/2026";
            this.dtp_Receipt_Date.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Shipment_ID
            // 
            this.txt_Shipment_ID.Location = new System.Drawing.Point(104, 60);
            this.txt_Shipment_ID.Margin = new System.Windows.Forms.Padding(4);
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
            this.Status_Code.Margin = new System.Windows.Forms.Padding(4);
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
            this.txt_Shipment_Code.Margin = new System.Windows.Forms.Padding(4);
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
            this.txt_Vehicle_Number.Margin = new System.Windows.Forms.Padding(4);
            this.txt_Vehicle_Number.Name = "txt_Vehicle_Number";
            this.txt_Vehicle_Number.Size = new System.Drawing.Size(140, 24);
            this.txt_Vehicle_Number.TabIndex = 9;
            // 
            // txt_Notes
            // 
            this.txt_Notes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_Notes.Location = new System.Drawing.Point(550, 90);
            this.txt_Notes.Margin = new System.Windows.Forms.Padding(4);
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
            this.txt_Driver_Name.Margin = new System.Windows.Forms.Padding(4);
            this.txt_Driver_Name.Name = "txt_Driver_Name";
            this.txt_Driver_Name.Size = new System.Drawing.Size(210, 24);
            this.txt_Driver_Name.TabIndex = 79;
            // 
            // txt_Driver_Phone
            // 
            this.txt_Driver_Phone.Location = new System.Drawing.Point(318, 90);
            this.txt_Driver_Phone.Margin = new System.Windows.Forms.Padding(4);
            this.txt_Driver_Phone.Name = "txt_Driver_Phone";
            this.txt_Driver_Phone.Size = new System.Drawing.Size(136, 24);
            this.txt_Driver_Phone.TabIndex = 80;
            // 
            // lblTotalEstimated
            // 
            this.lblTotalEstimated.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalEstimated.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblTotalEstimated.Location = new System.Drawing.Point(1042, 8);
            this.lblTotalEstimated.Name = "lblTotalEstimated";
            this.lblTotalEstimated.Size = new System.Drawing.Size(122, 22);
            this.lblTotalEstimated.TabIndex = 81;
            this.lblTotalEstimated.Text = "الإجمالي التقديري:";
            this.lblTotalEstimated.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Total_Estimated
            // 
            this.txt_Total_Estimated.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_Total_Estimated.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.txt_Total_Estimated.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txt_Total_Estimated.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.txt_Total_Estimated.Location = new System.Drawing.Point(854, 7);
            this.txt_Total_Estimated.Margin = new System.Windows.Forms.Padding(4);
            this.txt_Total_Estimated.Name = "txt_Total_Estimated";
            this.txt_Total_Estimated.ReadOnly = true;
            this.txt_Total_Estimated.Size = new System.Drawing.Size(182, 24);
            this.txt_Total_Estimated.TabIndex = 82;
            this.txt_Total_Estimated.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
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
            this.Col_Estimated_Discount,
            this.Col_Estimated_Price,
            this.Col_Estimated_Total,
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
            // Col_Serial
            // 
            this.Col_Serial.FillWeight = 30F;
            this.Col_Serial.HeaderText = "▣";
            this.Col_Serial.MinimumWidth = 34;
            this.Col_Serial.Name = "Col_Serial";
            // 
            // Col_Farmer_Name
            // 
            this.Col_Farmer_Name.FillWeight = 135F;
            this.Col_Farmer_Name.HeaderText = "اسم المزارع";
            this.Col_Farmer_Name.MinimumWidth = 100;
            this.Col_Farmer_Name.Name = "Col_Farmer_Name";
            // 
            // Col_Farmer_ID
            // 
            this.Col_Farmer_ID.HeaderText = "رقم حساب المزارع";
            this.Col_Farmer_ID.MinimumWidth = 8;
            this.Col_Farmer_ID.Name = "Col_Farmer_ID";
            this.Col_Farmer_ID.Visible = false;
            this.Col_Farmer_ID.Width = 150;
            // 
            // Col_Item_Name
            // 
            this.Col_Item_Name.FillWeight = 115F;
            this.Col_Item_Name.HeaderText = "الصنف";
            this.Col_Item_Name.MinimumWidth = 85;
            this.Col_Item_Name.Name = "Col_Item_Name";
            // 
            // Col_Item_ID
            // 
            this.Col_Item_ID.HeaderText = "رقم الصنف";
            this.Col_Item_ID.MinimumWidth = 8;
            this.Col_Item_ID.Name = "Col_Item_ID";
            this.Col_Item_ID.Visible = false;
            this.Col_Item_ID.Width = 150;
            // 
            // Col_Unit_ID
            // 
            this.Col_Unit_ID.HeaderText = "الوحدة";
            this.Col_Unit_ID.MinimumWidth = 8;
            this.Col_Unit_ID.Name = "Col_Unit_ID";
            this.Col_Unit_ID.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Col_Unit_ID.Visible = false;
            this.Col_Unit_ID.Width = 171;
            // 
            // Col_Unit_Name
            // 
            this.Col_Unit_Name.FillWeight = 78F;
            this.Col_Unit_Name.HeaderText = "الوحدة";
            this.Col_Unit_Name.MinimumWidth = 65;
            this.Col_Unit_Name.Name = "Col_Unit_Name";
            // 
            // Col_Quantity
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.Format = "N2";
            this.Col_Quantity.DefaultCellStyle = dataGridViewCellStyle2;
            this.Col_Quantity.FillWeight = 75F;
            this.Col_Quantity.HeaderText = "الكمية";
            this.Col_Quantity.MinimumWidth = 65;
            this.Col_Quantity.Name = "Col_Quantity";
            // 
            // Col_Estimated_Discount
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Format = "N2";
            this.Col_Estimated_Discount.DefaultCellStyle = dataGridViewCellStyle3;
            this.Col_Estimated_Discount.FillWeight = 85F;
            this.Col_Estimated_Discount.HeaderText = "الخصم [تقديري]";
            this.Col_Estimated_Discount.MinimumWidth = 75;
            this.Col_Estimated_Discount.Name = "Col_Estimated_Discount";
            // 
            // Col_Estimated_Price
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Format = "#,##0.####";
            this.Col_Estimated_Price.DefaultCellStyle = dataGridViewCellStyle4;
            this.Col_Estimated_Price.FillWeight = 85F;
            this.Col_Estimated_Price.HeaderText = "السعر[تقديري]";
            this.Col_Estimated_Price.MinimumWidth = 75;
            this.Col_Estimated_Price.Name = "Col_Estimated_Price";
            // 
            // Col_Estimated_Total
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(240, 249, 255);
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle5.Format = "N2";
            this.Col_Estimated_Total.DefaultCellStyle = dataGridViewCellStyle5;
            this.Col_Estimated_Total.FillWeight = 95F;
            this.Col_Estimated_Total.HeaderText = "الاجمالي[تقديري]";
            this.Col_Estimated_Total.MinimumWidth = 85;
            this.Col_Estimated_Total.Name = "Col_Estimated_Total";
            // 
            // Col_Notes
            // 
            this.Col_Notes.FillWeight = 110F;
            this.Col_Notes.HeaderText = "ملاحظات";
            this.Col_Notes.MinimumWidth = 85;
            this.Col_Notes.Name = "Col_Notes";
            // 
            // pnlTotalsBar
            // 
            this.pnlTotalsBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTotalsBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlTotalsBar.Controls.Add(this.txt_Total_Estimated);
            this.pnlTotalsBar.Controls.Add(this.lblTotalEstimated);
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
            // ShipmentReceiptForm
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
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1060, 560);
            this.Name = "ShipmentReceiptForm";
            this.Tag = "";
            this.Text = "بيانات الحمولة";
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
        private System.Windows.Forms.TextBox txt_Total_Estimated;
        private System.Windows.Forms.Label lblTotalEstimated;
        private System.Windows.Forms.Panel pnlTotalsBar;
        private System.Windows.Forms.Panel pnlAuditBar;
        private UI.Controls.AlRowadDataGridView dgv_Details;
        private UI.Controls.AlRowadToolBar AlRowadToolBar;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Serial;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Farmer_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Farmer_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Item_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Item_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Unit_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Unit_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Quantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Estimated_Discount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Estimated_Price;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Estimated_Total;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Notes;
    }
}