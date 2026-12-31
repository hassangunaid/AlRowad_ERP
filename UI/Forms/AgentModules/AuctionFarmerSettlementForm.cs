using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Core.Security;
using AlRowad_ERP.Data;
using AlRowad_ERP.Models;
using AlRowad_ERP.Services;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.Forms
{
    [ScreenPermission("إدارة الوكيل الوسيط", "تسوية المزارعين (الحراجات)", SortOrder = 32)]
    public partial class AuctionFarmerSettlementForm : BaseEntryForm
    {
        private readonly AuctionReceiptRepository _repo = new AuctionReceiptRepository();
        private AuctionPolicyDefaultsDto _defaults = new AuctionPolicyDefaultsDto();
        private List<AuctionSettlementSummaryDto> _receipts = new List<AuctionSettlementSummaryDto>();
        private bool _hasSettlementColumns;
        private bool _isBusy;

        public AuctionFarmerSettlementForm()
        {
            InitializeComponent();
            MainTableName = SystemConstants.Tables.Auction_Receipt_Headers;
            WireEvents();
        }

        protected override bool EnableCentralizedAuditLog => false;

        private void WireEvents()
        {
            Load += async (s, e) => await InitializeConsoleAsync();
            btnRefresh.Click += async (s, e) => await RefreshReceiptsAsync();
            btnSettle.Click += async (s, e) => await SettleSelectedAsync();
            btnUnsettle.Click += async (s, e) => await UnsettleSelectedAsync();
            dgvReceipts.SelectionChanged += (s, e) => UpdatePreviewAndButtons();
            dgvReceipts.DataError += (s, e) =>
            {
                e.ThrowException = false;
                if (e.Exception != null)
                    GlobalExceptionHandler.LogError(e.Exception, "AuctionFarmerSettlementForm.dgvReceipts");
            };
        }

        private async Task InitializeConsoleAsync()
        {
            string amtFmt = SystemSettingsHelper.GetGridFormat(NumericCategory.AccountingAmount);
            colTotalGross.DefaultCellStyle.Format = amtFmt;
            colTotalComm.DefaultCellStyle.Format = amtFmt;
            colTotalHandling.DefaultCellStyle.Format = amtFmt;
            colNetFarmer.DefaultCellStyle.Format = amtFmt;
            colPreviewDebit.DefaultCellStyle.Format = amtFmt;
            colPreviewCredit.DefaultCellStyle.Format = amtFmt;

            DisableCrudToolbarButtons();
            await RefreshReceiptsAsync();
        }

        private void DisableCrudToolbarButtons()
        {
            if (MainToolBar == null) return;
            MainToolBar.btn_New.Enabled = false;
            MainToolBar.btn_Edit.Enabled = false;
            MainToolBar.btn_Save.Enabled = false;
            MainToolBar.btn_Cancel.Enabled = false;
            MainToolBar.btn_Delete.Enabled = false;
            MainToolBar.btn_Search.Enabled = false;
            MainToolBar.btn_Print.Enabled = true;
            MainToolBar.btn_AddFrom.Enabled = false;
        }

        protected override async void OnPrint()
        {
            if (_receipts == null || _receipts.Count == 0)
            {
                MessageBox.Show("لا توجد فواتير حراج معروضة للطباعة.", "تنبيه الطباعة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string clearingInfo = string.IsNullOrWhiteSpace(_defaults?.ClearingAccId)
                ? "حساب وسيط الحراجات: غير مضبوط"
                : $"حساب وسيط الحراجات: {_defaults.ClearingAccId} | إجمالي الفواتير: {_receipts.Count}";

            var reportData = new List<AuctionSettlementReportDto>(_receipts.Count);
            int lineNo = 1;
            foreach (var r in _receipts)
            {
                reportData.Add(new AuctionSettlementReportDto
                {
                    Clearing_Account_Info = clearingInfo,
                    Line_No = lineNo++,
                    Receipt_Code = r.ReceiptCode ?? string.Empty,
                    Receipt_Date = r.ReceiptDate,
                    Farmer_Name = r.FarmerName ?? string.Empty,
                    Line_Count = r.LineCount,
                    Total_Gross = r.TotalGrossAmount,
                    Total_Commission = r.TotalCommissionAmount,
                    Total_Handling = r.TotalHandlingFee,
                    Net_Payable = r.NetPayableToFarmer,
                    Settlement_Status = r.IsSettled ? (r.IsJournalPosted ? "مسوّى (مرحّل)" : "مسوّى (مسوّدة)") : "بانتظار التسوية",
                    Journal_No = r.LedgerJournalId.HasValue ? r.LedgerJournalId.Value.ToString() : "-"
                });
            }

            UseWaitCursor = true;
            try
            {
                await AlRowad_ERP.Reports.Form.Frm_ReportViewer.OpenDynamicMasterReportTabAsync(
                    "RPT18_AuctionFarmerSettlementContent.rdlc",
                    "Rpt_AuctionFarmerSettlementContent",
                    reportData,
                    "كشف تسوية المزارعين - الحراجات",
                    null,
                    AlRowad_ERP.Reports.Form.ReportPageOrientation.Landscape);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AuctionFarmerSettlementForm.OnPrint");
                MessageBox.Show($"حدث خطأ أثناء فتح تقرير تسوية المزارعين: {ex.Message}", "خطأ الطباعة", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        protected override void LockControls(Control parent, bool isReadOnly)
        {
            base.LockControls(parent, true);
            dgvReceipts.Enabled = true;
            dgvReceipts.ReadOnly = true;
            dgvJournalPreview.Enabled = true;
            dgvJournalPreview.ReadOnly = true;
            btnRefresh.Enabled = !_isBusy;
            DisableCrudToolbarButtons();
            UpdateActionButtons();
        }

        private async Task RefreshReceiptsAsync()
        {
            if (_isBusy) return;
            _isBusy = true;
            try
            {
                _hasSettlementColumns = await _repo.HasSettlementColumnsAsync();
                _defaults = await _repo.GetAuctionPolicyDefaultsAsync();
                UpdateConfigBanner();

                _receipts = _hasSettlementColumns
                    ? await _repo.GetSeparateModeReceiptsAsync()
                    : new List<AuctionSettlementSummaryDto>();

                dgvReceipts.Rows.Clear();
                foreach (var r in _receipts)
                {
                    int idx = dgvReceipts.Rows.Add();
                    var row = dgvReceipts.Rows[idx];
                    row.Cells[colReceiptId.Index].Value = r.ReceiptId;
                    row.Cells[colReceiptCode.Index].Value = r.ReceiptCode;
                    row.Cells[colReceiptDate.Index].Value = r.ReceiptDate.ToString("yyyy/MM/dd");
                    row.Cells[colFarmerName.Index].Value = r.FarmerName;
                    row.Cells[colLineCount.Index].Value = r.LineCount;
                    row.Cells[colTotalGross.Index].Value = r.TotalGrossAmount;
                    row.Cells[colTotalComm.Index].Value = r.TotalCommissionAmount;
                    row.Cells[colTotalHandling.Index].Value = r.TotalHandlingFee;
                    row.Cells[colNetFarmer.Index].Value = r.NetPayableToFarmer;
                    row.Cells[colIsSettled.Index].Value = r.IsSettled
                        ? (r.IsJournalPosted ? "مسوّى (مرحّل)" : "مسوّى (مسوّدة)")
                        : "بانتظار التسوية";
                    row.Cells[colJournalId.Index].Value = r.LedgerJournalId.HasValue ? r.LedgerJournalId.Value.ToString() : "-";

                    row.DefaultCellStyle.BackColor = r.IsSettled
                        ? Color.FromArgb(236, 253, 245)
                        : Color.FromArgb(255, 251, 235);
                }

                UpdatePreviewAndButtons();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AuctionFarmerSettlementForm.RefreshReceiptsAsync");
                MessageBox.Show(ErrorCatalog.FormatUserMessage(ErrorCatalog.Resolve(ex)), "خطأ تحميل", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isBusy = false;
                btnRefresh.Enabled = true;
                UpdateActionButtons();
            }
        }

        private void UpdateConfigBanner()
        {
            if (!_hasSettlementColumns)
            {
                lblConfigWarning.Text = "تنبيه: شغّل سكربت الترحيل 006_Add_Auction_Settlement_Columns.sql أولاً لتفعيل التسوية المنفصلة للمزارعين.";
                lblConfigWarning.BackColor = Color.FromArgb(254, 242, 242);
                lblConfigWarning.ForeColor = Color.FromArgb(185, 28, 28);
            }
            else if (string.IsNullOrWhiteSpace(_defaults.ClearingAccId))
            {
                lblConfigWarning.Text = "تنبيه: يرجى ضبط «حساب وسيط الحراجات (Agency_Settings.Auction_Clearing_Acc_ID)» قبل تسوية المزارعين.";
                lblConfigWarning.BackColor = Color.FromArgb(255, 251, 235);
                lblConfigWarning.ForeColor = Color.FromArgb(180, 83, 9);
            }
            else
            {
                lblConfigWarning.Text = $"الوضع المنفصل جاهز | حساب وسيط الحراجات: {_defaults.ClearingAccId}";
                lblConfigWarning.BackColor = Color.FromArgb(236, 253, 245);
                lblConfigWarning.ForeColor = Color.FromArgb(21, 128, 61);
            }
        }

        private AuctionSettlementSummaryDto GetSelectedReceipt()
        {
            if (dgvReceipts.CurrentRow == null) return null;
            object idObj = dgvReceipts.CurrentRow.Cells[colReceiptId.Index].Value;
            if (idObj == null || !int.TryParse(idObj.ToString(), out int id)) return null;
            return _receipts.FirstOrDefault(x => x.ReceiptId == id);
        }

        private void UpdatePreviewAndButtons()
        {
            dgvJournalPreview.Rows.Clear();
            var selected = GetSelectedReceipt();
            if (selected == null)
            {
                lblSelectionInfo.Text = "اختر فاتورة حراج بالوضع المنفصل لمعاينة قيد التسوية.";
                UpdateActionButtons();
                return;
            }

            lblSelectionInfo.Text = $"المحدد: {selected.ReceiptCode} | المزارع: {selected.FarmerName} | صافي: {selected.NetPayableToFarmer:N2}";

            try
            {
                var lines = AuctionPricingEngine.BuildSeparateFarmerSettlementJournalLines(
                    selected.ReceiptCode,
                    string.IsNullOrWhiteSpace(_defaults.ClearingAccId) ? "[وسيط الحراجات غير مضبوط]" : _defaults.ClearingAccId,
                    $"حساب المزارع ({selected.FarmerName})",
                    selected.TotalGrossAmount,
                    selected.TotalCommissionAmount,
                    selected.TotalHandlingFee,
                    string.IsNullOrWhiteSpace(_defaults.FarmerCommissionAccId) ? "[وكالة الرعوي غير مربوط]" : _defaults.FarmerCommissionAccId,
                    string.IsNullOrWhiteSpace(_defaults.HandlingFeeAccId) ? "[الخصم الإضافي غير مربوط]" : _defaults.HandlingFeeAccId);

                foreach (var l in lines)
                {
                    dgvJournalPreview.Rows.Add(l.AccountId, l.Debit, l.Credit, l.Description);
                }
            }
            catch (InvalidOperationException ex)
            {
                dgvJournalPreview.Rows.Add("تعذر بناء المعاينة", 0m, 0m, ex.Message);
            }

            UpdateActionButtons();
        }

        private void UpdateActionButtons()
        {
            var selected = GetSelectedReceipt();
            bool canConfigure = _hasSettlementColumns && !string.IsNullOrWhiteSpace(_defaults.ClearingAccId) && !_isBusy;
            btnSettle.Enabled = canConfigure && selected != null && !selected.IsSettled && HasScreenPermission(PermissionAction.Edit);
            btnUnsettle.Enabled = _hasSettlementColumns && !_isBusy && selected != null && selected.IsSettled && !selected.IsJournalPosted && HasScreenPermission(PermissionAction.Edit);
        }

        private async Task SettleSelectedAsync()
        {
            var selected = GetSelectedReceipt();
            if (selected == null) return;
            if (!ValidateFinancialPeriodBeforeSave(selected.ReceiptDate)) return;

            var confirm = MessageBox.Show(
                $"سيتم إنشاء قيد تسوية مسوّدة (Is_Posted = 0) لفاتورة الحراج {selected.ReceiptCode} بمبلغ إجمالي {selected.TotalGrossAmount:N2}.\nهل تريد المتابعة؟",
                "تأكيد تسوية المزارع",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            _isBusy = true;
            UpdateActionButtons();
            try
            {
                int journalId;
                using (SqlConnection conn = await DatabaseHelper.GetConnectionAsync())
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        journalId = await _repo.SettleFarmerReceiptTransactionAsync(selected.ReceiptId, GetEffectiveUserId(), trans);
                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }

                MessageBox.Show($"تمت تسوية المزارع بنجاح وإنشاء قيد مسوّدة رقم (#{journalId}).", "نجاح التسوية", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _isBusy = false;
                await RefreshReceiptsAsync();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AuctionFarmerSettlementForm.SettleSelectedAsync");
                MessageBox.Show(ErrorCatalog.FormatUserMessage(ErrorCatalog.Resolve(ex)), "تعذرت التسوية", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isBusy = false;
                UpdateActionButtons();
            }
        }

        private async Task UnsettleSelectedAsync()
        {
            var selected = GetSelectedReceipt();
            if (selected == null) return;

            var confirm = MessageBox.Show(
                $"سيتم إلغاء تسوية فاتورة الحراج {selected.ReceiptCode} وحذف قيد المسوّدة المرتبط بها.\nهل تريد المتابعة؟",
                "تأكيد إلغاء التسوية",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            _isBusy = true;
            UpdateActionButtons();
            try
            {
                using (SqlConnection conn = await DatabaseHelper.GetConnectionAsync())
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        await _repo.UnsettleFarmerReceiptTransactionAsync(selected.ReceiptId, GetEffectiveUserId(), trans);
                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }

                MessageBox.Show("تم إلغاء تسوية المزارع وحذف قيد المسوّدة بنجاح.", "تم الإلغاء", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _isBusy = false;
                await RefreshReceiptsAsync();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "AuctionFarmerSettlementForm.UnsettleSelectedAsync");
                MessageBox.Show(ErrorCatalog.FormatUserMessage(ErrorCatalog.Resolve(ex)), "تعذر إلغاء التسوية", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isBusy = false;
                UpdateActionButtons();
            }
        }
    }
}
