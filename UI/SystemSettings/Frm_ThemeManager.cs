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

using AlRowad_ERP.Core.Security;

namespace AlRowadERP.UI.Themes
{
    [ScreenPermission("إدارة النظام", "إدارة الشاشات والثيمات", SortOrder = 30)]
    public partial class Frm_ThemeManager : BaseForm
    {
        private int _selectedThemeId;
        private int _selectionRequest;
        private bool _isLoading;
        private bool _isEditing;
        private bool _isUpdatingColorCode;
        private bool _selectedIsPredefined;
        private Font _previewFont;

        private readonly Dictionary<string, TextBox> _colorCodeInputs =
            new Dictionary<string, TextBox>(StringComparer.Ordinal);
        private readonly Dictionary<string, Color> _currentColors =
            new Dictionary<string, Color>(StringComparer.Ordinal);

        public Frm_ThemeManager()
        {
            InitializeComponent();
            ConfigureInterface();
            SetEditing(false);
            this.Load += Frm_ThemeManager_Load;
            this.FormClosing += Frm_ThemeManager_FormClosing;
        }

        private async void Frm_ThemeManager_Load(object sender, EventArgs e)
        {
            try
            {
                LoadSystemFonts();
                await LoadThemesAsync();
                SetEditing(false);
                RestoreColorButtonsVisuals();
                ApplyPreview();
            }
            catch (Exception ex)
            {
                ShowError("تعذر تحميل إعدادات الثيمات.", ex);
            }
        }

        private void ConfigureInterface()
        {
            foreach (Button button in GetColorButtons())
            {
                button.Click += ChooseColor;
                AddColorCodeInput(button);
            }

            txtThemeName.TextChanged += (s, e) => ApplyPreview();
            cmbThemeMode.SelectedIndexChanged += (s, e) => ApplyPreview();
            cmbFontFamily.SelectedIndexChanged += (s, e) => ApplyPreview();
            numFontSize.ValueChanged += (s, e) => ApplyPreview();
            numGridRowHeight.ValueChanged += (s, e) => ApplyPreview();
            themesGrid.SelectionChanged += ThemesGrid_SelectionChanged;

            btnNew.Click += OnNewTheme;
            btnEdit.Click += OnEditTheme;
            btnSave.Click += OnSaveTheme;
            btnCancel.Click += OnCancelEdit;
            btnSetDefault.Click += OnSetDefaultTheme;
            btnSetMyTheme.Click += OnSetMyTheme;
            btnRefresh.Click += OnRefreshThemes;

            ApplyPreview();
        }

        private void LoadSystemFonts()
        {
            using (var collection = new InstalledFontCollection())
            {
                foreach (FontFamily family in collection.Families)
                    cmbFontFamily.Items.Add(family.Name);
            }

            SelectFont("Cairo");
        }

        private async Task LoadThemesAsync(int themeIdToSelect = 0)
        {
            _isLoading = true;
            try
            {
                List<ThemeEntity> themes = await ThemeRepository.GetAllThemesAsync();
                themesGrid.Rows.Clear();

                foreach (ThemeEntity theme in themes)
                {
                    int rowIndex = themesGrid.Rows.Add(
                        theme.ThemeID,
                        theme.ThemeName,
                        theme.IsActive,
                        theme.IsDefault,
                        theme.IsPredefined);

                    if (theme.ThemeID == themeIdToSelect)
                    {
                        themesGrid.Rows[rowIndex].Selected = true;
                        themesGrid.CurrentCell = themesGrid.Rows[rowIndex].Cells["ThemeName"];
                    }
                }
            }
            finally
            {
                _isLoading = false;
            }

            if (themeIdToSelect > 0)
            {
                await LoadThemeAsync(themeIdToSelect);
            }
            else if (themesGrid.Rows.Count > 0)
            {
                themesGrid.Rows[0].Selected = true;
                themesGrid.CurrentCell = themesGrid.Rows[0].Cells["ThemeName"];
                await LoadThemeAsync(Convert.ToInt32(themesGrid.Rows[0].Cells["ThemeId"].Value));
            }
            else
            {
                _selectedThemeId = 0;
                ClearEditor();
                SetEditing(true);
            }
        }

        private async void ThemesGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (_isLoading || _isEditing || themesGrid.CurrentRow == null)
                return;

            int themeId = Convert.ToInt32(themesGrid.CurrentRow.Cells["ThemeId"].Value);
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
                _selectedIsPredefined = theme.IsPredefined;
                txtThemeName.Text = theme.ThemeName;
                chkIsActive.Checked = theme.IsActive;
                lblDefaultStatus.Text = theme.IsDefault ? "نعم (الثيم الافتراضي للنظام)" : "لا";
                lblDefaultStatus.Tag = theme.IsDefault;

                string mode = GetToken(theme, ThemeTokens.ThemeMode) ?? "Dark";
                int modeIdx = cmbThemeMode.Items.IndexOf(mode);
                cmbThemeMode.SelectedIndex = modeIdx >= 0 ? modeIdx : 0;

                // الألوان الأساسية الخمسة
                Color primary = SetColor(ThemeTokens.PrimaryColor, theme, Color.SteelBlue);
                Color bg = SetColor(ThemeTokens.BackgroundColor, theme, SystemColors.Control);
                Color surface = SetColor(ThemeTokens.SurfaceColor, theme, Color.White);
                Color textOnPrimary = SetColor(ThemeTokens.TextOnPrimary, theme, Color.White);
                Color textPrimary = SetColor(ThemeTokens.TextPrimary, theme, Color.Black);

                // الألوان الموسّعة (مع افتراضيات ذكية مشتقة للثيمات القديمة)
                SetColor(ThemeTokens.PanelColor, theme, bg);
                SetColor(ThemeTokens.HighlightColor, theme, primary);
                SetColor(ThemeTokens.TextSecondary, theme, textPrimary);
                SetColor(ThemeTokens.BorderColor, theme, SystemColors.ControlDark);

                SetColor(ThemeTokens.InputReadOnlyBack, theme, SystemColors.Control);
                SetColor(ThemeTokens.InputRequiredBack, theme, Color.FromArgb(254, 249, 195));
                SetColor(ThemeTokens.InputErrorBack, theme, Color.MistyRose);

                SetColor(ThemeTokens.GridBackColor, theme, surface);
                SetColor(ThemeTokens.GridHeaderBack, theme, primary);
                SetColor(ThemeTokens.GridHeaderFore, theme, textOnPrimary);
                SetColor(ThemeTokens.GridAltRowBack, theme, surface);
                SetColor(ThemeTokens.GridSelectionBack, theme, primary);
                SetColor(ThemeTokens.GridSelectionFore, theme, textOnPrimary);

                SelectFont(GetToken(theme, ThemeTokens.BaseFontFamily, ThemeTokens.FontFamily) ?? "Cairo");
                SetNumericValue(numFontSize, GetToken(theme, ThemeTokens.BaseFontSize, ThemeTokens.FontSize), 10);
                SetNumericValue(numGridRowHeight, GetToken(theme, ThemeTokens.GridRowHeight), 28);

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
            _selectedIsPredefined = false;
            themesGrid.ClearSelection();
            txtThemeName.Text = string.Empty;
            chkIsActive.Checked = true;
            lblDefaultStatus.Text = "لا - يمكن تعيينه افتراضياً بعد الحفظ";
            lblDefaultStatus.Tag = false;
            cmbThemeMode.SelectedIndex = 0;

            ResetDefaultColors();
            SelectFont("Cairo");
            numFontSize.Value = 10;
            numGridRowHeight.Value = 28;

            SetEditing(true);
            txtThemeName.Focus();
            ApplyPreview();
        }

        private void OnEditTheme(object sender, EventArgs e)
        {
            if (_selectedThemeId <= 0)
                return;

            SetEditing(true);
            txtThemeName.Focus();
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
                    ThemeName = txtThemeName.Text.Trim(),
                    IsActive = chkIsActive.Checked,
                    IsPredefined = _selectedThemeId > 0 && _selectedIsPredefined
                };

                int savedId = await ThemeRepository.SaveThemeAsync(theme, BuildTokens());
                _selectedThemeId = savedId;
                SetEditing(false);
                await LoadThemesAsync(savedId);

                await ThemeManager.ReloadAsync();
                await RefreshOpenFormsAsync();

                MessageBox.Show(
                    "تم حفظ الثيم وتحديث المظهر بنجاح.",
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

            if (!chkIsActive.Checked)
            {
                MessageBox.Show("لا يمكن تعيين ثيم غير نشط كافتراضي.", "إدارة الثيمات",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_isEditing)
            {
                MessageBox.Show("احفظ التعديلات أو ألغها قبل تعيين الثيم الافتراضي.", "إدارة الثيمات",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await ThemeRepository.SetDefaultThemeAsync(_selectedThemeId);
                await ThemeManager.ReloadAsync();
                await RefreshOpenFormsAsync();
                await LoadThemesAsync(_selectedThemeId);

                MessageBox.Show(
                    "تم تعيين الثيم الافتراضي للنظام وتطبيقه على النوافذ المفتوحة.",
                    "إدارة الثيمات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError("تعذر تعيين الثيم الافتراضي.", ex);
            }
        }

        private async void OnSetMyTheme(object sender, EventArgs e)
        {
            if (_selectedThemeId <= 0 || _isEditing || !chkIsActive.Checked)
                return;

            int userId = SystemConstants.CurrentUser?.UserID ?? 0;
            if (userId <= 0)
            {
                MessageBox.Show("لم يتم التعرف على جلسة المستخدم الحالي.", "إدارة الثيمات",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                await ThemeRepository.SetUserThemeAsync(userId, _selectedThemeId);
                await ThemeManager.ReloadAsync();
                await RefreshOpenFormsAsync();

                MessageBox.Show(
                    "تم اعتماد هذا الثيم كثيم شخصي لحسابك وتطبيقه فوراً.",
                    "إدارة الثيمات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError("تعذر تعيين الثيم الشخصي.", ex);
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
            RestoreColorButtonsVisuals();
            ApplyPreview();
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
            if (string.IsNullOrWhiteSpace(txtThemeName.Text))
            {
                MessageBox.Show("أدخل اسماً للثيم قبل الحفظ.", "التحقق من البيانات",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtThemeName.Focus();
                return false;
            }

            bool isDefault = lblDefaultStatus.Tag is bool && (bool)lblDefaultStatus.Tag;
            if (isDefault && !chkIsActive.Checked)
            {
                MessageBox.Show("لا يمكن تعطيل الثيم الافتراضي قبل تعيين ثيم افتراضي آخر.", "التحقق من البيانات",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                chkIsActive.Checked = true;
                return false;
            }

            if (cmbFontFamily.SelectedItem == null)
            {
                MessageBox.Show("اختر نوع خط متوفراً على هذا الجهاز.", "التحقق من البيانات",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbFontFamily.Focus();
                return false;
            }

            foreach (KeyValuePair<string, TextBox> colorInput in _colorCodeInputs)
            {
                Color parsedColor;
                if (!TryParseHexColor(colorInput.Value.Text, out parsedColor))
                {
                    MessageBox.Show(
                        "أدخل كود لون صحيحاً بصيغة RRGGBB أو #RRGGBB.",
                        "التحقق من البيانات",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    colorInput.Value.Focus();
                    return false;
                }
            }

            return true;
        }

        private List<ThemeTokenEntity> BuildTokens()
        {
            string fontName = Convert.ToString(cmbFontFamily.SelectedItem);
            string fontSize = numFontSize.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);

            var values = new Dictionary<string, string>
            {
                { ThemeTokens.ThemeMode, Convert.ToString(cmbThemeMode.SelectedItem) ?? "Dark" },
                { ThemeTokens.PrimaryColor, GetColorValue(ThemeTokens.PrimaryColor) },
                { ThemeTokens.BackgroundColor, GetColorValue(ThemeTokens.BackgroundColor) },
                { ThemeTokens.PanelColor, GetColorValue(ThemeTokens.PanelColor) },
                { ThemeTokens.HighlightColor, GetColorValue(ThemeTokens.HighlightColor) },
                { ThemeTokens.BorderColor, GetColorValue(ThemeTokens.BorderColor) },

                { ThemeTokens.TextPrimary, GetColorValue(ThemeTokens.TextPrimary) },
                { ThemeTokens.TextSecondary, GetColorValue(ThemeTokens.TextSecondary) },
                { ThemeTokens.TextOnPrimary, GetColorValue(ThemeTokens.TextOnPrimary) },

                { ThemeTokens.SurfaceColor, GetColorValue(ThemeTokens.SurfaceColor) },
                { ThemeTokens.InputReadOnlyBack, GetColorValue(ThemeTokens.InputReadOnlyBack) },
                { ThemeTokens.InputRequiredBack, GetColorValue(ThemeTokens.InputRequiredBack) },
                { ThemeTokens.InputErrorBack, GetColorValue(ThemeTokens.InputErrorBack) },

                { ThemeTokens.GridBackColor, GetColorValue(ThemeTokens.GridBackColor) },
                { ThemeTokens.GridHeaderBack, GetColorValue(ThemeTokens.GridHeaderBack) },
                { ThemeTokens.GridHeaderFore, GetColorValue(ThemeTokens.GridHeaderFore) },
                { ThemeTokens.GridAltRowBack, GetColorValue(ThemeTokens.GridAltRowBack) },
                { ThemeTokens.GridSelectionBack, GetColorValue(ThemeTokens.GridSelectionBack) },
                { ThemeTokens.GridSelectionFore, GetColorValue(ThemeTokens.GridSelectionFore) },

                { ThemeTokens.BaseFontFamily, fontName },
                { ThemeTokens.BaseFontSize, fontSize },
                { ThemeTokens.GridRowHeight, numGridRowHeight.Value.ToString() },
                { ThemeTokens.FontFamily, fontName },
                { ThemeTokens.FontSize, fontSize }
            };

            return values.Select(value => new ThemeTokenEntity
            {
                TokenKey = value.Key,
                TokenValue = value.Value
            }).ToList();
        }

        private void ChooseColor(object sender, EventArgs e)
        {
            if (!(sender is Button button) || !_isEditing)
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

        private IEnumerable<Button> GetColorButtons()
        {
            yield return btnPrimaryColor;
            yield return btnBackgroundColor;
            yield return btnPanelColor;
            yield return btnHighlightColor;
            yield return btnBorderColor;

            yield return btnTextPrimary;
            yield return btnTextSecondary;
            yield return btnTextOnPrimary;

            yield return btnSurfaceColor;
            yield return btnInputReadOnlyBack;
            yield return btnInputRequiredBack;
            yield return btnInputErrorBack;

            yield return btnGridBackColor;
            yield return btnGridHeaderBack;
            yield return btnGridHeaderFore;
            yield return btnGridAltRowBack;
            yield return btnGridSelectionBack;
            yield return btnGridSelectionFore;
        }

        private Color SetColor(string token, ThemeEntity theme, Color fallback)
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
            return color;
        }

        private void SetColorValue(string token, Color color)
        {
            _currentColors[token] = color;

            Button button = GetColorButton(token);
            if (button == null)
                return;

            button.BackColor = color;
            button.ForeColor = GetContrastingColor(color);
            button.Text = ColorTranslator.ToHtml(color);

            TextBox codeInput;
            if (_colorCodeInputs.TryGetValue(token, out codeInput))
            {
                _isUpdatingColorCode = true;
                codeInput.Text = color.R.ToString("X2") + color.G.ToString("X2") + color.B.ToString("X2");
                _isUpdatingColorCode = false;
            }
        }

        private void RestoreColorButtonsVisuals()
        {
            foreach (KeyValuePair<string, Color> pair in _currentColors.ToList())
            {
                Button button = GetColorButton(pair.Key);
                if (button != null)
                {
                    button.BackColor = pair.Value;
                    button.ForeColor = GetContrastingColor(pair.Value);
                    button.Text = ColorTranslator.ToHtml(pair.Value);
                }
            }
        }

        private string GetColorValue(string token)
        {
            Color color;
            if (_currentColors.TryGetValue(token, out color))
                return ColorTranslator.ToHtml(color);

            Button button = GetColorButton(token);
            return button != null ? ColorTranslator.ToHtml(button.BackColor) : "#000000";
        }

        private Color GetCurrentColor(string token, Color fallback)
        {
            Color color;
            return _currentColors.TryGetValue(token, out color) ? color : fallback;
        }

        private Button GetColorButton(string token)
        {
            foreach (Button button in GetColorButtons())
            {
                if (Convert.ToString(button.Tag) == token)
                    return button;
            }
            return null;
        }

        private void AddColorCodeInput(Button button)
        {
            TableLayoutPanel layout = button.Parent as TableLayoutPanel;
            if (layout == null)
                return;

            int row = layout.GetRow(button);
            layout.Controls.Remove(button);

            var rowPanel = new FlowLayoutPanel
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Margin = new Padding(4, 3, 4, 3)
            };
            button.Margin = new Padding(4, 0, 4, 0);

            var codeInput = new TextBox
            {
                Width = 96,
                MaxLength = 7,
                TextAlign = HorizontalAlignment.Center,
                AccessibleName = "كود اللون بصيغة HEX",
                Margin = new Padding(4, 3, 4, 3),
                ReadOnly = !_isEditing
            };
            string token = Convert.ToString(button.Tag);
            _colorCodeInputs[token] = codeInput;
            codeInput.TextChanged += (sender, args) =>
            {
                if (_isUpdatingColorCode)
                    return;

                Color color;
                if (TryParseHexColor(codeInput.Text, out color))
                {
                    _currentColors[token] = color;
                    button.BackColor = color;
                    button.ForeColor = GetContrastingColor(color);
                    button.Text = ColorTranslator.ToHtml(color);
                    ApplyPreview();
                }
            };
            codeInput.Leave += (sender, args) =>
            {
                if (_isUpdatingColorCode)
                    return;

                Color color;
                if (!TryParseHexColor(codeInput.Text, out color))
                {
                    MessageBox.Show(
                        "أدخل كود لون صحيحاً بصيغة RRGGBB أو #RRGGBB.",
                        "كود لون غير صحيح",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    SetColorValue(token, GetCurrentColor(token, button.BackColor));
                }
            };

            rowPanel.Controls.Add(button);
            rowPanel.Controls.Add(codeInput);
            layout.Controls.Add(rowPanel, 1, row);
        }

        private static bool TryParseHexColor(string value, out Color color)
        {
            color = Color.Empty;
            if (string.IsNullOrWhiteSpace(value))
                return false;

            string hex = value.Trim();
            if (hex.StartsWith("#", StringComparison.Ordinal))
                hex = hex.Substring(1);

            int rgb;
            if (hex.Length != 6 ||
                !int.TryParse(hex, System.Globalization.NumberStyles.HexNumber,
                    System.Globalization.CultureInfo.InvariantCulture, out rgb))
                return false;

            color = Color.FromArgb((rgb >> 16) & 0xFF, (rgb >> 8) & 0xFF, rgb & 0xFF);
            return true;
        }

        private static Color GetContrastingColor(Color color)
        {
            double luminance = (0.299 * color.R) + (0.587 * color.G) + (0.114 * color.B);
            return luminance >= 150 ? Color.Black : Color.White;
        }

        private static string GetToken(ThemeEntity theme, params string[] keys)
        {
            foreach (string key in keys)
            {
                string value;
                if (theme.Tokens.TryGetValue(key, out value) && !string.IsNullOrWhiteSpace(value))
                    return value;
            }
            return null;
        }

        private void SelectFont(string family)
        {
            int index = cmbFontFamily.Items.IndexOf(family);
            if (index < 0)
                index = cmbFontFamily.Items.IndexOf("Segoe UI");
            if (index < 0 && cmbFontFamily.Items.Count > 0)
                index = 0;
            cmbFontFamily.SelectedIndex = index;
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

        private void ResetDefaultColors()
        {
            SetColorValue(ThemeTokens.PrimaryColor, Color.SteelBlue);
            SetColorValue(ThemeTokens.BackgroundColor, SystemColors.Control);
            SetColorValue(ThemeTokens.PanelColor, SystemColors.Control);
            SetColorValue(ThemeTokens.HighlightColor, Color.CornflowerBlue);
            SetColorValue(ThemeTokens.BorderColor, Color.Gray);

            SetColorValue(ThemeTokens.TextPrimary, Color.Black);
            SetColorValue(ThemeTokens.TextSecondary, Color.DimGray);
            SetColorValue(ThemeTokens.TextOnPrimary, Color.White);

            SetColorValue(ThemeTokens.SurfaceColor, Color.White);
            SetColorValue(ThemeTokens.InputReadOnlyBack, SystemColors.Control);
            SetColorValue(ThemeTokens.InputRequiredBack, Color.FromArgb(254, 249, 195));
            SetColorValue(ThemeTokens.InputErrorBack, Color.MistyRose);

            SetColorValue(ThemeTokens.GridBackColor, Color.White);
            SetColorValue(ThemeTokens.GridHeaderBack, Color.SteelBlue);
            SetColorValue(ThemeTokens.GridHeaderFore, Color.White);
            SetColorValue(ThemeTokens.GridAltRowBack, Color.WhiteSmoke);
            SetColorValue(ThemeTokens.GridSelectionBack, Color.SteelBlue);
            SetColorValue(ThemeTokens.GridSelectionFore, Color.White);
        }

        private void ClearEditor()
        {
            txtThemeName.Clear();
            chkIsActive.Checked = false;
            lblDefaultStatus.Text = "لا";
            lblDefaultStatus.Tag = false;
            ResetDefaultColors();
            SelectFont("Cairo");
            numFontSize.Value = 10;
            numGridRowHeight.Value = 28;
            ApplyPreview();
        }

        private void SetEditing(bool editing)
        {
            _isEditing = editing;
            themesGrid.Enabled = !editing;
            txtThemeName.ReadOnly = !editing;
            chkIsActive.Enabled = editing;
            cmbThemeMode.Enabled = editing;
            cmbFontFamily.Enabled = editing;
            numFontSize.Enabled = editing;
            numGridRowHeight.Enabled = editing;
            foreach (Button button in GetColorButtons())
                button.Enabled = editing;
            foreach (TextBox codeInput in _colorCodeInputs.Values)
                codeInput.ReadOnly = !editing;

            btnNew.Enabled = !editing;
            btnEdit.Enabled = !editing && _selectedThemeId > 0;
            btnSave.Enabled = editing;
            btnCancel.Enabled = editing;

            bool isDefault = lblDefaultStatus.Tag is bool && (bool)lblDefaultStatus.Tag;
            btnSetDefault.Enabled = !editing && _selectedThemeId > 0 && chkIsActive.Checked && !isDefault;
            btnSetMyTheme.Enabled = !editing && _selectedThemeId > 0 && chkIsActive.Checked;
        }

        private void ApplyPreview()
        {
            Color primary = GetCurrentColor(ThemeTokens.PrimaryColor, btnPrimaryColor.BackColor);
            Color background = GetCurrentColor(ThemeTokens.BackgroundColor, btnBackgroundColor.BackColor);
            Color panel = GetCurrentColor(ThemeTokens.PanelColor, btnPanelColor.BackColor);
            Color highlight = GetCurrentColor(ThemeTokens.HighlightColor, btnHighlightColor.BackColor);
            Color border = GetCurrentColor(ThemeTokens.BorderColor, btnBorderColor.BackColor);
            Color surface = GetCurrentColor(ThemeTokens.SurfaceColor, btnSurfaceColor.BackColor);
            Color readOnlyBack = GetCurrentColor(ThemeTokens.InputReadOnlyBack, btnInputReadOnlyBack.BackColor);
            Color requiredBack = GetCurrentColor(ThemeTokens.InputRequiredBack, btnInputRequiredBack.BackColor);
            Color text = GetCurrentColor(ThemeTokens.TextPrimary, btnTextPrimary.BackColor);
            Color textSec = GetCurrentColor(ThemeTokens.TextSecondary, btnTextSecondary.BackColor);
            Color buttonText = GetCurrentColor(ThemeTokens.TextOnPrimary, btnTextOnPrimary.BackColor);

            previewPanel.BackColor = background;
            previewCardPanel.BackColor = panel;
            lblPreview.ForeColor = text;
            lblPreviewSecondary.ForeColor = textSec;

            txtPreview.BackColor = surface;
            txtPreview.ForeColor = text;
            txtPreviewReadOnly.BackColor = readOnlyBack;
            txtPreviewReadOnly.ForeColor = textSec;
            txtPreviewRequired.BackColor = requiredBack;
            txtPreviewRequired.ForeColor = text;

            btnPreview.BackColor = primary;
            btnPreview.ForeColor = buttonText;
            btnPreview.FlatAppearance.BorderColor = border;
            btnPreview.FlatAppearance.MouseOverBackColor = highlight;

            dgvPreview.BackgroundColor = GetCurrentColor(ThemeTokens.GridBackColor, surface);
            dgvPreview.GridColor = border;
            dgvPreview.DefaultCellStyle.BackColor = surface;
            dgvPreview.DefaultCellStyle.ForeColor = text;
            dgvPreview.AlternatingRowsDefaultCellStyle.BackColor = GetCurrentColor(ThemeTokens.GridAltRowBack, surface);
            dgvPreview.AlternatingRowsDefaultCellStyle.ForeColor = text;
            dgvPreview.ColumnHeadersDefaultCellStyle.BackColor = GetCurrentColor(ThemeTokens.GridHeaderBack, primary);
            dgvPreview.ColumnHeadersDefaultCellStyle.ForeColor = GetCurrentColor(ThemeTokens.GridHeaderFore, buttonText);
            dgvPreview.DefaultCellStyle.SelectionBackColor = GetCurrentColor(ThemeTokens.GridSelectionBack, primary);
            dgvPreview.DefaultCellStyle.SelectionForeColor = GetCurrentColor(ThemeTokens.GridSelectionFore, buttonText);
            dgvPreview.RowTemplate.Height = (int)numGridRowHeight.Value;
            foreach (DataGridViewRow row in dgvPreview.Rows)
                row.Height = (int)numGridRowHeight.Value;

            if (cmbFontFamily.SelectedItem != null)
            {
                Font nextFont;
                try
                {
                    nextFont = new Font(Convert.ToString(cmbFontFamily.SelectedItem), (float)numFontSize.Value);
                }
                catch (ArgumentException)
                {
                    nextFont = new Font("Segoe UI", (float)numFontSize.Value);
                }

                Font previousFont = _previewFont;
                _previewFont = nextFont;

                lblPreview.Font = nextFont;
                lblPreviewSecondary.Font = nextFont;
                txtPreview.Font = nextFont;
                txtPreviewReadOnly.Font = nextFont;
                txtPreviewRequired.Font = nextFont;
                btnPreview.Font = nextFont;
                dgvPreview.DefaultCellStyle.Font = nextFont;
                dgvPreview.ColumnHeadersDefaultCellStyle.Font = nextFont;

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
            AlRowad_ERP.Core.DatabaseHelper.LogSystemError(
                exception.Message, exception.StackTrace, "Theme_Manager");
            MessageBox.Show(
                message + Environment.NewLine + exception.Message,
                "إدارة الثيمات",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}