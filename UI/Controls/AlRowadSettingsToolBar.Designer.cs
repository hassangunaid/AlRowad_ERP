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
            // 
            // btn_Close
            // 
            this.btn_Close.AccessibleName = "خروج";
            this.btn_Close.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_Close.IconChar = FontAwesome.Sharp.IconChar.Minus;
            this.btn_Close.IconColor = System.Drawing.Color.Blue;
            this.btn_Close.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btn_Close.Location = new System.Drawing.Point(16, 9);
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.Size = new System.Drawing.Size(53, 48);
            this.btn_Close.TabIndex = 10;
            this.btn_Close.UseVisualStyleBackColor = false;
            // 
            // btn_Cancel
            // 
            this.btn_Cancel.AccessibleName = "تراجع";
            this.btn_Cancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Cancel.IconChar = FontAwesome.Sharp.IconChar.FileUpload;
            this.btn_Cancel.IconColor = System.Drawing.Color.Blue;
            this.btn_Cancel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btn_Cancel.Location = new System.Drawing.Point(348, 9);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(53, 48);
            this.btn_Cancel.TabIndex = 8;
            this.btn_Cancel.UseVisualStyleBackColor = false;
            // 
            // btn_Save
            // 
            this.btn_Save.AccessibleName = "حفظ";
            this.btn_Save.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Save.IconChar = FontAwesome.Sharp.IconChar.FloppyDisk;
            this.btn_Save.IconColor = System.Drawing.Color.Blue;
            this.btn_Save.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btn_Save.Location = new System.Drawing.Point(418, 9);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(53, 48);
            this.btn_Save.TabIndex = 6;
            this.btn_Save.UseVisualStyleBackColor = false;
            // 
            // btn_Edit
            // 
            this.btn_Edit.AccessibleName = "تعديل";
            this.btn_Edit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Edit.IconChar = FontAwesome.Sharp.IconChar.FilePen;
            this.btn_Edit.IconColor = System.Drawing.Color.Blue;
            this.btn_Edit.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btn_Edit.Location = new System.Drawing.Point(488, 9);
            this.btn_Edit.Name = "btn_Edit";
            this.btn_Edit.Size = new System.Drawing.Size(53, 48);
            this.btn_Edit.TabIndex = 5;
            this.btn_Edit.UseVisualStyleBackColor = false;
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

        #endregion

        private System.Windows.Forms.Panel pnlContainer;
        public FontAwesome.Sharp.IconButton btn_Edit;
        public FontAwesome.Sharp.IconButton btn_Save;
        public FontAwesome.Sharp.IconButton btn_Cancel;
        public FontAwesome.Sharp.IconButton btn_Close;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}