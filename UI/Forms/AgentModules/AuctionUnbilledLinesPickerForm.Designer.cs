namespace AlRowad_ERP.Forms
{
    partial class AuctionUnbilledLinesPickerForm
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
            this.lblFromDate = new System.Windows.Forms.Label();
            this.dtpFromDate = new AlRowad_ERP.UI.Controls.AlRowadDateTextBox();
            this.lblToDate = new System.Windows.Forms.Label();
            this.dtpToDate = new AlRowad_ERP.UI.Controls.AlRowadDateTextBox();
            this.chkUseDateFilter = new System.Windows.Forms.CheckBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblBuyerFilter = new System.Windows.Forms.Label();
            this.cmbBuyerFilter = new System.Windows.Forms.ComboBox();
            this.lblItemFilter = new System.Windows.Forms.Label();
            this.cmbItemFilter = new System.Windows.Forms.ComboBox();
            this.chkShowAllBuyers = new System.Windows.Forms.CheckBox();
            this.chkSelectAll = new System.Windows.Forms.CheckBox();
            this.dgvLines = new AlRowad_ERP.UI.Controls.AlRowadDataGridView();
            this.colSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colDetailId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReceiptCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReceiptDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBuyerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFarmerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnitName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnitPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSummary = new System.Windows.Forms.Label();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLines)).BeginInit();
            this.SuspendLayout();
            // 
            // lblGroupBy
            // 
            this.lblGroupBy.Location = new System.Drawing.Point(16, 16);
            this.lblGroupBy.Name = "lblGroupBy";
            this.lblGroupBy.Size = new System.Drawing.Size(95, 32);
            this.lblGroupBy.TabIndex = 0;
            this.lblGroupBy.Text = "تجميع حسب:";
            this.lblGroupBy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbGroupBy
            // 
            this.cmbGroupBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGroupBy.FormattingEnabled = true;
            this.cmbGroupBy.Location = new System.Drawing.Point(116, 16);
            this.cmbGroupBy.Name = "cmbGroupBy";
            this.cmbGroupBy.Size = new System.Drawing.Size(205, 32);
            this.cmbGroupBy.TabIndex = 1;
            // 
            // lblFromDate
            // 
            this.lblFromDate.Location = new System.Drawing.Point(336, 16);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(85, 32);
            this.lblFromDate.TabIndex = 2;
            this.lblFromDate.Text = "من تاريخ:";
            this.lblFromDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.Location = new System.Drawing.Point(425, 16);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(145, 32);
            this.dtpFromDate.TabIndex = 3;
            this.dtpFromDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblToDate
            // 
            this.lblToDate.Location = new System.Drawing.Point(584, 16);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(85, 32);
            this.lblToDate.TabIndex = 4;
            this.lblToDate.Text = "إلى تاريخ:";
            this.lblToDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpToDate
            // 
            this.dtpToDate.Location = new System.Drawing.Point(673, 16);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(145, 32);
            this.dtpToDate.TabIndex = 5;
            this.dtpToDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // chkUseDateFilter
            // 
            this.chkUseDateFilter.Location = new System.Drawing.Point(832, 16);
            this.chkUseDateFilter.Name = "chkUseDateFilter";
            this.chkUseDateFilter.Size = new System.Drawing.Size(135, 32);
            this.chkUseDateFilter.TabIndex = 6;
            this.chkUseDateFilter.Text = "تفعيل التاريخ";
            this.chkUseDateFilter.UseVisualStyleBackColor = true;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(978, 14);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(126, 36);
            this.btnRefresh.TabIndex = 7;
            this.btnRefresh.Text = "تحديث";
            this.btnRefresh.UseVisualStyleBackColor = false;
            // 
            // lblBuyerFilter
            // 
            this.lblBuyerFilter.Location = new System.Drawing.Point(16, 60);
            this.lblBuyerFilter.Name = "lblBuyerFilter";
            this.lblBuyerFilter.Size = new System.Drawing.Size(95, 32);
            this.lblBuyerFilter.TabIndex = 8;
            this.lblBuyerFilter.Text = "المشتري:";
            this.lblBuyerFilter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbBuyerFilter
            // 
            this.cmbBuyerFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBuyerFilter.FormattingEnabled = true;
            this.cmbBuyerFilter.Location = new System.Drawing.Point(116, 60);
            this.cmbBuyerFilter.Name = "cmbBuyerFilter";
            this.cmbBuyerFilter.Size = new System.Drawing.Size(280, 32);
            this.cmbBuyerFilter.TabIndex = 9;
            // 
            // lblItemFilter
            // 
            this.lblItemFilter.Location = new System.Drawing.Point(410, 60);
            this.lblItemFilter.Name = "lblItemFilter";
            this.lblItemFilter.Size = new System.Drawing.Size(75, 32);
            this.lblItemFilter.TabIndex = 10;
            this.lblItemFilter.Text = "الصنف:";
            this.lblItemFilter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbItemFilter
            // 
            this.cmbItemFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbItemFilter.FormattingEnabled = true;
            this.cmbItemFilter.Location = new System.Drawing.Point(490, 60);
            this.cmbItemFilter.Name = "cmbItemFilter";
            this.cmbItemFilter.Size = new System.Drawing.Size(250, 32);
            this.cmbItemFilter.TabIndex = 11;
            // 
            // chkShowAllBuyers
            // 
            this.chkShowAllBuyers.Location = new System.Drawing.Point(755, 60);
            this.chkShowAllBuyers.Name = "chkShowAllBuyers";
            this.chkShowAllBuyers.Size = new System.Drawing.Size(175, 32);
            this.chkShowAllBuyers.TabIndex = 12;
            this.chkShowAllBuyers.Text = "عرض كل العملاء";
            this.chkShowAllBuyers.UseVisualStyleBackColor = true;
            // 
            // chkSelectAll
            // 
            this.chkSelectAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkSelectAll.Location = new System.Drawing.Point(940, 60);
            this.chkSelectAll.Name = "chkSelectAll";
            this.chkSelectAll.Size = new System.Drawing.Size(164, 32);
            this.chkSelectAll.TabIndex = 13;
            this.chkSelectAll.Text = "تحديد الكل الظاهر";
            this.chkSelectAll.UseVisualStyleBackColor = true;
            // 
            // dgvLines
            // 
            this.dgvLines.AllowUserToAddRows = false;
            this.dgvLines.AllowUserToDeleteRows = false;
            this.dgvLines.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLines.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLines.BackgroundColor = System.Drawing.Color.White;
            this.dgvLines.ColumnHeadersHeight = 40;
            this.dgvLines.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSelect,
            this.colDetailId,
            this.colReceiptCode,
            this.colReceiptDate,
            this.colBuyerName,
            this.colFarmerName,
            this.colItemName,
            this.colUnitName,
            this.colQuantity,
            this.colUnitPrice,
            this.colTotalAmount});
            this.dgvLines.Location = new System.Drawing.Point(16, 104);
            this.dgvLines.Name = "dgvLines";
            this.dgvLines.RowHeadersVisible = false;
            this.dgvLines.RowTemplate.Height = 32;
            this.dgvLines.Size = new System.Drawing.Size(1088, 506);
            this.dgvLines.TabIndex = 14;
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
            this.colDetailId.HeaderText = "DetailId";
            this.colDetailId.Name = "colDetailId";
            this.colDetailId.ReadOnly = true;
            this.colDetailId.Visible = false;
            // 
            // colReceiptCode
            // 
            this.colReceiptCode.FillWeight = 85F;
            this.colReceiptCode.HeaderText = "رقم الحراج";
            this.colReceiptCode.MinimumWidth = 75;
            this.colReceiptCode.Name = "colReceiptCode";
            this.colReceiptCode.ReadOnly = true;
            // 
            // colReceiptDate
            // 
            this.colReceiptDate.FillWeight = 85F;
            this.colReceiptDate.HeaderText = "التاريخ";
            this.colReceiptDate.MinimumWidth = 80;
            this.colReceiptDate.Name = "colReceiptDate";
            this.colReceiptDate.ReadOnly = true;
            // 
            // colBuyerName
            // 
            this.colBuyerName.FillWeight = 135F;
            this.colBuyerName.HeaderText = "المشتري";
            this.colBuyerName.MinimumWidth = 100;
            this.colBuyerName.Name = "colBuyerName";
            this.colBuyerName.ReadOnly = true;
            // 
            // colFarmerName
            // 
            this.colFarmerName.FillWeight = 125F;
            this.colFarmerName.HeaderText = "المزارع";
            this.colFarmerName.MinimumWidth = 95;
            this.colFarmerName.Name = "colFarmerName";
            this.colFarmerName.ReadOnly = true;
            // 
            // colItemName
            // 
            this.colItemName.FillWeight = 110F;
            this.colItemName.HeaderText = "الصنف";
            this.colItemName.MinimumWidth = 80;
            this.colItemName.Name = "colItemName";
            this.colItemName.ReadOnly = true;
            // 
            // colUnitName
            // 
            this.colUnitName.FillWeight = 70F;
            this.colUnitName.HeaderText = "الوحدة";
            this.colUnitName.MinimumWidth = 60;
            this.colUnitName.Name = "colUnitName";
            this.colUnitName.ReadOnly = true;
            // 
            // colQuantity
            // 
            numStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            numStyle.Format = "N2";
            this.colQuantity.DefaultCellStyle = numStyle;
            this.colQuantity.FillWeight = 68F;
            this.colQuantity.HeaderText = "الكمية";
            this.colQuantity.MinimumWidth = 58;
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.ReadOnly = true;
            // 
            // colUnitPrice
            // 
            this.colUnitPrice.DefaultCellStyle = numStyle;
            this.colUnitPrice.FillWeight = 76F;
            this.colUnitPrice.HeaderText = "السعر";
            this.colUnitPrice.MinimumWidth = 64;
            this.colUnitPrice.Name = "colUnitPrice";
            this.colUnitPrice.ReadOnly = true;
            // 
            // colTotalAmount
            // 
            this.colTotalAmount.DefaultCellStyle = numStyle;
            this.colTotalAmount.FillWeight = 90F;
            this.colTotalAmount.HeaderText = "الإجمالي";
            this.colTotalAmount.MinimumWidth = 75;
            this.colTotalAmount.Name = "colTotalAmount";
            this.colTotalAmount.ReadOnly = true;
            // 
            // lblSummary
            // 
            this.lblSummary.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSummary.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSummary.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.lblSummary.Location = new System.Drawing.Point(16, 626);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(720, 34);
            this.lblSummary.TabIndex = 15;
            this.lblSummary.Text = "المحدد: 0 سطر | الإجمالي: 0.00";
            this.lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnConfirm
            // 
            this.btnConfirm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConfirm.BackColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirm.ForeColor = System.Drawing.Color.White;
            this.btnConfirm.Location = new System.Drawing.Point(774, 622);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(188, 40);
            this.btnConfirm.TabIndex = 16;
            this.btnConfirm.Text = "إدراج المحدد للفاتورة";
            this.btnConfirm.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(974, 622);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(130, 40);
            this.btnCancel.TabIndex = 17;
            this.btnCancel.Text = "إلغاء";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // AuctionUnbilledLinesPickerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1120, 680);
            this.Controls.Add(this.lblGroupBy);
            this.Controls.Add(this.cmbGroupBy);
            this.Controls.Add(this.lblFromDate);
            this.Controls.Add(this.dtpFromDate);
            this.Controls.Add(this.lblToDate);
            this.Controls.Add(this.dtpToDate);
            this.Controls.Add(this.chkUseDateFilter);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblBuyerFilter);
            this.Controls.Add(this.cmbBuyerFilter);
            this.Controls.Add(this.lblItemFilter);
            this.Controls.Add(this.cmbItemFilter);
            this.Controls.Add(this.chkShowAllBuyers);
            this.Controls.Add(this.chkSelectAll);
            this.Controls.Add(this.dgvLines);
            this.Controls.Add(this.lblSummary);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.MinimizeBox = false;
            this.Name = "AuctionUnbilledLinesPickerForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "تحميل وتجميع الحراجات غير المفوترة";
            ((System.ComponentModel.ISupportInitialize)(this.dgvLines)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblGroupBy;
        private System.Windows.Forms.ComboBox cmbGroupBy;
        private System.Windows.Forms.Label lblFromDate;
        private AlRowad_ERP.UI.Controls.AlRowadDateTextBox dtpFromDate;
        private System.Windows.Forms.Label lblToDate;
        private AlRowad_ERP.UI.Controls.AlRowadDateTextBox dtpToDate;
        private System.Windows.Forms.CheckBox chkUseDateFilter;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblBuyerFilter;
        private System.Windows.Forms.ComboBox cmbBuyerFilter;
        private System.Windows.Forms.Label lblItemFilter;
        private System.Windows.Forms.ComboBox cmbItemFilter;
        private System.Windows.Forms.CheckBox chkShowAllBuyers;
        private System.Windows.Forms.CheckBox chkSelectAll;
        private AlRowad_ERP.UI.Controls.AlRowadDataGridView dgvLines;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colSelect;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetailId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReceiptCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReceiptDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBuyerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFarmerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnitName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnitPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotalAmount;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnCancel;
    }
}
