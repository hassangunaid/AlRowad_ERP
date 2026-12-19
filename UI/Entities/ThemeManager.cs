using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Entities;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data;      // للوصول إلى ThemeRepository
using System;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.UI.Engines
{
    public static class ThemeManager
    {
        private static ThemeEntity _activeTheme;
        private static readonly object InitializationLock = new object();
        private static Task _initializationTask;

        public static Task InitializeAsync()
        {
            lock (InitializationLock)
            {
                if (_initializationTask == null)
                    _initializationTask = LoadActiveThemeAsync();

                return _initializationTask;
            }
        }

        public static async Task ReloadAsync()
        {
            Task previousInitialization;
            lock (InitializationLock)
                previousInitialization = _initializationTask;

            if (previousInitialization != null)
                await previousInitialization;

            Task currentInitialization;
            lock (InitializationLock)
            {
                _activeTheme = null;
                _initializationTask = LoadActiveThemeAsync();
                currentInitialization = _initializationTask;
            }

            await currentInitialization;
        }

        private static async Task LoadActiveThemeAsync()
        {
            try
            {
                _activeTheme = await ThemeRepository.GetDefaultThemeAsync();
            }
            catch (Exception ex)
            {
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "Theme_Load");
            }

            if (_activeTheme == null)
                _activeTheme = new ThemeEntity();
        }

        public static async Task<Font> ApplyThemeToFormAsync(Form form)
        {
            if (form == null)
                return null;

            await InitializeAsync();

            Color bgColor = GetColorFromToken(ThemeTokens.BackgroundColor, SystemColors.Control);
            Color primaryColor = GetColorFromToken(ThemeTokens.PrimaryColor, Color.SteelBlue);
            Color textOnPrimary = GetColorFromToken(ThemeTokens.TextOnPrimary, Color.White);
            Color textPrimary = GetColorFromToken(ThemeTokens.TextPrimary, Color.Black);
            Color surfaceColor = GetColorFromToken(ThemeTokens.SurfaceColor, Color.White);

            form.BackColor = bgColor;

            string fontFamily = GetTokenValue(ThemeTokens.BaseFontFamily)
                ?? GetTokenValue(ThemeTokens.FontFamily)
                ?? "Cairo";
            float fontSize = GetFontSize();
            Font font = CreateAvailableFont(fontFamily, fontSize);
            form.Font = font;

            ApplyThemeToControls(
                form.Controls,
                font,
                primaryColor,
                textOnPrimary,
                textPrimary,
                surfaceColor);

            return font;
        }

        private static void ApplyThemeToControls(
            Control.ControlCollection controls,
            Font font,
            Color primary,
            Color textOnPrimary,
            Color textPrimary,
            Color surface)
        {
            foreach (Control ctrl in controls)
            {
                ctrl.Font = font;

                if (ctrl is Button btn)
                {
                    btn.BackColor = primary;
                    btn.ForeColor = textOnPrimary;
                    btn.FlatStyle = FlatStyle.Flat;
                }
                else if (ctrl is TextBoxBase || ctrl is ComboBox ||
                         ctrl is NumericUpDown || ctrl is DateTimePicker ||
                         ctrl is ListBox || ctrl is ListView ||
                         ctrl is TreeView || ctrl is CheckedListBox)
                {
                    ctrl.BackColor = surface;
                    ctrl.ForeColor = textPrimary;
                }
                else if (ctrl is Label || ctrl is CheckBox ||
                         ctrl is RadioButton || ctrl is LinkLabel)
                {
                    ctrl.ForeColor = textPrimary;
                }
                else if (ctrl is Panel || ctrl is GroupBox ||
                         ctrl is TabControl || ctrl is TabPage ||
                         ctrl is TableLayoutPanel || ctrl is FlowLayoutPanel)
                {
                    ctrl.BackColor = surface;
                }
                else if (ctrl is ToolStrip toolStrip)
                {
                    toolStrip.BackColor = primary;
                    toolStrip.ForeColor = textOnPrimary;
                    foreach (ToolStripItem item in toolStrip.Items)
                    {
                        item.BackColor = primary;
                        item.ForeColor = textOnPrimary;
                        item.Font = font;
                    }
                }
                else if (ctrl is DataGridView grid)
                {
                    grid.BackgroundColor = surface;
                    grid.DefaultCellStyle.BackColor = surface;
                    grid.DefaultCellStyle.ForeColor = textPrimary;
                    grid.DefaultCellStyle.SelectionBackColor = primary;
                    grid.DefaultCellStyle.SelectionForeColor = textOnPrimary;
                    grid.ColumnHeadersDefaultCellStyle.BackColor = primary;
                    grid.ColumnHeadersDefaultCellStyle.ForeColor = textOnPrimary;
                    grid.ColumnHeadersDefaultCellStyle.Font = font;
                    grid.DefaultCellStyle.Font = font;
                    grid.EnableHeadersVisualStyles = false;

                    if (TryGetPositiveInt(ThemeTokens.GridRowHeight, out int rowHeight))
                        grid.RowTemplate.Height = Math.Max(10, Math.Min(rowHeight, 100));
                }

                if (ctrl.HasChildren)
                {
                    ApplyThemeToControls(
                        ctrl.Controls,
                        font,
                        primary,
                        textOnPrimary,
                        textPrimary,
                        surface);
                }
            }
        }

        private static string GetTokenValue(string tokenKey)
        {
            if (_activeTheme != null && _activeTheme.Tokens.TryGetValue(tokenKey, out string value))
                return value;
            return null;
        }

        private static Color GetColorFromToken(string tokenKey, Color fallback)
        {
            return ColorHelper.FromHex(GetTokenValue(tokenKey), fallback);
        }

        private static float GetFontSize()
        {
            string value = GetTokenValue(ThemeTokens.BaseFontSize)
                ?? GetTokenValue(ThemeTokens.FontSize);

            if (!float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float fontSize) &&
                !float.TryParse(value, NumberStyles.Float, CultureInfo.CurrentCulture, out fontSize))
            {
                fontSize = 10f;
            }

            return Math.Max(8f, Math.Min(fontSize, 24f));
        }

        private static Font CreateAvailableFont(string requestedFamily, float fontSize)
        {
            try
            {
                return new Font(requestedFamily, fontSize, FontStyle.Regular);
            }
            catch (ArgumentException)
            {
                return new Font("Segoe UI", fontSize, FontStyle.Regular);
            }
        }

        private static bool TryGetPositiveInt(string tokenKey, out int value)
        {
            return int.TryParse(GetTokenValue(tokenKey), out value) && value > 0;
        }
    }
}