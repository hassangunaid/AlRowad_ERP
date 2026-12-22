namespace AlRowad_ERP.UI.Reports
{
    partial class Frm_AccountStatementOptionsDialog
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
            this.grpPeriodAndCurrency = new System.Windows.Forms.GroupBox();
            this.chkForeignAsLocal = new System.Windows.Forms.CheckBox();
            this.cmbCurrency = new System.Windows.Forms.ComboBox();
            this.lblCurrency = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblToDate = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblFromDate = new System.Windows.Forms.Label();

            this.grpAccounts = new System.Windows.Forms.GroupBox();
            this.chkHideZeroBalance = new System.Windows.Forms.CheckBox();
            this.chkShowOpening = new System.Windows.Forms.CheckBox();
            this.chkIncludeSubAccounts = new System.Windows.Forms.CheckBox();
            this.pnlAnalyticRange = new System.Windows.Forms.Panel();
            this.btnPickAnalyticTo = new System.Windows.Forms.Button();
            this.txtAnalyticTo = new System.Windows.Forms.TextBox();
            this.lblAnalyticTo = new System.Windows.Forms.Label();
            this.btnPickAnalyticFrom = new System.Windows.Forms.Button();
            this.txtAnalyticFrom = new System.Windows.Forms.TextBox();
            this.lblAnalyticFrom = new System.Windows.Forms.Label();
            this.btnPickParentTo = new System.Windows.Forms.Button();
            this.txtParentTo = new System.Windows.Forms.TextBox();
            this.lblParentTo = new System.Windows.Forms.Label();
            this.btnPickParentFrom = new System.Windows.Forms.Button();
            this.txtParentFrom = new System.Windows.Forms.TextBox();
            this.lblParentFrom = new System.Windows.Forms.Label();

            this.grpDisplayAndPosting = new System.Windows.Forms.GroupBox();
            this.chkShowDocDetails = new System.Windows.Forms.CheckBox();
            this.chkRunningBalance = new System.Windows.Forms.CheckBox();
            this.cmbPostingMode = new System.Windows.Forms.ComboBox();
            this.lblPostingMode = new System.Windows.Forms.Label();
            this.cmbViewMode = new System.Windows.Forms.ComboBox();
            this.lblViewMode = new System.Windows.Forms.Label();

            this.grpFiltersAndAudit = new System.Windows.Forms.GroupBox();
            this.chkShowAudit = new System.Windows.Forms.CheckBox();
            this.numAmountTo = new System.Windows.Forms.NumericUpDown();
            this.lblAmountTo = new System.Windows.Forms.Label();
            this.numAmountFrom = new System.Windows.Forms.NumericUpDown();
            this.lblAmountFrom = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.cmbDocType = new System.Windows.Forms.ComboBox();
            this.lblDocType = new System.Windows.Forms.Label();

            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            this.grpPeriodAndCurrency.SuspendLayout();
            this.grpAccounts.SuspendLayout();
            this.pnlAnalyticRange.SuspendLayout();
            this.grpDisplayAndPosting.SuspendLayout();
            this.grpFiltersAndAudit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAmountTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAmountFrom)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();

            // 1. grpPeriodAndCurrency
            this.grpPeriodAndCurrency.Controls.Add(this.chkForeignAsLocal);
            this.grpPeriodAndCurrency.Controls.Add(this.cmbCurrency);
            this.grpPeriodAndCurrency.Controls.Add(this.lblCurrency);
            this.grpPeriodAndCurrency.Controls.Add(this.dtpTo);
            this.grpPeriodAndCurrency.Controls.Add(this.lblToDate);
            this.grpPeriodAndCurrency.Controls.Add(this.dtpFrom);
            this.grpPeriodAndCurrency.Controls.Add(this.lblFromDate);
            this.grpPeriodAndCurrency.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpPeriodAndCurrency.ForeColor = System.Drawing.Color.DarkBlue;
            this.grpPeriodAndCurrency.Location = new System.Drawing.Point(16, 12);
            this.grpPeriodAndCurrency.Name = "grpPeriodAndCurrency";
            this.grpPeriodAndCurrency.Size = new System.Drawing.Size(788, 104);
            this.grpPeriodAndCurrency.TabIndex = 0;
            this.grpPeriodAndCurrency.TabStop = false;
            this.grpPeriodAndCurrency.Text = "1. الفترة الزمنية والعملة";

            this.lblFromDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblFromDate.ForeColor = System.Drawing.Color.Black;
            this.lblFromDate.Location = new System.Drawing.Point(710, 31);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(62, 22);
            this.lblFromDate.TabIndex = 0;
            this.lblFromDate.Text = "من تاريخ:";
            this.lblFromDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.dtpFrom.CustomFormat = "yyyy/MM/dd";
            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(556, 28);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dtpFrom.RightToLeftLayout = true;
            this.dtpFrom.Size = new System.Drawing.Size(148, 27);
            this.dtpFrom.TabIndex = 1;

            this.lblToDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblToDate.ForeColor = System.Drawing.Color.Black;
            this.lblToDate.Location = new System.Drawing.Point(478, 31);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(68, 22);
            this.lblToDate.TabIndex = 2;
            this.lblToDate.Text = "إلى تاريخ:";
            this.lblToDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.dtpTo.CustomFormat = "yyyy/MM/dd";
            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(324, 28);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dtpTo.RightToLeftLayout = true;
            this.dtpTo.Size = new System.Drawing.Size(148, 27);
            this.dtpTo.TabIndex = 3;

            this.lblCurrency.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblCurrency.ForeColor = System.Drawing.Color.Black;
            this.lblCurrency.Location = new System.Drawing.Point(262, 31);
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.Size = new System.Drawing.Size(52, 22);
            this.lblCurrency.TabIndex = 4;
            this.lblCurrency.Text = "العملة:";
            this.lblCurrency.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.cmbCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCurrency.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbCurrency.FormattingEnabled = true;
            this.cmbCurrency.Location = new System.Drawing.Point(16, 28);
            this.cmbCurrency.Name = "cmbCurrency";
            this.cmbCurrency.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbCurrency.Size = new System.Drawing.Size(240, 28);
            this.cmbCurrency.TabIndex = 5;

            this.chkForeignAsLocal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.chkForeignAsLocal.ForeColor = System.Drawing.Color.Black;
            this.chkForeignAsLocal.Location = new System.Drawing.Point(252, 68);
            this.chkForeignAsLocal.Name = "chkForeignAsLocal";
            this.chkForeignAsLocal.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkForeignAsLocal.Size = new System.Drawing.Size(520, 24);
            this.chkForeignAsLocal.TabIndex = 6;
            this.chkForeignAsLocal.Text = "العملات الأجنبية مقابل بالمحلي (الافتراضي: صفحات منفصلة لكل عملة)";
            this.chkForeignAsLocal.UseVisualStyleBackColor = true;

            // 2. grpAccounts
            this.grpAccounts.Controls.Add(this.chkHideZeroBalance);
            this.grpAccounts.Controls.Add(this.chkShowOpening);
            this.grpAccounts.Controls.Add(this.chkIncludeSubAccounts);
            this.grpAccounts.Controls.Add(this.pnlAnalyticRange);
            this.grpAccounts.Controls.Add(this.btnPickParentTo);
            this.grpAccounts.Controls.Add(this.txtParentTo);
            this.grpAccounts.Controls.Add(this.lblParentTo);
            this.grpAccounts.Controls.Add(this.btnPickParentFrom);
            this.grpAccounts.Controls.Add(this.txtParentFrom);
            this.grpAccounts.Controls.Add(this.lblParentFrom);
            this.grpAccounts.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpAccounts.ForeColor = System.Drawing.Color.DarkBlue;
            this.grpAccounts.Location = new System.Drawing.Point(16, 124);
            this.grpAccounts.Name = "grpAccounts";
            this.grpAccounts.Size = new System.Drawing.Size(788, 178);
            this.grpAccounts.TabIndex = 1;
            this.grpAccounts.TabStop = false;
            this.grpAccounts.Text = "2. نطاق الحسابات والتسلسل (F9 للبحث)";

            this.lblParentFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblParentFrom.ForeColor = System.Drawing.Color.Black;
            this.lblParentFrom.Location = new System.Drawing.Point(664, 31);
            this.lblParentFrom.Name = "lblParentFrom";
            this.lblParentFrom.Size = new System.Drawing.Size(108, 22);
            this.lblParentFrom.TabIndex = 0;
            this.lblParentFrom.Text = "من حساب رئيسي:";
            this.lblParentFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtParentFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtParentFrom.Location = new System.Drawing.Point(450, 28);
            this.txtParentFrom.Name = "txtParentFrom";
            this.txtParentFrom.Size = new System.Drawing.Size(208, 27);
            this.txtParentFrom.TabIndex = 1;

            this.btnPickParentFrom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPickParentFrom.ForeColor = System.Drawing.Color.Black;
            this.btnPickParentFrom.Location = new System.Drawing.Point(412, 27);
            this.btnPickParentFrom.Name = "btnPickParentFrom";
            this.btnPickParentFrom.Size = new System.Drawing.Size(34, 29);
            this.btnPickParentFrom.TabIndex = 2;
            this.btnPickParentFrom.Text = "...";
            this.btnPickParentFrom.UseVisualStyleBackColor = true;

            this.lblParentTo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblParentTo.ForeColor = System.Drawing.Color.Black;
            this.lblParentTo.Location = new System.Drawing.Point(284, 31);
            this.lblParentTo.Name = "lblParentTo";
            this.lblParentTo.Size = new System.Drawing.Size(114, 22);
            this.lblParentTo.TabIndex = 3;
            this.lblParentTo.Text = "إلى حساب رئيسي:";
            this.lblParentTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtParentTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtParentTo.Location = new System.Drawing.Point(54, 28);
            this.txtParentTo.Name = "txtParentTo";
            this.txtParentTo.Size = new System.Drawing.Size(224, 27);
            this.txtParentTo.TabIndex = 4;

            this.btnPickParentTo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPickParentTo.ForeColor = System.Drawing.Color.Black;
            this.btnPickParentTo.Location = new System.Drawing.Point(16, 27);
            this.btnPickParentTo.Name = "btnPickParentTo";
            this.btnPickParentTo.Size = new System.Drawing.Size(34, 29);
            this.btnPickParentTo.TabIndex = 5;
            this.btnPickParentTo.Text = "...";
            this.btnPickParentTo.UseVisualStyleBackColor = true;

            this.pnlAnalyticRange.Controls.Add(this.btnPickAnalyticTo);
            this.pnlAnalyticRange.Controls.Add(this.txtAnalyticTo);
            this.pnlAnalyticRange.Controls.Add(this.lblAnalyticTo);
            this.pnlAnalyticRange.Controls.Add(this.btnPickAnalyticFrom);
            this.pnlAnalyticRange.Controls.Add(this.txtAnalyticFrom);
            this.pnlAnalyticRange.Controls.Add(this.lblAnalyticFrom);
            this.pnlAnalyticRange.Location = new System.Drawing.Point(10, 62);
            this.pnlAnalyticRange.Name = "pnlAnalyticRange";
            this.pnlAnalyticRange.Size = new System.Drawing.Size(768, 38);
            this.pnlAnalyticRange.TabIndex = 6;

            this.lblAnalyticFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblAnalyticFrom.ForeColor = System.Drawing.Color.Black;
            this.lblAnalyticFrom.Location = new System.Drawing.Point(654, 8);
            this.lblAnalyticFrom.Name = "lblAnalyticFrom";
            this.lblAnalyticFrom.Size = new System.Drawing.Size(108, 22);
            this.lblAnalyticFrom.TabIndex = 0;
            this.lblAnalyticFrom.Text = "من حساب تحليلي:";
            this.lblAnalyticFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtAnalyticFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtAnalyticFrom.Location = new System.Drawing.Point(440, 5);
            this.txtAnalyticFrom.Name = "txtAnalyticFrom";
            this.txtAnalyticFrom.Size = new System.Drawing.Size(208, 27);
            this.txtAnalyticFrom.TabIndex = 1;

            this.btnPickAnalyticFrom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPickAnalyticFrom.ForeColor = System.Drawing.Color.Black;
            this.btnPickAnalyticFrom.Location = new System.Drawing.Point(402, 4);
            this.btnPickAnalyticFrom.Name = "btnPickAnalyticFrom";
            this.btnPickAnalyticFrom.Size = new System.Drawing.Size(34, 29);
            this.btnPickAnalyticFrom.TabIndex = 2;
            this.btnPickAnalyticFrom.Text = "...";
            this.btnPickAnalyticFrom.UseVisualStyleBackColor = true;

            this.lblAnalyticTo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblAnalyticTo.ForeColor = System.Drawing.Color.Black;
            this.lblAnalyticTo.Location = new System.Drawing.Point(274, 8);
            this.lblAnalyticTo.Name = "lblAnalyticTo";
            this.lblAnalyticTo.Size = new System.Drawing.Size(114, 22);
            this.lblAnalyticTo.TabIndex = 3;
            this.lblAnalyticTo.Text = "إلى حساب تحليلي:";
            this.lblAnalyticTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtAnalyticTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtAnalyticTo.Location = new System.Drawing.Point(44, 5);
            this.txtAnalyticTo.Name = "txtAnalyticTo";
            this.txtAnalyticTo.Size = new System.Drawing.Size(224, 27);
            this.txtAnalyticTo.TabIndex = 4;

            this.btnPickAnalyticTo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPickAnalyticTo.ForeColor = System.Drawing.Color.Black;
            this.btnPickAnalyticTo.Location = new System.Drawing.Point(6, 4);
            this.btnPickAnalyticTo.Name = "btnPickAnalyticTo";
            this.btnPickAnalyticTo.Size = new System.Drawing.Size(34, 29);
            this.btnPickAnalyticTo.TabIndex = 5;
            this.btnPickAnalyticTo.Text = "...";
            this.btnPickAnalyticTo.UseVisualStyleBackColor = true;

            this.chkIncludeSubAccounts.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.chkIncludeSubAccounts.ForeColor = System.Drawing.Color.Black;
            this.chkIncludeSubAccounts.Location = new System.Drawing.Point(412, 108);
            this.chkIncludeSubAccounts.Name = "chkIncludeSubAccounts";
            this.chkIncludeSubAccounts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkIncludeSubAccounts.Size = new System.Drawing.Size(360, 24);
            this.chkIncludeSubAccounts.TabIndex = 7;
            this.chkIncludeSubAccounts.Text = "تضمين الحسابات الفرعية تلقائياً (عند اختيار حساب أب)";
            this.chkIncludeSubAccounts.UseVisualStyleBackColor = true;

            this.chkShowOpening.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.chkShowOpening.ForeColor = System.Drawing.Color.Black;
            this.chkShowOpening.Location = new System.Drawing.Point(16, 108);
            this.chkShowOpening.Name = "chkShowOpening";
            this.chkShowOpening.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkShowOpening.Size = new System.Drawing.Size(382, 24);
            this.chkShowOpening.TabIndex = 8;
            this.chkShowOpening.Text = "إظهار الرصيد الافتتاحي";
            this.chkShowOpening.UseVisualStyleBackColor = true;

            this.chkHideZeroBalance.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.chkHideZeroBalance.ForeColor = System.Drawing.Color.Black;
            this.chkHideZeroBalance.Location = new System.Drawing.Point(252, 142);
            this.chkHideZeroBalance.Name = "chkHideZeroBalance";
            this.chkHideZeroBalance.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkHideZeroBalance.Size = new System.Drawing.Size(520, 24);
            this.chkHideZeroBalance.TabIndex = 9;
            this.chkHideZeroBalance.Text = "إخفاء الحسابات التي لا تحتوي على حركات ضمن الفترة (أو ذات الرصيد الصفري)";
            this.chkHideZeroBalance.UseVisualStyleBackColor = true;

            // 3. grpDisplayAndPosting
            this.grpDisplayAndPosting.Controls.Add(this.chkShowDocDetails);
            this.grpDisplayAndPosting.Controls.Add(this.chkRunningBalance);
            this.grpDisplayAndPosting.Controls.Add(this.cmbPostingMode);
            this.grpDisplayAndPosting.Controls.Add(this.lblPostingMode);
            this.grpDisplayAndPosting.Controls.Add(this.cmbViewMode);
            this.grpDisplayAndPosting.Controls.Add(this.lblViewMode);
            this.grpDisplayAndPosting.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpDisplayAndPosting.ForeColor = System.Drawing.Color.DarkBlue;
            this.grpDisplayAndPosting.Location = new System.Drawing.Point(16, 308);
            this.grpDisplayAndPosting.Name = "grpDisplayAndPosting";
            this.grpDisplayAndPosting.Size = new System.Drawing.Size(788, 104);
            this.grpDisplayAndPosting.TabIndex = 2;
            this.grpDisplayAndPosting.TabStop = false;
            this.grpDisplayAndPosting.Text = "3. نمط العرض والترحيل والحمولات";

            this.lblViewMode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblViewMode.ForeColor = System.Drawing.Color.Black;
            this.lblViewMode.Location = new System.Drawing.Point(690, 31);
            this.lblViewMode.Name = "lblViewMode";
            this.lblViewMode.Size = new System.Drawing.Size(82, 22);
            this.lblViewMode.TabIndex = 0;
            this.lblViewMode.Text = "نمط العرض:";
            this.lblViewMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.cmbViewMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbViewMode.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbViewMode.FormattingEnabled = true;
            this.cmbViewMode.Location = new System.Drawing.Point(450, 28);
            this.cmbViewMode.Name = "cmbViewMode";
            this.cmbViewMode.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbViewMode.Size = new System.Drawing.Size(234, 28);
            this.cmbViewMode.TabIndex = 1;

            this.lblPostingMode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblPostingMode.ForeColor = System.Drawing.Color.Black;
            this.lblPostingMode.Location = new System.Drawing.Point(352, 31);
            this.lblPostingMode.Name = "lblPostingMode";
            this.lblPostingMode.Size = new System.Drawing.Size(86, 22);
            this.lblPostingMode.TabIndex = 2;
            this.lblPostingMode.Text = "حالة الترحيل:";
            this.lblPostingMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.cmbPostingMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPostingMode.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbPostingMode.FormattingEnabled = true;
            this.cmbPostingMode.Location = new System.Drawing.Point(16, 28);
            this.cmbPostingMode.Name = "cmbPostingMode";
            this.cmbPostingMode.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbPostingMode.Size = new System.Drawing.Size(330, 28);
            this.cmbPostingMode.TabIndex = 3;

            this.chkRunningBalance.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.chkRunningBalance.ForeColor = System.Drawing.Color.Black;
            this.chkRunningBalance.Location = new System.Drawing.Point(450, 68);
            this.chkRunningBalance.Name = "chkRunningBalance";
            this.chkRunningBalance.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkRunningBalance.Size = new System.Drawing.Size(322, 24);
            this.chkRunningBalance.TabIndex = 4;
            this.chkRunningBalance.Text = "إظهار عمود الرصيد التراكمي";
            this.chkRunningBalance.UseVisualStyleBackColor = true;

            this.chkShowDocDetails.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.chkShowDocDetails.ForeColor = System.Drawing.Color.Black;
            this.chkShowDocDetails.Location = new System.Drawing.Point(16, 68);
            this.chkShowDocDetails.Name = "chkShowDocDetails";
            this.chkShowDocDetails.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkShowDocDetails.Size = new System.Drawing.Size(382, 24);
            this.chkShowDocDetails.TabIndex = 5;
            this.chkShowDocDetails.Text = "إظهار بيانات المستند أسفل حركته";
            this.chkShowDocDetails.UseVisualStyleBackColor = true;

            // 4. grpFiltersAndAudit
            this.grpFiltersAndAudit.Controls.Add(this.chkShowAudit);
            this.grpFiltersAndAudit.Controls.Add(this.numAmountTo);
            this.grpFiltersAndAudit.Controls.Add(this.lblAmountTo);
            this.grpFiltersAndAudit.Controls.Add(this.numAmountFrom);
            this.grpFiltersAndAudit.Controls.Add(this.lblAmountFrom);
            this.grpFiltersAndAudit.Controls.Add(this.txtSearch);
            this.grpFiltersAndAudit.Controls.Add(this.lblSearch);
            this.grpFiltersAndAudit.Controls.Add(this.cmbDocType);
            this.grpFiltersAndAudit.Controls.Add(this.lblDocType);
            this.grpFiltersAndAudit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpFiltersAndAudit.ForeColor = System.Drawing.Color.DarkBlue;
            this.grpFiltersAndAudit.Location = new System.Drawing.Point(16, 420);
            this.grpFiltersAndAudit.Name = "grpFiltersAndAudit";
            this.grpFiltersAndAudit.Size = new System.Drawing.Size(788, 148);
            this.grpFiltersAndAudit.TabIndex = 3;
            this.grpFiltersAndAudit.TabStop = false;
            this.grpFiltersAndAudit.Text = "4. فلاتر المستندات والمبالغ والرقابة";

            this.lblDocType.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblDocType.ForeColor = System.Drawing.Color.Black;
            this.lblDocType.Location = new System.Drawing.Point(684, 31);
            this.lblDocType.Name = "lblDocType";
            this.lblDocType.Size = new System.Drawing.Size(88, 22);
            this.lblDocType.TabIndex = 0;
            this.lblDocType.Text = "نوع المستند:";
            this.lblDocType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.cmbDocType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDocType.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbDocType.FormattingEnabled = true;
            this.cmbDocType.Location = new System.Drawing.Point(450, 28);
            this.cmbDocType.Name = "cmbDocType";
            this.cmbDocType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbDocType.Size = new System.Drawing.Size(228, 28);
            this.cmbDocType.TabIndex = 1;

            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblSearch.ForeColor = System.Drawing.Color.Black;
            this.lblSearch.Location = new System.Drawing.Point(304, 31);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(134, 22);
            this.lblSearch.TabIndex = 2;
            this.lblSearch.Text = "بحث بالبيان / المرجع:";
            this.lblSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSearch.Location = new System.Drawing.Point(16, 28);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(282, 27);
            this.txtSearch.TabIndex = 3;

            this.lblAmountFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblAmountFrom.ForeColor = System.Drawing.Color.Black;
            this.lblAmountFrom.Location = new System.Drawing.Point(684, 71);
            this.lblAmountFrom.Name = "lblAmountFrom";
            this.lblAmountFrom.Size = new System.Drawing.Size(88, 22);
            this.lblAmountFrom.TabIndex = 4;
            this.lblAmountFrom.Text = "المبلغ من:";
            this.lblAmountFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.numAmountFrom.DecimalPlaces = 2;
            this.numAmountFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numAmountFrom.Location = new System.Drawing.Point(450, 68);
            this.numAmountFrom.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            this.numAmountFrom.Name = "numAmountFrom";
            this.numAmountFrom.Size = new System.Drawing.Size(228, 27);
            this.numAmountFrom.TabIndex = 5;
            this.numAmountFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numAmountFrom.ThousandsSeparator = true;

            this.lblAmountTo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblAmountTo.ForeColor = System.Drawing.Color.Black;
            this.lblAmountTo.Location = new System.Drawing.Point(304, 71);
            this.lblAmountTo.Name = "lblAmountTo";
            this.lblAmountTo.Size = new System.Drawing.Size(134, 22);
            this.lblAmountTo.TabIndex = 6;
            this.lblAmountTo.Text = "إلى مبلغ:";
            this.lblAmountTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.numAmountTo.DecimalPlaces = 2;
            this.numAmountTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numAmountTo.Location = new System.Drawing.Point(16, 68);
            this.numAmountTo.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            this.numAmountTo.Name = "numAmountTo";
            this.numAmountTo.Size = new System.Drawing.Size(282, 27);
            this.numAmountTo.TabIndex = 7;
            this.numAmountTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numAmountTo.ThousandsSeparator = true;

            this.chkShowAudit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.chkShowAudit.ForeColor = System.Drawing.Color.Black;
            this.chkShowAudit.Location = new System.Drawing.Point(212, 108);
            this.chkShowAudit.Name = "chkShowAudit";
            this.chkShowAudit.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkShowAudit.Size = new System.Drawing.Size(560, 24);
            this.chkShowAudit.TabIndex = 8;
            this.chkShowAudit.Text = "إظهار بيانات الرقابة (المستخدم المنشئ، تاريخ الإنشاء/التعديل، رقم القيد المرجعي)";
            this.chkShowAudit.UseVisualStyleBackColor = true;

            // 5. pnlFooter
            this.pnlFooter.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlFooter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFooter.Controls.Add(this.btnReset);
            this.pnlFooter.Controls.Add(this.btnConfirm);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 576);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(820, 60);
            this.pnlFooter.TabIndex = 4;

            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnReset.Location = new System.Drawing.Point(654, 11);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(150, 38);
            this.btnReset.TabIndex = 2;
            this.btnReset.Text = "استعادة الافتراضي";
            this.btnReset.UseVisualStyleBackColor = true;

            this.btnConfirm.BackColor = System.Drawing.Color.SeaGreen;
            this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnConfirm.ForeColor = System.Drawing.Color.White;
            this.btnConfirm.Location = new System.Drawing.Point(144, 11);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(150, 38);
            this.btnConfirm.TabIndex = 0;
            this.btnConfirm.Text = "عرض التقرير";
            this.btnConfirm.UseVisualStyleBackColor = false;

            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Location = new System.Drawing.Point(16, 11);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(118, 38);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "إغلاق";
            this.btnCancel.UseVisualStyleBackColor = true;

            // Frm_AccountStatementOptionsDialog
            this.AcceptButton = this.btnConfirm;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(820, 636);
            this.Controls.Add(this.grpFiltersAndAudit);
            this.Controls.Add(this.grpDisplayAndPosting);
            this.Controls.Add(this.grpAccounts);
            this.Controls.Add(this.grpPeriodAndCurrency);
            this.Controls.Add(this.pnlFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.Name = "Frm_AccountStatementOptionsDialog";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.ShowInTaskbar = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "كشف الحساب الموسّع - نظام الرواد ERP";

            this.grpPeriodAndCurrency.ResumeLayout(false);
            this.grpAccounts.ResumeLayout(false);
            this.grpAccounts.PerformLayout();
            this.pnlAnalyticRange.ResumeLayout(false);
            this.pnlAnalyticRange.PerformLayout();
            this.grpDisplayAndPosting.ResumeLayout(false);
            this.grpFiltersAndAudit.ResumeLayout(false);
            this.grpFiltersAndAudit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAmountTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAmountFrom)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpPeriodAndCurrency;
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblCurrency;
        private System.Windows.Forms.ComboBox cmbCurrency;
        private System.Windows.Forms.CheckBox chkForeignAsLocal;

        private System.Windows.Forms.GroupBox grpAccounts;
        private System.Windows.Forms.Label lblParentFrom;
        private System.Windows.Forms.TextBox txtParentFrom;
        private System.Windows.Forms.Button btnPickParentFrom;
        private System.Windows.Forms.Label lblParentTo;
        private System.Windows.Forms.TextBox txtParentTo;
        private System.Windows.Forms.Button btnPickParentTo;
        private System.Windows.Forms.Panel pnlAnalyticRange;
        private System.Windows.Forms.Label lblAnalyticFrom;
        private System.Windows.Forms.TextBox txtAnalyticFrom;
        private System.Windows.Forms.Button btnPickAnalyticFrom;
        private System.Windows.Forms.Label lblAnalyticTo;
        private System.Windows.Forms.TextBox txtAnalyticTo;
        private System.Windows.Forms.Button btnPickAnalyticTo;
        private System.Windows.Forms.CheckBox chkIncludeSubAccounts;
        private System.Windows.Forms.CheckBox chkShowOpening;
        private System.Windows.Forms.CheckBox chkHideZeroBalance;

        private System.Windows.Forms.GroupBox grpDisplayAndPosting;
        private System.Windows.Forms.Label lblViewMode;
        private System.Windows.Forms.ComboBox cmbViewMode;
        private System.Windows.Forms.Label lblPostingMode;
        private System.Windows.Forms.ComboBox cmbPostingMode;
        private System.Windows.Forms.CheckBox chkRunningBalance;
        private System.Windows.Forms.CheckBox chkShowDocDetails;

        private System.Windows.Forms.GroupBox grpFiltersAndAudit;
        private System.Windows.Forms.Label lblDocType;
        private System.Windows.Forms.ComboBox cmbDocType;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblAmountFrom;
        private System.Windows.Forms.NumericUpDown numAmountFrom;
        private System.Windows.Forms.Label lblAmountTo;
        private System.Windows.Forms.NumericUpDown numAmountTo;
        private System.Windows.Forms.CheckBox chkShowAudit;

        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnCancel;
    }
}