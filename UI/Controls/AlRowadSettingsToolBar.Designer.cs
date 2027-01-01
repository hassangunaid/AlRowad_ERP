namespace AlRowad_ERP.Controls
{
    partial class AlRowadSettingsToolBar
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlContainer = new System.Windows.Forms.Panel();
            this.btn_Close = new FontAwesome.Sharp.IconButton();
            this.btn_Lock = new FontAwesome.Sharp.IconButton();
            this.btn_Cancel = new FontAwesome.Sharp.IconButton();
            this.btn_Save = new FontAwesome.Sharp.IconButton();
            this.btn_Edit = new FontAwesome.Sharp.IconButton();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.pnlContainer.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlContainer
            // 
            this.pnlContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.pnlContainer.Controls.Add(this.btn_Close);
            this.pnlContainer.Controls.Add(this.btn_Lock);
            this.pnlContainer.Controls.Add(this.btn_Cancel);
            this.pnlContainer.Controls.Add(this.btn_Save);
            this.pnlContainer.Controls.Add(this.btn_Edit);
            this.pnlContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContainer.Location = new System.Drawing.Point(0, 0);
            this.pnlContainer.Margin = new System.Windows.Forms.Padding(4);
            this.pnlContainer.Name = "pnlContainer";
            this.pnlContainer.Padding = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pnlContainer.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.pnlContainer.Size = new System.Drawing.Size(563, 66);
            this.pnlContainer.TabIndex = 0;

            ConfigureOnyxSettingsButton(this.btn_Edit, "btn_Edit", "تعديل", "تعديل الإعدادات (F5)", 498, 5, System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            ConfigureOnyxSettingsButton(this.btn_Save, "btn_Save", "حفظ", "حفظ الإعدادات (F10)", 444, 6, System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            ConfigureOnyxSettingsButton(this.btn_Cancel, "btn_Cancel", "تراجع", "تراجع عن التعديلات (F4)", 390, 8, System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right);
            ConfigureOnyxSettingsButton(this.btn_Lock, "btn_Lock", "تأمين النظام", "تأمين الشاشة والنظام (قفل)", 70, 9, System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);
            ConfigureOnyxSettingsButton(this.btn_Close, "btn_Close", "خروج", "إغلاق الشاشة", 16, 10, System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left);

            // 
            // AlRowadSettingsToolBar
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.pnlContainer);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "AlRowadSettingsToolBar";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Size = new System.Drawing.Size(563, 66);
            this.pnlContainer.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private void ConfigureOnyxSettingsButton(
            FontAwesome.Sharp.IconButton btn,
            string name,
            string accessibleName,
            string tooltip,
            int x,
            int tabIndex,
            System.Windows.Forms.AnchorStyles anchor)
        {
            btn.AccessibleName = accessibleName;
            btn.Anchor = anchor;
            btn.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            btn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(203, 213, 225);
            btn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.IconChar = FontAwesome.Sharp.IconChar.None;
            btn.ImageAlign = System.Drawing.ContentAlignment.MiddleCenter;
            btn.Location = new System.Drawing.Point(x, 11);
            btn.Name = name;
            btn.Size = new System.Drawing.Size(44, 44);
            btn.TabIndex = tabIndex;
            btn.Tag = "THEME_IGNORE";
            btn.UseVisualStyleBackColor = false;
            this.toolTip1.SetToolTip(btn, tooltip);
        }

        #endregion

        private System.Windows.Forms.Panel pnlContainer;
        public FontAwesome.Sharp.IconButton btn_Edit;
        public FontAwesome.Sharp.IconButton btn_Save;
        public FontAwesome.Sharp.IconButton btn_Cancel;
        public FontAwesome.Sharp.IconButton btn_Lock;
        public FontAwesome.Sharp.IconButton btn_Close;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}