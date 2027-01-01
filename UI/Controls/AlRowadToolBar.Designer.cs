namespace AlRowad_ERP.UI.Controls
{
    partial class AlRowadToolBar
    {
        private System.ComponentModel.IContainer components = null;

        public FontAwesome.Sharp.IconButton btn_Save;
        public FontAwesome.Sharp.IconButton btn_New;
        public FontAwesome.Sharp.IconButton btn_AddFrom;
        public FontAwesome.Sharp.IconButton btn_Edit;
        public FontAwesome.Sharp.IconButton btn_Delete;
        public FontAwesome.Sharp.IconButton btn_Search;
        public FontAwesome.Sharp.IconButton btn_Cancel;
        public FontAwesome.Sharp.IconButton btn_Print;
        public FontAwesome.Sharp.IconButton btn_Close;
        public FontAwesome.Sharp.IconButton btn_First;
        public FontAwesome.Sharp.IconButton btn_Prev;
        public FontAwesome.Sharp.IconButton btn_Next;
        public FontAwesome.Sharp.IconButton btn_Last;
        public FontAwesome.Sharp.IconButton btn_Lock;
        public FontAwesome.Sharp.IconButton tree_form;
        private System.Windows.Forms.ToolTip toolTip1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btn_Save = new FontAwesome.Sharp.IconButton();
            this.btn_New = new FontAwesome.Sharp.IconButton();
            this.btn_AddFrom = new FontAwesome.Sharp.IconButton();
            this.btn_Edit = new FontAwesome.Sharp.IconButton();
            this.btn_Delete = new FontAwesome.Sharp.IconButton();
            this.btn_Search = new FontAwesome.Sharp.IconButton();
            this.btn_Cancel = new FontAwesome.Sharp.IconButton();
            this.btn_Print = new FontAwesome.Sharp.IconButton();
            this.btn_Close = new FontAwesome.Sharp.IconButton();
            this.btn_First = new FontAwesome.Sharp.IconButton();
            this.btn_Prev = new FontAwesome.Sharp.IconButton();
            this.btn_Next = new FontAwesome.Sharp.IconButton();
            this.btn_Last = new FontAwesome.Sharp.IconButton();
            this.btn_Lock = new FontAwesome.Sharp.IconButton();
            this.tree_form = new FontAwesome.Sharp.IconButton();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.SuspendLayout();

            ConfigureOnyxToolButton(this.btn_AddFrom, "btn_AddFrom", "إضافة من", "إضافة / إنزال من مستند آخر", 918, 3);
            ConfigureOnyxToolButton(this.btn_New, "btn_New", "جديد", "إضافة سجل جديد (F6)", 870, 2);
            this.btn_New.Click += new System.EventHandler(this.btn_New_Click);
            ConfigureOnyxToolButton(this.btn_Edit, "btn_Edit", "تعديل", "تعديل السجل (F5)", 822, 4);
            ConfigureOnyxToolButton(this.btn_Search, "btn_Search", "بحث", "بحث (F9)", 774, 6);
            ConfigureOnyxToolButton(this.btn_Cancel, "btn_Cancel", "تراجع", "تراجع (F4)", 726, 7);
            ConfigureOnyxToolButton(this.btn_Save, "btn_Save", "حفظ", "حفظ (F10)", 678, 1);
            ConfigureOnyxToolButton(this.btn_Delete, "btn_Delete", "حذف", "حذف (Ctrl+D)", 630, 5);
            ConfigureOnyxToolButton(this.btn_Print, "btn_Print", "طباعة", "طباعة المستند", 582, 8);

            ConfigureOnyxToolButton(this.btn_First, "btn_First", "الأول", "السجل الأول", 488, 11);
            ConfigureOnyxToolButton(this.btn_Prev, "btn_Prev", "السابق", "السجل السابق", 440, 12);
            ConfigureOnyxToolButton(this.btn_Next, "btn_Next", "التالي", "السجل التالي", 392, 13);
            ConfigureOnyxToolButton(this.btn_Last, "btn_Last", "الأخير", "السجل الأخير", 344, 14);

            ConfigureOnyxToolButton(this.tree_form, "tree_form", "الانتقال السريع بين الشاشات", "الانتقال السريع بين الشاشات", 168, 10);
            ConfigureOnyxToolButton(this.btn_Lock, "btn_Lock", "تأمين النظام", "تأمين الشاشة والنظام (قفل)", 116, 15);
            ConfigureOnyxToolButton(this.btn_Close, "btn_Close", "خروج", "إغلاق الشاشة", 24, 9);

            // 
            // AlRowadToolBar
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.btn_Close);
            this.Controls.Add(this.btn_Lock);
            this.Controls.Add(this.tree_form);
            this.Controls.Add(this.btn_Last);
            this.Controls.Add(this.btn_Next);
            this.Controls.Add(this.btn_Prev);
            this.Controls.Add(this.btn_First);
            this.Controls.Add(this.btn_Print);
            this.Controls.Add(this.btn_Delete);
            this.Controls.Add(this.btn_Save);
            this.Controls.Add(this.btn_Cancel);
            this.Controls.Add(this.btn_Search);
            this.Controls.Add(this.btn_Edit);
            this.Controls.Add(this.btn_New);
            this.Controls.Add(this.btn_AddFrom);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Name = "AlRowadToolBar";
            this.Size = new System.Drawing.Size(984, 53);
            this.Load += new System.EventHandler(this.AlRowadToolBar_Load);
            this.ResumeLayout(false);
        }

        private void ConfigureOnyxToolButton(FontAwesome.Sharp.IconButton btn, string name, string accessibleName, string tooltip, int x, int tabIndex)
        {
            btn.AccessibleName = accessibleName;
            btn.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            btn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.IconChar = FontAwesome.Sharp.IconChar.None;
            btn.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            btn.Location = new System.Drawing.Point(x, 5);
            btn.Name = name;
            btn.Size = new System.Drawing.Size(42, 42);
            btn.TabIndex = tabIndex;
            btn.Tag = "THEME_IGNORE";
            btn.UseVisualStyleBackColor = false;
            this.toolTip1.SetToolTip(btn, tooltip);
        }
    }
}