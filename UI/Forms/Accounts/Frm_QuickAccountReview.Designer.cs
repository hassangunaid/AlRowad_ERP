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
            this.pnl_Top = new System.Windows.Forms.Panel();
            this.lbl_Acc = new System.Windows.Forms.Label();
            this.txt_AccID = new System.Windows.Forms.TextBox();
            this.txt_AccName = new System.Windows.Forms.TextBox();
            this.btn_SearchAcc = new System.Windows.Forms.Button();
            this.btn_Refresh = new System.Windows.Forms.Button();
            this.lbl_NetBalance = new System.Windows.Forms.Label();

            this.dgv_Movements = new AlRowad_ERP.UI.Controls.AlRowadDataGridView();
            this.Col_Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_SourceID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Description = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Debit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Credit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_RunningBalance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Currency = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Status = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.pnl_Bottom = new System.Windows.Forms.Panel();
            this.lbl_CounterAcc = new System.Windows.Forms.Label();
            this.txt_CounterAccID = new System.Windows.Forms.TextBox();
            this.txt_CounterAccName = new System.Windows.Forms.TextBox();
            this.btn_ChangeCounterAcc = new System.Windows.Forms.Button();
            this.lbl_Amount = new System.Windows.Forms.Label();
            this.txt_Amount = new System.Windows.Forms.TextBox();
            this.lbl_Currency = new System.Windows.Forms.Label();
            this.cmb_Currency = new System.Windows.Forms.ComboBox();
            this.lbl_Notes = new System.Windows.Forms.Label();
            this.txt_Notes = new System.Windows.Forms.TextBox();
            this.btn_Receipt = new System.Windows.Forms.Button();
            this.btn_Payment = new System.Windows.Forms.Button();

            this.pnl_Top.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Movements)).BeginInit();
            this.pnl_Bottom.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnl_Top
            // 
            this.pnl_Top.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_Top.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl_Top.Controls.Add(this.lbl_NetBalance);
            this.pnl_Top.Controls.Add(this.btn_Refresh);
            this.pnl_Top.Controls.Add(this.btn_SearchAcc);
            this.pnl_Top.Controls.Add(this.txt_AccName);
            this.pnl_Top.Controls.Add(this.txt_AccID);
            this.pnl_Top.Controls.Add(this.lbl_Acc);
            this.pnl_Top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_Top.Location = new System.Drawing.Point(0, 0);
            this.pnl_Top.Name = "pnl_Top";
            this.pnl_Top.Size = new System.Drawing.Size(1120, 68);
            this.pnl_Top.TabIndex = 0;

            this.lbl_Acc.AutoSize = true;
            this.lbl_Acc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Acc.Location = new System.Drawing.Point(1015, 22);
            this.lbl_Acc.Name = "lbl_Acc";
            this.lbl_Acc.Size = new System.Drawing.Size(85, 23);
            this.lbl_Acc.Text = "الحساب (F9):";

            this.txt_AccID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_AccID.Location = new System.Drawing.Point(870, 19);
            this.txt_AccID.Name = "txt_AccID";
            this.txt_AccID.Size = new System.Drawing.Size(135, 30);
            this.txt_AccID.TabIndex = 0;

            this.txt_AccName.BackColor = System.Drawing.Color.AliceBlue;
            this.txt_AccName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.txt_AccName.Location = new System.Drawing.Point(555, 19);
            this.txt_AccName.Name = "txt_AccName";
            this.txt_AccName.ReadOnly = true;
            this.txt_AccName.Size = new System.Drawing.Size(305, 30);
            this.txt_AccName.TabIndex = 1;

            this.btn_SearchAcc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btn_SearchAcc.Location = new System.Drawing.Point(475, 18);
            this.btn_SearchAcc.Name = "btn_SearchAcc";
            this.btn_SearchAcc.Size = new System.Drawing.Size(72, 32);
            this.btn_SearchAcc.TabIndex = 2;
            this.btn_SearchAcc.Text = "بحث";
            this.btn_SearchAcc.UseVisualStyleBackColor = true;

            this.btn_Refresh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btn_Refresh.Location = new System.Drawing.Point(390, 18);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(78, 32);
            this.btn_Refresh.TabIndex = 3;
            this.btn_Refresh.Text = "تحديث";
            this.btn_Refresh.UseVisualStyleBackColor = true;

            this.lbl_NetBalance.AutoSize = false;
            this.lbl_NetBalance.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lbl_NetBalance.ForeColor = System.Drawing.Color.DimGray;
            this.lbl_NetBalance.Location = new System.Drawing.Point(15, 18);
            this.lbl_NetBalance.Name = "lbl_NetBalance";
            this.lbl_NetBalance.Size = new System.Drawing.Size(365, 32);
            this.lbl_NetBalance.Text = "الرصيد: 0.00";
            this.lbl_NetBalance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // dgv_Movements (AlRowadDataGridView المخصص للمشروع)
            // 
            this.dgv_Movements.AllowUserToAddRows = false;
            this.dgv_Movements.AllowUserToDeleteRows = false;
            this.dgv_Movements.AllowUserToOrderColumns = false;
            this.dgv_Movements.AutoGenerateColumns = false;
            this.dgv_Movements.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.Col_Date,
                this.Col_SourceID,
                this.Col_Description,
                this.Col_Debit,
                this.Col_Credit,
                this.Col_RunningBalance,
                this.Col_Currency,
                this.Col_Status});
            this.dgv_Movements.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_Movements.Location = new System.Drawing.Point(0, 68);
            this.dgv_Movements.Name = "dgv_Movements";
            this.dgv_Movements.ReadOnly = true;
            this.dgv_Movements.RowHeadersVisible = false;
            this.dgv_Movements.RowTemplate.Height = 30;
            this.dgv_Movements.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Movements.Size = new System.Drawing.Size(1120, 442);
            this.dgv_Movements.TabIndex = 1;

            this.Col_Date.DataPropertyName = "Trans_Date";
            this.Col_Date.HeaderText = "التاريخ";
            this.Col_Date.Name = "Col_Date";
            this.Col_Date.DefaultCellStyle.Format = "yyyy/MM/dd";
            this.Col_Date.Width = 105;

            this.Col_SourceID.DataPropertyName = "Source_ID";
            this.Col_SourceID.HeaderText = "رقم المرجع";
            this.Col_SourceID.Name = "Col_SourceID";
            this.Col_SourceID.Width = 100;

            this.Col_Description.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Col_Description.DataPropertyName = "Description";
            this.Col_Description.HeaderText = "البيان";
            this.Col_Description.Name = "Col_Description";

            this.Col_Debit.DataPropertyName = "Debit";
            this.Col_Debit.HeaderText = "مدين";
            this.Col_Debit.Name = "Debit";
            this.Col_Debit.Width = 115;

            this.Col_Credit.DataPropertyName = "Credit";
            this.Col_Credit.HeaderText = "دائن";
            this.Col_Credit.Name = "Credit";
            this.Col_Credit.Width = 115;

            this.Col_RunningBalance.DataPropertyName = "Running_Balance";
            this.Col_RunningBalance.HeaderText = "الرصيد";
            this.Col_RunningBalance.Name = "Running_Balance";
            this.Col_RunningBalance.Width = 125;

            this.Col_Currency.DataPropertyName = "Currency_Name";
            this.Col_Currency.HeaderText = "العملة";
            this.Col_Currency.Name = "Col_Currency";
            this.Col_Currency.Width = 100;

            this.Col_Status.DataPropertyName = "Post_Status";
            this.Col_Status.HeaderText = "الحالة";
            this.Col_Status.Name = "Col_Status";
            this.Col_Status.Width = 90;

            // 
            // pnl_Bottom
            // 
            this.pnl_Bottom.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_Bottom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl_Bottom.Controls.Add(this.btn_Payment);
            this.pnl_Bottom.Controls.Add(this.btn_Receipt);
            this.pnl_Bottom.Controls.Add(this.txt_Notes);
            this.pnl_Bottom.Controls.Add(this.lbl_Notes);
            this.pnl_Bottom.Controls.Add(this.cmb_Currency);
            this.pnl_Bottom.Controls.Add(this.lbl_Currency);
            this.pnl_Bottom.Controls.Add(this.txt_Amount);
            this.pnl_Bottom.Controls.Add(this.lbl_Amount);
            this.pnl_Bottom.Controls.Add(this.btn_ChangeCounterAcc);
            this.pnl_Bottom.Controls.Add(this.txt_CounterAccName);
            this.pnl_Bottom.Controls.Add(this.txt_CounterAccID);
            this.pnl_Bottom.Controls.Add(this.lbl_CounterAcc);
            this.pnl_Bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnl_Bottom.Location = new System.Drawing.Point(0, 510);
            this.pnl_Bottom.Name = "pnl_Bottom";
            this.pnl_Bottom.Size = new System.Drawing.Size(1120, 128);
            this.pnl_Bottom.TabIndex = 2;

            // الصف الأول في الشريط السفلي: طرف القيد الآخر (ثابت بعد أول اختيار) + المبلغ + العملة
            this.lbl_CounterAcc.AutoSize = true;
            this.lbl_CounterAcc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbl_CounterAcc.Location = new System.Drawing.Point(978, 18);
            this.lbl_CounterAcc.Name = "lbl_CounterAcc";
            this.lbl_CounterAcc.Size = new System.Drawing.Size(128, 21);
            this.lbl_CounterAcc.Text = "طرف القيد الآخر (F9):";

            this.txt_CounterAccID.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_CounterAccID.Location = new System.Drawing.Point(855, 15);
            this.txt_CounterAccID.Name = "txt_CounterAccID";
            this.txt_CounterAccID.Size = new System.Drawing.Size(115, 30);
            this.txt_CounterAccID.TabIndex = 0;

            this.txt_CounterAccName.BackColor = System.Drawing.Color.LightYellow;
            this.txt_CounterAccName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.txt_CounterAccName.Location = new System.Drawing.Point(625, 15);
            this.txt_CounterAccName.Name = "txt_CounterAccName";
            this.txt_CounterAccName.ReadOnly = true;
            this.txt_CounterAccName.Size = new System.Drawing.Size(222, 30);
            this.txt_CounterAccName.TabIndex = 1;

            this.btn_ChangeCounterAcc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btn_ChangeCounterAcc.Location = new System.Drawing.Point(555, 15);
            this.btn_ChangeCounterAcc.Name = "btn_ChangeCounterAcc";
            this.btn_ChangeCounterAcc.Size = new System.Drawing.Size(64, 30);
            this.btn_ChangeCounterAcc.TabIndex = 2;
            this.btn_ChangeCounterAcc.Text = "تغيير";
            this.btn_ChangeCounterAcc.UseVisualStyleBackColor = true;

            this.lbl_Amount.AutoSize = true;
            this.lbl_Amount.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbl_Amount.Location = new System.Drawing.Point(490, 18);
            this.lbl_Amount.Name = "lbl_Amount";
            this.lbl_Amount.Size = new System.Drawing.Size(50, 21);
            this.lbl_Amount.Text = "المبلغ:";

            this.txt_Amount.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.txt_Amount.Location = new System.Drawing.Point(325, 15);
            this.txt_Amount.Name = "txt_Amount";
            this.txt_Amount.Size = new System.Drawing.Size(158, 31);
            this.txt_Amount.TabIndex = 3;
            this.txt_Amount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            this.lbl_Currency.AutoSize = true;
            this.lbl_Currency.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbl_Currency.Location = new System.Drawing.Point(260, 18);
            this.lbl_Currency.Name = "lbl_Currency";
            this.lbl_Currency.Size = new System.Drawing.Size(52, 21);
            this.lbl_Currency.Text = "العملة:";

            this.cmb_Currency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Currency.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmb_Currency.FormattingEnabled = true;
            this.cmb_Currency.Location = new System.Drawing.Point(20, 15);
            this.cmb_Currency.Name = "cmb_Currency";
            this.cmb_Currency.Size = new System.Drawing.Size(232, 31);
            this.cmb_Currency.TabIndex = 4;

            // الصف الثاني في الشريط السفلي: البيان + زرا قبض وصرف
            this.lbl_Notes.AutoSize = true;
            this.lbl_Notes.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lbl_Notes.Location = new System.Drawing.Point(1050, 72);
            this.lbl_Notes.Name = "lbl_Notes";
            this.lbl_Notes.Size = new System.Drawing.Size(48, 21);
            this.lbl_Notes.Text = "البيان:";

            this.txt_Notes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txt_Notes.Location = new System.Drawing.Point(325, 68);
            this.txt_Notes.Name = "txt_Notes";
            this.txt_Notes.Size = new System.Drawing.Size(715, 30);
            this.txt_Notes.TabIndex = 5;

            this.btn_Receipt.BackColor = System.Drawing.Color.SeaGreen;
            this.btn_Receipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Receipt.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btn_Receipt.ForeColor = System.Drawing.Color.White;
            this.btn_Receipt.Location = new System.Drawing.Point(175, 64);
            this.btn_Receipt.Name = "btn_Receipt";
            this.btn_Receipt.Size = new System.Drawing.Size(135, 40);
            this.btn_Receipt.TabIndex = 6;
            this.btn_Receipt.Text = "قبض";
            this.btn_Receipt.UseVisualStyleBackColor = false;

            this.btn_Payment.BackColor = System.Drawing.Color.Firebrick;
            this.btn_Payment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Payment.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btn_Payment.ForeColor = System.Drawing.Color.White;
            this.btn_Payment.Location = new System.Drawing.Point(20, 64);
            this.btn_Payment.Name = "btn_Payment";
            this.btn_Payment.Size = new System.Drawing.Size(135, 40);
            this.btn_Payment.TabIndex = 7;
            this.btn_Payment.Text = "صرف";
            this.btn_Payment.UseVisualStyleBackColor = false;

            // 
            // Frm_QuickAccountReview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1120, 638);
            this.Controls.Add(this.dgv_Movements);
            this.Controls.Add(this.pnl_Bottom);
            this.Controls.Add(this.pnl_Top);
            this.Name = "Frm_QuickAccountReview";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "المراجعة السريعة والقبض / الصرف الفوري";
            this.pnl_Top.ResumeLayout(false);
            this.pnl_Top.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Movements)).EndInit();
            this.pnl_Bottom.ResumeLayout(false);
            this.pnl_Bottom.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnl_Top;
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
        private System.Windows.Forms.Label lbl_Currency;
        private System.Windows.Forms.ComboBox cmb_Currency;
        private System.Windows.Forms.Label lbl_Notes;
        private System.Windows.Forms.TextBox txt_Notes;
        private System.Windows.Forms.Button btn_Receipt;
        private System.Windows.Forms.Button btn_Payment;
    }
}