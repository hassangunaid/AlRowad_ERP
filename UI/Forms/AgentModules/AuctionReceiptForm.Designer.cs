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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle numStyle = new System.Windows.Forms.DataGridViewCellStyle();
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
            this.pnlLinesHost = new System.Windows.Forms.Panel();
            this.dgvLines = new System.Windows.Forms.DataGridView();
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
            this.flpLineActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAddLine = new System.Windows.Forms.Button();
            this.btnRemoveLine = new System.Windows.Forms.Button();
            this.lblPolicyHint = new System.Windows.Forms.Label();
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
            this.pnlLinesHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLines)).BeginInit();
            this.flpLineActions.SuspendLayout();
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
            this.tlpRoot.Controls.Add(this.pnlLinesHost, 0, 2);
            this.tlpRoot.Controls.Add(this.grpTotals, 0, 3);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Location = new System.Drawing.Point(0, 0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Padding = new System.Windows.Forms.Padding(8);
            this.tlpRoot.RowCount = 4;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 142F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.tlpRoot.Size = new System.Drawing.Size(1120, 640);
            this.tlpRoot.TabIndex = 0;
            // 
            // alRowadToolBar
            // 
            this.alRowadToolBar.BackColor = System.Drawing.Color.Transparent;
            this.alRowadToolBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.alRowadToolBar.Location = new System.Drawing.Point(11, 11);
            this.alRowadToolBar.Name = "alRowadToolBar";
            this.alRowadToolBar.Size = new System.Drawing.Size(1098, 52);
            this.alRowadToolBar.TabIndex = 0;
            // 
            // grpHeader
            // 
            this.grpHeader.Controls.Add(this.tlpHeader);
            this.grpHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpHeader.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.grpHeader.Location = new System.Drawing.Point(11, 69);
            this.grpHeader.Name = "grpHeader";
            this.grpHeader.Padding = new System.Windows.Forms.Padding(6);
            this.grpHeader.Size = new System.Drawing.Size(1098, 136);
            this.grpHeader.TabIndex = 1;
            this.grpHeader.TabStop = false;
            this.grpHeader.Text = "بيانات فاتورة الحراج الفوري";
            // 
            // tlpHeader
            // 
            this.tlpHeader.ColumnCount = 6;
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 115F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 115F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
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
            this.tlpHeader.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular);
            this.tlpHeader.Location = new System.Drawing.Point(6, 22);
            this.tlpHeader.Name = "tlpHeader";
            this.tlpHeader.RowCount = 3;
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tlpHeader.Size = new System.Drawing.Size(1086, 108);
            this.tlpHeader.TabIndex = 0;
            // 
            // lblReceiptCode
            // 
            this.lblReceiptCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReceiptCode.Location = new System.Drawing.Point(974, 0);
            this.lblReceiptCode.Name = "lblReceiptCode";
            this.lblReceiptCode.Size = new System.Drawing.Size(109, 36);
            this.lblReceiptCode.Text = "رقم الحراج:";
            this.lblReceiptCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtReceiptCode
            // 
            this.txtReceiptCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtReceiptCode.Location = new System.Drawing.Point(728, 6);
            this.txtReceiptCode.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.txtReceiptCode.Name = "txtReceiptCode";
            this.txtReceiptCode.ReadOnly = true;
            this.txtReceiptCode.Size = new System.Drawing.Size(240, 22);
            this.txtReceiptCode.TabIndex = 0;
            // 
            // lblReceiptDate
            // 
            this.lblReceiptDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReceiptDate.Location = new System.Drawing.Point(633, 0);
            this.lblReceiptDate.Name = "lblReceiptDate";
            this.lblReceiptDate.Size = new System.Drawing.Size(89, 36);
            this.lblReceiptDate.Text = "التاريخ:";
            this.lblReceiptDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpReceiptDate
            // 
            this.dtpReceiptDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpReceiptDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpReceiptDate.Location = new System.Drawing.Point(387, 6);
            this.dtpReceiptDate.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.dtpReceiptDate.Name = "dtpReceiptDate";
            this.dtpReceiptDate.Size = new System.Drawing.Size(240, 22);
            this.dtpReceiptDate.TabIndex = 1;
            // 
            // lblSettlementMode
            // 
            this.lblSettlementMode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSettlementMode.Location = new System.Drawing.Point(272, 0);
            this.lblSettlementMode.Name = "lblSettlementMode";
            this.lblSettlementMode.Size = new System.Drawing.Size(109, 36);
            this.lblSettlementMode.Text = "نمط التقييد:";
            this.lblSettlementMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbSettlementMode
            // 
            this.cmbSettlementMode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbSettlementMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSettlementMode.Location = new System.Drawing.Point(3, 6);
            this.cmbSettlementMode.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.cmbSettlementMode.Name = "cmbSettlementMode";
            this.cmbSettlementMode.Size = new System.Drawing.Size(263, 22);
            this.cmbSettlementMode.TabIndex = 2;
            // 
            // lblFarmer
            // 
            this.lblFarmer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFarmer.Location = new System.Drawing.Point(974, 36);
            this.lblFarmer.Name = "lblFarmer";
            this.lblFarmer.Size = new System.Drawing.Size(109, 36);
            this.lblFarmer.Text = "المزارع (الرعوي):";
            this.lblFarmer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbFarmer
            // 
            this.cmbFarmer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbFarmer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFarmer.Location = new System.Drawing.Point(728, 42);
            this.cmbFarmer.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.cmbFarmer.Name = "cmbFarmer";
            this.cmbFarmer.Size = new System.Drawing.Size(240, 22);
            this.cmbFarmer.TabIndex = 3;
            // 
            // lblVehicle
            // 
            this.lblVehicle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblVehicle.Location = new System.Drawing.Point(633, 36);
            this.lblVehicle.Name = "lblVehicle";
            this.lblVehicle.Size = new System.Drawing.Size(89, 36);
            this.lblVehicle.Text = "رقم المركبة:";
            this.lblVehicle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtVehicle
            // 
            this.txtVehicle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtVehicle.Location = new System.Drawing.Point(387, 42);
            this.txtVehicle.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.txtVehicle.Name = "txtVehicle";
            this.txtVehicle.Size = new System.Drawing.Size(240, 22);
            this.txtVehicle.TabIndex = 4;
            // 
            // lblDriver
            // 
            this.lblDriver.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDriver.Location = new System.Drawing.Point(272, 36);
            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Size = new System.Drawing.Size(109, 36);
            this.lblDriver.Text = "اسم السائق:";
            this.lblDriver.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDriver
            // 
            this.txtDriver.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDriver.Location = new System.Drawing.Point(3, 42);
            this.txtDriver.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.txtDriver.Name = "txtDriver";
            this.txtDriver.Size = new System.Drawing.Size(263, 22);
            this.txtDriver.TabIndex = 5;
            // 
            // lblNotes
            // 
            this.lblNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNotes.Location = new System.Drawing.Point(974, 72);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(109, 36);
            this.lblNotes.Text = "ملاحظات:";
            this.lblNotes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtNotes
            // 
            this.txtNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNotes.Location = new System.Drawing.Point(633, 78);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
            this.txtNotes.MaxLength = 300;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(335, 22);
            this.txtNotes.TabIndex = 6;
            // 
            // chkShowAllCustomers
            // 
            this.chkShowAllCustomers.AutoSize = true;
            this.chkShowAllCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkShowAllCustomers.Location = new System.Drawing.Point(387, 75);
            this.chkShowAllCustomers.Name = "chkShowAllCustomers";
            this.chkShowAllCustomers.Size = new System.Drawing.Size(240, 30);
            this.chkShowAllCustomers.TabIndex = 7;
            this.chkShowAllCustomers.Text = "عرض كل العملاء (بدل مشتري الحراج فقط)";
            this.chkShowAllCustomers.UseVisualStyleBackColor = true;
            // 
            // lblStatusBadge
            // 
            this.lblStatusBadge.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.lblStatusBadge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblStatusBadge.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatusBadge.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatusBadge.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.lblStatusBadge.Location = new System.Drawing.Point(3, 77);
            this.lblStatusBadge.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.lblStatusBadge.Name = "lblStatusBadge";
            this.lblStatusBadge.Size = new System.Drawing.Size(378, 26);
            this.lblStatusBadge.Text = "الحالة: جديد / عرض";
            this.lblStatusBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlLinesHost
            // 
            this.pnlLinesHost.Controls.Add(this.dgvLines);
            this.pnlLinesHost.Controls.Add(this.flpLineActions);
            this.pnlLinesHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLinesHost.Location = new System.Drawing.Point(11, 211);
            this.pnlLinesHost.Name = "pnlLinesHost";
            this.pnlLinesHost.Size = new System.Drawing.Size(1098, 341);
            this.pnlLinesHost.TabIndex = 2;
            // 
            // flpLineActions
            // 
            this.flpLineActions.Controls.Add(this.btnAddLine);
            this.flpLineActions.Controls.Add(this.btnRemoveLine);
            this.flpLineActions.Controls.Add(this.lblPolicyHint);
            this.flpLineActions.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpLineActions.Location = new System.Drawing.Point(0, 0);
            this.flpLineActions.Name = "flpLineActions";
            this.flpLineActions.Padding = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.flpLineActions.Size = new System.Drawing.Size(1098, 38);
            this.flpLineActions.TabIndex = 0;
            // 
            // btnAddLine
            // 
            this.btnAddLine.BackColor = System.Drawing.Color.FromArgb(25, 118, 210);
            this.btnAddLine.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddLine.ForeColor = System.Drawing.Color.White;
            this.btnAddLine.Location = new System.Drawing.Point(975, 4);
            this.btnAddLine.Name = "btnAddLine";
            this.btnAddLine.Size = new System.Drawing.Size(118, 28);
            this.btnAddLine.TabIndex = 0;
            this.btnAddLine.Text = "+ إضافة سطر بيع";
            this.btnAddLine.UseVisualStyleBackColor = false;
            // 
            // btnRemoveLine
            // 
            this.btnRemoveLine.BackColor = System.Drawing.Color.FromArgb(198, 40, 40);
            this.btnRemoveLine.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveLine.ForeColor = System.Drawing.Color.White;
            this.btnRemoveLine.Location = new System.Drawing.Point(862, 4);
            this.btnRemoveLine.Name = "btnRemoveLine";
            this.btnRemoveLine.Size = new System.Drawing.Size(107, 28);
            this.btnRemoveLine.TabIndex = 1;
            this.btnRemoveLine.Text = "حذف السطر";
            this.btnRemoveLine.UseVisualStyleBackColor = false;
            // 
            // lblPolicyHint
            // 
            this.lblPolicyHint.AutoSize = true;
            this.lblPolicyHint.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblPolicyHint.Location = new System.Drawing.Point(600, 11);
            this.lblPolicyHint.Margin = new System.Windows.Forms.Padding(12, 7, 3, 0);
            this.lblPolicyHint.Name = "lblPolicyHint";
            this.lblPolicyHint.Size = new System.Drawing.Size(247, 14);
            this.lblPolicyHint.Text = "وكالة الرعوي والخصم الإضافي تُخصم من صافي المزارع.";
            // 
            // dgvLines
            // 
            this.dgvLines.AllowUserToAddRows = false;
            this.dgvLines.AllowUserToDeleteRows = false;
            this.dgvLines.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLines.BackgroundColor = System.Drawing.Color.White;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(30, 58, 95);
            headerStyle.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            this.dgvLines.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvLines.ColumnHeadersHeight = 32;
            this.dgvLines.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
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
            this.dgvLines.Location = new System.Drawing.Point(0, 38);
            this.dgvLines.MultiSelect = false;
            this.dgvLines.Name = "dgvLines";
            this.dgvLines.RowHeadersWidth = 30;
            this.dgvLines.RowTemplate.Height = 28;
            this.dgvLines.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvLines.Size = new System.Drawing.Size(1098, 303);
            this.dgvLines.TabIndex = 1;
            // 
            // colItem
            // 
            this.colItem.DisplayStyleForCurrentCellOnly = true;
            this.colItem.FillWeight = 120F;
            this.colItem.HeaderText = "الصنف";
            this.colItem.Name = "colItem";
            // 
            // colUnit
            // 
            this.colUnit.DisplayStyleForCurrentCellOnly = true;
            this.colUnit.FillWeight = 75F;
            this.colUnit.HeaderText = "الوحدة";
            this.colUnit.Name = "colUnit";
            // 
            // colBuyer
            // 
            this.colBuyer.DisplayStyleForCurrentCellOnly = true;
            this.colBuyer.FillWeight = 135F;
            this.colBuyer.HeaderText = "المشتري";
            this.colBuyer.Name = "colBuyer";
            // 
            // colQuantity
            // 
            numStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            numStyle.Format = "N2";
            this.colQuantity.DefaultCellStyle = numStyle;
            this.colQuantity.FillWeight = 70F;
            this.colQuantity.HeaderText = "الكمية";
            this.colQuantity.Name = "colQuantity";
            // 
            // colUnitPrice
            // 
            this.colUnitPrice.DefaultCellStyle = numStyle;
            this.colUnitPrice.FillWeight = 80F;
            this.colUnitPrice.HeaderText = "سعر الوحدة";
            this.colUnitPrice.Name = "colUnitPrice";
            // 
            // colTotalAmount
            // 
            this.colTotalAmount.DefaultCellStyle = numStyle;
            this.colTotalAmount.FillWeight = 85F;
            this.colTotalAmount.HeaderText = "الإجمالي";
            this.colTotalAmount.Name = "colTotalAmount";
            this.colTotalAmount.ReadOnly = true;
            // 
            // colCommissionAmount
            // 
            this.colCommissionAmount.DefaultCellStyle = numStyle;
            this.colCommissionAmount.FillWeight = 85F;
            this.colCommissionAmount.HeaderText = "وكالة الرعوي";
            this.colCommissionAmount.Name = "colCommissionAmount";
            // 
            // colHandlingFee
            // 
            this.colHandlingFee.DefaultCellStyle = numStyle;
            this.colHandlingFee.FillWeight = 85F;
            this.colHandlingFee.HeaderText = "الخصم الإضافي";
            this.colHandlingFee.Name = "colHandlingFee";
            // 
            // colNetToFarmer
            // 
            this.colNetToFarmer.DefaultCellStyle = numStyle;
            this.colNetToFarmer.FillWeight = 90F;
            this.colNetToFarmer.HeaderText = "صافي المزارع";
            this.colNetToFarmer.Name = "colNetToFarmer";
            this.colNetToFarmer.ReadOnly = true;
            // 
            // colRowStatus
            // 
            this.colRowStatus.FillWeight = 75F;
            this.colRowStatus.HeaderText = "الحالة";
            this.colRowStatus.Name = "colRowStatus";
            this.colRowStatus.ReadOnly = true;
            // 
            // grpTotals
            // 
            this.grpTotals.Controls.Add(this.tlpTotals);
            this.grpTotals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpTotals.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.grpTotals.Location = new System.Drawing.Point(11, 558);
            this.grpTotals.Name = "grpTotals";
            this.grpTotals.Size = new System.Drawing.Size(1098, 70);
            this.grpTotals.TabIndex = 3;
            this.grpTotals.TabStop = false;
            this.grpTotals.Text = "إجماليات الفاتورة";
            // 
            // tlpTotals
            // 
            this.tlpTotals.ColumnCount = 8;
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 105F));
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 105F));
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 105F));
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
            this.tlpTotals.Location = new System.Drawing.Point(3, 18);
            this.tlpTotals.Name = "tlpTotals";
            this.tlpTotals.RowCount = 1;
            this.tlpTotals.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTotals.Size = new System.Drawing.Size(1092, 49);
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
            this.txtTotalGross.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.txtTotalGross.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTotalGross.Margin = new System.Windows.Forms.Padding(3, 10, 3, 6);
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
            this.txtTotalCommission.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.txtTotalCommission.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTotalCommission.Margin = new System.Windows.Forms.Padding(3, 10, 3, 6);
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
            this.txtTotalHandling.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.txtTotalHandling.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTotalHandling.Margin = new System.Windows.Forms.Padding(3, 10, 3, 6);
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
            this.txtNetPayable.BackColor = System.Drawing.Color.FromArgb(236, 253, 245);
            this.txtNetPayable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNetPayable.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtNetPayable.Margin = new System.Windows.Forms.Padding(3, 10, 3, 6);
            this.txtNetPayable.Name = "txtNetPayable";
            this.txtNetPayable.ReadOnly = true;
            this.txtNetPayable.Text = "0.00";
            this.txtNetPayable.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // AuctionReceiptForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1120, 640);
            this.Controls.Add(this.tlpRoot);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular);
            this.MinimumSize = new System.Drawing.Size(960, 560);
            this.Name = "AuctionReceiptForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "فاتورة الحراج الفوري - إدارة الوكيل الوسيط";
            this.tlpRoot.ResumeLayout(false);
            this.grpHeader.ResumeLayout(false);
            this.tlpHeader.ResumeLayout(false);
            this.tlpHeader.PerformLayout();
            this.pnlLinesHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLines)).EndInit();
            this.flpLineActions.ResumeLayout(false);
            this.flpLineActions.PerformLayout();
            this.grpTotals.ResumeLayout(false);
            this.tlpTotals.ResumeLayout(false);
            this.tlpTotals.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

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
        private System.Windows.Forms.Panel pnlLinesHost;
        private System.Windows.Forms.DataGridView dgvLines;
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
        private System.Windows.Forms.FlowLayoutPanel flpLineActions;
        private System.Windows.Forms.Button btnAddLine;
        private System.Windows.Forms.Button btnRemoveLine;
        private System.Windows.Forms.Label lblPolicyHint;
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
