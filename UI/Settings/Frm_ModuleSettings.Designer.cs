namespace AlRowad_ERP.UI.Settings
{
    partial class Frm_ModuleSettings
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
            this.settingsToolBar = new AlRowad_ERP.Controls.AlRowadSettingsToolBar();
            this.lblHeaderNote = new System.Windows.Forms.Label();
            this.tabModules = new System.Windows.Forms.TabControl();
            this.tabAccounting = new System.Windows.Forms.TabPage();
            this.lblAccDecimals = new System.Windows.Forms.Label();
            this.numAccDecimals = new System.Windows.Forms.NumericUpDown();
            this.lblAccPreview = new System.Windows.Forms.Label();
            this.lblFxDecimals = new System.Windows.Forms.Label();
            this.numFxDecimals = new System.Windows.Forms.NumericUpDown();
            this.lblFxPreview = new System.Windows.Forms.Label();
            this.tabSales = new System.Windows.Forms.TabPage();
            this.lblSalesPriceDecimals = new System.Windows.Forms.Label();
            this.numSalesPriceDecimals = new System.Windows.Forms.NumericUpDown();
            this.lblSalesPricePreview = new System.Windows.Forms.Label();
            this.lblSalesQtyDecimals = new System.Windows.Forms.Label();
            this.numSalesQtyDecimals = new System.Windows.Forms.NumericUpDown();
            this.lblSalesQtyPreview = new System.Windows.Forms.Label();
            this.lblSalesDiscDecimals = new System.Windows.Forms.Label();
            this.numSalesDiscDecimals = new System.Windows.Forms.NumericUpDown();
            this.lblSalesDiscPreview = new System.Windows.Forms.Label();
            this.tabInventory = new System.Windows.Forms.TabPage();
            this.lblInvPriceDecimals = new System.Windows.Forms.Label();
            this.numInvPriceDecimals = new System.Windows.Forms.NumericUpDown();
            this.lblInvPricePreview = new System.Windows.Forms.Label();
            this.lblInvQtyDecimals = new System.Windows.Forms.Label();
            this.numInvQtyDecimals = new System.Windows.Forms.NumericUpDown();
            this.lblInvQtyPreview = new System.Windows.Forms.Label();
            this.lblHintFooter = new System.Windows.Forms.Label();
            this.tabModules.SuspendLayout();
            this.tabAccounting.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAccDecimals)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFxDecimals)).BeginInit();
            this.tabSales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSalesPriceDecimals)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSalesQtyDecimals)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSalesDiscDecimals)).BeginInit();
            this.tabInventory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numInvPriceDecimals)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInvQtyDecimals)).BeginInit();
            this.SuspendLayout();
            // 
            // settingsToolBar
            // 
            this.settingsToolBar.Location = new System.Drawing.Point(24, 12);
            this.settingsToolBar.Margin = new System.Windows.Forms.Padding(5);
            this.settingsToolBar.Name = "settingsToolBar";
            this.settingsToolBar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.settingsToolBar.Size = new System.Drawing.Size(712, 56);
            this.settingsToolBar.TabIndex = 0;
            // 
            // lblHeaderNote
            // 
            this.lblHeaderNote.BackColor = System.Drawing.Color.FromArgb(26, 58, 95);
            this.lblHeaderNote.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeaderNote.ForeColor = System.Drawing.Color.White;
            this.lblHeaderNote.Location = new System.Drawing.Point(24, 76);
            this.lblHeaderNote.Name = "lblHeaderNote";
            this.lblHeaderNote.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblHeaderNote.Size = new System.Drawing.Size(712, 34);
            this.lblHeaderNote.TabIndex = 1;
            this.lblHeaderNote.Text = "التحكم المركزي في عدد الأصفار (الخانات العشرية) بعد الفاصلة لكل إدارة (من 0 إلى 6 خانات)";
            this.lblHeaderNote.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabModules
            // 
            this.tabModules.Controls.Add(this.tabAccounting);
            this.tabModules.Controls.Add(this.tabSales);
            this.tabModules.Controls.Add(this.tabInventory);
            this.tabModules.Location = new System.Drawing.Point(24, 122);
            this.tabModules.Name = "tabModules";
            this.tabModules.SelectedIndex = 0;
            this.tabModules.Size = new System.Drawing.Size(712, 236);
            this.tabModules.TabIndex = 2;
            // 
            // tabAccounting
            // 
            this.tabAccounting.BackColor = System.Drawing.Color.White;
            this.tabAccounting.Controls.Add(this.lblFxPreview);
            this.tabAccounting.Controls.Add(this.numFxDecimals);
            this.tabAccounting.Controls.Add(this.lblFxDecimals);
            this.tabAccounting.Controls.Add(this.lblAccPreview);
            this.tabAccounting.Controls.Add(this.numAccDecimals);
            this.tabAccounting.Controls.Add(this.lblAccDecimals);
            this.tabAccounting.Location = new System.Drawing.Point(4, 29);
            this.tabAccounting.Name = "tabAccounting";
            this.tabAccounting.Padding = new System.Windows.Forms.Padding(10);
            this.tabAccounting.Size = new System.Drawing.Size(704, 203);
            this.tabAccounting.TabIndex = 0;
            this.tabAccounting.Text = "متغيرات إدارة الحسابات";
            // 
            // lblAccDecimals
            // 
            this.lblAccDecimals.AutoSize = true;
            this.lblAccDecimals.Location = new System.Drawing.Point(24, 34);
            this.lblAccDecimals.Name = "lblAccDecimals";
            this.lblAccDecimals.Size = new System.Drawing.Size(210, 20);
            this.lblAccDecimals.TabIndex = 0;
            this.lblAccDecimals.Text = "خانات المبالغ المحاسبية (السندات والقيود):";
            // 
            // numAccDecimals
            // 
            this.numAccDecimals.Location = new System.Drawing.Point(310, 30);
            this.numAccDecimals.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            this.numAccDecimals.Name = "numAccDecimals";
            this.numAccDecimals.Size = new System.Drawing.Size(80, 26);
            this.numAccDecimals.TabIndex = 1;
            this.numAccDecimals.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numAccDecimals.Value = new decimal(new int[] { 2, 0, 0, 0 });
            this.numAccDecimals.ValueChanged += new System.EventHandler(this.NumericDecimals_ValueChanged);
            // 
            // lblAccPreview
            // 
            this.lblAccPreview.BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            this.lblAccPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAccPreview.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAccPreview.ForeColor = System.Drawing.Color.FromArgb(26, 82, 118);
            this.lblAccPreview.Location = new System.Drawing.Point(416, 28);
            this.lblAccPreview.Name = "lblAccPreview";
            this.lblAccPreview.Size = new System.Drawing.Size(250, 30);
            this.lblAccPreview.TabIndex = 2;
            this.lblAccPreview.Text = "معاينة: 1,250.00";
            this.lblAccPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFxDecimals
            // 
            this.lblFxDecimals.AutoSize = true;
            this.lblFxDecimals.Location = new System.Drawing.Point(24, 92);
            this.lblFxDecimals.Name = "lblFxDecimals";
            this.lblFxDecimals.Size = new System.Drawing.Size(172, 20);
            this.lblFxDecimals.TabIndex = 3;
            this.lblFxDecimals.Text = "خانات أسعار الصرف بين العملات:";
            // 
            // numFxDecimals
            // 
            this.numFxDecimals.Location = new System.Drawing.Point(310, 88);
            this.numFxDecimals.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            this.numFxDecimals.Name = "numFxDecimals";
            this.numFxDecimals.Size = new System.Drawing.Size(80, 26);
            this.numFxDecimals.TabIndex = 4;
            this.numFxDecimals.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numFxDecimals.Value = new decimal(new int[] { 4, 0, 0, 0 });
            this.numFxDecimals.ValueChanged += new System.EventHandler(this.NumericDecimals_ValueChanged);
            // 
            // lblFxPreview
            // 
            this.lblFxPreview.BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            this.lblFxPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblFxPreview.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFxPreview.ForeColor = System.Drawing.Color.FromArgb(26, 82, 118);
            this.lblFxPreview.Location = new System.Drawing.Point(416, 86);
            this.lblFxPreview.Name = "lblFxPreview";
            this.lblFxPreview.Size = new System.Drawing.Size(250, 30);
            this.lblFxPreview.TabIndex = 5;
            this.lblFxPreview.Text = "معاينة: 530.5000";
            this.lblFxPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabSales
            // 
            this.tabSales.BackColor = System.Drawing.Color.White;
            this.tabSales.Controls.Add(this.lblSalesDiscPreview);
            this.tabSales.Controls.Add(this.numSalesDiscDecimals);
            this.tabSales.Controls.Add(this.lblSalesDiscDecimals);
            this.tabSales.Controls.Add(this.lblSalesQtyPreview);
            this.tabSales.Controls.Add(this.numSalesQtyDecimals);
            this.tabSales.Controls.Add(this.lblSalesQtyDecimals);
            this.tabSales.Controls.Add(this.lblSalesPricePreview);
            this.tabSales.Controls.Add(this.numSalesPriceDecimals);
            this.tabSales.Controls.Add(this.lblSalesPriceDecimals);
            this.tabSales.Location = new System.Drawing.Point(4, 29);
            this.tabSales.Name = "tabSales";
            this.tabSales.Padding = new System.Windows.Forms.Padding(10);
            this.tabSales.Size = new System.Drawing.Size(704, 203);
            this.tabSales.TabIndex = 1;
            this.tabSales.Text = "متغيرات إدارة المبيعات";
            // 
            // lblSalesPriceDecimals
            // 
            this.lblSalesPriceDecimals.AutoSize = true;
            this.lblSalesPriceDecimals.Location = new System.Drawing.Point(24, 26);
            this.lblSalesPriceDecimals.Name = "lblSalesPriceDecimals";
            this.lblSalesPriceDecimals.Size = new System.Drawing.Size(145, 20);
            this.lblSalesPriceDecimals.TabIndex = 0;
            this.lblSalesPriceDecimals.Text = "خانات أسعار البيع:";
            // 
            // numSalesPriceDecimals
            // 
            this.numSalesPriceDecimals.Location = new System.Drawing.Point(310, 22);
            this.numSalesPriceDecimals.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            this.numSalesPriceDecimals.Name = "numSalesPriceDecimals";
            this.numSalesPriceDecimals.Size = new System.Drawing.Size(80, 26);
            this.numSalesPriceDecimals.TabIndex = 1;
            this.numSalesPriceDecimals.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numSalesPriceDecimals.Value = new decimal(new int[] { 2, 0, 0, 0 });
            this.numSalesPriceDecimals.ValueChanged += new System.EventHandler(this.NumericDecimals_ValueChanged);
            // 
            // lblSalesPricePreview
            // 
            this.lblSalesPricePreview.BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            this.lblSalesPricePreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSalesPricePreview.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSalesPricePreview.ForeColor = System.Drawing.Color.FromArgb(26, 82, 118);
            this.lblSalesPricePreview.Location = new System.Drawing.Point(416, 20);
            this.lblSalesPricePreview.Name = "lblSalesPricePreview";
            this.lblSalesPricePreview.Size = new System.Drawing.Size(250, 30);
            this.lblSalesPricePreview.TabIndex = 2;
            this.lblSalesPricePreview.Text = "معاينة: 250.00";
            this.lblSalesPricePreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSalesQtyDecimals
            // 
            this.lblSalesQtyDecimals.AutoSize = true;
            this.lblSalesQtyDecimals.Location = new System.Drawing.Point(24, 80);
            this.lblSalesQtyDecimals.Name = "lblSalesQtyDecimals";
            this.lblSalesQtyDecimals.Size = new System.Drawing.Size(145, 20);
            this.lblSalesQtyDecimals.TabIndex = 3;
            this.lblSalesQtyDecimals.Text = "خانات كميات المبيعات:";
            // 
            // numSalesQtyDecimals
            // 
            this.numSalesQtyDecimals.Location = new System.Drawing.Point(310, 76);
            this.numSalesQtyDecimals.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            this.numSalesQtyDecimals.Name = "numSalesQtyDecimals";
            this.numSalesQtyDecimals.Size = new System.Drawing.Size(80, 26);
            this.numSalesQtyDecimals.TabIndex = 4;
            this.numSalesQtyDecimals.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numSalesQtyDecimals.Value = new decimal(new int[] { 2, 0, 0, 0 });
            this.numSalesQtyDecimals.ValueChanged += new System.EventHandler(this.NumericDecimals_ValueChanged);
            // 
            // lblSalesQtyPreview
            // 
            this.lblSalesQtyPreview.BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            this.lblSalesQtyPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSalesQtyPreview.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSalesQtyPreview.ForeColor = System.Drawing.Color.FromArgb(26, 82, 118);
            this.lblSalesQtyPreview.Location = new System.Drawing.Point(416, 74);
            this.lblSalesQtyPreview.Name = "lblSalesQtyPreview";
            this.lblSalesQtyPreview.Size = new System.Drawing.Size(250, 30);
            this.lblSalesQtyPreview.TabIndex = 5;
            this.lblSalesQtyPreview.Text = "معاينة: 15.00";
            this.lblSalesQtyPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSalesDiscDecimals
            // 
            this.lblSalesDiscDecimals.AutoSize = true;
            this.lblSalesDiscDecimals.Location = new System.Drawing.Point(24, 134);
            this.lblSalesDiscDecimals.Name = "lblSalesDiscDecimals";
            this.lblSalesDiscDecimals.Size = new System.Drawing.Size(145, 20);
            this.lblSalesDiscDecimals.TabIndex = 6;
            this.lblSalesDiscDecimals.Text = "خانات الخصومات والنسب:";
            // 
            // numSalesDiscDecimals
            // 
            this.numSalesDiscDecimals.Location = new System.Drawing.Point(310, 130);
            this.numSalesDiscDecimals.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            this.numSalesDiscDecimals.Name = "numSalesDiscDecimals";
            this.numSalesDiscDecimals.Size = new System.Drawing.Size(80, 26);
            this.numSalesDiscDecimals.TabIndex = 7;
            this.numSalesDiscDecimals.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numSalesDiscDecimals.Value = new decimal(new int[] { 2, 0, 0, 0 });
            this.numSalesDiscDecimals.ValueChanged += new System.EventHandler(this.NumericDecimals_ValueChanged);
            // 
            // lblSalesDiscPreview
            // 
            this.lblSalesDiscPreview.BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            this.lblSalesDiscPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSalesDiscPreview.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSalesDiscPreview.ForeColor = System.Drawing.Color.FromArgb(26, 82, 118);
            this.lblSalesDiscPreview.Location = new System.Drawing.Point(416, 128);
            this.lblSalesDiscPreview.Name = "lblSalesDiscPreview";
            this.lblSalesDiscPreview.Size = new System.Drawing.Size(250, 30);
            this.lblSalesDiscPreview.TabIndex = 8;
            this.lblSalesDiscPreview.Text = "معاينة: 5.00 %";
            this.lblSalesDiscPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabInventory
            // 
            this.tabInventory.BackColor = System.Drawing.Color.White;
            this.tabInventory.Controls.Add(this.lblInvQtyPreview);
            this.tabInventory.Controls.Add(this.numInvQtyDecimals);
            this.tabInventory.Controls.Add(this.lblInvQtyDecimals);
            this.tabInventory.Controls.Add(this.lblInvPricePreview);
            this.tabInventory.Controls.Add(this.numInvPriceDecimals);
            this.tabInventory.Controls.Add(this.lblInvPriceDecimals);
            this.tabInventory.Location = new System.Drawing.Point(4, 29);
            this.tabInventory.Name = "tabInventory";
            this.tabInventory.Padding = new System.Windows.Forms.Padding(10);
            this.tabInventory.Size = new System.Drawing.Size(704, 203);
            this.tabInventory.TabIndex = 2;
            this.tabInventory.Text = "متغيرات إدارة المخازن";
            // 
            // lblInvPriceDecimals
            // 
            this.lblInvPriceDecimals.AutoSize = true;
            this.lblInvPriceDecimals.Location = new System.Drawing.Point(24, 34);
            this.lblInvPriceDecimals.Name = "lblInvPriceDecimals";
            this.lblInvPriceDecimals.Size = new System.Drawing.Size(172, 20);
            this.lblInvPriceDecimals.TabIndex = 0;
            this.lblInvPriceDecimals.Text = "خانات أسعار الأصناف والتكلفة:";
            // 
            // numInvPriceDecimals
            // 
            this.numInvPriceDecimals.Location = new System.Drawing.Point(310, 30);
            this.numInvPriceDecimals.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            this.numInvPriceDecimals.Name = "numInvPriceDecimals";
            this.numInvPriceDecimals.Size = new System.Drawing.Size(80, 26);
            this.numInvPriceDecimals.TabIndex = 1;
            this.numInvPriceDecimals.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numInvPriceDecimals.Value = new decimal(new int[] { 2, 0, 0, 0 });
            this.numInvPriceDecimals.ValueChanged += new System.EventHandler(this.NumericDecimals_ValueChanged);
            // 
            // lblInvPricePreview
            // 
            this.lblInvPricePreview.BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            this.lblInvPricePreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblInvPricePreview.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInvPricePreview.ForeColor = System.Drawing.Color.FromArgb(26, 82, 118);
            this.lblInvPricePreview.Location = new System.Drawing.Point(416, 28);
            this.lblInvPricePreview.Name = "lblInvPricePreview";
            this.lblInvPricePreview.Size = new System.Drawing.Size(250, 30);
            this.lblInvPricePreview.TabIndex = 2;
            this.lblInvPricePreview.Text = "معاينة: 120.00";
            this.lblInvPricePreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblInvQtyDecimals
            // 
            this.lblInvQtyDecimals.AutoSize = true;
            this.lblInvQtyDecimals.Location = new System.Drawing.Point(24, 92);
            this.lblInvQtyDecimals.Name = "lblInvQtyDecimals";
            this.lblInvQtyDecimals.Size = new System.Drawing.Size(172, 20);
            this.lblInvQtyDecimals.TabIndex = 3;
            this.lblInvQtyDecimals.Text = "خانات الكميات والأرصدة المخزنية:";
            // 
            // numInvQtyDecimals
            // 
            this.numInvQtyDecimals.Location = new System.Drawing.Point(310, 88);
            this.numInvQtyDecimals.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            this.numInvQtyDecimals.Name = "numInvQtyDecimals";
            this.numInvQtyDecimals.Size = new System.Drawing.Size(80, 26);
            this.numInvQtyDecimals.TabIndex = 4;
            this.numInvQtyDecimals.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numInvQtyDecimals.Value = new decimal(new int[] { 2, 0, 0, 0 });
            this.numInvQtyDecimals.ValueChanged += new System.EventHandler(this.NumericDecimals_ValueChanged);
            // 
            // lblInvQtyPreview
            // 
            this.lblInvQtyPreview.BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            this.lblInvQtyPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblInvQtyPreview.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInvQtyPreview.ForeColor = System.Drawing.Color.FromArgb(26, 82, 118);
            this.lblInvQtyPreview.Location = new System.Drawing.Point(416, 86);
            this.lblInvQtyPreview.Name = "lblInvQtyPreview";
            this.lblInvQtyPreview.Size = new System.Drawing.Size(250, 30);
            this.lblInvQtyPreview.TabIndex = 5;
            this.lblInvQtyPreview.Text = "معاينة: 30.00";
            this.lblInvQtyPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHintFooter
            // 
            this.lblHintFooter.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHintFooter.ForeColor = System.Drawing.Color.FromArgb(95, 106, 119);
            this.lblHintFooter.Location = new System.Drawing.Point(24, 366);
            this.lblHintFooter.Name = "lblHintFooter";
            this.lblHintFooter.Size = new System.Drawing.Size(712, 34);
            this.lblHintFooter.TabIndex = 3;
            this.lblHintFooter.Text = "ملاحظة: يتم تطبيق القيم الجديدة فوراً على حقول الإدخال الرقمية (AlRowadNumericTextBox) والجداول (UIHelper) بعد الحفظ. اختيار (0) يخفي الكسور تماماً.";
            // 
            // Frm_ModuleSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(760, 416);
            this.Controls.Add(this.lblHintFooter);
            this.Controls.Add(this.tabModules);
            this.Controls.Add(this.lblHeaderNote);
            this.Controls.Add(this.settingsToolBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Frm_ModuleSettings";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "متغيرات الإدارات والأرقام العشرية";
            this.tabModules.ResumeLayout(false);
            this.tabAccounting.ResumeLayout(false);
            this.tabAccounting.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAccDecimals)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFxDecimals)).EndInit();
            this.tabSales.ResumeLayout(false);
            this.tabSales.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSalesPriceDecimals)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSalesQtyDecimals)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSalesDiscDecimals)).EndInit();
            this.tabInventory.ResumeLayout(false);
            this.tabInventory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numInvPriceDecimals)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInvQtyDecimals)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private AlRowad_ERP.Controls.AlRowadSettingsToolBar settingsToolBar;
        private System.Windows.Forms.Label lblHeaderNote;
        private System.Windows.Forms.TabControl tabModules;
        private System.Windows.Forms.TabPage tabAccounting;
        private System.Windows.Forms.Label lblAccDecimals;
        private System.Windows.Forms.NumericUpDown numAccDecimals;
        private System.Windows.Forms.Label lblAccPreview;
        private System.Windows.Forms.Label lblFxDecimals;
        private System.Windows.Forms.NumericUpDown numFxDecimals;
        private System.Windows.Forms.Label lblFxPreview;
        private System.Windows.Forms.TabPage tabSales;
        private System.Windows.Forms.Label lblSalesPriceDecimals;
        private System.Windows.Forms.NumericUpDown numSalesPriceDecimals;
        private System.Windows.Forms.Label lblSalesPricePreview;
        private System.Windows.Forms.Label lblSalesQtyDecimals;
        private System.Windows.Forms.NumericUpDown numSalesQtyDecimals;
        private System.Windows.Forms.Label lblSalesQtyPreview;
        private System.Windows.Forms.Label lblSalesDiscDecimals;
        private System.Windows.Forms.NumericUpDown numSalesDiscDecimals;
        private System.Windows.Forms.Label lblSalesDiscPreview;
        private System.Windows.Forms.TabPage tabInventory;
        private System.Windows.Forms.Label lblInvPriceDecimals;
        private System.Windows.Forms.NumericUpDown numInvPriceDecimals;
        private System.Windows.Forms.Label lblInvPricePreview;
        private System.Windows.Forms.Label lblInvQtyDecimals;
        private System.Windows.Forms.NumericUpDown numInvQtyDecimals;
        private System.Windows.Forms.Label lblInvQtyPreview;
        private System.Windows.Forms.Label lblHintFooter;
    }
}
