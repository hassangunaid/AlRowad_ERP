using System;
using System.Drawing;
using System.Windows.Forms;

namespace AlRowad_ERP.UI.Controls
{
    public class AlRowadDataGridView : DataGridView
    {
        public event EventHandler<DataGridViewCellEventArgs> OnF9Pressed;

        // تعريف القائمة المنسدلة (Context Menu)
        private ContextMenuStrip _gridContextMenu;
        private ToolStripMenuItem _deleteMenuItem;
        private ToolStripMenuItem _duplicateMenuItem;
        private ToolStripMenuItem _balanceMenuItem;

        // أحداث مستقبلية لتكرار السجل أو عرض الرصيد (بحيث تبرمجها كل شاشة حسب حاجتها)
        public event EventHandler<DataGridViewRowEventArgs> OnDuplicateRecordRequested;
        public event EventHandler<DataGridViewRowEventArgs> OnShowBalanceRequested;

        public AlRowadDataGridView()
        {
            this.DoubleBuffered = true;
            this.EnableHeadersVisualStyles = false;
            this.RowHeadersVisible = false;
            this.BackgroundColor = Color.White;
            this.BorderStyle = BorderStyle.FixedSingle;
            this.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            this.GridColor = Color.FromArgb(226, 232, 240);
            this.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            this.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            this.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 10F);
            this.ColumnHeadersHeight = 34;
            this.RowTemplate.Height = 29;

            // بناء القائمة المنسدلة
            InitializeContextMenu();
        }

        // ==========================================
        // بناء وتجهيز قائمة الزر الأيمن (Context Menu)
        // ==========================================
        private void InitializeContextMenu()
        {
            _gridContextMenu = new ContextMenuStrip
            {
                Font = new Font("Microsoft Sans Serif", 10F),
                RightToLeft = RightToLeft.Yes
            };

            // 1. عنصر الحذف (مدمج داخلياً مع احترام UserDeletingRow)
            _deleteMenuItem = new ToolStripMenuItem("حذف السجل المحدد");
            _deleteMenuItem.Click += DeleteMenuItem_Click;

            // 2. عنصر تكرار السجل (يعمل فقط في وضع الإضافة/التعديل وعند وجود معالج)
            _duplicateMenuItem = new ToolStripMenuItem("تكرار السجل");
            _duplicateMenuItem.Click += DuplicateMenuItem_Click;

            // 3. عنصر عرض رصيد الصنف/الحساب (للقراءة فقط عند وجود معالج)
            _balanceMenuItem = new ToolStripMenuItem("عرض رصيد الصنف/الحساب");
            _balanceMenuItem.Click += (s, e) =>
            {
                if (this.CurrentRow != null && !this.CurrentRow.IsNewRow)
                    OnShowBalanceRequested?.Invoke(this, new DataGridViewRowEventArgs(this.CurrentRow));
            };

            _gridContextMenu.Items.Add(_deleteMenuItem);
            _gridContextMenu.Items.Add(new ToolStripSeparator());
            _gridContextMenu.Items.Add(_duplicateMenuItem);
            _gridContextMenu.Items.Add(_balanceMenuItem);

            // ربط القائمة بالجريد
            this.ContextMenuStrip = _gridContextMenu;

            // التحكم بحالة الأزرار قبل فتح القائمة (احتراماً لـ LockControls)
            _gridContextMenu.Opening += GridContextMenu_Opening;
        }

        private void GridContextMenu_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            bool isEditable = this.Enabled && !this.ReadOnly;
            bool hasDataRow = this.CurrentRow != null && !this.CurrentRow.IsNewRow;

            _deleteMenuItem.Enabled = isEditable && this.AllowUserToDeleteRows && hasDataRow;
            _duplicateMenuItem.Enabled = isEditable && this.AllowUserToAddRows && hasDataRow && OnDuplicateRecordRequested != null;
            _balanceMenuItem.Enabled = hasDataRow && OnShowBalanceRequested != null;

            // عدم فتح قائمة فارغة/معطّلة في وضع العرض إذا لم يوجد أي أمر متاح
            if (!_deleteMenuItem.Enabled && !_duplicateMenuItem.Enabled && !_balanceMenuItem.Enabled)
            {
                e.Cancel = true;
            }
        }

        private void DeleteMenuItem_Click(object sender, EventArgs e)
        {
            if (this.ReadOnly || !this.AllowUserToDeleteRows || this.CurrentRow == null || this.CurrentRow.IsNewRow)
                return;

            if (this.IsCurrentCellInEditMode)
                this.EndEdit();

            var row = this.CurrentRow;
            if (row == null || row.IsNewRow) return;

            var cancelArgs = new DataGridViewRowCancelEventArgs(row);
            this.OnUserDeletingRow(cancelArgs);
            if (cancelArgs.Cancel) return;

            if (MessageBox.Show("هل أنت متأكد من حذف السجل المحدد؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Rows.Remove(row);
            }
        }

        private void DuplicateMenuItem_Click(object sender, EventArgs e)
        {
            if (this.ReadOnly || !this.AllowUserToAddRows || this.CurrentRow == null || this.CurrentRow.IsNewRow)
                return;

            if (this.IsCurrentCellInEditMode)
                this.EndEdit();

            if (this.CurrentRow != null && !this.CurrentRow.IsNewRow)
            {
                OnDuplicateRecordRequested?.Invoke(this, new DataGridViewRowEventArgs(this.CurrentRow));
            }
        }

        // ==========================================
        // تحديد السطر آلياً عند النقر بالزر الأيمن
        // ==========================================
        protected override void OnCellMouseDown(DataGridViewCellMouseEventArgs e)
        {
            base.OnCellMouseDown(e);

            // إذا نقر المستخدم بالزر الأيمن على سطر بيانات وليس على الترويسة
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.RowIndex < this.Rows.Count)
            {
                if (this.IsCurrentCellInEditMode)
                    this.EndEdit();

                var targetRow = this.Rows[e.RowIndex];
                if (targetRow.IsNewRow) return;

                int colIdx = (e.ColumnIndex >= 0 && e.ColumnIndex < this.Columns.Count && this.Columns[e.ColumnIndex].Visible)
                    ? e.ColumnIndex
                    : GetFirstVisibleColumnIndex();

                this.ClearSelection();
                targetRow.Selected = true;

                if (colIdx >= 0)
                {
                    this.CurrentCell = targetRow.Cells[colIdx];
                }
            }
        }

        private int GetFirstVisibleColumnIndex()
        {
            for (int i = 0; i < this.Columns.Count; i++)
            {
                if (this.Columns[i].Visible) return i;
            }
            return -1;
        }

// ==========================================
        // اعتراض المفاتيح (Enter للتحرك، F9 للبحث، ومفاتيح الحذف والتعديل)
        // ==========================================
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // 1. مفتاح الإدخال (Enter) للتنقل
            if (keyData == Keys.Enter)
            {
                return this.ProcessTabKey(Keys.Tab);
            }

            // 2. مفتاح البحث (F9)
            if (keyData == Keys.F9)
            {
                if (this.CurrentCell != null)
                {
                    if (this.IsCurrentCellInEditMode)
                    {
                        this.EndEdit();
                    }

                    OnF9Pressed?.Invoke(this, new DataGridViewCellEventArgs(this.CurrentCell.ColumnIndex, this.CurrentCell.RowIndex));
                }
                return true;
            }

            // 3. مفتاح (Delete) لإفراغ الخلية بالكامل (دون حذف السطر)
            if (keyData == Keys.Delete && !this.IsCurrentCellInEditMode)
            {
                if (!this.ReadOnly && this.CurrentCell != null && !this.CurrentCell.ReadOnly)
                {
                    this.CurrentCell.Value = DBNull.Value;
                    this.EndEdit();
                    this.NotifyCurrentCellDirty(true); // لإجبار الشبكة على استشعار التفريغ وتحديث الخلايا المرتبطة
                }
                return true;
            }

            // 4. مفتاح (Backspace) للدخول في الخلية وحذف آخر حرف/رقم فقط
            if ((keyData == Keys.Delete || keyData == Keys.Back) && !this.IsCurrentCellInEditMode)
            {
                if (!this.ReadOnly && this.CurrentCell != null && !this.CurrentCell.ReadOnly)
                {
                    // إجبار الدخول في وضع التعديل
                    this.BeginEdit(true);

                    // التقاط أداة التعديل (TextBox) لمعالجة النص
                    if (this.EditingControl is TextBox txt && txt.Text.Length > 0)
                    {
                        // حذف آخر حرف ووضع المؤشر في نهاية النص
                        txt.Text = txt.Text.Substring(0, txt.Text.Length - 1);
                        txt.SelectionStart = txt.Text.Length;
                    }
                    return true;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
        // أضف هذا التجاوز (Override) داخل كلاس AlRowadDataGridView
        protected override void OnColumnAdded(DataGridViewColumnEventArgs e)
        {
            base.OnColumnAdded(e);

            string colName = e.Column.Name.ToLower();

            // أتمتة التنسيق المحاسبي (N2) لأي عمود مالي أو كمي في النظام بأكمله
            if (colName.Contains("qty") || colName.Contains("quantity") ||
                colName.Contains("price") || colName.Contains("discount") ||
                colName.Contains("amount") || colName.Contains("total") ||
                colName.Contains("balance"))
            {
                e.Column.DefaultCellStyle.Format = "N2";
                e.Column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; // أو MiddleLeft حسب رغبتك
            }
        }

        // ==========================================
        // الترقيم التلقائي لعمود التسلسل (Col_Serial)
        // ==========================================
        protected override void OnRowsAdded(DataGridViewRowsAddedEventArgs e)
        {
            base.OnRowsAdded(e);
            UpdateRowSerials();
        }

        protected override void OnRowsRemoved(DataGridViewRowsRemovedEventArgs e)
        {
            base.OnRowsRemoved(e);
            UpdateRowSerials();
        }

        private void UpdateRowSerials()
        {
            if (this.Columns.Contains("Col_Serial"))
            {
                for (int i = 0; i < this.Rows.Count; i++)
                {
                    if (!this.Rows[i].IsNewRow)
                        this.Rows[i].Cells["Col_Serial"].Value = (i + 1).ToString();
                }
            }
        }

        // ==========================================
        // الفلترة التلقائية للأعمدة الرقمية
        // ==========================================
        protected override void OnEditingControlShowing(DataGridViewEditingControlShowingEventArgs e)
        {
            base.OnEditingControlShowing(e);

            if (this.CurrentCell == null) return;

            string colName = this.Columns[this.CurrentCell.ColumnIndex].Name.ToLower();

            if (colName.Contains("qty") || colName.Contains("quantity") ||
                colName.Contains("price") || colName.Contains("discount") ||
                colName.Contains("amount") || colName.Contains("total"))
            {
                if (e.Control is TextBox txt)
                {
                    txt.KeyPress -= NumericCell_KeyPress;
                    txt.KeyPress += NumericCell_KeyPress;
                }
            }
            else
            {
                if (e.Control is TextBox txt)
                {
                    txt.KeyPress -= NumericCell_KeyPress;
                }
            }
        }

        private void NumericCell_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;

            if (sender is TextBox txt && e.KeyChar == '.' && txt.Text.IndexOf('.') > -1)
                e.Handled = true;
        }

        protected override void OnCurrentCellDirtyStateChanged(EventArgs e)
        {
            base.OnCurrentCellDirtyStateChanged(e);
            if (this.IsCurrentCellDirty)
            {
                if (this.CurrentCell is DataGridViewCheckBoxCell || this.CurrentCell is DataGridViewComboBoxCell)
                {
                    this.CommitEdit(DataGridViewDataErrorContexts.Commit);
                }
            }
        }

        protected override void OnScroll(ScrollEventArgs e)
        {
            base.OnScroll(e);
            this.Invalidate();
        }

        protected override void OnColumnWidthChanged(DataGridViewColumnEventArgs e)
        {
            base.OnColumnWidthChanged(e);
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (this.Columns.Count == 0)
                return;

            int rowHeight = Math.Max(22, this.RowTemplate.Height);
            int startY = this.ColumnHeadersVisible ? this.ColumnHeadersHeight : 0;

            if (this.Rows.Count > 0)
            {
                int lastRowIndex = this.Rows.Count - 1;
                Rectangle lastRect = this.GetRowDisplayRectangle(lastRowIndex, true);
                if (!lastRect.IsEmpty && lastRect.Bottom > startY)
                {
                    startY = lastRect.Bottom;
                }
                else if (this.FirstDisplayedScrollingRowIndex >= 0)
                {
                    int displayed = this.DisplayedRowCount(false);
                    if (displayed <= 0)
                        return;

                    int lastVisible = Math.Min(lastRowIndex, this.FirstDisplayedScrollingRowIndex + displayed - 1);
                    Rectangle visRect = this.GetRowDisplayRectangle(lastVisible, false);
                    if (visRect.IsEmpty)
                        return;

                    startY = visRect.Bottom;
                }
                else
                {
                    return;
                }
            }

            int borderInset = this.BorderStyle == BorderStyle.FixedSingle ? 1 : 0;
            int bottomLimit = this.ClientSize.Height - (this.HorizontalScrollBar.Visible ? this.HorizontalScrollBar.Height : borderInset);
            if (startY >= bottomLimit)
                return;

            int vScrollWidth = this.VerticalScrollBar.Visible ? this.VerticalScrollBar.Width : 0;
            int rowHeaderWidth = this.RowHeadersVisible ? this.RowHeadersWidth : 0;
            int leftEdge;
            int rightLimit;

            if (this.RightToLeft == RightToLeft.Yes)
            {
                leftEdge = Math.Max(borderInset, vScrollWidth);
                rightLimit = this.ClientSize.Width - Math.Max(borderInset, rowHeaderWidth);
            }
            else
            {
                leftEdge = Math.Max(borderInset, rowHeaderWidth);
                rightLimit = this.ClientSize.Width - Math.Max(borderInset, vScrollWidth);
            }

            if (rightLimit <= leftEdge)
                return;

            var oldClip = e.Graphics.Clip;
            e.Graphics.SetClip(new Rectangle(leftEdge, startY, rightLimit - leftEdge, bottomLimit - startY));

            try
            {
                using (var altBrush = new SolidBrush(Color.FromArgb(248, 250, 252)))
                using (var linePen = new Pen(Color.FromArgb(226, 232, 240), 1f))
                {
                    int rowIdx = this.Rows.Count;
                    for (int y = startY; y < bottomLimit; y += rowHeight)
                    {
                        int h = Math.Min(rowHeight, bottomLimit - y);
                        if (rowIdx % 2 == 1)
                            e.Graphics.FillRectangle(altBrush, leftEdge, y, rightLimit - leftEdge, h);

                        int lineY = y + rowHeight - 1;
                        if (lineY < bottomLimit)
                            e.Graphics.DrawLine(linePen, leftEdge, lineY, rightLimit, lineY);

                        rowIdx++;
                    }

                    // رسم الفواصل العمودية مطابقةً تماماً لعرض الأعمدة الظاهرة
                    foreach (DataGridViewColumn col in this.Columns)
                    {
                        if (!col.Visible) continue;
                        Rectangle colRect = this.GetColumnDisplayRectangle(col.Index, true);
                        if (colRect.IsEmpty || colRect.Width <= 0) continue;

                        if (this.RightToLeft == RightToLeft.Yes)
                        {
                            if (colRect.Left >= leftEdge && colRect.Left <= rightLimit)
                                e.Graphics.DrawLine(linePen, colRect.Left, startY, colRect.Left, bottomLimit);
                        }
                        else
                        {
                            int rx = colRect.Right - 1;
                            if (rx >= leftEdge && rx <= rightLimit)
                                e.Graphics.DrawLine(linePen, rx, startY, rx, bottomLimit);
                        }
                    }
                }
            }
            finally
            {
                e.Graphics.Clip = oldClip;
            }
        }
    }
}