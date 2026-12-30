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

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle numStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblGroupBy = new System.Windows.Forms.Label();
            this.cmbGroupBy = new System.Windows.Forms.ComboBox();
            this.lblStatusFilter = new System.Windows.Forms.Label();
            this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
            this.chkUseDateFilter = new System.Windows.Forms.CheckBox();
            this.dtpFromDate = new AlRowad_ERP.UI.Controls.AlRowadDateTextBox();
            this.lblToDate = new System.Windows.Forms.Label();
            this.dtpToDate = new AlRowad_ERP.UI.Controls.AlRowadDateTextBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblFarmerFilter = new System.Windows.Forms.Label();
            this.cmbFarmerFilter = new System.Windows.Forms.ComboBox();
            this.lblItemFilter = new System.Windows.Forms.Label();
            this.cmbItemFilter = new System.Windows.Forms.ComboBox();
            this.chkHideInvoiced = new System.Windows.Forms.CheckBox();
            this.btnOpenEvaluation = new System.Windows.Forms.Button();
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
            this.lblGroupBy.Location = new System.Drawing.Point(14, 16);
            this.lblGroupBy.Name = "lblGroupBy";
            this.lblGroupBy.Size = new System.Drawing.Size(115, 32);
            this.lblGroupBy.TabIndex = 0;
            this.lblGroupBy.Text = "ترتيب التجميع:";
            this.lblGroupBy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbGroupBy
            // 
            this.cmbGroupBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGroupBy.FormattingEnabled = true;
            this.cmbGroupBy.Location = new System.Drawing.Point(134, 16);
            this.cmbGroupBy.Name = "cmbGroupBy";
            this.cmbGroupBy.Size = new System.Drawing.Size(250, 32);
            this.cmbGroupBy.TabIndex = 1;
            // 
            // lblStatusFilter
            // 
            this.lblStatusFilter.Location = new System.Drawing.Point(398, 16);
            this.lblStatusFilter.Name = "lblStatusFilter";
            this.lblStatusFilter.Size = new System.Drawing.Size(68, 32);
            this.lblStatusFilter.TabIndex = 2;
            this.lblStatusFilter.Text = "الحالة:";
            this.lblStatusFilter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbStatusFilter
            // 
            this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatusFilter.FormattingEnabled = true;
            this.cmbStatusFilter.Location = new System.Drawing.Point(470, 16);
            this.cmbStatusFilter.Name = "cmbStatusFilter";
            this.cmbStatusFilter.Size = new System.Drawing.Size(205, 32);
            this.cmbStatusFilter.TabIndex = 3;
            // 
            // chkUseDateFilter
            // 
            this.chkUseDateFilter.Location = new System.Drawing.Point(688, 16);
            this.chkUseDateFilter.Name = "chkUseDateFilter";
            this.chkUseDateFilter.Size = new System.Drawing.Size(115, 32);
            this.chkUseDateFilter.TabIndex = 4;
            this.chkUseDateFilter.Text = "تصفية تاريخ:";
            this.chkUseDateFilter.UseVisualStyleBackColor = true;
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.Location = new System.Drawing.Point(808, 16);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(130, 32);
            this.dtpFromDate.TabIndex = 5;
            this.dtpFromDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblToDate
            // 
            this.lblToDate.Location = new System.Drawing.Point(942, 16);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(30, 32);
            this.lblToDate.TabIndex = 6;
            this.lblToDate.Text = "إلى";
            this.lblToDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dtpToDate
            // 
            this.dtpToDate.Location = new System.Drawing.Point(976, 16);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(130, 32);
            this.dtpToDate.TabIndex = 7;
            this.dtpToDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(1116, 14);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 36);
            this.btnRefresh.TabIndex = 8;
            this.btnRefresh.Text = "تحديث";
            this.btnRefresh.UseVisualStyleBackColor = false;
            // 
            // lblFarmerFilter
            // 
            this.lblFarmerFilter.Location = new System.Drawing.Point(14, 60);
            this.lblFarmerFilter.Name = "lblFarmerFilter";
            this.lblFarmerFilter.Size = new System.Drawing.Size(75, 32);
            this.lblFarmerFilter.TabIndex = 9;
            this.lblFarmerFilter.Text = "المزارع:";
            this.lblFarmerFilter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbFarmerFilter
            // 
            this.cmbFarmerFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFarmerFilter.FormattingEnabled = true;
            this.cmbFarmerFilter.Location = new System.Drawing.Point(94, 60);
            this.cmbFarmerFilter.Name = "cmbFarmerFilter";
            this.cmbFarmerFilter.Size = new System.Drawing.Size(290, 32);
            this.cmbFarmerFilter.TabIndex = 10;
            // 
            // lblItemFilter
            // 
            this.lblItemFilter.Location = new System.Drawing.Point(398, 60);
            this.lblItemFilter.Name = "lblItemFilter";
            this.lblItemFilter.Size = new System.Drawing.Size(68, 32);
            this.lblItemFilter.TabIndex = 11;
            this.lblItemFilter.Text = "الصنف:";
            this.lblItemFilter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbItemFilter
            // 
            this.cmbItemFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbItemFilter.FormattingEnabled = true;
            this.cmbItemFilter.Location = new System.Drawing.Point(470, 60);
            this.cmbItemFilter.Name = "cmbItemFilter";
            this.cmbItemFilter.Size = new System.Drawing.Size(240, 32);
            this.cmbItemFilter.TabIndex = 12;
            // 
            // chkHideInvoiced
            // 
            this.chkHideInvoiced.Location = new System.Drawing.Point(726, 60);
            this.chkHideInvoiced.Name = "chkHideInvoiced";
            this.chkHideInvoiced.Size = new System.Drawing.Size(225, 32);
            this.chkHideInvoiced.TabIndex = 13;
            this.chkHideInvoiced.Text = "إخفاء السطور المفوترة للمزارع";
            this.chkHideInvoiced.UseVisualStyleBackColor = true;
            // 
            // btnOpenEvaluation
            // 
            this.btnOpenEvaluation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOpenEvaluation.BackColor = System.Drawing.Color.FromArgb(25, 118, 210);
            this.btnOpenEvaluation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenEvaluation.ForeColor = System.Drawing.Color.White;
            this.btnOpenEvaluation.Location = new System.Drawing.Point(966, 58);
            this.btnOpenEvaluation.Name = "btnOpenEvaluation";
            this.btnOpenEvaluation.Size = new System.Drawing.Size(260, 36);
            this.btnOpenEvaluation.TabIndex = 14;
            this.btnOpenEvaluation.Text = "فتح الحمولة في التقييم الفعلي";
            this.btnOpenEvaluation.UseVisualStyleBackColor = false;
            // 
            // dgvAssistant
            // 
            this.dgvAssistant.AllowUserToAddRows = false;
            this.dgvAssistant.AllowUserToDeleteRows = false;
            this.dgvAssistant.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAssistant.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAssistant.BackgroundColor = System.Drawing.Color.White;
            this.dgvAssistant.ColumnHeadersHeight = 40;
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
            this.dgvAssistant.Location = new System.Drawing.Point(14, 104);
            this.dgvAssistant.Name = "dgvAssistant";
            this.dgvAssistant.ReadOnly = true;
            this.dgvAssistant.RowHeadersVisible = false;
            this.dgvAssistant.RowTemplate.Height = 32;
            this.dgvAssistant.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAssistant.Size = new System.Drawing.Size(1212, 550);
            this.dgvAssistant.TabIndex = 15;
            // 
            // colShipmentId
            // 
            this.colShipmentId.HeaderText = "ID";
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
            numStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            numStyle.Format = "N2";
            this.colQuantity.DefaultCellStyle = numStyle;
            this.colQuantity.FillWeight = 66F;
            this.colQuantity.HeaderText = "الكمية";
            this.colQuantity.MinimumWidth = 56;
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.ReadOnly = true;
            // 
            // colEstPrice
            // 
            this.colEstPrice.DefaultCellStyle = numStyle;
            this.colEstPrice.FillWeight = 75F;
            this.colEstPrice.HeaderText = "سعر تقديري";
            this.colEstPrice.MinimumWidth = 64;
            this.colEstPrice.Name = "colEstPrice";
            this.colEstPrice.ReadOnly = true;
            // 
            // colEstTotal
            // 
            this.colEstTotal.DefaultCellStyle = numStyle;
            this.colEstTotal.FillWeight = 86F;
            this.colEstTotal.HeaderText = "إجمالي تقديري";
            this.colEstTotal.MinimumWidth = 72;
            this.colEstTotal.Name = "colEstTotal";
            this.colEstTotal.ReadOnly = true;
            // 
            // colActPrice
            // 
            this.colActPrice.DefaultCellStyle = numStyle;
            this.colActPrice.FillWeight = 75F;
            this.colActPrice.HeaderText = "سعر فعلي";
            this.colActPrice.MinimumWidth = 64;
            this.colActPrice.Name = "colActPrice";
            this.colActPrice.ReadOnly = true;
            // 
            // colActTotal
            // 
            this.colActTotal.DefaultCellStyle = numStyle;
            this.colActTotal.FillWeight = 86F;
            this.colActTotal.HeaderText = "إجمالي فعلي";
            this.colActTotal.MinimumWidth = 72;
            this.colActTotal.Name = "colActTotal";
            this.colActTotal.ReadOnly = true;
            // 
            // colNetAmount
            // 
            this.colNetAmount.DefaultCellStyle = numStyle;
            this.colNetAmount.FillWeight = 88F;
            this.colNetAmount.HeaderText = "صافي المزارع";
            this.colNetAmount.MinimumWidth = 74;
            this.colNetAmount.Name = "colNetAmount";
            this.colNetAmount.ReadOnly = true;
            // 
            // colInvoicedStatus
            // 
            this.colInvoicedStatus.FillWeight = 72F;
            this.colInvoicedStatus.HeaderText = "الفوترة";
            this.colInvoicedStatus.MinimumWidth = 60;
            this.colInvoicedStatus.Name = "colInvoicedStatus";
            this.colInvoicedStatus.ReadOnly = true;
            // 
            // lblGrandSummary
            // 
            this.lblGrandSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblGrandSummary.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblGrandSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblGrandSummary.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGrandSummary.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.lblGrandSummary.Location = new System.Drawing.Point(14, 668);
            this.lblGrandSummary.Name = "lblGrandSummary";
            this.lblGrandSummary.Size = new System.Drawing.Size(1212, 36);
            this.lblGrandSummary.TabIndex = 16;
            this.lblGrandSummary.Text = "الإجمالي العام: 0 سطر";
            this.lblGrandSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ShipmentEvaluationAssistantForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1240, 720);
            this.Controls.Add(this.lblGroupBy);
            this.Controls.Add(this.cmbGroupBy);
            this.Controls.Add(this.lblStatusFilter);
            this.Controls.Add(this.cmbStatusFilter);
            this.Controls.Add(this.chkUseDateFilter);
            this.Controls.Add(this.dtpFromDate);
            this.Controls.Add(this.lblToDate);
            this.Controls.Add(this.dtpToDate);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblFarmerFilter);
            this.Controls.Add(this.cmbFarmerFilter);
            this.Controls.Add(this.lblItemFilter);
            this.Controls.Add(this.cmbItemFilter);
            this.Controls.Add(this.chkHideInvoiced);
            this.Controls.Add(this.btnOpenEvaluation);
            this.Controls.Add(this.dgvAssistant);
            this.Controls.Add(this.lblGrandSummary);
            this.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.Name = "ShipmentEvaluationAssistantForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "مساعد التقييم الفعلي - إدارة الوكيل المسوّق";
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssistant)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblGroupBy;
        private System.Windows.Forms.ComboBox cmbGroupBy;
        private System.Windows.Forms.Label lblStatusFilter;
        private System.Windows.Forms.ComboBox cmbStatusFilter;
        private System.Windows.Forms.CheckBox chkUseDateFilter;
        private AlRowad_ERP.UI.Controls.AlRowadDateTextBox dtpFromDate;
        private System.Windows.Forms.Label lblToDate;
        private AlRowad_ERP.UI.Controls.AlRowadDateTextBox dtpToDate;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblFarmerFilter;
        private System.Windows.Forms.ComboBox cmbFarmerFilter;
        private System.Windows.Forms.Label lblItemFilter;
        private System.Windows.Forms.ComboBox cmbItemFilter;
        private System.Windows.Forms.CheckBox chkHideInvoiced;
        private System.Windows.Forms.Button btnOpenEvaluation;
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
