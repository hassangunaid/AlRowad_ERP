namespace AlRowad_ERP.Forms
{
    partial class ShipmentEvaluationAssistantForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblGroupBy = new System.Windows.Forms.Label();
            this.cmbGroup1 = new System.Windows.Forms.ComboBox();
            this.cmbGroup2 = new System.Windows.Forms.ComboBox();
            this.cmbGroup3 = new System.Windows.Forms.ComboBox();
            this.cmbGroup4 = new System.Windows.Forms.ComboBox();
            this.chkHideInvoiced = new System.Windows.Forms.CheckBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblSortBy = new System.Windows.Forms.Label();
            this.cmbSort1 = new System.Windows.Forms.ComboBox();
            this.cmbSort2 = new System.Windows.Forms.ComboBox();
            this.cmbSort3 = new System.Windows.Forms.ComboBox();
            this.cmbSort4 = new System.Windows.Forms.ComboBox();
            this.cmbSortDir = new System.Windows.Forms.ComboBox();
            this.btnOpenEvaluation = new System.Windows.Forms.Button();
            this.btnPrintReport = new System.Windows.Forms.Button();
            this.lblStatusFilter = new System.Windows.Forms.Label();
            this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.lblFarmerFilter = new System.Windows.Forms.Label();
            this.cmbFarmerFilter = new System.Windows.Forms.ComboBox();
            this.lblItemFilter = new System.Windows.Forms.Label();
            this.cmbItemFilter = new System.Windows.Forms.ComboBox();
            this.chkUseDateFilter = new System.Windows.Forms.CheckBox();
            this.dtpFromDate = new AlRowad_ERP.UI.Controls.AlRowadDateTextBox();
            this.lblToDate = new System.Windows.Forms.Label();
            this.dtpToDate = new AlRowad_ERP.UI.Controls.AlRowadDateTextBox();
            this.dgvAssistant = new AlRowad_ERP.UI.Controls.AlRowadDataGridView();
            this.colShipmentId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colShipmentCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReceiptDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFarmerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnitName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatusName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNetAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colInvoicedStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblGrandSummary = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssistant)).BeginInit();
            this.SuspendLayout();
            // 
            // lblGroupBy
            // 
            this.lblGroupBy.Location = new System.Drawing.Point(49, 17);
            this.lblGroupBy.Name = "lblGroupBy";
            this.lblGroupBy.Size = new System.Drawing.Size(92, 24);
            this.lblGroupBy.TabIndex = 0;
            this.lblGroupBy.Text = "التجميع بحسب:";
            this.lblGroupBy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbGroup1
            // 
            this.cmbGroup1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGroup1.Location = new System.Drawing.Point(145, 15);
            this.cmbGroup1.Name = "cmbGroup1";
            this.cmbGroup1.Size = new System.Drawing.Size(185, 33);
            this.cmbGroup1.TabIndex = 1;
            // 
            // cmbGroup2
            // 
            this.cmbGroup2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGroup2.Location = new System.Drawing.Point(338, 15);
            this.cmbGroup2.Name = "cmbGroup2";
            this.cmbGroup2.Size = new System.Drawing.Size(185, 33);
            this.cmbGroup2.TabIndex = 2;
            // 
            // cmbGroup3
            // 
            this.cmbGroup3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGroup3.Location = new System.Drawing.Point(531, 15);
            this.cmbGroup3.Name = "cmbGroup3";
            this.cmbGroup3.Size = new System.Drawing.Size(185, 33);
            this.cmbGroup3.TabIndex = 3;
            // 
            // cmbGroup4
            // 
            this.cmbGroup4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGroup4.Location = new System.Drawing.Point(724, 15);
            this.cmbGroup4.Name = "cmbGroup4";
            this.cmbGroup4.Size = new System.Drawing.Size(185, 33);
            this.cmbGroup4.TabIndex = 4;
            // 
            // chkHideInvoiced
            // 
            this.chkHideInvoiced.Location = new System.Drawing.Point(1207, 14);
            this.chkHideInvoiced.Name = "chkHideInvoiced";
            this.chkHideInvoiced.Size = new System.Drawing.Size(165, 27);
            this.chkHideInvoiced.TabIndex = 5;
            this.chkHideInvoiced.Text = "إخفاء المفوترة فقط";
            this.chkHideInvoiced.UseVisualStyleBackColor = true;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(118)))), ((int)(((byte)(210)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(1378, 9);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(108, 34);
            this.btnRefresh.TabIndex = 6;
            this.btnRefresh.Text = "تحديث";
            this.btnRefresh.UseVisualStyleBackColor = false;
            // 
            // lblSortBy
            // 
            this.lblSortBy.Location = new System.Drawing.Point(49, 61);
            this.lblSortBy.Name = "lblSortBy";
            this.lblSortBy.Size = new System.Drawing.Size(92, 24);
            this.lblSortBy.TabIndex = 7;
            this.lblSortBy.Text = "الترتيب حسب:";
            this.lblSortBy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbSort1
            // 
            this.cmbSort1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSort1.Location = new System.Drawing.Point(145, 59);
            this.cmbSort1.Name = "cmbSort1";
            this.cmbSort1.Size = new System.Drawing.Size(165, 33);
            this.cmbSort1.TabIndex = 8;
            // 
            // cmbSort2
            // 
            this.cmbSort2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSort2.Location = new System.Drawing.Point(318, 59);
            this.cmbSort2.Name = "cmbSort2";
            this.cmbSort2.Size = new System.Drawing.Size(165, 33);
            this.cmbSort2.TabIndex = 9;
            // 
            // cmbSort3
            // 
            this.cmbSort3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSort3.Location = new System.Drawing.Point(491, 59);
            this.cmbSort3.Name = "cmbSort3";
            this.cmbSort3.Size = new System.Drawing.Size(165, 33);
            this.cmbSort3.TabIndex = 10;
            // 
            // cmbSort4
            // 
            this.cmbSort4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSort4.Location = new System.Drawing.Point(664, 59);
            this.cmbSort4.Name = "cmbSort4";
            this.cmbSort4.Size = new System.Drawing.Size(165, 33);
            this.cmbSort4.TabIndex = 11;
            // 
            // cmbSortDir
            // 
            this.cmbSortDir.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSortDir.Location = new System.Drawing.Point(837, 59);
            this.cmbSortDir.Name = "cmbSortDir";
            this.cmbSortDir.Size = new System.Drawing.Size(130, 33);
            this.cmbSortDir.TabIndex = 12;
            // 
            // btnOpenEvaluation
            // 
            this.btnOpenEvaluation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpenEvaluation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.btnOpenEvaluation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenEvaluation.ForeColor = System.Drawing.Color.White;
            this.btnOpenEvaluation.Location = new System.Drawing.Point(1264, 43);
            this.btnOpenEvaluation.Name = "btnOpenEvaluation";
            this.btnOpenEvaluation.Size = new System.Drawing.Size(112, 34);
            this.btnOpenEvaluation.TabIndex = 13;
            this.btnOpenEvaluation.Text = "فتح التقييم";
            this.btnOpenEvaluation.UseVisualStyleBackColor = false;
            // 
            // btnPrintReport
            // 
            this.btnPrintReport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrintReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.btnPrintReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintReport.ForeColor = System.Drawing.Color.White;
            this.btnPrintReport.Location = new System.Drawing.Point(1382, 43);
            this.btnPrintReport.Name = "btnPrintReport";
            this.btnPrintReport.Size = new System.Drawing.Size(104, 34);
            this.btnPrintReport.TabIndex = 14;
            this.btnPrintReport.Text = "طباعة التقرير";
            this.btnPrintReport.UseVisualStyleBackColor = false;
            // 
            // lblStatusFilter
            // 
            this.lblStatusFilter.Location = new System.Drawing.Point(245, 115);
            this.lblStatusFilter.Name = "lblStatusFilter";
            this.lblStatusFilter.Size = new System.Drawing.Size(50, 24);
            this.lblStatusFilter.TabIndex = 14;
            this.lblStatusFilter.Text = "الحالة:";
            this.lblStatusFilter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbStatusFilter
            // 
            this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusFilter.Location = new System.Drawing.Point(303, 111);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(169, 33);
            this.cmbStatusFilter.TabIndex = 15;
            // 
            // lblFarmerFilter
            // 
            this.lblFarmerFilter.Location = new System.Drawing.Point(478, 108);
            this.lblFarmerFilter.Name = "lblFarmerFilter";
            this.lblFarmerFilter.Size = new System.Drawing.Size(83, 34);
            this.lblFarmerFilter.TabIndex = 16;
            this.lblFarmerFilter.Text = "المزارع:";
            this.lblFarmerFilter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbFarmerFilter
            // 
            this.cmbFarmerFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFarmerFilter.Location = new System.Drawing.Point(567, 111);
            this.cmbFarmerFilter.Name = "cmbFarmerFilter";
            this.cmbFarmerFilter.Size = new System.Drawing.Size(200, 33);
            this.cmbFarmerFilter.TabIndex = 17;
            // 
            // lblItemFilter
            // 
            this.lblItemFilter.Location = new System.Drawing.Point(773, 108);
            this.lblItemFilter.Name = "lblItemFilter";
            this.lblItemFilter.Size = new System.Drawing.Size(66, 36);
            this.lblItemFilter.TabIndex = 18;
            this.lblItemFilter.Text = "الصنف:";
            this.lblItemFilter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbItemFilter
            // 
            this.cmbItemFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbItemFilter.Location = new System.Drawing.Point(845, 108);
            this.cmbItemFilter.Name = "cmbItemFilter";
            this.cmbItemFilter.Size = new System.Drawing.Size(185, 33);
            this.cmbItemFilter.TabIndex = 19;
            // 
            // chkUseDateFilter
            // 
            this.chkUseDateFilter.Location = new System.Drawing.Point(1046, 113);
            this.chkUseDateFilter.Name = "chkUseDateFilter";
            this.chkUseDateFilter.Size = new System.Drawing.Size(90, 29);
            this.chkUseDateFilter.TabIndex = 20;
            this.chkUseDateFilter.Text = "من تاريخ:";
            this.chkUseDateFilter.UseVisualStyleBackColor = true;
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.DateValue = new System.DateTime(2026, 12, 31, 0, 0, 0, 0);
            this.dtpFromDate.Location = new System.Drawing.Point(1142, 111);
            this.dtpFromDate.MaxLength = 10;
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(145, 30);
            this.dtpFromDate.TabIndex = 21;
            this.dtpFromDate.Text = "31/12/2026";
            this.dtpFromDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblToDate
            // 
            this.lblToDate.Location = new System.Drawing.Point(1293, 113);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(39, 26);
            this.lblToDate.TabIndex = 22;
            this.lblToDate.Text = "إلى:";
            this.lblToDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpToDate
            // 
            this.dtpToDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpToDate.DateValue = new System.DateTime(2026, 12, 31, 0, 0, 0, 0);
            this.dtpToDate.Location = new System.Drawing.Point(1338, 111);
            this.dtpToDate.MaxLength = 10;
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(148, 30);
            this.dtpToDate.TabIndex = 23;
            this.dtpToDate.Text = "31/12/2026";
            this.dtpToDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // dgvAssistant
            // 
            this.dgvAssistant.AllowUserToAddRows = false;
            this.dgvAssistant.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.dgvAssistant.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvAssistant.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAssistant.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAssistant.BackgroundColor = System.Drawing.Color.White;
            this.dgvAssistant.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvAssistant.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            this.dgvAssistant.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.DarkBlue;
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAssistant.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvAssistant.ColumnHeadersHeight = 32;
            this.dgvAssistant.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvAssistant.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colShipmentId,
            this.colShipmentCode,
            this.colReceiptDate,
            this.colFarmerName,
            this.colItemName,
            this.colUnitName,
            this.colStatusName,
            this.colQuantity,
            this.colEstPrice,
            this.colEstTotal,
            this.colActPrice,
            this.colActTotal,
            this.colNetAmount,
            this.colInvoicedStatus});
            this.dgvAssistant.EnableHeadersVisualStyles = false;
            this.dgvAssistant.Location = new System.Drawing.Point(14, 154);
            this.dgvAssistant.MultiSelect = false;
            this.dgvAssistant.Name = "dgvAssistant";
            this.dgvAssistant.ReadOnly = true;
            this.dgvAssistant.RowHeadersVisible = false;
            this.dgvAssistant.RowHeadersWidth = 62;
            this.dgvAssistant.RowTemplate.Height = 26;
            this.dgvAssistant.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAssistant.Size = new System.Drawing.Size(1472, 524);
            this.dgvAssistant.TabIndex = 24;
            // 
            // colShipmentId
            // 
            this.colShipmentId.HeaderText = "ID";
            this.colShipmentId.MinimumWidth = 8;
            this.colShipmentId.Name = "colShipmentId";
            this.colShipmentId.ReadOnly = true;
            this.colShipmentId.Visible = false;
            // 
            // colShipmentCode
            // 
            this.colShipmentCode.FillWeight = 75F;
            this.colShipmentCode.HeaderText = "رقم الحمولة";
            this.colShipmentCode.MinimumWidth = 68;
            this.colShipmentCode.Name = "colShipmentCode";
            this.colShipmentCode.ReadOnly = true;
            // 
            // colReceiptDate
            // 
            this.colReceiptDate.FillWeight = 82F;
            this.colReceiptDate.HeaderText = "التاريخ";
            this.colReceiptDate.MinimumWidth = 72;
            this.colReceiptDate.Name = "colReceiptDate";
            this.colReceiptDate.ReadOnly = true;
            // 
            // colFarmerName
            // 
            this.colFarmerName.FillWeight = 135F;
            this.colFarmerName.HeaderText = "المزارع";
            this.colFarmerName.MinimumWidth = 100;
            this.colFarmerName.Name = "colFarmerName";
            this.colFarmerName.ReadOnly = true;
            // 
            // colItemName
            // 
            this.colItemName.FillWeight = 105F;
            this.colItemName.HeaderText = "الصنف";
            this.colItemName.MinimumWidth = 80;
            this.colItemName.Name = "colItemName";
            this.colItemName.ReadOnly = true;
            // 
            // colUnitName
            // 
            this.colUnitName.FillWeight = 70F;
            this.colUnitName.HeaderText = "الوحدة";
            this.colUnitName.MinimumWidth = 56;
            this.colUnitName.Name = "colUnitName";
            this.colUnitName.ReadOnly = true;
            // 
            // colStatusName
            // 
            this.colStatusName.FillWeight = 95F;
            this.colStatusName.HeaderText = "الحالة";
            this.colStatusName.MinimumWidth = 78;
            this.colStatusName.Name = "colStatusName";
            this.colStatusName.ReadOnly = true;
            // 
            // colQuantity
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Format = "N2";
            this.colQuantity.DefaultCellStyle = dataGridViewCellStyle3;
            this.colQuantity.FillWeight = 75F;
            this.colQuantity.HeaderText = "الكمية";
            this.colQuantity.MinimumWidth = 62;
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.ReadOnly = true;
            // 
            // colEstPrice
            // 
            this.colEstPrice.DefaultCellStyle = dataGridViewCellStyle3;
            this.colEstPrice.FillWeight = 78F;
            this.colEstPrice.HeaderText = "سعر تقديري";
            this.colEstPrice.MinimumWidth = 68;
            this.colEstPrice.Name = "colEstPrice";
            this.colEstPrice.ReadOnly = true;
            // 
            // colEstTotal
            // 
            this.colEstTotal.DefaultCellStyle = dataGridViewCellStyle3;
            this.colEstTotal.FillWeight = 88F;
            this.colEstTotal.HeaderText = "إجمالي تقديري";
            this.colEstTotal.MinimumWidth = 78;
            this.colEstTotal.Name = "colEstTotal";
            this.colEstTotal.ReadOnly = true;
            // 
            // colActPrice
            // 
            this.colActPrice.DefaultCellStyle = dataGridViewCellStyle3;
            this.colActPrice.FillWeight = 78F;
            this.colActPrice.HeaderText = "سعر فعلي";
            this.colActPrice.MinimumWidth = 68;
            this.colActPrice.Name = "colActPrice";
            this.colActPrice.ReadOnly = true;
            // 
            // colActTotal
            // 
            this.colActTotal.DefaultCellStyle = dataGridViewCellStyle3;
            this.colActTotal.FillWeight = 88F;
            this.colActTotal.HeaderText = "إجمالي فعلي";
            this.colActTotal.MinimumWidth = 78;
            this.colActTotal.Name = "colActTotal";
            this.colActTotal.ReadOnly = true;
            // 
            // colNetAmount
            // 
            this.colNetAmount.DefaultCellStyle = dataGridViewCellStyle3;
            this.colNetAmount.FillWeight = 92F;
            this.colNetAmount.HeaderText = "صافي المزارع";
            this.colNetAmount.MinimumWidth = 82;
            this.colNetAmount.Name = "colNetAmount";
            this.colNetAmount.ReadOnly = true;
            // 
            // colInvoicedStatus
            // 
            this.colInvoicedStatus.FillWeight = 72F;
            this.colInvoicedStatus.HeaderText = "الفوترة";
            this.colInvoicedStatus.MinimumWidth = 64;
            this.colInvoicedStatus.Name = "colInvoicedStatus";
            this.colInvoicedStatus.ReadOnly = true;
            // 
            // lblGrandSummary
            // 
            this.lblGrandSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblGrandSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this.lblGrandSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrandSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.lblGrandSummary.Location = new System.Drawing.Point(14, 688);
            this.lblGrandSummary.Name = "lblGrandSummary";
            this.lblGrandSummary.Size = new System.Drawing.Size(1472, 28);
            this.lblGrandSummary.TabIndex = 25;
            this.lblGrandSummary.Text = "الإجمالي العام:";
            this.lblGrandSummary.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ShipmentEvaluationAssistantForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1500, 728);
            this.Controls.Add(this.lblGrandSummary);
            this.Controls.Add(this.dgvAssistant);
            this.Controls.Add(this.dtpToDate);
            this.Controls.Add(this.lblToDate);
            this.Controls.Add(this.dtpFromDate);
            this.Controls.Add(this.chkUseDateFilter);
            this.Controls.Add(this.cmbItemFilter);
            this.Controls.Add(this.lblItemFilter);
            this.Controls.Add(this.cmbFarmerFilter);
            this.Controls.Add(this.lblFarmerFilter);
            this.Controls.Add(this.cmbStatusFilter);
            this.Controls.Add(this.lblStatusFilter);
            this.Controls.Add(this.btnPrintReport);
            this.Controls.Add(this.btnOpenEvaluation);
            this.Controls.Add(this.cmbSortDir);
            this.Controls.Add(this.cmbSort4);
            this.Controls.Add(this.cmbSort3);
            this.Controls.Add(this.cmbSort2);
            this.Controls.Add(this.cmbSort1);
            this.Controls.Add(this.lblSortBy);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.chkHideInvoiced);
            this.Controls.Add(this.cmbGroup4);
            this.Controls.Add(this.cmbGroup3);
            this.Controls.Add(this.cmbGroup2);
            this.Controls.Add(this.cmbGroup1);
            this.Controls.Add(this.lblGroupBy);
            this.MinimumSize = new System.Drawing.Size(1040, 540);
            this.Name = "ShipmentEvaluationAssistantForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "مساعد التقييم الفعلي (التجميع والترتيب المتدرج) - إدارة الوكيل المسوّق";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssistant)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblGroupBy;
        private System.Windows.Forms.ComboBox cmbGroup1;
        private System.Windows.Forms.ComboBox cmbGroup2;
        private System.Windows.Forms.ComboBox cmbGroup3;
        private System.Windows.Forms.ComboBox cmbGroup4;
        private System.Windows.Forms.CheckBox chkHideInvoiced;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblSortBy;
        private System.Windows.Forms.ComboBox cmbSort1;
        private System.Windows.Forms.ComboBox cmbSort2;
        private System.Windows.Forms.ComboBox cmbSort3;
        private System.Windows.Forms.ComboBox cmbSort4;
        private System.Windows.Forms.ComboBox cmbSortDir;
        private System.Windows.Forms.Button btnOpenEvaluation;
        private System.Windows.Forms.Button btnPrintReport;
        private System.Windows.Forms.Label lblStatusFilter;
        private System.Windows.Forms.ComboBox cmbStatusFilter;
        private System.Windows.Forms.Label lblFarmerFilter;
        private System.Windows.Forms.ComboBox cmbFarmerFilter;
        private System.Windows.Forms.Label lblItemFilter;
        private System.Windows.Forms.ComboBox cmbItemFilter;
        private System.Windows.Forms.CheckBox chkUseDateFilter;
        private AlRowad_ERP.UI.Controls.AlRowadDateTextBox dtpFromDate;
        private System.Windows.Forms.Label lblToDate;
        private AlRowad_ERP.UI.Controls.AlRowadDateTextBox dtpToDate;
        private AlRowad_ERP.UI.Controls.AlRowadDataGridView dgvAssistant;
        private System.Windows.Forms.DataGridViewTextBoxColumn colShipmentId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colShipmentCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReceiptDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFarmerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnitName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatusName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNetAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInvoicedStatus;
        private System.Windows.Forms.Label lblGrandSummary;
    }
}
