namespace AlRowad_ERP.Forms
{
    partial class Frm_QuickAccountReview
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lbl_NetBalance = new System.Windows.Forms.Label();
            this.btn_Refresh = new System.Windows.Forms.Button();
            this.btn_SearchAcc = new System.Windows.Forms.Button();
            this.txt_AccName = new System.Windows.Forms.TextBox();
            this.txt_AccID = new System.Windows.Forms.TextBox();
            this.lbl_Acc = new System.Windows.Forms.Label();
            this.dgv_Movements = new AlRowad_ERP.UI.Controls.AlRowadDataGridView();
            this.pnl_Bottom = new System.Windows.Forms.Panel();
            this.btn_Payment = new System.Windows.Forms.Button();
            this.btn_Receipt = new System.Windows.Forms.Button();
            this.txt_Notes = new System.Windows.Forms.TextBox();
            this.lbl_Notes = new System.Windows.Forms.Label();
            this.cmb_Currency = new System.Windows.Forms.ComboBox();
            this.txt_Amount = new System.Windows.Forms.TextBox();
            this.lbl_Amount = new System.Windows.Forms.Label();
            this.btn_ChangeCounterAcc = new System.Windows.Forms.Button();
            this.txt_CounterAccName = new System.Windows.Forms.TextBox();
            this.txt_CounterAccID = new System.Windows.Forms.TextBox();
            this.lbl_CounterAcc = new System.Windows.Forms.Label();
            this.dtp_TransDate = new AlRowad_ERP.UI.Controls.AlRowadDateTextBox();
            this.dtp_FromDate = new AlRowad_ERP.UI.Controls.AlRowadDateTextBox();
            this.dtp_ToDate = new AlRowad_ERP.UI.Controls.AlRowadDateTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_CancelEdit = new System.Windows.Forms.Button();
            this.btn_DeleteVoucher = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Movements)).BeginInit();
            this.pnl_Bottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_NetBalance
            // 
            this.lbl_NetBalance.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lbl_NetBalance.ForeColor = System.Drawing.Color.Red;
            this.lbl_NetBalance.Location = new System.Drawing.Point(12, 11);
            this.lbl_NetBalance.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_NetBalance.Name = "lbl_NetBalance";
            this.lbl_NetBalance.Size = new System.Drawing.Size(548, 42);
            this.lbl_NetBalance.TabIndex = 0;
            this.lbl_NetBalance.Text = "الرصيد: 0.00";
            this.lbl_NetBalance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btn_Refresh.Location = new System.Drawing.Point(936, 148);
            this.btn_Refresh.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(76, 35);
            this.btn_Refresh.TabIndex = 3;
            this.btn_Refresh.Text = "تحديث";
            this.btn_Refresh.UseVisualStyleBackColor = true;
            // 
            // btn_SearchAcc
            // 
            this.btn_SearchAcc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btn_SearchAcc.Location = new System.Drawing.Point(953, 65);
            this.btn_SearchAcc.Margin = new System.Windows.Forms.Padding(4);
            this.btn_SearchAcc.Name = "btn_SearchAcc";
            this.btn_SearchAcc.Size = new System.Drawing.Size(59, 32);
            this.btn_SearchAcc.TabIndex = 2;
            this.btn_SearchAcc.Text = "بحث";
            this.btn_SearchAcc.UseVisualStyleBackColor = true;
            // 
            // txt_AccName
            // 
            this.txt_AccName.BackColor = System.Drawing.Color.AliceBlue;
            this.txt_AccName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.txt_AccName.Location = new System.Drawing.Point(473, 64);
            this.txt_AccName.Margin = new System.Windows.Forms.Padding(4);
            this.txt_AccName.Name = "txt_AccName";
            this.txt_AccName.ReadOnly = true;
            this.txt_AccName.Size = new System.Drawing.Size(472, 34);
            this.txt_AccName.TabIndex = 1;
            // 
            // txt_AccID
            // 
            this.txt_AccID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_AccID.Location = new System.Drawing.Point(295, 65);
            this.txt_AccID.Margin = new System.Windows.Forms.Padding(4);
            this.txt_AccID.Name = "txt_AccID";
            this.txt_AccID.Size = new System.Drawing.Size(170, 34);
            this.txt_AccID.TabIndex = 0;
            // 
            // lbl_Acc
            // 
            this.lbl_Acc.AutoSize = true;
            this.lbl_Acc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Acc.Location = new System.Drawing.Point(200, 69);
            this.lbl_Acc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Acc.Name = "lbl_Acc";
            this.lbl_Acc.Size = new System.Drawing.Size(87, 28);
            this.lbl_Acc.TabIndex = 4;
            this.lbl_Acc.Text = "الحساب :";
            // 
            // dgv_Movements
            // 
            this.dgv_Movements.AllowUserToAddRows = false;
            this.dgv_Movements.AllowUserToDeleteRows = false;
            this.dgv_Movements.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_Movements.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgv_Movements.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv_Movements.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            this.dgv_Movements.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_Movements.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_Movements.ColumnHeadersHeight = 34;
            this.dgv_Movements.EnableHeadersVisualStyles = false;
            this.dgv_Movements.Location = new System.Drawing.Point(0, 243);
            this.dgv_Movements.Margin = new System.Windows.Forms.Padding(4);
            this.dgv_Movements.Name = "dgv_Movements";
            this.dgv_Movements.ReadOnly = true;
            this.dgv_Movements.RowHeadersVisible = false;
            this.dgv_Movements.RowHeadersWidth = 62;
            this.dgv_Movements.RowTemplate.Height = 30;
            this.dgv_Movements.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Movements.Size = new System.Drawing.Size(1680, 533);
            this.dgv_Movements.TabIndex = 1;
            // 
            // pnl_Bottom
            // 
            this.pnl_Bottom.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_Bottom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl_Bottom.Controls.Add(this.lbl_NetBalance);
            this.pnl_Bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_Bottom.Location = new System.Drawing.Point(0, 776);
            this.pnl_Bottom.Margin = new System.Windows.Forms.Padding(4);
            this.pnl_Bottom.Name = "pnl_Bottom";
            this.pnl_Bottom.Size = new System.Drawing.Size(1680, 63);
            this.pnl_Bottom.TabIndex = 2;
            // 
            // btn_Payment
            // 
            this.btn_Payment.BackColor = System.Drawing.Color.MidnightBlue;
            this.btn_Payment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Payment.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btn_Payment.ForeColor = System.Drawing.Color.White;
            this.btn_Payment.Location = new System.Drawing.Point(365, 189);
            this.btn_Payment.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Payment.Name = "btn_Payment";
            this.btn_Payment.Size = new System.Drawing.Size(100, 35);
            this.btn_Payment.TabIndex = 7;
            this.btn_Payment.Text = "عليه ▼";
            this.btn_Payment.UseVisualStyleBackColor = false;
            // 
            // btn_Receipt
            // 
            this.btn_Receipt.BackColor = System.Drawing.Color.MidnightBlue;
            this.btn_Receipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Receipt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btn_Receipt.ForeColor = System.Drawing.Color.White;
            this.btn_Receipt.Location = new System.Drawing.Point(474, 189);
            this.btn_Receipt.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Receipt.Name = "btn_Receipt";
            this.btn_Receipt.Size = new System.Drawing.Size(100, 35);
            this.btn_Receipt.TabIndex = 6;
            this.btn_Receipt.Text = "له ▲";
            this.btn_Receipt.UseVisualStyleBackColor = false;
            // 
            // txt_Notes
            // 
            this.txt_Notes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_Notes.Location = new System.Drawing.Point(295, 147);
            this.txt_Notes.Margin = new System.Windows.Forms.Padding(4);
            this.txt_Notes.Name = "txt_Notes";
            this.txt_Notes.Size = new System.Drawing.Size(633, 34);
            this.txt_Notes.TabIndex = 5;
            // 
            // lbl_Notes
            // 
            this.lbl_Notes.AutoSize = true;
            this.lbl_Notes.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbl_Notes.Location = new System.Drawing.Point(229, 153);
            this.lbl_Notes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Notes.Name = "lbl_Notes";
            this.lbl_Notes.Size = new System.Drawing.Size(58, 25);
            this.lbl_Notes.TabIndex = 8;
            this.lbl_Notes.Text = "البيان:";
            // 
            // cmb_Currency
            // 
            this.cmb_Currency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Currency.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmb_Currency.FormattingEnabled = true;
            this.cmb_Currency.Location = new System.Drawing.Point(473, 103);
            this.cmb_Currency.Margin = new System.Windows.Forms.Padding(4);
            this.cmb_Currency.Name = "cmb_Currency";
            this.cmb_Currency.Size = new System.Drawing.Size(131, 36);
            this.cmb_Currency.TabIndex = 4;
            // 
            // txt_Amount
            // 
            this.txt_Amount.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.txt_Amount.Location = new System.Drawing.Point(295, 104);
            this.txt_Amount.Margin = new System.Windows.Forms.Padding(4);
            this.txt_Amount.Name = "txt_Amount";
            this.txt_Amount.Size = new System.Drawing.Size(170, 35);
            this.txt_Amount.TabIndex = 3;
            this.txt_Amount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_Amount
            // 
            this.lbl_Amount.AutoSize = true;
            this.lbl_Amount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbl_Amount.Location = new System.Drawing.Point(225, 111);
            this.lbl_Amount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Amount.Name = "lbl_Amount";
            this.lbl_Amount.Size = new System.Drawing.Size(62, 25);
            this.lbl_Amount.TabIndex = 10;
            this.lbl_Amount.Text = "المبلغ:";
            // 
            // btn_ChangeCounterAcc
            // 
            this.btn_ChangeCounterAcc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btn_ChangeCounterAcc.Location = new System.Drawing.Point(812, 19);
            this.btn_ChangeCounterAcc.Margin = new System.Windows.Forms.Padding(4);
            this.btn_ChangeCounterAcc.Name = "btn_ChangeCounterAcc";
            this.btn_ChangeCounterAcc.Size = new System.Drawing.Size(24, 39);
            this.btn_ChangeCounterAcc.TabIndex = 2;
            this.btn_ChangeCounterAcc.Text = ":";
            this.btn_ChangeCounterAcc.UseVisualStyleBackColor = true;
            // 
            // txt_CounterAccName
            // 
            this.txt_CounterAccName.BackColor = System.Drawing.Color.LightYellow;
            this.txt_CounterAccName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txt_CounterAccName.Location = new System.Drawing.Point(473, 23);
            this.txt_CounterAccName.Margin = new System.Windows.Forms.Padding(4);
            this.txt_CounterAccName.Name = "txt_CounterAccName";
            this.txt_CounterAccName.ReadOnly = true;
            this.txt_CounterAccName.Size = new System.Drawing.Size(331, 33);
            this.txt_CounterAccName.TabIndex = 1;
            // 
            // txt_CounterAccID
            // 
            this.txt_CounterAccID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_CounterAccID.Location = new System.Drawing.Point(295, 23);
            this.txt_CounterAccID.Margin = new System.Windows.Forms.Padding(4);
            this.txt_CounterAccID.Name = "txt_CounterAccID";
            this.txt_CounterAccID.Size = new System.Drawing.Size(170, 34);
            this.txt_CounterAccID.TabIndex = 0;
            // 
            // lbl_CounterAcc
            // 
            this.lbl_CounterAcc.AutoSize = true;
            this.lbl_CounterAcc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbl_CounterAcc.Location = new System.Drawing.Point(142, 29);
            this.lbl_CounterAcc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_CounterAcc.Name = "lbl_CounterAcc";
            this.lbl_CounterAcc.Size = new System.Drawing.Size(145, 25);
            this.lbl_CounterAcc.TabIndex = 11;
            this.lbl_CounterAcc.Text = "طرف القيد الآخر :";
            // 
            // dtp_TransDate
            // 
            this.dtp_TransDate.DateValue = new System.DateTime(2026, 12, 16, 0, 0, 0, 0);
            this.dtp_TransDate.Location = new System.Drawing.Point(581, 194);
            this.dtp_TransDate.MaxLength = 10;
            this.dtp_TransDate.Name = "dtp_TransDate";
            this.dtp_TransDate.Size = new System.Drawing.Size(145, 30);
            this.dtp_TransDate.TabIndex = 12;
            this.dtp_TransDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // dtp_FromDate
            // 
            this.dtp_FromDate.DateValue = new System.DateTime(2026, 12, 16, 0, 0, 0, 0);
            this.dtp_FromDate.Location = new System.Drawing.Point(659, 108);
            this.dtp_FromDate.MaxLength = 10;
            this.dtp_FromDate.Name = "dtp_FromDate";
            this.dtp_FromDate.Size = new System.Drawing.Size(145, 30);
            this.dtp_FromDate.TabIndex = 13;
            this.dtp_FromDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // dtp_ToDate
            // 
            this.dtp_ToDate.DateValue = new System.DateTime(2026, 12, 16, 0, 0, 0, 0);
            this.dtp_ToDate.Location = new System.Drawing.Point(867, 108);
            this.dtp_ToDate.MaxLength = 10;
            this.dtp_ToDate.Name = "dtp_ToDate";
            this.dtp_ToDate.Size = new System.Drawing.Size(145, 30);
            this.dtp_ToDate.TabIndex = 14;
            this.dtp_ToDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(606, 109);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 25);
            this.label1.TabIndex = 15;
            this.label1.Text = "من :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(811, 109);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(49, 25);
            this.label2.TabIndex = 16;
            this.label2.Text = "الى :";
            // 
            // btn_CancelEdit
            // 
            this.btn_CancelEdit.BackColor = System.Drawing.Color.ForestGreen;
            this.btn_CancelEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_CancelEdit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btn_CancelEdit.ForeColor = System.Drawing.Color.White;
            this.btn_CancelEdit.Location = new System.Drawing.Point(736, 192);
            this.btn_CancelEdit.Margin = new System.Windows.Forms.Padding(4);
            this.btn_CancelEdit.Name = "btn_CancelEdit";
            this.btn_CancelEdit.Size = new System.Drawing.Size(100, 43);
            this.btn_CancelEdit.TabIndex = 17;
            this.btn_CancelEdit.Text = "الغاء ↷";
            this.btn_CancelEdit.UseVisualStyleBackColor = false;
            // 
            // btn_DeleteVoucher
            // 
            this.btn_DeleteVoucher.BackColor = System.Drawing.Color.Crimson;
            this.btn_DeleteVoucher.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_DeleteVoucher.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btn_DeleteVoucher.ForeColor = System.Drawing.Color.White;
            this.btn_DeleteVoucher.Location = new System.Drawing.Point(844, 191);
            this.btn_DeleteVoucher.Margin = new System.Windows.Forms.Padding(4);
            this.btn_DeleteVoucher.Name = "btn_DeleteVoucher";
            this.btn_DeleteVoucher.Size = new System.Drawing.Size(100, 44);
            this.btn_DeleteVoucher.TabIndex = 18;
            this.btn_DeleteVoucher.Text = "حذف ⨂";
            this.btn_DeleteVoucher.UseVisualStyleBackColor = false;
            // 
            // Frm_QuickAccountReview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1680, 839);
            this.Controls.Add(this.btn_DeleteVoucher);
            this.Controls.Add(this.btn_CancelEdit);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtp_ToDate);
            this.Controls.Add(this.dtp_FromDate);
            this.Controls.Add(this.dtp_TransDate);
            this.Controls.Add(this.btn_Payment);
            this.Controls.Add(this.lbl_Acc);
            this.Controls.Add(this.btn_Receipt);
            this.Controls.Add(this.txt_AccID);
            this.Controls.Add(this.txt_Notes);
            this.Controls.Add(this.txt_AccName);
            this.Controls.Add(this.lbl_Notes);
            this.Controls.Add(this.btn_SearchAcc);
            this.Controls.Add(this.cmb_Currency);
            this.Controls.Add(this.dgv_Movements);
            this.Controls.Add(this.txt_Amount);
            this.Controls.Add(this.btn_Refresh);
            this.Controls.Add(this.lbl_Amount);
            this.Controls.Add(this.pnl_Bottom);
            this.Controls.Add(this.btn_ChangeCounterAcc);
            this.Controls.Add(this.lbl_CounterAcc);
            this.Controls.Add(this.txt_CounterAccName);
            this.Controls.Add(this.txt_CounterAccID);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Frm_QuickAccountReview";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "المراجعة السريعة والقبض / الصرف الفوري";
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Movements)).EndInit();
            this.pnl_Bottom.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lbl_Acc;
        private System.Windows.Forms.TextBox txt_AccID;
        private System.Windows.Forms.TextBox txt_AccName;
        private System.Windows.Forms.Button btn_SearchAcc;
        private System.Windows.Forms.Button btn_Refresh;
        private System.Windows.Forms.Label lbl_NetBalance;

        private AlRowad_ERP.UI.Controls.AlRowadDataGridView dgv_Movements;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Date;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_SourceID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Description;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Debit;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Credit;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_RunningBalance;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Currency;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Status;

        private System.Windows.Forms.Panel pnl_Bottom;
        private System.Windows.Forms.Label lbl_CounterAcc;
        private System.Windows.Forms.TextBox txt_CounterAccID;
        private System.Windows.Forms.TextBox txt_CounterAccName;
        private System.Windows.Forms.Button btn_ChangeCounterAcc;
        private System.Windows.Forms.Label lbl_Amount;
        private System.Windows.Forms.TextBox txt_Amount;
        private System.Windows.Forms.ComboBox cmb_Currency;
        private System.Windows.Forms.Label lbl_Notes;
        private System.Windows.Forms.TextBox txt_Notes;
        private System.Windows.Forms.Button btn_Receipt;
        private System.Windows.Forms.Button btn_Payment;
        private UI.Controls.AlRowadDateTextBox dtp_TransDate;
        private UI.Controls.AlRowadDateTextBox dtp_FromDate;
        private UI.Controls.AlRowadDateTextBox dtp_ToDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_CancelEdit;
        private System.Windows.Forms.Button btn_DeleteVoucher;
    }
}