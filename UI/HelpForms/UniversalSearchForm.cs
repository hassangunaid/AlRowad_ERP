using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Services;
using AlRowad_ERP.UI.Base;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.HelpForms
{
    public partial class UniversalSearchForm : BaseForm
    {
        private readonly UniversalSearchService _searchService;
        private readonly string _استعلام_الجلب;
        private bool _isLoading;

        public string المعرف_المختار { get; private set; }
        public string الاسم_المختار { get; private set; }
        public string العملة_المختارة { get; private set; }

        private bool IsInDesignMode =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode;

        // مُنشئ فارغ لدعم فتح الشاشة داخل مصمم Visual Studio بسلاسة
        public UniversalSearchForm()
            : this("البحث في النظام", string.Empty)
        {
        }

        public UniversalSearchForm(string عنوان_الشاشة, string استعلام_SQL)
        {
            InitializeComponent();

            _searchService = new UniversalSearchService();
            _استعلام_الجلب = استعلام_SQL ?? string.Empty;
            this.Text = string.IsNullOrWhiteSpace(عنوان_الشاشة) ? "البحث في النظام" : عنوان_الشاشة;

            if (!IsInDesignMode)
            {
                WireEvents();
            }
        }

        #region ربط الأحداث وتهيئة الواجهة

        private void WireEvents()
        {
            txt_البحث_الفوري.TextChanged -= Txt_البحث_الفوري_TextChanged;
            txt_البحث_الفوري.TextChanged += Txt_البحث_الفوري_TextChanged;

            grid_نتائج_البحث.CellDoubleClick -= Grid_نتائج_البحث_CellDoubleClick;
            grid_نتائج_البحث.CellDoubleClick += Grid_نتائج_البحث_CellDoubleClick;

            grid_نتائج_البحث.SelectionChanged -= Grid_نتائج_البحث_SelectionChanged;
            grid_نتائج_البحث.SelectionChanged += Grid_نتائج_البحث_SelectionChanged;

            btn_تأكيد.Click -= Btn_تأكيد_Click;
            btn_تأكيد.Click += Btn_تأكيد_Click;

            btn_إلغاء.Click -= Btn_إلغاء_Click;
            btn_إلغاء.Click += Btn_إلغاء_Click;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (IsInDesignMode) return;

            // إعادة تثبيت أبعاد الترويسة بعد تطبيق ثيم BaseForm لمنع قصّ النص العربي
            EnforceGridLayoutMetrics();

            await LoadDataAsync();

            if (!this.IsDisposed)
            {
                EnforceGridLayoutMetrics();
                txt_البحث_الفوري.Select();
            }
        }

        private void EnforceGridLayoutMetrics()
        {
            if (grid_نتائج_البحث == null || grid_نتائج_البحث.IsDisposed) return;

            grid_نتائج_البحث.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid_نتائج_البحث.ColumnHeadersHeight = 38;
            grid_نتائج_البحث.RowTemplate.Height = 30;
            grid_نتائج_البحث.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid_نتائج_البحث.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        }

        private void ConfigureBoundColumns()
        {
            if (grid_نتائج_البحث == null || grid_نتائج_البحث.Columns.Count == 0) return;

            foreach (DataGridViewColumn col in grid_نتائج_البحث.Columns)
            {
                col.MinimumWidth = 80;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                if (col.ValueType == typeof(DateTime))
                {
                    col.DefaultCellStyle.Format = "yyyy/MM/dd";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                else if (col.ValueType == typeof(decimal) || col.ValueType == typeof(double) || col.ValueType == typeof(float))
                {
                    col.DefaultCellStyle.Format = "N2";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }

            grid_نتائج_البحث.AutoSizeColumnsMode = grid_نتائج_البحث.Columns.Count > 6
                ? DataGridViewAutoSizeColumnsMode.DisplayedCells
                : DataGridViewAutoSizeColumnsMode.Fill;
        }

        #endregion

        #region التحميل والفلترة عبر طبقة المنطق

        private async Task LoadDataAsync()
        {
            if (string.IsNullOrWhiteSpace(_استعلام_الجلب))
            {
                grid_نتائج_البحث.DataSource = null;
                UpdateResultCounter();
                UpdateActionButtonsState();
                return;
            }

            _isLoading = true;
            this.UseWaitCursor = true;
            lblCount.Text = "جاري جلب البيانات...";

            try
            {
                DataTable dt = await _searchService.LoadSearchDataAsync(_استعلام_الجلب);
                if (this.IsDisposed) return;

                grid_نتائج_البحث.DataSource = dt;
                ConfigureBoundColumns();

                if (grid_نتائج_البحث.Rows.Count > 0)
                {
                    SelectRowSafely(0);
                }

                UpdateResultCounter();
                UpdateActionButtonsState();
            }
            catch (Exception ex)
            {
                if (!this.IsDisposed)
                {
                    GlobalExceptionHandler.LogError(ex, "UniversalSearchForm.LoadDataAsync");
                    MessageBox.Show("خطأ أثناء جلب بيانات محرك البحث: " + ex.Message, "خطأ فني", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    lblCount.Text = "تعذّر تحميل البيانات";
                }
            }
            finally
            {
                _isLoading = false;
                if (!this.IsDisposed)
                {
                    this.UseWaitCursor = false;
                }
            }
        }

        private void Txt_البحث_الفوري_TextChanged(object sender, EventArgs e)
        {
            if (_isLoading) return;

            try
            {
                if (grid_نتائج_البحث.DataSource is DataTable dt)
                {
                    _searchService.ApplyInstantFilter(dt, txt_البحث_الفوري.Text);

                    if (grid_نتائج_البحث.Rows.Count > 0)
                    {
                        SelectRowSafely(0);
                    }

                    UpdateResultCounter();
                    UpdateActionButtonsState();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("خطأ أثناء الفلترة الشاملة: " + ex.Message);
            }
        }

        #endregion

        #region اختصارات لوحة المفاتيح والتحديد

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                CancelAndClose();
                return true;
            }

            if (_isLoading)
                return true;

            if (keyData == Keys.Enter)
            {
                if (grid_نتائج_البحث.CurrentRow != null && grid_نتائج_البحث.Rows.Count > 0)
                {
                    ConfirmSelection();
                    return true;
                }
            }
            else if (keyData == Keys.Down && this.ActiveControl == txt_البحث_الفوري)
            {
                if (grid_نتائج_البحث.Rows.Count > 0)
                {
                    grid_نتائج_البحث.Focus();
                    if (grid_نتائج_البحث.Rows.Count > 1 && grid_نتائج_البحث.CurrentRow?.Index == 0)
                    {
                        SelectRowSafely(1);
                    }
                    return true;
                }
            }
            else if (keyData == Keys.Up && this.ActiveControl == grid_نتائج_البحث)
            {
                if (grid_نتائج_البحث.CurrentRow != null && grid_نتائج_البحث.CurrentRow.Index == 0)
                {
                    txt_البحث_الفوري.Focus();
                    txt_البحث_الفوري.SelectionStart = txt_البحث_الفوري.Text.Length;
                    return true;
                }
            }
            else if (keyData == (Keys.Control | Keys.F) || keyData == Keys.F3)
            {
                txt_البحث_الفوري.Focus();
                txt_البحث_الفوري.SelectAll();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void Grid_نتائج_البحث_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (_isLoading || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            Point clientPoint = grid_نتائج_البحث.PointToClient(Cursor.Position);
            DataGridView.HitTestInfo hit = grid_نتائج_البحث.HitTest(clientPoint.X, clientPoint.Y);

            if (hit.Type != DataGridViewHitTestType.Cell || hit.RowIndex != e.RowIndex || hit.ColumnIndex != e.ColumnIndex)
                return;

            if (grid_نتائج_البحث.CurrentRow == null || grid_نتائج_البحث.CurrentRow.Index != e.RowIndex)
                return;

            ConfirmSelection();
        }

        private void Grid_نتائج_البحث_SelectionChanged(object sender, EventArgs e)
        {
            UpdateActionButtonsState();
        }

        private void Btn_تأكيد_Click(object sender, EventArgs e)
        {
            ConfirmSelection();
        }

        private void Btn_إلغاء_Click(object sender, EventArgs e)
        {
            CancelAndClose();
        }

        private void SelectRowSafely(int rowIndex)
        {
            if (grid_نتائج_البحث == null || rowIndex < 0 || rowIndex >= grid_نتائج_البحث.Rows.Count)
                return;

            DataGridViewRow row = grid_نتائج_البحث.Rows[rowIndex];
            row.Selected = true;

            foreach (DataGridViewCell cell in row.Cells)
            {
                if (cell.Visible)
                {
                    grid_نتائج_البحث.CurrentCell = cell;
                    break;
                }
            }
        }

        private void UpdateResultCounter()
        {
            if (lblCount == null || lblCount.IsDisposed) return;

            int visibleCount = grid_نتائج_البحث?.Rows.Count ?? 0;
            lblCount.Text = $"عدد النتائج: {visibleCount:N0}   (Esc للإغلاق)";
        }

        private void UpdateActionButtonsState()
        {
            if (btn_تأكيد == null || btn_تأكيد.IsDisposed) return;

            btn_تأكيد.Enabled = !_isLoading &&
                                grid_نتائج_البحث != null &&
                                grid_نتائج_البحث.Rows.Count > 0 &&
                                grid_نتائج_البحث.CurrentRow != null;
        }

        private void CancelAndClose()
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void ConfirmSelection()
        {
            if (_isLoading || grid_نتائج_البحث == null || grid_نتائج_البحث.CurrentRow == null)
                return;

            UniversalSearchSelection selection = null;

            if (grid_نتائج_البحث.CurrentRow.DataBoundItem is DataRowView drv)
            {
                selection = _searchService.ExtractSelection(drv);
            }
            else
            {
                var cellValues = new object[grid_نتائج_البحث.CurrentRow.Cells.Count];
                for (int i = 0; i < cellValues.Length; i++)
                {
                    cellValues[i] = grid_نتائج_البحث.CurrentRow.Cells[i].Value;
                }
                selection = _searchService.ExtractSelection(cellValues);
            }

            if (selection == null) return;

            this.المعرف_المختار = selection.SelectedId;
            this.الاسم_المختار = selection.SelectedName;
            this.العملة_المختارة = selection.SelectedCurrency;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        #endregion
    }
}