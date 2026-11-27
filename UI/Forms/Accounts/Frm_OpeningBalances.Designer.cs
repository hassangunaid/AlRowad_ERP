namespace AlRowad_ERP.UI.Forms.Accounts
{
    partial class Frm_OpeningBalances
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.grpHeader = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtSubAccTo = new System.Windows.Forms.TextBox();
            this.txtSubAccFrom = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtMainAccTo = new System.Windows.Forms.TextBox();
            this.txtMainAccFrom = new System.Windows.Forms.TextBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.dtpDocumentDate = new AlRowad_ERP.UI.Controls.AlRowadDateTextBox();
            this.lblDocDate = new System.Windows.Forms.Label();
            this.txtDocumentNo = new System.Windows.Forms.TextBox();
            this.lblDocNo = new System.Windows.Forms.Label();
            this.grpDetails = new System.Windows.Forms.GroupBox();
            this.dgvOpeningDetails = new AlRowad_ERP.UI.Controls.AlRowadAccountsGrid();
            this.Col_AccountId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_AccountName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Currency = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Col_ExchangeRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_ForeignDebit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_ForeignCredit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Debit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Credit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Memo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTotals = new System.Windows.Forms.Panel();
            this.lblTotalCreditVal = new System.Windows.Forms.Label();
            this.lblTotalDebitVal = new System.Windows.Forms.Label();
            this.lblCreditTitle = new System.Windows.Forms.Label();
            this.lblDebitTitle = new System.Windows.Forms.Label();
            this.settingsToolBar = new AlRowad_ERP.Controls.AlRowadSettingsToolBar();
            this.cmbFilterCurrency = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtQuickSearch = new System.Windows.Forms.TextBox();
            this.grpHeader.SuspendLayout();
            this.grpDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOpeningDetails)).BeginInit();
            this.pnlTotals.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpHeader
            // 
            this.grpHeader.Controls.Add(this.label5);
            this.grpHeader.Controls.Add(this.cmbFilterCurrency);
            this.grpHeader.Controls.Add(this.button1);
            this.grpHeader.Controls.Add(this.label3);
            this.grpHeader.Controls.Add(this.label4);
            this.grpHeader.Controls.Add(this.txtSubAccTo);
            this.grpHeader.Controls.Add(this.txtSubAccFrom);
            this.grpHeader.Controls.Add(this.label2);
            this.grpHeader.Controls.Add(this.label1);
            this.grpHeader.Controls.Add(this.txtMainAccTo);
            this.grpHeader.Controls.Add(this.txtMainAccFrom);
            this.grpHeader.Controls.Add(this.txtDescription);
            this.grpHeader.Controls.Add(this.lblDescription);
            this.grpHeader.Controls.Add(this.dtpDocumentDate);
            this.grpHeader.Controls.Add(this.lblDocDate);
            this.grpHeader.Controls.Add(this.txtDocumentNo);
            this.grpHeader.Controls.Add(this.lblDocNo);
            this.grpHeader.Location = new System.Drawing.Point(21, 94);
            this.grpHeader.Margin = new System.Windows.Forms.Padding(5);
            this.grpHeader.Name = "grpHeader";
            this.grpHeader.Padding = new System.Windows.Forms.Padding(5);
            this.grpHeader.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpHeader.Size = new System.Drawing.Size(2102, 172);
            this.grpHeader.TabIndex = 1;
            this.grpHeader.TabStop = false;
            this.grpHeader.Text = "بيانات القيد الافتتاحي (الرأس)";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(499, 82);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(57, 36);
            this.button1.TabIndex = 14;
            this.button1.Text = "انزال";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(798, 85);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(32, 25);
            this.label3.TabIndex = 13;
            this.label3.Text = "الى";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(1060, 91);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(120, 25);
            this.label4.TabIndex = 12;
            this.label4.Text = "من حساب فرعي";
            // 
            // txtSubAccTo
            // 
            this.txtSubAccTo.Location = new System.Drawing.Point(573, 85);
            this.txtSubAccTo.Name = "txtSubAccTo";
            this.txtSubAccTo.Size = new System.Drawing.Size(208, 30);
            this.txtSubAccTo.TabIndex = 11;
            // 
            // txtSubAccFrom
            // 
            this.txtSubAccFrom.Location = new System.Drawing.Point(847, 81);
            this.txtSubAccFrom.Name = "txtSubAccFrom";
            this.txtSubAccFrom.Size = new System.Drawing.Size(182, 30);
            this.txtSubAccFrom.TabIndex = 10;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(798, 49);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 25);
            this.label2.TabIndex = 9;
            this.label2.Text = "الى";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1060, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(125, 25);
            this.label1.TabIndex = 8;
            this.label1.Text = "من حساب رئيسي";
            // 
            // txtMainAccTo
            // 
            this.txtMainAccTo.Location = new System.Drawing.Point(573, 49);
            this.txtMainAccTo.Name = "txtMainAccTo";
            this.txtMainAccTo.Size = new System.Drawing.Size(208, 30);
            this.txtMainAccTo.TabIndex = 7;
            // 
            // txtMainAccFrom
            // 
            this.txtMainAccFrom.Location = new System.Drawing.Point(847, 45);
            this.txtMainAccFrom.Name = "txtMainAccFrom";
            this.txtMainAccFrom.Size = new System.Drawing.Size(182, 30);
            this.txtMainAccFrom.TabIndex = 6;
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(1360, 85);
            this.txtDescription.Margin = new System.Windows.Forms.Padding(5);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(609, 30);
            this.txtDescription.TabIndex = 5;
            this.txtDescription.Tag = "Description";
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(1970, 88);
            this.lblDescription.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(52, 25);
            this.lblDescription.TabIndex = 4;
            this.lblDescription.Text = "البيان:";
            // 
            // dtpDocumentDate
            // 
            this.dtpDocumentDate.DateValue = new System.DateTime(2026, 10, 24, 0, 0, 0, 0);
            this.dtpDocumentDate.Location = new System.Drawing.Point(1715, 45);
            this.dtpDocumentDate.Margin = new System.Windows.Forms.Padding(5);
            this.dtpDocumentDate.MaxLength = 10;
            this.dtpDocumentDate.Name = "dtpDocumentDate";
            this.dtpDocumentDate.Size = new System.Drawing.Size(254, 30);
            this.dtpDocumentDate.TabIndex = 3;
            this.dtpDocumentDate.Tag = "Document_Date";
            this.dtpDocumentDate.Text = "24/10/2026";
            this.dtpDocumentDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblDocDate
            // 
            this.lblDocDate.AutoSize = true;
            this.lblDocDate.Location = new System.Drawing.Point(1965, 49);
            this.lblDocDate.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblDocDate.Name = "lblDocDate";
            this.lblDocDate.Size = new System.Drawing.Size(96, 25);
            this.lblDocDate.TabIndex = 2;
            this.lblDocDate.Text = "تاريخ البداية:";
            // 
            // txtDocumentNo
            // 
            this.txtDocumentNo.Location = new System.Drawing.Point(1360, 45);
            this.txtDocumentNo.Margin = new System.Windows.Forms.Padding(5);
            this.txtDocumentNo.Name = "txtDocumentNo";
            this.txtDocumentNo.ReadOnly = true;
            this.txtDocumentNo.Size = new System.Drawing.Size(254, 30);
            this.txtDocumentNo.TabIndex = 1;
            this.txtDocumentNo.Tag = "Document_No";
            // 
            // lblDocNo
            // 
            this.lblDocNo.AutoSize = true;
            this.lblDocNo.Location = new System.Drawing.Point(1619, 45);
            this.lblDocNo.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblDocNo.Name = "lblDocNo";
            this.lblDocNo.Size = new System.Drawing.Size(70, 25);
            this.lblDocNo.TabIndex = 0;
            this.lblDocNo.Text = "رقم القيد:";
            // 
            // grpDetails
            // 
            this.grpDetails.Controls.Add(this.dgvOpeningDetails);
            this.grpDetails.Location = new System.Drawing.Point(21, 281);
            this.grpDetails.Margin = new System.Windows.Forms.Padding(5);
            this.grpDetails.Name = "grpDetails";
            this.grpDetails.Padding = new System.Windows.Forms.Padding(5);
            this.grpDetails.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpDetails.Size = new System.Drawing.Size(2102, 609);
            this.grpDetails.TabIndex = 2;
            this.grpDetails.TabStop = false;
            this.grpDetails.Text = "تفاصيل الحسابات، العملات الأجنبية، والأرصدة الافتتاحية";
            // 
            // dgvOpeningDetails
            // 
            this.dgvOpeningDetails.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvOpeningDetails.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvOpeningDetails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            this.dgvOpeningDetails.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOpeningDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvOpeningDetails.ColumnHeadersHeight = 34;
            this.dgvOpeningDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_AccountId,
            this.Col_AccountName,
            this.Col_Currency,
            this.Col_ExchangeRate,
            this.Col_ForeignDebit,
            this.Col_ForeignCredit,
            this.Col_Debit,
            this.Col_Credit,
            this.Col_Memo});
            this.dgvOpeningDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOpeningDetails.EnableHeadersVisualStyles = false;
            this.dgvOpeningDetails.Location = new System.Drawing.Point(5, 28);
            this.dgvOpeningDetails.Margin = new System.Windows.Forms.Padding(5);
            this.dgvOpeningDetails.Name = "dgvOpeningDetails";
            this.dgvOpeningDetails.RowHeadersVisible = false;
            this.dgvOpeningDetails.RowHeadersWidth = 62;
            this.dgvOpeningDetails.RowTemplate.Height = 29;
            this.dgvOpeningDetails.Size = new System.Drawing.Size(2092, 576);
            this.dgvOpeningDetails.TabIndex = 0;
            this.dgvOpeningDetails.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOpeningDetails_CellValueChanged);
            this.dgvOpeningDetails.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvOpeningDetails_CurrentCellDirtyStateChanged);
            // 
            // Col_AccountId
            // 
            this.Col_AccountId.HeaderText = "رقم الحساب (F9)";
            this.Col_AccountId.MinimumWidth = 6;
            this.Col_AccountId.Name = "Col_AccountId";
            this.Col_AccountId.Width = 120;
            // 
            // Col_AccountName
            // 
            this.Col_AccountName.HeaderText = "اسم الحساب (F9)";
            this.Col_AccountName.MinimumWidth = 6;
            this.Col_AccountName.Name = "Col_AccountName";
            this.Col_AccountName.ReadOnly = true;
            this.Col_AccountName.Width = 220;
            // 
            // Col_Currency
            // 
            this.Col_Currency.HeaderText = "العملة";
            this.Col_Currency.MinimumWidth = 6;
            this.Col_Currency.Name = "Col_Currency";
            this.Col_Currency.Width = 110;
            // 
            // Col_ExchangeRate
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.Format = "N2";
            this.Col_ExchangeRate.DefaultCellStyle = dataGridViewCellStyle2;
            this.Col_ExchangeRate.HeaderText = "سعر الصرف";
            this.Col_ExchangeRate.MinimumWidth = 6;
            this.Col_ExchangeRate.Name = "Col_ExchangeRate";
            this.Col_ExchangeRate.Width = 150;
            // 
            // Col_ForeignDebit
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Format = "N2";
            this.Col_ForeignDebit.DefaultCellStyle = dataGridViewCellStyle3;
            this.Col_ForeignDebit.HeaderText = "مدين أجنبي";
            this.Col_ForeignDebit.MinimumWidth = 6;
            this.Col_ForeignDebit.Name = "Col_ForeignDebit";
            this.Col_ForeignDebit.Width = 120;
            // 
            // Col_ForeignCredit
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Format = "N2";
            this.Col_ForeignCredit.DefaultCellStyle = dataGridViewCellStyle4;
            this.Col_ForeignCredit.HeaderText = "دائن أجنبي";
            this.Col_ForeignCredit.MinimumWidth = 6;
            this.Col_ForeignCredit.Name = "Col_ForeignCredit";
            this.Col_ForeignCredit.Width = 120;
            // 
            // Col_Debit
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.Format = "N2";
            this.Col_Debit.DefaultCellStyle = dataGridViewCellStyle5;
            this.Col_Debit.HeaderText = "مدين محلي";
            this.Col_Debit.MinimumWidth = 6;
            this.Col_Debit.Name = "Col_Debit";
            this.Col_Debit.Width = 120;
            // 
            // Col_Credit
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.Format = "N2";
            this.Col_Credit.DefaultCellStyle = dataGridViewCellStyle6;
            this.Col_Credit.HeaderText = "دائن محلي";
            this.Col_Credit.MinimumWidth = 6;
            this.Col_Credit.Name = "Col_Credit";
            this.Col_Credit.Width = 120;
            // 
            // Col_Memo
            // 
            this.Col_Memo.HeaderText = "البيان / ملاحظات";
            this.Col_Memo.MinimumWidth = 6;
            this.Col_Memo.Name = "Col_Memo";
            this.Col_Memo.Width = 190;
            // 
            // pnlTotals
            // 
            this.pnlTotals.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTotals.Controls.Add(this.lblTotalCreditVal);
            this.pnlTotals.Controls.Add(this.lblTotalDebitVal);
            this.pnlTotals.Controls.Add(this.lblCreditTitle);
            this.pnlTotals.Controls.Add(this.lblDebitTitle);
            this.pnlTotals.Location = new System.Drawing.Point(21, 906);
            this.pnlTotals.Margin = new System.Windows.Forms.Padding(5);
            this.pnlTotals.Name = "pnlTotals";
            this.pnlTotals.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.pnlTotals.Size = new System.Drawing.Size(2100, 77);
            this.pnlTotals.TabIndex = 3;
            // 
            // lblTotalCreditVal
            // 
            this.lblTotalCreditVal.AutoSize = true;
            this.lblTotalCreditVal.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalCreditVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(57)))), ((int)(((byte)(43)))));
            this.lblTotalCreditVal.Location = new System.Drawing.Point(343, 23);
            this.lblTotalCreditVal.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblTotalCreditVal.Name = "lblTotalCreditVal";
            this.lblTotalCreditVal.Size = new System.Drawing.Size(49, 22);
            this.lblTotalCreditVal.TabIndex = 3;
            this.lblTotalCreditVal.Text = "0.00";
            // 
            // lblTotalDebitVal
            // 
            this.lblTotalDebitVal.AutoSize = true;
            this.lblTotalDebitVal.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalDebitVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.lblTotalDebitVal.Location = new System.Drawing.Point(1286, 23);
            this.lblTotalDebitVal.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblTotalDebitVal.Name = "lblTotalDebitVal";
            this.lblTotalDebitVal.Size = new System.Drawing.Size(49, 22);
            this.lblTotalDebitVal.TabIndex = 2;
            this.lblTotalDebitVal.Text = "0.00";
            // 
            // lblCreditTitle
            // 
            this.lblCreditTitle.AutoSize = true;
            this.lblCreditTitle.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblCreditTitle.Location = new System.Drawing.Point(549, 23);
            this.lblCreditTitle.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblCreditTitle.Name = "lblCreditTitle";
            this.lblCreditTitle.Size = new System.Drawing.Size(207, 22);
            this.lblCreditTitle.TabIndex = 1;
            this.lblCreditTitle.Text = "إجمالي الدائن المحلي:";
            // 
            // lblDebitTitle
            // 
            this.lblDebitTitle.AutoSize = true;
            this.lblDebitTitle.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblDebitTitle.Location = new System.Drawing.Point(1491, 23);
            this.lblDebitTitle.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lblDebitTitle.Name = "lblDebitTitle";
            this.lblDebitTitle.Size = new System.Drawing.Size(213, 22);
            this.lblDebitTitle.TabIndex = 0;
            this.lblDebitTitle.Text = "إجمالي المدين المحلي:";
            // 
            // settingsToolBar
            // 
            this.settingsToolBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.settingsToolBar.Location = new System.Drawing.Point(0, 0);
            this.settingsToolBar.Margin = new System.Windows.Forms.Padding(0);
            this.settingsToolBar.Name = "settingsToolBar";
            this.settingsToolBar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.settingsToolBar.Size = new System.Drawing.Size(1924, 80);
            this.settingsToolBar.TabIndex = 0;
            // 
            // cmbFilterCurrency
            // 
            this.cmbFilterCurrency.FormattingEnabled = true;
            this.cmbFilterCurrency.Location = new System.Drawing.Point(573, 122);
            this.cmbFilterCurrency.Name = "cmbFilterCurrency";
            this.cmbFilterCurrency.Size = new System.Drawing.Size(139, 33);
            this.cmbFilterCurrency.TabIndex = 15;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(728, 125);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 25);
            this.label5.TabIndex = 16;
            this.label5.Text = "العملة";
            // 
            // txtQuickSearch
            // 
            this.txtQuickSearch.Location = new System.Drawing.Point(943, 262);
            this.txtQuickSearch.Name = "txtQuickSearch";
            this.txtQuickSearch.Size = new System.Drawing.Size(426, 30);
            this.txtQuickSearch.TabIndex = 17;
            // 
            // Frm_OpeningBalances
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1003);
            this.Controls.Add(this.txtQuickSearch);
            this.Controls.Add(this.pnlTotals);
            this.Controls.Add(this.grpDetails);
            this.Controls.Add(this.grpHeader);
            this.Controls.Add(this.settingsToolBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Frm_OpeningBalances";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "شاشة الأرصدة الافتتاحية والعملات الأجنبية المتعددة";
            this.grpHeader.ResumeLayout(false);
            this.grpHeader.PerformLayout();
            this.grpDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOpeningDetails)).EndInit();
            this.pnlTotals.ResumeLayout(false);
            this.pnlTotals.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private AlRowad_ERP.Controls.AlRowadSettingsToolBar settingsToolBar;
        private System.Windows.Forms.GroupBox grpHeader;
        private System.Windows.Forms.Label lblDocNo;
        private System.Windows.Forms.TextBox txtDocumentNo;
        private System.Windows.Forms.Label lblDocDate;
        private AlRowad_ERP.UI.Controls.AlRowadDateTextBox dtpDocumentDate;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.GroupBox grpDetails;
        private AlRowad_ERP.UI.Controls.AlRowadAccountsGrid dgvOpeningDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_AccountId;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_AccountName;
        private System.Windows.Forms.DataGridViewComboBoxColumn Col_Currency;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ExchangeRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ForeignDebit;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ForeignCredit;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Debit;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Credit;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Memo;
        private System.Windows.Forms.Panel pnlTotals;
        private System.Windows.Forms.Label lblDebitTitle;
        private System.Windows.Forms.Label lblCreditTitle;
        private System.Windows.Forms.Label lblTotalDebitVal;
        private System.Windows.Forms.Label lblTotalCreditVal;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtSubAccFrom;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtMainAccTo;
        private System.Windows.Forms.TextBox txtMainAccFrom;
        private System.Windows.Forms.TextBox txtSubAccTo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbFilterCurrency;
        private System.Windows.Forms.TextBox txtQuickSearch;
    }
}