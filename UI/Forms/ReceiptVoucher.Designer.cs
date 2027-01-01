namespace AlRowad_ERP.Forms
{
    partial class ReceiptVoucher
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.Label voucher_NoLabel;
            System.Windows.Forms.Label voucher_DateLabel;
            System.Windows.Forms.Label doc_Type_IDLabel;
            System.Windows.Forms.Label box_Acc_IDLabel;
            System.Windows.Forms.Label amountLabel;
            System.Windows.Forms.Label cur_IDLabel;
            System.Windows.Forms.Label notesLabel;
            System.Windows.Forms.Label is_PostedLabel;
            System.Windows.Forms.Label label6;
            System.Windows.Forms.Label label7;
            System.Windows.Forms.Label label9;
            System.Windows.Forms.Label label10;
            System.Windows.Forms.Label label11;
            System.Windows.Forms.Label label12;
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.split_RV = new System.Windows.Forms.SplitContainer();
            this.rbtnCash = new System.Windows.Forms.CheckBox();
            this.rbtnBank = new System.Windows.Forms.CheckBox();
            this.voucher_DateDateTimePicker = new AlRowad_ERP.UI.Controls.AlRowadDateTextBox();
            this.amount_ForeignTextBox = new AlRowad_ERP.UI.Controls.AlRowadNumericTextBox();
            this.exchange_RateTextBox = new AlRowad_ERP.UI.Controls.AlRowadNumericTextBox();
            this.amountTextBox = new AlRowad_ERP.UI.Controls.AlRowadNumericTextBox();
            this.voucher_NoTextBox = new System.Windows.Forms.TextBox();
            this.doc_Type_IDComboBox = new System.Windows.Forms.ComboBox();
            this.box_Acc_IDComboBox = new System.Windows.Forms.ComboBox();
            this.cur_IDComboBox = new System.Windows.Forms.ComboBox();
            this.notesTextBox = new System.Windows.Forms.TextBox();
            this.is_PostedCheckBox = new System.Windows.Forms.CheckBox();
            this.grid_Details = new AlRowad_ERP.UI.Controls.AlRowadDataGridView();
            this.Acc_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Acc_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Notes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cur_ID = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Exchange_Rate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Amount_Foreign = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Amount_Credit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cost_Center_ID = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.AlRowadToolBar = new AlRowad_ERP.UI.Controls.AlRowadToolBar();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlTotalsBar = new System.Windows.Forms.Panel();
            this.pnlAuditBar = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.txt_Difference = new System.Windows.Forms.TextBox();
            this.txt_UpdatedAt = new System.Windows.Forms.TextBox();
            this.txt_UpdatedBy = new System.Windows.Forms.TextBox();
            this.txt_CreatedAt = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.total_grid = new System.Windows.Forms.TextBox();
            this.txt_CreatedBy = new System.Windows.Forms.TextBox();
            voucher_NoLabel = new System.Windows.Forms.Label();
            voucher_DateLabel = new System.Windows.Forms.Label();
            doc_Type_IDLabel = new System.Windows.Forms.Label();
            box_Acc_IDLabel = new System.Windows.Forms.Label();
            amountLabel = new System.Windows.Forms.Label();
            cur_IDLabel = new System.Windows.Forms.Label();
            notesLabel = new System.Windows.Forms.Label();
            is_PostedLabel = new System.Windows.Forms.Label();
            label6 = new System.Windows.Forms.Label();
            label7 = new System.Windows.Forms.Label();
            label9 = new System.Windows.Forms.Label();
            label10 = new System.Windows.Forms.Label();
            label11 = new System.Windows.Forms.Label();
            label12 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.split_RV)).BeginInit();
            this.split_RV.Panel1.SuspendLayout();
            this.split_RV.Panel2.SuspendLayout();
            this.split_RV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_Details)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlTotalsBar.SuspendLayout();
            this.pnlAuditBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // voucher_NoLabel
            // 
            voucher_NoLabel.Location = new System.Drawing.Point(1070, 10);
            voucher_NoLabel.Name = "voucher_NoLabel";
            voucher_NoLabel.Size = new System.Drawing.Size(74, 22);
            voucher_NoLabel.TabIndex = 2;
            voucher_NoLabel.Text = "رقم السند:";
            voucher_NoLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            voucher_NoLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // voucher_DateLabel
            // 
            voucher_DateLabel.Location = new System.Drawing.Point(454, 10);
            voucher_DateLabel.Name = "voucher_DateLabel";
            voucher_DateLabel.Size = new System.Drawing.Size(62, 22);
            voucher_DateLabel.TabIndex = 4;
            voucher_DateLabel.Text = "التاريخ:";
            voucher_DateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            voucher_DateLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // doc_Type_IDLabel
            // 
            doc_Type_IDLabel.Location = new System.Drawing.Point(858, 10);
            doc_Type_IDLabel.Name = "doc_Type_IDLabel";
            doc_Type_IDLabel.Size = new System.Drawing.Size(76, 22);
            doc_Type_IDLabel.TabIndex = 6;
            doc_Type_IDLabel.Text = "نوع السند:";
            doc_Type_IDLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            doc_Type_IDLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // box_Acc_IDLabel
            // 
            box_Acc_IDLabel.Location = new System.Drawing.Point(1042, 40);
            box_Acc_IDLabel.Name = "box_Acc_IDLabel";
            box_Acc_IDLabel.Size = new System.Drawing.Size(102, 22);
            box_Acc_IDLabel.TabIndex = 8;
            box_Acc_IDLabel.Text = "الصندوق / البنك:";
            box_Acc_IDLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            box_Acc_IDLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // amountLabel
            // 
            amountLabel.Location = new System.Drawing.Point(1070, 70);
            amountLabel.Name = "amountLabel";
            amountLabel.Size = new System.Drawing.Size(74, 22);
            amountLabel.TabIndex = 12;
            amountLabel.Text = "المبلغ:";
            amountLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            amountLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // cur_IDLabel
            // 
            cur_IDLabel.Location = new System.Drawing.Point(710, 40);
            cur_IDLabel.Name = "cur_IDLabel";
            cur_IDLabel.Size = new System.Drawing.Size(54, 22);
            cur_IDLabel.TabIndex = 14;
            cur_IDLabel.Text = "العملة:";
            cur_IDLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            cur_IDLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // notesLabel
            // 
            notesLabel.Location = new System.Drawing.Point(804, 70);
            notesLabel.Name = "notesLabel";
            notesLabel.Size = new System.Drawing.Size(60, 22);
            notesLabel.TabIndex = 18;
            notesLabel.Text = "البيان:";
            notesLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            notesLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // is_PostedLabel
            // 
            is_PostedLabel.Location = new System.Drawing.Point(70, 10);
            is_PostedLabel.Name = "is_PostedLabel";
            is_PostedLabel.Size = new System.Drawing.Size(50, 22);
            is_PostedLabel.TabIndex = 20;
            is_PostedLabel.Text = "مرحل";
            is_PostedLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            is_PostedLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            // 
            // label6
            // 
            label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            label6.Location = new System.Drawing.Point(1070, 31);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(94, 22);
            label6.TabIndex = 72;
            label6.Text = "تاريخ الإدخال:";
            label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            label7.Location = new System.Drawing.Point(680, 31);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(96, 22);
            label7.TabIndex = 71;
            label7.Text = "تاريخ التعديل:";
            label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            label9.Visible = false;
            label9.Location = new System.Drawing.Point(0, 0);
            label9.Name = "label9";
            label9.Size = new System.Drawing.Size(10, 10);
            // 
            // label10
            // 
            label10.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            label10.Location = new System.Drawing.Point(1070, 6);
            label10.Name = "label10";
            label10.Size = new System.Drawing.Size(94, 22);
            label10.TabIndex = 69;
            label10.Text = "مدخل السجل:";
            label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label11
            // 
            label11.Visible = false;
            label11.Location = new System.Drawing.Point(0, 0);
            label11.Name = "label11";
            label11.Size = new System.Drawing.Size(10, 10);
            // 
            // label12
            // 
            label12.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            label12.Location = new System.Drawing.Point(680, 6);
            label12.Name = "label12";
            label12.Size = new System.Drawing.Size(96, 22);
            label12.TabIndex = 68;
            label12.Text = "معدل السجل:";
            label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // split_RV
            // 
            this.split_RV.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.split_RV.Location = new System.Drawing.Point(12, 58);
            this.split_RV.Name = "split_RV";
            this.split_RV.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // split_RV.Panel1
            // 
            this.split_RV.Panel1.AutoScroll = true;
            this.split_RV.Panel1.Controls.Add(this.rbtnCash);
            this.split_RV.Panel1.Controls.Add(this.rbtnBank);
            this.split_RV.Panel1.Controls.Add(this.voucher_DateDateTimePicker);
            this.split_RV.Panel1.Controls.Add(this.amount_ForeignTextBox);
            this.split_RV.Panel1.Controls.Add(this.exchange_RateTextBox);
            this.split_RV.Panel1.Controls.Add(this.amountTextBox);
            this.split_RV.Panel1.Controls.Add(voucher_NoLabel);
            this.split_RV.Panel1.Controls.Add(this.voucher_NoTextBox);
            this.split_RV.Panel1.Controls.Add(voucher_DateLabel);
            this.split_RV.Panel1.Controls.Add(doc_Type_IDLabel);
            this.split_RV.Panel1.Controls.Add(this.doc_Type_IDComboBox);
            this.split_RV.Panel1.Controls.Add(box_Acc_IDLabel);
            this.split_RV.Panel1.Controls.Add(this.box_Acc_IDComboBox);
            this.split_RV.Panel1.Controls.Add(amountLabel);
            this.split_RV.Panel1.Controls.Add(cur_IDLabel);
            this.split_RV.Panel1.Controls.Add(this.cur_IDComboBox);
            this.split_RV.Panel1.Controls.Add(notesLabel);
            this.split_RV.Panel1.Controls.Add(this.notesTextBox);
            this.split_RV.Panel1.Controls.Add(is_PostedLabel);
            this.split_RV.Panel1.Controls.Add(this.is_PostedCheckBox);
            this.split_RV.Panel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            // 
            // split_RV.Panel2
            // 
            this.split_RV.Panel2.Controls.Add(this.grid_Details);
            this.split_RV.Panel2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.split_RV.Size = new System.Drawing.Size(1156, 518);
            this.split_RV.SplitterDistance = 104;
            this.split_RV.SplitterWidth = 4;
            this.split_RV.TabIndex = 0;
            // 
            // rbtnCash
            // 
            this.rbtnCash.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.rbtnCash.Location = new System.Drawing.Point(622, 9);
            this.rbtnCash.Name = "rbtnCash";
            this.rbtnCash.Size = new System.Drawing.Size(68, 22);
            this.rbtnCash.TabIndex = 28;
            this.rbtnCash.Text = "نقدي";
            this.rbtnCash.UseVisualStyleBackColor = true;
            // 
            // rbtnBank
            // 
            this.rbtnBank.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.rbtnBank.Location = new System.Drawing.Point(548, 9);
            this.rbtnBank.Name = "rbtnBank";
            this.rbtnBank.Size = new System.Drawing.Size(68, 22);
            this.rbtnBank.TabIndex = 27;
            this.rbtnBank.Text = "بنكي";
            this.rbtnBank.UseVisualStyleBackColor = true;
            // 
            // voucher_DateDateTimePicker
            // 
            this.voucher_DateDateTimePicker.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.voucher_DateDateTimePicker.DateValue = new System.DateTime(2026, 7, 20, 0, 0, 0, 0);
            this.voucher_DateDateTimePicker.Location = new System.Drawing.Point(314, 8);
            this.voucher_DateDateTimePicker.MaxLength = 10;
            this.voucher_DateDateTimePicker.Name = "voucher_DateDateTimePicker";
            this.voucher_DateDateTimePicker.Size = new System.Drawing.Size(134, 24);
            this.voucher_DateDateTimePicker.TabIndex = 26;
            this.voucher_DateDateTimePicker.Text = "20/07/2026";
            this.voucher_DateDateTimePicker.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // amount_ForeignTextBox
            // 
            this.amount_ForeignTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.amount_ForeignTextBox.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.amount_ForeignTextBox.Location = new System.Drawing.Point(314, 38);
            this.amount_ForeignTextBox.Name = "amount_ForeignTextBox";
            this.amount_ForeignTextBox.Size = new System.Drawing.Size(124, 24);
            this.amount_ForeignTextBox.TabIndex = 25;
            this.amount_ForeignTextBox.Text = "0.00";
            this.amount_ForeignTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // exchange_RateTextBox
            // 
            this.exchange_RateTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.exchange_RateTextBox.FormatCategory = AlRowad_ERP.Core.NumericCategory.ExchangeRate;
            this.exchange_RateTextBox.Location = new System.Drawing.Point(446, 38);
            this.exchange_RateTextBox.Name = "exchange_RateTextBox";
            this.exchange_RateTextBox.Size = new System.Drawing.Size(118, 24);
            this.exchange_RateTextBox.TabIndex = 24;
            this.exchange_RateTextBox.Text = "0.00";
            this.exchange_RateTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // amountTextBox
            // 
            this.amountTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.amountTextBox.FormatCategory = AlRowad_ERP.Core.NumericCategory.AccountingAmount;
            this.amountTextBox.Location = new System.Drawing.Point(878, 68);
            this.amountTextBox.Name = "amountTextBox";
            this.amountTextBox.Size = new System.Drawing.Size(186, 24);
            this.amountTextBox.TabIndex = 23;
            this.amountTextBox.Text = "0.00";
            this.amountTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // voucher_NoTextBox
            // 
            this.voucher_NoTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.voucher_NoTextBox.Location = new System.Drawing.Point(944, 8);
            this.voucher_NoTextBox.Name = "voucher_NoTextBox";
            this.voucher_NoTextBox.Size = new System.Drawing.Size(120, 24);
            this.voucher_NoTextBox.TabIndex = 3;
            this.voucher_NoTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // doc_Type_IDComboBox
            // 
            this.doc_Type_IDComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.doc_Type_IDComboBox.FormattingEnabled = true;
            this.doc_Type_IDComboBox.Location = new System.Drawing.Point(704, 8);
            this.doc_Type_IDComboBox.Name = "doc_Type_IDComboBox";
            this.doc_Type_IDComboBox.Size = new System.Drawing.Size(148, 24);
            this.doc_Type_IDComboBox.TabIndex = 7;
            // 
            // box_Acc_IDComboBox
            // 
            this.box_Acc_IDComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.box_Acc_IDComboBox.FormattingEnabled = true;
            this.box_Acc_IDComboBox.Location = new System.Drawing.Point(776, 38);
            this.box_Acc_IDComboBox.Name = "box_Acc_IDComboBox";
            this.box_Acc_IDComboBox.Size = new System.Drawing.Size(260, 24);
            this.box_Acc_IDComboBox.TabIndex = 9;
            // 
            // cur_IDComboBox
            // 
            this.cur_IDComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cur_IDComboBox.FormattingEnabled = true;
            this.cur_IDComboBox.Location = new System.Drawing.Point(572, 38);
            this.cur_IDComboBox.Name = "cur_IDComboBox";
            this.cur_IDComboBox.Size = new System.Drawing.Size(132, 24);
            this.cur_IDComboBox.TabIndex = 15;
            // 
            // notesTextBox
            // 
            this.notesTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.notesTextBox.Location = new System.Drawing.Point(16, 68);
            this.notesTextBox.Name = "notesTextBox";
            this.notesTextBox.Size = new System.Drawing.Size(782, 24);
            this.notesTextBox.TabIndex = 19;
            // 
            // is_PostedCheckBox
            // 
            this.is_PostedCheckBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.is_PostedCheckBox.Location = new System.Drawing.Point(36, 9);
            this.is_PostedCheckBox.Name = "is_PostedCheckBox";
            this.is_PostedCheckBox.Size = new System.Drawing.Size(28, 24);
            this.is_PostedCheckBox.TabIndex = 21;
            this.is_PostedCheckBox.UseVisualStyleBackColor = true;
            // 
            // grid_Details
            // 
            this.grid_Details.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid_Details.BackgroundColor = System.Drawing.Color.White;
            this.grid_Details.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grid_Details.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.grid_Details.ColumnHeadersHeight = 32;
            this.grid_Details.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grid_Details.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Acc_ID,
            this.Acc_Name,
            this.Notes,
            this.Cur_ID,
            this.Exchange_Rate,
            this.Amount_Foreign,
            this.Amount_Credit,
            this.Cost_Center_ID});
            this.grid_Details.Cursor = System.Windows.Forms.Cursors.Default;
            this.grid_Details.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid_Details.EnableHeadersVisualStyles = false;
            this.grid_Details.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.grid_Details.Location = new System.Drawing.Point(0, 0);
            this.grid_Details.Name = "grid_Details";
            this.grid_Details.RowHeadersVisible = false;
            this.grid_Details.RowHeadersWidth = 42;
            this.grid_Details.RowTemplate.Height = 25;
            this.grid_Details.Size = new System.Drawing.Size(1156, 410);
            this.grid_Details.TabIndex = 0;
            // 
            // Acc_ID
            // 
            this.Acc_ID.FillWeight = 85F;
            this.Acc_ID.HeaderText = "رقم الحساب";
            this.Acc_ID.MinimumWidth = 80;
            this.Acc_ID.Name = "Acc_ID";
            // 
            // Acc_Name
            // 
            this.Acc_Name.FillWeight = 140F;
            this.Acc_Name.HeaderText = "اسم الحساب";
            this.Acc_Name.MinimumWidth = 110;
            this.Acc_Name.Name = "Acc_Name";
            // 
            // Notes
            // 
            this.Notes.FillWeight = 150F;
            this.Notes.HeaderText = "البيان";
            this.Notes.MinimumWidth = 110;
            this.Notes.Name = "Notes";
            // 
            // Cur_ID
            // 
            this.Cur_ID.FillWeight = 75F;
            this.Cur_ID.HeaderText = "العملة";
            this.Cur_ID.MinimumWidth = 70;
            this.Cur_ID.Name = "Cur_ID";
            this.Cur_ID.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Cur_ID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Exchange_Rate
            // 
            this.Exchange_Rate.FillWeight = 75F;
            this.Exchange_Rate.HeaderText = "سعر الصرف";
            this.Exchange_Rate.MinimumWidth = 70;
            this.Exchange_Rate.Name = "Exchange_Rate";
            // 
            // Amount_Foreign
            // 
            this.Amount_Foreign.FillWeight = 90F;
            this.Amount_Foreign.HeaderText = "المبلغ (أجنبي)";
            this.Amount_Foreign.MinimumWidth = 80;
            this.Amount_Foreign.Name = "Amount_Foreign";
            // 
            // Amount_Credit
            // 
            this.Amount_Credit.FillWeight = 95F;
            this.Amount_Credit.HeaderText = "المبلغ(دائن)";
            this.Amount_Credit.MinimumWidth = 85;
            this.Amount_Credit.Name = "Amount_Credit";
            // 
            // Cost_Center_ID
            // 
            this.Cost_Center_ID.FillWeight = 95F;
            this.Cost_Center_ID.HeaderText = "مركز التكلفة";
            this.Cost_Center_ID.MinimumWidth = 85;
            this.Cost_Center_ID.Name = "Cost_Center_ID";
            // 
            // AlRowadToolBar
            // 
            this.AlRowadToolBar.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.AlRowadToolBar.BackColor = System.Drawing.Color.Transparent;
            this.AlRowadToolBar.Cursor = System.Windows.Forms.Cursors.Default;
            this.AlRowadToolBar.Location = new System.Drawing.Point(98, 6);
            this.AlRowadToolBar.Name = "AlRowadToolBar";
            this.AlRowadToolBar.Size = new System.Drawing.Size(984, 48);
            this.AlRowadToolBar.TabIndex = 1;
            // 
            // pnlTotalsBar
            // 
            this.pnlTotalsBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlTotalsBar.Controls.Add(this.label8);
            this.pnlTotalsBar.Controls.Add(this.txt_Difference);
            this.pnlTotalsBar.Controls.Add(this.label13);
            this.pnlTotalsBar.Controls.Add(this.total_grid);
            this.pnlTotalsBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTotalsBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTotalsBar.Name = "pnlTotalsBar";
            this.pnlTotalsBar.Size = new System.Drawing.Size(1180, 38);
            this.pnlTotalsBar.TabIndex = 0;
            this.pnlTotalsBar.Tag = "ONYX_TOTALS_BAR";
            // 
            // pnlAuditBar
            // 
            this.pnlAuditBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this.pnlAuditBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAuditBar.Controls.Add(label6);
            this.pnlAuditBar.Controls.Add(label7);
            this.pnlAuditBar.Controls.Add(label10);
            this.pnlAuditBar.Controls.Add(label12);
            this.pnlAuditBar.Controls.Add(this.txt_UpdatedBy);
            this.pnlAuditBar.Controls.Add(this.txt_UpdatedAt);
            this.pnlAuditBar.Controls.Add(this.txt_CreatedBy);
            this.pnlAuditBar.Controls.Add(this.txt_CreatedAt);
            this.pnlAuditBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAuditBar.Location = new System.Drawing.Point(0, 38);
            this.pnlAuditBar.Name = "pnlAuditBar";
            this.pnlAuditBar.Size = new System.Drawing.Size(1180, 58);
            this.pnlAuditBar.TabIndex = 1;
            this.pnlAuditBar.Tag = "ONYX_AUDIT_FOOTER";
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(label9);
            this.panel1.Controls.Add(label11);
            this.panel1.Controls.Add(this.pnlAuditBar);
            this.panel1.Controls.Add(this.pnlTotalsBar);
            this.panel1.Location = new System.Drawing.Point(0, 584);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1180, 96);
            this.panel1.TabIndex = 72;
            // 
            // label8
            // 
            this.label8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.label8.Location = new System.Drawing.Point(462, 8);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(64, 22);
            this.label8.TabIndex = 73;
            this.label8.Text = "الفارق:";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Difference
            // 
            this.txt_Difference.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txt_Difference.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txt_Difference.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.txt_Difference.Location = new System.Drawing.Point(296, 7);
            this.txt_Difference.Name = "txt_Difference";
            this.txt_Difference.ReadOnly = true;
            this.txt_Difference.Size = new System.Drawing.Size(160, 24);
            this.txt_Difference.TabIndex = 4;
            this.txt_Difference.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_UpdatedAt
            // 
            this.txt_UpdatedAt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_UpdatedAt.Location = new System.Drawing.Point(412, 31);
            this.txt_UpdatedAt.Name = "txt_UpdatedAt";
            this.txt_UpdatedAt.ReadOnly = true;
            this.txt_UpdatedAt.Size = new System.Drawing.Size(262, 22);
            this.txt_UpdatedAt.TabIndex = 65;
            this.txt_UpdatedAt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_UpdatedBy
            // 
            this.txt_UpdatedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_UpdatedBy.Location = new System.Drawing.Point(412, 5);
            this.txt_UpdatedBy.Name = "txt_UpdatedBy";
            this.txt_UpdatedBy.ReadOnly = true;
            this.txt_UpdatedBy.Size = new System.Drawing.Size(262, 22);
            this.txt_UpdatedBy.TabIndex = 66;
            this.txt_UpdatedBy.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_CreatedAt
            // 
            this.txt_CreatedAt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_CreatedAt.Location = new System.Drawing.Point(802, 31);
            this.txt_CreatedAt.Name = "txt_CreatedAt";
            this.txt_CreatedAt.ReadOnly = true;
            this.txt_CreatedAt.Size = new System.Drawing.Size(262, 22);
            this.txt_CreatedAt.TabIndex = 64;
            this.txt_CreatedAt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label13
            // 
            this.label13.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.label13.Location = new System.Drawing.Point(200, 8);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(76, 22);
            this.label13.TabIndex = 2;
            this.label13.Text = "الإجمالي:";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // total_grid
            // 
            this.total_grid.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.total_grid.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.total_grid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.total_grid.Location = new System.Drawing.Point(24, 7);
            this.total_grid.Name = "total_grid";
            this.total_grid.ReadOnly = true;
            this.total_grid.Size = new System.Drawing.Size(170, 24);
            this.total_grid.TabIndex = 3;
            this.total_grid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_CreatedBy
            // 
            this.txt_CreatedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_CreatedBy.Location = new System.Drawing.Point(802, 5);
            this.txt_CreatedBy.Name = "txt_CreatedBy";
            this.txt_CreatedBy.ReadOnly = true;
            this.txt_CreatedBy.Size = new System.Drawing.Size(262, 22);
            this.txt_CreatedBy.TabIndex = 63;
            this.txt_CreatedBy.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // ReceiptVoucher
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.MintCream;
            this.ClientSize = new System.Drawing.Size(1180, 680);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.AlRowadToolBar);
            this.Controls.Add(this.split_RV);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1000, 560);
            this.Name = "ReceiptVoucher";
            this.Text = "سند قبض";
            this.split_RV.Panel1.ResumeLayout(false);
            this.split_RV.Panel1.PerformLayout();
            this.split_RV.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.split_RV)).EndInit();
            this.split_RV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid_Details)).EndInit();
            this.pnlTotalsBar.ResumeLayout(false);
            this.pnlTotalsBar.PerformLayout();
            this.pnlAuditBar.ResumeLayout(false);
            this.pnlAuditBar.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer split_RV;
        private System.Windows.Forms.TextBox voucher_NoTextBox;
        private System.Windows.Forms.ComboBox doc_Type_IDComboBox;
        private System.Windows.Forms.ComboBox box_Acc_IDComboBox;
        private System.Windows.Forms.ComboBox cur_IDComboBox;
        private System.Windows.Forms.TextBox notesTextBox;
        private System.Windows.Forms.CheckBox is_PostedCheckBox;
        private UI.Controls.AlRowadToolBar AlRowadToolBar;
        private AlRowad_ERP.UI.Controls.AlRowadDataGridView grid_Details;
        private System.Windows.Forms.DataGridViewTextBoxColumn Acc_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Acc_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn Notes;
        private System.Windows.Forms.DataGridViewComboBoxColumn Cur_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Exchange_Rate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Amount_Foreign;
        private System.Windows.Forms.DataGridViewTextBoxColumn Amount_Credit;
        private System.Windows.Forms.DataGridViewComboBoxColumn Cost_Center_ID;
        private UI.Controls.AlRowadNumericTextBox amountTextBox;
        private UI.Controls.AlRowadNumericTextBox exchange_RateTextBox;
        private UI.Controls.AlRowadNumericTextBox amount_ForeignTextBox;
        private UI.Controls.AlRowadDateTextBox voucher_DateDateTimePicker;
        private System.Windows.Forms.CheckBox rbtnCash;
        private System.Windows.Forms.CheckBox rbtnBank;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnlTotalsBar;
        private System.Windows.Forms.Panel pnlAuditBar;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txt_Difference;
        private System.Windows.Forms.TextBox txt_UpdatedAt;
        private System.Windows.Forms.TextBox txt_UpdatedBy;
        private System.Windows.Forms.TextBox txt_CreatedAt;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox total_grid;
        private System.Windows.Forms.TextBox txt_CreatedBy;
    }
}