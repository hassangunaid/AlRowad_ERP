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
            System.Windows.Forms.DataGridViewCellStyle numStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.alRowadToolBar = new AlRowad_ERP.UI.Controls.AlRowadToolBar();
            this.lblConfigWarning = new System.Windows.Forms.Label();
            this.flpActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnSettle = new System.Windows.Forms.Button();
            this.btnUnsettle = new System.Windows.Forms.Button();
            this.lblSelectionInfo = new System.Windows.Forms.Label();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.grpReceipts = new System.Windows.Forms.GroupBox();
            this.dgvReceipts = new System.Windows.Forms.DataGridView();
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
            this.grpPreview = new System.Windows.Forms.GroupBox();
            this.dgvJournalPreview = new System.Windows.Forms.DataGridView();
            this.colPreviewAccount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPreviewDebit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPreviewCredit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPreviewDesc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tlpRoot.SuspendLayout();
            this.flpActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.grpReceipts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReceipts)).BeginInit();
            this.grpPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvJournalPreview)).BeginInit();
            this.SuspendLayout();
            // 
            // tlpRoot
            // 
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.alRowadToolBar, 0, 0);
            this.tlpRoot.Controls.Add(this.lblConfigWarning, 0, 1);
            this.tlpRoot.Controls.Add(this.flpActions, 0, 2);
            this.tlpRoot.Controls.Add(this.splitMain, 0, 3);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Padding = new System.Windows.Forms.Padding(8);
            this.tlpRoot.RowCount = 4;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Size = new System.Drawing.Size(1100, 620);
            this.tlpRoot.TabIndex = 0;
            // 
            // alRowadToolBar
            // 
            this.alRowadToolBar.BackColor = System.Drawing.Color.Transparent;
            this.alRowadToolBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.alRowadToolBar.Name = "alRowadToolBar";
            this.alRowadToolBar.TabIndex = 0;
            // 
            // lblConfigWarning
            // 
            this.lblConfigWarning.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.lblConfigWarning.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblConfigWarning.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblConfigWarning.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblConfigWarning.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
            this.lblConfigWarning.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lblConfigWarning.Name = "lblConfigWarning";
            this.lblConfigWarning.Text = "جارٍ التحقق من إعدادات الوضع المنفصل (SEPARATE)...";
            this.lblConfigWarning.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flpActions
            // 
            this.flpActions.Controls.Add(this.btnRefresh);
            this.flpActions.Controls.Add(this.btnSettle);
            this.flpActions.Controls.Add(this.btnUnsettle);
            this.flpActions.Controls.Add(this.lblSelectionInfo);
            this.flpActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpActions.Name = "flpActions";
            this.flpActions.Padding = new System.Windows.Forms.Padding(2, 5, 2, 4);
            this.flpActions.TabIndex = 1;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 31);
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Text = "تحديث القائمة";
            this.btnRefresh.UseVisualStyleBackColor = false;
            // 
            // btnSettle
            // 
            this.btnSettle.BackColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnSettle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettle.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnSettle.ForeColor = System.Drawing.Color.White;
            this.btnSettle.Name = "btnSettle";
            this.btnSettle.Size = new System.Drawing.Size(195, 31);
            this.btnSettle.TabIndex = 1;
            this.btnSettle.Text = "تسوية المزارع (إنشاء قيد مسوّدة)";
            this.btnSettle.UseVisualStyleBackColor = false;
            // 
            // btnUnsettle
            // 
            this.btnUnsettle.BackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnUnsettle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUnsettle.ForeColor = System.Drawing.Color.White;
            this.btnUnsettle.Name = "btnUnsettle";
            this.btnUnsettle.Size = new System.Drawing.Size(145, 31);
            this.btnUnsettle.TabIndex = 2;
            this.btnUnsettle.Text = "إلغاء التسوية";
            this.btnUnsettle.UseVisualStyleBackColor = false;
            // 
            // lblSelectionInfo
            // 
            this.lblSelectionInfo.AutoSize = true;
            this.lblSelectionInfo.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblSelectionInfo.Margin = new System.Windows.Forms.Padding(14, 8, 3, 0);
            this.lblSelectionInfo.Name = "lblSelectionInfo";
            this.lblSelectionInfo.Text = "اختر فاتورة حراج بالوضع المنفصل لمعاينة قيد التسوية.";
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Name = "splitMain";
            this.splitMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitMain.Panel1.Controls.Add(this.grpReceipts);
            this.splitMain.Panel2.Controls.Add(this.grpPreview);
            this.splitMain.SplitterDistance = 280;
            this.splitMain.TabIndex = 2;
            // 
            // grpReceipts
            // 
            this.grpReceipts.Controls.Add(this.dgvReceipts);
            this.grpReceipts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpReceipts.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.grpReceipts.Name = "grpReceipts";
            this.grpReceipts.TabStop = false;
            this.grpReceipts.Text = "فواتير الحراج الفوري بالوضع المنفصل (SEPARATE)";
            // 
            // header & numeric styles
            // 
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(30, 58, 95);
            headerStyle.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            numStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            numStyle.Format = "N2";
            // 
            // dgvReceipts
            // 
            this.dgvReceipts.AllowUserToAddRows = false;
            this.dgvReceipts.AllowUserToDeleteRows = false;
            this.dgvReceipts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReceipts.BackgroundColor = System.Drawing.Color.White;
            this.dgvReceipts.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvReceipts.ColumnHeadersHeight = 32;
            this.dgvReceipts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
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
            this.dgvReceipts.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular);
            this.dgvReceipts.MultiSelect = false;
            this.dgvReceipts.Name = "dgvReceipts";
            this.dgvReceipts.ReadOnly = true;
            this.dgvReceipts.RowHeadersWidth = 28;
            this.dgvReceipts.RowTemplate.Height = 28;
            this.dgvReceipts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // 
            // columns
            // 
            this.colReceiptId.Name = "colReceiptId";
            this.colReceiptId.Visible = false;
            this.colReceiptCode.FillWeight = 95F;
            this.colReceiptCode.HeaderText = "رقم الحراج";
            this.colReceiptCode.Name = "colReceiptCode";
            this.colReceiptDate.FillWeight = 80F;
            this.colReceiptDate.HeaderText = "التاريخ";
            this.colReceiptDate.Name = "colReceiptDate";
            this.colFarmerName.FillWeight = 135F;
            this.colFarmerName.HeaderText = "المزارع";
            this.colFarmerName.Name = "colFarmerName";
            this.colLineCount.FillWeight = 55F;
            this.colLineCount.HeaderText = "السطور";
            this.colLineCount.Name = "colLineCount";
            this.colTotalGross.DefaultCellStyle = numStyle;
            this.colTotalGross.FillWeight = 85F;
            this.colTotalGross.HeaderText = "إجمالي البيع";
            this.colTotalGross.Name = "colTotalGross";
            this.colTotalComm.DefaultCellStyle = numStyle;
            this.colTotalComm.FillWeight = 85F;
            this.colTotalComm.HeaderText = "وكالة الرعوي";
            this.colTotalComm.Name = "colTotalComm";
            this.colTotalHandling.DefaultCellStyle = numStyle;
            this.colTotalHandling.FillWeight = 85F;
            this.colTotalHandling.HeaderText = "الخصم الإضافي";
            this.colTotalHandling.Name = "colTotalHandling";
            this.colNetFarmer.DefaultCellStyle = numStyle;
            this.colNetFarmer.FillWeight = 90F;
            this.colNetFarmer.HeaderText = "صافي المزارع";
            this.colNetFarmer.Name = "colNetFarmer";
            this.colIsSettled.FillWeight = 75F;
            this.colIsSettled.HeaderText = "الحالة";
            this.colIsSettled.Name = "colIsSettled";
            this.colJournalId.FillWeight = 75F;
            this.colJournalId.HeaderText = "رقم القيد";
            this.colJournalId.Name = "colJournalId";
            // 
            // grpPreview
            // 
            this.grpPreview.Controls.Add(this.dgvJournalPreview);
            this.grpPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPreview.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.grpPreview.Name = "grpPreview";
            this.grpPreview.TabStop = false;
            this.grpPreview.Text = "معاينة قيد تسوية المزارع المتوازن (مسوّدة Is_Posted = 0)";
            // 
            // dgvJournalPreview
            // 
            this.dgvJournalPreview.AllowUserToAddRows = false;
            this.dgvJournalPreview.AllowUserToDeleteRows = false;
            this.dgvJournalPreview.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvJournalPreview.BackgroundColor = System.Drawing.Color.White;
            this.dgvJournalPreview.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvJournalPreview.ColumnHeadersHeight = 30;
            this.dgvJournalPreview.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPreviewAccount,
            this.colPreviewDebit,
            this.colPreviewCredit,
            this.colPreviewDesc});
            this.dgvJournalPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvJournalPreview.EnableHeadersVisualStyles = false;
            this.dgvJournalPreview.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular);
            this.dgvJournalPreview.Name = "dgvJournalPreview";
            this.dgvJournalPreview.ReadOnly = true;
            this.dgvJournalPreview.RowHeadersWidth = 28;
            this.dgvJournalPreview.RowTemplate.Height = 26;
            // 
            // preview columns
            // 
            this.colPreviewAccount.FillWeight = 130F;
            this.colPreviewAccount.HeaderText = "الحساب";
            this.colPreviewAccount.Name = "colPreviewAccount";
            this.colPreviewDebit.DefaultCellStyle = numStyle;
            this.colPreviewDebit.FillWeight = 75F;
            this.colPreviewDebit.HeaderText = "مدين";
            this.colPreviewDebit.Name = "colPreviewDebit";
            this.colPreviewCredit.DefaultCellStyle = numStyle;
            this.colPreviewCredit.FillWeight = 75F;
            this.colPreviewCredit.HeaderText = "دائن";
            this.colPreviewCredit.Name = "colPreviewCredit";
            this.colPreviewDesc.FillWeight = 220F;
            this.colPreviewDesc.HeaderText = "البيان";
            this.colPreviewDesc.Name = "colPreviewDesc";
            // 
            // AuctionFarmerSettlementForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1100, 620);
            this.Controls.Add(this.tlpRoot);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular);
            this.MinimumSize = new System.Drawing.Size(920, 520);
            this.Name = "AuctionFarmerSettlementForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تسوية المزارعين (الحراجات المنفصلة) - إدارة الوكيل الوسيط";
            this.tlpRoot.ResumeLayout(false);
            this.flpActions.ResumeLayout(false);
            this.flpActions.PerformLayout();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.grpReceipts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReceipts)).EndInit();
            this.grpPreview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvJournalPreview)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private AlRowad_ERP.UI.Controls.AlRowadToolBar alRowadToolBar;
        private System.Windows.Forms.Label lblConfigWarning;
        private System.Windows.Forms.FlowLayoutPanel flpActions;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnSettle;
        private System.Windows.Forms.Button btnUnsettle;
        private System.Windows.Forms.Label lblSelectionInfo;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.GroupBox grpReceipts;
        private System.Windows.Forms.DataGridView dgvReceipts;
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
        private System.Windows.Forms.GroupBox grpPreview;
        private System.Windows.Forms.DataGridView dgvJournalPreview;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPreviewAccount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPreviewDebit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPreviewCredit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPreviewDesc;
    }
}
