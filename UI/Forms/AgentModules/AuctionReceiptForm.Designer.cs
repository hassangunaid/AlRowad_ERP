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
            this.pnlTotalsBar = new System.Windows.Forms.Panel();
            this.pnlAuditBar = new System.Windows.Forms.Panel();
            label4 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCellStyle3)).BeginInit();
            this.pnlTotalsBar.SuspendLayout();
            this.pnlAuditBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // chkShowAllCustomers
            // 
            this.chkShowAllCustomers.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkShowAllCustomers.Location = new System.Drawing.Point(971, 122);
            this.chkShowAllCustomers.Name = "chkShowAllCustomers";
            this.chkShowAllCustomers.Size = new System.Drawing.Size(193, 24);
            this.chkShowAllCustomers.TabIndex = 16;
            this.chkShowAllCustomers.Text = "عرض كل العملاء";
            this.toolTipInfo.SetToolTip(this.chkShowAllCustomers, "عند عدم التحديد تظهر فقط حسابات مشتري الحراج (Is_Auction_Buyer = 1).");
            this.chkShowAllCustomers.UseVisualStyleBackColor = true;
            // 
            // alRowadToolBar
            // 
            this.alRowadToolBar.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.alRowadToolBar.BackColor = System.Drawing.Color.Transparent;
            this.alRowadToolBar.Cursor = System.Windows.Forms.Cursors.Default;
            this.alRowadToolBar.Location = new System.Drawing.Point(98, 6);
            this.alRowadToolBar.Name = "alRowadToolBar";
            this.alRowadToolBar.Size = new System.Drawing.Size(984, 48);
            this.alRowadToolBar.TabIndex = 0;
            // 
            // lblReceiptCode
            // 
            this.lblReceiptCode.Location = new System.Drawing.Point(16, 62);
            this.lblReceiptCode.Name = "lblReceiptCode";
            this.lblReceiptCode.Size = new System.Drawing.Size(96, 22);
            this.lblReceiptCode.TabIndex = 1;
            this.lblReceiptCode.Text = "رقم الحراج:";
            this.lblReceiptCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtReceiptCode
            // 
            this.txtReceiptCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.txtReceiptCode.Location = new System.Drawing.Point(116, 60);
            this.txtReceiptCode.Name = "txtReceiptCode";
            this.txtReceiptCode.ReadOnly = true;
            this.txtReceiptCode.Size = new System.Drawing.Size(165, 24);
            this.txtReceiptCode.TabIndex = 2;
            this.txtReceiptCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblReceiptDate
            // 
            this.lblReceiptDate.Location = new System.Drawing.Point(296, 62);
            this.lblReceiptDate.Name = "lblReceiptDate";
            this.lblReceiptDate.Size = new System.Drawing.Size(70, 22);
            this.lblReceiptDate.TabIndex = 3;
            this.lblReceiptDate.Text = "التاريخ:";
            this.lblReceiptDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpReceiptDate
            // 
            this.dtpReceiptDate.DateValue = new System.DateTime(2026, 12, 28, 0, 0, 0, 0);
            this.dtpReceiptDate.Location = new System.Drawing.Point(370, 60);
            this.dtpReceiptDate.MaxLength = 10;
            this.dtpReceiptDate.Name = "dtpReceiptDate";
            this.dtpReceiptDate.Size = new System.Drawing.Size(150, 24);
            this.dtpReceiptDate.TabIndex = 4;
            this.dtpReceiptDate.Text = "28/12/2026";
            this.dtpReceiptDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblSettlementMode
            // 
            this.lblSettlementMode.Location = new System.Drawing.Point(536, 62);
            this.lblSettlementMode.Name = "lblSettlementMode";
            this.lblSettlementMode.Size = new System.Drawing.Size(96, 22);
            this.lblSettlementMode.TabIndex = 5;
            this.lblSettlementMode.Text = "نمط التقييد:";
            this.lblSettlementMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbSettlementMode
            // 
            this.cmbSettlementMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSettlementMode.Location = new System.Drawing.Point(636, 60);
            this.cmbSettlementMode.Name = "cmbSettlementMode";
            this.cmbSettlementMode.Size = new System.Drawing.Size(220, 24);
            this.cmbSettlementMode.TabIndex = 6;
            // 
            // lblStatusBadge
            // 
            this.lblStatusBadge.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.lblStatusBadge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblStatusBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.lblStatusBadge.Location = new System.Drawing.Point(870, 59);
            this.lblStatusBadge.Name = "lblStatusBadge";
            this.lblStatusBadge.Size = new System.Drawing.Size(294, 25);
            this.lblStatusBadge.TabIndex = 7;
            this.lblStatusBadge.Text = "الحالة: عرض";
            this.lblStatusBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFarmer
            // 
            this.lblFarmer.Location = new System.Drawing.Point(16, 92);
            this.lblFarmer.Name = "lblFarmer";
            this.lblFarmer.Size = new System.Drawing.Size(96, 22);
            this.lblFarmer.TabIndex = 8;
            this.lblFarmer.Text = "المزارع:";
            this.lblFarmer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtFarmerId
            // 
            this.txtFarmerId.Location = new System.Drawing.Point(116, 90);
            this.txtFarmerId.Name = "txtFarmerId";
            this.txtFarmerId.Size = new System.Drawing.Size(90, 24);
            this.txtFarmerId.TabIndex = 9;
            this.txtFarmerId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtFarmerName
            // 
            this.txtFarmerName.Location = new System.Drawing.Point(212, 90);
            this.txtFarmerName.Name = "txtFarmerName";
            this.txtFarmerName.Size = new System.Drawing.Size(210, 24);
            this.txtFarmerName.TabIndex = 9;
            // 
            // lblVehicle
            // 
            this.lblVehicle.Location = new System.Drawing.Point(436, 92);
            this.lblVehicle.Name = "lblVehicle";
            this.lblVehicle.Size = new System.Drawing.Size(96, 22);
            this.lblVehicle.TabIndex = 10;
            this.lblVehicle.Text = "رقم المركبة:";
            this.lblVehicle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtVehicle
            // 
            this.txtVehicle.Location = new System.Drawing.Point(536, 90);
            this.txtVehicle.Name = "txtVehicle";
            this.txtVehicle.Size = new System.Drawing.Size(165, 24);
            this.txtVehicle.TabIndex = 11;
            // 
            // lblDriver
            // 
            this.lblDriver.Location = new System.Drawing.Point(716, 92);
            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Size = new System.Drawing.Size(96, 22);
            this.lblDriver.TabIndex = 12;
            this.lblDriver.Text = "اسم السائق:";
            this.lblDriver.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDriver
            // 
            this.txtDriver.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDriver.Location = new System.Drawing.Point(816, 90);
            this.txtDriver.Name = "txtDriver";
            this.txtDriver.Size = new System.Drawing.Size(348, 24);
            this.txtDriver.TabIndex = 13;
            // 
            // lblNotes
            // 
            this.lblNotes.Location = new System.Drawing.Point(16, 122);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(96, 22);
            this.lblNotes.TabIndex = 14;
            this.lblNotes.Text = "ملاحظات:";
            this.lblNotes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtNotes
            // 
            this.txtNotes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNotes.Location = new System.Drawing.Point(116, 120);
            this.txtNotes.MaxLength = 300;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(840, 24);
            this.txtNotes.TabIndex = 15;
            // 
            // lblPolicyHint
            // 
            this.lblPolicyHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPolicyHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblPolicyHint.Location = new System.Drawing.Point(16, 148);
            this.lblPolicyHint.Name = "lblPolicyHint";
            this.lblPolicyHint.Size = new System.Drawing.Size(1148, 22);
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
            this.dataGridViewCellStyle3.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewCellStyle3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dataGridViewCellStyle3.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            this.dataGridViewCellStyle3.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.DarkBlue;
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewCellStyle3.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewCellStyle3.ColumnHeadersHeight = 32;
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
            this.dataGridViewCellStyle3.Location = new System.Drawing.Point(16, 174);
            this.dataGridViewCellStyle3.MultiSelect = false;
            this.dataGridViewCellStyle3.Name = "dataGridViewCellStyle3";
            this.dataGridViewCellStyle3.RowHeadersVisible = false;
            this.dataGridViewCellStyle3.RowHeadersWidth = 42;
            this.dataGridViewCellStyle3.RowTemplate.Height = 25;
            this.dataGridViewCellStyle3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridViewCellStyle3.Size = new System.Drawing.Size(1148, 404);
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
            this.lblTotalGross.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalGross.Location = new System.Drawing.Point(1082, 8);
            this.lblTotalGross.Name = "lblTotalGross";
            this.lblTotalGross.Size = new System.Drawing.Size(84, 22);
            this.lblTotalGross.TabIndex = 19;
            this.lblTotalGross.Text = "إجمالي البيع:";
            this.lblTotalGross.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTotalGross
            // 
            this.txtTotalGross.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTotalGross.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.txtTotalGross.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.txtTotalGross.Location = new System.Drawing.Point(960, 7);
            this.txtTotalGross.Name = "txtTotalGross";
            this.txtTotalGross.ReadOnly = true;
            this.txtTotalGross.Size = new System.Drawing.Size(118, 24);
            this.txtTotalGross.TabIndex = 20;
            this.txtTotalGross.Text = "0.00";
            this.txtTotalGross.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblTotalCommission
            // 
            this.lblTotalCommission.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalCommission.Location = new System.Drawing.Point(864, 8);
            this.lblTotalCommission.Name = "lblTotalCommission";
            this.lblTotalCommission.Size = new System.Drawing.Size(88, 22);
            this.lblTotalCommission.TabIndex = 21;
            this.lblTotalCommission.Text = "وكالة الرعوي:";
            this.lblTotalCommission.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTotalCommission
            // 
            this.txtTotalCommission.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTotalCommission.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.txtTotalCommission.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.txtTotalCommission.Location = new System.Drawing.Point(750, 7);
            this.txtTotalCommission.Name = "txtTotalCommission";
            this.txtTotalCommission.ReadOnly = true;
            this.txtTotalCommission.Size = new System.Drawing.Size(110, 24);
            this.txtTotalCommission.TabIndex = 22;
            this.txtTotalCommission.Text = "0.00";
            this.txtTotalCommission.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblTotalZakat
            // 
            this.lblTotalZakat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalZakat.Location = new System.Drawing.Point(686, 8);
            this.lblTotalZakat.Name = "lblTotalZakat";
            this.lblTotalZakat.Size = new System.Drawing.Size(56, 22);
            this.lblTotalZakat.TabIndex = 23;
            this.lblTotalZakat.Text = "الزكاة:";
            this.lblTotalZakat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTotalZakat
            // 
            this.txtTotalZakat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTotalZakat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.txtTotalZakat.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.txtTotalZakat.Location = new System.Drawing.Point(577, 7);
            this.txtTotalZakat.Name = "txtTotalZakat";
            this.txtTotalZakat.ReadOnly = true;
            this.txtTotalZakat.Size = new System.Drawing.Size(105, 24);
            this.txtTotalZakat.TabIndex = 24;
            this.txtTotalZakat.Text = "0.00";
            this.txtTotalZakat.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblTotalHandling
            // 
            this.lblTotalHandling.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalHandling.Location = new System.Drawing.Point(468, 8);
            this.lblTotalHandling.Name = "lblTotalHandling";
            this.lblTotalHandling.Size = new System.Drawing.Size(100, 22);
            this.lblTotalHandling.TabIndex = 25;
            this.lblTotalHandling.Text = "الخصم الإضافي:";
            this.lblTotalHandling.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTotalHandling
            // 
            this.txtTotalHandling.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTotalHandling.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.txtTotalHandling.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.txtTotalHandling.Location = new System.Drawing.Point(356, 7);
            this.txtTotalHandling.Name = "txtTotalHandling";
            this.txtTotalHandling.ReadOnly = true;
            this.txtTotalHandling.Size = new System.Drawing.Size(108, 24);
            this.txtTotalHandling.TabIndex = 26;
            this.txtTotalHandling.Text = "0.00";
            this.txtTotalHandling.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblNetPayable
            // 
            this.lblNetPayable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNetPayable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblNetPayable.Location = new System.Drawing.Point(252, 8);
            this.lblNetPayable.Name = "lblNetPayable";
            this.lblNetPayable.Size = new System.Drawing.Size(94, 22);
            this.lblNetPayable.TabIndex = 27;
            this.lblNetPayable.Text = "صافي المزارع:";
            this.lblNetPayable.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtNetPayable
            // 
            this.txtNetPayable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNetPayable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.txtNetPayable.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtNetPayable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.txtNetPayable.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.txtNetPayable.Location = new System.Drawing.Point(116, 7);
            this.txtNetPayable.Name = "txtNetPayable";
            this.txtNetPayable.ReadOnly = true;
            this.txtNetPayable.Size = new System.Drawing.Size(132, 24);
            this.txtNetPayable.TabIndex = 28;
            this.txtNetPayable.Text = "0.00";
            this.txtNetPayable.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label4
            // 
            label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            label4.Location = new System.Drawing.Point(680, 31);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(96, 22);
            label4.TabIndex = 62;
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
            label3.TabIndex = 61;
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
            label2.TabIndex = 60;
            label2.Text = "معدل السجل:";
            label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            label1.Location = new System.Drawing.Point(1070, 31);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(94, 22);
            label1.TabIndex = 59;
            label1.Text = "تاريخ الإدخال:";
            label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtUpdatedAt
            // 
            this.txtUpdatedAt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtUpdatedAt.Location = new System.Drawing.Point(412, 31);
            this.txtUpdatedAt.Name = "txtUpdatedAt";
            this.txtUpdatedAt.ReadOnly = true;
            this.txtUpdatedAt.Size = new System.Drawing.Size(262, 22);
            this.txtUpdatedAt.TabIndex = 58;
            this.txtUpdatedAt.Tag = "Updated_At";
            this.txtUpdatedAt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtUpdatedBy
            // 
            this.txtUpdatedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtUpdatedBy.Location = new System.Drawing.Point(412, 5);
            this.txtUpdatedBy.Name = "txtUpdatedBy";
            this.txtUpdatedBy.ReadOnly = true;
            this.txtUpdatedBy.Size = new System.Drawing.Size(262, 22);
            this.txtUpdatedBy.TabIndex = 57;
            this.txtUpdatedBy.Tag = "Updated_By";
            this.txtUpdatedBy.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtCreatedBy
            // 
            this.txtCreatedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCreatedBy.Location = new System.Drawing.Point(802, 5);
            this.txtCreatedBy.Name = "txtCreatedBy";
            this.txtCreatedBy.ReadOnly = true;
            this.txtCreatedBy.Size = new System.Drawing.Size(262, 22);
            this.txtCreatedBy.TabIndex = 56;
            this.txtCreatedBy.Tag = "Created_By";
            this.txtCreatedBy.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtCreatedAt
            // 
            this.txtCreatedAt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCreatedAt.Location = new System.Drawing.Point(802, 31);
            this.txtCreatedAt.Name = "txtCreatedAt";
            this.txtCreatedAt.ReadOnly = true;
            this.txtCreatedAt.Size = new System.Drawing.Size(262, 22);
            this.txtCreatedAt.TabIndex = 55;
            this.txtCreatedAt.Tag = "Created_At";
            this.txtCreatedAt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // pnlTotalsBar
            // 
            this.pnlTotalsBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTotalsBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlTotalsBar.Controls.Add(this.txtNetPayable);
            this.pnlTotalsBar.Controls.Add(this.lblNetPayable);
            this.pnlTotalsBar.Controls.Add(this.txtTotalHandling);
            this.pnlTotalsBar.Controls.Add(this.lblTotalHandling);
            this.pnlTotalsBar.Controls.Add(this.txtTotalZakat);
            this.pnlTotalsBar.Controls.Add(this.lblTotalZakat);
            this.pnlTotalsBar.Controls.Add(this.txtTotalCommission);
            this.pnlTotalsBar.Controls.Add(this.lblTotalCommission);
            this.pnlTotalsBar.Controls.Add(this.txtTotalGross);
            this.pnlTotalsBar.Controls.Add(this.lblTotalGross);
            this.pnlTotalsBar.Location = new System.Drawing.Point(0, 584);
            this.pnlTotalsBar.Name = "pnlTotalsBar";
            this.pnlTotalsBar.Size = new System.Drawing.Size(1180, 38);
            this.pnlTotalsBar.TabIndex = 19;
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
            this.pnlAuditBar.Controls.Add(label1);
            this.pnlAuditBar.Controls.Add(this.txtUpdatedAt);
            this.pnlAuditBar.Controls.Add(this.txtUpdatedBy);
            this.pnlAuditBar.Controls.Add(this.txtCreatedBy);
            this.pnlAuditBar.Controls.Add(this.txtCreatedAt);
            this.pnlAuditBar.Location = new System.Drawing.Point(0, 622);
            this.pnlAuditBar.Name = "pnlAuditBar";
            this.pnlAuditBar.Size = new System.Drawing.Size(1180, 58);
            this.pnlAuditBar.TabIndex = 20;
            this.pnlAuditBar.Tag = "ONYX_AUDIT_FOOTER";
            // 
            // AuctionReceiptForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1180, 680);
            this.Controls.Add(this.pnlAuditBar);
            this.Controls.Add(this.pnlTotalsBar);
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
            this.MinimumSize = new System.Drawing.Size(1060, 560);
            this.Name = "AuctionReceiptForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "فاتورة الحراج الفوري - إدارة الوكيل الوسيط";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCellStyle3)).EndInit();
            this.pnlTotalsBar.ResumeLayout(false);
            this.pnlTotalsBar.PerformLayout();
            this.pnlAuditBar.ResumeLayout(false);
            this.pnlAuditBar.PerformLayout();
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
        private System.Windows.Forms.Panel pnlTotalsBar;
        private System.Windows.Forms.Panel pnlAuditBar;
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
