namespace AlRowad_ERP.Forms
{
    partial class AuctionReceiptForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.Label label4;
            System.Windows.Forms.Label label3;
            System.Windows.Forms.Label label2;
            System.Windows.Forms.Label label1;
            this.toolTipInfo = new System.Windows.Forms.ToolTip(this.components);
            this.chkShowAllCustomers = new System.Windows.Forms.CheckBox();
            this.alRowadToolBar = new AlRowad_ERP.UI.Controls.AlRowadToolBar();
            this.lblReceiptCode = new System.Windows.Forms.Label();
            this.txtReceiptCode = new System.Windows.Forms.TextBox();
            this.lblReceiptDate = new System.Windows.Forms.Label();
            this.dtpReceiptDate = new AlRowad_ERP.UI.Controls.AlRowadDateTextBox();
            this.lblSettlementMode = new System.Windows.Forms.Label();
            this.cmbSettlementMode = new System.Windows.Forms.ComboBox();
            this.lblStatusBadge = new System.Windows.Forms.Label();
            this.lblFarmer = new System.Windows.Forms.Label();
            this.txtFarmerId = new System.Windows.Forms.TextBox();
            this.txtFarmerName = new System.Windows.Forms.TextBox();
            this.lblVehicle = new System.Windows.Forms.Label();
            this.txtVehicle = new System.Windows.Forms.TextBox();
            this.lblDriver = new System.Windows.Forms.Label();
            this.txtDriver = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblPolicyHint = new System.Windows.Forms.Label();
            this.dataGridViewCellStyle3 = new AlRowad_ERP.UI.Controls.AlRowadDataGridView();
            this.Col_Serial = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Item_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Item_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Unit_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Unit_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Buyer_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Buyer_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCommissionAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colZakatAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNetToFarmer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRowStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotalGross = new System.Windows.Forms.Label();
            this.txtTotalGross = new AlRowad_ERP.UI.Controls.AlRowadNumericTextBox();
            this.lblTotalCommission = new System.Windows.Forms.Label();
            this.txtTotalCommission = new AlRowad_ERP.UI.Controls.AlRowadNumericTextBox();
            this.lblTotalZakat = new System.Windows.Forms.Label();
            this.txtTotalZakat = new AlRowad_ERP.UI.Controls.AlRowadNumericTextBox();
            this.lblTotalHandling = new System.Windows.Forms.Label();
            this.txtTotalHandling = new AlRowad_ERP.UI.Controls.AlRowadNumericTextBox();
            this.lblNetPayable = new System.Windows.Forms.Label();
            this.txtNetPayable = new AlRowad_ERP.UI.Controls.AlRowadNumericTextBox();
            this.txtUpdatedAt = new System.Windows.Forms.TextBox();
            this.txtUpdatedBy = new System.Windows.Forms.TextBox();
            this.txtCreatedBy = new System.Windows.Forms.TextBox();
            this.txtCreatedAt = new System.Windows.Forms.TextBox();
            label4 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCellStyle3)).BeginInit();
            this.SuspendLayout();
            // 
            // chkShowAllCustomers
            // 
            this.chkShowAllCustomers.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkShowAllCustomers.Location = new System.Drawing.Point(971, 136);
            this.chkShowAllCustomers.Name = "chkShowAllCustomers";
            this.chkShowAllCustomers.Size = new System.Drawing.Size(193, 28);
            this.chkShowAllCustomers.TabIndex = 16;
            this.chkShowAllCustomers.Text = "عرض كل العملاء";
            this.toolTipInfo.SetToolTip(this.chkShowAllCustomers, "عند عدم التحديد تظهر فقط حسابات مشتري الحراج (Is_Auction_Buyer = 1).");
            this.chkShowAllCustomers.UseVisualStyleBackColor = true;
            // 
            // alRowadToolBar
            // 
            this.alRowadToolBar.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.alRowadToolBar.BackColor = System.Drawing.Color.Transparent;
            this.alRowadToolBar.Cursor = System.Windows.Forms.Cursors.PanNW;
            this.alRowadToolBar.Location = new System.Drawing.Point(98, 6);
            this.alRowadToolBar.Name = "alRowadToolBar";
            this.alRowadToolBar.Size = new System.Drawing.Size(984, 48);
            this.alRowadToolBar.TabIndex = 0;
            // 
            // lblReceiptCode
            // 
            this.lblReceiptCode.Location = new System.Drawing.Point(16, 60);
            this.lblReceiptCode.Name = "lblReceiptCode";
            this.lblReceiptCode.Size = new System.Drawing.Size(105, 28);
            this.lblReceiptCode.TabIndex = 1;
            this.lblReceiptCode.Text = "رقم الحراج:";
            this.lblReceiptCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtReceiptCode
            // 
            this.txtReceiptCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.txtReceiptCode.Location = new System.Drawing.Point(126, 60);
            this.txtReceiptCode.Name = "txtReceiptCode";
            this.txtReceiptCode.ReadOnly = true;
            this.txtReceiptCode.Size = new System.Drawing.Size(175, 30);
            this.txtReceiptCode.TabIndex = 2;
            this.txtReceiptCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblReceiptDate
            // 
            this.lblReceiptDate.Location = new System.Drawing.Point(316, 60);
            this.lblReceiptDate.Name = "lblReceiptDate";
            this.lblReceiptDate.Size = new System.Drawing.Size(75, 28);
            this.lblReceiptDate.TabIndex = 3;
            this.lblReceiptDate.Text = "التاريخ:";
            this.lblReceiptDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpReceiptDate
            // 
            this.dtpReceiptDate.DateValue = new System.DateTime(2026, 12, 28, 0, 0, 0, 0);
            this.dtpReceiptDate.Location = new System.Drawing.Point(396, 60);
            this.dtpReceiptDate.MaxLength = 10;
            this.dtpReceiptDate.Name = "dtpReceiptDate";
            this.dtpReceiptDate.Size = new System.Drawing.Size(165, 30);
            this.dtpReceiptDate.TabIndex = 4;
            this.dtpReceiptDate.Text = "28/12/2026";
            this.dtpReceiptDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblSettlementMode
            // 
            this.lblSettlementMode.Location = new System.Drawing.Point(576, 60);
            this.lblSettlementMode.Name = "lblSettlementMode";
            this.lblSettlementMode.Size = new System.Drawing.Size(100, 28);
            this.lblSettlementMode.TabIndex = 5;
            this.lblSettlementMode.Text = "نمط التقييد:";
            this.lblSettlementMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbSettlementMode
            // 
            this.cmbSettlementMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSettlementMode.Location = new System.Drawing.Point(681, 60);
            this.cmbSettlementMode.Name = "cmbSettlementMode";
            this.cmbSettlementMode.Size = new System.Drawing.Size(210, 33);
            this.cmbSettlementMode.TabIndex = 6;
            // 
            // lblStatusBadge
            // 
            this.lblStatusBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.lblStatusBadge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblStatusBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.lblStatusBadge.Location = new System.Drawing.Point(906, 59);
            this.lblStatusBadge.Name = "lblStatusBadge";
            this.lblStatusBadge.Size = new System.Drawing.Size(258, 30);
            this.lblStatusBadge.TabIndex = 7;
            this.lblStatusBadge.Text = "الحالة: عرض";
            this.lblStatusBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFarmer
            // 
            this.lblFarmer.Location = new System.Drawing.Point(16, 98);
            this.lblFarmer.Name = "lblFarmer";
            this.lblFarmer.Size = new System.Drawing.Size(105, 28);
            this.lblFarmer.TabIndex = 8;
            this.lblFarmer.Text = "المزارع:";
            this.lblFarmer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtFarmerId
            // 
            this.txtFarmerId.Location = new System.Drawing.Point(126, 98);
            this.txtFarmerId.Name = "txtFarmerId";
            this.txtFarmerId.Size = new System.Drawing.Size(90, 30);
            this.txtFarmerId.TabIndex = 9;
            this.txtFarmerId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtFarmerName
            // 
            this.txtFarmerName.Location = new System.Drawing.Point(221, 98);
            this.txtFarmerName.Name = "txtFarmerName";
            this.txtFarmerName.Size = new System.Drawing.Size(195, 30);
            this.txtFarmerName.TabIndex = 9;
            // 
            // lblVehicle
            // 
            this.lblVehicle.Location = new System.Drawing.Point(431, 98);
            this.lblVehicle.Name = "lblVehicle";
            this.lblVehicle.Size = new System.Drawing.Size(105, 28);
            this.lblVehicle.TabIndex = 10;
            this.lblVehicle.Text = "رقم المركبة:";
            this.lblVehicle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtVehicle
            // 
            this.txtVehicle.Location = new System.Drawing.Point(541, 98);
            this.txtVehicle.Name = "txtVehicle";
            this.txtVehicle.Size = new System.Drawing.Size(175, 30);
            this.txtVehicle.TabIndex = 11;
            // 
            // lblDriver
            // 
            this.lblDriver.Location = new System.Drawing.Point(731, 98);
            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Size = new System.Drawing.Size(110, 28);
            this.lblDriver.TabIndex = 12;
            this.lblDriver.Text = "اسم السائق:";
            this.lblDriver.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDriver
            // 
            this.txtDriver.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDriver.Location = new System.Drawing.Point(846, 98);
            this.txtDriver.Name = "txtDriver";
            this.txtDriver.Size = new System.Drawing.Size(318, 30);
            this.txtDriver.TabIndex = 13;
            // 
            // lblNotes
            // 
            this.lblNotes.Location = new System.Drawing.Point(16, 136);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(105, 28);
            this.lblNotes.TabIndex = 14;
            this.lblNotes.Text = "ملاحظات:";
            this.lblNotes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtNotes
            // 
            this.txtNotes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNotes.Location = new System.Drawing.Point(126, 136);
            this.txtNotes.MaxLength = 300;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(830, 30);
            this.txtNotes.TabIndex = 15;
            // 
            // lblPolicyHint
            // 
            this.lblPolicyHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPolicyHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblPolicyHint.Location = new System.Drawing.Point(16, 172);
            this.lblPolicyHint.Name = "lblPolicyHint";
            this.lblPolicyHint.Size = new System.Drawing.Size(1148, 26);
            this.lblPolicyHint.TabIndex = 17;
            this.lblPolicyHint.Text = "الإضافة مباشرة بآخر سطر بالجدول • الحذف والتكرار عبر الزر الأيمن للفأرة.";
            this.lblPolicyHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dataGridViewCellStyle3
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(204)))));
            this.dataGridViewCellStyle3.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewCellStyle3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewCellStyle3.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewCellStyle3.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dataGridViewCellStyle3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dataGridViewCellStyle3.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            this.dataGridViewCellStyle3.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.DarkBlue;
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewCellStyle3.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewCellStyle3.ColumnHeadersHeight = 36;
            this.dataGridViewCellStyle3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewCellStyle3.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_Serial,
            this.Col_Item_ID,
            this.Col_Item_Name,
            this.Col_Unit_ID,
            this.Col_Unit_Name,
            this.Col_Buyer_ID,
            this.Col_Buyer_Name,
            this.colQuantity,
            this.colUnitPrice,
            this.colTotalAmount,
            this.colCommissionAmount,
            this.colZakatAmount,
            this.colNetToFarmer,
            this.colRowStatus});
            this.dataGridViewCellStyle3.EnableHeadersVisualStyles = false;
            this.dataGridViewCellStyle3.Location = new System.Drawing.Point(16, 204);
            this.dataGridViewCellStyle3.MultiSelect = false;
            this.dataGridViewCellStyle3.Name = "dataGridViewCellStyle3";
            this.dataGridViewCellStyle3.RowHeadersVisible = false;
            this.dataGridViewCellStyle3.RowHeadersWidth = 62;
            this.dataGridViewCellStyle3.RowTemplate.Height = 28;
            this.dataGridViewCellStyle3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridViewCellStyle3.Size = new System.Drawing.Size(1148, 304);
            this.dataGridViewCellStyle3.TabIndex = 18;
            // 
            // Col_Serial
            // 
            this.Col_Serial.FillWeight = 32F;
            this.Col_Serial.HeaderText = "▣";
            this.Col_Serial.MinimumWidth = 36;
            this.Col_Serial.Name = "Col_Serial";
            this.Col_Serial.ReadOnly = true;
            // 
            // Col_Item_ID
            // 
            this.Col_Item_ID.MinimumWidth = 8;
            this.Col_Item_ID.Name = "Col_Item_ID";
            this.Col_Item_ID.Visible = false;
            // 
            // Col_Item_Name
            // 
            this.Col_Item_Name.FillWeight = 115F;
            this.Col_Item_Name.HeaderText = "الصنف (F9)";
            this.Col_Item_Name.MinimumWidth = 90;
            this.Col_Item_Name.Name = "Col_Item_Name";
            // 
            // Col_Unit_ID
            // 
            this.Col_Unit_ID.MinimumWidth = 8;
            this.Col_Unit_ID.Name = "Col_Unit_ID";
            this.Col_Unit_ID.Visible = false;
            // 
            // Col_Unit_Name
            // 
            this.Col_Unit_Name.FillWeight = 78F;
            this.Col_Unit_Name.HeaderText = "الوحدة (F9)";
            this.Col_Unit_Name.MinimumWidth = 68;
            this.Col_Unit_Name.Name = "Col_Unit_Name";
            // 
            // Col_Buyer_ID
            // 
            this.Col_Buyer_ID.MinimumWidth = 8;
            this.Col_Buyer_ID.Name = "Col_Buyer_ID";
            this.Col_Buyer_ID.Visible = false;
            // 
            // Col_Buyer_Name
            // 
            this.Col_Buyer_Name.FillWeight = 135F;
            this.Col_Buyer_Name.HeaderText = "المشتري (F9)";
            this.Col_Buyer_Name.MinimumWidth = 105;
            this.Col_Buyer_Name.Name = "Col_Buyer_Name";
            // 
            // colQuantity
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Format = "N2";
            this.colQuantity.DefaultCellStyle = dataGridViewCellStyle4;
            this.colQuantity.FillWeight = 72F;
            this.colQuantity.HeaderText = "الكمية";
            this.colQuantity.MinimumWidth = 65;
            this.colQuantity.Name = "colQuantity";
            // 
            // colUnitPrice
            // 
            this.colUnitPrice.DefaultCellStyle = dataGridViewCellStyle4;
            this.colUnitPrice.FillWeight = 82F;
            this.colUnitPrice.HeaderText = "سعر الوحدة";
            this.colUnitPrice.MinimumWidth = 75;
            this.colUnitPrice.Name = "colUnitPrice";
            // 
            // colTotalAmount
            // 
            this.colTotalAmount.DefaultCellStyle = dataGridViewCellStyle4;
            this.colTotalAmount.FillWeight = 90F;
            this.colTotalAmount.HeaderText = "الإجمالي";
            this.colTotalAmount.MinimumWidth = 80;
            this.colTotalAmount.Name = "colTotalAmount";
            this.colTotalAmount.ReadOnly = true;
            // 
            // colCommissionAmount
            // 
            this.colCommissionAmount.DefaultCellStyle = dataGridViewCellStyle4;
            this.colCommissionAmount.FillWeight = 98F;
            this.colCommissionAmount.HeaderText = "وكالة الرعوي";
            this.colCommissionAmount.MinimumWidth = 90;
            this.colCommissionAmount.Name = "colCommissionAmount";
            // 
            // colZakatAmount
            // 
            this.colZakatAmount.DefaultCellStyle = dataGridViewCellStyle4;
            this.colZakatAmount.FillWeight = 96F;
            this.colZakatAmount.HeaderText = "الزكاة";
            this.colZakatAmount.MinimumWidth = 85;
            this.colZakatAmount.Name = "colZakatAmount";
            // 
            // colNetToFarmer
            // 
            this.colNetToFarmer.DefaultCellStyle = dataGridViewCellStyle4;
            this.colNetToFarmer.HeaderText = "صافي المزارع";
            this.colNetToFarmer.MinimumWidth = 92;
            this.colNetToFarmer.Name = "colNetToFarmer";
            this.colNetToFarmer.ReadOnly = true;
            // 
            // colRowStatus
            // 
            this.colRowStatus.FillWeight = 78F;
            this.colRowStatus.HeaderText = "الحالة";
            this.colRowStatus.MinimumWidth = 70;
            this.colRowStatus.Name = "colRowStatus";
            this.colRowStatus.ReadOnly = true;
            // 
            // lblTotalGross
            // 
            this.lblTotalGross.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotalGross.Location = new System.Drawing.Point(815, 517);
            this.lblTotalGross.Name = "lblTotalGross";
            this.lblTotalGross.Size = new System.Drawing.Size(85, 28);
            this.lblTotalGross.TabIndex = 19;
            this.lblTotalGross.Text = "إجمالي البيع:";
            this.lblTotalGross.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTotalGross
            // 
            this.txtTotalGross.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtTotalGross.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.txtTotalGross.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.txtTotalGross.Location = new System.Drawing.Point(930, 516);
            this.txtTotalGross.Name = "txtTotalGross";
            this.txtTotalGross.ReadOnly = true;
            this.txtTotalGross.Size = new System.Drawing.Size(222, 30);
            this.txtTotalGross.TabIndex = 20;
            this.txtTotalGross.Text = "0.00";
            this.txtTotalGross.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblTotalCommission
            // 
            this.lblTotalCommission.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotalCommission.Location = new System.Drawing.Point(815, 553);
            this.lblTotalCommission.Name = "lblTotalCommission";
            this.lblTotalCommission.Size = new System.Drawing.Size(98, 28);
            this.lblTotalCommission.TabIndex = 21;
            this.lblTotalCommission.Text = "وكالة الرعوي:";
            this.lblTotalCommission.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTotalCommission
            // 
            this.txtTotalCommission.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtTotalCommission.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.txtTotalCommission.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.txtTotalCommission.Location = new System.Drawing.Point(930, 552);
            this.txtTotalCommission.Name = "txtTotalCommission";
            this.txtTotalCommission.ReadOnly = true;
            this.txtTotalCommission.Size = new System.Drawing.Size(222, 30);
            this.txtTotalCommission.TabIndex = 22;
            this.txtTotalCommission.Text = "0.00";
            this.txtTotalCommission.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblTotalZakat
            // 
            this.lblTotalZakat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotalZakat.Location = new System.Drawing.Point(815, 589);
            this.lblTotalZakat.Name = "lblTotalZakat";
            this.lblTotalZakat.Size = new System.Drawing.Size(85, 28);
            this.lblTotalZakat.TabIndex = 23;
            this.lblTotalZakat.Text = "الزكاة:";
            this.lblTotalZakat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTotalZakat
            // 
            this.txtTotalZakat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtTotalZakat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.txtTotalZakat.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.txtTotalZakat.Location = new System.Drawing.Point(930, 588);
            this.txtTotalZakat.Name = "txtTotalZakat";
            this.txtTotalZakat.ReadOnly = true;
            this.txtTotalZakat.Size = new System.Drawing.Size(222, 30);
            this.txtTotalZakat.TabIndex = 24;
            this.txtTotalZakat.Text = "0.00";
            this.txtTotalZakat.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblTotalHandling
            // 
            this.lblTotalHandling.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotalHandling.Location = new System.Drawing.Point(815, 625);
            this.lblTotalHandling.Name = "lblTotalHandling";
            this.lblTotalHandling.Size = new System.Drawing.Size(98, 28);
            this.lblTotalHandling.TabIndex = 25;
            this.lblTotalHandling.Text = "الخصم الإضافي:";
            this.lblTotalHandling.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTotalHandling
            // 
            this.txtTotalHandling.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtTotalHandling.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.txtTotalHandling.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.txtTotalHandling.Location = new System.Drawing.Point(930, 624);
            this.txtTotalHandling.Name = "txtTotalHandling";
            this.txtTotalHandling.ReadOnly = true;
            this.txtTotalHandling.Size = new System.Drawing.Size(222, 30);
            this.txtTotalHandling.TabIndex = 26;
            this.txtTotalHandling.Text = "0.00";
            this.txtTotalHandling.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblNetPayable
            // 
            this.lblNetPayable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblNetPayable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblNetPayable.Location = new System.Drawing.Point(815, 661);
            this.lblNetPayable.Name = "lblNetPayable";
            this.lblNetPayable.Size = new System.Drawing.Size(98, 28);
            this.lblNetPayable.TabIndex = 27;
            this.lblNetPayable.Text = "صافي المزارع:";
            this.lblNetPayable.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtNetPayable
            // 
            this.txtNetPayable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtNetPayable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.txtNetPayable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.txtNetPayable.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.txtNetPayable.Location = new System.Drawing.Point(930, 660);
            this.txtNetPayable.Name = "txtNetPayable";
            this.txtNetPayable.ReadOnly = true;
            this.txtNetPayable.Size = new System.Drawing.Size(222, 30);
            this.txtNetPayable.TabIndex = 28;
            this.txtNetPayable.Text = "0.00";
            this.txtNetPayable.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Cursor = System.Windows.Forms.Cursors.Default;
            label4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            label4.Location = new System.Drawing.Point(34, 637);
            label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            label4.Size = new System.Drawing.Size(107, 25);
            label4.TabIndex = 62;
            label4.Text = "تاريخ التعديل :";
            label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Cursor = System.Windows.Forms.Cursors.Default;
            label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            label3.Location = new System.Drawing.Point(407, 593);
            label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            label3.Size = new System.Drawing.Size(105, 25);
            label3.TabIndex = 61;
            label3.Text = "المستـــخــدم : ";
            label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Cursor = System.Windows.Forms.Cursors.Default;
            label2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            label2.Location = new System.Drawing.Point(407, 637);
            label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            label2.Size = new System.Drawing.Size(105, 25);
            label2.TabIndex = 60;
            label2.Text = "المستـــخــدم : ";
            label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Cursor = System.Windows.Forms.Cursors.Default;
            label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            label1.Location = new System.Drawing.Point(34, 593);
            label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            label1.Size = new System.Drawing.Size(108, 25);
            label1.TabIndex = 59;
            label1.Text = "تاريخ الانشاء :";
            label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtUpdatedAt
            // 
            this.txtUpdatedAt.Location = new System.Drawing.Point(152, 634);
            this.txtUpdatedAt.Name = "txtUpdatedAt";
            this.txtUpdatedAt.Size = new System.Drawing.Size(218, 30);
            this.txtUpdatedAt.TabIndex = 58;
            this.txtUpdatedAt.Tag = "Updated_At";
            // 
            // txtUpdatedBy
            // 
            this.txtUpdatedBy.Location = new System.Drawing.Point(522, 634);
            this.txtUpdatedBy.Name = "txtUpdatedBy";
            this.txtUpdatedBy.Size = new System.Drawing.Size(222, 30);
            this.txtUpdatedBy.TabIndex = 57;
            this.txtUpdatedBy.Tag = "Updated_By";
            // 
            // txtCreatedBy
            // 
            this.txtCreatedBy.Location = new System.Drawing.Point(522, 590);
            this.txtCreatedBy.Name = "txtCreatedBy";
            this.txtCreatedBy.Size = new System.Drawing.Size(222, 30);
            this.txtCreatedBy.TabIndex = 56;
            this.txtCreatedBy.Tag = "Created_By";
            // 
            // txtCreatedAt
            // 
            this.txtCreatedAt.Location = new System.Drawing.Point(152, 590);
            this.txtCreatedAt.Name = "txtCreatedAt";
            this.txtCreatedAt.Size = new System.Drawing.Size(218, 30);
            this.txtCreatedAt.TabIndex = 55;
            this.txtCreatedAt.Tag = "Created_At";
            // 
            // AuctionReceiptForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1180, 696);
            this.Controls.Add(label4);
            this.Controls.Add(label3);
            this.Controls.Add(label2);
            this.Controls.Add(label1);
            this.Controls.Add(this.txtUpdatedAt);
            this.Controls.Add(this.txtUpdatedBy);
            this.Controls.Add(this.txtCreatedBy);
            this.Controls.Add(this.txtCreatedAt);
            this.Controls.Add(this.txtNetPayable);
            this.Controls.Add(this.lblNetPayable);
            this.Controls.Add(this.txtTotalHandling);
            this.Controls.Add(this.lblTotalHandling);
            this.Controls.Add(this.txtTotalZakat);
            this.Controls.Add(this.lblTotalZakat);
            this.Controls.Add(this.txtTotalCommission);
            this.Controls.Add(this.lblTotalCommission);
            this.Controls.Add(this.txtTotalGross);
            this.Controls.Add(this.lblTotalGross);
            this.Controls.Add(this.dataGridViewCellStyle3);
            this.Controls.Add(this.lblPolicyHint);
            this.Controls.Add(this.chkShowAllCustomers);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.lblNotes);
            this.Controls.Add(this.txtDriver);
            this.Controls.Add(this.lblDriver);
            this.Controls.Add(this.txtVehicle);
            this.Controls.Add(this.lblVehicle);
            this.Controls.Add(this.txtFarmerName);
            this.Controls.Add(this.txtFarmerId);
            this.Controls.Add(this.lblFarmer);
            this.Controls.Add(this.lblStatusBadge);
            this.Controls.Add(this.cmbSettlementMode);
            this.Controls.Add(this.lblSettlementMode);
            this.Controls.Add(this.dtpReceiptDate);
            this.Controls.Add(this.lblReceiptDate);
            this.Controls.Add(this.txtReceiptCode);
            this.Controls.Add(this.lblReceiptCode);
            this.Controls.Add(this.alRowadToolBar);
            this.MinimumSize = new System.Drawing.Size(1120, 580);
            this.Name = "AuctionReceiptForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "فاتورة الحراج الفوري - إدارة الوكيل الوسيط";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCellStyle3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolTip toolTipInfo;
        private AlRowad_ERP.UI.Controls.AlRowadToolBar alRowadToolBar;
        private System.Windows.Forms.Label lblReceiptCode;
        private System.Windows.Forms.TextBox txtReceiptCode;
        private System.Windows.Forms.Label lblReceiptDate;
        private AlRowad_ERP.UI.Controls.AlRowadDateTextBox dtpReceiptDate;
        private System.Windows.Forms.Label lblSettlementMode;
        private System.Windows.Forms.ComboBox cmbSettlementMode;
        private System.Windows.Forms.Label lblStatusBadge;
        private System.Windows.Forms.Label lblFarmer;
        private System.Windows.Forms.TextBox txtFarmerId;
        private System.Windows.Forms.TextBox txtFarmerName;
        private System.Windows.Forms.Label lblVehicle;
        private System.Windows.Forms.TextBox txtVehicle;
        private System.Windows.Forms.Label lblDriver;
        private System.Windows.Forms.TextBox txtDriver;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.CheckBox chkShowAllCustomers;
        private System.Windows.Forms.Label lblPolicyHint;
        private AlRowad_ERP.UI.Controls.AlRowadDataGridView dataGridViewCellStyle3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Serial;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Item_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Item_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Unit_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Unit_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Buyer_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Buyer_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnitPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotalAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCommissionAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colZakatAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNetToFarmer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRowStatus;
        private System.Windows.Forms.Label lblTotalGross;
        private AlRowad_ERP.UI.Controls.AlRowadNumericTextBox txtTotalGross;
        private System.Windows.Forms.Label lblTotalCommission;
        private AlRowad_ERP.UI.Controls.AlRowadNumericTextBox txtTotalCommission;
        private System.Windows.Forms.Label lblTotalZakat;
        private AlRowad_ERP.UI.Controls.AlRowadNumericTextBox txtTotalZakat;
        private System.Windows.Forms.Label lblTotalHandling;
        private AlRowad_ERP.UI.Controls.AlRowadNumericTextBox txtTotalHandling;
        private System.Windows.Forms.Label lblNetPayable;
        private AlRowad_ERP.UI.Controls.AlRowadNumericTextBox txtNetPayable;
        private System.Windows.Forms.TextBox txtUpdatedAt;
        private System.Windows.Forms.TextBox txtUpdatedBy;
        private System.Windows.Forms.TextBox txtCreatedBy;
        private System.Windows.Forms.TextBox txtCreatedAt;
    }
}
