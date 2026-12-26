using AlRowad_ERP.Controls;
using AlRowad_ERP.UI.Controls;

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
            this.tabOptions = new System.Windows.Forms.TabControl();
            this.tpMain = new System.Windows.Forms.TabPage();
            this.tpAdvanced = new System.Windows.Forms.TabPage();

            this.grpPeriodAndCurrency = new System.Windows.Forms.GroupBox();
            this.lblPeriodPreset = new System.Windows.Forms.Label();
            this.rbPeriodRange = new System.Windows.Forms.RadioButton();
            this.rbMonthly = new System.Windows.Forms.RadioButton();
            this.rbWeekly = new System.Windows.Forms.RadioButton();
            this.chkDaily = new System.Windows.Forms.CheckBox();
            this.btnNextDay = new System.Windows.Forms.Button();
            this.btnPrevDay = new System.Windows.Forms.Button();
            this.btnToday = new System.Windows.Forms.Button();
            this.lblFromDate = new System.Windows.Forms.Label();
            this.dtpFrom = new AlRowadDateTextBox();
            this.lblToDate = new System.Windows.Forms.Label();
            this.dtpTo = new AlRowadDateTextBox();
            this.lblCurrency = new System.Windows.Forms.Label();
            this.cmbCurrency = new System.Windows.Forms.ComboBox();
            this.chkForeignAsLocal = new System.Windows.Forms.CheckBox();

            this.grpAccounts = new System.Windows.Forms.GroupBox();
            this.lblParentFrom = new System.Windows.Forms.Label();
            this.txtParentFrom = new System.Windows.Forms.TextBox();
            this.btnPickParentFrom = new System.Windows.Forms.Button();
            this.lblParentTo = new System.Windows.Forms.Label();
            this.txtParentTo = new System.Windows.Forms.TextBox();
            this.btnPickParentTo = new System.Windows.Forms.Button();
            this.pnlAnalyticRange = new System.Windows.Forms.Panel();
            this.lblAnalyticFrom = new System.Windows.Forms.Label();
            this.txtAnalyticFrom = new System.Windows.Forms.TextBox();
            this.btnPickAnalyticFrom = new System.Windows.Forms.Button();
            this.lblAnalyticTo = new System.Windows.Forms.Label();
            this.txtAnalyticTo = new System.Windows.Forms.TextBox();
            this.btnPickAnalyticTo = new System.Windows.Forms.Button();
            this.chkIncludeSubAccounts = new System.Windows.Forms.CheckBox();
            this.chkShowOpening = new System.Windows.Forms.CheckBox();
            this.chkHideZeroBalance = new System.Windows.Forms.CheckBox();

            this.grpDisplayAndPosting = new System.Windows.Forms.GroupBox();
            this.lblViewMode = new System.Windows.Forms.Label();
            this.cmbViewMode = new System.Windows.Forms.ComboBox();
            this.lblPostingMode = new System.Windows.Forms.Label();
            this.cmbPostingMode = new System.Windows.Forms.ComboBox();
            this.chkRunningBalance = new System.Windows.Forms.CheckBox();
            this.chkShowDocDetails = new System.Windows.Forms.CheckBox();

            this.grpFiltersAndAudit = new System.Windows.Forms.GroupBox();
            this.lblDocType = new System.Windows.Forms.Label();
            this.cmbDocType = new System.Windows.Forms.ComboBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblAmountFrom = new System.Windows.Forms.Label();
            this.numAmountFrom = new System.Windows.Forms.NumericUpDown();
            this.lblAmountTo = new System.Windows.Forms.Label();
            this.numAmountTo = new System.Windows.Forms.NumericUpDown();
            this.btnClearAdvancedFilters = new System.Windows.Forms.Button();

            this.grpAuditOptions = new System.Windows.Forms.GroupBox();
            this.chkShowAudit = new System.Windows.Forms.CheckBox();
            this.lblDecimalPlaces = new System.Windows.Forms.Label();
            this.cmbDecimalPlaces = new System.Windows.Forms.ComboBox();

            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblStatusHint = new System.Windows.Forms.Label();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            this.tabOptions.SuspendLayout();
            this.tpMain.SuspendLayout();
            this.tpAdvanced.SuspendLayout();
            this.grpPeriodAndCurrency.SuspendLayout();
            this.grpAccounts.SuspendLayout();
            this.pnlAnalyticRange.SuspendLayout();
            this.grpDisplayAndPosting.SuspendLayout();
            this.grpFiltersAndAudit.SuspendLayout();
            this.grpAuditOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAmountTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAmountFrom)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();

            //
            // tabOptions
            //
            this.tabOptions.Controls.Add(this.tpMain);
            this.tabOptions.Controls.Add(this.tpAdvanced);
            this.tabOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabOptions.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.tabOptions.Location = new System.Drawing.Point(0, 0);
            this.tabOptions.Name = "tabOptions";
            this.tabOptions.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.tabOptions.RightToLeftLayout = true;
            this.tabOptions.SelectedIndex = 0;
            this.tabOptions.Size = new System.Drawing.Size(850, 502);
            this.tabOptions.TabIndex = 0;

            //
            // tpMain (التبويب الأول: الخيارات الأساسية)
            //
            this.tpMain.BackColor = System.Drawing.Color.White;
            this.tpMain.Controls.Add(this.grpDisplayAndPosting);
            this.tpMain.Controls.Add(this.grpAccounts);
            this.tpMain.Controls.Add(this.grpPeriodAndCurrency);
            this.tpMain.Location = new System.Drawing.Point(4, 30);
            this.tpMain.Name = "tpMain";
            this.tpMain.Padding = new System.Windows.Forms.Padding(3);
            this.tpMain.Size = new System.Drawing.Size(842, 468);
            this.tpMain.TabIndex = 0;
            this.tpMain.Text = "الخيارات الأساسية";

            //
            // tpAdvanced (التبويب الثاني: خيارات أخرى)
            //
            this.tpAdvanced.BackColor = System.Drawing.Color.White;
            this.tpAdvanced.Controls.Add(this.grpAuditOptions);
            this.tpAdvanced.Controls.Add(this.grpFiltersAndAudit);
            this.tpAdvanced.Location = new System.Drawing.Point(4, 30);
            this.tpAdvanced.Name = "tpAdvanced";
            this.tpAdvanced.Padding = new System.Windows.Forms.Padding(3);
            this.tpAdvanced.Size = new System.Drawing.Size(842, 468);
            this.tpAdvanced.TabIndex = 1;
            this.tpAdvanced.Text = "خيارات أخرى";

            // =================================================================
            // 1. grpPeriodAndCurrency
            // =================================================================
            this.grpPeriodAndCurrency.Controls.Add(this.chkForeignAsLocal);
            this.grpPeriodAndCurrency.Controls.Add(this.cmbCurrency);
            this.grpPeriodAndCurrency.Controls.Add(this.lblCurrency);
            this.grpPeriodAndCurrency.Controls.Add(this.dtpTo);
            this.grpPeriodAndCurrency.Controls.Add(this.lblToDate);
            this.grpPeriodAndCurrency.Controls.Add(this.dtpFrom);
            this.grpPeriodAndCurrency.Controls.Add(this.lblFromDate);
            this.grpPeriodAndCurrency.Controls.Add(this.btnToday);
            this.grpPeriodAndCurrency.Controls.Add(this.btnPrevDay);
            this.grpPeriodAndCurrency.Controls.Add(this.btnNextDay);
            this.grpPeriodAndCurrency.Controls.Add(this.chkDaily);
            this.grpPeriodAndCurrency.Controls.Add(this.rbWeekly);
            this.grpPeriodAndCurrency.Controls.Add(this.rbMonthly);
            this.grpPeriodAndCurrency.Controls.Add(this.rbPeriodRange);
            this.grpPeriodAndCurrency.Controls.Add(this.lblPeriodPreset);
            this.grpPeriodAndCurrency.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpPeriodAndCurrency.ForeColor = System.Drawing.Color.DarkBlue;
            this.grpPeriodAndCurrency.Location = new System.Drawing.Point(14, 10);
            this.grpPeriodAndCurrency.Name = "grpPeriodAndCurrency";
            this.grpPeriodAndCurrency.Size = new System.Drawing.Size(814, 146);
            this.grpPeriodAndCurrency.TabIndex = 0;
            this.grpPeriodAndCurrency.TabStop = false;
            this.grpPeriodAndCurrency.Text = "1. الفترة الزمنية والعملة";

            this.lblPeriodPreset.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblPeriodPreset.ForeColor = System.Drawing.Color.Black;
            this.lblPeriodPreset.Location = new System.Drawing.Point(716, 30);
            this.lblPeriodPreset.Name = "lblPeriodPreset";
            this.lblPeriodPreset.Size = new System.Drawing.Size(84, 24);
            this.lblPeriodPreset.TabIndex = 0;
            this.lblPeriodPreset.Text = "نوع الفترة:";
            this.lblPeriodPreset.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.rbPeriodRange.Checked = true;
            this.rbPeriodRange.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.rbPeriodRange.ForeColor = System.Drawing.Color.Black;
            this.rbPeriodRange.Location = new System.Drawing.Point(630, 30);
            this.rbPeriodRange.Name = "rbPeriodRange";
            this.rbPeriodRange.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.rbPeriodRange.Size = new System.Drawing.Size(80, 24);
            this.rbPeriodRange.TabIndex = 1;
            this.rbPeriodRange.TabStop = true;
            this.rbPeriodRange.Text = "فتري";
            this.rbPeriodRange.UseVisualStyleBackColor = true;

            this.rbMonthly.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.rbMonthly.ForeColor = System.Drawing.Color.Black;
            this.rbMonthly.Location = new System.Drawing.Point(542, 30);
            this.rbMonthly.Name = "rbMonthly";
            this.rbMonthly.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.rbMonthly.Size = new System.Drawing.Size(82, 24);
            this.rbMonthly.TabIndex = 2;
            this.rbMonthly.Text = "شهري";
            this.rbMonthly.UseVisualStyleBackColor = true;

            this.rbWeekly.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.rbWeekly.ForeColor = System.Drawing.Color.Black;
            this.rbWeekly.Location = new System.Drawing.Point(448, 30);
            this.rbWeekly.Name = "rbWeekly";
            this.rbWeekly.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.rbWeekly.Size = new System.Drawing.Size(88, 24);
            this.rbWeekly.TabIndex = 3;
            this.rbWeekly.Text = "أسبوعي";
            this.rbWeekly.UseVisualStyleBackColor = true;

            this.chkDaily.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.chkDaily.ForeColor = System.Drawing.Color.DarkRed;
            this.chkDaily.Location = new System.Drawing.Point(298, 30);
            this.chkDaily.Name = "chkDaily";
            this.chkDaily.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkDaily.Size = new System.Drawing.Size(142, 24);
            this.chkDaily.TabIndex = 4;
            this.chkDaily.Text = "يومي (الصندوق)";
            this.chkDaily.UseVisualStyleBackColor = true;

            this.btnNextDay.Enabled = false;
            this.btnNextDay.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnNextDay.ForeColor = System.Drawing.Color.Black;
            this.btnNextDay.Location = new System.Drawing.Point(216, 27);
            this.btnNextDay.Name = "btnNextDay";
            this.btnNextDay.Size = new System.Drawing.Size(74, 28);
            this.btnNextDay.TabIndex = 5;
            this.btnNextDay.Text = "اليوم +";
            this.btnNextDay.UseVisualStyleBackColor = true;

            this.btnPrevDay.Enabled = false;
            this.btnPrevDay.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnPrevDay.ForeColor = System.Drawing.Color.Black;
            this.btnPrevDay.Location = new System.Drawing.Point(136, 27);
            this.btnPrevDay.Name = "btnPrevDay";
            this.btnPrevDay.Size = new System.Drawing.Size(74, 28);
            this.btnPrevDay.TabIndex = 6;
            this.btnPrevDay.Text = "اليوم -";
            this.btnPrevDay.UseVisualStyleBackColor = true;

            this.btnToday.Enabled = false;
            this.btnToday.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnToday.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnToday.Location = new System.Drawing.Point(16, 27);
            this.btnToday.Name = "btnToday";
            this.btnToday.Size = new System.Drawing.Size(114, 28);
            this.btnToday.TabIndex = 7;
            this.btnToday.Text = "تاريخ اليوم";
            this.btnToday.UseVisualStyleBackColor = true;

            this.lblFromDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblFromDate.ForeColor = System.Drawing.Color.Black;
            this.lblFromDate.Location = new System.Drawing.Point(716, 69);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(84, 24);
            this.lblFromDate.TabIndex = 8;
            this.lblFromDate.Text = "من تاريخ:";
            this.lblFromDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dtpFrom.Location = new System.Drawing.Point(574, 67);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(136, 27);
            this.dtpFrom.TabIndex = 9;
            this.dtpFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            this.lblToDate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblToDate.ForeColor = System.Drawing.Color.Black;
            this.lblToDate.Location = new System.Drawing.Point(482, 69);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(86, 24);
            this.lblToDate.TabIndex = 10;
            this.lblToDate.Text = "إلى تاريخ:";
            this.lblToDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dtpTo.Location = new System.Drawing.Point(340, 67);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(136, 27);
            this.dtpTo.TabIndex = 11;
            this.dtpTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            this.lblCurrency.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblCurrency.ForeColor = System.Drawing.Color.Black;
            this.lblCurrency.Location = new System.Drawing.Point(272, 69);
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.Size = new System.Drawing.Size(62, 24);
            this.lblCurrency.TabIndex = 12;
            this.lblCurrency.Text = "العملة:";
            this.lblCurrency.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.cmbCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCurrency.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbCurrency.FormattingEnabled = true;
            this.cmbCurrency.Location = new System.Drawing.Point(16, 66);
            this.cmbCurrency.Name = "cmbCurrency";
            this.cmbCurrency.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbCurrency.Size = new System.Drawing.Size(250, 28);
            this.cmbCurrency.TabIndex = 13;

            this.chkForeignAsLocal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.chkForeignAsLocal.ForeColor = System.Drawing.Color.Black;
            this.chkForeignAsLocal.Location = new System.Drawing.Point(240, 108);
            this.chkForeignAsLocal.Name = "chkForeignAsLocal";
            this.chkForeignAsLocal.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkForeignAsLocal.Size = new System.Drawing.Size(560, 24);
            this.chkForeignAsLocal.TabIndex = 14;
            this.chkForeignAsLocal.Text = "العملات الأجنبية مقابل بالمحلي (الافتراضي: صفحات منفصلة لكل عملة)";
            this.chkForeignAsLocal.UseVisualStyleBackColor = true;

            // =================================================================
            // 2. grpAccounts
            // =================================================================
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
            this.grpAccounts.Location = new System.Drawing.Point(14, 164);
            this.grpAccounts.Name = "grpAccounts";
            this.grpAccounts.Size = new System.Drawing.Size(814, 182);
            this.grpAccounts.TabIndex = 1;
            this.grpAccounts.TabStop = false;
            this.grpAccounts.Text = "2. نطاق الحسابات والتسلسل (F9 للبحث)";

            this.lblParentFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblParentFrom.ForeColor = System.Drawing.Color.Black;
            this.lblParentFrom.Location = new System.Drawing.Point(674, 30);
            this.lblParentFrom.Name = "lblParentFrom";
            this.lblParentFrom.Size = new System.Drawing.Size(126, 24);
            this.lblParentFrom.TabIndex = 0;
            this.lblParentFrom.Text = "من حساب رئيسي:";
            this.lblParentFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtParentFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtParentFrom.Location = new System.Drawing.Point(464, 28);
            this.txtParentFrom.Name = "txtParentFrom";
            this.txtParentFrom.Size = new System.Drawing.Size(204, 27);
            this.txtParentFrom.TabIndex = 1;

            this.btnPickParentFrom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPickParentFrom.ForeColor = System.Drawing.Color.Black;
            this.btnPickParentFrom.Location = new System.Drawing.Point(424, 27);
            this.btnPickParentFrom.Name = "btnPickParentFrom";
            this.btnPickParentFrom.Size = new System.Drawing.Size(36, 29);
            this.btnPickParentFrom.TabIndex = 2;
            this.btnPickParentFrom.Text = "...";
            this.btnPickParentFrom.UseVisualStyleBackColor = true;

            this.lblParentTo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblParentTo.ForeColor = System.Drawing.Color.Black;
            this.lblParentTo.Location = new System.Drawing.Point(282, 30);
            this.lblParentTo.Name = "lblParentTo";
            this.lblParentTo.Size = new System.Drawing.Size(130, 24);
            this.lblParentTo.TabIndex = 3;
            this.lblParentTo.Text = "إلى حساب رئيسي:";
            this.lblParentTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtParentTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtParentTo.Location = new System.Drawing.Point(56, 28);
            this.txtParentTo.Name = "txtParentTo";
            this.txtParentTo.Size = new System.Drawing.Size(220, 27);
            this.txtParentTo.TabIndex = 4;

            this.btnPickParentTo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPickParentTo.ForeColor = System.Drawing.Color.Black;
            this.btnPickParentTo.Location = new System.Drawing.Point(16, 27);
            this.btnPickParentTo.Name = "btnPickParentTo";
            this.btnPickParentTo.Size = new System.Drawing.Size(36, 29);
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
            this.pnlAnalyticRange.Size = new System.Drawing.Size(794, 38);
            this.pnlAnalyticRange.TabIndex = 6;

            this.lblAnalyticFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblAnalyticFrom.ForeColor = System.Drawing.Color.Black;
            this.lblAnalyticFrom.Location = new System.Drawing.Point(664, 7);
            this.lblAnalyticFrom.Name = "lblAnalyticFrom";
            this.lblAnalyticFrom.Size = new System.Drawing.Size(126, 24);
            this.lblAnalyticFrom.TabIndex = 0;
            this.lblAnalyticFrom.Text = "من حساب تحليلي:";
            this.lblAnalyticFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtAnalyticFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtAnalyticFrom.Location = new System.Drawing.Point(454, 5);
            this.txtAnalyticFrom.Name = "txtAnalyticFrom";
            this.txtAnalyticFrom.Size = new System.Drawing.Size(204, 27);
            this.txtAnalyticFrom.TabIndex = 1;

            this.btnPickAnalyticFrom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPickAnalyticFrom.ForeColor = System.Drawing.Color.Black;
            this.btnPickAnalyticFrom.Location = new System.Drawing.Point(414, 4);
            this.btnPickAnalyticFrom.Name = "btnPickAnalyticFrom";
            this.btnPickAnalyticFrom.Size = new System.Drawing.Size(36, 29);
            this.btnPickAnalyticFrom.TabIndex = 2;
            this.btnPickAnalyticFrom.Text = "...";
            this.btnPickAnalyticFrom.UseVisualStyleBackColor = true;

            this.lblAnalyticTo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblAnalyticTo.ForeColor = System.Drawing.Color.Black;
            this.lblAnalyticTo.Location = new System.Drawing.Point(272, 7);
            this.lblAnalyticTo.Name = "lblAnalyticTo";
            this.lblAnalyticTo.Size = new System.Drawing.Size(130, 24);
            this.lblAnalyticTo.TabIndex = 3;
            this.lblAnalyticTo.Text = "إلى حساب تحليلي:";
            this.lblAnalyticTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtAnalyticTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtAnalyticTo.Location = new System.Drawing.Point(46, 5);
            this.txtAnalyticTo.Name = "txtAnalyticTo";
            this.txtAnalyticTo.Size = new System.Drawing.Size(220, 27);
            this.txtAnalyticTo.TabIndex = 4;

            this.btnPickAnalyticTo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPickAnalyticTo.ForeColor = System.Drawing.Color.Black;
            this.btnPickAnalyticTo.Location = new System.Drawing.Point(6, 4);
            this.btnPickAnalyticTo.Name = "btnPickAnalyticTo";
            this.btnPickAnalyticTo.Size = new System.Drawing.Size(36, 29);
            this.btnPickAnalyticTo.TabIndex = 5;
            this.btnPickAnalyticTo.Text = "...";
            this.btnPickAnalyticTo.UseVisualStyleBackColor = true;

            this.chkIncludeSubAccounts.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.chkIncludeSubAccounts.ForeColor = System.Drawing.Color.Black;
            this.chkIncludeSubAccounts.Location = new System.Drawing.Point(424, 110);
            this.chkIncludeSubAccounts.Name = "chkIncludeSubAccounts";
            this.chkIncludeSubAccounts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkIncludeSubAccounts.Size = new System.Drawing.Size(376, 24);
            this.chkIncludeSubAccounts.TabIndex = 7;
            this.chkIncludeSubAccounts.Text = "تضمين الحسابات الفرعية تلقائياً (عند اختيار حساب أب)";
            this.chkIncludeSubAccounts.UseVisualStyleBackColor = true;

            this.chkShowOpening.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.chkShowOpening.ForeColor = System.Drawing.Color.Black;
            this.chkShowOpening.Location = new System.Drawing.Point(16, 110);
            this.chkShowOpening.Name = "chkShowOpening";
            this.chkShowOpening.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkShowOpening.Size = new System.Drawing.Size(396, 24);
            this.chkShowOpening.TabIndex = 8;
            this.chkShowOpening.Text = "إظهار الرصيد الافتتاحي";
            this.chkShowOpening.UseVisualStyleBackColor = true;

            this.chkHideZeroBalance.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.chkHideZeroBalance.ForeColor = System.Drawing.Color.Black;
            this.chkHideZeroBalance.Location = new System.Drawing.Point(240, 144);
            this.chkHideZeroBalance.Name = "chkHideZeroBalance";
            this.chkHideZeroBalance.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkHideZeroBalance.Size = new System.Drawing.Size(560, 24);
            this.chkHideZeroBalance.TabIndex = 9;
            this.chkHideZeroBalance.Text = "إخفاء الحسابات التي لا تحتوي على حركات ضمن الفترة (أو ذات الرصيد الصفري)";
            this.chkHideZeroBalance.UseVisualStyleBackColor = true;

            // =================================================================
            // 3. grpDisplayAndPosting
            // =================================================================
            this.grpDisplayAndPosting.Controls.Add(this.chkShowDocDetails);
            this.grpDisplayAndPosting.Controls.Add(this.chkRunningBalance);
            this.grpDisplayAndPosting.Controls.Add(this.cmbPostingMode);
            this.grpDisplayAndPosting.Controls.Add(this.lblPostingMode);
            this.grpDisplayAndPosting.Controls.Add(this.cmbViewMode);
            this.grpDisplayAndPosting.Controls.Add(this.lblViewMode);
            this.grpDisplayAndPosting.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpDisplayAndPosting.ForeColor = System.Drawing.Color.DarkBlue;
            this.grpDisplayAndPosting.Location = new System.Drawing.Point(14, 354);
            this.grpDisplayAndPosting.Name = "grpDisplayAndPosting";
            this.grpDisplayAndPosting.Size = new System.Drawing.Size(814, 104);
            this.grpDisplayAndPosting.TabIndex = 2;
            this.grpDisplayAndPosting.TabStop = false;
            this.grpDisplayAndPosting.Text = "3. نمط العرض والترحيل والحمولات";

            this.lblViewMode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblViewMode.ForeColor = System.Drawing.Color.Black;
            this.lblViewMode.Location = new System.Drawing.Point(702, 30);
            this.lblViewMode.Name = "lblViewMode";
            this.lblViewMode.Size = new System.Drawing.Size(98, 24);
            this.lblViewMode.TabIndex = 0;
            this.lblViewMode.Text = "نمط العرض:";
            this.lblViewMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.cmbViewMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbViewMode.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbViewMode.FormattingEnabled = true;
            this.cmbViewMode.Location = new System.Drawing.Point(464, 28);
            this.cmbViewMode.Name = "cmbViewMode";
            this.cmbViewMode.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbViewMode.Size = new System.Drawing.Size(232, 28);
            this.cmbViewMode.TabIndex = 1;

            this.lblPostingMode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblPostingMode.ForeColor = System.Drawing.Color.Black;
            this.lblPostingMode.Location = new System.Drawing.Point(354, 30);
            this.lblPostingMode.Name = "lblPostingMode";
            this.lblPostingMode.Size = new System.Drawing.Size(102, 24);
            this.lblPostingMode.TabIndex = 2;
            this.lblPostingMode.Text = "حالة الترحيل:";
            this.lblPostingMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.cmbPostingMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPostingMode.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbPostingMode.FormattingEnabled = true;
            this.cmbPostingMode.Location = new System.Drawing.Point(16, 28);
            this.cmbPostingMode.Name = "cmbPostingMode";
            this.cmbPostingMode.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbPostingMode.Size = new System.Drawing.Size(332, 28);
            this.cmbPostingMode.TabIndex = 3;

            this.chkRunningBalance.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.chkRunningBalance.ForeColor = System.Drawing.Color.Black;
            this.chkRunningBalance.Location = new System.Drawing.Point(464, 68);
            this.chkRunningBalance.Name = "chkRunningBalance";
            this.chkRunningBalance.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkRunningBalance.Size = new System.Drawing.Size(336, 24);
            this.chkRunningBalance.TabIndex = 4;
            this.chkRunningBalance.Text = "إظهار عمود الرصيد التراكمي";
            this.chkRunningBalance.UseVisualStyleBackColor = true;

            this.chkShowDocDetails.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.chkShowDocDetails.ForeColor = System.Drawing.Color.Black;
            this.chkShowDocDetails.Location = new System.Drawing.Point(16, 68);
            this.chkShowDocDetails.Name = "chkShowDocDetails";
            this.chkShowDocDetails.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkShowDocDetails.Size = new System.Drawing.Size(432, 24);
            this.chkShowDocDetails.TabIndex = 5;
            this.chkShowDocDetails.Text = "إظهار بيانات المستند أسفل حركته";
            this.chkShowDocDetails.UseVisualStyleBackColor = true;

            // =================================================================
            // 4. تبويب «خيارات أخرى»: فلاتر المستندات والمبالغ
            // =================================================================
            this.grpFiltersAndAudit.Controls.Add(this.btnClearAdvancedFilters);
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
            this.grpFiltersAndAudit.Location = new System.Drawing.Point(14, 16);
            this.grpFiltersAndAudit.Name = "grpFiltersAndAudit";
            this.grpFiltersAndAudit.Size = new System.Drawing.Size(814, 174);
            this.grpFiltersAndAudit.TabIndex = 0;
            this.grpFiltersAndAudit.TabStop = false;
            this.grpFiltersAndAudit.Text = "فلاتر المستندات والبحث والمبالغ";

            this.lblDocType.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblDocType.ForeColor = System.Drawing.Color.Black;
            this.lblDocType.Location = new System.Drawing.Point(694, 34);
            this.lblDocType.Name = "lblDocType";
            this.lblDocType.Size = new System.Drawing.Size(106, 24);
            this.lblDocType.TabIndex = 0;
            this.lblDocType.Text = "نوع المستند:";
            this.lblDocType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.cmbDocType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDocType.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbDocType.FormattingEnabled = true;
            this.cmbDocType.Location = new System.Drawing.Point(454, 32);
            this.cmbDocType.Name = "cmbDocType";
            this.cmbDocType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbDocType.Size = new System.Drawing.Size(234, 28);
            this.cmbDocType.TabIndex = 1;

            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblSearch.ForeColor = System.Drawing.Color.Black;
            this.lblSearch.Location = new System.Drawing.Point(288, 34);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(156, 24);
            this.lblSearch.TabIndex = 2;
            this.lblSearch.Text = "بحث بالبيان / المرجع:";
            this.lblSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSearch.Location = new System.Drawing.Point(16, 32);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(266, 27);
            this.txtSearch.TabIndex = 3;

            this.lblAmountFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblAmountFrom.ForeColor = System.Drawing.Color.Black;
            this.lblAmountFrom.Location = new System.Drawing.Point(694, 78);
            this.lblAmountFrom.Name = "lblAmountFrom";
            this.lblAmountFrom.Size = new System.Drawing.Size(106, 24);
            this.lblAmountFrom.TabIndex = 4;
            this.lblAmountFrom.Text = "المبلغ من:";
            this.lblAmountFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.numAmountFrom.DecimalPlaces = 2;
            this.numAmountFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numAmountFrom.Location = new System.Drawing.Point(454, 76);
            this.numAmountFrom.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            this.numAmountFrom.Name = "numAmountFrom";
            this.numAmountFrom.Size = new System.Drawing.Size(234, 27);
            this.numAmountFrom.TabIndex = 5;
            this.numAmountFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numAmountFrom.ThousandsSeparator = true;

            this.lblAmountTo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblAmountTo.ForeColor = System.Drawing.Color.Black;
            this.lblAmountTo.Location = new System.Drawing.Point(288, 78);
            this.lblAmountTo.Name = "lblAmountTo";
            this.lblAmountTo.Size = new System.Drawing.Size(156, 24);
            this.lblAmountTo.TabIndex = 6;
            this.lblAmountTo.Text = "إلى مبلغ:";
            this.lblAmountTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.numAmountTo.DecimalPlaces = 2;
            this.numAmountTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numAmountTo.Location = new System.Drawing.Point(16, 76);
            this.numAmountTo.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            this.numAmountTo.Name = "numAmountTo";
            this.numAmountTo.Size = new System.Drawing.Size(266, 27);
            this.numAmountTo.TabIndex = 7;
            this.numAmountTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numAmountTo.ThousandsSeparator = true;

            this.btnClearAdvancedFilters.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClearAdvancedFilters.ForeColor = System.Drawing.Color.DarkRed;
            this.btnClearAdvancedFilters.Location = new System.Drawing.Point(16, 122);
            this.btnClearAdvancedFilters.Name = "btnClearAdvancedFilters";
            this.btnClearAdvancedFilters.Size = new System.Drawing.Size(180, 34);
            this.btnClearAdvancedFilters.TabIndex = 8;
            this.btnClearAdvancedFilters.Text = "مسح الفلاتر الإضافية";
            this.btnClearAdvancedFilters.UseVisualStyleBackColor = true;

            // =================================================================
            // 5. تبويب «خيارات أخرى»: الرقابة والتدقيق والخانات العشرية
            // =================================================================
            this.grpAuditOptions.Controls.Add(this.cmbDecimalPlaces);
            this.grpAuditOptions.Controls.Add(this.lblDecimalPlaces);
            this.grpAuditOptions.Controls.Add(this.chkShowAudit);
            this.grpAuditOptions.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpAuditOptions.ForeColor = System.Drawing.Color.DarkBlue;
            this.grpAuditOptions.Location = new System.Drawing.Point(14, 202);
            this.grpAuditOptions.Name = "grpAuditOptions";
            this.grpAuditOptions.Size = new System.Drawing.Size(814, 120);
            this.grpAuditOptions.TabIndex = 1;
            this.grpAuditOptions.TabStop = false;
            this.grpAuditOptions.Text = "خيارات الرقابة والتدقيق والخانات العشرية";

            this.chkShowAudit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.chkShowAudit.ForeColor = System.Drawing.Color.Black;
            this.chkShowAudit.Location = new System.Drawing.Point(198, 32);
            this.chkShowAudit.Name = "chkShowAudit";
            this.chkShowAudit.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkShowAudit.Size = new System.Drawing.Size(602, 26);
            this.chkShowAudit.TabIndex = 0;
            this.chkShowAudit.Text = "إظهار بيانات الرقابة (المستخدم المنشئ، تاريخ الإنشاء/التعديل، رقم القيد المرجعي)";
            this.chkShowAudit.UseVisualStyleBackColor = true;

            this.lblDecimalPlaces.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblDecimalPlaces.ForeColor = System.Drawing.Color.Black;
            this.lblDecimalPlaces.Location = new System.Drawing.Point(568, 72);
            this.lblDecimalPlaces.Name = "lblDecimalPlaces";
            this.lblDecimalPlaces.Size = new System.Drawing.Size(230, 26);
            this.lblDecimalPlaces.TabIndex = 1;
            this.lblDecimalPlaces.Text = "عدد الخانات بعد الفاصلة العشرية:";
            this.lblDecimalPlaces.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.cmbDecimalPlaces.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDecimalPlaces.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.cmbDecimalPlaces.FormattingEnabled = true;
            this.cmbDecimalPlaces.Location = new System.Drawing.Point(290, 70);
            this.cmbDecimalPlaces.Name = "cmbDecimalPlaces";
            this.cmbDecimalPlaces.Size = new System.Drawing.Size(270, 29);
            this.cmbDecimalPlaces.TabIndex = 2;

            // =================================================================
            // 6. pnlFooter
            // =================================================================
            this.pnlFooter.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlFooter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFooter.Controls.Add(this.lblStatusHint);
            this.pnlFooter.Controls.Add(this.btnReset);
            this.pnlFooter.Controls.Add(this.btnConfirm);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 502);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(850, 60);
            this.pnlFooter.TabIndex = 1;

            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnReset.Location = new System.Drawing.Point(682, 11);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(152, 38);
            this.btnReset.TabIndex = 2;
            this.btnReset.Text = "استعادة الافتراضي";
            this.btnReset.UseVisualStyleBackColor = true;

            this.lblStatusHint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatusHint.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblStatusHint.Location = new System.Drawing.Point(312, 12);
            this.lblStatusHint.Name = "lblStatusHint";
            this.lblStatusHint.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblStatusHint.Size = new System.Drawing.Size(362, 36);
            this.lblStatusHint.TabIndex = 3;
            this.lblStatusHint.Text = "جاهز — اضغط F9 داخل حقول الحسابات للبحث السريع";
            this.lblStatusHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.btnConfirm.BackColor = System.Drawing.Color.SeaGreen;
            this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnConfirm.ForeColor = System.Drawing.Color.White;
            this.btnConfirm.Location = new System.Drawing.Point(144, 11);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(158, 38);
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

            //
            // Frm_AccountStatementOptionsDialog
            //
            this.AcceptButton = this.btnConfirm;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(850, 562);
            this.Controls.Add(this.tabOptions);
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

            this.tabOptions.ResumeLayout(false);
            this.tpMain.ResumeLayout(false);
            this.tpAdvanced.ResumeLayout(false);
            this.grpPeriodAndCurrency.ResumeLayout(false);
            this.grpPeriodAndCurrency.PerformLayout();
            this.grpAccounts.ResumeLayout(false);
            this.grpAccounts.PerformLayout();
            this.pnlAnalyticRange.ResumeLayout(false);
            this.pnlAnalyticRange.PerformLayout();
            this.grpDisplayAndPosting.ResumeLayout(false);
            this.grpFiltersAndAudit.ResumeLayout(false);
            this.grpFiltersAndAudit.PerformLayout();
            this.grpAuditOptions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numAmountTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAmountFrom)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabOptions;
        private System.Windows.Forms.TabPage tpMain;
        private System.Windows.Forms.TabPage tpAdvanced;

        private System.Windows.Forms.GroupBox grpPeriodAndCurrency;
        private System.Windows.Forms.Label lblPeriodPreset;
        private System.Windows.Forms.RadioButton rbPeriodRange;
        private System.Windows.Forms.RadioButton rbMonthly;
        private System.Windows.Forms.RadioButton rbWeekly;
        private System.Windows.Forms.CheckBox chkDaily;
        private System.Windows.Forms.Button btnNextDay;
        private System.Windows.Forms.Button btnPrevDay;
        private System.Windows.Forms.Button btnToday;
        private System.Windows.Forms.Label lblFromDate;
        private AlRowadDateTextBox dtpFrom;
        private System.Windows.Forms.Label lblToDate;
        private AlRowadDateTextBox dtpTo;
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
        private System.Windows.Forms.Button btnClearAdvancedFilters;

        private System.Windows.Forms.GroupBox grpAuditOptions;
        private System.Windows.Forms.CheckBox chkShowAudit;
        private System.Windows.Forms.Label lblDecimalPlaces;
        private System.Windows.Forms.ComboBox cmbDecimalPlaces;

        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblStatusHint;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnCancel;
    }
}