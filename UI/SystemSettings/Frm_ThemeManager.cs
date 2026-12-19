using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Entities;
using AlRowad_ERP.Data;
using AlRowad_ERP.UI.Base;
using AlRowad_ERP.UI.Engines;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowadERP.UI.Themes
{
    public partial class Frm_ThemeManager : BaseForm
    {
        private readonly DataGridView _themesGrid = new DataGridView();
        private readonly TextBox _themeName = new TextBox();
        private readonly CheckBox _isActive = new CheckBox();
        private readonly Label _defaultStatus = new Label();
        private readonly ComboBox _fontFamily = new ComboBox();
        private readonly NumericUpDown _fontSize = new NumericUpDown();
        private readonly NumericUpDown _gridRowHeight = new NumericUpDown();
        private readonly Dictionary<string, Button> _colorButtons =
            new Dictionary<string, Button>();
        private readonly Button _newButton = new Button();
        private readonly Button _editButton = new Button();
        private readonly Button _saveButton = new Button();
        private readonly Button _cancelButton = new Button();
        private readonly Button _setDefaultButton = new Button();
        private readonly Button _refreshButton = new Button();
        private readonly Panel _previewPanel = new Panel();
        private readonly Label _previewLabel = new Label();
        private readonly Button _previewButton = new Button();
        private readonly TextBox _previewTextBox = new TextBox();

        private int _selectedThemeId;
        private int _selectionRequest;
        private bool _isLoading;
        private bool _isEditing;
        private Font _previewFont;

        public Frm_ThemeManager()
        {
            InitializeComponent();
            BuildInterface();
            SetEditing(false);
            Load += Frm_ThemeManager_Load;
            FormClosing += Frm_ThemeManager_FormClosing;
        }

        private async void Frm_ThemeManager_Load(object sender, EventArgs e)
        {
            try
            {
                LoadSystemFonts();
                await LoadThemesAsync();
                SetEditing(false);
                ApplyPreview();
            }
            catch (Exception ex)
            {
                ShowError("تعذر تحميل إعدادات الثيمات.", ex);
            }
        }

        private void BuildInterface()
        {
            SuspendLayout();
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            MinimumSize = new Size(900, 620);
            Size = new Size(1120, 760);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "إدارة الثيمات والألوان والخطوط";

            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                FixedPanel = FixedPanel.Panel1,
                SplitterDistance = 350,
                BorderStyle = BorderStyle.FixedSingle
            };

            BuildThemesGrid();
            split.Panel1.Padding = new Padding(8);
            split.Panel1.Controls.Add(_themesGrid);

            var editorScroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(12)
            };
            editorScroll.Controls.Add(BuildEditor());
            split.Panel2.Padding = new Padding(8);
            split.Panel2.Controls.Add(editorScroll);

            var actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 58,
                Padding = new Padding(8),
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false
            };

            ConfigureActionButton(_newButton, "ثيم جديد", OnNewTheme);
            ConfigureActionButton(_editButton, "تعديل", OnEditTheme);
            ConfigureActionButton(_saveButton, "حفظ", OnSaveTheme);
            ConfigureActionButton(_cancelButton, "إلغاء", OnCancelEdit);
            ConfigureActionButton(_setDefaultButton, "تعيين كافتراضي", OnSetDefaultTheme);
            ConfigureActionButton(_refreshButton, "تحديث القائمة", OnRefreshThemes);

            actions.Controls.AddRange(new Control[]
            {
                _newButton, _editButton, _saveButton, _cancelButton,
                _setDefaultButton, _refreshButton
            });

            Controls.Add(split);
            Controls.Add(actions);
            ResumeLayout(true);

            _themesGrid.SelectionChanged += ThemesGrid_SelectionChanged;
            _themeName.TextChanged += (s, e) => ApplyPreview();
            _fontFamily.SelectedIndexChanged += (s, e) => ApplyPreview();
            _fontSize.ValueChanged += (s, e) => ApplyPreview();
            _gridRowHeight.ValueChanged += (s, e) => ApplyPreview();
        }

        private void BuildThemesGrid()
        {
            _themesGrid.Dock = DockStyle.Fill;
            _themesGrid.ReadOnly = true;
            _themesGrid.AllowUserToAddRows = false;
            _themesGrid.AllowUserToDeleteRows = false;
            _themesGrid.AllowUserToResizeRows = false;
            _themesGrid.MultiSelect = false;
            _themesGrid.RowHeadersVisible = false;
            _themesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _themesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _themesGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ThemeId",
                Visible = false
            });
            _themesGrid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ThemeName",
                HeaderText = "اسم الثيم",
                FillWeight = 48
            });
            _themesGrid.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "IsActive",
                HeaderText = "نشط",
                FillWeight = 20
            });
            _themesGrid.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "IsDefault",
                HeaderText = "افتراضي",
                FillWeight = 25
            });
            _themesGrid.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "IsPredefined",
                HeaderText = "مضمّن",
                FillWeight = 20
            });
        }

        private Control BuildEditor()
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2,
                RowCount = 4,
                Padding = new Padding(4)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            _themeName.Dock = DockStyle.Fill;
            _isActive.Text = "الثيم نشط ومتاح للاستخدام";
            _isActive.AutoSize = true;
            _defaultStatus.AutoSize = true;

            AddEditorRow(layout, "اسم الثيم", _themeName);
            AddEditorRow(layout, "الحالة", _isActive);
            AddEditorRow(layout, "الثيم الافتراضي", _defaultStatus);

            var appearance = new GroupBox
            {
                Text = "الألوان والخطوط",
                Dock = DockStyle.Top,
                AutoSize = true,
                Padding = new Padding(12)
            };
            var appearanceLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2,
                RowCount = 0
            };
            appearanceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            appearanceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            AddEditorRow(appearanceLayout, "اللون الرئيسي", AddColorButton(ThemeTokens.PrimaryColor, Color.SteelBlue));
            AddEditorRow(appearanceLayout, "خلفية الشاشة", AddColorButton(ThemeTokens.BackgroundColor, SystemColors.Control));
            AddEditorRow(appearanceLayout, "سطح الحقول", AddColorButton(ThemeTokens.SurfaceColor, Color.White));
            AddEditorRow(appearanceLayout, "نص الأزرار", AddColorButton(ThemeTokens.TextOnPrimary, Color.White));
            AddEditorRow(appearanceLayout, "لون النص", AddColorButton(ThemeTokens.TextPrimary, Color.Black));

            _fontFamily.DropDownStyle = ComboBoxStyle.DropDownList;
            _fontFamily.Dock = DockStyle.Fill;
            AddEditorRow(appearanceLayout, "نوع الخط", _fontFamily);

            ConfigureNumeric(_fontSize, 8, 24, 10);
            AddEditorRow(appearanceLayout, "حجم الخط", _fontSize);

            ConfigureNumeric(_gridRowHeight, 18, 80, 28);
            AddEditorRow(appearanceLayout, "ارتفاع صفوف الجداول", _gridRowHeight);

            appearance.Controls.Add(appearanceLayout);
            layout.Controls.Add(appearance, 0, 3);
            layout.SetColumnSpan(appearance, 2);

            var preview = new GroupBox
            {
                Text = "معاينة مباشرة",
                Dock = DockStyle.Top,
                Height = 150,
                Padding = new Padding(12)
            };
            _previewPanel.Dock = DockStyle.Fill;
            _previewPanel.Padding = new Padding(12);
            _previewLabel.AutoSize = true;
            _previewLabel.Text = "نص معاينة للثيم";
            _previewTextBox.Width = 220;
            _previewTextBox.Text = "نص داخل حقل";
            _previewButton.Text = "زر معاينة";
            _previewButton.AutoSize = true;

            var previewFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(8),
                AutoScroll = true
            };
            previewFlow.Controls.AddRange(new Control[]
            {
                _previewLabel, _previewTextBox, _previewButton
            });
            _previewPanel.Controls.Add(previewFlow);
            preview.Controls.Add(_previewPanel);

            var container = new Panel
            {
                Dock = DockStyle.Top,
                AutoSize = true
            };
            container.Controls.Add(preview);
            container.Controls.Add(layout);

            return container;
        }

        private Button AddColorButton(string token, Color initialColor)
        {
            var button = new Button
            {
                Text = ColorTranslator.ToHtml(initialColor),
                BackColor = initialColor,
                ForeColor = GetContrastingColor(initialColor),
                Width = 140,
                Height = 34,
                Tag = token,
                FlatStyle = FlatStyle.Flat
            };
            button.Click += ChooseColor;
            _colorButtons[token] = button;
            return button;
        }

        private static void AddEditorRow(TableLayoutPanel layout, string label, Control editor)
        {
            int row = layout.RowCount++;
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var caption = new Label
            {
                Text = label,
                AutoSize = true,
                Anchor = AnchorStyles.Right,
                Margin = new Padding(4, 8, 8, 8)
            };
            editor.Margin = new Padding(4, 5, 4, 5);
            layout.Controls.Add(caption, 0, row);
            layout.Controls.Add(editor, 1, row);
        }

        private static void ConfigureNumeric(
            NumericUpDown control,
            decimal minimum,
            decimal maximum,
            decimal initialValue)
        {
            control.Minimum = minimum;
            control.Maximum = maximum;
            control.Value = initialValue;
            control.Width = 120;
        }

        private void ConfigureActionButton(Button button, string text, EventHandler handler)
        {
            button.Text = text;
            button.AutoSize = true;
            button.Height = 36;
            button.Click += handler;
        }

        private void LoadSystemFonts()
        {
            using (var collection = new InstalledFontCollection())
            {
                foreach (FontFamily family in collection.Families)
                {
                    _fontFamily.Items.Add(family.Name);
                    family.Dispose();
                }
            }

            SelectFont("Cairo");
        }

        private async Task LoadThemesAsync(int themeIdToSelect = 0)
        {
            _isLoading = true;
            try
            {
                List<ThemeEntity> themes = await ThemeRepository.GetAllThemesAsync();
                _themesGrid.Rows.Clear();

                foreach (ThemeEntity theme in themes)
                {
                    int rowIndex = _themesGrid.Rows.Add(
                        theme.ThemeID,
                        theme.ThemeName,
                        theme.IsActive,
                        theme.IsDefault,
                        theme.IsPredefined);

                    if (theme.ThemeID == themeIdToSelect)
                    {
                        _themesGrid.Rows[rowIndex].Selected = true;
                        _themesGrid.CurrentCell = _themesGrid.Rows[rowIndex].Cells["ThemeName"];
                    }
                }
            }
            finally
            {
                _isLoading = false;
            }

            if (themeIdToSelect > 0)
                await LoadThemeAsync(themeIdToSelect);
            else if (_themesGrid.Rows.Count > 0)
            {
                _themesGrid.Rows[0].Selected = true;
                _themesGrid.CurrentCell = _themesGrid.Rows[0].Cells["ThemeName"];
                await LoadThemeAsync(Convert.ToInt32(_themesGrid.Rows[0].Cells["ThemeId"].Value));
            }
            else
            {
                _selectedThemeId = 0;
                ClearEditor();
            }
        }

        private async void ThemesGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (_isLoading || _isEditing || _themesGrid.CurrentRow == null)
                return;

            int themeId = Convert.ToInt32(_themesGrid.CurrentRow.Cells["ThemeId"].Value);
            await LoadThemeAsync(themeId);
        }

        private async Task LoadThemeAsync(int themeId)
        {
            int request = ++_selectionRequest;
            try
            {
                ThemeEntity theme = await ThemeRepository.GetThemeAsync(themeId);
                if (request != _selectionRequest || theme == null)
                    return;

                _selectedThemeId = theme.ThemeID;
                _themeName.Text = theme.ThemeName;
                _isActive.Checked = theme.IsActive;
                _defaultStatus.Text = theme.IsDefault ? "نعم" : "لا";
                _defaultStatus.Tag = theme.IsDefault;
                SetColor(ThemeTokens.PrimaryColor, theme, Color.SteelBlue);
                SetColor(ThemeTokens.BackgroundColor, theme, SystemColors.Control);
                SetColor(ThemeTokens.SurfaceColor, theme, Color.White);
                SetColor(ThemeTokens.TextOnPrimary, theme, Color.White);
                SetColor(ThemeTokens.TextPrimary, theme, Color.Black);
                SelectFont(GetToken(theme, ThemeTokens.BaseFontFamily, ThemeTokens.FontFamily) ?? "Cairo");
                SetNumericValue(
                    _fontSize,
                    GetToken(theme, ThemeTokens.BaseFontSize, ThemeTokens.FontSize),
                    10);
                SetNumericValue(
                    _gridRowHeight,
                    GetToken(theme, ThemeTokens.GridRowHeight),
                    28);
                SetEditing(false);
                ApplyPreview();
            }
            catch (Exception ex)
            {
                ShowError("تعذر تحميل تفاصيل الثيم.", ex);
            }
        }

        private void OnNewTheme(object sender, EventArgs e)
        {
            _selectedThemeId = 0;
            _themesGrid.ClearSelection();
            ClearEditor();
            _themeName.Text = string.Empty;
            _isActive.Checked = true;
            _defaultStatus.Text = "لا - يمكن تعيينه افتراضياً بعد الحفظ";
            SetColorValue(ThemeTokens.PrimaryColor, Color.SteelBlue);
            SetColorValue(ThemeTokens.BackgroundColor, SystemColors.Control);
            SetColorValue(ThemeTokens.SurfaceColor, Color.White);
            SetColorValue(ThemeTokens.TextOnPrimary, Color.White);
            SetColorValue(ThemeTokens.TextPrimary, Color.Black);
            SelectFont("Cairo");
            _fontSize.Value = 10;
            _gridRowHeight.Value = 28;
            SetEditing(true);
            _themeName.Focus();
            ApplyPreview();
        }

        private void OnEditTheme(object sender, EventArgs e)
        {
            if (_selectedThemeId <= 0)
                return;

            SetEditing(true);
            _themeName.Focus();
        }

        private async void OnSaveTheme(object sender, EventArgs e)
        {
            if (!ValidateTheme())
                return;

            try
            {
                var theme = new ThemeEntity
                {
                    ThemeID = _selectedThemeId,
                    ThemeName = _themeName.Text.Trim(),
                    IsActive = _isActive.Checked,
                    IsPredefined = false
                };

                int savedId = await ThemeRepository.SaveThemeAsync(theme, BuildTokens());
                _selectedThemeId = savedId;
                SetEditing(false);
                await LoadThemesAsync(savedId);
                if (_defaultStatus.Tag is bool && (bool)_defaultStatus.Tag)
                {
                    await ThemeManager.ReloadAsync();
                    await RefreshOpenFormsAsync();
                }
                MessageBox.Show(
                    "تم حفظ الثيم بنجاح.",
                    "إدارة الثيمات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError("فشل حفظ الثيم. لم تُحفظ التغييرات.", ex);
            }
        }

        private async void OnSetDefaultTheme(object sender, EventArgs e)
        {
            if (_selectedThemeId <= 0)
                return;

            if (!_isActive.Checked)
            {
                MessageBox.Show(
                    "لا يمكن تعيين ثيم غير نشط كافتراضي.",
                    "إدارة الثيمات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (_isEditing)
            {
                MessageBox.Show(
                    "احفظ التعديلات أو ألغها قبل تعيين الثيم الافتراضي.",
                    "إدارة الثيمات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await ThemeRepository.SetDefaultThemeAsync(_selectedThemeId);
                await ThemeManager.ReloadAsync();
                await RefreshOpenFormsAsync();
                await LoadThemesAsync(_selectedThemeId);
                MessageBox.Show(
                    "تم تعيين الثيم الافتراضي وتطبيقه على النوافذ المفتوحة.",
                    "إدارة الثيمات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError("تعذر تعيين الثيم الافتراضي.", ex);
            }
        }

        private async Task RefreshOpenFormsAsync()
        {
            List<BaseForm> forms = Application.OpenForms
                .OfType<BaseForm>()
                .Where(form => !form.IsDisposed && !ReferenceEquals(form, this))
                .ToList();

            foreach (BaseForm form in forms)
                await form.RefreshThemeAsync();

            await RefreshThemeAsync();
        }

        private async void OnRefreshThemes(object sender, EventArgs e)
        {
            try
            {
                await LoadThemesAsync(_selectedThemeId);
            }
            catch (Exception ex)
            {
                ShowError("تعذر تحديث قائمة الثيمات.", ex);
            }
        }

        private void OnCancelEdit(object sender, EventArgs e)
        {
            SetEditing(false);
            if (_selectedThemeId > 0)
                _ = LoadThemeAsync(_selectedThemeId);
            else
                ClearEditor();
        }

        private bool ValidateTheme()
        {
            if (string.IsNullOrWhiteSpace(_themeName.Text))
            {
                MessageBox.Show(
                    "أدخل اسماً للثيم قبل الحفظ.",
                    "التحقق من البيانات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                _themeName.Focus();
                return false;
            }

            if (_fontFamily.SelectedItem == null)
            {
                MessageBox.Show(
                    "اختر نوع خط متوفراً على هذا الجهاز.",
                    "التحقق من البيانات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                _fontFamily.Focus();
                return false;
            }

            return true;
        }

        private List<ThemeTokenEntity> BuildTokens()
        {
            var tokens = new Dictionary<string, string>
            {
                { ThemeTokens.PrimaryColor, GetColorValue(ThemeTokens.PrimaryColor) },
                { ThemeTokens.BackgroundColor, GetColorValue(ThemeTokens.BackgroundColor) },
                { ThemeTokens.SurfaceColor, GetColorValue(ThemeTokens.SurfaceColor) },
                { ThemeTokens.TextOnPrimary, GetColorValue(ThemeTokens.TextOnPrimary) },
                { ThemeTokens.TextPrimary, GetColorValue(ThemeTokens.TextPrimary) },
                { ThemeTokens.BaseFontFamily, Convert.ToString(_fontFamily.SelectedItem) },
                { ThemeTokens.BaseFontSize, _fontSize.Value.ToString(System.Globalization.CultureInfo.InvariantCulture) },
                { ThemeTokens.GridRowHeight, _gridRowHeight.Value.ToString() },
                { ThemeTokens.FontFamily, Convert.ToString(_fontFamily.SelectedItem) },
                { ThemeTokens.FontSize, _fontSize.Value.ToString(System.Globalization.CultureInfo.InvariantCulture) }
            };

            return tokens.Select(token => new ThemeTokenEntity
            {
                TokenKey = token.Key,
                TokenValue = token.Value
            }).ToList();
        }

        private void ChooseColor(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null)
                return;

            using (var dialog = new ColorDialog
            {
                Color = button.BackColor,
                FullOpen = true,
                AnyColor = true
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                SetColorValue(Convert.ToString(button.Tag), dialog.Color);
                ApplyPreview();
            }
        }

        private void SetColor(string token, ThemeEntity theme, Color fallback)
        {
            string value = GetToken(theme, token);
            Color color = fallback;
            if (!string.IsNullOrWhiteSpace(value))
            {
                try
                {
                    color = ColorTranslator.FromHtml(value);
                }
                catch (ArgumentException)
                {
                    color = fallback;
                }
            }

            SetColorValue(token, color);
        }

        private void SetColorValue(string token, Color color)
        {
            Button button;
            if (!_colorButtons.TryGetValue(token, out button))
                return;

            button.BackColor = color;
            button.ForeColor = GetContrastingColor(color);
            button.Text = ColorTranslator.ToHtml(color);
        }

        private string GetColorValue(string token)
        {
            return ColorTranslator.ToHtml(_colorButtons[token].BackColor);
        }

        private static Color GetContrastingColor(Color color)
        {
            double luminance =
                (0.299 * color.R) + (0.587 * color.G) + (0.114 * color.B);
            return luminance >= 150 ? Color.Black : Color.White;
        }

        private static string GetToken(ThemeEntity theme, params string[] keys)
        {
            foreach (string key in keys)
            {
                string value;
                if (theme.Tokens.TryGetValue(key, out value) &&
                    !string.IsNullOrWhiteSpace(value))
                    return value;
            }

            return null;
        }

        private void SelectFont(string family)
        {
            int index = _fontFamily.Items.IndexOf(family);
            if (index < 0)
                index = _fontFamily.Items.IndexOf("Segoe UI");
            if (index < 0 && _fontFamily.Items.Count > 0)
                index = 0;
            _fontFamily.SelectedIndex = index;
        }

        private static void SetNumericValue(NumericUpDown control, string value, decimal fallback)
        {
            decimal parsed;
            if (!decimal.TryParse(value, System.Globalization.NumberStyles.Number,
                    System.Globalization.CultureInfo.InvariantCulture, out parsed) &&
                !decimal.TryParse(value, out parsed))
                parsed = fallback;

            control.Value = Math.Max(control.Minimum, Math.Min(control.Maximum, parsed));
        }

        private void ClearEditor()
        {
            _themeName.Clear();
            _isActive.Checked = false;
            _defaultStatus.Text = "لا";
            foreach (string token in _colorButtons.Keys.ToList())
                SetColorValue(token, Color.White);
            SelectFont("Cairo");
            _fontSize.Value = 10;
            _gridRowHeight.Value = 28;
            ApplyPreview();
        }

        private void SetEditing(bool editing)
        {
            _isEditing = editing;
            _themesGrid.Enabled = !editing;
            _themeName.ReadOnly = !editing;
            _isActive.Enabled = editing;
            _fontFamily.Enabled = editing;
            _fontSize.Enabled = editing;
            _gridRowHeight.Enabled = editing;
            foreach (Button button in _colorButtons.Values)
                button.Enabled = editing;

            _newButton.Enabled = !editing;
            _editButton.Enabled = !editing && _selectedThemeId > 0;
            _saveButton.Enabled = editing;
            _cancelButton.Enabled = editing;

            bool isDefault = _defaultStatus.Tag is bool && (bool)_defaultStatus.Tag;
            _setDefaultButton.Enabled =
                !editing && _selectedThemeId > 0 && _isActive.Checked && !isDefault;
        }

        private void ApplyPreview()
        {
            Color primary = _colorButtons.ContainsKey(ThemeTokens.PrimaryColor)
                ? _colorButtons[ThemeTokens.PrimaryColor].BackColor
                : Color.SteelBlue;
            Color background = _colorButtons.ContainsKey(ThemeTokens.BackgroundColor)
                ? _colorButtons[ThemeTokens.BackgroundColor].BackColor
                : SystemColors.Control;
            Color surface = _colorButtons.ContainsKey(ThemeTokens.SurfaceColor)
                ? _colorButtons[ThemeTokens.SurfaceColor].BackColor
                : Color.White;
            Color text = _colorButtons.ContainsKey(ThemeTokens.TextPrimary)
                ? _colorButtons[ThemeTokens.TextPrimary].BackColor
                : Color.Black;
            Color buttonText = _colorButtons.ContainsKey(ThemeTokens.TextOnPrimary)
                ? _colorButtons[ThemeTokens.TextOnPrimary].BackColor
                : Color.White;

            _previewPanel.BackColor = background;
            _previewLabel.ForeColor = text;
            _previewTextBox.BackColor = surface;
            _previewTextBox.ForeColor = text;
            _previewButton.BackColor = primary;
            _previewButton.ForeColor = buttonText;

            if (_fontFamily.SelectedItem != null)
            {
                Font nextFont;
                try
                {
                    nextFont = new Font(
                        Convert.ToString(_fontFamily.SelectedItem),
                        (float)_fontSize.Value);
                }
                catch (ArgumentException)
                {
                    nextFont = new Font("Segoe UI", (float)_fontSize.Value);
                }

                Font previousFont = _previewFont;
                _previewFont = nextFont;
                _previewLabel.Font = nextFont;
                _previewTextBox.Font = nextFont;
                _previewButton.Font = nextFont;
                if (previousFont != null)
                    previousFont.Dispose();
            }
        }

        private void Frm_ThemeManager_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isEditing)
            {
                DialogResult result = MessageBox.Show(
                    "هناك تعديلات غير محفوظة. هل تريد إغلاق الشاشة وإهمالها؟",
                    "تأكيد الإغلاق",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);
                if (result != DialogResult.Yes)
                    e.Cancel = true;
            }

            if (!e.Cancel)
            {
                _previewFont?.Dispose();
                _previewFont = null;
            }
        }

        private static void ShowError(string message, Exception exception)
        {
            DatabaseHelper.LogSystemError(exception.Message, exception.StackTrace, "Theme_Manager");
            MessageBox.Show(
                message + Environment.NewLine + exception.Message,
                "إدارة الثيمات",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
