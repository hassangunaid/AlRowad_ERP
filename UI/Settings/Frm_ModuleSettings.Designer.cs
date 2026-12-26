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
            this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
            this.settingsToolBar = new AlRowad_ERP.Controls.AlRowadSettingsToolBar();
            this.lblHeaderNote = new System.Windows.Forms.Label();
            this.tabModules = new System.Windows.Forms.TabControl();
            this.tabAccounting = new System.Windows.Forms.TabPage();
            this.tlpAccounting = new System.Windows.Forms.TableLayoutPanel();
            this.lblAccDecimals = new System.Windows.Forms.Label();
            this.numAccDecimals = new System.Windows.Forms.NumericUpDown();
            this.lblAccPreview = new System.Windows.Forms.Label();
            this.lblFxDecimals = new System.Windows.Forms.Label();
            this.numFxDecimals = new System.Windows.Forms.NumericUpDown();
            this.lblFxPreview = new System.Windows.Forms.Label();
            this.tabSales = new System.Windows.Forms.TabPage();
            this.tlpSales = new System.Windows.Forms.TableLayoutPanel();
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
            this.tlpInventory = new System.Windows.Forms.TableLayoutPanel();
            this.lblInvPriceDecimals = new System.Windows.Forms.Label();
            this.numInvPriceDecimals = new System.Windows.Forms.NumericUpDown();
            this.lblInvPricePreview = new System.Windows.Forms.Label();
            this.lblInvQtyDecimals = new System.Windows.Forms.Label();
            this.numInvQtyDecimals = new System.Windows.Forms.NumericUpDown();
            this.lblInvQtyPreview = new System.Windows.Forms.Label();
            this.lblHintFooter = new System.Windows.Forms.Label();
            this.tlpRoot.SuspendLayout();
            this.tabModules.SuspendLayout();
            this.tabAccounting.SuspendLayout();
            this.tlpAccounting.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAccDecimals)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFxDecimals)).BeginInit();
            this.tabSales.SuspendLayout();
            this.tlpSales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSalesPriceDecimals)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSalesQtyDecimals)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSalesDiscDecimals)).BeginInit();
            this.tabInventory.SuspendLayout();
            this.tlpInventory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numInvPriceDecimals)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInvQtyDecimals)).BeginInit();
            this.SuspendLayout();
            // 
            // tlpRoot
            // 
            this.tlpRoot.ColumnCount = 1;
            this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.Controls.Add(this.settingsToolBar, 0, 0);
            this.tlpRoot.Controls.Add(this.lblHeaderNote, 0, 1);
            this.tlpRoot.Controls.Add(this.tabModules, 0, 2);
            this.tlpRoot.Controls.Add(this.lblHintFooter, 0, 3);
            this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRoot.Location = new System.Drawing.Point(0, 0);
            this.tlpRoot.Name = "tlpRoot";
            this.tlpRoot.Padding = new System.Windows.Forms.Padding(12);
            this.tlpRoot.RowCount = 4;
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.tlpRoot.Size = new System.Drawing.Size(880, 480);
            this.tlpRoot.TabIndex = 0;
            // 
            // settingsToolBar
            // 
            this.settingsToolBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsToolBar.Location = new System.Drawing.Point(15, 15);
            this.settingsToolBar.Margin = new System.Windows.Forms.Padding(3, 3, 3, 6);
            this.settingsToolBar.Name = "settingsToolBar";
            this.settingsToolBar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.settingsToolBar.Size = new System.Drawing.Size(850, 59);
            this.settingsToolBar.TabIndex = 0;
            // 
            // lblHeaderNote
            // 
            this.lblHeaderNote.BackColor = System.Drawing.Color.FromArgb(26, 58, 95);
            this.lblHeaderNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHeaderNote.ForeColor = System.Drawing.Color.White;
            this.lblHeaderNote.Location = new System.Drawing.Point(15, 83);
            this.lblHeaderNote.Margin = new System.Windows.Forms.Padding(3, 0, 3, 8);
            this.lblHeaderNote.Name = "lblHeaderNote";
            this.lblHeaderNote.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblHeaderNote.Size = new System.Drawing.Size(850, 34);
            this.lblHeaderNote.TabIndex = 1;
            this.lblHeaderNote.Tag = "THEME_IGNORE";
            this.lblHeaderNote.Text = "التحكم المركزي في عدد الأصفار (الخانات العشرية) بعد الفاصلة لكل إدارة (من 0 إلى 6 خانات)";
            this.lblHeaderNote.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabModules
            // 
            this.tabModules.Controls.Add(this.tabAccounting);
            this.tabModules.Controls.Add(this.tabSales);
            this.tabModules.Controls.Add(this.tabInventory);
            this.tabModules.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabModules.Location = new System.Drawing.Point(15, 125);
            this.tabModules.Margin = new System.Windows.Forms.Padding(3, 0, 3, 8);
            this.tabModules.Name = "tabModules";
            this.tabModules.RightToLeftLayout = true;
            this.tabModules.SelectedIndex = 0;
            this.tabModules.Size = new System.Drawing.Size(850, 280);
            this.tabModules.TabIndex = 2;
            // 
            // tabAccounting
            // 
            this.tabAccounting.BackColor = System.Drawing.Color.White;
            this.tabAccounting.Controls.Add(this.tlpAccounting);
            this.tabAccounting.Location = new System.Drawing.Point(4, 34);
            this.tabAccounting.Name = "tabAccounting";
            this.tabAccounting.Padding = new System.Windows.Forms.Padding(14);
            this.tabAccounting.Size = new System.Drawing.Size(842, 242);
            this.tabAccounting.TabIndex = 0;
            this.tabAccounting.Text = "متغيرات إدارة الحسابات";
            // 
            // tlpAccounting
            // 
            this.tlpAccounting.ColumnCount = 3;
            this.tlpAccounting.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpAccounting.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlpAccounting.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpAccounting.Controls.Add(this.lblAccDecimals, 0, 0);
            this.tlpAccounting.Controls.Add(this.numAccDecimals, 1, 0);
            this.tlpAccounting.Controls.Add(this.lblAccPreview, 2, 0);
            this.tlpAccounting.Controls.Add(this.lblFxDecimals, 0, 1);
            this.tlpAccounting.Controls.Add(this.numFxDecimals, 1, 1);
            this.tlpAccounting.Controls.Add(this.lblFxPreview, 2, 1);
            this.tlpAccounting.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpAccounting.Location = new System.Drawing.Point(14, 14);
            this.tlpAccounting.Name = "tlpAccounting";
            this.tlpAccounting.RowCount = 3;
            this.tlpAccounting.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tlpAccounting.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tlpAccounting.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAccounting.Size = new System.Drawing.Size(814, 214);
            this.tlpAccounting.TabIndex = 0;
            // 
            // lblAccDecimals
            // 
            this.lblAccDecimals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAccDecimals.Margin = new System.Windows.Forms.Padding(6);
            this.lblAccDecimals.Name = "lblAccDecimals";
            this.lblAccDecimals.Size = new System.Drawing.Size(335, 46);
            this.lblAccDecimals.TabIndex = 0;
            this.lblAccDecimals.Text = "خانات المبالغ المحاسبية (السندات والقيود):";
            this.lblAccDecimals.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numAccDecimals
            // 
            this.numAccDecimals.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.numAccDecimals.Location = new System.Drawing.Point(353, 14);
            this.numAccDecimals.Margin = new System.Windows.Forms.Padding(6);
            this.numAccDecimals.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            this.numAccDecimals.Name = "numAccDecimals";
            this.numAccDecimals.Size = new System.Drawing.Size(108, 30);
            this.numAccDecimals.TabIndex = 1;
            this.numAccDecimals.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numAccDecimals.Value = new decimal(new int[] { 2, 0, 0, 0 });
            this.numAccDecimals.ValueChanged += new System.EventHandler(this.NumericDecimals_ValueChanged);
            // 
            // lblAccPreview
            // 
            this.lblAccPreview.BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            this.lblAccPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAccPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAccPreview.ForeColor = System.Drawing.Color.FromArgb(26, 82, 118);
            this.lblAccPreview.Location = new System.Drawing.Point(473, 10);
            this.lblAccPreview.Margin = new System.Windows.Forms.Padding(12, 10, 6, 10);
            this.lblAccPreview.Name = "lblAccPreview";
            this.lblAccPreview.Size = new System.Drawing.Size(335, 38);
            this.lblAccPreview.TabIndex = 2;
            this.lblAccPreview.Tag = "THEME_IGNORE";
            this.lblAccPreview.Text = "معاينة: 1,250.00";
            this.lblAccPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFxDecimals
            // 
            this.lblFxDecimals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFxDecimals.Margin = new System.Windows.Forms.Padding(6);
            this.lblFxDecimals.Name = "lblFxDecimals";
            this.lblFxDecimals.Size = new System.Drawing.Size(335, 46);
            this.lblFxDecimals.TabIndex = 3;
            this.lblFxDecimals.Text = "خانات أسعار الصرف بين العملات:";
            this.lblFxDecimals.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numFxDecimals
            // 
            this.numFxDecimals.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.numFxDecimals.Location = new System.Drawing.Point(353, 72);
            this.numFxDecimals.Margin = new System.Windows.Forms.Padding(6);
            this.numFxDecimals.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            this.numFxDecimals.Name = "numFxDecimals";
            this.numFxDecimals.Size = new System.Drawing.Size(108, 30);
            this.numFxDecimals.TabIndex = 4;
            this.numFxDecimals.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numFxDecimals.Value = new decimal(new int[] { 4, 0, 0, 0 });
            this.numFxDecimals.ValueChanged += new System.EventHandler(this.NumericDecimals_ValueChanged);
            // 
            // lblFxPreview
            // 
            this.lblFxPreview.BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            this.lblFxPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblFxPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFxPreview.ForeColor = System.Drawing.Color.FromArgb(26, 82, 118);
            this.lblFxPreview.Location = new System.Drawing.Point(473, 68);
            this.lblFxPreview.Margin = new System.Windows.Forms.Padding(12, 10, 6, 10);
            this.lblFxPreview.Name = "lblFxPreview";
            this.lblFxPreview.Size = new System.Drawing.Size(335, 38);
            this.lblFxPreview.TabIndex = 5;
            this.lblFxPreview.Tag = "THEME_IGNORE";
            this.lblFxPreview.Text = "معاينة: 530.5000";
            this.lblFxPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabSales
            // 
            this.tabSales.BackColor = System.Drawing.Color.White;
            this.tabSales.Controls.Add(this.tlpSales);
            this.tabSales.Location = new System.Drawing.Point(4, 34);
            this.tabSales.Name = "tabSales";
            this.tabSales.Padding = new System.Windows.Forms.Padding(14);
            this.tabSales.Size = new System.Drawing.Size(842, 242);
            this.tabSales.TabIndex = 1;
            this.tabSales.Text = "متغيرات إدارة المبيعات";
            // 
            // tlpSales
            // 
            this.tlpSales.ColumnCount = 3;
            this.tlpSales.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSales.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlpSales.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSales.Controls.Add(this.lblSalesPriceDecimals, 0, 0);
            this.tlpSales.Controls.Add(this.numSalesPriceDecimals, 1, 0);
            this.tlpSales.Controls.Add(this.lblSalesPricePreview, 2, 0);
            this.tlpSales.Controls.Add(this.lblSalesQtyDecimals, 0, 1);
            this.tlpSales.Controls.Add(this.numSalesQtyDecimals, 1, 1);
            this.tlpSales.Controls.Add(this.lblSalesQtyPreview, 2, 1);
            this.tlpSales.Controls.Add(this.lblSalesDiscDecimals, 0, 2);
            this.tlpSales.Controls.Add(this.numSalesDiscDecimals, 1, 2);
            this.tlpSales.Controls.Add(this.lblSalesDiscPreview, 2, 2);
            this.tlpSales.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSales.Location = new System.Drawing.Point(14, 14);
            this.tlpSales.Name = "tlpSales";
            this.tlpSales.RowCount = 4;
            this.tlpSales.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tlpSales.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tlpSales.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tlpSales.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSales.Size = new System.Drawing.Size(814, 214);
            this.tlpSales.TabIndex = 0;
            // 
            // lblSalesPriceDecimals
            // 
            this.lblSalesPriceDecimals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSalesPriceDecimals.Margin = new System.Windows.Forms.Padding(6);
            this.lblSalesPriceDecimals.Name = "lblSalesPriceDecimals";
            this.lblSalesPriceDecimals.Size = new System.Drawing.Size(335, 46);
            this.lblSalesPriceDecimals.TabIndex = 0;
            this.lblSalesPriceDecimals.Text = "خانات أسعار البيع:";
            this.lblSalesPriceDecimals.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numSalesPriceDecimals
            // 
            this.numSalesPriceDecimals.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.numSalesPriceDecimals.Location = new System.Drawing.Point(353, 14);
            this.numSalesPriceDecimals.Margin = new System.Windows.Forms.Padding(6);
            this.numSalesPriceDecimals.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            this.numSalesPriceDecimals.Name = "numSalesPriceDecimals";
            this.numSalesPriceDecimals.Size = new System.Drawing.Size(108, 30);
            this.numSalesPriceDecimals.TabIndex = 1;
            this.numSalesPriceDecimals.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numSalesPriceDecimals.Value = new decimal(new int[] { 2, 0, 0, 0 });
            this.numSalesPriceDecimals.ValueChanged += new System.EventHandler(this.NumericDecimals_ValueChanged);
            // 
            // lblSalesPricePreview
            // 
            this.lblSalesPricePreview.BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            this.lblSalesPricePreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSalesPricePreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSalesPricePreview.ForeColor = System.Drawing.Color.FromArgb(26, 82, 118);
            this.lblSalesPricePreview.Location = new System.Drawing.Point(473, 10);
            this.lblSalesPricePreview.Margin = new System.Windows.Forms.Padding(12, 10, 6, 10);
            this.lblSalesPricePreview.Name = "lblSalesPricePreview";
            this.lblSalesPricePreview.Size = new System.Drawing.Size(335, 38);
            this.lblSalesPricePreview.TabIndex = 2;
            this.lblSalesPricePreview.Tag = "THEME_IGNORE";
            this.lblSalesPricePreview.Text = "معاينة: 250.00";
            this.lblSalesPricePreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSalesQtyDecimals
            // 
            this.lblSalesQtyDecimals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSalesQtyDecimals.Margin = new System.Windows.Forms.Padding(6);
            this.lblSalesQtyDecimals.Name = "lblSalesQtyDecimals";
            this.lblSalesQtyDecimals.Size = new System.Drawing.Size(335, 46);
            this.lblSalesQtyDecimals.TabIndex = 3;
            this.lblSalesQtyDecimals.Text = "خانات كميات المبيعات:";
            this.lblSalesQtyDecimals.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numSalesQtyDecimals
            // 
            this.numSalesQtyDecimals.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.numSalesQtyDecimals.Location = new System.Drawing.Point(353, 72);
            this.numSalesQtyDecimals.Margin = new System.Windows.Forms.Padding(6);
            this.numSalesQtyDecimals.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            this.numSalesQtyDecimals.Name = "numSalesQtyDecimals";
            this.numSalesQtyDecimals.Size = new System.Drawing.Size(108, 30);
            this.numSalesQtyDecimals.TabIndex = 4;
            this.numSalesQtyDecimals.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numSalesQtyDecimals.Value = new decimal(new int[] { 2, 0, 0, 0 });
            this.numSalesQtyDecimals.ValueChanged += new System.EventHandler(this.NumericDecimals_ValueChanged);
            // 
            // lblSalesQtyPreview
            // 
            this.lblSalesQtyPreview.BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            this.lblSalesQtyPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSalesQtyPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSalesQtyPreview.ForeColor = System.Drawing.Color.FromArgb(26, 82, 118);
            this.lblSalesQtyPreview.Location = new System.Drawing.Point(473, 68);
            this.lblSalesQtyPreview.Margin = new System.Windows.Forms.Padding(12, 10, 6, 10);
            this.lblSalesQtyPreview.Name = "lblSalesQtyPreview";
            this.lblSalesQtyPreview.Size = new System.Drawing.Size(335, 38);
            this.lblSalesQtyPreview.TabIndex = 5;
            this.lblSalesQtyPreview.Tag = "THEME_IGNORE";
            this.lblSalesQtyPreview.Text = "معاينة: 15.00";
            this.lblSalesQtyPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSalesDiscDecimals
            // 
            this.lblSalesDiscDecimals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSalesDiscDecimals.Margin = new System.Windows.Forms.Padding(6);
            this.lblSalesDiscDecimals.Name = "lblSalesDiscDecimals";
            this.lblSalesDiscDecimals.Size = new System.Drawing.Size(335, 46);
            this.lblSalesDiscDecimals.TabIndex = 6;
            this.lblSalesDiscDecimals.Text = "خانات الخصومات والنسب:";
            this.lblSalesDiscDecimals.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numSalesDiscDecimals
            // 
            this.numSalesDiscDecimals.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.numSalesDiscDecimals.Location = new System.Drawing.Point(353, 130);
            this.numSalesDiscDecimals.Margin = new System.Windows.Forms.Padding(6);
            this.numSalesDiscDecimals.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            this.numSalesDiscDecimals.Name = "numSalesDiscDecimals";
            this.numSalesDiscDecimals.Size = new System.Drawing.Size(108, 30);
            this.numSalesDiscDecimals.TabIndex = 7;
            this.numSalesDiscDecimals.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numSalesDiscDecimals.Value = new decimal(new int[] { 2, 0, 0, 0 });
            this.numSalesDiscDecimals.ValueChanged += new System.EventHandler(this.NumericDecimals_ValueChanged);
            // 
            // lblSalesDiscPreview
            // 
            this.lblSalesDiscPreview.BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            this.lblSalesDiscPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSalesDiscPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSalesDiscPreview.ForeColor = System.Drawing.Color.FromArgb(26, 82, 118);
            this.lblSalesDiscPreview.Location = new System.Drawing.Point(473, 126);
            this.lblSalesDiscPreview.Margin = new System.Windows.Forms.Padding(12, 10, 6, 10);
            this.lblSalesDiscPreview.Name = "lblSalesDiscPreview";
            this.lblSalesDiscPreview.Size = new System.Drawing.Size(335, 38);
            this.lblSalesDiscPreview.TabIndex = 8;
            this.lblSalesDiscPreview.Tag = "THEME_IGNORE";
            this.lblSalesDiscPreview.Text = "معاينة: 5.00 %";
            this.lblSalesDiscPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabInventory
            // 
            this.tabInventory.BackColor = System.Drawing.Color.White;
            this.tabInventory.Controls.Add(this.tlpInventory);
            this.tabInventory.Location = new System.Drawing.Point(4, 34);
            this.tabInventory.Name = "tabInventory";
            this.tabInventory.Padding = new System.Windows.Forms.Padding(14);
            this.tabInventory.Size = new System.Drawing.Size(842, 242);
            this.tabInventory.TabIndex = 2;
            this.tabInventory.Text = "متغيرات إدارة المخازن";
            // 
            // tlpInventory
            // 
            this.tlpInventory.ColumnCount = 3;
            this.tlpInventory.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpInventory.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlpInventory.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpInventory.Controls.Add(this.lblInvPriceDecimals, 0, 0);
            this.tlpInventory.Controls.Add(this.numInvPriceDecimals, 1, 0);
            this.tlpInventory.Controls.Add(this.lblInvPricePreview, 2, 0);
            this.tlpInventory.Controls.Add(this.lblInvQtyDecimals, 0, 1);
            this.tlpInventory.Controls.Add(this.numInvQtyDecimals, 1, 1);
            this.tlpInventory.Controls.Add(this.lblInvQtyPreview, 2, 1);
            this.tlpInventory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpInventory.Location = new System.Drawing.Point(14, 14);
            this.tlpInventory.Name = "tlpInventory";
            this.tlpInventory.RowCount = 3;
            this.tlpInventory.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tlpInventory.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tlpInventory.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpInventory.Size = new System.Drawing.Size(814, 214);
            this.tlpInventory.TabIndex = 0;
            // 
            // lblInvPriceDecimals
            // 
            this.lblInvPriceDecimals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInvPriceDecimals.Margin = new System.Windows.Forms.Padding(6);
            this.lblInvPriceDecimals.Name = "lblInvPriceDecimals";
            this.lblInvPriceDecimals.Size = new System.Drawing.Size(335, 46);
            this.lblInvPriceDecimals.TabIndex = 0;
            this.lblInvPriceDecimals.Text = "خانات أسعار الأصناف والتكلفة:";
            this.lblInvPriceDecimals.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numInvPriceDecimals
            // 
            this.numInvPriceDecimals.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.numInvPriceDecimals.Location = new System.Drawing.Point(353, 14);
            this.numInvPriceDecimals.Margin = new System.Windows.Forms.Padding(6);
            this.numInvPriceDecimals.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            this.numInvPriceDecimals.Name = "numInvPriceDecimals";
            this.numInvPriceDecimals.Size = new System.Drawing.Size(108, 30);
            this.numInvPriceDecimals.TabIndex = 1;
            this.numInvPriceDecimals.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numInvPriceDecimals.Value = new decimal(new int[] { 2, 0, 0, 0 });
            this.numInvPriceDecimals.ValueChanged += new System.EventHandler(this.NumericDecimals_ValueChanged);
            // 
            // lblInvPricePreview
            // 
            this.lblInvPricePreview.BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            this.lblInvPricePreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblInvPricePreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInvPricePreview.ForeColor = System.Drawing.Color.FromArgb(26, 82, 118);
            this.lblInvPricePreview.Location = new System.Drawing.Point(473, 10);
            this.lblInvPricePreview.Margin = new System.Windows.Forms.Padding(12, 10, 6, 10);
            this.lblInvPricePreview.Name = "lblInvPricePreview";
            this.lblInvPricePreview.Size = new System.Drawing.Size(335, 38);
            this.lblInvPricePreview.TabIndex = 2;
            this.lblInvPricePreview.Tag = "THEME_IGNORE";
            this.lblInvPricePreview.Text = "معاينة: 120.00";
            this.lblInvPricePreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblInvQtyDecimals
            // 
            this.lblInvQtyDecimals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInvQtyDecimals.Margin = new System.Windows.Forms.Padding(6);
            this.lblInvQtyDecimals.Name = "lblInvQtyDecimals";
            this.lblInvQtyDecimals.Size = new System.Drawing.Size(335, 46);
            this.lblInvQtyDecimals.TabIndex = 3;
            this.lblInvQtyDecimals.Text = "خانات الكميات والأرصدة المخزنية:";
            this.lblInvQtyDecimals.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numInvQtyDecimals
            // 
            this.numInvQtyDecimals.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.numInvQtyDecimals.Location = new System.Drawing.Point(353, 72);
            this.numInvQtyDecimals.Margin = new System.Windows.Forms.Padding(6);
            this.numInvQtyDecimals.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            this.numInvQtyDecimals.Name = "numInvQtyDecimals";
            this.numInvQtyDecimals.Size = new System.Drawing.Size(108, 30);
            this.numInvQtyDecimals.TabIndex = 4;
            this.numInvQtyDecimals.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numInvQtyDecimals.Value = new decimal(new int[] { 2, 0, 0, 0 });
            this.numInvQtyDecimals.ValueChanged += new System.EventHandler(this.NumericDecimals_ValueChanged);
            // 
            // lblInvQtyPreview
            // 
            this.lblInvQtyPreview.BackColor = System.Drawing.Color.FromArgb(240, 245, 250);
            this.lblInvQtyPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblInvQtyPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInvQtyPreview.ForeColor = System.Drawing.Color.FromArgb(26, 82, 118);
            this.lblInvQtyPreview.Location = new System.Drawing.Point(473, 68);
            this.lblInvQtyPreview.Margin = new System.Windows.Forms.Padding(12, 10, 6, 10);
            this.lblInvQtyPreview.Name = "lblInvQtyPreview";
            this.lblInvQtyPreview.Size = new System.Drawing.Size(335, 38);
            this.lblInvQtyPreview.TabIndex = 5;
            this.lblInvQtyPreview.Tag = "THEME_IGNORE";
            this.lblInvQtyPreview.Text = "معاينة: 30.00";
            this.lblInvQtyPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHintFooter
            // 
            this.lblHintFooter.AutoSize = true;
            this.lblHintFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHintFooter.ForeColor = System.Drawing.Color.FromArgb(95, 106, 119);
            this.lblHintFooter.Location = new System.Drawing.Point(15, 413);
            this.lblHintFooter.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lblHintFooter.Name = "lblHintFooter";
            this.lblHintFooter.Size = new System.Drawing.Size(850, 51);
            this.lblHintFooter.TabIndex = 3;
            this.lblHintFooter.Text = "ملاحظة: يتم تطبيق القيم الجديدة فوراً على حقول الإدخال الرقمية (AlRowadNumericTextBox) والجداول (UIHelper) بعد الحفظ. اختيار (0) يخفي الكسور تماماً.";
            this.lblHintFooter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Frm_ModuleSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(880, 480);
            this.Controls.Add(this.tlpRoot);
            this.MinimumSize = new System.Drawing.Size(780, 440);
            this.Name = "Frm_ModuleSettings";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "متغيرات الإدارات والأرقام العشرية";
            this.tlpRoot.ResumeLayout(false);
            this.tlpRoot.PerformLayout();
            this.tabModules.ResumeLayout(false);
            this.tabAccounting.ResumeLayout(false);
            this.tlpAccounting.ResumeLayout(false);
            this.tlpAccounting.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAccDecimals)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFxDecimals)).EndInit();
            this.tabSales.ResumeLayout(false);
            this.tlpSales.ResumeLayout(false);
            this.tlpSales.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSalesPriceDecimals)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSalesQtyDecimals)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSalesDiscDecimals)).EndInit();
            this.tabInventory.ResumeLayout(false);
            this.tlpInventory.ResumeLayout(false);
            this.tlpInventory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numInvPriceDecimals)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInvQtyDecimals)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRoot;
        private AlRowad_ERP.Controls.AlRowadSettingsToolBar settingsToolBar;
        private System.Windows.Forms.Label lblHeaderNote;
        private System.Windows.Forms.TabControl tabModules;
        private System.Windows.Forms.TabPage tabAccounting;
        private System.Windows.Forms.TableLayoutPanel tlpAccounting;
        private System.Windows.Forms.Label lblAccDecimals;
        private System.Windows.Forms.NumericUpDown numAccDecimals;
        private System.Windows.Forms.Label lblAccPreview;
        private System.Windows.Forms.Label lblFxDecimals;
        private System.Windows.Forms.NumericUpDown numFxDecimals;
        private System.Windows.Forms.Label lblFxPreview;
        private System.Windows.Forms.TabPage tabSales;
        private System.Windows.Forms.TableLayoutPanel tlpSales;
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
        private System.Windows.Forms.TableLayoutPanel tlpInventory;
        private System.Windows.Forms.Label lblInvPriceDecimals;
        private System.Windows.Forms.NumericUpDown numInvPriceDecimals;
        private System.Windows.Forms.Label lblInvPricePreview;
        private System.Windows.Forms.Label lblInvQtyDecimals;
        private System.Windows.Forms.NumericUpDown numInvQtyDecimals;
        private System.Windows.Forms.Label lblInvQtyPreview;
        private System.Windows.Forms.Label lblHintFooter;
    }
}
