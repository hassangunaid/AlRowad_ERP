using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Data;
using AlRowad_ERP.HelpForms;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.UI.Controls
{
    /// <summary>
    /// شبكة مخصصة لشاشات الحسابات والمالية (تدعم F9 للبحث المفلتر والتحقق اللحظي من الحساب)
    /// </summary>
    public class AlRowadAccountsGrid : AlRowadDataGridView
    {
        public AlRowadAccountsGrid()
        {
            this.OnF9Pressed += AlRowadAccountsGrid_OnF9Pressed;
        }

        protected override void OnColumnAdded(DataGridViewColumnEventArgs e)
        {
            base.OnColumnAdded(e);

            string colName = e.Column.Name.ToLower();
            // أتمتة التنسيق المحاسبي لأعمدة المدين والدائن وسعر الصرف
            if (colName.Contains("debit") || colName.Contains("credit") || colName.Contains("rate"))
            {
                e.Column.DefaultCellStyle.Format = "N2";
                e.Column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        protected override void OnEditingControlShowing(DataGridViewEditingControlShowingEventArgs e)
        {
            base.OnEditingControlShowing(e);

            if (this.CurrentCell == null) return;
            string colName = this.Columns[this.CurrentCell.ColumnIndex].Name.ToLower();

            if (colName.Contains("debit") || colName.Contains("credit") || colName.Contains("rate"))
            {
                if (e.Control is TextBox txt)
                {
                    txt.KeyPress -= NumericAccountCell_KeyPress;
                    txt.KeyPress += NumericAccountCell_KeyPress;
                }
            }
            else if (e.Control is TextBox txt)
            {
                txt.KeyPress -= NumericAccountCell_KeyPress;
            }
        }

        private void NumericAccountCell_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;

            if (sender is TextBox txt && e.KeyChar == '.' && txt.Text.IndexOf('.') > -1)
                e.Handled = true;
        }

        private void AlRowadAccountsGrid_OnF9Pressed(object sender, DataGridViewCellEventArgs e)
        {
            if (this.ReadOnly || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            string colName = this.Columns[e.ColumnIndex].Name;

            if (colName == "Col_AccountId" || colName == "Col_AccountName")
            {
                string initialFilter = this.Rows[e.RowIndex].Cells[e.ColumnIndex].EditedFormattedValue?.ToString()?.Trim() ?? string.Empty;
                OpenAccountSearchDialog(this.Rows[e.RowIndex], initialFilter);
            }
        }


        protected override async void OnCellValidating(DataGridViewCellValidatingEventArgs e)
        {
            base.OnCellValidating(e);

            if (this.ReadOnly || e.RowIndex < 0 || this.Rows[e.RowIndex].IsNewRow) return;

            if (this.Columns[e.ColumnIndex].Name == "Col_AccountId")
            {
                string inputAccountId = e.FormattedValue?.ToString()?.Trim();
                bool isValid = await ValidateAccountIdCellAsync(e.RowIndex, inputAccountId);

                if (!isValid)
                {
                    e.Cancel = true;
                }
            }
        }
        private void OpenAccountSearchDialog(DataGridViewRow row, string initialFilter)
        {
            if (row == null) return;

            try
            {
                string query = AccountRepository.GetAccountsForSearchQuery();
                using (var searchForm = new UniversalSearchForm("دليل الحسابات - اختيار حساب", query))
                {
                    if (searchForm.ShowDialog(this.FindForm()) == DialogResult.OK &&
                        !string.IsNullOrWhiteSpace(searchForm.المعرف_المختار))
                    {
                        row.Cells["Col_AccountId"].Value = searchForm.المعرف_المختار;
                        if (this.Columns.Contains("Col_AccountName"))
                        {
                            row.Cells["Col_AccountName"].Value = searchForm.الاسم_المختار ?? string.Empty;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "AlRowadAccountsGrid_F9_Search");
                MessageBox.Show("حدث خطأ أثناء فتح نافذة البحث: " + ex.Message, "خطأ فني", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public async Task<bool> ValidateAccountIdCellAsync(int rowIndex, string accountId)
        {
            if (string.IsNullOrWhiteSpace(accountId))
            {
                this.Rows[rowIndex].Cells["Col_AccountName"].Value = string.Empty;
                return true;
            }

            // الاعتماد الكامل على مستودع الحسابات AccountRepository
            string accountName = await AccountRepository.GetValidatedAccountNameAsync(accountId);

            if (!string.IsNullOrEmpty(accountName))
            {
                this.Rows[rowIndex].Cells["Col_AccountName"].Value = accountName;
                return true;
            }
            else
            {
                MessageBox.Show("رقم الحساب المدخل غير موجود في الدليل أو أن الحساب موقوف.", "خطأ حساب", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Rows[rowIndex].Cells["Col_AccountName"].Value = string.Empty;
                return false;
            }
        }
    }
}