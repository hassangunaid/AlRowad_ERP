namespace AlRowadERP.UI.Themes
{
    partial class Frm_ThemeManager
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.DataGridView themesGrid;
        private System.Windows.Forms.TableLayoutPanel editorLayout;
        private System.Windows.Forms.Label lblThemeName;
        private System.Windows.Forms.TextBox txtThemeName;
        private System.Windows.Forms.CheckBox chkIsActive;
        private System.Windows.Forms.Label lblDefaultStatus;
        private System.Windows.Forms.GroupBox appearanceGroup;
        private System.Windows.Forms.ComboBox cmbFontFamily;
        private System.Windows.Forms.NumericUpDown numFontSize;
        private System.Windows.Forms.NumericUpDown numGridRowHeight;
        private System.Windows.Forms.Button btnPrimaryColor;
        private System.Windows.Forms.Button btnBackgroundColor;
        private System.Windows.Forms.Button btnSurfaceColor;
        private System.Windows.Forms.Button btnTextOnPrimary;
        private System.Windows.Forms.Button btnTextPrimary;
        private System.Windows.Forms.GroupBox previewGroup;
        private System.Windows.Forms.Panel previewPanel;
        private System.Windows.Forms.Label lblPreview;
        private System.Windows.Forms.TextBox txtPreview;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.FlowLayoutPanel actionsPanel;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSetDefault;
        private System.Windows.Forms.Button btnRefresh;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.themesGrid = new System.Windows.Forms.DataGridView();
            this.editorLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblThemeName = new System.Windows.Forms.Label();
            this.txtThemeName = new System.Windows.Forms.TextBox();
            this.chkIsActive = new System.Windows.Forms.CheckBox();
            this.lblDefaultStatus = new System.Windows.Forms.Label();
            this.appearanceGroup = new System.Windows.Forms.GroupBox();
            this.cmbFontFamily = new System.Windows.Forms.ComboBox();
            this.numFontSize = new System.Windows.Forms.NumericUpDown();
            this.numGridRowHeight = new System.Windows.Forms.NumericUpDown();
            this.btnPrimaryColor = new System.Windows.Forms.Button();
            this.btnBackgroundColor = new System.Windows.Forms.Button();
            this.btnSurfaceColor = new System.Windows.Forms.Button();
            this.btnTextOnPrimary = new System.Windows.Forms.Button();
            this.btnTextPrimary = new System.Windows.Forms.Button();
            this.previewGroup = new System.Windows.Forms.GroupBox();
            this.previewPanel = new System.Windows.Forms.Panel();
            this.lblPreview = new System.Windows.Forms.Label();
            this.txtPreview = new System.Windows.Forms.TextBox();
            this.btnPreview = new System.Windows.Forms.Button();
            this.actionsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSetDefault = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.themesGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFontSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGridRowHeight)).BeginInit();
            this.splitMain.SuspendLayout();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.appearanceGroup.SuspendLayout();
            this.previewPanel.SuspendLayout();
            this.previewGroup.SuspendLayout();
            this.editorLayout.SuspendLayout();
            this.actionsPanel.SuspendLayout();
            this.SuspendLayout();

            this.Text = "إدارة الثيمات والألوان والخطوط";
            this.Name = "Frm_ThemeManager";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.MinimumSize = new System.Drawing.Size(900, 620);
            this.ClientSize = new System.Drawing.Size(1120, 760);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitMain.SplitterDistance = 350;
            this.splitMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.splitMain.Panel1.Padding = new System.Windows.Forms.Padding(8);
            this.splitMain.Panel1.Controls.Add(this.themesGrid);
            this.splitMain.Panel2.Padding = new System.Windows.Forms.Padding(8);
            this.splitMain.Panel2.AutoScroll = true;

            this.themesGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.themesGrid.AllowUserToAddRows = false;
            this.themesGrid.AllowUserToDeleteRows = false;
            this.themesGrid.AllowUserToResizeRows = false;
            this.themesGrid.MultiSelect = false;
            this.themesGrid.ReadOnly = true;
            this.themesGrid.RowHeadersVisible = false;
            this.themesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.themesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.themesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[]
            {
                new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "ThemeId", HeaderText = "المعرف", Visible = false },
                new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "ThemeName", HeaderText = "اسم الثيم", FillWeight = 48 },
                new System.Windows.Forms.DataGridViewCheckBoxColumn { Name = "IsActive", HeaderText = "نشط", FillWeight = 20 },
                new System.Windows.Forms.DataGridViewCheckBoxColumn { Name = "IsDefault", HeaderText = "افتراضي", FillWeight = 25 },
                new System.Windows.Forms.DataGridViewCheckBoxColumn { Name = "IsPredefined", HeaderText = "مضمّن", FillWeight = 20 }
            });

            this.editorLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.editorLayout.AutoSize = true;
            this.editorLayout.ColumnCount = 2;
            this.editorLayout.RowCount = 3;
            this.editorLayout.Padding = new System.Windows.Forms.Padding(4);
            this.editorLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150));
            this.editorLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100));
            this.editorLayout.Controls.Add(this.lblThemeName, 0, 0);
            this.editorLayout.Controls.Add(this.txtThemeName, 1, 0);
            this.editorLayout.Controls.Add(this.chkIsActive, 1, 1);
            this.editorLayout.Controls.Add(this.lblDefaultStatus, 1, 2);

            this.lblThemeName.Text = "اسم الثيم";
            this.lblThemeName.AutoSize = true;
            this.lblThemeName.Anchor = System.Windows.Forms.AnchorStyles.Right;

            this.txtThemeName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkIsActive.Text = "الثيم نشط ومتاح للاستخدام";
            this.chkIsActive.AutoSize = true;
            this.lblDefaultStatus.Text = "لا";
            this.lblDefaultStatus.AutoSize = true;

            this.appearanceGroup.Text = "الألوان والخطوط";
            this.appearanceGroup.Dock = System.Windows.Forms.DockStyle.Top;
            this.appearanceGroup.AutoSize = true;
            this.appearanceGroup.Padding = new System.Windows.Forms.Padding(12);

            var appearanceLayout = new System.Windows.Forms.TableLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2
            };
            appearanceLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150));
            appearanceLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100));

            AddAppearanceRow(appearanceLayout, "اللون الرئيسي", this.btnPrimaryColor,
                System.Drawing.Color.SteelBlue, AlRowad_ERP.Core.Constants.ThemeTokens.PrimaryColor);
            AddAppearanceRow(appearanceLayout, "خلفية الشاشة", this.btnBackgroundColor,
                System.Drawing.SystemColors.Control, AlRowad_ERP.Core.Constants.ThemeTokens.BackgroundColor);
            AddAppearanceRow(appearanceLayout, "سطح الحقول", this.btnSurfaceColor,
                System.Drawing.Color.White, AlRowad_ERP.Core.Constants.ThemeTokens.SurfaceColor);
            AddAppearanceRow(appearanceLayout, "نص الأزرار", this.btnTextOnPrimary,
                System.Drawing.Color.White, AlRowad_ERP.Core.Constants.ThemeTokens.TextOnPrimary);
            AddAppearanceRow(appearanceLayout, "لون النص", this.btnTextPrimary,
                System.Drawing.Color.Black, AlRowad_ERP.Core.Constants.ThemeTokens.TextPrimary);
            AddAppearanceRow(appearanceLayout, "نوع الخط", this.cmbFontFamily);
            AddAppearanceRow(appearanceLayout, "حجم الخط", this.numFontSize);
            AddAppearanceRow(appearanceLayout, "ارتفاع صفوف الجداول", this.numGridRowHeight);

            this.cmbFontFamily.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFontFamily.Dock = System.Windows.Forms.DockStyle.Fill;
            ConfigureNumeric(this.numFontSize, 8, 24, 10);
            ConfigureNumeric(this.numGridRowHeight, 18, 80, 28);

            this.appearanceGroup.Controls.Add(appearanceLayout);

            this.previewGroup.Text = "معاينة مباشرة";
            this.previewGroup.Dock = System.Windows.Forms.DockStyle.Top;
            this.previewGroup.Height = 150;
            this.previewGroup.Padding = new System.Windows.Forms.Padding(12);
            this.previewPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewPanel.Padding = new System.Windows.Forms.Padding(8);
            this.lblPreview.Text = "نص معاينة للثيم";
            this.lblPreview.AutoSize = true;
            this.txtPreview.Text = "نص داخل حقل";
            this.txtPreview.Width = 220;
            this.btnPreview.Text = "زر معاينة";
            this.btnPreview.AutoSize = true;

            var previewFlow = new System.Windows.Forms.FlowLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft,
                WrapContents = false
            };
            previewFlow.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblPreview, this.txtPreview, this.btnPreview
            });
            this.previewPanel.Controls.Add(previewFlow);
            this.previewGroup.Controls.Add(this.previewPanel);

            var editorContainer = new System.Windows.Forms.Panel
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                AutoScroll = true
            };
            editorContainer.Controls.Add(this.previewGroup);
            editorContainer.Controls.Add(this.appearanceGroup);
            editorContainer.Controls.Add(this.editorLayout);
            this.splitMain.Panel2.Controls.Add(editorContainer);

            this.actionsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.actionsPanel.Height = 58;
            this.actionsPanel.Padding = new System.Windows.Forms.Padding(8);
            this.actionsPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;

            ConfigureActionButton(this.btnNew, "ثيم جديد");
            ConfigureActionButton(this.btnEdit, "تعديل");
            ConfigureActionButton(this.btnSave, "حفظ");
            ConfigureActionButton(this.btnCancel, "إلغاء");
            ConfigureActionButton(this.btnSetDefault, "تعيين كافتراضي");
            ConfigureActionButton(this.btnRefresh, "تحديث القائمة");
            this.actionsPanel.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.btnNew, this.btnEdit, this.btnSave, this.btnCancel,
                this.btnSetDefault, this.btnRefresh
            });

            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.actionsPanel);

            ((System.ComponentModel.ISupportInitialize)(this.themesGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFontSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGridRowHeight)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            this.appearanceGroup.ResumeLayout(false);
            this.previewPanel.ResumeLayout(false);
            this.previewGroup.ResumeLayout(false);
            this.editorLayout.ResumeLayout(false);
            this.editorLayout.PerformLayout();
            this.actionsPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private static void ConfigureNumeric(System.Windows.Forms.NumericUpDown control,
            decimal minimum, decimal maximum, decimal initial)
        {
            control.Minimum = minimum;
            control.Maximum = maximum;
            control.Value = initial;
            control.Width = 120;
        }

        private static void AddAppearanceRow(System.Windows.Forms.TableLayoutPanel layout,
            string caption, System.Windows.Forms.Control editor)
        {
            int row = layout.RowCount++;
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            layout.Controls.Add(new System.Windows.Forms.Label
            {
                Text = caption,
                AutoSize = true,
                Anchor = System.Windows.Forms.AnchorStyles.Right,
                Margin = new System.Windows.Forms.Padding(4, 8, 8, 8)
            }, 0, row);
            layout.Controls.Add(editor, 1, row);
            editor.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        }

        private static void AddAppearanceRow(System.Windows.Forms.TableLayoutPanel layout,
            string caption, System.Windows.Forms.Button button, System.Drawing.Color color, string token)
        {
            button.Text = System.Drawing.ColorTranslator.ToHtml(color);
            button.BackColor = color;
            button.ForeColor = color.GetBrightness() < 0.5
                ? System.Drawing.Color.White
                : System.Drawing.Color.Black;
            button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            button.Width = 140;
            button.Height = 34;
            button.Tag = token;
            AddAppearanceRow(layout, caption, button);
        }

        private static void ConfigureActionButton(System.Windows.Forms.Button button, string text)
        {
            button.Text = text;
            button.AutoSize = true;
            button.Height = 36;
        }
    }
}
