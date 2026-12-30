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
            this.lblCreatedBy = new System.Windows.Forms.Label();
            this.txtCreatedBy = new System.Windows.Forms.TextBox();
            this.lblCreatedAt = new System.Windows.Forms.Label();
            this.txtCreatedAt = new System.Windows.Forms.TextBox();
            this.lblUpdatedBy = new System.Windows.Forms.Label();
            this.txtUpdatedBy = new System.Windows.Forms.TextBox();
            this.lblUpdatedAt = new System.Windows.Forms.Label();
            this.txtUpdatedAt = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLines)).BeginInit();
            this.SuspendLayout();
            // 
            // alRowadToolBar
            // 
            this.alRowadToolBar.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.alRowadToolBar.BackColor = System.Drawing.Color.Transparent;
            this.alRowadToolBar.Location = new System.Drawing.Point(138, 6);
            this.alRowadToolBar.Name = "alRowadToolBar";
            this.alRowadToolBar.Size = new System.Drawing.Size(984, 48);
            this.alRowadToolBar.TabIndex = 0;
            // 
            // lblReceiptCode
            // 
            this.lblReceiptCode.Location = new System.Drawing.Point(16, 62);
            this.lblReceiptCode.Name = "lblReceiptCode";
            this.lblReceiptCode.Size = new System.Drawing.Size(105, 26);
            this.lblReceiptCode.TabIndex = 1;
            this.lblReceiptCode.Text = "رقم الحراج:";
            this.lblReceiptCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtReceiptCode
            // 
            this.txtReceiptCode.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.txtReceiptCode.Location = new System.Drawing.Point(126, 62);
            this.txtReceiptCode.Name = "txtReceiptCode";
            this.txtReceiptCode.ReadOnly = true;
            this.txtReceiptCode.Size = new System.Drawing.Size(175, 26);
            this.txtReceiptCode.TabIndex = 2;
            this.txtReceiptCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblReceiptDate
            // 
            this.lblReceiptDate.Location = new System.Drawing.Point(321, 62);
            this.lblReceiptDate.Name = "lblReceiptDate";
            this.lblReceiptDate.Size = new System.Drawing.Size(75, 26);
            this.lblReceiptDate.TabIndex = 3;
            this.lblReceiptDate.Text = "التاريخ:";
            this.lblReceiptDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpReceiptDate
            // 
            this.dtpReceiptDate.DateValue = new System.DateTime(2026, 12, 28, 0, 0, 0, 0);
            this.dtpReceiptDate.Location = new System.Drawing.Point(401, 62);
            this.dtpReceiptDate.MaxLength = 10;
            this.dtpReceiptDate.Name = "dtpReceiptDate";
            this.dtpReceiptDate.Size = new System.Drawing.Size(165, 26);
            this.dtpReceiptDate.TabIndex = 4;
            this.dtpReceiptDate.Text = "28/12/2026";
            this.dtpReceiptDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblSettlementMode
            // 
            this.lblSettlementMode.Location = new System.Drawing.Point(586, 62);
            this.lblSettlementMode.Name = "lblSettlementMode";
            this.lblSettlementMode.Size = new System.Drawing.Size(100, 26);
            this.lblSettlementMode.TabIndex = 5;
            this.lblSettlementMode.Text = "نمط التقييد:";
            this.lblSettlementMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbSettlementMode
            // 
            this.cmbSettlementMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSettlementMode.Location = new System.Drawing.Point(691, 62);
            this.cmbSettlementMode.Name = "cmbSettlementMode";
            this.cmbSettlementMode.Size = new System.Drawing.Size(255, 26);
            this.cmbSettlementMode.TabIndex = 6;
            // 
            // lblStatusBadge
            // 
            this.lblStatusBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusBadge.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.lblStatusBadge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblStatusBadge.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.lblStatusBadge.Location = new System.Drawing.Point(966, 61);
            this.lblStatusBadge.Name = "lblStatusBadge";
            this.lblStatusBadge.Size = new System.Drawing.Size(278, 28);
            this.lblStatusBadge.TabIndex = 7;
            this.lblStatusBadge.Text = "الحالة: عرض";
            this.lblStatusBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFarmer
            // 
            this.lblFarmer.Location = new System.Drawing.Point(16, 94);
            this.lblFarmer.Name = "lblFarmer";
            this.lblFarmer.Size = new System.Drawing.Size(105, 26);
            this.lblFarmer.TabIndex = 8;
            this.lblFarmer.Text = "المزارع:";
            this.lblFarmer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtFarmerId
            // 
            this.txtFarmerId.Location = new System.Drawing.Point(126, 94);
            this.txtFarmerId.Name = "txtFarmerId";
            this.txtFarmerId.Size = new System.Drawing.Size(95, 26);
            this.txtFarmerId.TabIndex = 9;
            this.txtFarmerId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtFarmerName
            // 
            this.txtFarmerName.Location = new System.Drawing.Point(226, 94);
            this.txtFarmerName.Name = "txtFarmerName";
            this.txtFarmerName.Size = new System.Drawing.Size(205, 26);
            this.txtFarmerName.TabIndex = 9;
            // 
            // lblVehicle
            // 
            this.lblVehicle.Location = new System.Drawing.Point(451, 94);
            this.lblVehicle.Name = "lblVehicle";
            this.lblVehicle.Size = new System.Drawing.Size(105, 26);
            this.lblVehicle.TabIndex = 10;
            this.lblVehicle.Text = "رقم المركبة:";
            this.lblVehicle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtVehicle
            // 
            this.txtVehicle.Location = new System.Drawing.Point(561, 94);
            this.txtVehicle.Name = "txtVehicle";
            this.txtVehicle.Size = new System.Drawing.Size(185, 26);
            this.txtVehicle.TabIndex = 11;
            // 
            // lblDriver
            // 
            this.lblDriver.Location = new System.Drawing.Point(766, 94);
            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Size = new System.Drawing.Size(100, 26);
            this.lblDriver.TabIndex = 12;
            this.lblDriver.Text = "اسم السائق:";
            this.lblDriver.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDriver
            // 
            this.txtDriver.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDriver.Location = new System.Drawing.Point(871, 94);
            this.txtDriver.Name = "txtDriver";
            this.txtDriver.Size = new System.Drawing.Size(373, 26);
            this.txtDriver.TabIndex = 13;
            // 
            // lblNotes
            // 
            this.lblNotes.Location = new System.Drawing.Point(16, 126);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(105, 26);
            this.lblNotes.TabIndex = 14;
            this.lblNotes.Text = "ملاحظات:";
            this.lblNotes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtNotes
            // 
            this.txtNotes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNotes.Location = new System.Drawing.Point(126, 126);
            this.txtNotes.MaxLength = 300;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(905, 26);
            this.txtNotes.TabIndex = 15;
            // 
            // chkShowAllCustomers
            // 
            this.chkShowAllCustomers.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkShowAllCustomers.Location = new System.Drawing.Point(1051, 126);
            this.chkShowAllCustomers.Name = "chkShowAllCustomers";
            this.chkShowAllCustomers.Size = new System.Drawing.Size(193, 26);
            this.chkShowAllCustomers.TabIndex = 16;
            this.chkShowAllCustomers.Text = "عرض كل العملاء";
            this.toolTipInfo.SetToolTip(this.chkShowAllCustomers, "عند عدم التحديد تظهر فقط حسابات مشتري الحراج (Is_Auction_Buyer = 1).");
            this.chkShowAllCustomers.UseVisualStyleBackColor = true;
            // 
            // lblPolicyHint
            // 
            this.lblPolicyHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPolicyHint.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblPolicyHint.Location = new System.Drawing.Point(16, 156);
            this.lblPolicyHint.Name = "lblPolicyHint";
            this.lblPolicyHint.Size = new System.Drawing.Size(1228, 22);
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
            this.dgvLines.ColumnHeadersHeight = 34;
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
            this.colZakatAmount,
            this.colNetToFarmer,
            this.colRowStatus});
            this.dgvLines.EnableHeadersVisualStyles = false;
            this.dgvLines.Location = new System.Drawing.Point(16, 182);
            this.dgvLines.MultiSelect = false;
            this.dgvLines.Name = "dgvLines";
            this.dgvLines.RowHeadersVisible = false;
            this.dgvLines.RowTemplate.Height = 26;
            this.dgvLines.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvLines.Size = new System.Drawing.Size(1228, 342);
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
            // colZakatAmount
            // 
            this.colZakatAmount.DefaultCellStyle = numStyle;
            this.colZakatAmount.FillWeight = 96F;
            this.colZakatAmount.HeaderText = "الزكاة";
            this.colZakatAmount.MinimumWidth = 85;
            this.colZakatAmount.Name = "colZakatAmount";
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
            this.lblTotalGross.Location = new System.Drawing.Point(16, 536);
            this.lblTotalGross.Name = "lblTotalGross";
            this.lblTotalGross.Size = new System.Drawing.Size(78, 26);
            this.lblTotalGross.TabIndex = 19;
            this.lblTotalGross.Text = "إجمالي البيع:";
            this.lblTotalGross.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTotalGross
            // 
            this.txtTotalGross.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtTotalGross.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.txtTotalGross.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.txtTotalGross.Location = new System.Drawing.Point(96, 534);
            this.txtTotalGross.Name = "txtTotalGross";
            this.txtTotalGross.ReadOnly = true;
            this.txtTotalGross.Size = new System.Drawing.Size(132, 28);
            this.txtTotalGross.TabIndex = 20;
            this.txtTotalGross.Text = "0.00";
            this.txtTotalGross.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblTotalCommission
            // 
            this.lblTotalCommission.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotalCommission.Location = new System.Drawing.Point(240, 536);
            this.lblTotalCommission.Name = "lblTotalCommission";
            this.lblTotalCommission.Size = new System.Drawing.Size(82, 26);
            this.lblTotalCommission.TabIndex = 21;
            this.lblTotalCommission.Text = "وكالة الرعوي:";
            this.lblTotalCommission.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTotalCommission
            // 
            this.txtTotalCommission.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtTotalCommission.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.txtTotalCommission.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.txtTotalCommission.Location = new System.Drawing.Point(324, 534);
            this.txtTotalCommission.Name = "txtTotalCommission";
            this.txtTotalCommission.ReadOnly = true;
            this.txtTotalCommission.Size = new System.Drawing.Size(128, 28);
            this.txtTotalCommission.TabIndex = 22;
            this.txtTotalCommission.Text = "0.00";
            this.txtTotalCommission.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblTotalZakat
            // 
            this.lblTotalZakat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotalZakat.Location = new System.Drawing.Point(464, 536);
            this.lblTotalZakat.Name = "lblTotalZakat";
            this.lblTotalZakat.Size = new System.Drawing.Size(54, 26);
            this.lblTotalZakat.TabIndex = 23;
            this.lblTotalZakat.Text = "الزكاة:";
            this.lblTotalZakat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTotalZakat
            // 
            this.txtTotalZakat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtTotalZakat.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.txtTotalZakat.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.txtTotalZakat.Location = new System.Drawing.Point(520, 534);
            this.txtTotalZakat.Name = "txtTotalZakat";
            this.txtTotalZakat.ReadOnly = true;
            this.txtTotalZakat.Size = new System.Drawing.Size(124, 28);
            this.txtTotalZakat.TabIndex = 24;
            this.txtTotalZakat.Text = "0.00";
            this.txtTotalZakat.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblTotalHandling
            // 
            this.lblTotalHandling.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotalHandling.Location = new System.Drawing.Point(656, 536);
            this.lblTotalHandling.Name = "lblTotalHandling";
            this.lblTotalHandling.Size = new System.Drawing.Size(96, 26);
            this.lblTotalHandling.TabIndex = 25;
            this.lblTotalHandling.Text = "الخصم الإضافي:";
            this.lblTotalHandling.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTotalHandling
            // 
            this.txtTotalHandling.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtTotalHandling.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.txtTotalHandling.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.txtTotalHandling.Location = new System.Drawing.Point(754, 534);
            this.txtTotalHandling.Name = "txtTotalHandling";
            this.txtTotalHandling.ReadOnly = true;
            this.txtTotalHandling.Size = new System.Drawing.Size(128, 28);
            this.txtTotalHandling.TabIndex = 26;
            this.txtTotalHandling.Text = "0.00";
            this.txtTotalHandling.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblNetPayable
            // 
            this.lblNetPayable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblNetPayable.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.lblNetPayable.Location = new System.Drawing.Point(896, 536);
            this.lblNetPayable.Name = "lblNetPayable";
            this.lblNetPayable.Size = new System.Drawing.Size(90, 26);
            this.lblNetPayable.TabIndex = 27;
            this.lblNetPayable.Text = "صافي المزارع:";
            this.lblNetPayable.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtNetPayable
            // 
            this.txtNetPayable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtNetPayable.BackColor = System.Drawing.Color.FromArgb(236, 253, 245);
            this.txtNetPayable.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtNetPayable.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.txtNetPayable.Location = new System.Drawing.Point(988, 534);
            this.txtNetPayable.Name = "txtNetPayable";
            this.txtNetPayable.ReadOnly = true;
            this.txtNetPayable.Size = new System.Drawing.Size(160, 28);
            this.txtNetPayable.TabIndex = 28;
            this.txtNetPayable.Text = "0.00";
            this.txtNetPayable.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblCreatedBy.Location = new System.Drawing.Point(16, 574);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(86, 24);
            this.lblCreatedBy.TabIndex = 29;
            this.lblCreatedBy.Text = "أنشئ بواسطة:";
            this.lblCreatedBy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCreatedBy
            // 
            this.txtCreatedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtCreatedBy.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.txtCreatedBy.Location = new System.Drawing.Point(104, 572);
            this.txtCreatedBy.Name = "txtCreatedBy";
            this.txtCreatedBy.ReadOnly = true;
            this.txtCreatedBy.Size = new System.Drawing.Size(170, 24);
            this.txtCreatedBy.TabIndex = 30;
            this.txtCreatedBy.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblCreatedAt
            // 
            this.lblCreatedAt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblCreatedAt.Location = new System.Drawing.Point(290, 574);
            this.lblCreatedAt.Name = "lblCreatedAt";
            this.lblCreatedAt.Size = new System.Drawing.Size(82, 24);
            this.lblCreatedAt.TabIndex = 31;
            this.lblCreatedAt.Text = "تاريخ الإنشاء:";
            this.lblCreatedAt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCreatedAt
            // 
            this.txtCreatedAt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtCreatedAt.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.txtCreatedAt.Location = new System.Drawing.Point(374, 572);
            this.txtCreatedAt.Name = "txtCreatedAt";
            this.txtCreatedAt.ReadOnly = true;
            this.txtCreatedAt.Size = new System.Drawing.Size(160, 24);
            this.txtCreatedAt.TabIndex = 32;
            this.txtCreatedAt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblUpdatedBy
            // 
            this.lblUpdatedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblUpdatedBy.Location = new System.Drawing.Point(552, 574);
            this.lblUpdatedBy.Name = "lblUpdatedBy";
            this.lblUpdatedBy.Size = new System.Drawing.Size(86, 24);
            this.lblUpdatedBy.TabIndex = 33;
            this.lblUpdatedBy.Text = "عدّل بواسطة:";
            this.lblUpdatedBy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtUpdatedBy
            // 
            this.txtUpdatedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtUpdatedBy.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.txtUpdatedBy.Location = new System.Drawing.Point(640, 572);
            this.txtUpdatedBy.Name = "txtUpdatedBy";
            this.txtUpdatedBy.ReadOnly = true;
            this.txtUpdatedBy.Size = new System.Drawing.Size(170, 24);
            this.txtUpdatedBy.TabIndex = 34;
            this.txtUpdatedBy.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblUpdatedAt
            // 
            this.lblUpdatedAt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblUpdatedAt.Location = new System.Drawing.Point(828, 574);
            this.lblUpdatedAt.Name = "lblUpdatedAt";
            this.lblUpdatedAt.Size = new System.Drawing.Size(82, 24);
            this.lblUpdatedAt.TabIndex = 35;
            this.lblUpdatedAt.Text = "تاريخ التعديل:";
            this.lblUpdatedAt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtUpdatedAt
            // 
            this.txtUpdatedAt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtUpdatedAt.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.txtUpdatedAt.Location = new System.Drawing.Point(912, 572);
            this.txtUpdatedAt.Name = "txtUpdatedAt";
            this.txtUpdatedAt.ReadOnly = true;
            this.txtUpdatedAt.Size = new System.Drawing.Size(160, 24);
            this.txtUpdatedAt.TabIndex = 36;
            this.txtUpdatedAt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // AuctionReceiptForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1260, 608);
            this.Controls.Add(this.txtUpdatedAt);
            this.Controls.Add(this.lblUpdatedAt);
            this.Controls.Add(this.txtUpdatedBy);
            this.Controls.Add(this.lblUpdatedBy);
            this.Controls.Add(this.txtCreatedAt);
            this.Controls.Add(this.lblCreatedAt);
            this.Controls.Add(this.txtCreatedBy);
            this.Controls.Add(this.lblCreatedBy);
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
            this.MinimumSize = new System.Drawing.Size(1080, 560);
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
        private System.Windows.Forms.Label lblCreatedBy;
        private System.Windows.Forms.TextBox txtCreatedBy;
        private System.Windows.Forms.Label lblCreatedAt;
        private System.Windows.Forms.TextBox txtCreatedAt;
        private System.Windows.Forms.Label lblUpdatedBy;
        private System.Windows.Forms.TextBox txtUpdatedBy;
        private System.Windows.Forms.Label lblUpdatedAt;
        private System.Windows.Forms.TextBox txtUpdatedAt;
    }
}
