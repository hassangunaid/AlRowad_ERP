namespace AlRowad_ERP.Forms
{
    partial class AuctionSalesDetails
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
            this.lblInvoiceCode = new System.Windows.Forms.Label();
            this.txtInvoiceCode = new System.Windows.Forms.TextBox();
            this.lblInvoiceDate = new System.Windows.Forms.Label();
            this.dtpInvoiceDate = new System.Windows.Forms.DateTimePicker();
            this.lblJournalInfo = new System.Windows.Forms.Label();
            this.lblBuyer = new System.Windows.Forms.Label();
            this.cmbBuyer = new System.Windows.Forms.ComboBox();
            this.chkShowAllCustomers = new System.Windows.Forms.CheckBox();
            this.btnLoadUnbilled = new System.Windows.Forms.Button();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblModeWarning = new System.Windows.Forms.Label();
            this.dgvAvailable = new System.Windows.Forms.DataGridView();
            this.colSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colDetailId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReceiptCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReceiptDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSettled = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFarmer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFarmerCommission = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHandlingFee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNetToFarmer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpTotals = new System.Windows.Forms.GroupBox();
            this.tlpTotals = new System.Windows.Forms.TableLayoutPanel();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.txtTotalAmount = new System.Windows.Forms.TextBox();
            this.lblBuyerFee = new System.Windows.Forms.Label();
            this.numBuyerFee = new System.Windows.Forms.NumericUpDown();
            this.lblExtraCharges = new System.Windows.Forms.Label();
            this.numExtraCharges = new System.Windows.Forms.NumericUpDown();
            this.lblFinalNet = new System.Windows.Forms.Label();
            this.txtFinalNetAmount = new System.Windows.Forms.TextBox();
            this.tlpRoot.SuspendLayout();
            this.grpHeader.SuspendLayout();
            this.tlpHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailable)).BeginInit();
            this.grpTotals.SuspendLayout();
            this.tlpTotals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBuyerFee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numExtraCharges)).BeginInit();
            this.SuspendLayout();
            // 
            // tlpRoot
            // 
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.alRowadToolBar, 0, 0);
            this.tlpRoot.Controls.Add(this.grpHeader, 0, 1);
            this.tlpRoot.Controls.Add(this.dgvAvailable, 0, 2);
            this.tlpRoot.Controls.Add(this.grpTotals, 0, 3);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Location = new System.Drawing.Point(0, 0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Padding = new System.Windows.Forms.Padding(10, 6, 10, 10);
            this.tlpRoot.RowCount = 4;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 196F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tlpRoot.Size = new System.Drawing.Size(1260, 720);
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
            this.grpHeader.Location = new System.Drawing.Point(11, 69);
            this.grpHeader.Name = "grpHeader";
            this.grpHeader.Padding = new System.Windows.Forms.Padding(8, 6, 8, 8);
            this.grpHeader.TabIndex = 1;
            this.grpHeader.TabStop = false;
            this.grpHeader.Text = "بيانات فاتورة تجميع الحراجات للمشتري";
            // 
            // tlpHeader
            // 
            this.tlpHeader.ColumnCount = 6;
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 105F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 155F));
            this.tlpHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpHeader.Controls.Add(this.lblInvoiceCode, 0, 0);
            this.tlpHeader.Controls.Add(this.txtInvoiceCode, 1, 0);
            this.tlpHeader.Controls.Add(this.lblInvoiceDate, 2, 0);
            this.tlpHeader.Controls.Add(this.dtpInvoiceDate, 3, 0);
            this.tlpHeader.Controls.Add(this.lblJournalInfo, 4, 0);
            this.tlpHeader.Controls.Add(this.lblBuyer, 0, 1);
            this.tlpHeader.Controls.Add(this.cmbBuyer, 1, 1);
            this.tlpHeader.Controls.Add(this.chkShowAllCustomers, 2, 1);
            this.tlpHeader.Controls.Add(this.btnLoadUnbilled, 4, 1);
            this.tlpHeader.Controls.Add(this.lblNotes, 0, 2);
            this.tlpHeader.Controls.Add(this.txtNotes, 1, 2);
            this.tlpHeader.Controls.Add(this.lblModeWarning, 4, 2);
            this.tlpHeader.SetColumnSpan(this.lblJournalInfo, 2);
            this.tlpHeader.SetColumnSpan(this.chkShowAllCustomers, 2);
            this.tlpHeader.SetColumnSpan(this.btnLoadUnbilled, 2);
            this.tlpHeader.SetColumnSpan(this.txtNotes, 3);
            this.tlpHeader.SetColumnSpan(this.lblModeWarning, 2);
            this.tlpHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpHeader.Location = new System.Drawing.Point(6, 22);
            this.tlpHeader.Name = "tlpHeader";
            this.tlpHeader.RowCount = 3;
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpHeader.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tlpHeader.TabIndex = 0;
            // 
            // lblInvoiceCode
            // 
            this.lblInvoiceCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInvoiceCode.Name = "lblInvoiceCode";
            this.lblInvoiceCode.Text = "رقم الفاتورة:";
            this.lblInvoiceCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtInvoiceCode
            // 
            this.txtInvoiceCode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtInvoiceCode.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtInvoiceCode.Name = "txtInvoiceCode";
            this.txtInvoiceCode.ReadOnly = true;
            this.txtInvoiceCode.TabIndex = 0;
            // 
            // lblInvoiceDate
            // 
            this.lblInvoiceDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInvoiceDate.Name = "lblInvoiceDate";
            this.lblInvoiceDate.Text = "التاريخ:";
            this.lblInvoiceDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpInvoiceDate
            // 
            this.dtpInvoiceDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpInvoiceDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpInvoiceDate.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dtpInvoiceDate.Name = "dtpInvoiceDate";
            this.dtpInvoiceDate.TabIndex = 1;
            // 
            // lblJournalInfo
            // 
            this.lblJournalInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblJournalInfo.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.lblJournalInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblJournalInfo.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.lblJournalInfo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblJournalInfo.MinimumSize = new System.Drawing.Size(0, 34);
            this.lblJournalInfo.Name = "lblJournalInfo";
            this.lblJournalInfo.Text = "القيد المحاسبي: غير مرتبط بعد";
            this.lblJournalInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBuyer
            // 
            this.lblBuyer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBuyer.Name = "lblBuyer";
            this.lblBuyer.Text = "المشتري:";
            this.lblBuyer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbBuyer
            // 
            this.cmbBuyer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbBuyer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBuyer.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cmbBuyer.Name = "cmbBuyer";
            this.cmbBuyer.TabIndex = 2;
            // 
            // chkShowAllCustomers
            // 
            this.chkShowAllCustomers.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.chkShowAllCustomers.Margin = new System.Windows.Forms.Padding(8, 3, 4, 3);
            this.chkShowAllCustomers.Name = "chkShowAllCustomers";
            this.chkShowAllCustomers.TabIndex = 3;
            this.chkShowAllCustomers.Text = "عرض كل العملاء";
            this.chkShowAllCustomers.UseVisualStyleBackColor = true;
            // 
            // btnLoadUnbilled
            // 
            this.btnLoadUnbilled.BackColor = System.Drawing.Color.FromArgb(25, 118, 210);
            this.btnLoadUnbilled.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLoadUnbilled.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadUnbilled.ForeColor = System.Drawing.Color.White;
            this.btnLoadUnbilled.Height = 36;
            this.btnLoadUnbilled.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnLoadUnbilled.Name = "btnLoadUnbilled";
            this.btnLoadUnbilled.TabIndex = 4;
            this.btnLoadUnbilled.Text = "تحميل السطور غير المفوترة للمشتري";
            this.btnLoadUnbilled.UseVisualStyleBackColor = false;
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
            this.txtNotes.TabIndex = 5;
            // 
            // lblModeWarning
            // 
            this.lblModeWarning.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblModeWarning.ForeColor = System.Drawing.Color.FromArgb(75, 85, 99);
            this.lblModeWarning.Name = "lblModeWarning";
            this.lblModeWarning.Text = "ملاحظة: لا يُسمح بخلط سطور مجمّعة ومنفصلة.";
            this.lblModeWarning.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvAvailable
            // 
            this.dgvAvailable.AllowUserToAddRows = false;
            this.dgvAvailable.AllowUserToDeleteRows = false;
            this.dgvAvailable.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAvailable.BackgroundColor = System.Drawing.Color.White;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            headerStyle.BackColor = System.Drawing.Color.DarkBlue;
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAvailable.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvAvailable.ColumnHeadersHeight = 42;
            this.dgvAvailable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAvailable.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSelect,
            this.colDetailId,
            this.colReceiptCode,
            this.colReceiptDate,
            this.colMode,
            this.colSettled,
            this.colFarmer,
            this.colItem,
            this.colUnit,
            this.colQuantity,
            this.colUnitPrice,
            this.colTotalAmount,
            this.colFarmerCommission,
            this.colHandlingFee,
            this.colNetToFarmer});
            this.dgvAvailable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAvailable.EnableHeadersVisualStyles = false;
            this.dgvAvailable.MultiSelect = false;
            this.dgvAvailable.Name = "dgvAvailable";
            this.dgvAvailable.RowHeadersWidth = 28;
            this.dgvAvailable.RowTemplate.Height = 28;
            this.dgvAvailable.TabIndex = 2;
            // 
            // colSelect
            // 
            this.colSelect.FillWeight = 45F;
            this.colSelect.HeaderText = "اختيار";
            this.colSelect.Name = "colSelect";
            // 
            // colDetailId
            // 
            this.colDetailId.Name = "colDetailId";
            this.colDetailId.ReadOnly = true;
            this.colDetailId.Visible = false;
            // 
            // colReceiptCode
            // 
            this.colReceiptCode.FillWeight = 90F;
            this.colReceiptCode.HeaderText = "رقم الحراج";
            this.colReceiptCode.Name = "colReceiptCode";
            this.colReceiptCode.ReadOnly = true;
            // 
            // colReceiptDate
            // 
            this.colReceiptDate.FillWeight = 75F;
            this.colReceiptDate.HeaderText = "التاريخ";
            this.colReceiptDate.Name = "colReceiptDate";
            this.colReceiptDate.ReadOnly = true;
            // 
            // colMode
            // 
            this.colMode.FillWeight = 75F;
            this.colMode.HeaderText = "النمط";
            this.colMode.Name = "colMode";
            this.colMode.ReadOnly = true;
            // 
            // colSettled
            // 
            this.colSettled.FillWeight = 70F;
            this.colSettled.HeaderText = "تسوية المزارع";
            this.colSettled.Name = "colSettled";
            this.colSettled.ReadOnly = true;
            // 
            // colFarmer
            // 
            this.colFarmer.FillWeight = 110F;
            this.colFarmer.HeaderText = "المزارع";
            this.colFarmer.Name = "colFarmer";
            this.colFarmer.ReadOnly = true;
            // 
            // colItem
            // 
            this.colItem.FillWeight = 95F;
            this.colItem.HeaderText = "الصنف";
            this.colItem.Name = "colItem";
            this.colItem.ReadOnly = true;
            // 
            // colUnit
            // 
            this.colUnit.FillWeight = 60F;
            this.colUnit.HeaderText = "الوحدة";
            this.colUnit.Name = "colUnit";
            this.colUnit.ReadOnly = true;
            // 
            // numeric style
            // 
            numStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            numStyle.Format = "N2";
            // 
            // colQuantity
            // 
            this.colQuantity.DefaultCellStyle = numStyle;
            this.colQuantity.FillWeight = 60F;
            this.colQuantity.HeaderText = "الكمية";
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.ReadOnly = true;
            // 
            // colUnitPrice
            // 
            this.colUnitPrice.DefaultCellStyle = numStyle;
            this.colUnitPrice.FillWeight = 65F;
            this.colUnitPrice.HeaderText = "السعر";
            this.colUnitPrice.Name = "colUnitPrice";
            this.colUnitPrice.ReadOnly = true;
            // 
            // colTotalAmount
            // 
            this.colTotalAmount.DefaultCellStyle = numStyle;
            this.colTotalAmount.FillWeight = 75F;
            this.colTotalAmount.HeaderText = "الإجمالي";
            this.colTotalAmount.Name = "colTotalAmount";
            this.colTotalAmount.ReadOnly = true;
            // 
            // colFarmerCommission
            // 
            this.colFarmerCommission.DefaultCellStyle = numStyle;
            this.colFarmerCommission.FillWeight = 70F;
            this.colFarmerCommission.HeaderText = "وكالة الرعوي";
            this.colFarmerCommission.Name = "colFarmerCommission";
            this.colFarmerCommission.ReadOnly = true;
            // 
            // colHandlingFee
            // 
            this.colHandlingFee.DefaultCellStyle = numStyle;
            this.colHandlingFee.FillWeight = 70F;
            this.colHandlingFee.HeaderText = "خصم إضافي";
            this.colHandlingFee.Name = "colHandlingFee";
            this.colHandlingFee.ReadOnly = true;
            // 
            // colNetToFarmer
            // 
            this.colNetToFarmer.DefaultCellStyle = numStyle;
            this.colNetToFarmer.FillWeight = 75F;
            this.colNetToFarmer.HeaderText = "صافي المزارع";
            this.colNetToFarmer.Name = "colNetToFarmer";
            this.colNetToFarmer.ReadOnly = true;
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
            this.grpTotals.Text = "إجماليات فاتورة المشتري (وكالة المشتري والرسوم تُضاف فوق الإجمالي)";
            // 
            // tlpTotals
            // 
            this.tlpTotals.ColumnCount = 8;
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 118F));
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 118F));
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTotals.Controls.Add(this.lblTotalAmount, 0, 0);
            this.tlpTotals.Controls.Add(this.txtTotalAmount, 1, 0);
            this.tlpTotals.Controls.Add(this.lblBuyerFee, 2, 0);
            this.tlpTotals.Controls.Add(this.numBuyerFee, 3, 0);
            this.tlpTotals.Controls.Add(this.lblExtraCharges, 4, 0);
            this.tlpTotals.Controls.Add(this.numExtraCharges, 5, 0);
            this.tlpTotals.Controls.Add(this.lblFinalNet, 6, 0);
            this.tlpTotals.Controls.Add(this.txtFinalNetAmount, 7, 0);
            this.tlpTotals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTotals.RowCount = 1;
            this.tlpTotals.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTotals.TabIndex = 0;
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Text = "إجمالي السطور:";
            this.lblTotalAmount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTotalAmount
            // 
            this.txtTotalAmount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTotalAmount.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.txtTotalAmount.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.ReadOnly = true;
            this.txtTotalAmount.Text = "0.00";
            this.txtTotalAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblBuyerFee
            // 
            this.lblBuyerFee.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBuyerFee.Name = "lblBuyerFee";
            this.lblBuyerFee.Text = "وكالة المشتري:";
            this.lblBuyerFee.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numBuyerFee
            // 
            this.numBuyerFee.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.numBuyerFee.DecimalPlaces = 2;
            this.numBuyerFee.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.numBuyerFee.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            this.numBuyerFee.Name = "numBuyerFee";
            this.numBuyerFee.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblExtraCharges
            // 
            this.lblExtraCharges.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblExtraCharges.Name = "lblExtraCharges";
            this.lblExtraCharges.Text = "رسوم إضافية:";
            this.lblExtraCharges.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numExtraCharges
            // 
            this.numExtraCharges.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.numExtraCharges.DecimalPlaces = 2;
            this.numExtraCharges.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.numExtraCharges.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            this.numExtraCharges.Name = "numExtraCharges";
            this.numExtraCharges.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblFinalNet
            // 
            this.lblFinalNet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFinalNet.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.lblFinalNet.Name = "lblFinalNet";
            this.lblFinalNet.Text = "الصافي على المشتري:";
            this.lblFinalNet.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtFinalNetAmount
            // 
            this.txtFinalNetAmount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFinalNetAmount.BackColor = System.Drawing.Color.FromArgb(236, 253, 245);
            this.txtFinalNetAmount.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtFinalNetAmount.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.txtFinalNetAmount.Name = "txtFinalNetAmount";
            this.txtFinalNetAmount.ReadOnly = true;
            this.txtFinalNetAmount.Text = "0.00";
            this.txtFinalNetAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // AuctionSalesDetails
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1260, 720);
            this.Controls.Add(this.tlpRoot);
            this.MinimumSize = new System.Drawing.Size(1060, 620);
            this.Name = "AuctionSalesDetails";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تجميع الحراجات (فواتير المشترين) - إدارة الوكيل الوسيط";
            this.tlpRoot.ResumeLayout(false);
            this.grpHeader.ResumeLayout(false);
            this.tlpHeader.ResumeLayout(false);
            this.tlpHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailable)).EndInit();
            this.grpTotals.ResumeLayout(false);
            this.tlpTotals.ResumeLayout(false);
            this.tlpTotals.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBuyerFee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numExtraCharges)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private AlRowad_ERP.UI.Controls.AlRowadToolBar alRowadToolBar;
        private System.Windows.Forms.GroupBox grpHeader;
        private System.Windows.Forms.TableLayoutPanel tlpHeader;
        private System.Windows.Forms.Label lblInvoiceCode;
        private System.Windows.Forms.TextBox txtInvoiceCode;
        private System.Windows.Forms.Label lblInvoiceDate;
        private System.Windows.Forms.DateTimePicker dtpInvoiceDate;
        private System.Windows.Forms.Label lblJournalInfo;
        private System.Windows.Forms.Label lblBuyer;
        private System.Windows.Forms.ComboBox cmbBuyer;
        private System.Windows.Forms.CheckBox chkShowAllCustomers;
        private System.Windows.Forms.Button btnLoadUnbilled;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblModeWarning;
        private System.Windows.Forms.DataGridView dgvAvailable;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colSelect;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetailId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReceiptCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReceiptDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSettled;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFarmer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnitPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotalAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFarmerCommission;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHandlingFee;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNetToFarmer;
        private System.Windows.Forms.GroupBox grpTotals;
        private System.Windows.Forms.TableLayoutPanel tlpTotals;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.TextBox txtTotalAmount;
        private System.Windows.Forms.Label lblBuyerFee;
        private System.Windows.Forms.NumericUpDown numBuyerFee;
        private System.Windows.Forms.Label lblExtraCharges;
        private System.Windows.Forms.NumericUpDown numExtraCharges;
        private System.Windows.Forms.Label lblFinalNet;
        private System.Windows.Forms.TextBox txtFinalNetAmount;
    }
}
