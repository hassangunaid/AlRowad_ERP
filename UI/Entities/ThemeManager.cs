using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Entities;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data;
using System;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.UI.Engines
{
    public static class ThemeManager
    {
        public const string IgnoreTag = "THEME_IGNORE";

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
                int userId = SystemConstants.CurrentUser?.UserID ?? 0;
                _activeTheme = await ThemeRepository.GetEffectiveThemeAsync(userId);
            }
            catch (Exception ex)
            {
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "Theme_Load");
            }

            if (_activeTheme == null)
                _activeTheme = new ThemeEntity();
        }

        public static Color GetColor(string tokenKey, Color fallback)
        {
            return GetColorFromToken(tokenKey, fallback);
        }

        public static async Task<Font> ApplyThemeToFormAsync(Form form)
        {
            if (form == null)
                return null;

            await InitializeAsync();

            var palette = ResolvePalette();

            form.BackColor = palette.Background;
            form.ForeColor = palette.TextPrimary;

            string fontFamily = GetTokenValue(ThemeTokens.BaseFontFamily)
                ?? GetTokenValue(ThemeTokens.FontFamily)
                ?? "Segoe UI";
            float fontSize = GetFontSize();
            Font font = CreateAvailableFont(fontFamily, fontSize);

            // منع WinForms من إعادة تحجيم مواقع وأحجام العناصر تلقائياً عند تغيير خط النموذج أثناء التشغيل
            form.SuspendLayout();
            try
            {
                form.AutoScaleMode = AutoScaleMode.None;
                form.Font = font;
                ApplyThemeToControls(form.Controls, font, palette);
            }
            finally
            {
                form.ResumeLayout(true);
            }

            return font;
        }

        private sealed class ResolvedThemePalette
        {
            public Color Background;
            public Color Panel;
            public Color Primary;
            public Color Highlight;
            public Color TextPrimary;
            public Color TextSecondary;
            public Color TextOnPrimary;
            public Color Border;
            public Color Surface;
            public Color InputReadOnlyBack;
            public Color GridBack;
            public Color GridHeaderBack;
            public Color GridHeaderFore;
            public Color GridAltRowBack;
            public Color GridSelectionBack;
            public Color GridSelectionFore;
        }

        private static ResolvedThemePalette ResolvePalette()
        {
            Color bg = GetColorFromToken(ThemeTokens.BackgroundColor, SystemColors.Control);
            Color primary = GetColorFromToken(ThemeTokens.PrimaryColor, Color.SteelBlue);
            Color textOnPrimary = GetColorFromToken(ThemeTokens.TextOnPrimary, Color.White);
            Color textPrimary = GetColorFromToken(ThemeTokens.TextPrimary, Color.Black);
            Color surface = GetColorFromToken(ThemeTokens.SurfaceColor, Color.White);

            return new ResolvedThemePalette
            {
                Background = bg,
                Panel = GetColorFromToken(ThemeTokens.PanelColor, bg),
                Primary = primary,
                Highlight = GetColorFromToken(ThemeTokens.HighlightColor, primary),
                TextPrimary = textPrimary,
                TextSecondary = GetColorFromToken(ThemeTokens.TextSecondary, textPrimary),
                TextOnPrimary = textOnPrimary,
                Border = GetColorFromToken(ThemeTokens.BorderColor, SystemColors.ControlDark),
                Surface = surface,
                InputReadOnlyBack = GetColorFromToken(ThemeTokens.InputReadOnlyBack, SystemColors.Control),
                GridBack = GetColorFromToken(ThemeTokens.GridBackColor, surface),
                GridHeaderBack = GetColorFromToken(ThemeTokens.GridHeaderBack, primary),
                GridHeaderFore = GetColorFromToken(ThemeTokens.GridHeaderFore, textOnPrimary),
                GridAltRowBack = GetColorFromToken(ThemeTokens.GridAltRowBack, surface),
                GridSelectionBack = GetColorFromToken(ThemeTokens.GridSelectionBack, primary),
                GridSelectionFore = GetColorFromToken(ThemeTokens.GridSelectionFore, textOnPrimary)
            };
        }

        private static void ApplyThemeToControls(
            Control.ControlCollection controls,
            Font font,
            ResolvedThemePalette palette)
        {
            foreach (Control ctrl in controls)
            {
                if (string.Equals(Convert.ToString(ctrl.Tag), IgnoreTag, StringComparison.Ordinal))
                    continue;

                // حماية أشرطة الأدوات الموحّدة من إعادة التلوين أو تغيير الخط الذي يكسر أبعاد الأيقونات
                if (ctrl is AlRowad_ERP.UI.Controls.AlRowadToolBar ||
                    ctrl is AlRowad_ERP.Controls.AlRowadSettingsToolBar)
                {
                    continue;
                }

                if (ctrl is ContainerControl cc && cc.AutoScaleMode != AutoScaleMode.None)
                {
                    cc.AutoScaleMode = AutoScaleMode.None;
                }

                TrySetControlFont(ctrl, font);

                if (ctrl is Button btn)
                {
                    if (!btn.AutoSize)
                    {
                        btn.Padding = new Padding(4, 1, 4, 1);
                        btn.UseCompatibleTextRendering = false;
                    }

                    bool hasCustomSemanticColor = !btn.UseVisualStyleBackColor
                        && btn.BackColor != Color.Empty
                        && btn.BackColor != Color.Transparent
                        && btn.BackColor != SystemColors.Control;

                    if (!hasCustomSemanticColor)
                    {
                        btn.BackColor = palette.Primary;
                        btn.ForeColor = palette.TextOnPrimary;
                        btn.FlatStyle = FlatStyle.Flat;
                        btn.FlatAppearance.BorderColor = palette.Border;
                        btn.FlatAppearance.BorderSize = 1;
                        btn.FlatAppearance.MouseOverBackColor = palette.Highlight;
                    }
                }
                else if (ctrl is TextBoxBase txt)
                {
                    bool isOnyxAuditBox = string.Equals(Convert.ToString(txt.Parent?.Tag), "ONYX_AUDIT_FOOTER", StringComparison.Ordinal);
                    txt.BackColor = isOnyxAuditBox
                        ? Color.FromArgb(248, 250, 252)
                        : (txt.ReadOnly ? palette.InputReadOnlyBack : palette.Surface);
                    txt.ForeColor = palette.TextPrimary;
                }
                else if (ctrl is ComboBox || ctrl is NumericUpDown ||
                         ctrl is DateTimePicker || ctrl is ListBox ||
                         ctrl is ListView || ctrl is TreeView ||
                         ctrl is CheckedListBox)
                {
                    ctrl.BackColor = palette.Surface;
                    ctrl.ForeColor = palette.TextPrimary;
                }
                else if (ctrl is Label lbl)
                {
                    bool hasCustomBackColor = lbl.BackColor != Color.Empty
                        && lbl.BackColor != Color.Transparent
                        && lbl.BackColor != SystemColors.Control
                        && lbl.BackColor != palette.Background
                        && lbl.BackColor != palette.Panel;

                    if (!hasCustomBackColor)
                    {
                        lbl.ForeColor = palette.TextPrimary;
                    }
                    else if (IsDarkColor(lbl.BackColor) && IsDarkColor(lbl.ForeColor))
                    {
                        lbl.ForeColor = Color.White;
                    }
                }
                else if (ctrl is CheckBox || ctrl is RadioButton || ctrl is LinkLabel)
                {
                    ctrl.ForeColor = palette.TextPrimary;
                }
                else if (ctrl is SplitContainer split)
                {
                    split.BackColor = palette.Border;
                    split.Panel1.BackColor = palette.Panel;
                    split.Panel2.BackColor = palette.Panel;
                }
                else if (ctrl is GroupBox grp)
                {
                    grp.BackColor = palette.Panel;
                    grp.ForeColor = palette.TextSecondary;
                }
                else if (ctrl is Panel || ctrl is TabControl || ctrl is TabPage ||
                         ctrl is TableLayoutPanel || ctrl is FlowLayoutPanel)
                {
                    string tag = Convert.ToString(ctrl.Tag);
                    if (string.Equals(tag, "ONYX_AUDIT_FOOTER", StringComparison.Ordinal))
                    {
                        ctrl.BackColor = Color.FromArgb(238, 242, 247);
                    }
                    else if (string.Equals(tag, "ONYX_TOTALS_BAR", StringComparison.Ordinal))
                    {
                        ctrl.BackColor = Color.FromArgb(248, 250, 252);
                    }
                    else if (ctrl.BackgroundImage == null)
                    {
                        ctrl.BackColor = palette.Panel;
                    }
                    ctrl.ForeColor = palette.TextPrimary;
                }
                else if (ctrl is ToolStrip toolStrip)
                {
                    toolStrip.BackColor = palette.Panel;
                    toolStrip.ForeColor = palette.TextPrimary;
                    foreach (ToolStripItem item in toolStrip.Items)
                    {
                        item.BackColor = palette.Panel;
                        item.ForeColor = palette.TextPrimary;
                        item.Font = font;
                    }
                }
                else if (ctrl is DataGridView grid)
                {
                    grid.BackgroundColor = palette.GridBack;
                    grid.GridColor = palette.Border;
                    grid.DefaultCellStyle.BackColor = palette.Surface;
                    grid.DefaultCellStyle.ForeColor = palette.TextPrimary;
                    grid.DefaultCellStyle.SelectionBackColor = palette.GridSelectionBack;
                    grid.DefaultCellStyle.SelectionForeColor = palette.GridSelectionFore;
                    grid.AlternatingRowsDefaultCellStyle.BackColor = palette.GridAltRowBack;
                    grid.AlternatingRowsDefaultCellStyle.ForeColor = palette.TextPrimary;
                    grid.ColumnHeadersDefaultCellStyle.BackColor = palette.GridHeaderBack;
                    grid.ColumnHeadersDefaultCellStyle.ForeColor = palette.GridHeaderFore;
                    if (font != null)
                    {
                        try
                        {
                            grid.ColumnHeadersDefaultCellStyle.Font = font;
                            grid.DefaultCellStyle.Font = font;
                        }
                        catch (ArgumentException)
                        {
                            grid.ColumnHeadersDefaultCellStyle.Font = SystemFonts.DefaultFont;
                            grid.DefaultCellStyle.Font = SystemFonts.DefaultFont;
                        }
                    }
                    grid.EnableHeadersVisualStyles = false;

                    if (TryGetPositiveInt(ThemeTokens.GridRowHeight, out int rowHeight))
                        grid.RowTemplate.Height = Math.Max(18, Math.Min(rowHeight, 100));
                }

                if (ctrl.HasChildren)
                {
                    ApplyThemeToControls(ctrl.Controls, font, palette);
                }
            }
        }

        private static bool IsDarkColor(Color color)
        {
            double luminance = (0.299 * color.R) + (0.587 * color.G) + (0.114 * color.B);
            return luminance < 140.0;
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
                fontSize = 9.5f;
            }

            return Math.Max(8f, Math.Min(fontSize, 24f));
        }

        private static Font CreateAvailableFont(string requestedFamily, float fontSize)
        {
            float safeSize = Math.Max(8f, Math.Min(fontSize, 24f));

            if (!string.IsNullOrWhiteSpace(requestedFamily))
            {
                try
                {
                    using (var family = new FontFamily(requestedFamily))
                    {
                        FontStyle style = family.IsStyleAvailable(FontStyle.Regular)
                            ? FontStyle.Regular
                            : (family.IsStyleAvailable(FontStyle.Bold) ? FontStyle.Bold : FontStyle.Italic);

                        var candidate = new Font(family, safeSize, style, GraphicsUnit.Point);
                        _ = candidate.GetHeight(); // تحقق مبكر من صلاحية GDI+
                        return candidate;
                    }
                }
                catch
                {
                    // fallback below
                }
            }

            try
            {
                return new Font("Segoe UI", safeSize, FontStyle.Regular, GraphicsUnit.Point);
            }
            catch
            {
                return SystemFonts.DefaultFont;
            }
        }

        private static void TrySetControlFont(Control ctrl, Font font)
        {
            if (ctrl == null || ctrl.IsDisposed || ctrl.Disposing || font == null)
                return;

            try
            {
                if (ctrl.Font != null &&
                    string.Equals(ctrl.Font.Name, font.Name, StringComparison.Ordinal) &&
                    Math.Abs(ctrl.Font.Size - font.Size) < 0.01f &&
                    ctrl.Font.Style == font.Style)
                {
                    return;
                }

                ctrl.Font = font;
            }
            catch (ArgumentException)
            {
                try
                {
                    ctrl.Font = SystemFonts.DefaultFont;
                }
                catch
                {
                    // تجاهل آمن لمنع انهيار خيط الواجهة
                }
            }
        }



        private static bool TryGetPositiveInt(string tokenKey, out int value)
        {
            return int.TryParse(GetTokenValue(tokenKey), out value) && value > 0;
        }
    }
}
