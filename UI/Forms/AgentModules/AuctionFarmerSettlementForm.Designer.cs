namespace AlRowad_ERP.Forms
{
    partial class AuctionFarmerSettlementForm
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
            System.Windows.Forms.SplitContainer splitSettlement;
            this.alRowadToolBar = new AlRowad_ERP.UI.Controls.AlRowadToolBar();
            this.lblConfigWarning = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnSettle = new System.Windows.Forms.Button();
            this.btnUnsettle = new System.Windows.Forms.Button();
            this.lblSelectionInfo = new System.Windows.Forms.Label();
            this.lblReceiptsTitle = new System.Windows.Forms.Label();
            this.dgvReceipts = new AlRowad_ERP.UI.Controls.AlRowadDataGridView();
            this.Col_Serial = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReceiptId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReceiptCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colReceiptDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFarmerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLineCount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalGross = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalComm = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalHandling = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNetFarmer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIsSettled = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colJournalId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblPreviewTitle = new System.Windows.Forms.Label();
            this.dgvJournalPreview = new AlRowad_ERP.UI.Controls.AlRowadDataGridView();
            this.colPreviewAccount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPreviewDebit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPreviewCredit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPreviewDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            splitSettlement = new System.Windows.Forms.SplitContainer();
            ((System.ComponentModel.ISupportInitialize)(splitSettlement)).BeginInit();
            splitSettlement.Panel1.SuspendLayout();
            splitSettlement.Panel2.SuspendLayout();
            splitSettlement.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReceipts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJournalPreview)).BeginInit();
            this.SuspendLayout();
            // 
            // alRowadToolBar
            // 
            this.alRowadToolBar.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.alRowadToolBar.BackColor = System.Drawing.Color.Transparent;
            this.alRowadToolBar.Location = new System.Drawing.Point(98, 6);
            this.alRowadToolBar.Name = "alRowadToolBar";
            this.alRowadToolBar.Size = new System.Drawing.Size(984, 53);
            this.alRowadToolBar.TabIndex = 0;
            // 
            // lblConfigWarning
            // 
            this.lblConfigWarning.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblConfigWarning.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.lblConfigWarning.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblConfigWarning.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.lblConfigWarning.Location = new System.Drawing.Point(14, 64);
            this.lblConfigWarning.Name = "lblConfigWarning";
            this.lblConfigWarning.Size = new System.Drawing.Size(1152, 28);
            this.lblConfigWarning.TabIndex = 1;
            this.lblConfigWarning.Text = "جارٍ التحقق من إعدادات الوضع المنفصل (SEPARATE)...";
            this.lblConfigWarning.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(14, 98);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Padding = new System.Windows.Forms.Padding(4, 1, 4, 1);
            this.btnRefresh.Size = new System.Drawing.Size(136, 30);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "تحديث القائمة";
            this.btnRefresh.UseCompatibleTextRendering = false;
            this.btnRefresh.UseVisualStyleBackColor = false;
            // 
            // btnSettle
            // 
            this.btnSettle.BackColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnSettle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettle.ForeColor = System.Drawing.Color.White;
            this.btnSettle.Location = new System.Drawing.Point(158, 98);
            this.btnSettle.Name = "btnSettle";
            this.btnSettle.Padding = new System.Windows.Forms.Padding(4, 1, 4, 1);
            this.btnSettle.Size = new System.Drawing.Size(224, 30);
            this.btnSettle.TabIndex = 3;
            this.btnSettle.Text = "تسوية المزارع (قيد مسوّدة)";
            this.btnSettle.UseCompatibleTextRendering = false;
            this.btnSettle.UseVisualStyleBackColor = false;
            // 
            // btnUnsettle
            // 
            this.btnUnsettle.BackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnUnsettle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUnsettle.ForeColor = System.Drawing.Color.White;
            this.btnUnsettle.Location = new System.Drawing.Point(390, 98);
            this.btnUnsettle.Name = "btnUnsettle";
            this.btnUnsettle.Padding = new System.Windows.Forms.Padding(4, 1, 4, 1);
            this.btnUnsettle.Size = new System.Drawing.Size(148, 30);
            this.btnUnsettle.TabIndex = 4;
            this.btnUnsettle.Text = "إلغاء التسوية";
            this.btnUnsettle.UseCompatibleTextRendering = false;
            this.btnUnsettle.UseVisualStyleBackColor = false;
            // 
            // lblSelectionInfo
            // 
            this.lblSelectionInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSelectionInfo.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblSelectionInfo.Location = new System.Drawing.Point(548, 99);
            this.lblSelectionInfo.Name = "lblSelectionInfo";
            this.lblSelectionInfo.Size = new System.Drawing.Size(618, 28);
            this.lblSelectionInfo.TabIndex = 5;
            this.lblSelectionInfo.Text = "اختر فاتورة حراج بالوضع المنفصل لمعاينة قيد التسوية.";
            this.lblSelectionInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // splitSettlement
            // 
            splitSettlement.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            splitSettlement.Location = new System.Drawing.Point(14, 134);
            splitSettlement.Name = "splitSettlement";
            splitSettlement.Orientation = System.Windows.Forms.Orientation.Horizontal;
            splitSettlement.Panel1MinSize = 180;
            splitSettlement.Panel2MinSize = 140;
            splitSettlement.Size = new System.Drawing.Size(1152, 534);
            splitSettlement.SplitterDistance = 305;
            splitSettlement.SplitterWidth = 6;
            splitSettlement.TabIndex = 6;
            // 
            // splitSettlement.Panel1
            // 
            splitSettlement.Panel1.Controls.Add(this.dgvReceipts);
            splitSettlement.Panel1.Controls.Add(this.lblReceiptsTitle);
            // 
            // splitSettlement.Panel2
            // 
            splitSettlement.Panel2.Controls.Add(this.dgvJournalPreview);
            splitSettlement.Panel2.Controls.Add(this.lblPreviewTitle);
            // 
            // lblReceiptsTitle
            // 
            this.lblReceiptsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblReceiptsTitle.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.lblReceiptsTitle.Location = new System.Drawing.Point(0, 0);
            this.lblReceiptsTitle.Name = "lblReceiptsTitle";
            this.lblReceiptsTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblReceiptsTitle.Size = new System.Drawing.Size(1152, 24);
            this.lblReceiptsTitle.TabIndex = 0;
            this.lblReceiptsTitle.Text = "فواتير الحراج الفوري بالوضع المنفصل (SEPARATE)";
            this.lblReceiptsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // header & numeric styles
            // 
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            headerStyle.BackColor = System.Drawing.Color.DarkBlue;
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            altRowStyle.BackColor = System.Drawing.Color.FromArgb(255, 255, 204);
            numStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            numStyle.Format = "N2";
            // 
            // dgvReceipts
            // 
            this.dgvReceipts.AllowUserToAddRows = false;
            this.dgvReceipts.AllowUserToDeleteRows = false;
            this.dgvReceipts.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvReceipts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReceipts.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvReceipts.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvReceipts.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            this.dgvReceipts.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvReceipts.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvReceipts.ColumnHeadersHeight = 36;
            this.dgvReceipts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvReceipts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_Serial,
            this.colReceiptId,
            this.colReceiptCode,
            this.colReceiptDate,
            this.colFarmerName,
            this.colLineCount,
            this.colTotalGross,
            this.colTotalComm,
            this.colTotalHandling,
            this.colNetFarmer,
            this.colIsSettled,
            this.colJournalId});
            this.dgvReceipts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReceipts.EnableHeadersVisualStyles = false;
            this.dgvReceipts.Location = new System.Drawing.Point(0, 24);
            this.dgvReceipts.MultiSelect = false;
            this.dgvReceipts.Name = "dgvReceipts";
            this.dgvReceipts.ReadOnly = true;
            this.dgvReceipts.RowHeadersVisible = false;
            this.dgvReceipts.RowTemplate.Height = 28;
            this.dgvReceipts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReceipts.Size = new System.Drawing.Size(1152, 281);
            this.dgvReceipts.TabIndex = 1;
            // 
            // Col_Serial
            // 
            this.Col_Serial.FillWeight = 32F;
            this.Col_Serial.HeaderText = "▣";
            this.Col_Serial.MinimumWidth = 34;
            this.Col_Serial.Name = "Col_Serial";
            this.Col_Serial.ReadOnly = true;
            // 
            // colReceiptId
            // 
            this.colReceiptId.Name = "colReceiptId";
            this.colReceiptId.Visible = false;
            // 
            // colReceiptCode
            // 
            this.colReceiptCode.FillWeight = 95F;
            this.colReceiptCode.HeaderText = "رقم الحراج";
            this.colReceiptCode.MinimumWidth = 82;
            this.colReceiptCode.Name = "colReceiptCode";
            // 
            // colReceiptDate
            // 
            this.colReceiptDate.FillWeight = 80F;
            this.colReceiptDate.HeaderText = "التاريخ";
            this.colReceiptDate.MinimumWidth = 74;
            this.colReceiptDate.Name = "colReceiptDate";
            // 
            // colFarmerName
            // 
            this.colFarmerName.FillWeight = 135F;
            this.colFarmerName.HeaderText = "المزارع";
            this.colFarmerName.MinimumWidth = 96;
            this.colFarmerName.Name = "colFarmerName";
            // 
            // colLineCount
            // 
            this.colLineCount.FillWeight = 58F;
            this.colLineCount.HeaderText = "السطور";
            this.colLineCount.MinimumWidth = 54;
            this.colLineCount.Name = "colLineCount";
            // 
            // colTotalGross
            // 
            this.colTotalGross.DefaultCellStyle = numStyle;
            this.colTotalGross.FillWeight = 88F;
            this.colTotalGross.HeaderText = "إجمالي البيع";
            this.colTotalGross.MinimumWidth = 76;
            this.colTotalGross.Name = "colTotalGross";
            // 
            // colTotalComm
            // 
            this.colTotalComm.DefaultCellStyle = numStyle;
            this.colTotalComm.FillWeight = 88F;
            this.colTotalComm.HeaderText = "وكالة الرعوي";
            this.colTotalComm.MinimumWidth = 78;
            this.colTotalComm.Name = "colTotalComm";
            // 
            // colTotalHandling
            // 
            this.colTotalHandling.DefaultCellStyle = numStyle;
            this.colTotalHandling.FillWeight = 88F;
            this.colTotalHandling.HeaderText = "الخصم الإضافي";
            this.colTotalHandling.MinimumWidth = 80;
            this.colTotalHandling.Name = "colTotalHandling";
            // 
            // colNetFarmer
            // 
            this.colNetFarmer.DefaultCellStyle = numStyle;
            this.colNetFarmer.FillWeight = 92F;
            this.colNetFarmer.HeaderText = "صافي المزارع";
            this.colNetFarmer.MinimumWidth = 80;
            this.colNetFarmer.Name = "colNetFarmer";
            // 
            // colIsSettled
            // 
            this.colIsSettled.FillWeight = 78F;
            this.colIsSettled.HeaderText = "الحالة";
            this.colIsSettled.MinimumWidth = 70;
            this.colIsSettled.Name = "colIsSettled";
            // 
            // colJournalId
            // 
            this.colJournalId.FillWeight = 74F;
            this.colJournalId.HeaderText = "رقم القيد";
            this.colJournalId.MinimumWidth = 66;
            this.colJournalId.Name = "colJournalId";
            // 
            // lblPreviewTitle
            // 
            this.lblPreviewTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPreviewTitle.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.lblPreviewTitle.Location = new System.Drawing.Point(0, 0);
            this.lblPreviewTitle.Name = "lblPreviewTitle";
            this.lblPreviewTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblPreviewTitle.Size = new System.Drawing.Size(1152, 24);
            this.lblPreviewTitle.TabIndex = 0;
            this.lblPreviewTitle.Text = "معاينة قيد تسوية المزارع المتوازن (مسوّدة Is_Posted = 0)";
            this.lblPreviewTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dgvJournalPreview
            // 
            this.dgvJournalPreview.AllowUserToAddRows = false;
            this.dgvJournalPreview.AllowUserToDeleteRows = false;
            this.dgvJournalPreview.AlternatingRowsDefaultCellStyle = altRowStyle;
            this.dgvJournalPreview.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvJournalPreview.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvJournalPreview.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvJournalPreview.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            this.dgvJournalPreview.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.dgvJournalPreview.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvJournalPreview.ColumnHeadersHeight = 34;
            this.dgvJournalPreview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvJournalPreview.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPreviewAccount,
            this.colPreviewDebit,
            this.colPreviewCredit,
            this.colPreviewDesc});
            this.dgvJournalPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvJournalPreview.EnableHeadersVisualStyles = false;
            this.dgvJournalPreview.Location = new System.Drawing.Point(0, 24);
            this.dgvJournalPreview.Name = "dgvJournalPreview";
            this.dgvJournalPreview.ReadOnly = true;
            this.dgvJournalPreview.RowHeadersVisible = false;
            this.dgvJournalPreview.RowTemplate.Height = 26;
            this.dgvJournalPreview.Size = new System.Drawing.Size(1152, 199);
            this.dgvJournalPreview.TabIndex = 1;
            // 
            // colPreviewAccount
            // 
            this.colPreviewAccount.FillWeight = 135F;
            this.colPreviewAccount.HeaderText = "الحساب";
            this.colPreviewAccount.MinimumWidth = 100;
            this.colPreviewAccount.Name = "colPreviewAccount";
            // 
            // colPreviewDebit
            // 
            this.colPreviewDebit.DefaultCellStyle = numStyle;
            this.colPreviewDebit.FillWeight = 75F;
            this.colPreviewDebit.HeaderText = "مدين";
            this.colPreviewDebit.MinimumWidth = 65;
            this.colPreviewDebit.Name = "colPreviewDebit";
            // 
            // colPreviewCredit
            // 
            this.colPreviewCredit.DefaultCellStyle = numStyle;
            this.colPreviewCredit.FillWeight = 75F;
            this.colPreviewCredit.HeaderText = "دائن";
            this.colPreviewCredit.MinimumWidth = 65;
            this.colPreviewCredit.Name = "colPreviewCredit";
            // 
            // colPreviewDesc
            // 
            this.colPreviewDesc.FillWeight = 225F;
            this.colPreviewDesc.HeaderText = "البيان";
            this.colPreviewDesc.MinimumWidth = 140;
            this.colPreviewDesc.Name = "colPreviewDesc";
            // 
            // AuctionFarmerSettlementForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1180, 680);
            this.Controls.Add(splitSettlement);
            this.Controls.Add(this.lblSelectionInfo);
            this.Controls.Add(this.btnUnsettle);
            this.Controls.Add(this.btnSettle);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.lblConfigWarning);
            this.Controls.Add(this.alRowadToolBar);
            this.MinimumSize = new System.Drawing.Size(1060, 560);
            this.Name = "AuctionFarmerSettlementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تسوية المزارعين (الحراجات المنفصلة) - إدارة الوكيل الوسيط";
            splitSettlement.Panel1.ResumeLayout(false);
            splitSettlement.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(splitSettlement)).EndInit();
            splitSettlement.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReceipts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJournalPreview)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private AlRowad_ERP.UI.Controls.AlRowadToolBar alRowadToolBar;
        private System.Windows.Forms.Label lblConfigWarning;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnSettle;
        private System.Windows.Forms.Button btnUnsettle;
        private System.Windows.Forms.Label lblSelectionInfo;
        private System.Windows.Forms.Label lblReceiptsTitle;
        private AlRowad_ERP.UI.Controls.AlRowadDataGridView dgvReceipts;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Serial;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReceiptId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReceiptCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colReceiptDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFarmerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLineCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotalGross;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotalComm;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotalHandling;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNetFarmer;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIsSettled;
        private System.Windows.Forms.DataGridViewTextBoxColumn colJournalId;
        private System.Windows.Forms.Label lblPreviewTitle;
        private AlRowad_ERP.UI.Controls.AlRowadDataGridView dgvJournalPreview;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPreviewAccount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPreviewDebit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPreviewCredit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPreviewDesc;
    }
}
