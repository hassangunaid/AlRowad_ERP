using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data;
using AlRowad_ERP.Models;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.Forms
{
    /// <summary>
    /// المحرك المساعد — مركز التحكم الرقابي لإلغاء الحمولات التقديرية، فك التقييم الفعلي، واستعادة الحمولات الملغاة
    /// </summary>
    public partial class Frm_ShipmentHelperEngine : BaseEntryForm
    {
        private readonly ShipmentHelperRepository _helperRepo;
        private readonly string _helperInstanceId = Guid.NewGuid().ToString("N");

        private List<ShipmentHelperSummaryDto> _currentShipments = new List<ShipmentHelperSummaryDto>();
        private ShipmentHelperSummaryDto _selectedShipment;
        private bool _isBusy = false;

        private bool IsInDesignMode =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode;

        public Frm_ShipmentHelperEngine()
        {
            InitializeComponent();
            MainTableName = SystemConstants.Tables.Shipment_Receipt_Headers;
            _helperRepo = new ShipmentHelperRepository();
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (IsInDesignMode) return;

            try
            {
                LockControls(this, false);
                InitializeViewModeOptions();
                WireEvents();
                await ReloadShipmentsAsync();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_ShipmentHelperEngine.OnLoad");
                MessageBox.Show($"حدث خطأ أثناء تحميل المحرك المساعد: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeViewModeOptions()
        {
            cmbViewMode.Items.Clear();
            cmbViewMode.Items.Add("الحمولات النشطة (تقديرية / مُقيّمة / مفوترة)");
            cmbViewMode.Items.Add("أرشيف الحمولات الملغاة (للاستعادة)");
            cmbViewMode.SelectedIndex = 0;
        }

        private void WireEvents()
        {
            cmbViewMode.SelectedIndexChanged -= FilterChanged_Handler;
            cmbViewMode.SelectedIndexChanged += FilterChanged_Handler;

            btnRefresh.Click -= BtnRefresh_Click;
            btnRefresh.Click += BtnRefresh_Click;

            txtSearch.KeyDown -= TxtSearch_KeyDown;
            txtSearch.KeyDown += TxtSearch_KeyDown;

            dgv_Shipments.SelectionChanged -= Dgv_Shipments_SelectionChanged;
            dgv_Shipments.SelectionChanged += Dgv_Shipments_SelectionChanged;

            btnResetEvaluation.Click -= BtnResetEvaluation_Click;
            btnResetEvaluation.Click += BtnResetEvaluation_Click;

            btnCancelShipment.Click -= BtnCancelShipment_Click;
            btnCancelShipment.Click += BtnCancelShipment_Click;

            btnRestoreShipment.Click -= BtnRestoreShipment_Click;
            btnRestoreShipment.Click += BtnRestoreShipment_Click;

            btnClose.Click -= (s, ev) => this.Close();
            btnClose.Click += (s, ev) => this.Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F5 && !_isBusy)
            {
                _ = ReloadShipmentsAsync();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        #region التحميل والعرض والتنسيق البصري

        private bool IsArchiveViewSelected => cmbViewMode != null && cmbViewMode.SelectedIndex == 1;

        private async void FilterChanged_Handler(object sender, EventArgs e)
        {
            if (_isBusy) return;
            await ReloadShipmentsAsync();
        }

        private async void BtnRefresh_Click(object sender, EventArgs e)
        {
            if (_isBusy) return;
            await ReloadShipmentsAsync();
        }

        private async void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !_isBusy)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                await ReloadShipmentsAsync();
            }
        }

        private async Task ReloadShipmentsAsync()
        {
            if (_isBusy) return;

            _isBusy = true;
            SetUiBusy(true);
            try
            {
                _selectedShipment = null;
                dgv_Lines.DataSource = null;

                _currentShipments = await _helperRepo.GetShipmentsAsync(
                    archivedOnly: IsArchiveViewSelected,
                    searchText: txtSearch?.Text?.Trim() ?? string.Empty);

                dgv_Shipments.DataSource = null;
                dgv_Shipments.DataSource = _currentShipments;
                FormatShipmentsGrid();
                ApplyShipmentsRowColors();

                lblShipmentsHeader.Text = IsArchiveViewSelected
                    ? $"أرشيف الحمولات الملغاة ({_currentShipments.Count}):"
                    : $"قائمة الحمولات النشطة ({_currentShipments.Count}):";

                if (_currentShipments.Count > 0 && dgv_Shipments.Rows.Count > 0)
                {
                    dgv_Shipments.Rows[0].Selected = true;
                    await LoadSelectedShipmentLinesAsync(_currentShipments[0]);
                }
                else
                {
                    UpdateActionButtonsState(null);
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_ShipmentHelperEngine.ReloadShipmentsAsync");
                MessageBox.Show($"تعذّر تحميل قائمة الحمولات: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isBusy = false;
                SetUiBusy(false);
                UpdateActionButtonsState(_selectedShipment);
            }
        }

        private async void Dgv_Shipments_SelectionChanged(object sender, EventArgs e)
        {
            if (_isBusy || dgv_Shipments.CurrentRow == null) return;

            if (dgv_Shipments.CurrentRow.DataBoundItem is ShipmentHelperSummaryDto item)
            {
                if (_selectedShipment != null && _selectedShipment.Shipment_ID == item.Shipment_ID)
                    return;

                await LoadSelectedShipmentLinesAsync(item);
            }
        }

        private async Task LoadSelectedShipmentLinesAsync(ShipmentHelperSummaryDto shipment)
        {
            _selectedShipment = shipment;
            UpdateActionButtonsState(shipment);

            if (shipment == null)
            {
                dgv_Lines.DataSource = null;
                return;
            }

            try
            {
                List<ShipmentHelperLineDto> lines = await _helperRepo.GetShipmentLinesAsync(shipment.Shipment_ID);
                dgv_Lines.DataSource = null;
                dgv_Lines.DataSource = lines;
                FormatLinesGrid();
                ApplyLinesRowColors();

                lblLinesHeader.Text = $"سطور الحمولة رقم [{shipment.Shipment_Code}] — عدد السطور ({lines.Count}):";
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_ShipmentHelperEngine.LoadSelectedShipmentLinesAsync");
            }
        }

        private void FormatShipmentsGrid()
        {
            if (dgv_Shipments == null || dgv_Shipments.Columns.Count == 0) return;

            string numFmt = SystemConstants.Formatting.DefaultCurrencyFormat;

            ConfigureColumn(dgv_Shipments, "Shipment_ID", "المعرف", 70, center: true);
            ConfigureColumn(dgv_Shipments, "Shipment_Code", "رقم الحمولة", 105, center: true);
            ConfigureColumn(dgv_Shipments, "Receipt_Date", "التاريخ", 100, center: true, format: "yyyy/MM/dd");
            ConfigureColumn(dgv_Shipments, "Driver_Name", "اسم السائق", 160);
            ConfigureColumn(dgv_Shipments, "Vehicle_Number", "رقم اللوحة", 105, center: true);
            ConfigureColumn(dgv_Shipments, "Status_Name_Ar", "حالة الحمولة", 150, center: true);
            ConfigureColumn(dgv_Shipments, "Total_Estimated_Value", "الإجمالي التقديري", 125, center: true, format: numFmt);
            ConfigureColumn(dgv_Shipments, "Total_Actual_Value", "الإجمالي الفعلي", 125, center: true, format: numFmt);
            ConfigureColumn(dgv_Shipments, "Total_Lines", "السطور", 65, center: true);
            ConfigureColumn(dgv_Shipments, "Evaluated_Lines", "المُقيّم", 65, center: true);
            ConfigureColumn(dgv_Shipments, "Invoiced_Lines", "المفوتر", 65, center: true);
            ConfigureColumn(dgv_Shipments, "Updated_By_Name", "آخر مستخدم", 130);
            ConfigureColumn(dgv_Shipments, "Updated_At", "آخر تحديث", 135, center: true, format: "yyyy/MM/dd HH:mm");
            ConfigureColumn(dgv_Shipments, "Last_Audit_Note", "آخر ملاحظة / سبب رقابي", 240);
        }

        private void FormatLinesGrid()
        {
            if (dgv_Lines == null || dgv_Lines.Columns.Count == 0) return;

            string numFmt = SystemConstants.Formatting.DefaultCurrencyFormat;

            ConfigureColumn(dgv_Lines, "Detail_ID", "رقم السطر", 75, center: true);
            ConfigureColumn(dgv_Lines, "Farmer_Name", "المزارع", 165);
            ConfigureColumn(dgv_Lines, "Item_Name", "الصنف", 130);
            ConfigureColumn(dgv_Lines, "Unit_Name", "الوحدة", 90, center: true);
            ConfigureColumn(dgv_Lines, "Quantity", "الكمية", 85, center: true, format: numFmt);
            ConfigureColumn(dgv_Lines, "Estimated_Discount", "خصم تقديري", 95, center: true, format: numFmt);
            ConfigureColumn(dgv_Lines, "Estimated_Price", "السعر التقديري", 105, center: true, format: numFmt);
            ConfigureColumn(dgv_Lines, "Estimated_Total", "الإجمالي التقديري", 115, center: true, format: numFmt);
            ConfigureColumn(dgv_Lines, "Actual_Price", "السعر الفعلي", 105, center: true, format: numFmt);
            ConfigureColumn(dgv_Lines, "Discount_Numeric", "خصم فعلي", 90, center: true, format: numFmt);
            ConfigureColumn(dgv_Lines, "Agency_Discount_Amount", "الوكالة", 95, center: true, format: numFmt);
            ConfigureColumn(dgv_Lines, "Zakat_Amount", "الزكاة", 90, center: true, format: numFmt);
            ConfigureColumn(dgv_Lines, "Net_Amount", "الصافي", 110, center: true, format: numFmt);
            ConfigureColumn(dgv_Lines, "Invoice_Status_Text", "وضع السطر", 90, center: true);
            ConfigureColumn(dgv_Lines, "Notes", "ملاحظات", 160);
        }

        private static void ConfigureColumn(
            DataGridView grid, string colName, string header, int width,
            bool center = false, string format = null)
        {
            if (!grid.Columns.Contains(colName)) return;
            var col = grid.Columns[colName];
            col.HeaderText = header;
            col.Width = width;
            col.DefaultCellStyle.Alignment = center
                ? DataGridViewContentAlignment.MiddleCenter
                : DataGridViewContentAlignment.MiddleRight;
            if (!string.IsNullOrEmpty(format))
                col.DefaultCellStyle.Format = format;
        }

        private void ApplyShipmentsRowColors()
        {
            foreach (DataGridViewRow row in dgv_Shipments.Rows)
            {
                if (!(row.DataBoundItem is ShipmentHelperSummaryDto item)) continue;

                if (item.Is_Deleted)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(127, 29, 29);
                }
                else if (item.Invoiced_Lines > 0)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(220, 247, 229);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(20, 83, 45);
                }
                else if (item.Evaluated_Lines > 0 || item.Total_Actual_Value > 0m)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(224, 242, 254);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(12, 74, 110);
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(254, 249, 195);
                    row.DefaultCellStyle.ForeColor = SystemColors.ControlText;
                }
            }
        }

        private void ApplyLinesRowColors()
        {
            foreach (DataGridViewRow row in dgv_Lines.Rows)
            {
                if (!(row.DataBoundItem is ShipmentHelperLineDto line)) continue;

                if (line.Is_Invoiced_To_Farmer)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(220, 247, 229);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(20, 83, 45);
                }
                else if (line.Actual_Price > 0m || line.Net_Amount > 0m)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(224, 242, 254);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(12, 74, 110);
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.White;
                    row.DefaultCellStyle.ForeColor = SystemColors.ControlText;
                }
            }
        }

        private void UpdateActionButtonsState(ShipmentHelperSummaryDto item)
        {
            if (item == null)
            {
                lblSelectedInfo.Text = "لم يتم تحديد حمولة بعد.";
                btnResetEvaluation.Enabled = false;
                btnCancelShipment.Enabled = false;
                btnRestoreShipment.Enabled = false;
                return;
            }

            string eligibilityText;
            if (item.Is_Deleted)
                eligibilityText = "مؤرشفة/ملغاة — متاحة للاستعادة.";
            else if (item.Invoiced_Lines > 0)
                eligibilityText = "مفوترة (جزئياً أو كلياً) — محظور الإلغاء وفك التقييم؛ اعكس فواتير المزارعين أولاً.";
            else if (item.CanResetEvaluation)
                eligibilityText = "مُقيّمة فعلياً — الإلغاء محظور؛ متاح «فك التقييم الفعلي» فقط.";
            else if (item.CanCancel)
                eligibilityText = "تقديرية ولم تُقيّم بعد — متاح «إلغاء / أرشفة الحمولة».";
            else
                eligibilityText = "لا توجد إجراءات متاحة حالياً.";

            lblSelectedInfo.Text = $"الحمولة المحددة: [{item.Shipment_Code}] — السائق: {item.Driver_Name}  |  الوضع الرقابي: {eligibilityText}";

            btnResetEvaluation.Enabled = !_isBusy && item.CanResetEvaluation;
            btnCancelShipment.Enabled = !_isBusy && item.CanCancel;
            btnRestoreShipment.Enabled = !_isBusy && item.CanRestore;
        }

        private void SetUiBusy(bool busy)
        {
            this.UseWaitCursor = busy;
            cmbViewMode.Enabled = !busy;
            txtSearch.Enabled = !busy;
            btnRefresh.Enabled = !busy;
            if (busy)
            {
                btnResetEvaluation.Enabled = false;
                btnCancelShipment.Enabled = false;
                btnRestoreShipment.Enabled = false;
            }
        }

        #endregion

        #region تنفيذ الإجراءات الرقابية الثلاثة بالتأكيد المزدوج

        private bool ValidateReasonInput(out string reason)
        {
            reason = txtReason?.Text?.Trim() ?? string.Empty;
            if (reason.Length < ShipmentHelperRepository.MinReasonLength)
            {
                MessageBox.Show(
                    $"السبب الإجباري مطلوب للتوثيق في سجل التدقيق (لا يقل عن {ShipmentHelperRepository.MinReasonLength} أحرف).",
                    "السبب إجباري",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtReason?.Focus();
                return false;
            }
            return true;
        }

        private ShipmentHelperActionRequest BuildRequest(ShipmentHelperSummaryDto item, string reason)
        {
            return new ShipmentHelperActionRequest
            {
                ShipmentId = item.Shipment_ID,
                Reason = reason,
                UserId = GetEffectiveUserId(),
                UserName = !string.IsNullOrWhiteSpace(CurrentUserFullName)
                    ? CurrentUserFullName
                    : (SystemConstants.CurrentUser?.Username ?? "System"),
                FormInstanceId = _helperInstanceId,
                ExpectedRowVersion = item.RowVersion
            };
        }

        private async void BtnCancelShipment_Click(object sender, EventArgs e)
        {
            if (_isBusy || _selectedShipment == null || !_selectedShipment.CanCancel) return;

            if (!ValidateReasonInput(out string reason)) return;

            if (!PromptShipmentCodeConfirmation(
                title: "تأكيد مزدوج — إلغاء وأرشفة حمولة تقديرية",
                warningMessage: $"أنت على وشك إلغاء وأرشفة الحمولة التقديرية رقم [{_selectedShipment.Shipment_Code}] (السائق: {_selectedShipment.Driver_Name}).\n" +
                                $"ستختفي من شاشات التشغيل اليومي وتُنقل إلى الأرشيف مع إمكانية استعادتها لاحقاً.\n\n" +
                                $"للمتابعة، اكتب رقم الحمولة ({_selectedShipment.Shipment_Code}) في المربع أدناه:",
                expectedCode: _selectedShipment.Shipment_Code))
            {
                return;
            }

            await ExecuteHelperActionAsync(
                () => _helperRepo.CancelShipmentAsync(BuildRequest(_selectedShipment, reason)));
        }

        private async void BtnResetEvaluation_Click(object sender, EventArgs e)
        {
            if (_isBusy || _selectedShipment == null || !_selectedShipment.CanResetEvaluation) return;

            if (!ValidateReasonInput(out string reason)) return;

            if (!PromptShipmentCodeConfirmation(
                title: "تأكيد مزدوج — فك التقييم الفعلي للحمولة",
                warningMessage: $"أنت على وشك فك التقييم الفعلي للحمولة رقم [{_selectedShipment.Shipment_Code}] وتصفير أسعارها وخصوماتها الفعلية لإعادتها إلى حالة (تقديري).\n" +
                                $"سيتم حفظ لقطة كاملة بالتقييم السابق في سجل التدقيق (System_Audit_Log).\n\n" +
                                $"للمتابعة، اكتب رقم الحمولة ({_selectedShipment.Shipment_Code}) في المربع أدناه:",
                expectedCode: _selectedShipment.Shipment_Code))
            {
                return;
            }

            await ExecuteHelperActionAsync(
                () => _helperRepo.ResetEvaluationAsync(BuildRequest(_selectedShipment, reason)));
        }

        private async void BtnRestoreShipment_Click(object sender, EventArgs e)
        {
            if (_isBusy || _selectedShipment == null || !_selectedShipment.CanRestore) return;

            if (!ValidateReasonInput(out string reason)) return;

            DialogResult confirm = MessageBox.Show(
                $"هل أنت متأكد من استعادة الحمولة رقم [{_selectedShipment.Shipment_Code}] من الأرشيف وإعادتها للتشغيل الفعلي؟",
                "تأكيد الاستعادة",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (confirm != DialogResult.Yes) return;

            await ExecuteHelperActionAsync(
                () => _helperRepo.RestoreCancelledShipmentAsync(BuildRequest(_selectedShipment, reason)));
        }

        private async Task ExecuteHelperActionAsync(Func<Task<ShipmentHelperActionResult>> action)
        {
            _isBusy = true;
            SetUiBusy(true);
            try
            {
                ShipmentHelperActionResult result = await action();
                if (result.Success)
                {
                    txtReason.Clear();
                    MessageBox.Show(result.Message, "المحرك المساعد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _isBusy = false;
                    await ReloadShipmentsAsync();
                }
                else
                {
                    MessageBox.Show(result.Message, "منع رقابي — المحرك المساعد", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_ShipmentHelperEngine.ExecuteHelperActionAsync");
                MessageBox.Show($"حدث خطأ غير متوقع أثناء تنفيذ الإجراء: {ex.Message}", "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isBusy = false;
                SetUiBusy(false);
                UpdateActionButtonsState(_selectedShipment);
            }
        }

        /// <summary>
        /// نافذة التأكيد المزدوج بإلزام المستخدم بكتابة رقم الحمولة يدوياً قبل تنفيذ الإجراء الحساس
        /// </summary>
        private bool PromptShipmentCodeConfirmation(string title, string warningMessage, string expectedCode)
        {
            using (var dlg = new Form
            {
                Text = title,
                Width = 520,
                Height = 270,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                RightToLeft = RightToLeft.Yes,
                RightToLeftLayout = true
            })
            {
                var lblMsg = new Label
                {
                    Text = warningMessage,
                    Location = new Point(16, 16),
                    Size = new Size(470, 115),
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = Color.DarkRed
                };

                var txtConfirm = new TextBox
                {
                    Location = new Point(16, 138),
                    Size = new Size(470, 30),
                    Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                    TextAlign = HorizontalAlignment.Center
                };

                var btnOk = new Button
                {
                    Text = "تأكيد التنفيذ",
                    Location = new Point(16, 182),
                    Size = new Size(140, 36),
                    BackColor = Color.FromArgb(192, 57, 43),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    Enabled = false
                };

                var btnCancel = new Button
                {
                    Text = "إلغاء الأمر",
                    Location = new Point(166, 182),
                    Size = new Size(120, 36),
                    DialogResult = DialogResult.Cancel,
                    Font = new Font("Segoe UI", 9.5F)
                };

                txtConfirm.TextChanged += (s, ev) =>
                {
                    btnOk.Enabled = string.Equals(txtConfirm.Text.Trim(), expectedCode.Trim(), StringComparison.OrdinalIgnoreCase);
                };

                btnOk.Click += (s, ev) =>
                {
                    dlg.DialogResult = DialogResult.OK;
                    dlg.Close();
                };

                dlg.Controls.Add(lblMsg);
                dlg.Controls.Add(txtConfirm);
                dlg.Controls.Add(btnOk);
                dlg.Controls.Add(btnCancel);
                dlg.CancelButton = btnCancel;

                return dlg.ShowDialog(this) == DialogResult.OK;
            }
        }

        #endregion
    }
}