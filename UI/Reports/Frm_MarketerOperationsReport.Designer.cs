using AlRowad_ERP.Controls;
using AlRowad_ERP.UI.Controls;

namespace AlRowad_ERP.UI.Reports
{
    partial class Frm_MarketerOperationsReport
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
            this.grpModes = new System.Windows.Forms.GroupBox();
            this.cmbSourceType = new System.Windows.Forms.ComboBox();
            this.lblSourceType = new System.Windows.Forms.Label();
            this.cmbInvoiceStatus = new System.Windows.Forms.ComboBox();
            this.lblInvoiceStatus = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbSortBy = new System.Windows.Forms.ComboBox();
            this.lblSortBy = new System.Windows.Forms.Label();
            this.cmbGroupBy = new System.Windows.Forms.ComboBox();
            this.lblGroupBy = new System.Windows.Forms.Label();
            this.cmbReportMode = new System.Windows.Forms.ComboBox();
            this.lblReportMode = new System.Windows.Forms.Label();
            this.grpParties = new System.Windows.Forms.GroupBox();
            this.btnPickDriver = new System.Windows.Forms.Button();
            this.txtDriverFilter = new System.Windows.Forms.TextBox();
            this.lblDriver = new System.Windows.Forms.Label();
            this.cmbUnit = new System.Windows.Forms.ComboBox();
            this.lblUnit = new System.Windows.Forms.Label();
            this.btnPickItem = new System.Windows.Forms.Button();
            this.txtItemId = new System.Windows.Forms.TextBox();
            this.lblItem = new System.Windows.Forms.Label();
            this.btnPickFarmerTo = new System.Windows.Forms.Button();
            this.txtFarmerTo = new System.Windows.Forms.TextBox();
            this.lblFarmerTo = new System.Windows.Forms.Label();
            this.btnPickFarmerFrom = new System.Windows.Forms.Button();
            this.txtFarmerFrom = new System.Windows.Forms.TextBox();
            this.lblFarmerFrom = new System.Windows.Forms.Label();
            this.grpPeriod = new System.Windows.Forms.GroupBox();
            this.cmbDateReference = new System.Windows.Forms.ComboBox();
            this.lblDateRef = new System.Windows.Forms.Label();
            this.dtpTo = new AlRowad_ERP.UI.Controls.AlRowadDateTextBox();
            this.lblToDate = new System.Windows.Forms.Label();
            this.dtpFrom = new AlRowad_ERP.UI.Controls.AlRowadDateTextBox();
            this.lblFromDate = new System.Windows.Forms.Label();
            this.btnToday = new System.Windows.Forms.Button();
            this.btnPrevDay = new System.Windows.Forms.Button();
            this.btnNextDay = new System.Windows.Forms.Button();
            this.chkDaily = new System.Windows.Forms.CheckBox();
            this.rbWeekly = new System.Windows.Forms.RadioButton();
            this.rbMonthly = new System.Windows.Forms.RadioButton();
            this.rbPeriodRange = new System.Windows.Forms.RadioButton();
            this.lblPeriodPreset = new System.Windows.Forms.Label();
            this.tpAdvanced = new System.Windows.Forms.TabPage();
            this.grpDisplayAudit = new System.Windows.Forms.GroupBox();
            this.chkShowLaffaLabel = new System.Windows.Forms.CheckBox();
            this.cmbPriceBasis = new System.Windows.Forms.ComboBox();
            this.lblPriceBasis = new System.Windows.Forms.Label();
            this.chkPageBreakPerGroup = new System.Windows.Forms.CheckBox();
            this.chkShowAudit = new System.Windows.Forms.CheckBox();
            this.chkShowNotesRow = new System.Windows.Forms.CheckBox();
            this.grpAdvancedFilters = new System.Windows.Forms.GroupBox();
            this.btnClearAdvanced = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.cmbVarianceFilter = new System.Windows.Forms.ComboBox();
            this.lblVariance = new System.Windows.Forms.Label();
            this.numPriceTo = new System.Windows.Forms.NumericUpDown();
            this.lblPriceTo = new System.Windows.Forms.Label();
            this.numPriceFrom = new System.Windows.Forms.NumericUpDown();
            this.lblPriceFrom = new System.Windows.Forms.Label();
            this.numQtyTo = new System.Windows.Forms.NumericUpDown();
            this.lblQtyTo = new System.Windows.Forms.Label();
            this.numQtyFrom = new System.Windows.Forms.NumericUpDown();
            this.lblQtyFrom = new System.Windows.Forms.Label();
            this.txtInvoiceTo = new System.Windows.Forms.TextBox();
            this.lblInvTo = new System.Windows.Forms.Label();
            this.txtInvoiceFrom = new System.Windows.Forms.TextBox();
            this.lblInvFrom = new System.Windows.Forms.Label();
            this.txtShipmentTo = new System.Windows.Forms.TextBox();
            this.lblShipTo = new System.Windows.Forms.Label();
            this.txtShipmentFrom = new System.Windows.Forms.TextBox();
            this.lblShipFrom = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblStatusHint = new System.Windows.Forms.Label();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.chkShowGrandTotal = new System.Windows.Forms.CheckBox();
            this.tabOptions.SuspendLayout();
            this.tpMain.SuspendLayout();
            this.grpModes.SuspendLayout();
            this.grpParties.SuspendLayout();
            this.grpPeriod.SuspendLayout();
            this.tpAdvanced.SuspendLayout();
            this.grpDisplayAudit.SuspendLayout();
            this.grpAdvancedFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPriceTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPriceFrom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQtyTo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQtyFrom)).BeginInit();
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
            this.tabOptions.Margin = new System.Windows.Forms.Padding(4);
            this.tabOptions.Name = "tabOptions";
            this.tabOptions.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.tabOptions.RightToLeftLayout = true;
            this.tabOptions.SelectedIndex = 0;
            this.tabOptions.Size = new System.Drawing.Size(1314, 680);
            this.tabOptions.TabIndex = 0;
            // 
            // tpMain
            // 
            this.tpMain.BackColor = System.Drawing.Color.White;
            this.tpMain.Controls.Add(this.grpModes);
            this.tpMain.Controls.Add(this.grpParties);
            this.tpMain.Controls.Add(this.grpPeriod);
            this.tpMain.Location = new System.Drawing.Point(4, 34);
            this.tpMain.Margin = new System.Windows.Forms.Padding(4);
            this.tpMain.Name = "tpMain";
            this.tpMain.Size = new System.Drawing.Size(1306, 642);
            this.tpMain.TabIndex = 0;
            this.tpMain.Text = "النطاق والمقارنة";
            // 
            // grpModes
            // 
            this.grpModes.Controls.Add(this.cmbSourceType);
            this.grpModes.Controls.Add(this.lblSourceType);
            this.grpModes.Controls.Add(this.cmbInvoiceStatus);
            this.grpModes.Controls.Add(this.lblInvoiceStatus);
            this.grpModes.Controls.Add(this.cmbStatus);
            this.grpModes.Controls.Add(this.lblStatus);
            this.grpModes.Controls.Add(this.cmbSortBy);
            this.grpModes.Controls.Add(this.lblSortBy);
            this.grpModes.Controls.Add(this.cmbGroupBy);
            this.grpModes.Controls.Add(this.lblGroupBy);
            this.grpModes.Controls.Add(this.cmbReportMode);
            this.grpModes.Controls.Add(this.lblReportMode);
            this.grpModes.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpModes.ForeColor = System.Drawing.Color.DarkBlue;
            this.grpModes.Location = new System.Drawing.Point(21, 384);
            this.grpModes.Margin = new System.Windows.Forms.Padding(4);
            this.grpModes.Name = "grpModes";
            this.grpModes.Padding = new System.Windows.Forms.Padding(4);
            this.grpModes.Size = new System.Drawing.Size(1260, 234);
            this.grpModes.TabIndex = 2;
            this.grpModes.TabStop = false;
            this.grpModes.Text = "3. نمط التحليل والمقارنة وحالة العمليات";
            // 
            // cmbSourceType
            // 
            this.cmbSourceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSourceType.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbSourceType.Location = new System.Drawing.Point(24, 158);
            this.cmbSourceType.Margin = new System.Windows.Forms.Padding(4);
            this.cmbSourceType.Name = "cmbSourceType";
            this.cmbSourceType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbSourceType.Size = new System.Drawing.Size(256, 33);
            this.cmbSourceType.TabIndex = 5;
            // 
            // lblSourceType
            // 
            this.lblSourceType.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSourceType.ForeColor = System.Drawing.Color.Black;
            this.lblSourceType.Location = new System.Drawing.Point(291, 161);
            this.lblSourceType.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSourceType.Name = "lblSourceType";
            this.lblSourceType.Size = new System.Drawing.Size(114, 32);
            this.lblSourceType.TabIndex = 6;
            this.lblSourceType.Text = "المصدر:";
            this.lblSourceType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbInvoiceStatus
            // 
            this.cmbInvoiceStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInvoiceStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbInvoiceStatus.Location = new System.Drawing.Point(417, 158);
            this.cmbInvoiceStatus.Margin = new System.Windows.Forms.Padding(4);
            this.cmbInvoiceStatus.Name = "cmbInvoiceStatus";
            this.cmbInvoiceStatus.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbInvoiceStatus.Size = new System.Drawing.Size(235, 33);
            this.cmbInvoiceStatus.TabIndex = 4;
            // 
            // lblInvoiceStatus
            // 
            this.lblInvoiceStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInvoiceStatus.ForeColor = System.Drawing.Color.Black;
            this.lblInvoiceStatus.Location = new System.Drawing.Point(663, 161);
            this.lblInvoiceStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInvoiceStatus.Name = "lblInvoiceStatus";
            this.lblInvoiceStatus.Size = new System.Drawing.Size(138, 32);
            this.lblInvoiceStatus.TabIndex = 7;
            this.lblInvoiceStatus.Text = "الفوترة:";
            this.lblInvoiceStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbStatus
            // 
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbStatus.Location = new System.Drawing.Point(813, 158);
            this.cmbStatus.Margin = new System.Windows.Forms.Padding(4);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbStatus.Size = new System.Drawing.Size(253, 33);
            this.cmbStatus.TabIndex = 3;
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStatus.ForeColor = System.Drawing.Color.Black;
            this.lblStatus.Location = new System.Drawing.Point(1077, 161);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(159, 32);
            this.lblStatus.TabIndex = 8;
            this.lblStatus.Text = "حالة الحمولة:";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbSortBy
            // 
            this.cmbSortBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSortBy.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbSortBy.Location = new System.Drawing.Point(24, 97);
            this.cmbSortBy.Margin = new System.Windows.Forms.Padding(4);
            this.cmbSortBy.Name = "cmbSortBy";
            this.cmbSortBy.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbSortBy.Size = new System.Drawing.Size(448, 33);
            this.cmbSortBy.TabIndex = 2;
            // 
            // lblSortBy
            // 
            this.lblSortBy.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSortBy.ForeColor = System.Drawing.Color.Black;
            this.lblSortBy.Location = new System.Drawing.Point(483, 100);
            this.lblSortBy.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSortBy.Name = "lblSortBy";
            this.lblSortBy.Size = new System.Drawing.Size(165, 32);
            this.lblSortBy.TabIndex = 9;
            this.lblSortBy.Text = "ترتيب النتائج:";
            this.lblSortBy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbGroupBy
            // 
            this.cmbGroupBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGroupBy.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbGroupBy.Location = new System.Drawing.Point(672, 97);
            this.cmbGroupBy.Margin = new System.Windows.Forms.Padding(4);
            this.cmbGroupBy.Name = "cmbGroupBy";
            this.cmbGroupBy.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbGroupBy.Size = new System.Drawing.Size(373, 33);
            this.cmbGroupBy.TabIndex = 1;
            // 
            // lblGroupBy
            // 
            this.lblGroupBy.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblGroupBy.ForeColor = System.Drawing.Color.Black;
            this.lblGroupBy.Location = new System.Drawing.Point(1056, 100);
            this.lblGroupBy.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblGroupBy.Name = "lblGroupBy";
            this.lblGroupBy.Size = new System.Drawing.Size(180, 32);
            this.lblGroupBy.TabIndex = 10;
            this.lblGroupBy.Text = "التجميع حسب:";
            this.lblGroupBy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbReportMode
            // 
            this.cmbReportMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReportMode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.cmbReportMode.Location = new System.Drawing.Point(24, 37);
            this.cmbReportMode.Margin = new System.Windows.Forms.Padding(4);
            this.cmbReportMode.Name = "cmbReportMode";
            this.cmbReportMode.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbReportMode.Size = new System.Drawing.Size(1042, 33);
            this.cmbReportMode.TabIndex = 0;
            // 
            // lblReportMode
            // 
            this.lblReportMode.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblReportMode.ForeColor = System.Drawing.Color.Black;
            this.lblReportMode.Location = new System.Drawing.Point(1077, 39);
            this.lblReportMode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblReportMode.Name = "lblReportMode";
            this.lblReportMode.Size = new System.Drawing.Size(159, 32);
            this.lblReportMode.TabIndex = 11;
            this.lblReportMode.Text = "نمط التقرير:";
            this.lblReportMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpParties
            // 
            this.grpParties.Controls.Add(this.btnPickDriver);
            this.grpParties.Controls.Add(this.txtDriverFilter);
            this.grpParties.Controls.Add(this.lblDriver);
            this.grpParties.Controls.Add(this.cmbUnit);
            this.grpParties.Controls.Add(this.lblUnit);
            this.grpParties.Controls.Add(this.btnPickItem);
            this.grpParties.Controls.Add(this.txtItemId);
            this.grpParties.Controls.Add(this.lblItem);
            this.grpParties.Controls.Add(this.btnPickFarmerTo);
            this.grpParties.Controls.Add(this.txtFarmerTo);
            this.grpParties.Controls.Add(this.lblFarmerTo);
            this.grpParties.Controls.Add(this.btnPickFarmerFrom);
            this.grpParties.Controls.Add(this.txtFarmerFrom);
            this.grpParties.Controls.Add(this.lblFarmerFrom);
            this.grpParties.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpParties.ForeColor = System.Drawing.Color.DarkBlue;
            this.grpParties.Location = new System.Drawing.Point(21, 174);
            this.grpParties.Margin = new System.Windows.Forms.Padding(4);
            this.grpParties.Name = "grpParties";
            this.grpParties.Padding = new System.Windows.Forms.Padding(4);
            this.grpParties.Size = new System.Drawing.Size(1260, 200);
            this.grpParties.TabIndex = 1;
            this.grpParties.TabStop = false;
            this.grpParties.Text = "2. نطاق الأطراف والأصناف والسائقين (F9 للبحث السريع)";
            // 
            // btnPickDriver
            // 
            this.btnPickDriver.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPickDriver.ForeColor = System.Drawing.Color.Black;
            this.btnPickDriver.Location = new System.Drawing.Point(24, 141);
            this.btnPickDriver.Margin = new System.Windows.Forms.Padding(4);
            this.btnPickDriver.Name = "btnPickDriver";
            this.btnPickDriver.Size = new System.Drawing.Size(54, 38);
            this.btnPickDriver.TabIndex = 8;
            this.btnPickDriver.Text = "...";
            // 
            // txtDriverFilter
            // 
            this.txtDriverFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDriverFilter.Location = new System.Drawing.Point(84, 142);
            this.txtDriverFilter.Margin = new System.Windows.Forms.Padding(4);
            this.txtDriverFilter.Name = "txtDriverFilter";
            this.txtDriverFilter.Size = new System.Drawing.Size(961, 33);
            this.txtDriverFilter.TabIndex = 7;
            // 
            // lblDriver
            // 
            this.lblDriver.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDriver.ForeColor = System.Drawing.Color.Black;
            this.lblDriver.Location = new System.Drawing.Point(1056, 145);
            this.lblDriver.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDriver.Name = "lblDriver";
            this.lblDriver.Size = new System.Drawing.Size(180, 32);
            this.lblDriver.TabIndex = 9;
            this.lblDriver.Text = "السائق / المركبة:";
            this.lblDriver.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbUnit
            // 
            this.cmbUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnit.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbUnit.Location = new System.Drawing.Point(24, 89);
            this.cmbUnit.Margin = new System.Windows.Forms.Padding(4);
            this.cmbUnit.Name = "cmbUnit";
            this.cmbUnit.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbUnit.Size = new System.Drawing.Size(448, 33);
            this.cmbUnit.TabIndex = 6;
            // 
            // lblUnit
            // 
            this.lblUnit.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblUnit.ForeColor = System.Drawing.Color.Black;
            this.lblUnit.Location = new System.Drawing.Point(483, 92);
            this.lblUnit.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(165, 32);
            this.lblUnit.TabIndex = 10;
            this.lblUnit.Text = "الوحدة:";
            this.lblUnit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnPickItem
            // 
            this.btnPickItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPickItem.ForeColor = System.Drawing.Color.Black;
            this.btnPickItem.Location = new System.Drawing.Point(672, 88);
            this.btnPickItem.Margin = new System.Windows.Forms.Padding(4);
            this.btnPickItem.Name = "btnPickItem";
            this.btnPickItem.Size = new System.Drawing.Size(54, 38);
            this.btnPickItem.TabIndex = 5;
            this.btnPickItem.Text = "...";
            // 
            // txtItemId
            // 
            this.txtItemId.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtItemId.Location = new System.Drawing.Point(732, 89);
            this.txtItemId.Margin = new System.Windows.Forms.Padding(4);
            this.txtItemId.Name = "txtItemId";
            this.txtItemId.Size = new System.Drawing.Size(334, 33);
            this.txtItemId.TabIndex = 4;
            // 
            // lblItem
            // 
            this.lblItem.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblItem.ForeColor = System.Drawing.Color.Black;
            this.lblItem.Location = new System.Drawing.Point(1077, 92);
            this.lblItem.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblItem.Name = "lblItem";
            this.lblItem.Size = new System.Drawing.Size(159, 32);
            this.lblItem.TabIndex = 11;
            this.lblItem.Text = "رقم الصنف:";
            this.lblItem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnPickFarmerTo
            // 
            this.btnPickFarmerTo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPickFarmerTo.ForeColor = System.Drawing.Color.Black;
            this.btnPickFarmerTo.Location = new System.Drawing.Point(24, 36);
            this.btnPickFarmerTo.Margin = new System.Windows.Forms.Padding(4);
            this.btnPickFarmerTo.Name = "btnPickFarmerTo";
            this.btnPickFarmerTo.Size = new System.Drawing.Size(54, 38);
            this.btnPickFarmerTo.TabIndex = 3;
            this.btnPickFarmerTo.Text = "...";
            // 
            // txtFarmerTo
            // 
            this.txtFarmerTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtFarmerTo.Location = new System.Drawing.Point(84, 37);
            this.txtFarmerTo.Margin = new System.Windows.Forms.Padding(4);
            this.txtFarmerTo.Name = "txtFarmerTo";
            this.txtFarmerTo.Size = new System.Drawing.Size(388, 33);
            this.txtFarmerTo.TabIndex = 2;
            // 
            // lblFarmerTo
            // 
            this.lblFarmerTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFarmerTo.ForeColor = System.Drawing.Color.Black;
            this.lblFarmerTo.Location = new System.Drawing.Point(483, 39);
            this.lblFarmerTo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFarmerTo.Name = "lblFarmerTo";
            this.lblFarmerTo.Size = new System.Drawing.Size(165, 32);
            this.lblFarmerTo.TabIndex = 12;
            this.lblFarmerTo.Text = "إلى مزارع:";
            this.lblFarmerTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnPickFarmerFrom
            // 
            this.btnPickFarmerFrom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPickFarmerFrom.ForeColor = System.Drawing.Color.Black;
            this.btnPickFarmerFrom.Location = new System.Drawing.Point(672, 36);
            this.btnPickFarmerFrom.Margin = new System.Windows.Forms.Padding(4);
            this.btnPickFarmerFrom.Name = "btnPickFarmerFrom";
            this.btnPickFarmerFrom.Size = new System.Drawing.Size(54, 38);
            this.btnPickFarmerFrom.TabIndex = 1;
            this.btnPickFarmerFrom.Text = "...";
            // 
            // txtFarmerFrom
            // 
            this.txtFarmerFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtFarmerFrom.Location = new System.Drawing.Point(732, 37);
            this.txtFarmerFrom.Margin = new System.Windows.Forms.Padding(4);
            this.txtFarmerFrom.Name = "txtFarmerFrom";
            this.txtFarmerFrom.Size = new System.Drawing.Size(334, 33);
            this.txtFarmerFrom.TabIndex = 0;
            // 
            // lblFarmerFrom
            // 
            this.lblFarmerFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFarmerFrom.ForeColor = System.Drawing.Color.Black;
            this.lblFarmerFrom.Location = new System.Drawing.Point(1077, 39);
            this.lblFarmerFrom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFarmerFrom.Name = "lblFarmerFrom";
            this.lblFarmerFrom.Size = new System.Drawing.Size(159, 32);
            this.lblFarmerFrom.TabIndex = 13;
            this.lblFarmerFrom.Text = "من مزارع:";
            this.lblFarmerFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpPeriod
            // 
            this.grpPeriod.Controls.Add(this.cmbDateReference);
            this.grpPeriod.Controls.Add(this.lblDateRef);
            this.grpPeriod.Controls.Add(this.dtpTo);
            this.grpPeriod.Controls.Add(this.lblToDate);
            this.grpPeriod.Controls.Add(this.dtpFrom);
            this.grpPeriod.Controls.Add(this.lblFromDate);
            this.grpPeriod.Controls.Add(this.btnToday);
            this.grpPeriod.Controls.Add(this.btnPrevDay);
            this.grpPeriod.Controls.Add(this.btnNextDay);
            this.grpPeriod.Controls.Add(this.chkDaily);
            this.grpPeriod.Controls.Add(this.rbWeekly);
            this.grpPeriod.Controls.Add(this.rbMonthly);
            this.grpPeriod.Controls.Add(this.rbPeriodRange);
            this.grpPeriod.Controls.Add(this.lblPeriodPreset);
            this.grpPeriod.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpPeriod.ForeColor = System.Drawing.Color.DarkBlue;
            this.grpPeriod.Location = new System.Drawing.Point(21, 13);
            this.grpPeriod.Margin = new System.Windows.Forms.Padding(4);
            this.grpPeriod.Name = "grpPeriod";
            this.grpPeriod.Padding = new System.Windows.Forms.Padding(4);
            this.grpPeriod.Size = new System.Drawing.Size(1260, 150);
            this.grpPeriod.TabIndex = 0;
            this.grpPeriod.TabStop = false;
            this.grpPeriod.Text = "1. الفترة الزمنية ومرجع التاريخ";
            // 
            // cmbDateReference
            // 
            this.cmbDateReference.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDateReference.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbDateReference.Location = new System.Drawing.Point(24, 89);
            this.cmbDateReference.Margin = new System.Windows.Forms.Padding(4);
            this.cmbDateReference.Name = "cmbDateReference";
            this.cmbDateReference.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbDateReference.Size = new System.Drawing.Size(346, 33);
            this.cmbDateReference.TabIndex = 10;
            // 
            // lblDateRef
            // 
            this.lblDateRef.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDateRef.ForeColor = System.Drawing.Color.Black;
            this.lblDateRef.Location = new System.Drawing.Point(381, 93);
            this.lblDateRef.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDateRef.Name = "lblDateRef";
            this.lblDateRef.Size = new System.Drawing.Size(153, 32);
            this.lblDateRef.TabIndex = 11;
            this.lblDateRef.Text = "مرجع التاريخ:";
            this.lblDateRef.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpTo
            // 
            this.dtpTo.DateValue = new System.DateTime(2026, 12, 24, 0, 0, 0, 0);
            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dtpTo.Location = new System.Drawing.Point(543, 91);
            this.dtpTo.Margin = new System.Windows.Forms.Padding(4);
            this.dtpTo.MaxLength = 10;
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(202, 33);
            this.dtpTo.TabIndex = 9;
            this.dtpTo.Text = "24/12/2026";
            this.dtpTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblToDate
            // 
            this.lblToDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblToDate.ForeColor = System.Drawing.Color.Black;
            this.lblToDate.Location = new System.Drawing.Point(756, 93);
            this.lblToDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(129, 32);
            this.lblToDate.TabIndex = 12;
            this.lblToDate.Text = "إلى تاريخ:";
            this.lblToDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpFrom
            // 
            this.dtpFrom.DateValue = new System.DateTime(2026, 12, 24, 0, 0, 0, 0);
            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dtpFrom.Location = new System.Drawing.Point(897, 91);
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(4);
            this.dtpFrom.MaxLength = 10;
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(202, 33);
            this.dtpFrom.TabIndex = 8;
            this.dtpFrom.Text = "24/12/2026";
            this.dtpFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblFromDate
            // 
            this.lblFromDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFromDate.ForeColor = System.Drawing.Color.Black;
            this.lblFromDate.Location = new System.Drawing.Point(1110, 93);
            this.lblFromDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(126, 32);
            this.lblFromDate.TabIndex = 13;
            this.lblFromDate.Text = "من تاريخ:";
            this.lblFromDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnToday
            // 
            this.btnToday.Enabled = false;
            this.btnToday.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnToday.ForeColor = System.Drawing.Color.DarkBlue;
            this.btnToday.Location = new System.Drawing.Point(24, 36);
            this.btnToday.Margin = new System.Windows.Forms.Padding(4);
            this.btnToday.Name = "btnToday";
            this.btnToday.Size = new System.Drawing.Size(180, 37);
            this.btnToday.TabIndex = 7;
            this.btnToday.Text = "تاريخ اليوم";
            // 
            // btnPrevDay
            // 
            this.btnPrevDay.Enabled = false;
            this.btnPrevDay.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnPrevDay.ForeColor = System.Drawing.Color.Black;
            this.btnPrevDay.Location = new System.Drawing.Point(216, 36);
            this.btnPrevDay.Margin = new System.Windows.Forms.Padding(4);
            this.btnPrevDay.Name = "btnPrevDay";
            this.btnPrevDay.Size = new System.Drawing.Size(114, 37);
            this.btnPrevDay.TabIndex = 6;
            this.btnPrevDay.Text = "اليوم -";
            // 
            // btnNextDay
            // 
            this.btnNextDay.Enabled = false;
            this.btnNextDay.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnNextDay.ForeColor = System.Drawing.Color.Black;
            this.btnNextDay.Location = new System.Drawing.Point(342, 36);
            this.btnNextDay.Margin = new System.Windows.Forms.Padding(4);
            this.btnNextDay.Name = "btnNextDay";
            this.btnNextDay.Size = new System.Drawing.Size(114, 37);
            this.btnNextDay.TabIndex = 5;
            this.btnNextDay.Text = "اليوم +";
            // 
            // chkDaily
            // 
            this.chkDaily.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.chkDaily.ForeColor = System.Drawing.Color.DarkRed;
            this.chkDaily.Location = new System.Drawing.Point(468, 39);
            this.chkDaily.Margin = new System.Windows.Forms.Padding(4);
            this.chkDaily.Name = "chkDaily";
            this.chkDaily.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkDaily.Size = new System.Drawing.Size(216, 32);
            this.chkDaily.TabIndex = 4;
            this.chkDaily.Text = "يومي (حركة يوم)";
            // 
            // rbWeekly
            // 
            this.rbWeekly.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbWeekly.ForeColor = System.Drawing.Color.Black;
            this.rbWeekly.Location = new System.Drawing.Point(699, 39);
            this.rbWeekly.Margin = new System.Windows.Forms.Padding(4);
            this.rbWeekly.Name = "rbWeekly";
            this.rbWeekly.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.rbWeekly.Size = new System.Drawing.Size(135, 32);
            this.rbWeekly.TabIndex = 3;
            this.rbWeekly.Text = "أسبوعي";
            // 
            // rbMonthly
            // 
            this.rbMonthly.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbMonthly.ForeColor = System.Drawing.Color.Black;
            this.rbMonthly.Location = new System.Drawing.Point(846, 39);
            this.rbMonthly.Margin = new System.Windows.Forms.Padding(4);
            this.rbMonthly.Name = "rbMonthly";
            this.rbMonthly.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.rbMonthly.Size = new System.Drawing.Size(123, 32);
            this.rbMonthly.TabIndex = 2;
            this.rbMonthly.Text = "شهري";
            // 
            // rbPeriodRange
            // 
            this.rbPeriodRange.Checked = true;
            this.rbPeriodRange.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.rbPeriodRange.ForeColor = System.Drawing.Color.Black;
            this.rbPeriodRange.Location = new System.Drawing.Point(981, 39);
            this.rbPeriodRange.Margin = new System.Windows.Forms.Padding(4);
            this.rbPeriodRange.Name = "rbPeriodRange";
            this.rbPeriodRange.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.rbPeriodRange.Size = new System.Drawing.Size(117, 32);
            this.rbPeriodRange.TabIndex = 1;
            this.rbPeriodRange.TabStop = true;
            this.rbPeriodRange.Text = "فتري";
            // 
            // lblPeriodPreset
            // 
            this.lblPeriodPreset.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPeriodPreset.ForeColor = System.Drawing.Color.Black;
            this.lblPeriodPreset.Location = new System.Drawing.Point(1110, 39);
            this.lblPeriodPreset.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPeriodPreset.Name = "lblPeriodPreset";
            this.lblPeriodPreset.Size = new System.Drawing.Size(126, 32);
            this.lblPeriodPreset.TabIndex = 14;
            this.lblPeriodPreset.Text = "نوع الفترة:";
            this.lblPeriodPreset.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tpAdvanced
            // 
            this.tpAdvanced.BackColor = System.Drawing.Color.White;
            this.tpAdvanced.Controls.Add(this.grpDisplayAudit);
            this.tpAdvanced.Controls.Add(this.grpAdvancedFilters);
            this.tpAdvanced.Location = new System.Drawing.Point(4, 34);
            this.tpAdvanced.Margin = new System.Windows.Forms.Padding(4);
            this.tpAdvanced.Name = "tpAdvanced";
            this.tpAdvanced.Size = new System.Drawing.Size(1306, 642);
            this.tpAdvanced.TabIndex = 1;
            this.tpAdvanced.Text = "خيارات وفلاتر متقدمة";
            // 
            // grpDisplayAudit
            // 
            this.grpDisplayAudit.Controls.Add(this.chkShowGrandTotal);
            this.grpDisplayAudit.Controls.Add(this.chkShowLaffaLabel);
            this.grpDisplayAudit.Controls.Add(this.cmbPriceBasis);
            this.grpDisplayAudit.Controls.Add(this.lblPriceBasis);
            this.grpDisplayAudit.Controls.Add(this.chkPageBreakPerGroup);
            this.grpDisplayAudit.Controls.Add(this.chkShowAudit);
            this.grpDisplayAudit.Controls.Add(this.chkShowNotesRow);
            this.grpDisplayAudit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpDisplayAudit.ForeColor = System.Drawing.Color.DarkBlue;
            this.grpDisplayAudit.Location = new System.Drawing.Point(21, 408);
            this.grpDisplayAudit.Margin = new System.Windows.Forms.Padding(4);
            this.grpDisplayAudit.Name = "grpDisplayAudit";
            this.grpDisplayAudit.Padding = new System.Windows.Forms.Padding(4);
            this.grpDisplayAudit.Size = new System.Drawing.Size(1260, 192);
            this.grpDisplayAudit.TabIndex = 1;
            this.grpDisplayAudit.TabStop = false;
            this.grpDisplayAudit.Text = "خيارات الطباعة والإظهار والرقابة والتسعير";
            // 
            // chkShowLaffaLabel
            // 
            this.chkShowLaffaLabel.Checked = true;
            this.chkShowLaffaLabel.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowLaffaLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkShowLaffaLabel.ForeColor = System.Drawing.Color.Black;
            this.chkShowLaffaLabel.Location = new System.Drawing.Point(24, 92);
            this.chkShowLaffaLabel.Margin = new System.Windows.Forms.Padding(4);
            this.chkShowLaffaLabel.Name = "chkShowLaffaLabel";
            this.chkShowLaffaLabel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkShowLaffaLabel.Size = new System.Drawing.Size(446, 36);
            this.chkShowLaffaLabel.TabIndex = 4;
            this.chkShowLaffaLabel.Text = "إظهار «لفة» للأسعار الكسرية (عند الإلغاء يظهر كسرياً)";
            this.chkShowLaffaLabel.UseVisualStyleBackColor = true;
            // 
            // cmbPriceBasis
            // 
            this.cmbPriceBasis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPriceBasis.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbPriceBasis.Location = new System.Drawing.Point(24, 44);
            this.cmbPriceBasis.Margin = new System.Windows.Forms.Padding(4);
            this.cmbPriceBasis.Name = "cmbPriceBasis";
            this.cmbPriceBasis.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbPriceBasis.Size = new System.Drawing.Size(308, 33);
            this.cmbPriceBasis.TabIndex = 3;
            // 
            // lblPriceBasis
            // 
            this.lblPriceBasis.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPriceBasis.ForeColor = System.Drawing.Color.Black;
            this.lblPriceBasis.Location = new System.Drawing.Point(338, 45);
            this.lblPriceBasis.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPriceBasis.Name = "lblPriceBasis";
            this.lblPriceBasis.Size = new System.Drawing.Size(132, 32);
            this.lblPriceBasis.TabIndex = 5;
            this.lblPriceBasis.Text = "أساس التسعير:";
            this.lblPriceBasis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkPageBreakPerGroup
            // 
            this.chkPageBreakPerGroup.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkPageBreakPerGroup.ForeColor = System.Drawing.Color.Black;
            this.chkPageBreakPerGroup.Location = new System.Drawing.Point(486, 134);
            this.chkPageBreakPerGroup.Margin = new System.Windows.Forms.Padding(4);
            this.chkPageBreakPerGroup.Name = "chkPageBreakPerGroup";
            this.chkPageBreakPerGroup.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkPageBreakPerGroup.Size = new System.Drawing.Size(750, 32);
            this.chkPageBreakPerGroup.TabIndex = 2;
            this.chkPageBreakPerGroup.Text = "بدء صفحة جديدة لكل مجموعة / بابور";
            // 
            // chkShowAudit
            // 
            this.chkShowAudit.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkShowAudit.ForeColor = System.Drawing.Color.Black;
            this.chkShowAudit.Location = new System.Drawing.Point(486, 89);
            this.chkShowAudit.Margin = new System.Windows.Forms.Padding(4);
            this.chkShowAudit.Name = "chkShowAudit";
            this.chkShowAudit.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkShowAudit.Size = new System.Drawing.Size(750, 32);
            this.chkShowAudit.TabIndex = 1;
            this.chkShowAudit.Text = "إظهار بيانات الرقابة والتدقيق (المستخدم المنشئ، تاريخ الإنشاء/التعديل)";
            // 
            // chkShowNotesRow
            // 
            this.chkShowNotesRow.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkShowNotesRow.ForeColor = System.Drawing.Color.Black;
            this.chkShowNotesRow.Location = new System.Drawing.Point(486, 45);
            this.chkShowNotesRow.Margin = new System.Windows.Forms.Padding(4);
            this.chkShowNotesRow.Name = "chkShowNotesRow";
            this.chkShowNotesRow.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chkShowNotesRow.Size = new System.Drawing.Size(750, 32);
            this.chkShowNotesRow.TabIndex = 0;
            this.chkShowNotesRow.Text = "إظهار ملاحظات الحمولة والسطر أسفل كل عملية";
            // 
            // grpAdvancedFilters
            // 
            this.grpAdvancedFilters.Controls.Add(this.btnClearAdvanced);
            this.grpAdvancedFilters.Controls.Add(this.txtSearch);
            this.grpAdvancedFilters.Controls.Add(this.lblSearch);
            this.grpAdvancedFilters.Controls.Add(this.cmbVarianceFilter);
            this.grpAdvancedFilters.Controls.Add(this.lblVariance);
            this.grpAdvancedFilters.Controls.Add(this.numPriceTo);
            this.grpAdvancedFilters.Controls.Add(this.lblPriceTo);
            this.grpAdvancedFilters.Controls.Add(this.numPriceFrom);
            this.grpAdvancedFilters.Controls.Add(this.lblPriceFrom);
            this.grpAdvancedFilters.Controls.Add(this.numQtyTo);
            this.grpAdvancedFilters.Controls.Add(this.lblQtyTo);
            this.grpAdvancedFilters.Controls.Add(this.numQtyFrom);
            this.grpAdvancedFilters.Controls.Add(this.lblQtyFrom);
            this.grpAdvancedFilters.Controls.Add(this.txtInvoiceTo);
            this.grpAdvancedFilters.Controls.Add(this.lblInvTo);
            this.grpAdvancedFilters.Controls.Add(this.txtInvoiceFrom);
            this.grpAdvancedFilters.Controls.Add(this.lblInvFrom);
            this.grpAdvancedFilters.Controls.Add(this.txtShipmentTo);
            this.grpAdvancedFilters.Controls.Add(this.lblShipTo);
            this.grpAdvancedFilters.Controls.Add(this.txtShipmentFrom);
            this.grpAdvancedFilters.Controls.Add(this.lblShipFrom);
            this.grpAdvancedFilters.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpAdvancedFilters.ForeColor = System.Drawing.Color.DarkBlue;
            this.grpAdvancedFilters.Location = new System.Drawing.Point(21, 18);
            this.grpAdvancedFilters.Margin = new System.Windows.Forms.Padding(4);
            this.grpAdvancedFilters.Name = "grpAdvancedFilters";
            this.grpAdvancedFilters.Padding = new System.Windows.Forms.Padding(4);
            this.grpAdvancedFilters.Size = new System.Drawing.Size(1260, 376);
            this.grpAdvancedFilters.TabIndex = 0;
            this.grpAdvancedFilters.TabStop = false;
            this.grpAdvancedFilters.Text = "فلاتر المستندات والكميات والأسعار والانحرافات";
            // 
            // btnClearAdvanced
            // 
            this.btnClearAdvanced.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClearAdvanced.ForeColor = System.Drawing.Color.DarkRed;
            this.btnClearAdvanced.Location = new System.Drawing.Point(24, 311);
            this.btnClearAdvanced.Margin = new System.Windows.Forms.Padding(4);
            this.btnClearAdvanced.Name = "btnClearAdvanced";
            this.btnClearAdvanced.Size = new System.Drawing.Size(285, 45);
            this.btnClearAdvanced.TabIndex = 10;
            this.btnClearAdvanced.Text = "مسح الفلاتر المتقدمة";
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSearch.Location = new System.Drawing.Point(24, 253);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(433, 33);
            this.txtSearch.TabIndex = 9;
            // 
            // lblSearch
            // 
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSearch.ForeColor = System.Drawing.Color.Black;
            this.lblSearch.Location = new System.Drawing.Point(468, 255);
            this.lblSearch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(186, 32);
            this.lblSearch.TabIndex = 11;
            this.lblSearch.Text = "بحث نصي عام:";
            this.lblSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbVarianceFilter
            // 
            this.cmbVarianceFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVarianceFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbVarianceFilter.Location = new System.Drawing.Point(684, 253);
            this.cmbVarianceFilter.Margin = new System.Windows.Forms.Padding(4);
            this.cmbVarianceFilter.Name = "cmbVarianceFilter";
            this.cmbVarianceFilter.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbVarianceFilter.Size = new System.Drawing.Size(364, 33);
            this.cmbVarianceFilter.TabIndex = 8;
            // 
            // lblVariance
            // 
            this.lblVariance.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblVariance.ForeColor = System.Drawing.Color.Black;
            this.lblVariance.Location = new System.Drawing.Point(1059, 255);
            this.lblVariance.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblVariance.Name = "lblVariance";
            this.lblVariance.Size = new System.Drawing.Size(177, 32);
            this.lblVariance.TabIndex = 12;
            this.lblVariance.Text = "فلتر الانحراف:";
            this.lblVariance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numPriceTo
            // 
            this.numPriceTo.DecimalPlaces = 2;
            this.numPriceTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numPriceTo.Location = new System.Drawing.Point(24, 197);
            this.numPriceTo.Margin = new System.Windows.Forms.Padding(4);
            this.numPriceTo.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.numPriceTo.Name = "numPriceTo";
            this.numPriceTo.Size = new System.Drawing.Size(435, 33);
            this.numPriceTo.TabIndex = 7;
            this.numPriceTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numPriceTo.ThousandsSeparator = true;
            // 
            // lblPriceTo
            // 
            this.lblPriceTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPriceTo.ForeColor = System.Drawing.Color.Black;
            this.lblPriceTo.Location = new System.Drawing.Point(468, 200);
            this.lblPriceTo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPriceTo.Name = "lblPriceTo";
            this.lblPriceTo.Size = new System.Drawing.Size(186, 32);
            this.lblPriceTo.TabIndex = 13;
            this.lblPriceTo.Text = "إلى سعر فعلي:";
            this.lblPriceTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numPriceFrom
            // 
            this.numPriceFrom.DecimalPlaces = 2;
            this.numPriceFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numPriceFrom.Location = new System.Drawing.Point(684, 197);
            this.numPriceFrom.Margin = new System.Windows.Forms.Padding(4);
            this.numPriceFrom.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.numPriceFrom.Name = "numPriceFrom";
            this.numPriceFrom.Size = new System.Drawing.Size(366, 33);
            this.numPriceFrom.TabIndex = 6;
            this.numPriceFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numPriceFrom.ThousandsSeparator = true;
            // 
            // lblPriceFrom
            // 
            this.lblPriceFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPriceFrom.ForeColor = System.Drawing.Color.Black;
            this.lblPriceFrom.Location = new System.Drawing.Point(1059, 200);
            this.lblPriceFrom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPriceFrom.Name = "lblPriceFrom";
            this.lblPriceFrom.Size = new System.Drawing.Size(177, 32);
            this.lblPriceFrom.TabIndex = 14;
            this.lblPriceFrom.Text = "السعر الفعلي من:";
            this.lblPriceFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numQtyTo
            // 
            this.numQtyTo.DecimalPlaces = 2;
            this.numQtyTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numQtyTo.Location = new System.Drawing.Point(24, 145);
            this.numQtyTo.Margin = new System.Windows.Forms.Padding(4);
            this.numQtyTo.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.numQtyTo.Name = "numQtyTo";
            this.numQtyTo.Size = new System.Drawing.Size(435, 33);
            this.numQtyTo.TabIndex = 5;
            this.numQtyTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numQtyTo.ThousandsSeparator = true;
            // 
            // lblQtyTo
            // 
            this.lblQtyTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblQtyTo.ForeColor = System.Drawing.Color.Black;
            this.lblQtyTo.Location = new System.Drawing.Point(468, 147);
            this.lblQtyTo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblQtyTo.Name = "lblQtyTo";
            this.lblQtyTo.Size = new System.Drawing.Size(186, 32);
            this.lblQtyTo.TabIndex = 15;
            this.lblQtyTo.Text = "إلى كمية:";
            this.lblQtyTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numQtyFrom
            // 
            this.numQtyFrom.DecimalPlaces = 2;
            this.numQtyFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numQtyFrom.Location = new System.Drawing.Point(684, 145);
            this.numQtyFrom.Margin = new System.Windows.Forms.Padding(4);
            this.numQtyFrom.Maximum = new decimal(new int[] {
            999999999,
            0,
            0,
            0});
            this.numQtyFrom.Name = "numQtyFrom";
            this.numQtyFrom.Size = new System.Drawing.Size(366, 33);
            this.numQtyFrom.TabIndex = 4;
            this.numQtyFrom.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numQtyFrom.ThousandsSeparator = true;
            // 
            // lblQtyFrom
            // 
            this.lblQtyFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblQtyFrom.ForeColor = System.Drawing.Color.Black;
            this.lblQtyFrom.Location = new System.Drawing.Point(1059, 147);
            this.lblQtyFrom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblQtyFrom.Name = "lblQtyFrom";
            this.lblQtyFrom.Size = new System.Drawing.Size(177, 32);
            this.lblQtyFrom.TabIndex = 16;
            this.lblQtyFrom.Text = "الكمية من:";
            this.lblQtyFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtInvoiceTo
            // 
            this.txtInvoiceTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtInvoiceTo.Location = new System.Drawing.Point(24, 92);
            this.txtInvoiceTo.Margin = new System.Windows.Forms.Padding(4);
            this.txtInvoiceTo.Name = "txtInvoiceTo";
            this.txtInvoiceTo.Size = new System.Drawing.Size(433, 33);
            this.txtInvoiceTo.TabIndex = 3;
            // 
            // lblInvTo
            // 
            this.lblInvTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInvTo.ForeColor = System.Drawing.Color.Black;
            this.lblInvTo.Location = new System.Drawing.Point(468, 95);
            this.lblInvTo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInvTo.Name = "lblInvTo";
            this.lblInvTo.Size = new System.Drawing.Size(186, 32);
            this.lblInvTo.TabIndex = 17;
            this.lblInvTo.Text = "إلى رقم فاتورة:";
            this.lblInvTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtInvoiceFrom
            // 
            this.txtInvoiceFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtInvoiceFrom.Location = new System.Drawing.Point(684, 92);
            this.txtInvoiceFrom.Margin = new System.Windows.Forms.Padding(4);
            this.txtInvoiceFrom.Name = "txtInvoiceFrom";
            this.txtInvoiceFrom.Size = new System.Drawing.Size(364, 33);
            this.txtInvoiceFrom.TabIndex = 2;
            // 
            // lblInvFrom
            // 
            this.lblInvFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInvFrom.ForeColor = System.Drawing.Color.Black;
            this.lblInvFrom.Location = new System.Drawing.Point(1059, 95);
            this.lblInvFrom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblInvFrom.Name = "lblInvFrom";
            this.lblInvFrom.Size = new System.Drawing.Size(177, 32);
            this.lblInvFrom.TabIndex = 18;
            this.lblInvFrom.Text = "من رقم فاتورة:";
            this.lblInvFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtShipmentTo
            // 
            this.txtShipmentTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtShipmentTo.Location = new System.Drawing.Point(24, 39);
            this.txtShipmentTo.Margin = new System.Windows.Forms.Padding(4);
            this.txtShipmentTo.Name = "txtShipmentTo";
            this.txtShipmentTo.Size = new System.Drawing.Size(433, 33);
            this.txtShipmentTo.TabIndex = 1;
            // 
            // lblShipTo
            // 
            this.lblShipTo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblShipTo.ForeColor = System.Drawing.Color.Black;
            this.lblShipTo.Location = new System.Drawing.Point(468, 42);
            this.lblShipTo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblShipTo.Name = "lblShipTo";
            this.lblShipTo.Size = new System.Drawing.Size(186, 32);
            this.lblShipTo.TabIndex = 19;
            this.lblShipTo.Text = "إلى رقم حمولة:";
            this.lblShipTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtShipmentFrom
            // 
            this.txtShipmentFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtShipmentFrom.Location = new System.Drawing.Point(684, 39);
            this.txtShipmentFrom.Margin = new System.Windows.Forms.Padding(4);
            this.txtShipmentFrom.Name = "txtShipmentFrom";
            this.txtShipmentFrom.Size = new System.Drawing.Size(364, 33);
            this.txtShipmentFrom.TabIndex = 0;
            // 
            // lblShipFrom
            // 
            this.lblShipFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblShipFrom.ForeColor = System.Drawing.Color.Black;
            this.lblShipFrom.Location = new System.Drawing.Point(1059, 42);
            this.lblShipFrom.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblShipFrom.Name = "lblShipFrom";
            this.lblShipFrom.Size = new System.Drawing.Size(177, 32);
            this.lblShipFrom.TabIndex = 20;
            this.lblShipFrom.Text = "من رقم حمولة:";
            this.lblShipFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlFooter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFooter.Controls.Add(this.lblStatusHint);
            this.pnlFooter.Controls.Add(this.btnReset);
            this.pnlFooter.Controls.Add(this.btnConfirm);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 680);
            this.pnlFooter.Margin = new System.Windows.Forms.Padding(4);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1314, 78);
            this.pnlFooter.TabIndex = 1;
            // 
            // lblStatusHint
            // 
            this.lblStatusHint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatusHint.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblStatusHint.Location = new System.Drawing.Point(468, 16);
            this.lblStatusHint.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStatusHint.Name = "lblStatusHint";
            this.lblStatusHint.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblStatusHint.Size = new System.Drawing.Size(582, 47);
            this.lblStatusHint.TabIndex = 0;
            this.lblStatusHint.Text = "جاهز — اضغط F9 داخل حقول المزارع/الصنف/السائق للبحث السريع";
            this.lblStatusHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnReset.Location = new System.Drawing.Point(1062, 14);
            this.btnReset.Margin = new System.Windows.Forms.Padding(4);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(228, 50);
            this.btnReset.TabIndex = 2;
            this.btnReset.Text = "استعادة الافتراضي";
            // 
            // btnConfirm
            // 
            this.btnConfirm.BackColor = System.Drawing.Color.SeaGreen;
            this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirm.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnConfirm.ForeColor = System.Drawing.Color.White;
            this.btnConfirm.Location = new System.Drawing.Point(216, 14);
            this.btnConfirm.Margin = new System.Windows.Forms.Padding(4);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(237, 50);
            this.btnConfirm.TabIndex = 0;
            this.btnConfirm.Text = "عرض التقرير";
            this.btnConfirm.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Location = new System.Drawing.Point(24, 14);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(177, 50);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "إغلاق";
            // 
            // chkShowGrandTotal
            // 
            this.chkShowGrandTotal.AutoSize = true;
            this.chkShowGrandTotal.Location = new System.Drawing.Point(156, 134);
            this.chkShowGrandTotal.Name = "chkShowGrandTotal";
            this.chkShowGrandTotal.Size = new System.Drawing.Size(314, 29);
            this.chkShowGrandTotal.TabIndex = 13;
            this.chkShowGrandTotal.Text = "اظهار الاجمالي الكلي العام للاصناف";
            this.chkShowGrandTotal.UseVisualStyleBackColor = true;
            // 
            // Frm_MarketerOperationsReport
            // 
            this.AcceptButton = this.btnConfirm;
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1314, 758);
            this.Controls.Add(this.tabOptions);
            this.Controls.Add(this.pnlFooter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "Frm_MarketerOperationsReport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "محرك تقارير ومقارنات عمليات الوكيل المسوّق - نظام الرواد ERP";
            this.tabOptions.ResumeLayout(false);
            this.tpMain.ResumeLayout(false);
            this.grpModes.ResumeLayout(false);
            this.grpParties.ResumeLayout(false);
            this.grpParties.PerformLayout();
            this.grpPeriod.ResumeLayout(false);
            this.grpPeriod.PerformLayout();
            this.tpAdvanced.ResumeLayout(false);
            this.grpDisplayAudit.ResumeLayout(false);
            this.grpDisplayAudit.PerformLayout();
            this.grpAdvancedFilters.ResumeLayout(false);
            this.grpAdvancedFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPriceTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPriceFrom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQtyTo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQtyFrom)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabOptions;
        private System.Windows.Forms.TabPage tpMain;
        private System.Windows.Forms.TabPage tpAdvanced;

        private System.Windows.Forms.GroupBox grpPeriod;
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
        private System.Windows.Forms.Label lblDateRef;
        private System.Windows.Forms.ComboBox cmbDateReference;

        private System.Windows.Forms.GroupBox grpParties;
        private System.Windows.Forms.Label lblFarmerFrom;
        private System.Windows.Forms.TextBox txtFarmerFrom;
        private System.Windows.Forms.Button btnPickFarmerFrom;
        private System.Windows.Forms.Label lblFarmerTo;
        private System.Windows.Forms.TextBox txtFarmerTo;
        private System.Windows.Forms.Button btnPickFarmerTo;
        private System.Windows.Forms.Label lblItem;
        private System.Windows.Forms.TextBox txtItemId;
        private System.Windows.Forms.Button btnPickItem;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.ComboBox cmbUnit;
        private System.Windows.Forms.Label lblDriver;
        private System.Windows.Forms.TextBox txtDriverFilter;
        private System.Windows.Forms.Button btnPickDriver;

        private System.Windows.Forms.GroupBox grpModes;
        private System.Windows.Forms.Label lblReportMode;
        private System.Windows.Forms.ComboBox cmbReportMode;
        private System.Windows.Forms.Label lblGroupBy;
        private System.Windows.Forms.ComboBox cmbGroupBy;
        private System.Windows.Forms.Label lblSortBy;
        private System.Windows.Forms.ComboBox cmbSortBy;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.Label lblInvoiceStatus;
        private System.Windows.Forms.ComboBox cmbInvoiceStatus;
        private System.Windows.Forms.Label lblSourceType;
        private System.Windows.Forms.ComboBox cmbSourceType;

        private System.Windows.Forms.GroupBox grpAdvancedFilters;
        private System.Windows.Forms.Label lblShipFrom;
        private System.Windows.Forms.TextBox txtShipmentFrom;
        private System.Windows.Forms.Label lblShipTo;
        private System.Windows.Forms.TextBox txtShipmentTo;
        private System.Windows.Forms.Label lblInvFrom;
        private System.Windows.Forms.TextBox txtInvoiceFrom;
        private System.Windows.Forms.Label lblInvTo;
        private System.Windows.Forms.TextBox txtInvoiceTo;
        private System.Windows.Forms.Label lblQtyFrom;
        private System.Windows.Forms.NumericUpDown numQtyFrom;
        private System.Windows.Forms.Label lblQtyTo;
        private System.Windows.Forms.NumericUpDown numQtyTo;
        private System.Windows.Forms.Label lblPriceFrom;
        private System.Windows.Forms.NumericUpDown numPriceFrom;
        private System.Windows.Forms.Label lblPriceTo;
        private System.Windows.Forms.NumericUpDown numPriceTo;
        private System.Windows.Forms.Label lblVariance;
        private System.Windows.Forms.ComboBox cmbVarianceFilter;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnClearAdvanced;

        private System.Windows.Forms.GroupBox grpDisplayAudit;
        private System.Windows.Forms.CheckBox chkShowNotesRow;
        private System.Windows.Forms.CheckBox chkShowAudit;
        private System.Windows.Forms.CheckBox chkPageBreakPerGroup;
        private System.Windows.Forms.Label lblPriceBasis;
        private System.Windows.Forms.ComboBox cmbPriceBasis;
        private System.Windows.Forms.CheckBox chkShowLaffaLabel;

        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblStatusHint;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.CheckBox chkShowGrandTotal;
    }
}