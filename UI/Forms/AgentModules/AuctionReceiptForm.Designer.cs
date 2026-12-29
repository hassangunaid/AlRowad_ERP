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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle numStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.toolTipInfo = new System.Windows.Forms.ToolTip(this.components);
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
            this.chkShowAllCustomers = new System.Windows.Forms.CheckBox();
            this.lblPolicyHint = new System.Windows.Forms.Label();
            this.dgvLines = new AlRowad_ERP.UI.Controls.AlRowadDataGridView();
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
            this.colHandlingFee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNetToFarmer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRowStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotalGross = new System.Windows.Forms.Label();
            this.txtTotalGross = new AlRowad_ERP.UI.Controls.AlRowadNumericTextBox();
            this.lblTotalCommission = new System.Windows.Forms.Label();
            this.txtTotalCommission = new AlRowad_ERP.UI.Controls.AlRowadNumericTextBox();
            this.lblTotalHandling = new System.Windows.Forms.Label();
            this.txtTotalHandling = new AlRowad_ERP.UI.Controls.AlRowadNumericTextBox();
            this.lblNetPayable = new System.Windows.Forms.Label();
            this.txtNetPayable = new AlRowad_ERP.UI.Controls.AlRowadNumericTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLines)).BeginInit();
            this.SuspendLayout();
            // 
            // alRowadToolBar
            // 
            this.alRowadToolBar.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.alRowadToolBar.BackColor = System.Drawing.Color.Transparent;
            this.alRowadToolBar.Location = new System.Drawing.Point(138, 10);
            this.alRowadToolBar.Name = "alRowadToolBar";
            this.alRowadToolBar.Size = new System.Drawing.Size(984, 53);
            this.alRowadToolBar.TabIndex = 0;
            // 
            // lblReceiptCode
            // 
            this.lblReceiptCode.Location = new System.Drawing.Point(16, 78);
            this.lblReceiptCode.Name = "lblReceiptCode";
            this.lblReceiptCode.Size = new System.Drawing.Size(105, 34);
            this.lblReceiptCode.TabIndex = 1;
            this.lblReceiptCode.Text = "رقم الحراج:";
            this.lblReceiptCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtReceiptCode
            // 
            this.txtReceiptCode.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.txtReceiptCode.Location = new System.Drawing.Point(126, 78);
            this.txtReceiptCode.Name = "txtReceiptCode";
            this.txtReceiptCode.ReadOnly = true;
            this.txtReceiptCode.Size = new System.Drawing.Size(175, 34);
            this.txtReceiptCode.TabIndex = 2;
            this.txtReceiptCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblReceiptDate
            // 
            this.lblReceiptDate.Location = new System.Drawing.Point(321, 78);
            this.lblReceiptDate.Name = "lblReceiptDate";
            this.lblReceiptDate.Size = new System.Drawing.Size(75, 34);
            this.lblReceiptDate.TabIndex = 3;
            this.lblReceiptDate.Text = "التاريخ:";
            this.lblReceiptDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpReceiptDate
            // 
            this.dtpReceiptDate.DateValue = new System.DateTime(2026, 12, 28, 0, 0, 0, 0);
            this.dtpReceiptDate.Location = new System.Drawing.Point(401, 78);
            this.dtpReceiptDate.MaxLength = 10;
            this.dtpReceiptDate.Name = "dtpReceiptDate";
            this.dtpReceiptDate.Size = new System.Drawing.Size(165, 34);
            this.dtpReceiptDate.TabIndex = 4;
            this.dtpReceiptDate.Text = "28/12/2026";
            this.dtpReceiptDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblSettlementMode
            // 
            this.lblSettlementMode.Location = new System.Drawing.Point(586, 78);
            this.lblSettlementMode.Name = "lblSettlementMode";
            this.lblSettlementMode.Size = new System.Drawing.Size(100, 34);
            this.lblSettlementMode.TabIndex = 5;
            this.lblSettlementMode.Text = "نمط التقييد:";
            this.lblSettlementMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbSettlementMode
            // 
            this.cmbSettlementMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSettlementMode.Location = new System.Drawing.Point(691, 78);
            this.cmbSettlementMode.Name = "cmbSettlementMode";
            this.cmbSettlementMode.Size = new System.Drawing.Size(255, 34);
            this.cmbSettlementMode.TabIndex = 6;
            // 
            // lblStatusBadge
            // 
            this.lblStatusBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusBadge.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.lblStatusBadge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblStatusBadge.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.lblStatusBadge.Location = new System.Drawing.Point(966, 76);
            this.lblStatusBadge.Name = "lblStatusBadge";
            this.lblStatusBadge.Size = new System.Drawing.Size(278, 38);
            this.lblStatusBadge.TabIndex = 7;
            this.lblStatusBadge.Text = "الحالة: عرض";
            this.lblStatusBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFarmer
            // 
            this.lblFarmer.Location = new System.Drawing.Point(16, 126);
            this.lblFarmer.Name = "lblFarmer";
            this.lblFarmer.Size = new System.Drawing.Size(105, 34);
            this.lblFarmer.TabIndex = 8;
            this.lblFarmer.Text = "المزارع:";
            this.lblFarmer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtFarmerId
            // 
            this.txtFarmerId.Location = new System.Drawing.Point(126, 126);
            this.txtFarmerId.Name = "txtFarmerId";
            this.txtFarmerId.Size = new System.Drawing.Size(95, 34);
            this.txtFarmerId.TabIndex = 9;
            this.txtFarmerId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtFarmerName
            // 
            this.txtFarmerName.Location = new System.Drawing.Point(226, 126);
            this.txtFarmerName.Name = "txtFarmerName";
            this.txtFarmerName.Size = new System.Drawing.Size(205, 34);
            this.txtFarmerName.TabIndex = 9;
            // 
            // lblVehicle
            // 
            this.lblVehicle.Location = new System.Drawing.Point(451, 126);
            this.lblVehicle.Name = "lblVehicle";
            this.lblVehicle.Size = new System.Drawing.Size(105, 34);
            this.lblVehicle.TabIndex = 10;
            this.lblVehicle.Text = "رقم المركبة:";
            this.lblVehicle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtVehicle
            // 
            this.txtVehicle.Location = new System.Drawing.Point(561, 126);
            this.txtVehicle.Name = "txtVehicle";
            this.txtVehicle.Size = new System.Drawing.Size(185, 34);
            this.txtVehicle.TabIndex = 11;
            // 
            // lblDriver
            // 
            this.lblDriver.Location = new System.Drawing.Point(766, 126);
            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Size = new System.Drawing.Size(100, 34);
            this.lblDriver.TabIndex = 12;
            this.lblDriver.Text = "اسم السائق:";
            this.lblDriver.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDriver
            // 
            this.txtDriver.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDriver.Location = new System.Drawing.Point(871, 126);
            this.txtDriver.Name = "txtDriver";
            this.txtDriver.Size = new System.Drawing.Size(373, 34);
            this.txtDriver.TabIndex = 13;
            // 
            // lblNotes
            // 
            this.lblNotes.Location = new System.Drawing.Point(16, 174);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(105, 34);
            this.lblNotes.TabIndex = 14;
            this.lblNotes.Text = "ملاحظات:";
            this.lblNotes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtNotes
            // 
            this.txtNotes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNotes.Location = new System.Drawing.Point(126, 174);
            this.txtNotes.MaxLength = 300;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(905, 34);
            this.txtNotes.TabIndex = 15;
            // 
            // chkShowAllCustomers
            // 
            this.chkShowAllCustomers.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkShowAllCustomers.Location = new System.Drawing.Point(1051, 174);
            this.chkShowAllCustomers.Name = "chkShowAllCustomers";
            this.chkShowAllCustomers.Size = new System.Drawing.Size(193, 34);
            this.chkShowAllCustomers.TabIndex = 16;
            this.chkShowAllCustomers.Text = "عرض كل العملاء";
            this.toolTipInfo.SetToolTip(this.chkShowAllCustomers, "عند عدم التحديد تظهر فقط حسابات مشتري الحراج (Is_Auction_Buyer = 1).");
            this.chkShowAllCustomers.UseVisualStyleBackColor = true;
            // 
            // lblPolicyHint
            // 
            this.lblPolicyHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPolicyHint.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblPolicyHint.Location = new System.Drawing.Point(16, 216);
            this.lblPolicyHint.Name = "lblPolicyHint";
            this.lblPolicyHint.Size = new System.Drawing.Size(1228, 26);
            this.lblPolicyHint.TabIndex = 17;
            this.lblPolicyHint.Text = "الإضافة مباشرة بآخر سطر بالجدول • الحذف والتكرار عبر الزر الأيمن للفأرة.";
            this.lblPolicyHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvLines
            // 
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(255, 255, 204);
            this.dgvLines.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvLines.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLines.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLines.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvLines.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvLines.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            this.dgvLines.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            headerStyle.BackColor = System.Drawing.Color.DarkBlue;
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLines.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvLines.ColumnHeadersHeight = 42;
            this.dgvLines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLines.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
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
            this.colHandlingFee,
            this.colNetToFarmer,
            this.colRowStatus});
            this.dgvLines.EnableHeadersVisualStyles = false;
            this.dgvLines.Location = new System.Drawing.Point(16, 248);
            this.dgvLines.MultiSelect = false;
            this.dgvLines.Name = "dgvLines";
            this.dgvLines.RowHeadersVisible = false;
            this.dgvLines.RowTemplate.Height = 32;
            this.dgvLines.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvLines.Size = new System.Drawing.Size(1228, 368);
            this.dgvLines.TabIndex = 18;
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
            // numStyle
            // 
            numStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            numStyle.Format = "N2";
            // 
            // colQuantity
            // 
            this.colQuantity.DefaultCellStyle = numStyle;
            this.colQuantity.FillWeight = 72F;
            this.colQuantity.HeaderText = "الكمية";
            this.colQuantity.MinimumWidth = 65;
            this.colQuantity.Name = "colQuantity";
            // 
            // colUnitPrice
            // 
            this.colUnitPrice.DefaultCellStyle = numStyle;
            this.colUnitPrice.FillWeight = 82F;
            this.colUnitPrice.HeaderText = "سعر الوحدة";
            this.colUnitPrice.MinimumWidth = 75;
            this.colUnitPrice.Name = "colUnitPrice";
            // 
            // colTotalAmount
            // 
            this.colTotalAmount.DefaultCellStyle = numStyle;
            this.colTotalAmount.FillWeight = 90F;
            this.colTotalAmount.HeaderText = "الإجمالي";
            this.colTotalAmount.MinimumWidth = 80;
            this.colTotalAmount.Name = "colTotalAmount";
            this.colTotalAmount.ReadOnly = true;
            // 
            // colCommissionAmount
            // 
            this.colCommissionAmount.DefaultCellStyle = numStyle;
            this.colCommissionAmount.FillWeight = 98F;
            this.colCommissionAmount.HeaderText = "وكالة الرعوي";
            this.colCommissionAmount.MinimumWidth = 90;
            this.colCommissionAmount.Name = "colCommissionAmount";
            // 
            // colHandlingFee
            // 
            this.colHandlingFee.DefaultCellStyle = numStyle;
            this.colHandlingFee.FillWeight = 102F;
            this.colHandlingFee.HeaderText = "الخصم الإضافي";
            this.colHandlingFee.MinimumWidth = 95;
            this.colHandlingFee.Name = "colHandlingFee";
            // 
            // colNetToFarmer
            // 
            this.colNetToFarmer.DefaultCellStyle = numStyle;
            this.colNetToFarmer.FillWeight = 100F;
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
            this.lblTotalGross.Location = new System.Drawing.Point(16, 632);
            this.lblTotalGross.Name = "lblTotalGross";
            this.lblTotalGross.Size = new System.Drawing.Size(108, 34);
            this.lblTotalGross.TabIndex = 19;
            this.lblTotalGross.Text = "إجمالي البيع:";
            this.lblTotalGross.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTotalGross
            // 
            this.txtTotalGross.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtTotalGross.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.txtTotalGross.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.txtTotalGross.Location = new System.Drawing.Point(128, 630);
            this.txtTotalGross.Name = "txtTotalGross";
            this.txtTotalGross.ReadOnly = true;
            this.txtTotalGross.Size = new System.Drawing.Size(175, 38);
            this.txtTotalGross.TabIndex = 20;
            this.txtTotalGross.Text = "0.00";
            this.txtTotalGross.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblTotalCommission
            // 
            this.lblTotalCommission.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotalCommission.Location = new System.Drawing.Point(323, 632);
            this.lblTotalCommission.Name = "lblTotalCommission";
            this.lblTotalCommission.Size = new System.Drawing.Size(110, 34);
            this.lblTotalCommission.TabIndex = 21;
            this.lblTotalCommission.Text = "وكالة الرعوي:";
            this.lblTotalCommission.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTotalCommission
            // 
            this.txtTotalCommission.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtTotalCommission.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.txtTotalCommission.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.txtTotalCommission.Location = new System.Drawing.Point(437, 630);
            this.txtTotalCommission.Name = "txtTotalCommission";
            this.txtTotalCommission.ReadOnly = true;
            this.txtTotalCommission.Size = new System.Drawing.Size(175, 38);
            this.txtTotalCommission.TabIndex = 22;
            this.txtTotalCommission.Text = "0.00";
            this.txtTotalCommission.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblTotalHandling
            // 
            this.lblTotalHandling.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotalHandling.Location = new System.Drawing.Point(632, 632);
            this.lblTotalHandling.Name = "lblTotalHandling";
            this.lblTotalHandling.Size = new System.Drawing.Size(120, 34);
            this.lblTotalHandling.TabIndex = 23;
            this.lblTotalHandling.Text = "الخصم الإضافي:";
            this.lblTotalHandling.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTotalHandling
            // 
            this.txtTotalHandling.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtTotalHandling.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.txtTotalHandling.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.txtTotalHandling.Location = new System.Drawing.Point(756, 630);
            this.txtTotalHandling.Name = "txtTotalHandling";
            this.txtTotalHandling.ReadOnly = true;
            this.txtTotalHandling.Size = new System.Drawing.Size(175, 38);
            this.txtTotalHandling.TabIndex = 24;
            this.txtTotalHandling.Text = "0.00";
            this.txtTotalHandling.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblNetPayable
            // 
            this.lblNetPayable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblNetPayable.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.lblNetPayable.Location = new System.Drawing.Point(951, 632);
            this.lblNetPayable.Name = "lblNetPayable";
            this.lblNetPayable.Size = new System.Drawing.Size(108, 34);
            this.lblNetPayable.TabIndex = 25;
            this.lblNetPayable.Text = "صافي المزارع:";
            this.lblNetPayable.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtNetPayable
            // 
            this.txtNetPayable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtNetPayable.BackColor = System.Drawing.Color.FromArgb(236, 253, 245);
            this.txtNetPayable.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtNetPayable.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.txtNetPayable.Location = new System.Drawing.Point(1063, 630);
            this.txtNetPayable.Name = "txtNetPayable";
            this.txtNetPayable.ReadOnly = true;
            this.txtNetPayable.Size = new System.Drawing.Size(181, 38);
            this.txtNetPayable.TabIndex = 26;
            this.txtNetPayable.Text = "0.00";
            this.txtNetPayable.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // AuctionReceiptForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1260, 700);
            this.Controls.Add(this.txtNetPayable);
            this.Controls.Add(this.lblNetPayable);
            this.Controls.Add(this.txtTotalHandling);
            this.Controls.Add(this.lblTotalHandling);
            this.Controls.Add(this.txtTotalCommission);
            this.Controls.Add(this.lblTotalCommission);
            this.Controls.Add(this.txtTotalGross);
            this.Controls.Add(this.lblTotalGross);
            this.Controls.Add(this.dgvLines);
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
            this.MinimumSize = new System.Drawing.Size(1080, 620);
            this.Name = "AuctionReceiptForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "فاتورة الحراج الفوري - إدارة الوكيل الوسيط";
            ((System.ComponentModel.ISupportInitialize)(this.dgvLines)).EndInit();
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
        private AlRowad_ERP.UI.Controls.AlRowadDataGridView dgvLines;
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
        private System.Windows.Forms.DataGridViewTextBoxColumn colHandlingFee;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNetToFarmer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRowStatus;
        private System.Windows.Forms.Label lblTotalGross;
        private AlRowad_ERP.UI.Controls.AlRowadNumericTextBox txtTotalGross;
        private System.Windows.Forms.Label lblTotalCommission;
        private AlRowad_ERP.UI.Controls.AlRowadNumericTextBox txtTotalCommission;
        private System.Windows.Forms.Label lblTotalHandling;
        private AlRowad_ERP.UI.Controls.AlRowadNumericTextBox txtTotalHandling;
        private System.Windows.Forms.Label lblNetPayable;
        private AlRowad_ERP.UI.Controls.AlRowadNumericTextBox txtNetPayable;
    }
}
