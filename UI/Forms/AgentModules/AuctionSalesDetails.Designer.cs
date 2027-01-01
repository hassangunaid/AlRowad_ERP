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
            System.Windows.Forms.DataGridViewCellStyle altRowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle numStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.alRowadToolBar = new AlRowad_ERP.UI.Controls.AlRowadToolBar();
            this.lblInvoiceCode = new System.Windows.Forms.Label();
            this.txtInvoiceCode = new System.Windows.Forms.TextBox();
            this.lblInvoiceDate = new System.Windows.Forms.Label();
            this.dtpInvoiceDate = new AlRowad_ERP.UI.Controls.AlRowadDateTextBox();
            this.lblJournalInfo = new System.Windows.Forms.Label();
            this.lblBuyer = new System.Windows.Forms.Label();
            this.txtBuyerId = new System.Windows.Forms.TextBox();
            this.txtBuyerName = new System.Windows.Forms.TextBox();
            this.chkShowAllCustomers = new System.Windows.Forms.CheckBox();
            this.btnLoadUnbilled = new System.Windows.Forms.Button();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblModeWarning = new System.Windows.Forms.Label();
            this.dgvAvailable = new AlRowad_ERP.UI.Controls.AlRowadDataGridView();
            this.Col_Serial = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.txtTotalAmount = new AlRowad_ERP.UI.Controls.AlRowadNumericTextBox();
            this.lblBuyerFee = new System.Windows.Forms.Label();
            this.numBuyerFee = new AlRowad_ERP.UI.Controls.AlRowadNumericTextBox();
            this.lblExtraCharges = new System.Windows.Forms.Label();
            this.numExtraCharges = new AlRowad_ERP.UI.Controls.AlRowadNumericTextBox();
            this.lblFinalNet = new System.Windows.Forms.Label();
            this.txtFinalNetAmount = new AlRowad_ERP.UI.Controls.AlRowadNumericTextBox();
            this.lblCreatedBy = new System.Windows.Forms.Label();
            this.txtCreatedBy = new System.Windows.Forms.TextBox();
            this.lblCreatedAt = new System.Windows.Forms.Label();
            this.txtCreatedAt = new System.Windows.Forms.TextBox();
            this.lblUpdatedBy = new System.Windows.Forms.Label();
            this.txtUpdatedBy = new System.Windows.Forms.TextBox();
            this.lblUpdatedAt = new System.Windows.Forms.Label();
            this.txtUpdatedAt = new System.Windows.Forms.TextBox();
            this.pnlTotalsBar = new System.Windows.Forms.Panel();
            this.pnlAuditBar = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailable)).BeginInit();
            this.pnlTotalsBar.SuspendLayout();
            this.pnlAuditBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // alRowadToolBar
            // 
            this.alRowadToolBar.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.alRowadToolBar.BackColor = System.Drawing.Color.Transparent;
            this.alRowadToolBar.Location = new System.Drawing.Point(98, 6);
            this.alRowadToolBar.Name = "alRowadToolBar";
            this.alRowadToolBar.Size = new System.Drawing.Size(984, 48);
            this.alRowadToolBar.TabIndex = 0;
            // 
            // lblInvoiceCode
            // 
            this.lblInvoiceCode.Location = new System.Drawing.Point(16, 62);
            this.lblInvoiceCode.Name = "lblInvoiceCode";
            this.lblInvoiceCode.Size = new System.Drawing.Size(96, 22);
            this.lblInvoiceCode.TabIndex = 1;
            this.lblInvoiceCode.Text = "رقم الفاتورة:";
            this.lblInvoiceCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtInvoiceCode
            // 
            this.txtInvoiceCode.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.txtInvoiceCode.Location = new System.Drawing.Point(116, 60);
            this.txtInvoiceCode.Name = "txtInvoiceCode";
            this.txtInvoiceCode.ReadOnly = true;
            this.txtInvoiceCode.Size = new System.Drawing.Size(175, 24);
            this.txtInvoiceCode.TabIndex = 2;
            this.txtInvoiceCode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblInvoiceDate
            // 
            this.lblInvoiceDate.Location = new System.Drawing.Point(306, 62);
            this.lblInvoiceDate.Name = "lblInvoiceDate";
            this.lblInvoiceDate.Size = new System.Drawing.Size(70, 22);
            this.lblInvoiceDate.TabIndex = 3;
            this.lblInvoiceDate.Text = "التاريخ:";
            this.lblInvoiceDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpInvoiceDate
            // 
            this.dtpInvoiceDate.DateValue = new System.DateTime(2026, 12, 28, 0, 0, 0, 0);
            this.dtpInvoiceDate.Location = new System.Drawing.Point(380, 60);
            this.dtpInvoiceDate.MaxLength = 10;
            this.dtpInvoiceDate.Name = "dtpInvoiceDate";
            this.dtpInvoiceDate.Size = new System.Drawing.Size(150, 24);
            this.dtpInvoiceDate.TabIndex = 4;
            this.dtpInvoiceDate.Text = "28/12/2026";
            this.dtpInvoiceDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblJournalInfo
            // 
            this.lblJournalInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblJournalInfo.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.lblJournalInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblJournalInfo.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.lblJournalInfo.Location = new System.Drawing.Point(550, 59);
            this.lblJournalInfo.Name = "lblJournalInfo";
            this.lblJournalInfo.Size = new System.Drawing.Size(614, 25);
            this.lblJournalInfo.TabIndex = 5;
            this.lblJournalInfo.Text = "القيد المحاسبي: غير مرتبط بعد";
            this.lblJournalInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblBuyer
            // 
            this.lblBuyer.Location = new System.Drawing.Point(16, 92);
            this.lblBuyer.Name = "lblBuyer";
            this.lblBuyer.Size = new System.Drawing.Size(96, 22);
            this.lblBuyer.TabIndex = 6;
            this.lblBuyer.Text = "المشتري:";
            this.lblBuyer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtBuyerId
            // 
            this.txtBuyerId.Location = new System.Drawing.Point(116, 90);
            this.txtBuyerId.Name = "txtBuyerId";
            this.txtBuyerId.Size = new System.Drawing.Size(100, 24);
            this.txtBuyerId.TabIndex = 7;
            this.txtBuyerId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtBuyerName
            // 
            this.txtBuyerName.Location = new System.Drawing.Point(222, 90);
            this.txtBuyerName.Name = "txtBuyerName";
            this.txtBuyerName.Size = new System.Drawing.Size(260, 24);
            this.txtBuyerName.TabIndex = 7;
            // 
            // chkShowAllCustomers
            // 
            this.chkShowAllCustomers.Location = new System.Drawing.Point(496, 91);
            this.chkShowAllCustomers.Name = "chkShowAllCustomers";
            this.chkShowAllCustomers.Size = new System.Drawing.Size(160, 22);
            this.chkShowAllCustomers.TabIndex = 8;
            this.chkShowAllCustomers.Text = "عرض كل العملاء";
            this.chkShowAllCustomers.UseVisualStyleBackColor = true;
            // 
            // btnLoadUnbilled
            // 
            this.btnLoadUnbilled.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLoadUnbilled.BackColor = System.Drawing.Color.FromArgb(25, 118, 210);
            this.btnLoadUnbilled.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadUnbilled.ForeColor = System.Drawing.Color.White;
            this.btnLoadUnbilled.Location = new System.Drawing.Point(672, 89);
            this.btnLoadUnbilled.Name = "btnLoadUnbilled";
            this.btnLoadUnbilled.Padding = new System.Windows.Forms.Padding(4, 1, 4, 1);
            this.btnLoadUnbilled.Size = new System.Drawing.Size(492, 26);
            this.btnLoadUnbilled.TabIndex = 9;
            this.btnLoadUnbilled.Text = "تحميل السطور غير المفوترة للمشتري";
            this.btnLoadUnbilled.UseVisualStyleBackColor = false;
            // 
            // lblNotes
            // 
            this.lblNotes.Location = new System.Drawing.Point(16, 122);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(96, 22);
            this.lblNotes.TabIndex = 10;
            this.lblNotes.Text = "ملاحظات:";
            this.lblNotes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(116, 120);
            this.txtNotes.MaxLength = 300;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(540, 24);
            this.txtNotes.TabIndex = 11;
            // 
            // lblModeWarning
            // 
            this.lblModeWarning.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblModeWarning.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblModeWarning.Location = new System.Drawing.Point(672, 122);
            this.lblModeWarning.Name = "lblModeWarning";
            this.lblModeWarning.Size = new System.Drawing.Size(492, 22);
            this.lblModeWarning.TabIndex = 12;
            this.lblModeWarning.Text = "ملاحظة: لا يُسمح بخلط سطور مجمّعة ومنفصلة.";
            this.lblModeWarning.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvAvailable
            // 
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(255, 255, 204);
            this.dgvAvailable.AllowUserToAddRows = false;
            this.dgvAvailable.AllowUserToDeleteRows = false;
            this.dgvAvailable.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvAvailable.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAvailable.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAvailable.BackgroundColor = System.Drawing.Color.White;
            this.dgvAvailable.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvAvailable.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            this.dgvAvailable.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            headerStyle.BackColor = System.Drawing.Color.DarkBlue;
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAvailable.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvAvailable.ColumnHeadersHeight = 32;
            this.dgvAvailable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAvailable.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_Serial,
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
            this.dgvAvailable.EnableHeadersVisualStyles = false;
            this.dgvAvailable.Location = new System.Drawing.Point(16, 152);
            this.dgvAvailable.MultiSelect = false;
            this.dgvAvailable.Name = "dgvAvailable";
            this.dgvAvailable.RowHeadersVisible = false;
            this.dgvAvailable.RowTemplate.Height = 25;
            this.dgvAvailable.Size = new System.Drawing.Size(1148, 426);
            this.dgvAvailable.TabIndex = 13;
            // 
            // Col_Serial
            // 
            this.Col_Serial.FillWeight = 30F;
            this.Col_Serial.HeaderText = "▣";
            this.Col_Serial.MinimumWidth = 34;
            this.Col_Serial.Name = "Col_Serial";
            this.Col_Serial.ReadOnly = true;
            // 
            // colSelect
            // 
            this.colSelect.FillWeight = 48F;
            this.colSelect.HeaderText = "اختيار";
            this.colSelect.MinimumWidth = 48;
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
            this.colReceiptCode.MinimumWidth = 80;
            this.colReceiptCode.Name = "colReceiptCode";
            this.colReceiptCode.ReadOnly = true;
            // 
            // colReceiptDate
            // 
            this.colReceiptDate.FillWeight = 78F;
            this.colReceiptDate.HeaderText = "التاريخ";
            this.colReceiptDate.MinimumWidth = 72;
            this.colReceiptDate.Name = "colReceiptDate";
            this.colReceiptDate.ReadOnly = true;
            // 
            // colMode
            // 
            this.colMode.FillWeight = 68F;
            this.colMode.HeaderText = "النمط";
            this.colMode.MinimumWidth = 60;
            this.colMode.Name = "colMode";
            this.colMode.ReadOnly = true;
            // 
            // colSettled
            // 
            this.colSettled.FillWeight = 78F;
            this.colSettled.HeaderText = "تسوية المزارع";
            this.colSettled.MinimumWidth = 72;
            this.colSettled.Name = "colSettled";
            this.colSettled.ReadOnly = true;
            // 
            // colFarmer
            // 
            this.colFarmer.FillWeight = 110F;
            this.colFarmer.HeaderText = "المزارع";
            this.colFarmer.MinimumWidth = 85;
            this.colFarmer.Name = "colFarmer";
            this.colFarmer.ReadOnly = true;
            // 
            // colItem
            // 
            this.colItem.FillWeight = 90F;
            this.colItem.HeaderText = "الصنف";
            this.colItem.MinimumWidth = 72;
            this.colItem.Name = "colItem";
            this.colItem.ReadOnly = true;
            // 
            // colUnit
            // 
            this.colUnit.FillWeight = 60F;
            this.colUnit.HeaderText = "الوحدة";
            this.colUnit.MinimumWidth = 55;
            this.colUnit.Name = "colUnit";
            this.colUnit.ReadOnly = true;
            // 
            // numStyle
            // 
            numStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            numStyle.Format = "N2";
            // 
            // colQuantity
            // 
            this.colQuantity.DefaultCellStyle = numStyle;
            this.colQuantity.FillWeight = 60F;
            this.colQuantity.HeaderText = "الكمية";
            this.colQuantity.MinimumWidth = 54;
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.ReadOnly = true;
            // 
            // colUnitPrice
            // 
            this.colUnitPrice.DefaultCellStyle = numStyle;
            this.colUnitPrice.FillWeight = 66F;
            this.colUnitPrice.HeaderText = "السعر";
            this.colUnitPrice.MinimumWidth = 58;
            this.colUnitPrice.Name = "colUnitPrice";
            this.colUnitPrice.ReadOnly = true;
            // 
            // colTotalAmount
            // 
            this.colTotalAmount.DefaultCellStyle = numStyle;
            this.colTotalAmount.FillWeight = 76F;
            this.colTotalAmount.HeaderText = "الإجمالي";
            this.colTotalAmount.MinimumWidth = 68;
            this.colTotalAmount.Name = "colTotalAmount";
            this.colTotalAmount.ReadOnly = true;
            // 
            // colFarmerCommission
            // 
            this.colFarmerCommission.DefaultCellStyle = numStyle;
            this.colFarmerCommission.FillWeight = 78F;
            this.colFarmerCommission.HeaderText = "وكالة الرعوي";
            this.colFarmerCommission.MinimumWidth = 72;
            this.colFarmerCommission.Name = "colFarmerCommission";
            this.colFarmerCommission.ReadOnly = true;
            // 
            // colHandlingFee
            // 
            this.colHandlingFee.DefaultCellStyle = numStyle;
            this.colHandlingFee.FillWeight = 78F;
            this.colHandlingFee.HeaderText = "خصم إضافي";
            this.colHandlingFee.MinimumWidth = 70;
            this.colHandlingFee.Name = "colHandlingFee";
            this.colHandlingFee.ReadOnly = true;
            // 
            // colNetToFarmer
            // 
            this.colNetToFarmer.DefaultCellStyle = numStyle;
            this.colNetToFarmer.FillWeight = 80F;
            this.colNetToFarmer.HeaderText = "صافي المزارع";
            this.colNetToFarmer.MinimumWidth = 72;
            this.colNetToFarmer.Name = "colNetToFarmer";
            this.colNetToFarmer.ReadOnly = true;
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalAmount.Location = new System.Drawing.Point(1062, 8);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(102, 22);
            this.lblTotalAmount.TabIndex = 14;
            this.lblTotalAmount.Text = "إجمالي السطور:";
            this.lblTotalAmount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTotalAmount
            // 
            this.txtTotalAmount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTotalAmount.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.txtTotalAmount.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.txtTotalAmount.Location = new System.Drawing.Point(926, 7);
            this.txtTotalAmount.Name = "txtTotalAmount";
            this.txtTotalAmount.ReadOnly = true;
            this.txtTotalAmount.Size = new System.Drawing.Size(132, 24);
            this.txtTotalAmount.TabIndex = 15;
            this.txtTotalAmount.Text = "0.00";
            this.txtTotalAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblBuyerFee
            // 
            this.lblBuyerFee.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBuyerFee.Location = new System.Drawing.Point(812, 8);
            this.lblBuyerFee.Name = "lblBuyerFee";
            this.lblBuyerFee.Size = new System.Drawing.Size(98, 22);
            this.lblBuyerFee.TabIndex = 16;
            this.lblBuyerFee.Text = "وكالة المشتري:";
            this.lblBuyerFee.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numBuyerFee
            // 
            this.numBuyerFee.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numBuyerFee.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.numBuyerFee.Location = new System.Drawing.Point(684, 7);
            this.numBuyerFee.Name = "numBuyerFee";
            this.numBuyerFee.Size = new System.Drawing.Size(124, 24);
            this.numBuyerFee.TabIndex = 17;
            this.numBuyerFee.Text = "0.00";
            this.numBuyerFee.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblExtraCharges
            // 
            this.lblExtraCharges.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblExtraCharges.Location = new System.Drawing.Point(574, 8);
            this.lblExtraCharges.Name = "lblExtraCharges";
            this.lblExtraCharges.Size = new System.Drawing.Size(96, 22);
            this.lblExtraCharges.TabIndex = 18;
            this.lblExtraCharges.Text = "رسوم إضافية:";
            this.lblExtraCharges.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numExtraCharges
            // 
            this.numExtraCharges.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numExtraCharges.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.numExtraCharges.Location = new System.Drawing.Point(446, 7);
            this.numExtraCharges.Name = "numExtraCharges";
            this.numExtraCharges.Size = new System.Drawing.Size(124, 24);
            this.numExtraCharges.TabIndex = 19;
            this.numExtraCharges.Text = "0.00";
            this.numExtraCharges.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblFinalNet
            // 
            this.lblFinalNet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFinalNet.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.lblFinalNet.Location = new System.Drawing.Point(302, 8);
            this.lblFinalNet.Name = "lblFinalNet";
            this.lblFinalNet.Size = new System.Drawing.Size(130, 22);
            this.lblFinalNet.TabIndex = 20;
            this.lblFinalNet.Text = "الصافي على المشتري:";
            this.lblFinalNet.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtFinalNetAmount
            // 
            this.txtFinalNetAmount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtFinalNetAmount.BackColor = System.Drawing.Color.FromArgb(236, 253, 245);
            this.txtFinalNetAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txtFinalNetAmount.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.txtFinalNetAmount.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.txtFinalNetAmount.Location = new System.Drawing.Point(154, 7);
            this.txtFinalNetAmount.Name = "txtFinalNetAmount";
            this.txtFinalNetAmount.ReadOnly = true;
            this.txtFinalNetAmount.Size = new System.Drawing.Size(144, 24);
            this.txtFinalNetAmount.TabIndex = 21;
            this.txtFinalNetAmount.Text = "0.00";
            this.txtFinalNetAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCreatedBy.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblCreatedBy.Location = new System.Drawing.Point(1070, 6);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(94, 22);
            this.lblCreatedBy.TabIndex = 22;
            this.lblCreatedBy.Text = "مدخل السجل:";
            this.lblCreatedBy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCreatedBy
            // 
            this.txtCreatedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCreatedBy.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtCreatedBy.Location = new System.Drawing.Point(802, 5);
            this.txtCreatedBy.Name = "txtCreatedBy";
            this.txtCreatedBy.ReadOnly = true;
            this.txtCreatedBy.Size = new System.Drawing.Size(262, 22);
            this.txtCreatedBy.TabIndex = 23;
            this.txtCreatedBy.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblCreatedAt
            // 
            this.lblCreatedAt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCreatedAt.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblCreatedAt.Location = new System.Drawing.Point(1070, 31);
            this.lblCreatedAt.Name = "lblCreatedAt";
            this.lblCreatedAt.Size = new System.Drawing.Size(94, 22);
            this.lblCreatedAt.TabIndex = 24;
            this.lblCreatedAt.Text = "تاريخ الإدخال:";
            this.lblCreatedAt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCreatedAt
            // 
            this.txtCreatedAt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCreatedAt.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtCreatedAt.Location = new System.Drawing.Point(802, 31);
            this.txtCreatedAt.Name = "txtCreatedAt";
            this.txtCreatedAt.ReadOnly = true;
            this.txtCreatedAt.Size = new System.Drawing.Size(262, 22);
            this.txtCreatedAt.TabIndex = 25;
            this.txtCreatedAt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblUpdatedBy
            // 
            this.lblUpdatedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUpdatedBy.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblUpdatedBy.Location = new System.Drawing.Point(680, 6);
            this.lblUpdatedBy.Name = "lblUpdatedBy";
            this.lblUpdatedBy.Size = new System.Drawing.Size(96, 22);
            this.lblUpdatedBy.TabIndex = 26;
            this.lblUpdatedBy.Text = "معدل السجل:";
            this.lblUpdatedBy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtUpdatedBy
            // 
            this.txtUpdatedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtUpdatedBy.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtUpdatedBy.Location = new System.Drawing.Point(412, 5);
            this.txtUpdatedBy.Name = "txtUpdatedBy";
            this.txtUpdatedBy.ReadOnly = true;
            this.txtUpdatedBy.Size = new System.Drawing.Size(262, 22);
            this.txtUpdatedBy.TabIndex = 27;
            this.txtUpdatedBy.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblUpdatedAt
            // 
            this.lblUpdatedAt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUpdatedAt.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblUpdatedAt.Location = new System.Drawing.Point(680, 31);
            this.lblUpdatedAt.Name = "lblUpdatedAt";
            this.lblUpdatedAt.Size = new System.Drawing.Size(96, 22);
            this.lblUpdatedAt.TabIndex = 28;
            this.lblUpdatedAt.Text = "تاريخ التعديل:";
            this.lblUpdatedAt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtUpdatedAt
            // 
            this.txtUpdatedAt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtUpdatedAt.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtUpdatedAt.Location = new System.Drawing.Point(412, 31);
            this.txtUpdatedAt.Name = "txtUpdatedAt";
            this.txtUpdatedAt.ReadOnly = true;
            this.txtUpdatedAt.Size = new System.Drawing.Size(262, 22);
            this.txtUpdatedAt.TabIndex = 29;
            this.txtUpdatedAt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // pnlTotalsBar
            // 
            this.pnlTotalsBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTotalsBar.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlTotalsBar.Controls.Add(this.txtFinalNetAmount);
            this.pnlTotalsBar.Controls.Add(this.lblFinalNet);
            this.pnlTotalsBar.Controls.Add(this.numExtraCharges);
            this.pnlTotalsBar.Controls.Add(this.lblExtraCharges);
            this.pnlTotalsBar.Controls.Add(this.numBuyerFee);
            this.pnlTotalsBar.Controls.Add(this.lblBuyerFee);
            this.pnlTotalsBar.Controls.Add(this.txtTotalAmount);
            this.pnlTotalsBar.Controls.Add(this.lblTotalAmount);
            this.pnlTotalsBar.Location = new System.Drawing.Point(0, 584);
            this.pnlTotalsBar.Name = "pnlTotalsBar";
            this.pnlTotalsBar.Size = new System.Drawing.Size(1180, 38);
            this.pnlTotalsBar.TabIndex = 14;
            this.pnlTotalsBar.Tag = "ONYX_TOTALS_BAR";
            // 
            // pnlAuditBar
            // 
            this.pnlAuditBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlAuditBar.BackColor = System.Drawing.Color.FromArgb(238, 242, 247);
            this.pnlAuditBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAuditBar.Controls.Add(this.txtUpdatedAt);
            this.pnlAuditBar.Controls.Add(this.lblUpdatedAt);
            this.pnlAuditBar.Controls.Add(this.txtUpdatedBy);
            this.pnlAuditBar.Controls.Add(this.lblUpdatedBy);
            this.pnlAuditBar.Controls.Add(this.txtCreatedAt);
            this.pnlAuditBar.Controls.Add(this.lblCreatedAt);
            this.pnlAuditBar.Controls.Add(this.txtCreatedBy);
            this.pnlAuditBar.Controls.Add(this.lblCreatedBy);
            this.pnlAuditBar.Location = new System.Drawing.Point(0, 622);
            this.pnlAuditBar.Name = "pnlAuditBar";
            this.pnlAuditBar.Size = new System.Drawing.Size(1180, 58);
            this.pnlAuditBar.TabIndex = 15;
            this.pnlAuditBar.Tag = "ONYX_AUDIT_FOOTER";
            // 
            // AuctionSalesDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1180, 680);
            this.Controls.Add(this.pnlAuditBar);
            this.Controls.Add(this.pnlTotalsBar);
            this.Controls.Add(this.dgvAvailable);
            this.Controls.Add(this.lblModeWarning);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.lblNotes);
            this.Controls.Add(this.btnLoadUnbilled);
            this.Controls.Add(this.chkShowAllCustomers);
            this.Controls.Add(this.txtBuyerName);
            this.Controls.Add(this.txtBuyerId);
            this.Controls.Add(this.lblBuyer);
            this.Controls.Add(this.lblJournalInfo);
            this.Controls.Add(this.dtpInvoiceDate);
            this.Controls.Add(this.lblInvoiceDate);
            this.Controls.Add(this.txtInvoiceCode);
            this.Controls.Add(this.lblInvoiceCode);
            this.Controls.Add(this.alRowadToolBar);
            this.MinimumSize = new System.Drawing.Size(1060, 560);
            this.Name = "AuctionSalesDetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تجميع الحراجات (فواتير المشترين) - إدارة الوكيل الوسيط";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailable)).EndInit();
            this.pnlTotalsBar.ResumeLayout(false);
            this.pnlTotalsBar.PerformLayout();
            this.pnlAuditBar.ResumeLayout(false);
            this.pnlAuditBar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private AlRowad_ERP.UI.Controls.AlRowadToolBar alRowadToolBar;
        private System.Windows.Forms.Label lblInvoiceCode;
        private System.Windows.Forms.TextBox txtInvoiceCode;
        private System.Windows.Forms.Label lblInvoiceDate;
        private AlRowad_ERP.UI.Controls.AlRowadDateTextBox dtpInvoiceDate;
        private System.Windows.Forms.Label lblJournalInfo;
        private System.Windows.Forms.Label lblBuyer;
        private System.Windows.Forms.TextBox txtBuyerId;
        private System.Windows.Forms.TextBox txtBuyerName;
        private System.Windows.Forms.CheckBox chkShowAllCustomers;
        private System.Windows.Forms.Button btnLoadUnbilled;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblModeWarning;
        private AlRowad_ERP.UI.Controls.AlRowadDataGridView dgvAvailable;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Serial;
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
        private System.Windows.Forms.Panel pnlTotalsBar;
        private System.Windows.Forms.Panel pnlAuditBar;
        private System.Windows.Forms.Label lblTotalAmount;
        private AlRowad_ERP.UI.Controls.AlRowadNumericTextBox txtTotalAmount;
        private System.Windows.Forms.Label lblBuyerFee;
        private AlRowad_ERP.UI.Controls.AlRowadNumericTextBox numBuyerFee;
        private System.Windows.Forms.Label lblExtraCharges;
        private AlRowad_ERP.UI.Controls.AlRowadNumericTextBox numExtraCharges;
        private System.Windows.Forms.Label lblFinalNet;
        private AlRowad_ERP.UI.Controls.AlRowadNumericTextBox txtFinalNetAmount;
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
