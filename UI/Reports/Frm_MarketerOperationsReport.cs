using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data.Reports;
using AlRowad_ERP.HelpForms;
using AlRowad_ERP.Models;
using AlRowad_ERP.Models.Reports;
using AlRowad_ERP.Services.Reports;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

using AlRowad_ERP.Core.Security;

namespace AlRowad_ERP.UI.Reports
{
    [ScreenPermission("نظام إدارة الوكلاء", "تقارير الحمولات", SortOrder = 460)]
    public partial class Frm_MarketerOperationsReport : BaseForm
    {
        private readonly ReportMarketerRepository _repo;
        private readonly MarketerReportOptionsDto _initialOptions;
        private DateTime _defaultPeriodStartDate = new DateTime(DateTime.Now.Year, 1, 1);
        private bool _isBusy;
        private bool _isUpdatingDates;

        private bool IsInDesignMode =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode;

        public Frm_MarketerOperationsReport()
        {
            InitializeComponent();
            _repo = new ReportMarketerRepository();
            _initialOptions = new MarketerReportOptionsDto();

            if (!IsInDesignMode)
            {
                WireEvents();
            }
        }

        #region دوال التراسل المباشر من الشاشات الأخرى

        public void SetFarmerScope(string farmerId)
        {
            string clean = farmerId?.Trim() ?? string.Empty;
            _initialOptions.FarmerFrom = clean;
            _initialOptions.FarmerTo = clean;

            if (this.IsHandleCreated)
            {
                ApplyOptionsToControls(_initialOptions);
                _ = PreviewFarmerHintAsync(clean);
            }
        }

        public void SetShipmentScope(string shipmentCode)
        {
            string clean = shipmentCode?.Trim() ?? string.Empty;
            _initialOptions.ShipmentCodeFrom = clean;
            _initialOptions.ShipmentCodeTo = clean;

            if (this.IsHandleCreated)
            {
                ApplyOptionsToControls(_initialOptions);
                lblStatusHint.Text = $"نطاق الحمولة المحدد: {clean}";
            }
        }

        public void SetItemScope(int itemId)
        {
            _initialOptions.ItemId = itemId > 0 ? itemId : (int?)null;

            if (this.IsHandleCreated)
            {
                ApplyOptionsToControls(_initialOptions);
                _ = PreviewItemHintAsync(itemId);
            }
        }

        #endregion

        #region ربط الأحداث والتهيئة

        private void WireEvents()
        {
            btnConfirm.Click += btnConfirm_Click;
            btnReset.Click += btnReset_Click;
            btnCancel.Click += (s, e) => this.Close();
            btnClearAdvanced.Click += btnClearAdvanced_Click;

            rbPeriodRange.CheckedChanged += DatePreset_CheckedChanged;
            rbMonthly.CheckedChanged += DatePreset_CheckedChanged;
            rbWeekly.CheckedChanged += DatePreset_CheckedChanged;
            chkDaily.CheckedChanged += chkDaily_CheckedChanged;
            dtpFrom.Leave += (s, e) => { if (!_isUpdatingDates && chkDaily.Checked) SetSingleDay(dtpFrom.DateValue.Date); };
            btnPrevDay.Click += (s, e) => { if (chkDaily.Checked) SetSingleDay(dtpFrom.DateValue.Date.AddDays(-1)); };
            btnNextDay.Click += (s, e) => { if (chkDaily.Checked) SetSingleDay(dtpFrom.DateValue.Date.AddDays(1)); };
            btnToday.Click += (s, e) => { if (chkDaily.Checked) SetSingleDay(DateTime.Today); };

            btnPickFarmerFrom.Click += (s, e) => PickFarmer(txtFarmerFrom);
            btnPickFarmerTo.Click += (s, e) => PickFarmer(txtFarmerTo);
            txtFarmerFrom.DoubleClick += (s, e) => PickFarmer(txtFarmerFrom);
            txtFarmerTo.DoubleClick += (s, e) => PickFarmer(txtFarmerTo);
            txtFarmerFrom.Leave += async (s, e) => await PreviewFarmerHintAsync(txtFarmerFrom.Text);

            btnPickItem.Click += (s, e) => PickItem();
            txtItemId.DoubleClick += (s, e) => PickItem();
            txtItemId.Leave += async (s, e) =>
            {
                if (int.TryParse(txtItemId.Text.Trim(), out int id) && id > 0)
                    await PreviewItemHintAsync(id);
                else if (string.IsNullOrWhiteSpace(txtItemId.Text))
                    lblStatusHint.Text = "جاهز — اضغط F9 داخل حقول المزارع/الصنف/السائق للبحث السريع";
            };

            btnPickDriver.Click += (s, e) => PickDriver();
            txtDriverFilter.DoubleClick += (s, e) => PickDriver();

            cmbReportMode.SelectedIndexChanged += (s, e) => UpdateDependentControlsState();
            cmbGroupBy.SelectedIndexChanged += (s, e) => UpdateDependentControlsState();

            txtShipmentFrom.TextChanged += (s, e) => UpdateAdvancedTabBadge();
            txtShipmentTo.TextChanged += (s, e) => UpdateAdvancedTabBadge();
            txtInvoiceFrom.TextChanged += (s, e) => UpdateAdvancedTabBadge();
            txtInvoiceTo.TextChanged += (s, e) => UpdateAdvancedTabBadge();
            numQtyFrom.ValueChanged += (s, e) => UpdateAdvancedTabBadge();
            numQtyTo.ValueChanged += (s, e) => UpdateAdvancedTabBadge();
            numPriceFrom.ValueChanged += (s, e) => UpdateAdvancedTabBadge();
            numPriceTo.ValueChanged += (s, e) => UpdateAdvancedTabBadge();
            cmbVarianceFilter.SelectedIndexChanged += (s, e) => UpdateAdvancedTabBadge();
            txtSearch.TextChanged += (s, e) => UpdateAdvancedTabBadge();
            chkShowNotesRow.CheckedChanged += (s, e) => UpdateAdvancedTabBadge();
            chkShowAudit.CheckedChanged += (s, e) => UpdateAdvancedTabBadge();
            chkPageBreakPerGroup.CheckedChanged += (s, e) => UpdateAdvancedTabBadge();
            cmbPriceBasis.SelectedIndexChanged += (s, e) => UpdateAdvancedTabBadge();
            chkShowLaffaLabel.CheckedChanged += (s, e) => UpdateAdvancedTabBadge();
            chkShowGrandTotal.CheckedChanged += (s, e) => UpdateAdvancedTabBadge();
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (IsInDesignMode) return;

            _isBusy = true;
            this.UseWaitCursor = true;
            try
            {
                BindStaticDropdowns();
                await LoadLookupsAsync();
                ApplyOptionsToControls(_initialOptions);
                UpdateDependentControlsState();
                UpdateAdvancedTabBadge();

                if (!string.IsNullOrWhiteSpace(_initialOptions.FarmerFrom))
                    await PreviewFarmerHintAsync(_initialOptions.FarmerFrom);
                else if (_initialOptions.ItemId.HasValue && _initialOptions.ItemId.Value > 0)
                    await PreviewItemHintAsync(_initialOptions.ItemId.Value);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_MarketerOperationsReport.OnLoad");
                MessageBox.Show($"تعذّر تهيئة شاشة تقارير الوكيل المسوّق: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.UseWaitCursor = false;
                _isBusy = false;
            }
        }

        private void BindStaticDropdowns()
        {
            cmbDateReference.DataSource = new List<KeyValuePair<MarketerDateReference, string>>
            {
                new KeyValuePair<MarketerDateReference, string>(MarketerDateReference.OperationDate, "تاريخ الحمولة / العملية"),
                new KeyValuePair<MarketerDateReference, string>(MarketerDateReference.InvoiceDate, "تاريخ فاتورة المزارع")
            };
            cmbDateReference.DisplayMember = "Value";
            cmbDateReference.ValueMember = "Key";

            cmbReportMode.DataSource = new List<KeyValuePair<MarketerReportMode, string>>
            {
                new KeyValuePair<MarketerReportMode, string>(MarketerReportMode.DetailedOperations, "1. تفصيلي العمليات (الحمولات والتقييم) — عمودي"),
                new KeyValuePair<MarketerReportMode, string>(MarketerReportMode.EstimatedVsActualComparison, "2. مقارنة التقديري بالفعلي وانحرافات الأسعار — أفقي"),
                new KeyValuePair<MarketerReportMode, string>(MarketerReportMode.InvoicesAndDiscounts, "3. تحليل فواتير المزارعين والخصومات (وكالة/زكاة/مكتب) — أفقي"),
                new KeyValuePair<MarketerReportMode, string>(MarketerReportMode.MultiDimensionalSummary, "4. تجميعي ومقارنة متعددة الأبعاد (أسعار/كميات/صافي) — أفقي"),
                new KeyValuePair<MarketerReportMode, string>(MarketerReportMode.PendingPipeline, "5. متابعة المعلّق وسير الإنجاز (غير المقيّم / غير المفوتر) — عمودي"),
                new KeyValuePair<MarketerReportMode, string>(MarketerReportMode.ShipmentLoadingDetailed, "6. كشف تحميل البوابير التفصيلي (بابور / أصناف / رعوي + ملخص) — عمودي"),
                new KeyValuePair<MarketerReportMode, string>(MarketerReportMode.ShipmentLoadingCompactSummary, "7. ملخص تحميل البوابير المضغوط (ملخص أصناف كل بابور) — عمودي"),
                new KeyValuePair<MarketerReportMode, string>(MarketerReportMode.ItemsCostSummaryAcrossShipments, "8. خلاصة الأصناف ومتوسط تكلفة السلة عبر البوابير — عمودي")
            };
            cmbReportMode.DisplayMember = "Value";
            cmbReportMode.ValueMember = "Key";

            cmbGroupBy.DataSource = new List<KeyValuePair<MarketerGroupByMode, string>>
            {
                new KeyValuePair<MarketerGroupByMode, string>(MarketerGroupByMode.None, "بدون تجميع (قائمة متصلة)"),
                new KeyValuePair<MarketerGroupByMode, string>(MarketerGroupByMode.Farmer, "حسب المزارع"),
                new KeyValuePair<MarketerGroupByMode, string>(MarketerGroupByMode.ItemUnit, "حسب الصنف والوحدة"),
                new KeyValuePair<MarketerGroupByMode, string>(MarketerGroupByMode.DriverVehicle, "حسب السائق والمركبة"),
                new KeyValuePair<MarketerGroupByMode, string>(MarketerGroupByMode.Shipment, "حسب رقم الحمولة"),
                new KeyValuePair<MarketerGroupByMode, string>(MarketerGroupByMode.Day, "حسب اليوم"),
                new KeyValuePair<MarketerGroupByMode, string>(MarketerGroupByMode.Month, "حسب الشهر")
            };
            cmbGroupBy.DisplayMember = "Value";
            cmbGroupBy.ValueMember = "Key";

            cmbSortBy.DataSource = new List<KeyValuePair<MarketerSortByMode, string>>
            {
                new KeyValuePair<MarketerSortByMode, string>(MarketerSortByMode.DateAsc, "التاريخ (الأقدم أولاً)"),
                new KeyValuePair<MarketerSortByMode, string>(MarketerSortByMode.DateDesc, "التاريخ (الأحدث أولاً)"),
                new KeyValuePair<MarketerSortByMode, string>(MarketerSortByMode.HighestQty, "الأعلى كمية"),
                new KeyValuePair<MarketerSortByMode, string>(MarketerSortByMode.HighestNetValue, "الأعلى صافي قيمة"),
                new KeyValuePair<MarketerSortByMode, string>(MarketerSortByMode.HighestVariance, "الأعلى انحرافاً (تقديري/فعلي)")
            };
            cmbSortBy.DisplayMember = "Value";
            cmbSortBy.ValueMember = "Key";

            cmbInvoiceStatus.DataSource = new List<KeyValuePair<MarketerInvoiceStatusFilter, string>>
            {
                new KeyValuePair<MarketerInvoiceStatusFilter, string>(MarketerInvoiceStatusFilter.All, "الكل"),
                new KeyValuePair<MarketerInvoiceStatusFilter, string>(MarketerInvoiceStatusFilter.InvoicedOnly, "مفوتر فقط"),
                new KeyValuePair<MarketerInvoiceStatusFilter, string>(MarketerInvoiceStatusFilter.NotInvoicedOnly, "غير مفوتر فقط")
            };
            cmbInvoiceStatus.DisplayMember = "Value";
            cmbInvoiceStatus.ValueMember = "Key";

            cmbSourceType.DataSource = new List<KeyValuePair<MarketerSourceTypeFilter, string>>
            {
                new KeyValuePair<MarketerSourceTypeFilter, string>(MarketerSourceTypeFilter.All, "الكل"),
                new KeyValuePair<MarketerSourceTypeFilter, string>(MarketerSourceTypeFilter.FromShipmentOnly, "من الحمولات فقط"),
                new KeyValuePair<MarketerSourceTypeFilter, string>(MarketerSourceTypeFilter.DirectInvoiceOnly, "إدخال مباشر فقط")
            };
            cmbSourceType.DisplayMember = "Value";
            cmbSourceType.ValueMember = "Key";

            cmbVarianceFilter.DataSource = new List<KeyValuePair<MarketerVarianceFilter, string>>
            {
                new KeyValuePair<MarketerVarianceFilter, string>(MarketerVarianceFilter.All, "الكل"),
                new KeyValuePair<MarketerVarianceFilter, string>(MarketerVarianceFilter.HasVarianceOnly, "السطور ذات الفارق فقط"),
                new KeyValuePair<MarketerVarianceFilter, string>(MarketerVarianceFilter.ActualLessThanEstimated, "الفعلي أقل من التقديري فقط"),
                new KeyValuePair<MarketerVarianceFilter, string>(MarketerVarianceFilter.ActualGreaterThanEstimated, "الفعلي أعلى من التقديري فقط")
            };
            cmbVarianceFilter.DisplayMember = "Value";
            cmbVarianceFilter.ValueMember = "Key";

            cmbPriceBasis.DataSource = new List<KeyValuePair<MarketerPriceBasis, string>>
            {
                new KeyValuePair<MarketerPriceBasis, string>(MarketerPriceBasis.Auto, "تلقائي (فعلي ثم تقديري)"),
                new KeyValuePair<MarketerPriceBasis, string>(MarketerPriceBasis.EstimatedOnly, "التسعير التقديري فقط"),
                new KeyValuePair<MarketerPriceBasis, string>(MarketerPriceBasis.ActualOnly, "التقييم الفعلي فقط")
            };
            cmbPriceBasis.DisplayMember = "Value";
            cmbPriceBasis.ValueMember = "Key";
        }

        private async Task LoadLookupsAsync()
        {
            _defaultPeriodStartDate = await _repo.GetCurrentPeriodStartDateAsync();

            List<ShipmentStatusLookupDto> statuses = await _repo.GetShipmentStatusLookupsAsync();
            cmbStatus.DataSource = statuses;
            cmbStatus.DisplayMember = nameof(ShipmentStatusLookupDto.Status_Name_Ar);
            cmbStatus.ValueMember = nameof(ShipmentStatusLookupDto.Status_Code);
            cmbStatus.SelectedValue = string.Empty;

            List<UnitLookupDto> units = await _repo.GetUnitLookupsAsync();
            cmbUnit.DataSource = units;
            cmbUnit.DisplayMember = nameof(UnitLookupDto.Unit_Name);
            cmbUnit.ValueMember = nameof(UnitLookupDto.Unit_ID);
            cmbUnit.SelectedValue = 0;
        }

        #endregion

        #region إدارة التواريخ (فتري / شهري / أسبوعي / يومي)

        private void DatePreset_CheckedChanged(object sender, EventArgs e)
        {
            if (_isUpdatingDates || chkDaily.Checked) return;
            if (sender is RadioButton rb && !rb.Checked) return;

            ApplySelectedDatePreset();
        }

        private void ApplySelectedDatePreset()
        {
            DateTime today = DateTime.Today;
            DateTime fromDate = rbMonthly.Checked
                ? new DateTime(today.Year, today.Month, 1)
                : (rbWeekly.Checked ? today.AddDays(-6) : _defaultPeriodStartDate);

            _isUpdatingDates = true;
            try
            {
                dtpFrom.DateValue = fromDate;
                dtpTo.DateValue = today;
            }
            finally
            {
                _isUpdatingDates = false;
            }
        }

        private void chkDaily_CheckedChanged(object sender, EventArgs e)
        {
            if (_isUpdatingDates) return;
            UpdateDailyModeUi();

            if (chkDaily.Checked)
            {
                DateTime target = dtpTo.DateValue == DateTime.MinValue ? DateTime.Today : dtpTo.DateValue.Date;
                SetSingleDay(target);
            }
            else
            {
                ApplySelectedDatePreset();
            }
        }

        private void UpdateDailyModeUi()
        {
            bool isDaily = chkDaily.Checked;
            rbPeriodRange.Enabled = !isDaily;
            rbMonthly.Enabled = !isDaily;
            rbWeekly.Enabled = !isDaily;

            dtpTo.Enabled = !isDaily;
            dtpTo.ReadOnly = isDaily;
            dtpTo.BackColor = isDaily ? SystemColors.Control : Color.White;

            btnPrevDay.Enabled = isDaily;
            btnNextDay.Enabled = isDaily;
            btnToday.Enabled = isDaily;
            lblFromDate.Text = isDaily ? "تاريخ اليوم:" : "من تاريخ:";
        }

        private void SetSingleDay(DateTime day)
        {
            _isUpdatingDates = true;
            try
            {
                dtpFrom.DateValue = day.Date;
                dtpTo.DateValue = day.Date;
            }
            finally
            {
                _isUpdatingDates = false;
            }
        }

        #endregion

        #region مزامنة DTO مع الواجهة والتحقق

        private void ApplyOptionsToControls(MarketerReportOptionsDto opt)
        {
            _isUpdatingDates = true;
            try
            {
                DateTime from = opt.FromDate == DateTime.MinValue ? _defaultPeriodStartDate : opt.FromDate.Date;
                DateTime to = opt.ToDate == DateTime.MinValue ? DateTime.Today : opt.ToDate.Date;
                rbPeriodRange.Checked = true;
                chkDaily.Checked = (opt.FromDate != DateTime.MinValue && opt.ToDate != DateTime.MinValue && from == to);
                dtpFrom.DateValue = from;
                dtpTo.DateValue = to;
            }
            finally
            {
                _isUpdatingDates = false;
            }
            UpdateDailyModeUi();

            cmbDateReference.SelectedValue = opt.DateReference;
            txtFarmerFrom.Text = opt.FarmerFrom ?? string.Empty;
            txtFarmerTo.Text = opt.FarmerTo ?? string.Empty;
            txtItemId.Text = opt.ItemId.HasValue && opt.ItemId.Value > 0 ? opt.ItemId.Value.ToString() : string.Empty;
            cmbUnit.SelectedValue = opt.UnitId.HasValue && opt.UnitId.Value > 0 ? opt.UnitId.Value : 0;
            txtDriverFilter.Text = opt.DriverFilter ?? string.Empty;

            cmbReportMode.SelectedValue = opt.ReportMode;
            cmbGroupBy.SelectedValue = opt.GroupByMode;
            cmbSortBy.SelectedValue = opt.SortByMode;
            cmbStatus.SelectedValue = opt.StatusCode ?? string.Empty;
            cmbInvoiceStatus.SelectedValue = opt.InvoiceStatus;
            cmbSourceType.SelectedValue = opt.SourceType;

            txtShipmentFrom.Text = opt.ShipmentCodeFrom ?? string.Empty;
            txtShipmentTo.Text = opt.ShipmentCodeTo ?? string.Empty;
            txtInvoiceFrom.Text = opt.InvoiceCodeFrom ?? string.Empty;
            txtInvoiceTo.Text = opt.InvoiceCodeTo ?? string.Empty;
            numQtyFrom.Value = ClampNum(numQtyFrom, opt.QtyFrom ?? 0m);
            numQtyTo.Value = ClampNum(numQtyTo, opt.QtyTo ?? 0m);
            numPriceFrom.Value = ClampNum(numPriceFrom, opt.PriceFrom ?? 0m);
            numPriceTo.Value = ClampNum(numPriceTo, opt.PriceTo ?? 0m);
            cmbVarianceFilter.SelectedValue = opt.VarianceFilter;
            txtSearch.Text = opt.SearchText ?? string.Empty;

            chkShowNotesRow.Checked = opt.ShowNotesRow;
            chkShowAudit.Checked = opt.ShowAuditInfo;
            chkPageBreakPerGroup.Checked = opt.PageBreakPerGroup;

            cmbPriceBasis.SelectedValue = opt.PriceBasis;
            chkShowLaffaLabel.Checked = opt.ShowLaffaLabelForFractionalPrice;
            chkShowGrandTotal.Checked = opt.ShowGrandTotal;
            UpdateDependentControlsState();
            UpdateAdvancedTabBadge();
        }

        private MarketerReportOptionsDto ReadOptionsFromControls()
        {
            int unitId = 0;
            if (cmbUnit.SelectedValue is int parsedUnitId)
                unitId = parsedUnitId;
            else if (cmbUnit.SelectedItem is UnitLookupDto unitDto)
                unitId = unitDto.Unit_ID;

            int? itemId = null;
            if (int.TryParse(txtItemId.Text.Trim(), out int parsedItem) && parsedItem > 0)
                itemId = parsedItem;

            string statusCode = string.Empty;
            if (cmbStatus.SelectedValue is string parsedStatus)
                statusCode = parsedStatus.Trim();
            else if (cmbStatus.SelectedItem is ShipmentStatusLookupDto statusDto)
                statusCode = statusDto.Status_Code?.Trim() ?? string.Empty;

            DateTime from = dtpFrom.DateValue.Date;
            DateTime to = chkDaily.Checked ? from : dtpTo.DateValue.Date;

            return new MarketerReportOptionsDto
            {
                FromDate = from,
                ToDate = to,
                DateReference = cmbDateReference.SelectedValue is MarketerDateReference dr ? dr : MarketerDateReference.OperationDate,

                FarmerFrom = txtFarmerFrom.Text.Trim(),
                FarmerTo = txtFarmerTo.Text.Trim(),
                ItemId = itemId,
                UnitId = unitId > 0 ? unitId : (int?)null,
                DriverFilter = txtDriverFilter.Text.Trim(),

                ReportMode = cmbReportMode.SelectedValue is MarketerReportMode rm ? rm : MarketerReportMode.DetailedOperations,
                GroupByMode = cmbGroupBy.SelectedValue is MarketerGroupByMode gm ? gm : MarketerGroupByMode.None,
                SortByMode = cmbSortBy.SelectedValue is MarketerSortByMode sm ? sm : MarketerSortByMode.DateAsc,
                StatusCode = statusCode,
                InvoiceStatus = cmbInvoiceStatus.SelectedValue is MarketerInvoiceStatusFilter inv ? inv : MarketerInvoiceStatusFilter.All,
                SourceType = cmbSourceType.SelectedValue is MarketerSourceTypeFilter src ? src : MarketerSourceTypeFilter.All,

                ShipmentCodeFrom = txtShipmentFrom.Text.Trim(),
                ShipmentCodeTo = txtShipmentTo.Text.Trim(),
                InvoiceCodeFrom = txtInvoiceFrom.Text.Trim(),
                InvoiceCodeTo = txtInvoiceTo.Text.Trim(),
                QtyFrom = numQtyFrom.Value > 0m ? numQtyFrom.Value : (decimal?)null,
                QtyTo = numQtyTo.Value > 0m ? numQtyTo.Value : (decimal?)null,
                PriceFrom = numPriceFrom.Value > 0m ? numPriceFrom.Value : (decimal?)null,
                PriceTo = numPriceTo.Value > 0m ? numPriceTo.Value : (decimal?)null,
                VarianceFilter = cmbVarianceFilter.SelectedValue is MarketerVarianceFilter vf ? vf : MarketerVarianceFilter.All,
                SearchText = txtSearch.Text.Trim(),

                PriceBasis = cmbPriceBasis.SelectedValue is MarketerPriceBasis pb ? pb : MarketerPriceBasis.Auto,
                ShowLaffaLabelForFractionalPrice = chkShowLaffaLabel.Checked,

                ShowNotesRow = chkShowNotesRow.Enabled && chkShowNotesRow.Checked,
                ShowAuditInfo = chkShowAudit.Enabled && chkShowAudit.Checked,
                PageBreakPerGroup = chkPageBreakPerGroup.Enabled && chkPageBreakPerGroup.Checked,
                ShowGrandTotal = chkShowGrandTotal.Enabled && chkShowGrandTotal.Checked,
            };
        }

        private void UpdateDependentControlsState()
        {
            MarketerReportMode mode = cmbReportMode.SelectedValue is MarketerReportMode rm ? rm : MarketerReportMode.DetailedOperations;
            MarketerGroupByMode groupBy = cmbGroupBy.SelectedValue is MarketerGroupByMode gm ? gm : MarketerGroupByMode.None;

            bool isSummary = mode == MarketerReportMode.MultiDimensionalSummary;
            bool isManifest = mode == MarketerReportMode.ShipmentLoadingDetailed
                || mode == MarketerReportMode.ShipmentLoadingCompactSummary
                || mode == MarketerReportMode.ItemsCostSummaryAcrossShipments;

            if (isSummary && groupBy == MarketerGroupByMode.None)
            {
                cmbGroupBy.SelectedValue = MarketerGroupByMode.Farmer;
                groupBy = MarketerGroupByMode.Farmer;
            }

            cmbGroupBy.Enabled = !isManifest;
            cmbPriceBasis.Enabled = isManifest;
            chkShowLaffaLabel.Enabled = (mode == MarketerReportMode.ShipmentLoadingDetailed);

            chkShowNotesRow.Enabled = !isSummary && !isManifest;
            chkShowAudit.Enabled = !isSummary && !isManifest;
            chkPageBreakPerGroup.Enabled = (mode == MarketerReportMode.ShipmentLoadingDetailed)
                || (mode == MarketerReportMode.ItemsCostSummaryAcrossShipments)
                || (!isSummary && !isManifest && groupBy != MarketerGroupByMode.None);
            chkShowGrandTotal.Enabled = isManifest;
            if (!chkShowGrandTotal.Enabled) chkShowGrandTotal.Checked = false;

            if (!chkShowNotesRow.Enabled) chkShowNotesRow.Checked = false;
            if (!chkShowAudit.Enabled) chkShowAudit.Checked = false;
            if (!chkPageBreakPerGroup.Enabled) chkPageBreakPerGroup.Checked = false;
        }

        private void UpdateAdvancedTabBadge()
        {
            bool active = !string.IsNullOrWhiteSpace(txtShipmentFrom.Text)
                || !string.IsNullOrWhiteSpace(txtShipmentTo.Text)
                || !string.IsNullOrWhiteSpace(txtInvoiceFrom.Text)
                || !string.IsNullOrWhiteSpace(txtInvoiceTo.Text)
                || numQtyFrom.Value > 0m || numQtyTo.Value > 0m
                || numPriceFrom.Value > 0m || numPriceTo.Value > 0m
                || (cmbVarianceFilter.SelectedValue is MarketerVarianceFilter vf && vf != MarketerVarianceFilter.All)
                || !string.IsNullOrWhiteSpace(txtSearch.Text)
                || chkShowNotesRow.Checked || chkShowAudit.Checked || chkPageBreakPerGroup.Checked
                || (cmbPriceBasis.SelectedValue is MarketerPriceBasis pb && pb != MarketerPriceBasis.Auto)
                || !chkShowLaffaLabel.Checked
            || chkShowGrandTotal.Checked;

            tpAdvanced.Text = active ? "خيارات وفلاتر متقدمة (● مفعّلة)" : "خيارات وفلاتر متقدمة";
        }

        private bool ValidateInputs(MarketerReportOptionsDto opt, out string error)
        {
            if (opt.FromDate > opt.ToDate)
            {
                error = "تاريخ «من» لا يمكن أن يكون أكبر من تاريخ «إلى».";
                tabOptions.SelectedTab = tpMain;
                dtpFrom.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtItemId.Text) && (!int.TryParse(txtItemId.Text.Trim(), out int id) || id <= 0))
            {
                error = "رقم الصنف يجب أن يكون رقماً صحيحاً موجباً (أو استخدم F9 للاختيار).";
                tabOptions.SelectedTab = tpMain;
                txtItemId.Focus();
                return false;
            }

            if (opt.QtyFrom.HasValue && opt.QtyTo.HasValue && opt.QtyFrom.Value > opt.QtyTo.Value)
            {
                error = "قيمة «الكمية من» لا يمكن أن تكون أكبر من «إلى كمية».";
                tabOptions.SelectedTab = tpAdvanced;
                numQtyFrom.Focus();
                return false;
            }

            if (opt.PriceFrom.HasValue && opt.PriceTo.HasValue && opt.PriceFrom.Value > opt.PriceTo.Value)
            {
                error = "قيمة «السعر الفعلي من» لا يمكن أن تكون أكبر من «إلى سعر فعلي».";
                tabOptions.SelectedTab = tpAdvanced;
                numPriceFrom.Focus();
                return false;
            }

            error = string.Empty;
            return true;
        }

        private static decimal ClampNum(NumericUpDown ctrl, decimal val)
            => val < ctrl.Minimum ? ctrl.Minimum : (val > ctrl.Maximum ? ctrl.Maximum : val);

        #endregion

        #region الأزرار والبحث F9 ومعاينة الأسماء

        private async void btnConfirm_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;
            if (chkDaily.Checked) SetSingleDay(dtpFrom.DateValue.Date);

            MarketerReportOptionsDto opt = ReadOptionsFromControls();
            if (!ValidateInputs(opt, out string err))
            {
                MessageBox.Show(err, "تحقق من الخيارات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isBusy = true;
            btnConfirm.Enabled = false;
            try
            {
                await MarketerReportCoordinator.ExecuteAndShowReportAsync(this, opt);
            }
            finally
            {
                _isBusy = false;
                if (!this.IsDisposed) btnConfirm.Enabled = true;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;
            ApplyOptionsToControls(new MarketerReportOptionsDto());
            lblStatusHint.Text = "جاهز — اضغط F9 داخل حقول المزارع/الصنف/السائق للبحث السريع";
            tabOptions.SelectedTab = tpMain;
        }

        private void btnClearAdvanced_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;
            txtShipmentFrom.Clear();
            txtShipmentTo.Clear();
            txtInvoiceFrom.Clear();
            txtInvoiceTo.Clear();
            numQtyFrom.Value = 0m;
            numQtyTo.Value = 0m;
            numPriceFrom.Value = 0m;
            numPriceTo.Value = 0m;
            cmbVarianceFilter.SelectedValue = MarketerVarianceFilter.All;
            txtSearch.Clear();
            chkShowNotesRow.Checked = false;
            chkShowAudit.Checked = false;
            chkPageBreakPerGroup.Checked = false;
            cmbPriceBasis.SelectedValue = MarketerPriceBasis.Auto;
            chkShowLaffaLabel.Checked = true;
            chkShowGrandTotal.Checked = false;
            UpdateAdvancedTabBadge();
        }

        private void PickFarmer(TextBox target)
        {
            if (_isBusy || target == null) return;
            using (var dlg = new UniversalSearchForm("اختيار مزارع (F9)", _repo.GetFarmersSearchQuery()))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(dlg.المعرف_المختار))
                {
                    target.Text = dlg.المعرف_المختار.Trim();
                    lblStatusHint.Text = $"المزارع المحدد: {dlg.المعرف_المختار.Trim()} - {dlg.الاسم_المختار}";
                }
            }
        }

        private void PickItem()
        {
            if (_isBusy) return;
            using (var dlg = new UniversalSearchForm("اختيار صنف (F9)", _repo.GetItemsSearchQuery()))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(dlg.المعرف_المختار))
                {
                    txtItemId.Text = dlg.المعرف_المختار.Trim();
                    lblStatusHint.Text = $"الصنف المحدد: {dlg.المعرف_المختار.Trim()} - {dlg.الاسم_المختار}";
                }
            }
        }

        private void PickDriver()
        {
            if (_isBusy) return;
            using (var dlg = new UniversalSearchForm("اختيار سائق (F9)", _repo.GetDriversSearchQuery()))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(dlg.المعرف_المختار))
                {
                    txtDriverFilter.Text = dlg.المعرف_المختار.Trim();
                    lblStatusHint.Text = $"السائق المحدد: {dlg.المعرف_المختار.Trim()}";
                }
            }
        }

        private async Task PreviewFarmerHintAsync(string farmerId)
        {
            string clean = farmerId?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(clean))
            {
                lblStatusHint.Text = "جاهز — اضغط F9 داخل حقول المزارع/الصنف/السائق للبحث السريع";
                return;
            }
            var info = await _repo.GetFarmerNameAsync(clean);
            if (!this.IsDisposed)
                lblStatusHint.Text = info.Exists ? $"المزارع: {clean} - {info.Name}" : $"تنبيه: رقم المزارع ({clean}) غير موجود";
        }

        private async Task PreviewItemHintAsync(int itemId)
        {
            var info = await _repo.GetItemNameAsync(itemId);
            if (!this.IsDisposed)
                lblStatusHint.Text = info.Exists ? $"الصنف: {itemId} - {info.Name}" : $"تنبيه: رقم الصنف ({itemId}) غير موجود";
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (_isBusy) return true;

            if (keyData == Keys.F9)
            {
                Control active = GetActiveControlDeep(this);
                if (active == txtFarmerFrom) { PickFarmer(txtFarmerFrom); return true; }
                if (active == txtFarmerTo) { PickFarmer(txtFarmerTo); return true; }
                if (active == txtItemId) { PickItem(); return true; }
                if (active == txtDriverFilter) { PickDriver(); return true; }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private static Control GetActiveControlDeep(ContainerControl container)
        {
            Control active = container?.ActiveControl;
            while (active is ContainerControl nested) active = nested.ActiveControl;
            return active;
        }

        #endregion
    }
}