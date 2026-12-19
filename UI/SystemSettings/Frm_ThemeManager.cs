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
        private int _selectedThemeId;
        private int _selectionRequest;
        private bool _isLoading;
        private bool _isEditing;
        private bool _isUpdatingColorCode;
        private Font _previewFont;
        private readonly Dictionary<string, TextBox> _colorCodeInputs =
            new Dictionary<string, TextBox>(StringComparer.Ordinal);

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
            cmbFontFamily.SelectedIndexChanged += (s, e) => ApplyPreview();
            numFontSize.ValueChanged += (s, e) => ApplyPreview();
            numGridRowHeight.ValueChanged += (s, e) => ApplyPreview();
            themesGrid.SelectionChanged += ThemesGrid_SelectionChanged;
            btnNew.Click += OnNewTheme;
            btnEdit.Click += OnEditTheme;
            btnSave.Click += OnSaveTheme;
            btnCancel.Click += OnCancelEdit;
            btnSetDefault.Click += OnSetDefaultTheme;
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
                txtThemeName.Text = theme.ThemeName;
                chkIsActive.Checked = theme.IsActive;
                lblDefaultStatus.Text = theme.IsDefault ? "نعم" : "لا";
                lblDefaultStatus.Tag = theme.IsDefault;

                SetColor(ThemeTokens.PrimaryColor, theme, Color.SteelBlue);
                SetColor(ThemeTokens.BackgroundColor, theme, SystemColors.Control);
                SetColor(ThemeTokens.SurfaceColor, theme, Color.White);
                SetColor(ThemeTokens.TextOnPrimary, theme, Color.White);
                SetColor(ThemeTokens.TextPrimary, theme, Color.Black);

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
            themesGrid.ClearSelection();
            txtThemeName.Text = string.Empty;
            chkIsActive.Checked = true;
            lblDefaultStatus.Text = "لا - يمكن تعيينه افتراضياً بعد الحفظ";
            lblDefaultStatus.Tag = false;

            SetColorValue(ThemeTokens.PrimaryColor, Color.SteelBlue);
            SetColorValue(ThemeTokens.BackgroundColor, SystemColors.Control);
            SetColorValue(ThemeTokens.SurfaceColor, Color.White);
            SetColorValue(ThemeTokens.TextOnPrimary, Color.White);
            SetColorValue(ThemeTokens.TextPrimary, Color.Black);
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
                    IsPredefined = false
                };

                int savedId = await ThemeRepository.SaveThemeAsync(theme, BuildTokens());
                _selectedThemeId = savedId;
                SetEditing(false);
                await LoadThemesAsync(savedId);

                bool wasDefault = lblDefaultStatus.Tag is bool && (bool)lblDefaultStatus.Tag;
                if (wasDefault)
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
            if (string.IsNullOrWhiteSpace(txtThemeName.Text))
            {
                MessageBox.Show("أدخل اسماً للثيم قبل الحفظ.", "التحقق من البيانات",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtThemeName.Focus();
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
            var values = new Dictionary<string, string>
            {
                { ThemeTokens.PrimaryColor, GetColorValue(ThemeTokens.PrimaryColor) },
                { ThemeTokens.BackgroundColor, GetColorValue(ThemeTokens.BackgroundColor) },
                { ThemeTokens.SurfaceColor, GetColorValue(ThemeTokens.SurfaceColor) },
                { ThemeTokens.TextOnPrimary, GetColorValue(ThemeTokens.TextOnPrimary) },
                { ThemeTokens.TextPrimary, GetColorValue(ThemeTokens.TextPrimary) },
                { ThemeTokens.BaseFontFamily, Convert.ToString(cmbFontFamily.SelectedItem) },
                { ThemeTokens.BaseFontSize, numFontSize.Value.ToString(System.Globalization.CultureInfo.InvariantCulture) },
                { ThemeTokens.GridRowHeight, numGridRowHeight.Value.ToString() },
                { ThemeTokens.FontFamily, Convert.ToString(cmbFontFamily.SelectedItem) },
                { ThemeTokens.FontSize, numFontSize.Value.ToString(System.Globalization.CultureInfo.InvariantCulture) }
            };

            return values.Select(value => new ThemeTokenEntity
            {
                TokenKey = value.Key,
                TokenValue = value.Value
            }).ToList();
        }

        private void ChooseColor(object sender, EventArgs e)
        {
            if (!(sender is Button button) || _isEditing == false)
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
            yield return btnSurfaceColor;
            yield return btnTextOnPrimary;
            yield return btnTextPrimary;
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

        private string GetColorValue(string token)
        {
            return ColorTranslator.ToHtml(GetColorButton(token).BackColor);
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
                Margin = new Padding(4, 5, 4, 5)
            };
            button.Margin = new Padding(4, 0, 4, 0);

            var codeInput = new TextBox
            {
                Width = 100,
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
                    SetColorValue(token, button.BackColor);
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

        private void ClearEditor()
        {
            txtThemeName.Clear();
            chkIsActive.Checked = false;
            lblDefaultStatus.Text = "لا";
            lblDefaultStatus.Tag = false;
            SetColorValue(ThemeTokens.PrimaryColor, Color.SteelBlue);
            SetColorValue(ThemeTokens.BackgroundColor, SystemColors.Control);
            SetColorValue(ThemeTokens.SurfaceColor, Color.White);
            SetColorValue(ThemeTokens.TextOnPrimary, Color.White);
            SetColorValue(ThemeTokens.TextPrimary, Color.Black);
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
        }

        private void ApplyPreview()
        {
            Color primary = btnPrimaryColor.BackColor;
            Color background = btnBackgroundColor.BackColor;
            Color surface = btnSurfaceColor.BackColor;
            Color text = btnTextPrimary.BackColor;
            Color buttonText = btnTextOnPrimary.BackColor;

            previewPanel.BackColor = background;
            lblPreview.ForeColor = text;
            txtPreview.BackColor = surface;
            txtPreview.ForeColor = text;
            btnPreview.BackColor = primary;
            btnPreview.ForeColor = buttonText;

            if (cmbFontFamily.SelectedItem != null)
            {
                Font nextFont;
                try
                {
                    nextFont = new Font(Convert.ToString(cmbFontFamily.SelectedItem),
                        (float)numFontSize.Value);
                }
                catch (ArgumentException)
                {
                    nextFont = new Font("Segoe UI", (float)numFontSize.Value);
                }

                Font previousFont = _previewFont;
                _previewFont = nextFont;
                lblPreview.Font = nextFont;
                txtPreview.Font = nextFont;
                btnPreview.Font = nextFont;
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
