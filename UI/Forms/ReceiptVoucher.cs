using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data;
using AlRowad_ERP.HelpForms;
using AlRowad_ERP.Models;
using AlRowad_ERP.Reports.Form;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.Forms
{
    public partial class ReceiptVoucher : BaseEntryForm
    {
        private const int ReceiptDocTypeId = 1;
        private const string ReceiptDocTypeTitle = "سند قبض";

        private bool isHandlingCurrencyChange = false;
        private int currentVoucherId = 0;
        private bool isUpdatingRadioBoxes = false;
        private byte[] _currentRowVersion;
        private CashVoucherHeader _originalVoucherSnapshot;
        private CashVoucherHeader _lastSavedVoucher;

        private EventHandler _boxAccChangedHandler;
        private EventHandler _curIdChangedHandler;
        private CancelEventHandler _boxAccValidatingHandler;

        public ReceiptVoucher()
        {
            InitializeComponent();
            this.Load += ReceiptVoucher_Load;
            PrimaryIdFieldName = "voucher_NoTextBox";
            this.MainTableName = "Cash_Vouchers";
        }

        private async void ReceiptVoucher_Load(object sender, EventArgs e)
        {
            try
            {
                if (grid_Details != null)
                {
                    grid_Details.DataError -= DataGridView1_DataError;
                    grid_Details.DataError += DataGridView1_DataError;
                    grid_Details.CellDoubleClick -= grid_Details_CellDoubleClick;
                    grid_Details.CellDoubleClick += grid_Details_CellDoubleClick;
                    grid_Details.RowsRemoved -= grid_Details_RowsRemoved;
                    grid_Details.RowsRemoved += grid_Details_RowsRemoved;
                    grid_Details.EditingControlShowing -= grid_Details_EditingControlShowing;
                    grid_Details.EditingControlShowing += grid_Details_EditingControlShowing;
                    grid_Details.CellValueChanged -= grid_Details_CellValueChanged;
                    grid_Details.CellValueChanged += grid_Details_CellValueChanged;
                    grid_Details.CellEndEdit -= grid_Details_CellEndEdit;
                    grid_Details.CellEndEdit += grid_Details_CellEndEdit;
                    grid_Details.CellValidating -= grid_Details_CellValidating;
                    grid_Details.CellValidating += grid_Details_CellValidating;
                    grid_Details.CurrentCellDirtyStateChanged -= grid_Details_CurrentCellDirtyStateChanged;
                    grid_Details.CurrentCellDirtyStateChanged += grid_Details_CurrentCellDirtyStateChanged;
                    AttachContextMenuToGrid(grid_Details);
                }

                if (rbtnCash != null)
                {
                    rbtnCash.CheckedChanged += async (s, ev) =>
                    {
                        try { await rbtnCash_CheckedChangedAsync(s, ev); }
                        catch (Exception ex) { GlobalExceptionHandler.LogError(ex, "ReceiptVoucher.rbtnCash_CheckedChanged"); }
                    };
                }

                if (rbtnBank != null)
                {
                    rbtnBank.CheckedChanged += async (s, ev) =>
                    {
                        try { await rbtnBank_CheckedChangedAsync(s, ev); }
                        catch (Exception ex) { GlobalExceptionHandler.LogError(ex, "ReceiptVoucher.rbtnBank_CheckedChanged"); }
                    };
                }

                await SetupControlsAsync();
                await SetupCurrencyGridColumnAsync();
                AttachHeaderEvents();

                if (amountTextBox != null)
                {
                    amountTextBox.TextChanged -= amountTextBox_TextChanged;
                    amountTextBox.TextChanged += amountTextBox_TextChanged;
                }

                if (amount_ForeignTextBox != null)
                {
                    amount_ForeignTextBox.TextChanged -= amount_ForeignTextBox_TextChanged;
                    amount_ForeignTextBox.TextChanged += amount_ForeignTextBox_TextChanged;
                }

                ChangeFormMode(FormMode.View);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ReceiptVoucher_Load");
            }
        }

        #region التجاوب مع أحداث الشاشة الأب (BaseEntryForm)
        protected override void OnGridRowDeleted(DataGridView grid)
        {
            if (grid == grid_Details) CalculateGridTotals();
        }

        protected override async void RefreshData()
        {
            try
            {
                if (currentVoucherId > 0) await LoadVoucherDataAsync(currentVoucherId);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ReceiptVoucher.RefreshData");
                MessageBox.Show("تعذّر تحديث بيانات السند من قاعدة البيانات: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        #endregion

        #region إعدادات الشاشة الأساسية (Async)
        private void RestoreDocTypeSelection()
        {
            if (doc_Type_IDComboBox != null && doc_Type_IDComboBox.DataSource != null)
            {
                doc_Type_IDComboBox.SelectedValue = ReceiptDocTypeId;
                doc_Type_IDComboBox.Enabled = false;
            }
        }

        private async Task SetupControlsAsync()
        {
            if (voucher_DateDateTimePicker != null) voucher_DateDateTimePicker.DateValue = DateTime.Now;
            if (exchange_RateTextBox != null) exchange_RateTextBox.Text = "1.0000";
            if (amount_ForeignTextBox != null) amount_ForeignTextBox.Text = "0.00";

            if (grid_Details != null)
            {
                grid_Details.AutoGenerateColumns = false;
                UIHelper.FormatGridColumns(grid_Details, NumericCategory.AccountingAmount, "Amount_Credit", "Amount_Foreign");
                UIHelper.FormatGridColumn(grid_Details, "Exchange_Rate", NumericCategory.ExchangeRate);
            }

            if (rbtnCash != null)
            {
                isUpdatingRadioBoxes = true;
                rbtnCash.Checked = true;
                if (rbtnBank != null) rbtnBank.Checked = false;
                isUpdatingRadioBoxes = false;
            }

            await LoadBoxAccountsAsync(false);

            if (doc_Type_IDComboBox != null)
            {
                doc_Type_IDComboBox.DataSource = await DatabaseHelper.GetTableAsync(
                    "SELECT Doc_Type_ID, Doc_Name FROM Doc_Types WHERE Doc_Type_ID = @DocTypeID",
                    new[] { new SqlParameter("@DocTypeID", ReceiptDocTypeId) });
                doc_Type_IDComboBox.DisplayMember = "Doc_Name";
                doc_Type_IDComboBox.ValueMember = "Doc_Type_ID";
                RestoreDocTypeSelection();
            }
        }

        private async Task SetupCurrencyGridColumnAsync()
        {
            if (grid_Details == null || !grid_Details.Columns.Contains("Cur_ID")) return;

            DataTable dtCurrencies = await DatabaseHelper.GetTableAsync("SELECT Cur_ID, Cur_Name FROM Currencies");
            if (grid_Details.Columns["Cur_ID"] is DataGridViewComboBoxColumn col)
            {
                col.DataSource = dtCurrencies;
                col.DisplayMember = "Cur_Name";
                col.ValueMember = "Cur_ID";
            }
        }

        private void AttachHeaderEvents()
        {
            DetachHeaderEvents();

            _boxAccChangedHandler = async (s, e) =>
            {
                try { await box_Acc_IDComboBox_SelectedIndexChangedAsync(s, e); }
                catch (Exception ex) { GlobalExceptionHandler.LogError(ex, "ReceiptVoucher.box_Acc_IDComboBox_SelectedIndexChanged"); }
            };
            _curIdChangedHandler = cur_IDComboBox_SelectedIndexChanged;
            _boxAccValidatingHandler = Box_Acc_IDComboBox_Validating;

            if (box_Acc_IDComboBox != null)
            {
                box_Acc_IDComboBox.SelectedIndexChanged += _boxAccChangedHandler;
                box_Acc_IDComboBox.Validating += _boxAccValidatingHandler;
            }

            if (cur_IDComboBox != null)
                cur_IDComboBox.SelectedIndexChanged += _curIdChangedHandler;
        }

        private void DetachHeaderEvents()
        {
            if (box_Acc_IDComboBox != null)
            {
                if (_boxAccChangedHandler != null) box_Acc_IDComboBox.SelectedIndexChanged -= _boxAccChangedHandler;
                if (_boxAccValidatingHandler != null) box_Acc_IDComboBox.Validating -= _boxAccValidatingHandler;
            }

            if (cur_IDComboBox != null && _curIdChangedHandler != null)
                cur_IDComboBox.SelectedIndexChanged -= _curIdChangedHandler;
        }
        #endregion

        #region محرك إدارة الحالات الخاص بالشاشة
        protected override void LockControls(Control parent, bool isReadOnly)
        {
            base.LockControls(parent, isReadOnly);

            bool isLocked = isReadOnly || (this.CurrentDocumentStatus == DocumentStatus.Posted);

            if (grid_Details != null)
            {
                grid_Details.Enabled = true;
                grid_Details.ReadOnly = isLocked;
                grid_Details.AllowUserToAddRows = !isLocked;
                grid_Details.AllowUserToDeleteRows = !isLocked;

                if (grid_Details.Columns.Contains("Acc_Name"))
                    grid_Details.Columns["Acc_Name"].ReadOnly = true;

                if (!isLocked)
                {
                    var foreignCol = grid_Details.Columns["Amount_Foreign"];
                    var rateCol = grid_Details.Columns["Exchange_Rate"];

                    if (foreignCol != null && rateCol != null)
                    {
                        foreach (DataGridViewRow row in grid_Details.Rows)
                        {
                            if (row.IsNewRow) continue;
                            decimal.TryParse(row.Cells[rateCol.Index].Value?.ToString(), out decimal rate);
                            bool isLocalRow = (rate <= 0 || rate == 1.0000m);

                            row.Cells[foreignCol.Index].ReadOnly = isLocalRow;
                            row.Cells[foreignCol.Index].Style.BackColor = isLocalRow ? Color.LightGray : Color.White;
                            row.Cells[rateCol.Index].ReadOnly = isLocalRow;
                            row.Cells[rateCol.Index].Style.BackColor = isLocalRow ? Color.LightGray : Color.White;
                        }
                    }
                }
            }

            if (voucher_NoTextBox != null) voucher_NoTextBox.ReadOnly = true;
            if (exchange_RateTextBox != null) exchange_RateTextBox.ReadOnly = true;
            if (is_PostedCheckBox != null) is_PostedCheckBox.Enabled = false;
            if (doc_Type_IDComboBox != null) doc_Type_IDComboBox.Enabled = false;

            if (rbtnCash != null) rbtnCash.Enabled = !isLocked;
            if (rbtnBank != null) rbtnBank.Enabled = !isLocked;

            if (box_Acc_IDComboBox != null) box_Acc_IDComboBox.Enabled = !isLocked;
            if (cur_IDComboBox != null) cur_IDComboBox.Enabled = !isLocked;
            if (notesTextBox != null) notesTextBox.ReadOnly = isLocked;

            decimal.TryParse(exchange_RateTextBox?.Text, out decimal headerRate);
            bool isForeignHeader = headerRate > 0 && headerRate != 1.0000m;

            if (amountTextBox != null) amountTextBox.ReadOnly = isLocked || isForeignHeader;
            if (amount_ForeignTextBox != null)
            {
                amount_ForeignTextBox.Enabled = !isLocked && isForeignHeader;
                amount_ForeignTextBox.ReadOnly = isLocked || !isForeignHeader;
            }
        }
        #endregion

        #region إدارة أزرار الراديو والصندوق/البنك (Async)
        private async Task LoadBoxAccountsAsync(bool isBank)
        {
            if (box_Acc_IDComboBox == null) return;

            string filterPrefix = isBank ? "110102%" : "110101%";
            string query = "SELECT Acc_ID, Acc_Name FROM Accounts WHERE Acc_ID LIKE @Prefix";

            box_Acc_IDComboBox.DataSource = await DatabaseHelper.GetTableAsync(query, new[] { new SqlParameter("@Prefix", filterPrefix) });
            box_Acc_IDComboBox.DisplayMember = "Acc_Name";
            box_Acc_IDComboBox.ValueMember = "Acc_ID";
            box_Acc_IDComboBox.SelectedIndex = -1;
        }

        private async Task rbtnCash_CheckedChangedAsync(object sender, EventArgs e)
        {
            if (isUpdatingRadioBoxes || rbtnCash == null || rbtnBank == null) return;

            if (rbtnCash.Checked)
            {
                isUpdatingRadioBoxes = true;
                rbtnBank.Checked = false;
                isUpdatingRadioBoxes = false;

                await LoadBoxAccountsAsync(false);
                if (box_Acc_IDComboBox != null) box_Acc_IDComboBox.SelectedIndex = -1;
                if (cur_IDComboBox != null) cur_IDComboBox.DataSource = null;
            }
            else if (!rbtnBank.Checked)
            {
                isUpdatingRadioBoxes = true;
                rbtnCash.Checked = true;
                isUpdatingRadioBoxes = false;
            }
        }

        private async Task rbtnBank_CheckedChangedAsync(object sender, EventArgs e)
        {
            if (isUpdatingRadioBoxes || rbtnCash == null || rbtnBank == null) return;

            if (rbtnBank.Checked)
            {
                isUpdatingRadioBoxes = true;
                rbtnCash.Checked = false;
                isUpdatingRadioBoxes = false;

                await LoadBoxAccountsAsync(true);
                if (box_Acc_IDComboBox != null) box_Acc_IDComboBox.SelectedIndex = -1;
                if (cur_IDComboBox != null) cur_IDComboBox.DataSource = null;
            }
            else if (!rbtnCash.Checked)
            {
                isUpdatingRadioBoxes = true;
                rbtnBank.Checked = true;
                isUpdatingRadioBoxes = false;
            }
        }
        #endregion

        #region الفحص المشترك لعملة حساب الرأس والتفاعل اللحظي
        private bool ValidateHeaderCurrency()
        {
            if (box_Acc_IDComboBox?.SelectedValue == null || box_Acc_IDComboBox.SelectedValue is DataRowView ||
                cur_IDComboBox?.SelectedValue == null || cur_IDComboBox.SelectedValue is DataRowView)
                return true;

            string accId = box_Acc_IDComboBox.SelectedValue.ToString();
            int curId = Convert.ToInt32(cur_IDComboBox.SelectedValue);
            var status = CurrencyHelper.CheckCurrencyTransactionStatus(accId, curId);

            if (!status.IsGloballyActive || status.IsAccountFrozen || status.IsParentFrozen)
            {
                string msg = !status.IsGloballyActive
                    ? "إدارة النظام أوقفت التعامل مع هذه العملة سيادياً.\nلا يمكن إصدار حركات جديدة بها."
                    : status.IsParentFrozen
                        ? "عذراً! هذه العملة مجمدة إدارياً من الحساب الأب، لذلك تم إيقاف التعامل بها لجميع الحسابات الفرعية."
                        : "عذراً! العملة المختارة مجمدة لهذا الحساب (الصندوق/البنك) ولا يمكن عمل حركات عليها.";

                MessageBox.Show(msg, "تجميد إداري / سيادي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            return true;
        }

        private void Box_Acc_IDComboBox_Validating(object sender, CancelEventArgs e)
        {
            if (CurrentMode == FormMode.View || CurrentMode == FormMode.RecordSelected) return;

            if (!ValidateHeaderCurrency())
            {
                e.Cancel = true;
                if (box_Acc_IDComboBox != null) box_Acc_IDComboBox.SelectedIndex = -1;
            }
        }

        private async Task box_Acc_IDComboBox_SelectedIndexChangedAsync(object sender, EventArgs e)
        {
            if (box_Acc_IDComboBox?.SelectedValue == null || box_Acc_IDComboBox.SelectedValue is DataRowView)
            {
                if (cur_IDComboBox != null) cur_IDComboBox.DataSource = null;
                return;
            }

            await LoadHeaderAccountCurrenciesAsync(box_Acc_IDComboBox.SelectedValue.ToString());
        }

        private void cur_IDComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            TriggerCurrencyChangeUpdate();
        }

        private async Task LoadHeaderAccountCurrenciesAsync(string accId, bool triggerUpdate = true, int? historicalCurId = null)
        {
            if (cur_IDComboBox == null) return;

            try
            {
                string curQuery = @"
                    SELECT C.Cur_ID, C.Cur_Name, CAST(ISNULL(AAC.Is_Default, 0) AS BIT) AS Is_Default
                    FROM Currencies C
                    INNER JOIN Account_Allowed_Currencies AAC ON C.Cur_ID = AAC.Cur_ID
                    WHERE AAC.Acc_ID = @AccID
                      AND (@HistoricalCurID IS NOT NULL OR C.Is_Active = 1)
                    UNION
                    SELECT C.Cur_ID, C.Cur_Name, CAST(0 AS BIT) AS Is_Default
                    FROM Currencies C
                    WHERE @HistoricalCurID IS NOT NULL
                      AND C.Cur_ID = @HistoricalCurID
                      AND NOT EXISTS (
                          SELECT 1 FROM Account_Allowed_Currencies AAC
                          WHERE AAC.Acc_ID = @AccID AND AAC.Cur_ID = C.Cur_ID
                      )";

                SqlParameter[] pars = {
                    new SqlParameter("@AccID", accId),
                    new SqlParameter("@HistoricalCurID", SqlDbType.Int)
                    {
                        Value = historicalCurId.HasValue ? (object)historicalCurId.Value : DBNull.Value
                    }
                };

                DataTable dtAllowedCur = await DatabaseHelper.GetTableAsync(curQuery, pars);

                if (dtAllowedCur != null && dtAllowedCur.Rows.Count > 0)
                {
                    if (_curIdChangedHandler != null) cur_IDComboBox.SelectedIndexChanged -= _curIdChangedHandler;

                    cur_IDComboBox.DataSource = dtAllowedCur;
                    cur_IDComboBox.DisplayMember = "Cur_Name";
                    cur_IDComboBox.ValueMember = "Cur_ID";

                    if (triggerUpdate)
                    {
                        DataRow[] defaultRows = dtAllowedCur.Select("Is_Default = 1 OR Is_Default = 'True'");
                        int defaultCurId = defaultRows.Length > 0
                            ? Convert.ToInt32(defaultRows[0]["Cur_ID"])
                            : Convert.ToInt32(dtAllowedCur.Rows[0]["Cur_ID"]);

                        cur_IDComboBox.SelectedValue = defaultCurId;
                        if (_curIdChangedHandler != null) cur_IDComboBox.SelectedIndexChanged += _curIdChangedHandler;
                        TriggerCurrencyChangeUpdate();
                    }
                }
                else
                {
                    if (triggerUpdate)
                        MessageBox.Show("لا توجد عملات مرتبطة بهذا الصندوق/البنك في الدليل المحاسبي!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    cur_IDComboBox.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء جلب عملات الصندوق/البنك: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TriggerCurrencyChangeUpdate()
        {
            if (CurrentMode == FormMode.View || CurrentMode == FormMode.RecordSelected) return;
            if (cur_IDComboBox?.SelectedValue == null || cur_IDComboBox.SelectedValue is DataRowView) return;

            if (!ValidateHeaderCurrency())
            {
                cur_IDComboBox.SelectedIndex = -1;
                if (exchange_RateTextBox != null) exchange_RateTextBox.Text = "0.0000";
                return;
            }

            try
            {
                int curId = Convert.ToInt32(cur_IDComboBox.SelectedValue);
                decimal rate = CurrencyHelper.GetExchangeRate(curId);

                if (exchange_RateTextBox != null) exchange_RateTextBox.Text = rate.ToString("F4");

                bool canEditNow = (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit);

                if (rate == 1.0000m)
                {
                    if (amount_ForeignTextBox != null)
                    {
                        amount_ForeignTextBox.Enabled = false;
                        amount_ForeignTextBox.ReadOnly = true;
                        isHandlingCurrencyChange = true;
                        amount_ForeignTextBox.Text = "0.00";
                        isHandlingCurrencyChange = false;
                    }
                    if (canEditNow && amountTextBox != null) amountTextBox.ReadOnly = false;
                }
                else
                {
                    if (amount_ForeignTextBox != null)
                    {
                        amount_ForeignTextBox.Enabled = canEditNow;
                        amount_ForeignTextBox.ReadOnly = !canEditNow;
                    }
                    if (amountTextBox != null) amountTextBox.ReadOnly = true;

                    decimal.TryParse(amount_ForeignTextBox?.Text, out decimal foreignAmount);
                    if (amountTextBox != null)
                    {
                        isHandlingCurrencyChange = true;
                        amountTextBox.Text = foreignAmount > 0 ? (foreignAmount * rate).ToString("F2") : "0.00";
                        isHandlingCurrencyChange = false;
                        CalculateGridTotals();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحديث سعر الصرف: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isHandlingCurrencyChange = false;
            }
        }

        private void amount_ForeignTextBox_TextChanged(object sender, EventArgs e)
        {
            if (isHandlingCurrencyChange || CurrentMode == FormMode.View || CurrentMode == FormMode.RecordSelected || amount_ForeignTextBox == null || amountTextBox == null)
                return;

            decimal.TryParse(amount_ForeignTextBox.Text, out decimal foreignAmount);
            decimal.TryParse(exchange_RateTextBox?.Text, out decimal rate);

            isHandlingCurrencyChange = true;
            amountTextBox.Text = (foreignAmount * rate).ToString("F2");
            isHandlingCurrencyChange = false;
            CalculateGridTotals();
        }
        #endregion

        #region محرك الحساب اللحظي للإجماليات والتوازن
        private void CalculateGridTotals()
        {
            if (grid_Details == null) return;

            decimal totalCredit = 0;
            try
            {
                var creditCol = grid_Details.Columns["Amount_Credit"];
                if (creditCol == null) return;

                foreach (DataGridViewRow row in grid_Details.Rows)
                {
                    if (row.IsNewRow) continue;
                    decimal.TryParse(row.Cells[creditCol.Index].Value?.ToString(), out decimal rowCredit);
                    totalCredit += rowCredit;
                }

                if (total_grid != null) total_grid.Text = totalCredit.ToString("N2");

                decimal headerAmount = 0;
                if (amountTextBox != null) decimal.TryParse(amountTextBox.Text, out headerAmount);

                decimal difference = headerAmount - totalCredit;
                if (txt_Difference != null)
                {
                    txt_Difference.Text = difference.ToString("N2");
                    txt_Difference.ForeColor = difference == 0 ? Color.Green : Color.Red;
                }
            }
            catch { }
        }

        private void amountTextBox_TextChanged(object sender, EventArgs e) => CalculateGridTotals();
        private void grid_Details_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e) => CalculateGridTotals();
        #endregion

        #region معالجة خلايا الجريد والبحث المنسدل
        private void ClearGridRowData(DataGridViewRow row)
        {
            if (row == null || row.IsNewRow || grid_Details == null) return;

            try
            {
                isHandlingCurrencyChange = true;
                row.Cells["Acc_ID"].Value = DBNull.Value;
                row.Cells["Acc_Name"].Value = DBNull.Value;
                if (row.Cells["Cur_ID"] is DataGridViewComboBoxCell comboCell) comboCell.Value = DBNull.Value;
                row.Cells["Exchange_Rate"].Value = "0.0000";
                row.Cells["Amount_Foreign"].Value = "0.00";
                row.Cells["Amount_Credit"].Value = "0.00";
                تحديث_حالة_حقل_العملة_الأجنبية(row);
            }
            finally
            {
                isHandlingCurrencyChange = false;
            }
            CalculateGridTotals();
        }

        private async Task<bool> ApplyAccountToRowAsync(int rowIndex, string accId)
        {
            if (grid_Details == null || rowIndex < 0 || rowIndex >= grid_Details.Rows.Count) return false;

            try
            {
                DataTable dtAcc = await DatabaseHelper.GetTableAsync(
                    "SELECT Acc_ID, Acc_Name FROM Accounts WHERE Acc_ID = @AccID",
                    new[] { new SqlParameter("@AccID", accId) });

                if (dtAcc != null && dtAcc.Rows.Count > 0)
                {
                    var row = grid_Details.Rows[rowIndex];
                    string accName = dtAcc.Rows[0]["Acc_Name"]?.ToString() ?? accId;

                    string curQuery = @"SELECT C.Cur_ID, C.Cur_Name, AAC.Is_Default, AAC.Is_Active AS Account_Cur_Active
                                        FROM Currencies C 
                                        INNER JOIN Account_Allowed_Currencies AAC ON C.Cur_ID = AAC.Cur_ID 
                                        WHERE AAC.Acc_ID = @AccID AND C.Is_Active = 1";

                    DataTable dtAllowedCur = await DatabaseHelper.GetTableAsync(curQuery, new[] { new SqlParameter("@AccID", accId) });

                    if (dtAllowedCur != null && dtAllowedCur.Rows.Count > 0)
                    {
                        bool defaultCurFrozen = false;
                        string frozenMsg = string.Empty;

                        try
                        {
                            isHandlingCurrencyChange = true;
                            row.Cells["Acc_ID"].Value = dtAcc.Rows[0]["Acc_ID"];
                            row.Cells["Acc_Name"].Value = accName;

                            if (row.Cells["Cur_ID"] is DataGridViewComboBoxCell comboCell)
                            {
                                comboCell.DataSource = dtAllowedCur;
                                comboCell.DisplayMember = "Cur_Name";
                                comboCell.ValueMember = "Cur_ID";

                                DataRow[] defaultRows = dtAllowedCur.Select("Is_Default = 1 OR Is_Default = 'True'");
                                int defaultCurId = defaultRows.Length > 0
                                    ? Convert.ToInt32(defaultRows[0]["Cur_ID"])
                                    : Convert.ToInt32(dtAllowedCur.Rows[0]["Cur_ID"]);

                                var curStatus = CurrencyHelper.CheckCurrencyTransactionStatus(accId, defaultCurId);
                                if (!curStatus.IsGloballyActive || curStatus.IsAccountFrozen || curStatus.IsParentFrozen)
                                {
                                    defaultCurFrozen = true;
                                    frozenMsg = !curStatus.IsGloballyActive
                                        ? $"العملة الافتراضية للحساب [{accName}] موقوفة سيادياً؛ يرجى اختيار عملة نشطة أخرى."
                                        : curStatus.IsParentFrozen
                                            ? $"العملة الافتراضية مجمدة من الحساب الأب للحساب [{accName}]؛ يرجى اختيار عملة نشطة أخرى."
                                            : $"العملة الافتراضية مجمدة للحساب [{accName}] حالياً؛ يرجى اختيار عملة نشطة أخرى.";

                                    comboCell.Value = DBNull.Value;
                                    row.Cells["Exchange_Rate"].Value = "0.0000";
                                    row.Cells["Amount_Foreign"].Value = "0.00";
                                    row.Cells["Amount_Credit"].Value = "0.00";
                                }
                                else
                                {
                                    comboCell.Value = defaultCurId;
                                    row.Cells["Exchange_Rate"].Value = CurrencyHelper.GetExchangeRate(defaultCurId).ToString("F4");
                                }
                            }

                            تحديث_حالة_حقل_العملة_الأجنبية(row);
                        }
                        finally
                        {
                            isHandlingCurrencyChange = false;
                        }

                        CalculateGridTotals();
                        if (defaultCurFrozen)
                            MessageBox.Show(frozenMsg, "تجميد عملة افتراضية", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        return true;
                    }

                    MessageBox.Show("لا توجد عملات مرتبطة بهذا الحساب!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء جلب بيانات الحساب: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private async void OpenAccountSearch(int rowIndex, bool isCustomersOnly = false)
        {
            try
            {
                string query = isCustomersOnly
                    ? "SELECT Acc_ID, Acc_Name FROM Accounts WHERE Acc_Type = 2"
                    : "SELECT Acc_ID, Acc_Name FROM Accounts WHERE Acc_Type = 1";
                string formTitle = isCustomersOnly ? "بحث عن العملاء (F7)" : "بحث عن كافة الحسابات (F9)";

                using (var search = new UniversalSearchForm(formTitle, query))
                {
                    if (search.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(search.المعرف_المختار))
                        await ApplyAccountToRowAsync(rowIndex, search.المعرف_المختار);
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ReceiptVoucher.OpenAccountSearch");
                MessageBox.Show("خطأ في شاشة البحث: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void grid_Details_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (CurrentMode == FormMode.View || CurrentMode == FormMode.RecordSelected || grid_Details == null || e.RowIndex < 0)
                    return;

                if (grid_Details.Columns[e.ColumnIndex].Name == "Acc_ID")
                {
                    var row = grid_Details.Rows[e.RowIndex];
                    var cellValue = row.Cells["Acc_ID"].Value;

                    if (cellValue != null && !string.IsNullOrWhiteSpace(cellValue.ToString()))
                    {
                        bool success = await ApplyAccountToRowAsync(e.RowIndex, cellValue.ToString().Trim());
                        if (!success)
                        {
                            MessageBox.Show("رقم الحساب المدخل غير صحيح أو غير مسجل في الدليل المحاسبي.", "إدخال خاطئ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            ClearGridRowData(row);
                        }
                    }
                    else
                    {
                        ClearGridRowData(row);
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ReceiptVoucher.grid_Details_CellEndEdit");
                MessageBox.Show("خطأ أثناء التحقق من الحساب: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void تحديث_حالة_حقل_العملة_الأجنبية(DataGridViewRow row)
        {
            if (row == null || grid_Details == null) return;

            var foreignCol = grid_Details.Columns["Amount_Foreign"];
            var rateCol = grid_Details.Columns["Exchange_Rate"];
            if (foreignCol == null || rateCol == null) return;

            decimal.TryParse(row.Cells[rateCol.Index].Value?.ToString(), out decimal rate);

            if (rate <= 0 || rate == 1.0000m)
            {
                row.Cells[foreignCol.Index].ReadOnly = true;
                row.Cells[foreignCol.Index].Style.BackColor = Color.LightGray;
                row.Cells[foreignCol.Index].Value = "0.00";
                row.Cells[rateCol.Index].ReadOnly = true;
                row.Cells[rateCol.Index].Style.BackColor = Color.LightGray;
            }
            else
            {
                row.Cells[foreignCol.Index].ReadOnly = false;
                row.Cells[foreignCol.Index].Style.BackColor = Color.White;
                row.Cells[rateCol.Index].ReadOnly = false;
                row.Cells[rateCol.Index].Style.BackColor = Color.White;
            }
        }

        private void grid_Details_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || CurrentMode == FormMode.View || CurrentMode == FormMode.RecordSelected || isHandlingCurrencyChange || grid_Details == null)
                return;

            var row = grid_Details.Rows[e.RowIndex];
            if (grid_Details.Columns["Amount_Credit"] == null || grid_Details.Columns["Amount_Foreign"] == null ||
                grid_Details.Columns["Exchange_Rate"] == null || grid_Details.Columns["Cur_ID"] == null || grid_Details.Columns["Acc_Name"] == null)
                return;

            int colIdx = e.ColumnIndex;
            var creditCol = grid_Details.Columns["Amount_Credit"];
            var foreignCol = grid_Details.Columns["Amount_Foreign"];
            var rateCol = grid_Details.Columns["Exchange_Rate"];
            var curCol = grid_Details.Columns["Cur_ID"];

            try
            {
                decimal.TryParse(row.Cells[rateCol.Index].Value?.ToString(), out decimal rate);
                rate = rate <= 0 ? 1 : rate;

                if (colIdx == foreignCol.Index)
                {
                    decimal.TryParse(row.Cells[foreignCol.Index].Value?.ToString(), out decimal fAmount);
                    isHandlingCurrencyChange = true;
                    row.Cells[creditCol.Index].Value = (fAmount * rate).ToString("F2");
                    CalculateGridTotals();
                }
                else if (colIdx == creditCol.Index)
                {
                    decimal.TryParse(row.Cells[creditCol.Index].Value?.ToString(), out decimal localAmount);
                    isHandlingCurrencyChange = true;
                    if (rate != 1.0000m) row.Cells[foreignCol.Index].Value = (localAmount / rate).ToString("F2");
                    CalculateGridTotals();
                }
                else if (colIdx == curCol.Index)
                {
                    if (!(row.Cells[curCol.Index] is DataGridViewComboBoxCell comboCell) ||
                        comboCell.Value == null || comboCell.Value == DBNull.Value || row.Cells["Acc_ID"].Value == null)
                        return;

                    string accId = row.Cells["Acc_ID"].Value.ToString();
                    int selectedCurId = Convert.ToInt32(comboCell.Value);
                    string accName = row.Cells["Acc_Name"].Value?.ToString() ?? "غير محدد";
                    var status = CurrencyHelper.CheckCurrencyTransactionStatus(accId, selectedCurId);

                    if (!status.IsGloballyActive || status.IsAccountFrozen || status.IsParentFrozen)
                    {
                        string msg = !status.IsGloballyActive
                            ? "العملة المختارة موقوفة من قبل إدارة النظام سيادياً ولا يمكن استخدامها."
                            : status.IsParentFrozen
                                ? $"عذراً! العملة مجمدة من الحساب الأب للحساب [{accName}]، ولا يمكن التعامل بها."
                                : $"عذراً! هذه العملة مجمدة للحساب [{accName}] حالياً.";

                        MessageBox.Show(msg, "تنبيه النظام المالي", MessageBoxButtons.OK, MessageBoxIcon.Stop);

                        isHandlingCurrencyChange = true;
                        grid_Details.CancelEdit();
                        comboCell.Value = DBNull.Value;
                        row.Cells[rateCol.Index].Value = "0.0000";
                        row.Cells[creditCol.Index].Value = "0.00";
                        row.Cells[foreignCol.Index].Value = "0.00";
                        تحديث_حالة_حقل_العملة_الأجنبية(row);
                    }
                    else
                    {
                        decimal newRate = CurrencyHelper.GetExchangeRate(selectedCurId);
                        isHandlingCurrencyChange = true;
                        row.Cells[rateCol.Index].Value = newRate.ToString("F4");
                        تحديث_حالة_حقل_العملة_الأجنبية(row);

                        decimal.TryParse(row.Cells[creditCol.Index].Value?.ToString(), out decimal currentLocal);
                        row.Cells[foreignCol.Index].Value = (newRate != 1.0000m && newRate > 0) ? (currentLocal / newRate).ToString("F2") : "0.00";
                    }
                    CalculateGridTotals();
                }
                else if (colIdx == rateCol.Index)
                {
                    if (row.Cells[curCol.Index].Value == null || row.Cells[curCol.Index].Value == DBNull.Value) return;

                    int selectedCurId = Convert.ToInt32(row.Cells[curCol.Index].Value);
                    decimal.TryParse(row.Cells[rateCol.Index].Value?.ToString(), out decimal enteredRate);

                    if (!CurrencyHelper.IsExchangeRateValid(selectedCurId, enteredRate, out string errorMsg))
                    {
                        MessageBox.Show(errorMsg, "رقابة سعر الصرف", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        isHandlingCurrencyChange = true;
                        row.Cells[rateCol.Index].Value = CurrencyHelper.GetExchangeRate(selectedCurId).ToString("F4");
                        return;
                    }

                    تحديث_حالة_حقل_العملة_الأجنبية(row);
                    decimal.TryParse(row.Cells[foreignCol.Index].Value?.ToString(), out decimal fAmount);

                    isHandlingCurrencyChange = true;
                    if (enteredRate != 1.0000m && fAmount > 0)
                        row.Cells[creditCol.Index].Value = (fAmount * enteredRate).ToString("F2");
                    CalculateGridTotals();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء معالجة العمليات الحسابية: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                isHandlingCurrencyChange = false;
            }
        }

        private void grid_Details_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (grid_Details?.Columns[e.ColumnIndex].Name == "Cur_ID" && (e.FormattedValue == null || string.IsNullOrEmpty(e.FormattedValue.ToString())))
                return;
        }

        private void grid_Details_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (CurrentMode == FormMode.View || CurrentMode == FormMode.RecordSelected || grid_Details == null) return;
            if (e.RowIndex >= 0 && (grid_Details.Columns[e.ColumnIndex].Name == "Acc_ID" || grid_Details.Columns[e.ColumnIndex].Name == "Acc_Name"))
                OpenAccountSearch(e.RowIndex, false);
        }

        private void grid_Details_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (grid_Details?.IsCurrentCellDirty == true && grid_Details.CurrentCell != null &&
                grid_Details.Columns.Contains("Cur_ID") && grid_Details.CurrentCell.ColumnIndex == grid_Details.Columns["Cur_ID"].Index)
                grid_Details.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void DataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            e.Cancel = true;
        }

        private void grid_Details_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (grid_Details?.CurrentCell == null) return;

            string colName = grid_Details.Columns[grid_Details.CurrentCell.ColumnIndex].Name;
            if ((colName == "Amount_Credit" || colName == "Amount_Foreign" || colName == "Exchange_Rate") && e.Control is TextBox txt)
            {
                txt.KeyPress -= NumericGridCell_KeyPress;
                txt.KeyPress += NumericGridCell_KeyPress;
            }
        }

        private void NumericGridCell_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.') e.Handled = true;
            if (sender is TextBox txt && e.KeyChar == '.' && txt.Text.IndexOf('.') > -1) e.Handled = true;
        }
        #endregion

        #region الاختصارات السيادية الموروثة
        internal override void OnF9Pressed()
        {
            if (CurrentMode == FormMode.View || CurrentMode == FormMode.RecordSelected || grid_Details?.CurrentCell == null) return;
            string colName = grid_Details.Columns[grid_Details.CurrentCell.ColumnIndex].Name;
            if (colName == "Acc_ID" || colName == "Acc_Name") OpenAccountSearch(grid_Details.CurrentCell.RowIndex, false);
        }

        internal override void OnF7Pressed()
        {
            if (CurrentMode == FormMode.View || CurrentMode == FormMode.RecordSelected || grid_Details?.CurrentCell == null) return;
            string colName = grid_Details.Columns[grid_Details.CurrentCell.ColumnIndex].Name;
            if (colName == "Acc_ID" || colName == "Acc_Name") OpenAccountSearch(grid_Details.CurrentCell.RowIndex, true);
        }

        internal override void OnF3Pressed()
        {
            if (CurrentMode == FormMode.View || CurrentMode == FormMode.RecordSelected || grid_Details?.CurrentCell == null) return;
            int currentRow = grid_Details.CurrentCell.RowIndex;
            var notesCol = grid_Details.Columns["Notes"];
            if (notesCol != null && currentRow >= 0)
            {
                if (currentRow > 0) grid_Details.Rows[currentRow].Cells[notesCol.Index].Value = grid_Details.Rows[currentRow - 1].Cells[notesCol.Index].Value;
                else if (notesTextBox != null) grid_Details.Rows[currentRow].Cells[notesCol.Index].Value = notesTextBox.Text;
            }
        }

        internal override void OnF2Pressed()
        {
            if (CurrentMode == FormMode.View || CurrentMode == FormMode.RecordSelected || grid_Details?.CurrentCell == null) return;
            int currentRow = grid_Details.CurrentCell.RowIndex;
            if (currentRow <= 0 || currentRow >= grid_Details.Rows.Count) return;

            DataGridViewRow prevRow = grid_Details.Rows[currentRow - 1];
            if (prevRow.IsNewRow || prevRow.Cells["Acc_ID"].Value == null || string.IsNullOrWhiteSpace(prevRow.Cells["Acc_ID"].Value.ToString()))
                return;

            DataGridViewRow currRow = grid_Details.Rows[currentRow];
            try
            {
                isHandlingCurrencyChange = true;
                if (currRow.IsNewRow) currRow = grid_Details.Rows[grid_Details.Rows.Add()];

                currRow.Cells["Acc_ID"].Value = prevRow.Cells["Acc_ID"].Value;
                currRow.Cells["Acc_Name"].Value = prevRow.Cells["Acc_Name"].Value;

                if (prevRow.Cells["Cur_ID"] is DataGridViewComboBoxCell prevCurCell &&
                    currRow.Cells["Cur_ID"] is DataGridViewComboBoxCell currCurCell)
                {
                    if (prevCurCell.DataSource != null)
                    {
                        currCurCell.DataSource = prevCurCell.DataSource;
                        currCurCell.DisplayMember = prevCurCell.DisplayMember;
                        currCurCell.ValueMember = prevCurCell.ValueMember;
                    }

                    if (prevCurCell.Value != null && prevCurCell.Value != DBNull.Value)
                    {
                        string accId = prevRow.Cells["Acc_ID"].Value.ToString().Trim();
                        int curId = Convert.ToInt32(prevCurCell.Value);
                        var status = CurrencyHelper.CheckCurrencyTransactionStatus(accId, curId);

                        if (status.IsGloballyActive && !status.IsAccountFrozen && !status.IsParentFrozen)
                        {
                            currCurCell.Value = curId;
                            currRow.Cells["Exchange_Rate"].Value = prevRow.Cells["Exchange_Rate"].Value;
                        }
                        else
                        {
                            currCurCell.Value = DBNull.Value;
                            currRow.Cells["Exchange_Rate"].Value = "0.0000";
                        }
                    }
                    else
                    {
                        currCurCell.Value = DBNull.Value;
                        currRow.Cells["Exchange_Rate"].Value = "0.0000";
                    }
                }

                var notesCol = grid_Details.Columns["Notes"];
                if (notesCol != null) currRow.Cells[notesCol.Index].Value = prevRow.Cells[notesCol.Index].Value;
                if (grid_Details.Columns["Amount_Credit"] != null) currRow.Cells["Amount_Credit"].Value = "0.00";
                if (grid_Details.Columns["Amount_Foreign"] != null) currRow.Cells["Amount_Foreign"].Value = "0.00";
                تحديث_حالة_حقل_العملة_الأجنبية(currRow);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ReceiptVoucher.OnF2Pressed");
            }
            finally
            {
                isHandlingCurrencyChange = false;
            }
            CalculateGridTotals();
        }
        #endregion

        #region محركات العمليات السيادية والاتصال اللحظي الموحد (CRUD) - Async
        public override async void OnNew()
        {
            try
            {
                await ReleaseActiveLockAsync();

                currentVoucherId = 0;
                _currentRowVersion = null;
                _originalVoucherSnapshot = null;
                _lastSavedVoucher = null;
                this.CurrentDocumentStatus = DocumentStatus.Draft;

                DetachHeaderEvents();
                ClearFormFields(this);
                RestoreDocTypeSelection();

                if (voucher_NoTextBox != null)
                    voucher_NoTextBox.Text = await VoucherRepository.GetNewVoucherNoAsync(ReceiptDocTypeId);

                if (rbtnCash != null)
                {
                    isUpdatingRadioBoxes = true;
                    rbtnCash.Checked = true;
                    if (rbtnBank != null) rbtnBank.Checked = false;
                    isUpdatingRadioBoxes = false;
                }

                if (is_PostedCheckBox != null) { is_PostedCheckBox.Checked = false; is_PostedCheckBox.Enabled = false; }

                await LoadBoxAccountsAsync(false);

                if (box_Acc_IDComboBox != null) box_Acc_IDComboBox.SelectedIndex = -1;
                if (cur_IDComboBox != null) cur_IDComboBox.DataSource = null;
                if (txt_Difference != null) { txt_Difference.Text = "0.00"; txt_Difference.ForeColor = Color.Green; }
                if (exchange_RateTextBox != null) exchange_RateTextBox.Text = "1.0000";
                if (amountTextBox != null) amountTextBox.Text = "0.00";
                if (amount_ForeignTextBox != null) { amount_ForeignTextBox.Text = "0.00"; amount_ForeignTextBox.Enabled = false; }
                if (notesTextBox != null) notesTextBox.Clear();
                if (voucher_DateDateTimePicker != null) voucher_DateDateTimePicker.DateValue = DateTime.Now;
                if (grid_Details != null) grid_Details.Rows.Clear();
                if (total_grid != null) total_grid.Text = "0.00";

                AttachHeaderEvents();
                ChangeFormMode(FormMode.New);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ReceiptVoucher.OnNew");
                MessageBox.Show("خطأ أثناء تهيئة سند قبض جديد: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public override async void OnEdit()
        {
            try
            {
                if (currentVoucherId <= 0 || CurrentMode == FormMode.New)
                {
                    MessageBox.Show("يرجى استعراض سند محفوظ مسبقاً للتمكن من تعديله.", "منع التعديل", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!await TryAcquireEditLockAsync()) return;

                var state = await VoucherRepository.GetVoucherConcurrencyStateAsync(currentVoucherId);

                if (!state.Exists)
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show("لا يمكن التعديل: تم حذف هذا السند مسبقاً من شاشة أخرى أو من قِبل مستخدم آخر.\nسيتم إرجاع الشاشة لوضع العرض.", "سند محذوف", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    await OnAfterDeleteAsync();
                    return;
                }

                if (state.IsPosted)
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show("لا يمكن تعديل سند تم ترحيله محاسبياً. يرجى فك الترحيل أولاً من إدارة الترحيل.", "منع التعديل", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    await LoadVoucherDataAsync(currentVoucherId);
                    return;
                }

                if (IsPeriodClosed(state.VoucherDate))
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show("لا يمكن التعديل: هذا السند يقع ضمن فترة محاسبية مقفلة لحماية الدفاتر.", "فترة مقفلة", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    await LoadVoucherDataAsync(currentVoucherId);
                    return;
                }

                if (!VoucherRepository.AreRowVersionsEqual(_currentRowVersion, state.RowVersion))
                {
                    await ReleaseActiveLockAsync();
                    MessageBox.Show("تنبيه تزامن: تم تعديل هذا السند من قِبل مستخدم آخر أثناء استعراضك له.\nتم تحديث الشاشة بأحدث بيانات محفوظة؛ يرجى مراجعتها ثم النقر على «تعديل» مجدداً.", "تحديث البيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadVoucherDataAsync(currentVoucherId);
                    return;
                }

                ChangeFormMode(FormMode.Edit);
            }
            catch (Exception ex)
            {
                await ReleaseActiveLockAsync();
                GlobalExceptionHandler.LogError(ex, "ReceiptVoucher.OnEdit");
                MessageBox.Show("خطأ أثناء التحقق من حالة السند قبل التعديل: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable PrepareJournalDataTable(CashVoucherHeader voucher)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Acc_ID", typeof(string));
            dt.Columns.Add("Debit", typeof(decimal));
            dt.Columns.Add("Credit", typeof(decimal));
            dt.Columns.Add("Cur_ID", typeof(int));
            dt.Columns.Add("Exchange_Rate", typeof(decimal));
            dt.Columns.Add("Foreign_Debit", typeof(decimal));
            dt.Columns.Add("Foreign_Credit", typeof(decimal));

            // 🌟 سند القبض: الصندوق/البنك مدين، وحسابات التفاصيل دائنة
            dt.Rows.Add(voucher.BoxAccID, voucher.Amount, 0m, voucher.CurID, voucher.ExchangeRate, voucher.AmountForeign, 0m);

            foreach (var det in voucher.Details)
                dt.Rows.Add(det.AccID, 0m, det.AmountCredit, det.CurrencyID, det.ExchangeRate, 0m, det.AmountForeign);

            return dt;
        }

        protected override async Task<bool> ExecuteSaveToDatabaseAsync(SqlTransaction trans)
        {
            this.Validate();
            if (grid_Details != null) grid_Details.EndEdit();

            if (this.CurrentDocumentStatus == DocumentStatus.Posted)
            {
                MessageBox.Show("لا يمكن حفظ تعديلات على سند مرحّل أو ضمن فترة مقفلة.", "حماية الترحيل", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            if (voucher_DateDateTimePicker == null || !ValidateFinancialPeriodBeforeSave(voucher_DateDateTimePicker.DateValue))
                return false;

            if (box_Acc_IDComboBox?.SelectedValue == null || cur_IDComboBox?.SelectedValue == null)
            {
                MessageBox.Show("لا يمكن الحفظ! يرجى التأكد من اختيار حساب الصندوق/البنك وعملة السند.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!ValidateHeaderCurrency()) return false;

            string headerBoxAccId = box_Acc_IDComboBox.SelectedValue.ToString().Trim();
            int headerCurId = Convert.ToInt32(cur_IDComboBox.SelectedValue);

            decimal.TryParse(amountTextBox?.Text, out decimal headerAmount);
            if (headerAmount <= 0)
            {
                MessageBox.Show("لا يمكن حفظ سند بقيمة صفرية أو سالبة! يرجى إدخال مبلغ السند.", "منع الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            decimal.TryParse(exchange_RateTextBox?.Text, out decimal headerExchRate);
            if (headerExchRate <= 0)
            {
                MessageBox.Show("سعر صرف عملة السند غير صالح!", "منع الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            if (!CurrencyHelper.IsExchangeRateValid(headerCurId, headerExchRate, out string headerRateError))
            {
                MessageBox.Show($"عملة الرأس: {headerRateError}", "رقابة سعر الصرف", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            decimal.TryParse(amount_ForeignTextBox?.Text, out decimal headerForeignAmount);
            if (headerExchRate != 1.0000m)
            {
                if (headerForeignAmount <= 0)
                {
                    MessageBox.Show("يرجى إدخال المبلغ الأجنبي في رأس السند للعملة الأجنبية المختارة.", "منع الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }

                decimal expectedLocal = Math.Round(headerForeignAmount * headerExchRate, 2);
                if (Math.Abs(expectedLocal - Math.Round(headerAmount, 2)) > 0.01m)
                {
                    MessageBox.Show($"عدم تطابق في تحويل عملة الرأس! المبلغ المحلي ({headerAmount:N2}) لا يطابق ({headerForeignAmount:N2} × {headerExchRate:F4} = {expectedLocal:N2}).", "رقابة العملات", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return false;
                }
            }
            else
            {
                headerForeignAmount = 0m;
            }

            decimal gridTotalCredit = 0;
            int validRowsCount = 0;

            if (grid_Details != null)
            {
                foreach (DataGridViewRow row in grid_Details.Rows)
                {
                    if (row.IsNewRow) continue;

                    string rawAccId = row.Cells["Acc_ID"].Value?.ToString()?.Trim();
                    decimal.TryParse(row.Cells["Amount_Credit"].Value?.ToString(), out decimal amountCredit);
                    decimal.TryParse(row.Cells["Amount_Foreign"].Value?.ToString(), out decimal detForeignAmount);

                    if (string.IsNullOrWhiteSpace(rawAccId))
                    {
                        if (amountCredit > 0 || detForeignAmount > 0)
                        {
                            MessageBox.Show("يوجد سطر يحتوي على مبلغ دون تحديد رقم الحساب! يرجى اختيار الحساب أو حذف السطر.", "منع الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return false;
                        }
                        continue;
                    }

                    validRowsCount++;

                    if (string.Equals(rawAccId, headerBoxAccId, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show($"لا يمكن اختيار نفس حساب الصندوق/البنك [{row.Cells["Acc_Name"].Value}] في تفاصيل السند!\nيرجى اختيار الحساب المقابل الصحيح.", "منع الحفظ المحاسبي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }

                    if (row.Cells["Cur_ID"].Value == null || row.Cells["Cur_ID"].Value == DBNull.Value)
                    {
                        MessageBox.Show($"يرجى اختيار عملة صالحة للحساب [{row.Cells["Acc_Name"].Value}] قبل الحفظ.", "منع الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }

                    int detCurId = Convert.ToInt32(row.Cells["Cur_ID"].Value);
                    var detCurStatus = CurrencyHelper.CheckCurrencyTransactionStatus(rawAccId, detCurId);
                    if (!detCurStatus.IsGloballyActive || detCurStatus.IsAccountFrozen || detCurStatus.IsParentFrozen)
                    {
                        MessageBox.Show($"لا يمكن الحفظ! العملة المختارة للحساب [{row.Cells["Acc_Name"].Value}] موقوفة أو مجمدة.", "تجميد عملة", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }

                    decimal.TryParse(row.Cells["Exchange_Rate"].Value?.ToString(), out decimal detExchRate);
                    if (detExchRate <= 0)
                    {
                        MessageBox.Show($"سعر الصرف غير صالح للحساب [{row.Cells["Acc_Name"].Value}]!", "رقابة سعر الصرف", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }

                    if (!CurrencyHelper.IsExchangeRateValid(detCurId, detExchRate, out string detRateError))
                    {
                        MessageBox.Show($"الحساب [{row.Cells["Acc_Name"].Value}]: {detRateError}", "رقابة سعر الصرف", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }

                    if (amountCredit <= 0)
                    {
                        MessageBox.Show($"الحساب [{row.Cells["Acc_Name"].Value}] مسجل بقيمة صفرية!\nيجب إدخال مبلغ صحيح أو حذف السطر.", "منع الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return false;
                    }

                    if (detExchRate != 1.0000m)
                    {
                        if (detForeignAmount <= 0)
                        {
                            MessageBox.Show($"الحساب [{row.Cells["Acc_Name"].Value}] بعملة أجنبية ويجب إدخال المبلغ الأجنبي له.", "رقابة العملات", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return false;
                        }

                        decimal expectedForeign = Math.Round(amountCredit / detExchRate, 2);
                        if (Math.Abs(detForeignAmount - expectedForeign) > 0.02m)
                        {
                            MessageBox.Show($"عدم تطابق تحويل العملة في السطر الخاص بالحساب [{row.Cells["Acc_Name"].Value}]!", "رقابة العملات", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return false;
                        }
                    }

                    gridTotalCredit += amountCredit;
                }
            }

            if (validRowsCount == 0)
            {
                MessageBox.Show("لا يمكن حفظ سند بدون تفاصيل حسابات! يرجى إدخال سطر واحد على الأقل.", "منع الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            if (Math.Round(headerAmount, 4) != Math.Round(gridTotalCredit, 4))
            {
                MessageBox.Show($"خطأ محاسبي: السند غير متزن مالياً!\nالفارق: {(headerAmount - gridTotalCredit):N2}", "منع الحفظ المحاسبي", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            try
            {
                CashVoucherHeader voucher = new CashVoucherHeader
                {
                    VoucherID = currentVoucherId,
                    VoucherNo = voucher_NoTextBox?.Text?.Trim() ?? string.Empty,
                    VoucherDate = voucher_DateDateTimePicker.DateValue,
                    DocTypeID = ReceiptDocTypeId,
                    BoxAccID = headerBoxAccId,
                    Amount = headerAmount,
                    AmountForeign = headerForeignAmount,
                    CurID = headerCurId,
                    ExchangeRate = headerExchRate,
                    Notes = notesTextBox?.Text?.Trim() ?? string.Empty,
                    IsPosted = 0, // 🌟 الالتزام الصارم: الحفظ دائماً كمسودة والترحيل حصراً عبر إدارة الترحيل
                    CreatedBy = (CurrentMode == FormMode.New) ? UserSession.UserId : 0,
                    UpdatedBy = (CurrentMode == FormMode.Edit) ? UserSession.UserId : 0,
                    RowVersion = _currentRowVersion
                };

                if (grid_Details != null)
                {
                    foreach (DataGridViewRow row in grid_Details.Rows)
                    {
                        if (row.IsNewRow || row.Cells["Acc_ID"].Value == null || string.IsNullOrWhiteSpace(row.Cells["Acc_ID"].Value.ToString()))
                            continue;

                        decimal.TryParse(row.Cells["Amount_Credit"].Value?.ToString(), out decimal lineCredit);
                        decimal.TryParse(row.Cells["Exchange_Rate"].Value?.ToString(), out decimal lineRate);
                        if (lineRate <= 0) lineRate = 1.0000m;

                        decimal lineForeign = 0;
                        if (lineRate != 1.0000m)
                        {
                            var foreignCol = grid_Details.Columns["Amount_Foreign"];
                            if (foreignCol != null && row.Cells[foreignCol.Index].Value != null)
                                decimal.TryParse(row.Cells[foreignCol.Index].Value.ToString(), out lineForeign);
                        }

                        string lineNotes = grid_Details.Columns.Contains("Notes")
                            ? (row.Cells["Notes"].Value?.ToString()?.Trim() ?? string.Empty)
                            : string.Empty;

                        voucher.Details.Add(new CashVoucherDetail
                        {
                            AccID = row.Cells["Acc_ID"].Value.ToString().Trim(),
                            AccName = row.Cells["Acc_Name"].Value?.ToString()?.Trim() ?? string.Empty,
                            AmountCredit = lineCredit,
                            AmountDebit = 0,
                            CurrencyID = Convert.ToInt32(row.Cells["Cur_ID"].Value),
                            ExchangeRate = lineRate,
                            AmountForeign = lineForeign,
                            Notes = lineNotes
                        });
                    }
                }

                int savedVoucherId = await VoucherRepository.SaveVoucherAsync(voucher, CurrentMode, trans);
                voucher.VoucherID = savedVoucherId;

                string journalDesc = VoucherRepository.BuildJournalDescription(ReceiptDocTypeTitle, voucher.Notes);
                DataTable dtJournal = PrepareJournalDataTable(voucher);
                var (isSuccess, entryError) = await JournalEngine.PostEntryAsync(
                    voucher.VoucherDate, journalDesc, voucher.VoucherNo, voucher.DocTypeID, dtJournal, trans);

                if (!isSuccess) throw new Exception(entryError);

                if (voucher_NoTextBox != null && voucher_NoTextBox.Text != voucher.VoucherNo)
                    voucher_NoTextBox.Text = voucher.VoucherNo;

                currentVoucherId = savedVoucherId;
                _lastSavedVoucher = voucher;
                return true;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "تضارب مالي في التزامن", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ أثناء حفظ السند المالي: {ex.Message}");
            }
        }

        protected override async Task<bool> ExecuteDeleteFromDatabaseAsync(SqlTransaction trans)
        {
            if (currentVoucherId <= 0 || CurrentMode == FormMode.New)
            {
                MessageBox.Show("لا يوجد سند محفوظ للحذف.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (this.CurrentDocumentStatus == DocumentStatus.Posted)
            {
                MessageBox.Show("لا يمكن حذف سند مرحل. يرجى فك الترحيل أولاً من إدارة الترحيل.", "منع الحذف", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            if (voucher_DateDateTimePicker != null && IsPeriodClosed(voucher_DateDateTimePicker.DateValue))
            {
                MessageBox.Show("لا يمكن حذف سند يقع ضمن فترة محاسبية مقفلة.", "فترة مقفلة", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return false;
            }

            string voucherNo = voucher_NoTextBox?.Text?.Trim() ?? string.Empty;
            await VoucherRepository.DeleteVoucherAsync(currentVoucherId, voucherNo, ReceiptDocTypeId, trans);
            return true;
        }

        protected override async Task OnAfterDeleteAsync()
        {
            await ReleaseActiveLockAsync();
            currentVoucherId = 0;
            _currentRowVersion = null;
            _originalVoucherSnapshot = null;
            _lastSavedVoucher = null;
            this.CurrentDocumentStatus = DocumentStatus.Draft;
            await ResetToViewModeAsync();
        }

        protected override string GetCurrentRecordIdForAudit() => currentVoucherId > 0 ? currentVoucherId.ToString() : string.Empty;

        protected override string BuildAuditOldValues()
        {
            if (_originalVoucherSnapshot != null) return VoucherRepository.BuildAuditSummary(_originalVoucherSnapshot);
            return $"سند قبض رقم: {voucher_NoTextBox?.Text?.Trim()} | المبلغ: {amountTextBox?.Text} | الصندوق/البنك: {box_Acc_IDComboBox?.Text}";
        }

        protected override string BuildAuditNewValues()
        {
            return _lastSavedVoucher != null ? VoucherRepository.BuildAuditSummary(_lastSavedVoucher) : base.BuildAuditNewValues();
        }

        protected override string GetAuditActionNotes(string actionType)
        {
            if (actionType == "DELETE") return "حذف سند قبض";
            if (actionType == "UPDATE") return "تعديل سند قبض";
            return base.GetAuditActionNotes(actionType);
        }

        private async Task ResetToViewModeAsync()
        {
            DetachHeaderEvents();
            ClearFormFields(this);
            RestoreDocTypeSelection();

            if (voucher_NoTextBox != null) voucher_NoTextBox.Clear();
            if (voucher_DateDateTimePicker != null) voucher_DateDateTimePicker.DateValue = DateTime.Now;

            if (rbtnCash != null)
            {
                isUpdatingRadioBoxes = true;
                rbtnCash.Checked = true;
                if (rbtnBank != null) rbtnBank.Checked = false;
                isUpdatingRadioBoxes = false;
            }

            if (is_PostedCheckBox != null) { is_PostedCheckBox.Checked = false; is_PostedCheckBox.Enabled = false; }

            await LoadBoxAccountsAsync(false);

            if (box_Acc_IDComboBox != null) box_Acc_IDComboBox.SelectedIndex = -1;
            if (cur_IDComboBox != null) cur_IDComboBox.DataSource = null;
            if (exchange_RateTextBox != null) exchange_RateTextBox.Text = "1.0000";
            if (amountTextBox != null) amountTextBox.Text = "0.00";
            if (amount_ForeignTextBox != null) { amount_ForeignTextBox.Text = "0.00"; amount_ForeignTextBox.Enabled = false; }
            if (notesTextBox != null) notesTextBox.Clear();
            if (grid_Details != null) grid_Details.Rows.Clear();
            if (total_grid != null) total_grid.Text = "0.00";
            if (txt_Difference != null) { txt_Difference.Text = "0.00"; txt_Difference.ForeColor = Color.Green; }

            AttachHeaderEvents();
            ChangeFormMode(FormMode.View);
        }

        public override async void OnSearch()
        {
            try
            {
                using (var search = new UniversalSearchForm("بحث عن سندات القبض", VoucherRepository.GetVouchersSearchQuery(ReceiptDocTypeId)))
                {
                    if (search.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(search.المعرف_المختار))
                        await LoadVoucherDataAsync(Convert.ToInt32(search.المعرف_المختار));
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ReceiptVoucher.OnSearch");
                MessageBox.Show("خطأ أثناء البحث: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadVoucherDataAsync(int voucherId)
        {
            CashVoucherHeader voucher = await VoucherRepository.GetVoucherAsync(voucherId);
            if (voucher == null)
            {
                MessageBox.Show("هذا السند لم يعد موجوداً في قاعدة البيانات (تم حذفه من شاشة أخرى أو من قِبل مستخدم آخر).\nسيتم إرجاع الشاشة لوضع العرض.", "سند محذوف", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                await OnAfterDeleteAsync();
                return;
            }

            _originalVoucherSnapshot = voucher;
            _currentRowVersion = voucher.RowVersion;
            currentVoucherId = voucher.VoucherID;

            bool isPeriodLocked = IsPeriodClosed(voucher.VoucherDate);
            this.CurrentDocumentStatus = (voucher.IsPosted == 1 || isPeriodLocked) ? DocumentStatus.Posted : DocumentStatus.Pending;

            DetachHeaderEvents();
            RestoreDocTypeSelection();

            if (voucher_NoTextBox != null) voucher_NoTextBox.Text = voucher.VoucherNo;
            if (voucher_DateDateTimePicker != null) voucher_DateDateTimePicker.DateValue = voucher.VoucherDate;
            if (is_PostedCheckBox != null) { is_PostedCheckBox.Checked = (voucher.IsPosted == 1); is_PostedCheckBox.Enabled = false; }

            isUpdatingRadioBoxes = true;
            if (!string.IsNullOrWhiteSpace(voucher.BoxAccID) && voucher.BoxAccID.StartsWith("110102"))
            {
                if (rbtnBank != null) rbtnBank.Checked = true;
                if (rbtnCash != null) rbtnCash.Checked = false;
                await LoadBoxAccountsAsync(true);
            }
            else
            {
                if (rbtnCash != null) rbtnCash.Checked = true;
                if (rbtnBank != null) rbtnBank.Checked = false;
                await LoadBoxAccountsAsync(false);
            }
            isUpdatingRadioBoxes = false;

            if (box_Acc_IDComboBox != null)
            {
                box_Acc_IDComboBox.SelectedValue = voucher.BoxAccID;
                await LoadHeaderAccountCurrenciesAsync(voucher.BoxAccID, false, voucher.CurID);
            }

            if (cur_IDComboBox != null) cur_IDComboBox.SelectedValue = voucher.CurID;
            if (exchange_RateTextBox != null) exchange_RateTextBox.Text = voucher.ExchangeRate.ToString("F4");
            if (amountTextBox != null) amountTextBox.Text = voucher.Amount.ToString("F2");
            if (amount_ForeignTextBox != null) amount_ForeignTextBox.Text = voucher.AmountForeign.ToString("F2");
            if (notesTextBox != null) notesTextBox.Text = voucher.Notes;

            if (grid_Details != null)
            {
                grid_Details.Rows.Clear();
                foreach (var det in voucher.Details)
                {
                    int rowIndex = grid_Details.Rows.Add();
                    var rowG = grid_Details.Rows[rowIndex];

                    rowG.Cells["Acc_ID"].Value = det.AccID;
                    rowG.Cells["Acc_Name"].Value = det.AccName;
                    rowG.Cells["Amount_Credit"].Value = det.AmountCredit.ToString("F2");

                    DataTable dtAllowedCur = await Task.Run(() => CurrencyHelper.GetAllowedCurrenciesForAccount(det.AccID, det.CurrencyID));
                    if (rowG.Cells["Cur_ID"] is DataGridViewComboBoxCell comboCell)
                    {
                        comboCell.DataSource = dtAllowedCur;
                        comboCell.DisplayMember = "Cur_Name";
                        comboCell.ValueMember = "Cur_ID";
                        comboCell.Value = det.CurrencyID;
                    }

                    rowG.Cells["Exchange_Rate"].Value = det.ExchangeRate.ToString("F4");
                    if (grid_Details.Columns.Contains("Notes")) rowG.Cells["Notes"].Value = det.Notes;

                    var foreignCol = grid_Details.Columns["Amount_Foreign"];
                    if (foreignCol != null) rowG.Cells[foreignCol.Index].Value = det.AmountForeign.ToString("F2");
                    تحديث_حالة_حقل_العملة_الأجنبية(rowG);
                }
            }

            if (this.Controls.ContainsKey("txt_CreatedBy")) txt_CreatedBy.Text = FormatUserInfo(voucher.CreatedBy, voucher.CreatedByName);
            if (this.Controls.ContainsKey("txt_CreatedAt")) txt_CreatedAt.Text = voucher.CreatedAt.HasValue ? voucher.CreatedAt.Value.ToString("yyyy/MM/dd  hh:mm tt") : string.Empty;
            if (this.Controls.ContainsKey("txt_UpdatedBy")) txt_UpdatedBy.Text = FormatUserInfo(voucher.UpdatedBy, voucher.UpdatedByName);
            if (this.Controls.ContainsKey("txt_UpdatedAt")) txt_UpdatedAt.Text = voucher.UpdatedAt.HasValue ? voucher.UpdatedAt.Value.ToString("yyyy/MM/dd  hh:mm tt") : string.Empty;

            CalculateGridTotals();
            AttachHeaderEvents();
            ChangeFormMode(FormMode.RecordSelected);

            if (isPeriodLocked)
                MessageBox.Show("تنبيه أمني: هذا السند يقع ضمن فترة محاسبية مقفلة، لذلك تم عرضه في وضع القراءة فقط لحماية الدفاتر.", "فترة مقفلة", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public override async void OnCancel()
        {
            try
            {
                if (MessageBox.Show("هل أنت متأكد من التراجع وإلغاء التعديلات الحالية؟", "تنبيه التراجع", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                await ReleaseActiveLockAsync();

                if (currentVoucherId > 0) await LoadVoucherDataAsync(currentVoucherId);
                else await ResetToViewModeAsync();
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ReceiptVoucher.OnCancel");
                MessageBox.Show("خطأ أثناء التراجع: " + ex.Message, "نظام الرواد", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        protected override async Task<bool> ValidateDependenciesBeforeDeleteAsync()
        {
            if (currentVoucherId <= 0) return false;

            var state = await VoucherRepository.GetVoucherConcurrencyStateAsync(currentVoucherId);
            if (!state.Exists)
            {
                MessageBox.Show("تم حذف هذا السند مسبقاً من شاشة أخرى أو من قِبل مستخدم آخر.\nسيتم إرجاع الشاشة لوضع العرض.", "سند محذوف", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await OnAfterDeleteAsync();
                return false;
            }

            if (state.IsPosted)
            {
                MessageBox.Show("لا يمكن الحذف: تم ترحيل هذا السند محاسبياً من شاشة أخرى.\nسيتم تحديث بيانات الشاشة.", "منع الحذف", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                await LoadVoucherDataAsync(currentVoucherId);
                return false;
            }

            if (IsPeriodClosed(state.VoucherDate))
            {
                MessageBox.Show("لا يمكن الحذف: هذا السند يقع ضمن فترة محاسبية مقفلة لحماية الدفاتر.", "فترة مقفلة", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                await LoadVoucherDataAsync(currentVoucherId);
                return false;
            }

            return true;
        }
        protected override async void OnPrint()
        {
            if (CurrentMode == FormMode.New || currentVoucherId <= 0)
            {
                MessageBox.Show(
                    "يرجى استدعاء سند قبض محفوظ أولاً لطباعته.",
                    "تنبيه الطباعة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                List<ReceiptVoucherReportDto> reportData = await VoucherRepository.GetReceiptVoucherReportDataAsync(currentVoucherId);
                if (reportData == null || reportData.Count == 0)
                {
                    MessageBox.Show(
                        "لا توجد بيانات تفاصيل متاحة لطباعة هذا السند.",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                string officialTitle = "سند قبض";
                var extraParams = new Dictionary<string, string>
                {
                    ["VoucherNo"] = voucher_NoTextBox?.Text?.Trim() ?? reportData[0].Voucher_No,
                    ["VoucherDate"] = voucher_DateDateTimePicker != null
                        ? voucher_DateDateTimePicker.DateValue.ToString("yyyy/MM/dd")
                        : reportData[0].Voucher_Date.ToString("yyyy/MM/dd")
                };

                await Frm_ReportViewer.OpenDynamicMasterReportTabAsync(
                    "Rpt_ReceiptVoucherContent.rdlc",
                    "Rpt_ReceiptVoucherContent",
                    reportData,
                    officialTitle,
                    extraParams);
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "ReceiptVoucher.OnPrint");
                MessageBox.Show(
                    $"حدث خطأ أثناء فتح تقرير سند القبض: {ex.Message}",
                    "خطأ الطباعة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}