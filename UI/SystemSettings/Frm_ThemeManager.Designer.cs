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

        // الخطوط والقياسات ووضع الثيم
        private System.Windows.Forms.ComboBox cmbThemeMode;
        private System.Windows.Forms.ComboBox cmbFontFamily;
        private System.Windows.Forms.NumericUpDown numFontSize;
        private System.Windows.Forms.NumericUpDown numGridRowHeight;

        // أزرار الألوان الأساسية واللوحات
        private System.Windows.Forms.Button btnPrimaryColor;
        private System.Windows.Forms.Button btnBackgroundColor;
        private System.Windows.Forms.Button btnPanelColor;
        private System.Windows.Forms.Button btnHighlightColor;
        private System.Windows.Forms.Button btnBorderColor;

        // أزرار النصوص والأزرار
        private System.Windows.Forms.Button btnTextPrimary;
        private System.Windows.Forms.Button btnTextSecondary;
        private System.Windows.Forms.Button btnTextOnPrimary;

        // أزرار حقول الإدخال وحالاتها
        private System.Windows.Forms.Button btnSurfaceColor;
        private System.Windows.Forms.Button btnInputReadOnlyBack;
        private System.Windows.Forms.Button btnInputRequiredBack;
        private System.Windows.Forms.Button btnInputErrorBack;

        // أزرار الجداول (DataGridView)
        private System.Windows.Forms.Button btnGridBackColor;
        private System.Windows.Forms.Button btnGridHeaderBack;
        private System.Windows.Forms.Button btnGridHeaderFore;
        private System.Windows.Forms.Button btnGridAltRowBack;
        private System.Windows.Forms.Button btnGridSelectionBack;
        private System.Windows.Forms.Button btnGridSelectionFore;

        // لوحة المعاينة المباشرة الموسّعة
        private System.Windows.Forms.GroupBox previewGroup;
        private System.Windows.Forms.Panel previewPanel;
        private System.Windows.Forms.Panel previewCardPanel;
        private System.Windows.Forms.Label lblPreview;
        private System.Windows.Forms.Label lblPreviewSecondary;
        private System.Windows.Forms.TextBox txtPreview;
        private System.Windows.Forms.TextBox txtPreviewReadOnly;
        private System.Windows.Forms.TextBox txtPreviewRequired;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.DataGridView dgvPreview;

        // شريط الإجراءات السفلي
        private System.Windows.Forms.FlowLayoutPanel actionsPanel;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSetDefault;
        private System.Windows.Forms.Button btnSetMyTheme;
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

            this.cmbThemeMode = new System.Windows.Forms.ComboBox();
            this.cmbFontFamily = new System.Windows.Forms.ComboBox();
            this.numFontSize = new System.Windows.Forms.NumericUpDown();
            this.numGridRowHeight = new System.Windows.Forms.NumericUpDown();

            this.btnPrimaryColor = new System.Windows.Forms.Button();
            this.btnBackgroundColor = new System.Windows.Forms.Button();
            this.btnPanelColor = new System.Windows.Forms.Button();
            this.btnHighlightColor = new System.Windows.Forms.Button();
            this.btnBorderColor = new System.Windows.Forms.Button();

            this.btnTextPrimary = new System.Windows.Forms.Button();
            this.btnTextSecondary = new System.Windows.Forms.Button();
            this.btnTextOnPrimary = new System.Windows.Forms.Button();

            this.btnSurfaceColor = new System.Windows.Forms.Button();
            this.btnInputReadOnlyBack = new System.Windows.Forms.Button();
            this.btnInputRequiredBack = new System.Windows.Forms.Button();
            this.btnInputErrorBack = new System.Windows.Forms.Button();

            this.btnGridBackColor = new System.Windows.Forms.Button();
            this.btnGridHeaderBack = new System.Windows.Forms.Button();
            this.btnGridHeaderFore = new System.Windows.Forms.Button();
            this.btnGridAltRowBack = new System.Windows.Forms.Button();
            this.btnGridSelectionBack = new System.Windows.Forms.Button();
            this.btnGridSelectionFore = new System.Windows.Forms.Button();

            this.previewGroup = new System.Windows.Forms.GroupBox();
            this.previewPanel = new System.Windows.Forms.Panel();
            this.previewCardPanel = new System.Windows.Forms.Panel();
            this.lblPreview = new System.Windows.Forms.Label();
            this.lblPreviewSecondary = new System.Windows.Forms.Label();
            this.txtPreview = new System.Windows.Forms.TextBox();
            this.txtPreviewReadOnly = new System.Windows.Forms.TextBox();
            this.txtPreviewRequired = new System.Windows.Forms.TextBox();
            this.btnPreview = new System.Windows.Forms.Button();
            this.dgvPreview = new System.Windows.Forms.DataGridView();

            this.actionsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSetDefault = new System.Windows.Forms.Button();
            this.btnSetMyTheme = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.themesGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFontSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGridRowHeight)).BeginInit();
            this.splitMain.SuspendLayout();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.appearanceGroup.SuspendLayout();
            this.previewCardPanel.SuspendLayout();
            this.previewPanel.SuspendLayout();
            this.previewGroup.SuspendLayout();
            this.editorLayout.SuspendLayout();
            this.actionsPanel.SuspendLayout();
            this.SuspendLayout();

            this.Text = "إدارة الثيمات والألوان والخطوط";
            this.Name = "Frm_ThemeManager";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.MinimumSize = new System.Drawing.Size(960, 560);
            this.ClientSize = new System.Drawing.Size(1180, 680);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitMain.SplitterDistance = 370;
            this.splitMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.splitMain.Panel1.Padding = new System.Windows.Forms.Padding(8);
            this.splitMain.Panel1.Controls.Add(this.themesGrid);
            this.splitMain.Panel2.Padding = new System.Windows.Forms.Padding(8);

            // جدول قائمة الثيمات
            this.themesGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.themesGrid.AllowUserToAddRows = false;
            this.themesGrid.AllowUserToDeleteRows = false;
            this.themesGrid.AllowUserToResizeRows = false;
            this.themesGrid.MultiSelect = false;
            this.themesGrid.ReadOnly = true;
            this.themesGrid.RowHeadersVisible = false;
            this.themesGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.themesGrid.ColumnHeadersHeight = 36;
            this.themesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.themesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.themesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[]
            {
                new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "ThemeId", HeaderText = "المعرف", Visible = false },
                new System.Windows.Forms.DataGridViewTextBoxColumn { Name = "ThemeName", HeaderText = "اسم الثيم", FillWeight = 50 },
                new System.Windows.Forms.DataGridViewCheckBoxColumn { Name = "IsActive", HeaderText = "نشط", FillWeight = 16 },
                new System.Windows.Forms.DataGridViewCheckBoxColumn { Name = "IsDefault", HeaderText = "افتراضي", FillWeight = 18 },
                new System.Windows.Forms.DataGridViewCheckBoxColumn { Name = "IsPredefined", HeaderText = "مضمّن", FillWeight = 16 }
            });

            // بيانات الثيم الأساسية
            this.editorLayout.Dock = System.Windows.Forms.DockStyle.Top;
            this.editorLayout.AutoSize = true;
            this.editorLayout.ColumnCount = 2;
            this.editorLayout.RowCount = 3;
            this.editorLayout.Padding = new System.Windows.Forms.Padding(4);
            this.editorLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180));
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

            // مجموعة الألوان والخطوط الموسّعة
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
            appearanceLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180));
            appearanceLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100));

            // القسم 1: الأساسية واللوحات
            AddSectionHeader(appearanceLayout, "── الألوان الأساسية والحاويات ──");
            AddAppearanceRow(appearanceLayout, "وضع الثيم", this.cmbThemeMode);
            AddAppearanceRow(appearanceLayout, "اللون الرئيسي", this.btnPrimaryColor,
                System.Drawing.Color.SteelBlue, AlRowad_ERP.Core.Constants.ThemeTokens.PrimaryColor);
            AddAppearanceRow(appearanceLayout, "خلفية الشاشة", this.btnBackgroundColor,
                System.Drawing.SystemColors.Control, AlRowad_ERP.Core.Constants.ThemeTokens.BackgroundColor);
            AddAppearanceRow(appearanceLayout, "خلفية اللوحات", this.btnPanelColor,
                System.Drawing.SystemColors.Control, AlRowad_ERP.Core.Constants.ThemeTokens.PanelColor);
            AddAppearanceRow(appearanceLayout, "لون الإبراز (Hover)", this.btnHighlightColor,
                System.Drawing.Color.CornflowerBlue, AlRowad_ERP.Core.Constants.ThemeTokens.HighlightColor);
            AddAppearanceRow(appearanceLayout, "لون الحدود والفواصل", this.btnBorderColor,
                System.Drawing.Color.Gray, AlRowad_ERP.Core.Constants.ThemeTokens.BorderColor);

            // القسم 2: النصوص والأزرار
            AddSectionHeader(appearanceLayout, "── النصوص والأزرار ──");
            AddAppearanceRow(appearanceLayout, "لون النص الأساسي", this.btnTextPrimary,
                System.Drawing.Color.Black, AlRowad_ERP.Core.Constants.ThemeTokens.TextPrimary);
            AddAppearanceRow(appearanceLayout, "لون النص الثانوي", this.btnTextSecondary,
                System.Drawing.Color.DimGray, AlRowad_ERP.Core.Constants.ThemeTokens.TextSecondary);
            AddAppearanceRow(appearanceLayout, "نص الأزرار", this.btnTextOnPrimary,
                System.Drawing.Color.White, AlRowad_ERP.Core.Constants.ThemeTokens.TextOnPrimary);

            // القسم 3: حقول الإدخال وحالاتها
            AddSectionHeader(appearanceLayout, "── حقول الإدخال وحالاتها ──");
            AddAppearanceRow(appearanceLayout, "سطح الحقول العادية", this.btnSurfaceColor,
                System.Drawing.Color.White, AlRowad_ERP.Core.Constants.ThemeTokens.SurfaceColor);
            AddAppearanceRow(appearanceLayout, "حقل مجمّد (للقراءة فقط)", this.btnInputReadOnlyBack,
                System.Drawing.SystemColors.Control, AlRowad_ERP.Core.Constants.ThemeTokens.InputReadOnlyBack);
            AddAppearanceRow(appearanceLayout, "الحقل الإجباري", this.btnInputRequiredBack,
                System.Drawing.Color.LightYellow, AlRowad_ERP.Core.Constants.ThemeTokens.InputRequiredBack);
            AddAppearanceRow(appearanceLayout, "حقل الخطأ / التنبيه", this.btnInputErrorBack,
                System.Drawing.Color.MistyRose, AlRowad_ERP.Core.Constants.ThemeTokens.InputErrorBack);

            // القسم 4: الجداول
            AddSectionHeader(appearanceLayout, "── جداول البيانات (DataGridView) ──");
            AddAppearanceRow(appearanceLayout, "خلفية الجدول", this.btnGridBackColor,
                System.Drawing.Color.White, AlRowad_ERP.Core.Constants.ThemeTokens.GridBackColor);
            AddAppearanceRow(appearanceLayout, "خلفية ترويسة الجدول", this.btnGridHeaderBack,
                System.Drawing.Color.SteelBlue, AlRowad_ERP.Core.Constants.ThemeTokens.GridHeaderBack);
            AddAppearanceRow(appearanceLayout, "نص ترويسة الجدول", this.btnGridHeaderFore,
                System.Drawing.Color.White, AlRowad_ERP.Core.Constants.ThemeTokens.GridHeaderFore);
            AddAppearanceRow(appearanceLayout, "خلفية الصف المتناوب", this.btnGridAltRowBack,
                System.Drawing.Color.WhiteSmoke, AlRowad_ERP.Core.Constants.ThemeTokens.GridAltRowBack);
            AddAppearanceRow(appearanceLayout, "خلفية السطر المحدد", this.btnGridSelectionBack,
                System.Drawing.Color.SteelBlue, AlRowad_ERP.Core.Constants.ThemeTokens.GridSelectionBack);
            AddAppearanceRow(appearanceLayout, "نص السطر المحدد", this.btnGridSelectionFore,
                System.Drawing.Color.White, AlRowad_ERP.Core.Constants.ThemeTokens.GridSelectionFore);

            // القسم 5: الخطوط والقياسات
            AddSectionHeader(appearanceLayout, "── الخطوط والقياسات ──");
            AddAppearanceRow(appearanceLayout, "نوع الخط", this.cmbFontFamily);
            AddAppearanceRow(appearanceLayout, "حجم الخط", this.numFontSize);
            AddAppearanceRow(appearanceLayout, "ارتفاع صفوف الجداول", this.numGridRowHeight);

            this.cmbThemeMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbThemeMode.Items.AddRange(new object[] { "Dark", "Light" });
            this.cmbThemeMode.SelectedIndex = 0;
            this.cmbThemeMode.Width = 140;

            this.cmbFontFamily.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFontFamily.Dock = System.Windows.Forms.DockStyle.Fill;
            ConfigureNumeric(this.numFontSize, 8, 24, 10);
            ConfigureNumeric(this.numGridRowHeight, 18, 80, 28);

            this.appearanceGroup.Controls.Add(appearanceLayout);

            // لوحة المعاينة المباشرة (معزولة عن ThemeManager عبر IgnoreTag)
            this.previewGroup.Text = "معاينة مباشرة";
            this.previewGroup.Dock = System.Windows.Forms.DockStyle.Top;
            this.previewGroup.Height = 215;
            this.previewGroup.Padding = new System.Windows.Forms.Padding(10);

            this.previewPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewPanel.Padding = new System.Windows.Forms.Padding(10);
            this.previewPanel.Tag = AlRowad_ERP.UI.Engines.ThemeManager.IgnoreTag;

            this.previewCardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewCardPanel.Padding = new System.Windows.Forms.Padding(8);
            this.previewCardPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            this.lblPreview.Text = "نص أساسي للمعاينة";
            this.lblPreview.AutoSize = true;
            this.lblPreviewSecondary.Text = "نص ثانوي توضيحي";
            this.lblPreviewSecondary.AutoSize = true;

            this.txtPreview.Text = "حقل إدخال عادي";
            this.txtPreview.Width = 140;
            this.txtPreviewReadOnly.Text = "حقل مجمّد";
            this.txtPreviewReadOnly.ReadOnly = true;
            this.txtPreviewReadOnly.Width = 110;
            this.txtPreviewRequired.Text = "حقل إجباري *";
            this.txtPreviewRequired.Width = 120;

            this.btnPreview.Text = "زر رئيسي";
            this.btnPreview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreview.AutoSize = true;

            var previewFlow = new System.Windows.Forms.FlowLayoutPanel
            {
                Dock = System.Windows.Forms.DockStyle.Top,
                Height = 44,
                FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft,
                WrapContents = true
            };
            previewFlow.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblPreview, this.lblPreviewSecondary,
                this.txtPreview, this.txtPreviewReadOnly, this.txtPreviewRequired,
                this.btnPreview
            });

            this.dgvPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPreview.AllowUserToAddRows = false;
            this.dgvPreview.AllowUserToDeleteRows = false;
            this.dgvPreview.ReadOnly = true;
            this.dgvPreview.RowHeadersVisible = false;
            this.dgvPreview.EnableHeadersVisualStyles = false;
            this.dgvPreview.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPreview.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPreview.Columns.Add("ColCode", "الكود");
            this.dgvPreview.Columns.Add("ColItem", "البيان");
            this.dgvPreview.Columns.Add("ColAmount", "المبلغ");
            this.dgvPreview.Rows.Add("001", "سطر تجريبي أول", "1,500.00");
            this.dgvPreview.Rows.Add("002", "سطر متناوب ثانٍ", "2,750.00");

            this.previewCardPanel.Controls.Add(this.dgvPreview);
            this.previewCardPanel.Controls.Add(previewFlow);
            this.previewPanel.Controls.Add(this.previewCardPanel);
            this.previewGroup.Controls.Add(this.previewPanel);

            // تثبيت الجزء العلوي (اسم الثيم + المعاينة المباشرة) وإبقاء التمرير فقط لإعدادات الألوان والخطوط
            var pinnedTopPanel = new System.Windows.Forms.Panel
            {
                Dock = System.Windows.Forms.DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
            };
            pinnedTopPanel.Controls.Add(this.previewGroup);
            pinnedTopPanel.Controls.Add(this.editorLayout);

            var appearanceScrollPanel = new System.Windows.Forms.Panel
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                AutoScroll = true,
                Padding = new System.Windows.Forms.Padding(0, 6, 0, 0)
            };
            appearanceScrollPanel.Controls.Add(this.appearanceGroup);

            this.splitMain.Panel2.Controls.Add(appearanceScrollPanel);
            this.splitMain.Panel2.Controls.Add(pinnedTopPanel);

            // شريط الإجراءات السفلي
            this.actionsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.actionsPanel.Height = 58;
            this.actionsPanel.Padding = new System.Windows.Forms.Padding(8);
            this.actionsPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;

            ConfigureActionButton(this.btnNew, "ثيم جديد");
            ConfigureActionButton(this.btnEdit, "تعديل");
            ConfigureActionButton(this.btnSave, "حفظ");
            ConfigureActionButton(this.btnCancel, "إلغاء");
            ConfigureActionButton(this.btnSetDefault, "تعيين كافتراضي للنظام");
            ConfigureActionButton(this.btnSetMyTheme, "تعيين كثيمي الخاص");
            ConfigureActionButton(this.btnRefresh, "تحديث القائمة");
            this.actionsPanel.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.btnNew, this.btnEdit, this.btnSave, this.btnCancel,
                this.btnSetDefault, this.btnSetMyTheme, this.btnRefresh
            });

            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.actionsPanel);

            ((System.ComponentModel.ISupportInitialize)(this.themesGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFontSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGridRowHeight)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            this.appearanceGroup.ResumeLayout(false);
            this.previewCardPanel.ResumeLayout(false);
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

        private static void AddSectionHeader(System.Windows.Forms.TableLayoutPanel layout, string title)
        {
            int row = layout.RowCount++;
            layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            var lbl = new System.Windows.Forms.Label
            {
                Text = title,
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold),
                Margin = new System.Windows.Forms.Padding(4, 12, 4, 6)
            };
            layout.Controls.Add(lbl, 0, row);
            layout.SetColumnSpan(lbl, 2);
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
            button.UseVisualStyleBackColor = false;
            button.Width = 140;
            button.Height = 32;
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