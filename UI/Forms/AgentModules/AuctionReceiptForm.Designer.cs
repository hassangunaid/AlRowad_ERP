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
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.alRowadToolBar = new AlRowad_ERP.UI.Controls.AlRowadToolBar();
            this.grpHeader = new System.Windows.Forms.GroupBox();
            this.tlpHeader = new System.Windows.Forms.TableLayoutPanel();
            this.lblReceiptCode = new System.Windows.Forms.Label();
            this.txtReceiptCode = new System.Windows.Forms.TextBox();
            this.lblReceiptDate = new System.Windows.Forms.Label();
            this.dtpReceiptDate = new System.Windows.Forms.DateTimePicker();
            this.lblSettlementMode = new System.Windows.Forms.Label();
            this.cmbSettlementMode = new System.Windows.Forms.ComboBox();
            this.lblFarmer = new System.Windows.Forms.Label();
            this.cmbFarmer = new System.Windows.Forms.ComboBox();
            this.lblVehicle = new System.Windows.Forms.Label();
            this.txtVehicle = new System.Windows.Forms.TextBox();
            this.lblDriver = new System.Windows.Forms.Label();
            this.txtDriver = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.chkShowAllCustomers = new System.Windows.Forms.CheckBox();
            this.lblStatusBadge = new System.Windows.Forms.Label();
            this.lblPolicyHint = new System.Windows.Forms.Label();
            this.dgvLines = new AlRowad_ERP.UI.Controls.AlRowadDataGridView();
            this.Col_Serial = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItem = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colUnit = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colBuyer = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCommissionAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHandlingFee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNetToFarmer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRowStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpTotals = new System.Windows.Forms.GroupBox();
            this.tlpTotals = new System.Windows.Forms.TableLayoutPanel();
            this.lblTotalGross = new System.Windows.Forms.Label();
            this.txtTotalGross = new System.Windows.Forms.TextBox();
            this.lblTotalCommission = new System.Windows.Forms.Label();
            this.txtTotalCommission = new System.Windows.Forms.TextBox();
            this.lblTotalHandling = new System.Windows.Forms.Label();
            this.txtTotalHandling = new System.Windows.Forms.TextBox();
            this.lblNetPayable = new System.Windows.Forms.Label();
            this.txtNetPayable = new System.Windows.Forms.TextBox();
            this.tlpRoot.SuspendLayout();
            this.grpHeader.SuspendLayout();
            this.tlpHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLines)).BeginInit();
            this.grpTotals.SuspendLayout();
            this.tlpTotals.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpRoot
            // 
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.alRowadToolBar, 0, 0);
            this.tlpRoot.Controls.Add(this.grpHeader, 0, 1);
            this.tlpRoot.Controls.Add(this.lblPolicyHint, 0, 2);
            this.tlpRoot.Controls.Add(this.dgvLines, 0, 3);
            this.tlpRoot.Controls.Add(this.grpTotals, 0, 4);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Location = new System.Drawing.Point(0, 0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Padding = new System.Windows.Forms.Padding(10, 6, 10, 10);
            this.tlpRoot.RowCount = 5;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 196F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tlpRoot.Size = new System.Drawing.Size(1240, 720);
            this.tlpRoot.TabIndex = 0;
            // 
            // alRowadToolBar
            // 
            this.alRowadToolBar.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.alRowadToolBar.BackColor = System.Drawing.Color.Transparent;
            this.alRowadToolBar.Name = "alRowadToolBar";
            this.alRowadToolBar.Size = new System.Drawing.Size(984, 54);
            this.alRowadToolBar.TabIndex = 0;
            // 
            // grpHeader
            // 
            this.grpHeader.Controls.Add(this.tlpHeader);
            this.grpHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpHeader.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpHeader.Name = "grpHeader";
            this.grpHeader.Padding = new System.Windows.Forms.Padding(8, 6, 8, 8);
            this.grpHeader.TabIndex = 1;
            this.grpHeader.TabStop = false;
            this.grpHeader.Text = "بيانات فاتورة الحراج الفوري";
            // 
            // tlpHeader
            // 
            this.tlpHeader.ColumnCount = 6;
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 128F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 118F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tlpHeader.Controls.Add(this.lblReceiptCode, 0, 0);
            this.tlpHeader.Controls.Add(this.txtReceiptCode, 1, 0);
            this.tlpHeader.Controls.Add(this.lblReceiptDate, 2, 0);
            this.tlpHeader.Controls.Add(this.dtpReceiptDate, 3, 0);
            this.tlpHeader.Controls.Add(this.lblSettlementMode, 4, 0);
            this.tlpHeader.Controls.Add(this.cmbSettlementMode, 5, 0);
            this.tlpHeader.Controls.Add(this.lblFarmer, 0, 1);
            this.tlpHeader.Controls.Add(this.cmbFarmer, 1, 1);
            this.tlpHeader.Controls.Add(this.lblVehicle, 2, 1);
            this.tlpHeader.Controls.Add(this.txtVehicle, 3, 1);
            this.tlpHeader.Controls.Add(this.lblDriver, 4, 1);
            this.tlpHeader.Controls.Add(this.txtDriver, 5, 1);
            this.tlpHeader.Controls.Add(this.lblNotes, 0, 2);
            this.tlpHeader.Controls.Add(this.txtNotes, 1, 2);
            this.tlpHeader.Controls.Add(this.chkShowAllCustomers, 3, 2);
            this.tlpHeader.Controls.Add(this.lblStatusBadge, 4, 2);
            this.tlpHeader.SetColumnSpan(this.txtNotes, 2);
            this.tlpHeader.SetColumnSpan(this.lblStatusBadge, 2);
            this.tlpHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHeader.Name = "tlpHeader";
            this.tlpHeader.RowCount = 3;
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tlpHeader.TabIndex = 0;
            // 
            // lblReceiptCode
            // 
            this.lblReceiptCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReceiptCode.Name = "lblReceiptCode";
            this.lblReceiptCode.Text = "رقم الحراج:";
            this.lblReceiptCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtReceiptCode
            // 
            this.txtReceiptCode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtReceiptCode.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtReceiptCode.Name = "txtReceiptCode";
            this.txtReceiptCode.ReadOnly = true;
            this.txtReceiptCode.TabIndex = 0;
            // 
            // lblReceiptDate
            // 
            this.lblReceiptDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReceiptDate.Name = "lblReceiptDate";
            this.lblReceiptDate.Text = "التاريخ:";
            this.lblReceiptDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpReceiptDate
            // 
            this.dtpReceiptDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpReceiptDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpReceiptDate.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dtpReceiptDate.Name = "dtpReceiptDate";
            this.dtpReceiptDate.TabIndex = 1;
            // 
            // lblSettlementMode
            // 
            this.lblSettlementMode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSettlementMode.Name = "lblSettlementMode";
            this.lblSettlementMode.Text = "نمط التقييد:";
            this.lblSettlementMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbSettlementMode
            // 
            this.cmbSettlementMode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbSettlementMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSettlementMode.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cmbSettlementMode.Name = "cmbSettlementMode";
            this.cmbSettlementMode.TabIndex = 2;
            // 
            // lblFarmer
            // 
            this.lblFarmer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFarmer.Name = "lblFarmer";
            this.lblFarmer.Text = "المزارع:";
            this.lblFarmer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbFarmer
            // 
            this.cmbFarmer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbFarmer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFarmer.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cmbFarmer.Name = "cmbFarmer";
            this.cmbFarmer.TabIndex = 3;
            // 
            // lblVehicle
            // 
            this.lblVehicle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblVehicle.Name = "lblVehicle";
            this.lblVehicle.Text = "رقم المركبة:";
            this.lblVehicle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtVehicle
            // 
            this.txtVehicle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtVehicle.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtVehicle.Name = "txtVehicle";
            this.txtVehicle.TabIndex = 4;
            // 
            // lblDriver
            // 
            this.lblDriver.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Text = "اسم السائق:";
            this.lblDriver.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDriver
            // 
            this.txtDriver.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDriver.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtDriver.Name = "txtDriver";
            this.txtDriver.TabIndex = 5;
            // 
            // lblNotes
            // 
            this.lblNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Text = "ملاحظات:";
            this.lblNotes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtNotes
            // 
            this.txtNotes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNotes.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtNotes.MaxLength = 300;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.TabIndex = 6;
            // 
            // chkShowAllCustomers
            // 
            this.chkShowAllCustomers.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.chkShowAllCustomers.Margin = new System.Windows.Forms.Padding(8, 3, 4, 3);
            this.chkShowAllCustomers.Name = "chkShowAllCustomers";
            this.chkShowAllCustomers.TabIndex = 7;
            this.chkShowAllCustomers.Text = "عرض كل العملاء";
            this.toolTipInfo.SetToolTip(this.chkShowAllCustomers, "عند عدم التحديد تظهر فقط حسابات مشتري الحراج (Is_Auction_Buyer = 1).");
            this.chkShowAllCustomers.UseVisualStyleBackColor = true;
            // 
            // lblStatusBadge
            // 
            this.lblStatusBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusBadge.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.lblStatusBadge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblStatusBadge.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.lblStatusBadge.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblStatusBadge.MinimumSize = new System.Drawing.Size(0, 34);
            this.lblStatusBadge.Name = "lblStatusBadge";
            this.lblStatusBadge.Text = "الحالة: عرض";
            this.lblStatusBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPolicyHint
            // 
            this.lblPolicyHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPolicyHint.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblPolicyHint.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPolicyHint.Name = "lblPolicyHint";
            this.lblPolicyHint.Text = "الإضافة مباشرة في آخر سطر بالجدول • الحذف والتكرار عبر الزر الأيمن للفأرة.";
            this.lblPolicyHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvLines
            // 
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(255, 255, 204);
            this.dgvLines.AlternatingRowsDefaultCellStyle = altRowStyle;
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
            this.colItem,
            this.colUnit,
            this.colBuyer,
            this.colQuantity,
            this.colUnitPrice,
            this.colTotalAmount,
            this.colCommissionAmount,
            this.colHandlingFee,
            this.colNetToFarmer,
            this.colRowStatus});
            this.dgvLines.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLines.EnableHeadersVisualStyles = false;
            this.dgvLines.MultiSelect = false;
            this.dgvLines.Name = "dgvLines";
            this.dgvLines.RowHeadersVisible = false;
            this.dgvLines.RowTemplate.Height = 32;
            this.dgvLines.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvLines.TabIndex = 2;
            // 
            // Col_Serial
            // 
            this.Col_Serial.FillWeight = 32F;
            this.Col_Serial.HeaderText = "▣";
            this.Col_Serial.MinimumWidth = 36;
            this.Col_Serial.Name = "Col_Serial";
            this.Col_Serial.ReadOnly = true;
            // 
            // colItem
            // 
            this.colItem.DisplayStyleForCurrentCellOnly = true;
            this.colItem.FillWeight = 115F;
            this.colItem.HeaderText = "الصنف";
            this.colItem.MinimumWidth = 90;
            this.colItem.Name = "colItem";
            // 
            // colUnit
            // 
            this.colUnit.DisplayStyleForCurrentCellOnly = true;
            this.colUnit.FillWeight = 78F;
            this.colUnit.HeaderText = "الوحدة";
            this.colUnit.MinimumWidth = 68;
            this.colUnit.Name = "colUnit";
            // 
            // colBuyer
            // 
            this.colBuyer.DisplayStyleForCurrentCellOnly = true;
            this.colBuyer.FillWeight = 135F;
            this.colBuyer.HeaderText = "المشتري";
            this.colBuyer.MinimumWidth = 105;
            this.colBuyer.Name = "colBuyer";
            // 
            // numeric style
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
            // grpTotals
            // 
            this.grpTotals.Controls.Add(this.tlpTotals);
            this.grpTotals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpTotals.Margin = new System.Windows.Forms.Padding(3, 6, 3, 2);
            this.grpTotals.Name = "grpTotals";
            this.grpTotals.Padding = new System.Windows.Forms.Padding(8, 6, 8, 8);
            this.grpTotals.TabIndex = 3;
            this.grpTotals.TabStop = false;
            this.grpTotals.Text = "إجماليات الفاتورة";
            // 
            // tlpTotals
            // 
            this.tlpTotals.ColumnCount = 8;
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 118F));
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 126F));
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 122F));
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTotals.Controls.Add(this.lblTotalGross, 0, 0);
            this.tlpTotals.Controls.Add(this.txtTotalGross, 1, 0);
            this.tlpTotals.Controls.Add(this.lblTotalCommission, 2, 0);
            this.tlpTotals.Controls.Add(this.txtTotalCommission, 3, 0);
            this.tlpTotals.Controls.Add(this.lblTotalHandling, 4, 0);
            this.tlpTotals.Controls.Add(this.txtTotalHandling, 5, 0);
            this.tlpTotals.Controls.Add(this.lblNetPayable, 6, 0);
            this.tlpTotals.Controls.Add(this.txtNetPayable, 7, 0);
            this.tlpTotals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTotals.Name = "tlpTotals";
            this.tlpTotals.RowCount = 1;
            this.tlpTotals.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTotals.TabIndex = 0;
            // 
            // lblTotalGross
            // 
            this.lblTotalGross.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalGross.Name = "lblTotalGross";
            this.lblTotalGross.Text = "إجمالي البيع:";
            this.lblTotalGross.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTotalGross
            // 
            this.txtTotalGross.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTotalGross.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.txtTotalGross.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtTotalGross.Name = "txtTotalGross";
            this.txtTotalGross.ReadOnly = true;
            this.txtTotalGross.Text = "0.00";
            this.txtTotalGross.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblTotalCommission
            // 
            this.lblTotalCommission.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalCommission.Name = "lblTotalCommission";
            this.lblTotalCommission.Text = "وكالة الرعوي:";
            this.lblTotalCommission.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTotalCommission
            // 
            this.txtTotalCommission.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTotalCommission.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.txtTotalCommission.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtTotalCommission.Name = "txtTotalCommission";
            this.txtTotalCommission.ReadOnly = true;
            this.txtTotalCommission.Text = "0.00";
            this.txtTotalCommission.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblTotalHandling
            // 
            this.lblTotalHandling.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalHandling.Name = "lblTotalHandling";
            this.lblTotalHandling.Text = "الخصم الإضافي:";
            this.lblTotalHandling.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTotalHandling
            // 
            this.txtTotalHandling.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTotalHandling.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.txtTotalHandling.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtTotalHandling.Name = "txtTotalHandling";
            this.txtTotalHandling.ReadOnly = true;
            this.txtTotalHandling.Text = "0.00";
            this.txtTotalHandling.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblNetPayable
            // 
            this.lblNetPayable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNetPayable.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.lblNetPayable.Name = "lblNetPayable";
            this.lblNetPayable.Text = "صافي المزارع:";
            this.lblNetPayable.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtNetPayable
            // 
            this.txtNetPayable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNetPayable.BackColor = System.Drawing.Color.FromArgb(236, 253, 245);
            this.txtNetPayable.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtNetPayable.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtNetPayable.Name = "txtNetPayable";
            this.txtNetPayable.ReadOnly = true;
            this.txtNetPayable.Text = "0.00";
            this.txtNetPayable.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // AuctionReceiptForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1240, 720);
            this.Controls.Add(this.tlpRoot);
            this.MinimumSize = new System.Drawing.Size(1040, 620);
            this.Name = "AuctionReceiptForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "فاتورة الحراج الفوري - إدارة الوكيل الوسيط";
            this.tlpRoot.ResumeLayout(false);
            this.grpHeader.ResumeLayout(false);
            this.tlpHeader.ResumeLayout(false);
            this.tlpHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLines)).EndInit();
            this.grpTotals.ResumeLayout(false);
            this.tlpTotals.ResumeLayout(false);
            this.tlpTotals.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTipInfo;
        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private AlRowad_ERP.UI.Controls.AlRowadToolBar alRowadToolBar;
        private System.Windows.Forms.GroupBox grpHeader;
        private System.Windows.Forms.TableLayoutPanel tlpHeader;
        private System.Windows.Forms.Label lblReceiptCode;
        private System.Windows.Forms.TextBox txtReceiptCode;
        private System.Windows.Forms.Label lblReceiptDate;
        private System.Windows.Forms.DateTimePicker dtpReceiptDate;
        private System.Windows.Forms.Label lblSettlementMode;
        private System.Windows.Forms.ComboBox cmbSettlementMode;
        private System.Windows.Forms.Label lblFarmer;
        private System.Windows.Forms.ComboBox cmbFarmer;
        private System.Windows.Forms.Label lblVehicle;
        private System.Windows.Forms.TextBox txtVehicle;
        private System.Windows.Forms.Label lblDriver;
        private System.Windows.Forms.TextBox txtDriver;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.CheckBox chkShowAllCustomers;
        private System.Windows.Forms.Label lblStatusBadge;
        private System.Windows.Forms.Label lblPolicyHint;
        private AlRowad_ERP.UI.Controls.AlRowadDataGridView dgvLines;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Serial;
        private System.Windows.Forms.DataGridViewComboBoxColumn colItem;
        private System.Windows.Forms.DataGridViewComboBoxColumn colUnit;
        private System.Windows.Forms.DataGridViewComboBoxColumn colBuyer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnitPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotalAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCommissionAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHandlingFee;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNetToFarmer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRowStatus;
        private System.Windows.Forms.GroupBox grpTotals;
        private System.Windows.Forms.TableLayoutPanel tlpTotals;
        private System.Windows.Forms.Label lblTotalGross;
        private System.Windows.Forms.TextBox txtTotalGross;
        private System.Windows.Forms.Label lblTotalCommission;
        private System.Windows.Forms.TextBox txtTotalCommission;
        private System.Windows.Forms.Label lblTotalHandling;
        private System.Windows.Forms.TextBox txtTotalHandling;
        private System.Windows.Forms.Label lblNetPayable;
        private System.Windows.Forms.TextBox txtNetPayable;
    }
}
