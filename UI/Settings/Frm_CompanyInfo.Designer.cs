namespace AlRowad_ERP.UI.Settings
{
    partial class Frm_CompanyInfo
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
            this.txtCompanyNameAr = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.txtCommercialRecord = new System.Windows.Forms.TextBox();
            this.txtTaxNumber = new System.Windows.Forms.TextBox();
            this.txtCompanyNameEn = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnBrowseLogo = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtActivityDesc = new System.Windows.Forms.TextBox();
            this.alRowadSettingsToolBar1 = new AlRowad_ERP.Controls.AlRowadSettingsToolBar();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // alRowadSettingsToolBar1
            // 
            this.alRowadSettingsToolBar1.Location = new System.Drawing.Point(170, 14);
            this.alRowadSettingsToolBar1.Margin = new System.Windows.Forms.Padding(5);
            this.alRowadSettingsToolBar1.Name = "alRowadSettingsToolBar1";
            this.alRowadSettingsToolBar1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.alRowadSettingsToolBar1.Size = new System.Drawing.Size(739, 80);
            this.alRowadSettingsToolBar1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(100, 138);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 25);
            this.label1.TabIndex = 10;
            this.label1.Text = "اسم الشركة";
            // 
            // txtCompanyNameAr
            // 
            this.txtCompanyNameAr.Location = new System.Drawing.Point(230, 135);
            this.txtCompanyNameAr.MaxLength = 250;
            this.txtCompanyNameAr.Name = "txtCompanyNameAr";
            this.txtCompanyNameAr.Size = new System.Drawing.Size(397, 30);
            this.txtCompanyNameAr.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(100, 174);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 25);
            this.label2.TabIndex = 11;
            this.label2.Text = "اسم الشركة Eng";
            // 
            // txtCompanyNameEn
            // 
            this.txtCompanyNameEn.Location = new System.Drawing.Point(230, 171);
            this.txtCompanyNameEn.MaxLength = 250;
            this.txtCompanyNameEn.Name = "txtCompanyNameEn";
            this.txtCompanyNameEn.Size = new System.Drawing.Size(397, 30);
            this.txtCompanyNameEn.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(100, 210);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 25);
            this.label3.TabIndex = 12;
            this.label3.Text = "الرقم الضريبي";
            // 
            // txtTaxNumber
            // 
            this.txtTaxNumber.Location = new System.Drawing.Point(230, 207);
            this.txtTaxNumber.MaxLength = 50;
            this.txtTaxNumber.Name = "txtTaxNumber";
            this.txtTaxNumber.Size = new System.Drawing.Size(220, 30);
            this.txtTaxNumber.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(100, 246);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(109, 25);
            this.label4.TabIndex = 13;
            this.label4.Text = "السجل التجاري";
            // 
            // txtCommercialRecord
            // 
            this.txtCommercialRecord.Location = new System.Drawing.Point(230, 243);
            this.txtCommercialRecord.MaxLength = 50;
            this.txtCommercialRecord.Name = "txtCommercialRecord";
            this.txtCommercialRecord.Size = new System.Drawing.Size(220, 30);
            this.txtCommercialRecord.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(100, 282);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(81, 25);
            this.label5.TabIndex = 14;
            this.label5.Text = "رقم الهاتف";
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(230, 279);
            this.txtPhone.MaxLength = 50;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(220, 30);
            this.txtPhone.TabIndex = 5;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(100, 318);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 25);
            this.label6.TabIndex = 15;
            this.label6.Text = "العنوان";
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(230, 315);
            this.txtAddress.MaxLength = 500;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(397, 30);
            this.txtAddress.TabIndex = 6;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(100, 354);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(55, 25);
            this.label7.TabIndex = 16;
            this.label7.Text = "الإيميل";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(230, 351);
            this.txtEmail.MaxLength = 100;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(397, 30);
            this.txtEmail.TabIndex = 7;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(100, 396);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(96, 25);
            this.label8.TabIndex = 17;
            this.label8.Text = "وصف النشاط";
            // 
            // txtActivityDesc
            // 
            this.txtActivityDesc.Location = new System.Drawing.Point(230, 393);
            this.txtActivityDesc.MaxLength = 500;
            this.txtActivityDesc.Multiline = true;
            this.txtActivityDesc.Name = "txtActivityDesc";
            this.txtActivityDesc.Size = new System.Drawing.Size(397, 72);
            this.txtActivityDesc.TabIndex = 8;
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.White;
            this.picLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picLogo.Location = new System.Drawing.Point(688, 135);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(254, 230);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 18;
            this.picLogo.TabStop = false;
            // 
            // btnBrowseLogo
            // 
            this.btnBrowseLogo.Location = new System.Drawing.Point(688, 375);
            this.btnBrowseLogo.Name = "btnBrowseLogo";
            this.btnBrowseLogo.Size = new System.Drawing.Size(254, 38);
            this.btnBrowseLogo.TabIndex = 9;
            this.btnBrowseLogo.Text = "اختيار شعار المؤسسة...";
            this.btnBrowseLogo.UseVisualStyleBackColor = true;
            // 
            // Frm_CompanyInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(978, 560);
            this.Controls.Add(this.alRowadSettingsToolBar1);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtActivityDesc);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnBrowseLogo);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.picLogo);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtCompanyNameEn);
            this.Controls.Add(this.txtTaxNumber);
            this.Controls.Add(this.txtCommercialRecord);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.txtCompanyNameAr);
            this.Name = "Frm_CompanyInfo";
            this.Text = "البيانات الأساسية للمؤسسة";
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtCompanyNameAr;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.TextBox txtCommercialRecord;
        private System.Windows.Forms.TextBox txtTaxNumber;
        private System.Windows.Forms.TextBox txtCompanyNameEn;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnBrowseLogo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtActivityDesc;
        private AlRowad_ERP.Controls.AlRowadSettingsToolBar alRowadSettingsToolBar1;
    }
}