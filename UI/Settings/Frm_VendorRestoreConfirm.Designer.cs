namespace AlRowad_ERP.UI.Forms.Settings
{
    partial class Frm_VendorRestoreConfirm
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
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.lblDangerBanner = new System.Windows.Forms.Label();
            this.grpTargetInfo = new System.Windows.Forms.GroupBox();
            this.tlpTargetInfo = new System.Windows.Forms.TableLayoutPanel();
            this.lblTargetDbCaption = new System.Windows.Forms.Label();
            this.lblTargetDbValue = new System.Windows.Forms.Label();
            this.lblBackupFileCaption = new System.Windows.Forms.Label();
            this.lblBackupFileValue = new System.Windows.Forms.Label();
            this.lblDbPrompt = new System.Windows.Forms.Label();
            this.txtConfirmDbName = new System.Windows.Forms.TextBox();
            this.lblPasswordPrompt = new System.Windows.Forms.Label();
            this.txtVendorPassword = new System.Windows.Forms.TextBox();
            this.lblError = new System.Windows.Forms.Label();
            this.flpButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.tlpMain.SuspendLayout();
            this.grpTargetInfo.SuspendLayout();
            this.tlpTargetInfo.SuspendLayout();
            this.flpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpMain
            // 
            this.tlpMain.ColumnCount = 1;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Controls.Add(this.lblDangerBanner, 0, 0);
            this.tlpMain.Controls.Add(this.grpTargetInfo, 0, 1);
            this.tlpMain.Controls.Add(this.lblDbPrompt, 0, 2);
            this.tlpMain.Controls.Add(this.txtConfirmDbName, 0, 3);
            this.tlpMain.Controls.Add(this.lblPasswordPrompt, 0, 4);
            this.tlpMain.Controls.Add(this.txtVendorPassword, 0, 5);
            this.tlpMain.Controls.Add(this.lblError, 0, 6);
            this.tlpMain.Controls.Add(this.flpButtons, 0, 7);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 0);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.Padding = new System.Windows.Forms.Padding(16);
            this.tlpMain.RowCount = 8;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.tlpMain.Size = new System.Drawing.Size(580, 430);
            this.tlpMain.TabIndex = 0;
            // 
            // lblDangerBanner
            // 
            this.lblDangerBanner.BackColor = System.Drawing.Color.FromArgb(146, 43, 33);
            this.lblDangerBanner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDangerBanner.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDangerBanner.ForeColor = System.Drawing.Color.White;
            this.lblDangerBanner.Location = new System.Drawing.Point(19, 16);
            this.lblDangerBanner.Margin = new System.Windows.Forms.Padding(3, 0, 3, 10);
            this.lblDangerBanner.Name = "lblDangerBanner";
            this.lblDangerBanner.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.lblDangerBanner.Size = new System.Drawing.Size(542, 66);
            this.lblDangerBanner.TabIndex = 0;
            this.lblDangerBanner.Tag = "THEME_IGNORE";
            this.lblDangerBanner.Text = "تحذير حرج: سيتم استبدال قاعدة البيانات الحية بالكامل! جميع الحركات المسجّلة بعد تاريخ النسخة المختارة ستُستبدل. سيتم أخذ نسخة أمان إلزامية قبل الاستبدال تلقائياً.";
            this.lblDangerBanner.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpTargetInfo
            // 
            this.grpTargetInfo.Controls.Add(this.tlpTargetInfo);
            this.grpTargetInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpTargetInfo.Location = new System.Drawing.Point(19, 95);
            this.grpTargetInfo.Margin = new System.Windows.Forms.Padding(3, 3, 3, 10);
            this.grpTargetInfo.Name = "grpTargetInfo";
            this.grpTargetInfo.Padding = new System.Windows.Forms.Padding(8);
            this.grpTargetInfo.Size = new System.Drawing.Size(542, 79);
            this.grpTargetInfo.TabIndex = 1;
            this.grpTargetInfo.TabStop = false;
            this.grpTargetInfo.Text = "تفاصيل الاستبدال";
            // 
            // tlpTargetInfo
            // 
            this.tlpTargetInfo.ColumnCount = 2;
            this.tlpTargetInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tlpTargetInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTargetInfo.Controls.Add(this.lblTargetDbCaption, 0, 0);
            this.tlpTargetInfo.Controls.Add(this.lblTargetDbValue, 1, 0);
            this.tlpTargetInfo.Controls.Add(this.lblBackupFileCaption, 0, 1);
            this.tlpTargetInfo.Controls.Add(this.lblBackupFileValue, 1, 1);
            this.tlpTargetInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTargetInfo.Location = new System.Drawing.Point(8, 22);
            this.tlpTargetInfo.Name = "tlpTargetInfo";
            this.tlpTargetInfo.RowCount = 2;
            this.tlpTargetInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpTargetInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpTargetInfo.Size = new System.Drawing.Size(526, 49);
            this.tlpTargetInfo.TabIndex = 0;
            // 
            // lblTargetDbCaption
            // 
            this.lblTargetDbCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTargetDbCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTargetDbCaption.Location = new System.Drawing.Point(393, 0);
            this.lblTargetDbCaption.Name = "lblTargetDbCaption";
            this.lblTargetDbCaption.Size = new System.Drawing.Size(130, 24);
            this.lblTargetDbCaption.TabIndex = 0;
            this.lblTargetDbCaption.Text = "القاعدة المستهدفة:";
            this.lblTargetDbCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTargetDbValue
            // 
            this.lblTargetDbValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTargetDbValue.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTargetDbValue.ForeColor = System.Drawing.Color.FromArgb(146, 43, 33);
            this.lblTargetDbValue.Location = new System.Drawing.Point(3, 0);
            this.lblTargetDbValue.Name = "lblTargetDbValue";
            this.lblTargetDbValue.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblTargetDbValue.Size = new System.Drawing.Size(390, 24);
            this.lblTargetDbValue.TabIndex = 1;
            this.lblTargetDbValue.Tag = "THEME_IGNORE";
            this.lblTargetDbValue.Text = "—";
            this.lblTargetDbValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblBackupFileCaption
            // 
            this.lblBackupFileCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBackupFileCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBackupFileCaption.Location = new System.Drawing.Point(393, 24);
            this.lblBackupFileCaption.Name = "lblBackupFileCaption";
            this.lblBackupFileCaption.Size = new System.Drawing.Size(130, 25);
            this.lblBackupFileCaption.TabIndex = 2;
            this.lblBackupFileCaption.Text = "ملف النسخة المختار:";
            this.lblBackupFileCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblBackupFileValue
            // 
            this.lblBackupFileValue.AutoEllipsis = true;
            this.lblBackupFileValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBackupFileValue.Font = new System.Drawing.Font("Consolas", 9F);
            this.lblBackupFileValue.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblBackupFileValue.Location = new System.Drawing.Point(3, 24);
            this.lblBackupFileValue.Name = "lblBackupFileValue";
            this.lblBackupFileValue.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblBackupFileValue.Size = new System.Drawing.Size(390, 25);
            this.lblBackupFileValue.TabIndex = 3;
            this.lblBackupFileValue.Text = "—";
            this.lblBackupFileValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDbPrompt
            // 
            this.lblDbPrompt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDbPrompt.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDbPrompt.Location = new System.Drawing.Point(19, 184);
            this.lblDbPrompt.Name = "lblDbPrompt";
            this.lblDbPrompt.Size = new System.Drawing.Size(542, 28);
            this.lblDbPrompt.TabIndex = 2;
            this.lblDbPrompt.Text = "اكتب اسم قاعدة البيانات بدقة للتأكيد:";
            this.lblDbPrompt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtConfirmDbName
            // 
            this.txtConfirmDbName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtConfirmDbName.Font = new System.Drawing.Font("Consolas", 10.5F);
            this.txtConfirmDbName.Location = new System.Drawing.Point(19, 215);
            this.txtConfirmDbName.Name = "txtConfirmDbName";
            this.txtConfirmDbName.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtConfirmDbName.Size = new System.Drawing.Size(542, 28);
            this.txtConfirmDbName.TabIndex = 3;
            // 
            // lblPasswordPrompt
            // 
            this.lblPasswordPrompt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPasswordPrompt.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPasswordPrompt.Location = new System.Drawing.Point(19, 248);
            this.lblPasswordPrompt.Name = "lblPasswordPrompt";
            this.lblPasswordPrompt.Size = new System.Drawing.Size(542, 28);
            this.lblPasswordPrompt.TabIndex = 4;
            this.lblPasswordPrompt.Text = "كلمة سر الشركة المصنّعة:";
            this.lblPasswordPrompt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtVendorPassword
            // 
            this.txtVendorPassword.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtVendorPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtVendorPassword.Location = new System.Drawing.Point(19, 279);
            this.txtVendorPassword.Name = "txtVendorPassword";
            this.txtVendorPassword.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtVendorPassword.Size = new System.Drawing.Size(542, 30);
            this.txtVendorPassword.TabIndex = 5;
            this.txtVendorPassword.UseSystemPasswordChar = true;
            // 
            // lblError
            // 
            this.lblError.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.lblError.Location = new System.Drawing.Point(19, 315);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(542, 47);
            this.lblError.TabIndex = 6;
            this.lblError.Tag = "THEME_IGNORE";
            this.lblError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblError.Visible = false;
            // 
            // flpButtons
            // 
            this.flpButtons.Controls.Add(this.btnConfirm);
            this.flpButtons.Controls.Add(this.btnCancel);
            this.flpButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpButtons.Location = new System.Drawing.Point(19, 365);
            this.flpButtons.Name = "flpButtons";
            this.flpButtons.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.flpButtons.Size = new System.Drawing.Size(542, 46);
            this.flpButtons.TabIndex = 7;
            // 
            // btnConfirm
            // 
            this.btnConfirm.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnConfirm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirm.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnConfirm.ForeColor = System.Drawing.Color.White;
            this.btnConfirm.Location = new System.Drawing.Point(321, 7);
            this.btnConfirm.Margin = new System.Windows.Forms.Padding(3, 3, 8, 3);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(218, 38);
            this.btnConfirm.TabIndex = 0;
            this.btnConfirm.Tag = "THEME_IGNORE";
            this.btnConfirm.Text = "تأكيد الاستعادة الفعلية الآن";
            this.btnConfirm.UseVisualStyleBackColor = false;
            this.btnConfirm.Click += new System.EventHandler(this.BtnConfirm_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(95, 106, 106);
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(180, 7);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(130, 38);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Tag = "THEME_IGNORE";
            this.btnCancel.Text = "إلغاء";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            // 
            // Frm_VendorRestoreConfirm
            // 
            this.AcceptButton = this.btnConfirm;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(580, 430);
            this.Controls.Add(this.tlpMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Frm_VendorRestoreConfirm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "تأكيد الاستعادة الفعلية — كلمة سر الشركة المصنّعة";
            this.tlpMain.ResumeLayout(false);
            this.grpTargetInfo.ResumeLayout(false);
            this.tlpTargetInfo.ResumeLayout(false);
            this.flpButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.Label lblDangerBanner;
        private System.Windows.Forms.GroupBox grpTargetInfo;
        private System.Windows.Forms.TableLayoutPanel tlpTargetInfo;
        private System.Windows.Forms.Label lblTargetDbCaption;
        private System.Windows.Forms.Label lblTargetDbValue;
        private System.Windows.Forms.Label lblBackupFileCaption;
        private System.Windows.Forms.Label lblBackupFileValue;
        private System.Windows.Forms.Label lblDbPrompt;
        private System.Windows.Forms.TextBox txtConfirmDbName;
        private System.Windows.Forms.Label lblPasswordPrompt;
        private System.Windows.Forms.TextBox txtVendorPassword;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.FlowLayoutPanel flpButtons;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnCancel;
    }
}
