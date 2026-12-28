using AlRowad_ERP.Models.Reports;
using AlRowad_ERP.Services.Reports;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace AlRowad_ERP.UI.Reports
{
    public partial class Frm_VisualReportDesigner : Form
    {
        private readonly ReportTemplateInfo _template;
        private List<VisualBandModel> _bands = new List<VisualBandModel>();
        private VisualBandModel _currentBand;
        private VisualElementModel _selectedElement;
        private double _reportWidthCm = 18.7;
        private bool _isDirty = false;
        private bool _suppressPropEvents = false;

        // أدوات الشاشة
        private ToolStrip _toolStrip;
        private ToolStripComboBox _cmbZoom;
        private ToolStripButton _btnSnap;
        private ListBox _lstBands;
        private NumericUpDown _numBandHeight;
        private Label _lblCanvasHint;
        private Panel _pnlScrollHost;
        private DesignCanvasPanel _canvas;

        // لوحة الخصائص
        private Label _lblElTitle;
        private TextBox _txtValue;
        private NumericUpDown _numLeft, _numTop, _numWidth, _numHeight;
        private ComboBox _cmbFont, _cmbAlign, _cmbVAlign, _cmbBorderStyle;
        private NumericUpDown _numFontSize;
        private CheckBox _chkBold, _chkRtl, _chkHidden;
        private Button _btnForeColor, _btnBackColor, _btnClearBack, _btnBorderColor;

        public bool TemplateWasSaved { get; private set; }

        public Frm_VisualReportDesigner(ReportTemplateInfo template)
        {
            _template = template ?? throw new ArgumentNullException(nameof(template));
            InitializeDesignerUi();
            LoadTemplateLayout();
        }

        private void InitializeDesignerUi()
        {
            Text = $"المصمم المرئي المدمج — {_template.DisplayNameAr} [{_template.ReportCode}]";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Tahoma", 9F);
            BackColor = Color.FromArgb(241, 245, 249);
            KeyPreview = true;

            // 1) الشريط العلوي
            _toolStrip = new ToolStrip
            {
                Dock = DockStyle.Top,
                GripStyle = ToolStripGripStyle.Hidden,
                Padding = new Padding(6, 4, 6, 4),
                BackColor = Color.FromArgb(15, 41, 66),
                ForeColor = Color.White,
                Renderer = new ToolStripProfessionalRenderer()
            };

            var btnSave = new ToolStripButton("حفظ واعتماد التعديلات")
            {
                BackColor = Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                Font = new Font("Tahoma", 9F, FontStyle.Bold),
                Padding = new Padding(8, 3, 8, 3)
            };
            btnSave.Click += (s, e) => SaveAndCommit();

            var btnReload = new ToolStripButton("إعادة تحميل")
            {
                ForeColor = Color.White,
                Padding = new Padding(6, 3, 6, 3)
            };
            btnReload.Click += (s, e) =>
            {
                if (_isDirty && MessageBox.Show("سيتم تجاهل التعديلات غير المحفوظة، هل تريد المتابعة؟", "تأكيد",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                LoadTemplateLayout();
            };

            var lblZoom = new ToolStripLabel("التكبير:") { ForeColor = Color.White };
            _cmbZoom = new ToolStripComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 75 };
            _cmbZoom.Items.AddRange(new object[] { "75%", "100%", "125%", "150%", "200%" });
            _cmbZoom.SelectedIndex = 2; // 125%
            _cmbZoom.SelectedIndexChanged += (s, e) => ApplyZoom();

            _btnSnap = new ToolStripButton("محاذاة للشبكة (0.1 سم)")
            {
                Checked = true,
                CheckOnClick = true,
                ForeColor = Color.White
            };
            _btnSnap.CheckedChanged += (s, e) => { if (_canvas != null) _canvas.SnapToGrid = _btnSnap.Checked; };

            var btnFullHeight = new ToolStripButton("ملء ارتفاع الشريط")
            {
                ForeColor = Color.White
            };
            btnFullHeight.Click += (s, e) =>
            {
                if (_selectedElement == null || _currentBand == null) return;
                _selectedElement.TopCm = 0;
                _selectedElement.HeightCm = _currentBand.HeightCm;
                MarkDirtyAndRefresh();
            };

            _toolStrip.Items.AddRange(new ToolStripItem[]
            {
                btnSave, new ToolStripSeparator(),
                btnReload, new ToolStripSeparator(),
                lblZoom, _cmbZoom, new ToolStripSeparator(),
                _btnSnap, new ToolStripSeparator(),
                btnFullHeight
            });

            // 2) اللوحة اليمنى: قائمة الشرائط القابلة للتعديل
            var pnlRight = new Panel
            {
                Dock = DockStyle.Right,
                Width = 270,
                BackColor = Color.White,
                Padding = new Padding(8)
            };

            var lblBandsHdr = new Label
            {
                Text = "مناطق وشرائط التقرير",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Tahoma", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 41, 66),
                TextAlign = ContentAlignment.MiddleRight
            };

            _lstBands = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Tahoma", 9F),
                BorderStyle = BorderStyle.FixedSingle,
                ItemHeight = 24
            };
            _lstBands.SelectedIndexChanged += (s, e) => SelectBand(_lstBands.SelectedIndex);

            var pnlBandSize = new Panel { Dock = DockStyle.Bottom, Height = 64, Padding = new Padding(0, 6, 0, 0) };
            var lblBandH = new Label { Text = "ارتفاع الشريط المحدد (سم):", Dock = DockStyle.Top, Height = 22, TextAlign = ContentAlignment.MiddleRight };
            _numBandHeight = new NumericUpDown
            {
                Dock = DockStyle.Top,
                DecimalPlaces = 2,
                Increment = 0.1M,
                Minimum = 0.2M,
                Maximum = 25M,
                Value = 0.65M
            };
            _numBandHeight.ValueChanged += (s, e) =>
            {
                if (_suppressPropEvents || _currentBand == null) return;
                _currentBand.HeightCm = (double)_numBandHeight.Value;
                _isDirty = true;
                _canvas.SetBand(_currentBand, _reportWidthCm);
            };
            pnlBandSize.Controls.Add(_numBandHeight);
            pnlBandSize.Controls.Add(lblBandH);

            pnlRight.Controls.Add(_lstBands);
            pnlRight.Controls.Add(pnlBandSize);
            pnlRight.Controls.Add(lblBandsHdr);

            // 3) اللوحة اليسرى: خصائص العنصر المحدد
            var pnlLeft = new Panel
            {
                Dock = DockStyle.Left,
                Width = 290,
                BackColor = Color.White,
                AutoScroll = true,
                Padding = new Padding(10)
            };
            BuildPropertiesPanel(pnlLeft);

            // 4) منطقة الرسم الوسطى
            var pnlCenter = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };

            _lblCanvasHint = new Label
            {
                Dock = DockStyle.Top,
                Height = 32,
                BackColor = Color.FromArgb(219, 234, 254),
                ForeColor = Color.FromArgb(30, 58, 138),
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(8, 0, 8, 0),
                Text = "اسحب أي حقل بالماوس لتحريكه، أو اسحب الحواف لتغيير عرضه وارتفاعه، واستخدم الأسهم للضبط الدقيق."
            };

            _pnlScrollHost = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(226, 232, 240),
                RightToLeft = RightToLeft.No // لإحداثيات RDLC الحقيقية (0 من اليسار)
            };

            _canvas = new DesignCanvasPanel
            {
                Location = new Point(20, 20),
                SnapToGrid = true
            };
            _canvas.ElementSelected += el =>
            {
                _selectedElement = el;
                BindElementToProperties();
            };
            _canvas.ElementChanged += el =>
            {
                _isDirty = true;
                BindElementToProperties();
            };

            _pnlScrollHost.Controls.Add(_canvas);
            pnlCenter.Controls.Add(_pnlScrollHost);
            pnlCenter.Controls.Add(_lblCanvasHint);

            Controls.Add(pnlCenter);
            Controls.Add(pnlRight);
            Controls.Add(pnlLeft);
            Controls.Add(_toolStrip);

            FormClosing += (s, e) =>
            {
                if (_isDirty)
                {
                    DialogResult dr = MessageBox.Show(
                        "توجد تعديلات غير محفوظة. هل تريد حفظها واعتمادها قبل الإغلاق؟",
                        "حفظ التعديلات",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Question);
                    if (dr == DialogResult.Cancel) { e.Cancel = true; return; }
                    if (dr == DialogResult.Yes && !SaveAndCommit()) { e.Cancel = true; }
                }
            };
        }

        private void BuildPropertiesPanel(Panel host)
        {
            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2,
                Padding = new Padding(2)
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));

            _lblElTitle = new Label
            {
                Text = "اختر عنصراً من اللوحة",
                AutoSize = false,
                Height = 28,
                Dock = DockStyle.Fill,
                Font = new Font("Tahoma", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 41, 66),
                TextAlign = ContentAlignment.MiddleRight
            };
            table.Controls.Add(_lblElTitle, 0, 0);
            table.SetColumnSpan(_lblElTitle, 2);

            int row = 1;
            _txtValue = new TextBox { Dock = DockStyle.Fill };
            _txtValue.TextChanged += (s, e) =>
            {
                if (_suppressPropEvents || _selectedElement == null || _selectedElement.IsExpression) return;
                _selectedElement.ValueText = _txtValue.Text;
                MarkDirtyAndRefresh(false);
            };
            AddPropRow(table, ref row, "النص / العنوان:", _txtValue);

            _numLeft = CreateCmNumeric(0, 35);
            _numLeft.ValueChanged += (s, e) => UpdateDim(el => el.LeftCm = (double)_numLeft.Value);
            AddPropRow(table, ref row, "المسافة يسار (سم):", _numLeft);

            _numTop = CreateCmNumeric(0, 30);
            _numTop.ValueChanged += (s, e) => UpdateDim(el => el.TopCm = (double)_numTop.Value);
            AddPropRow(table, ref row, "المسافة أعلى (سم):", _numTop);

            _numWidth = CreateCmNumeric(0.1M, 35);
            _numWidth.ValueChanged += (s, e) => UpdateDim(el => el.WidthCm = (double)_numWidth.Value);
            AddPropRow(table, ref row, "العرض (سم):", _numWidth);

            _numHeight = CreateCmNumeric(0, 25);
            _numHeight.ValueChanged += (s, e) => UpdateDim(el => el.HeightCm = (double)_numHeight.Value);
            AddPropRow(table, ref row, "الارتفاع (سم):", _numHeight);

            _cmbFont = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDown };
            _cmbFont.Items.AddRange(new object[] { "Tahoma", "Arial", "Segoe UI", "Cairo", "Times New Roman", "Simplified Arabic" });
            _cmbFont.TextChanged += (s, e) => UpdateDim(el => el.FontFamily = _cmbFont.Text.Trim());
            AddPropRow(table, ref row, "نوع الخط:", _cmbFont);

            _numFontSize = new NumericUpDown { Dock = DockStyle.Fill, DecimalPlaces = 1, Increment = 0.5M, Minimum = 6M, Maximum = 36M, Value = 8.5M };
            _numFontSize.ValueChanged += (s, e) => UpdateDim(el => el.FontSizePt = (double)_numFontSize.Value);
            AddPropRow(table, ref row, "حجم الخط (pt):", _numFontSize);

            _chkBold = new CheckBox { Text = "خط عريض (Bold)", AutoSize = true };
            _chkBold.CheckedChanged += (s, e) => UpdateDim(el => el.IsBold = _chkBold.Checked);
            AddPropRow(table, ref row, "الوزن:", _chkBold);

            _cmbAlign = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbAlign.Items.AddRange(new object[] { "Right", "Center", "Left" });
            _cmbAlign.SelectedIndexChanged += (s, e) => UpdateDim(el => el.TextAlign = _cmbAlign.Text);
            AddPropRow(table, ref row, "المحاذاة الأفقية:", _cmbAlign);

            _cmbVAlign = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbVAlign.Items.AddRange(new object[] { "Middle", "Top", "Bottom" });
            _cmbVAlign.SelectedIndexChanged += (s, e) => UpdateDim(el => el.VerticalAlign = _cmbVAlign.Text);
            AddPropRow(table, ref row, "المحاذاة العمودية:", _cmbVAlign);

            _btnForeColor = CreateColorButton("اختيار لون النص");
            _btnForeColor.Click += (s, e) => PickColor(c => _selectedElement.ForeColorHex = c, _btnForeColor);
            AddPropRow(table, ref row, "لون النص:", _btnForeColor);

            var pnlBg = new Panel { Dock = DockStyle.Fill, Height = 26 };
            _btnBackColor = CreateColorButton("لون الخلفية");
            _btnBackColor.Dock = DockStyle.Fill;
            _btnBackColor.Click += (s, e) => PickColor(c => _selectedElement.BackColorHex = c, _btnBackColor);
            _btnClearBack = new Button { Text = "شفاف", Dock = DockStyle.Left, Width = 50, FlatStyle = FlatStyle.Flat };
            _btnClearBack.Click += (s, e) =>
            {
                if (_selectedElement == null) return;
                _selectedElement.BackColorHex = string.Empty;
                _btnBackColor.BackColor = SystemColors.Control;
                MarkDirtyAndRefresh(false);
            };
            pnlBg.Controls.Add(_btnBackColor);
            pnlBg.Controls.Add(_btnClearBack);
            AddPropRow(table, ref row, "لون الخلفية:", pnlBg);

            _cmbBorderStyle = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            _cmbBorderStyle.Items.AddRange(new object[] { "Solid", "None", "Dashed", "Dotted" });
            _cmbBorderStyle.SelectedIndexChanged += (s, e) => UpdateDim(el => el.BorderStyle = _cmbBorderStyle.Text);
            AddPropRow(table, ref row, "نمط الإطار:", _cmbBorderStyle);

            _btnBorderColor = CreateColorButton("لون الإطار");
            _btnBorderColor.Click += (s, e) => PickColor(c => _selectedElement.BorderColorHex = c, _btnBorderColor);
            AddPropRow(table, ref row, "لون الإطار:", _btnBorderColor);

            _chkRtl = new CheckBox { Text = "اتجاه عربي (RTL)", AutoSize = true };
            _chkRtl.CheckedChanged += (s, e) => UpdateDim(el => el.IsRtl = _chkRtl.Checked);
            AddPropRow(table, ref row, "اتجاه النص:", _chkRtl);

            _chkHidden = new CheckBox { Text = "إخفاء هذا الحقل", AutoSize = true, ForeColor = Color.DarkRed };
            _chkHidden.CheckedChanged += (s, e) => UpdateDim(el => el.IsHidden = _chkHidden.Checked);
            AddPropRow(table, ref row, "الظهور:", _chkHidden);

            host.Controls.Add(table);
        }

        private static NumericUpDown CreateCmNumeric(decimal min, decimal max)
        {
            return new NumericUpDown
            {
                Dock = DockStyle.Fill,
                DecimalPlaces = 2,
                Increment = 0.1M,
                Minimum = min,
                Maximum = max
            };
        }

        private static Button CreateColorButton(string text)
        {
            return new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                Height = 26,
                FlatStyle = FlatStyle.Flat
            };
        }

        private static void AddPropRow(TableLayoutPanel tbl, ref int row, string caption, Control ctl)
        {
            var lbl = new Label
            {
                Text = caption,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Margin = new Padding(2, 4, 2, 4)
            };
            ctl.Margin = new Padding(2, 3, 2, 3);
            tbl.Controls.Add(lbl, 0, row);
            tbl.Controls.Add(ctl, 1, row);
            row++;
        }

        private void LoadTemplateLayout()
        {
            try
            {
                _bands = RdlcVisualLayoutService.LoadVisualBands(_template.ActiveFullPath, out _reportWidthCm);
                _lstBands.Items.Clear();
                foreach (var b in _bands)
                    _lstBands.Items.Add(b.Title);

                _isDirty = false;
                if (_bands.Count > 0)
                {
                    _lstBands.SelectedIndex = 0;
                    _lblCanvasHint.Text = $"عرض القالب: {_reportWidthCm:0.##} سم | اسحب أي حقل لتحريكه أو اسحب حوافه لتغيير المقاس، ثم اضغط (حفظ واعتماد التعديلات).";
                }
                else
                {
                    _currentBand = null;
                    _selectedElement = null;
                    _canvas.SetBand(null, _reportWidthCm);
                    _lblCanvasHint.Text = "هذا التقرير يعتمد على جدول ديناميكي متقدم (بإخفاء أعمدة)؛ استخدم زر (تعديل متقدم في Report Builder) من الشاشة السابقة لتعديله.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذّر قراءة القالب للتصميم المرئي:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SelectBand(int index)
        {
            if (index < 0 || index >= _bands.Count) return;
            _currentBand = _bands[index];
            _selectedElement = _currentBand.Elements.FirstOrDefault();

            _suppressPropEvents = true;
            _numBandHeight.Value = ClampDec(_currentBand.HeightCm, _numBandHeight.Minimum, _numBandHeight.Maximum);
            _suppressPropEvents = false;

            _canvas.SetBand(_currentBand, _reportWidthCm);
            _canvas.SelectElement(_selectedElement);
            BindElementToProperties();
        }

        private void BindElementToProperties()
        {
            _suppressPropEvents = true;
            try
            {
                bool hasEl = _selectedElement != null;
                _txtValue.Enabled = hasEl && !_selectedElement.IsExpression;
                _numLeft.Enabled = _numTop.Enabled = _numWidth.Enabled = _numHeight.Enabled = hasEl;

                bool isTb = hasEl && _selectedElement.ElementType == "Textbox";
                _cmbFont.Enabled = _numFontSize.Enabled = _chkBold.Enabled = _cmbAlign.Enabled = _cmbVAlign.Enabled = _btnForeColor.Enabled = _btnBackColor.Enabled = _btnClearBack.Enabled = _chkRtl.Enabled = isTb;
                _cmbBorderStyle.Enabled = _btnBorderColor.Enabled = hasEl && _selectedElement.ElementType != "Image";
                _chkHidden.Enabled = hasEl && !_selectedElement.HasDynamicVisibility;

                if (!hasEl)
                {
                    _lblElTitle.Text = "اختر عنصراً من اللوحة";
                    _txtValue.Text = string.Empty;
                    return;
                }

                _lblElTitle.Text = $"{_selectedElement.Name} ({_selectedElement.ElementType})";
                _txtValue.Text = _selectedElement.IsExpression
                    ? "معادلة محمية: " + RdlcVisualLayoutService.SimplifyExpressionForDisplay(_selectedElement.ValueText)
                    : _selectedElement.ValueText;

                _numLeft.Value = ClampDec(_selectedElement.LeftCm, _numLeft.Minimum, _numLeft.Maximum);
                _numTop.Value = ClampDec(_selectedElement.TopCm, _numTop.Minimum, _numTop.Maximum);
                _numWidth.Value = ClampDec(_selectedElement.WidthCm, _numWidth.Minimum, _numWidth.Maximum);
                _numHeight.Value = ClampDec(_selectedElement.HeightCm, _numHeight.Minimum, _numHeight.Maximum);

                _cmbFont.Text = _selectedElement.FontFamily ?? "Tahoma";
                _numFontSize.Value = ClampDec(_selectedElement.FontSizePt, _numFontSize.Minimum, _numFontSize.Maximum);
                _chkBold.Checked = _selectedElement.IsBold;
                _cmbAlign.SelectedItem = _cmbAlign.Items.Contains(_selectedElement.TextAlign) ? _selectedElement.TextAlign : "Right";
                _cmbVAlign.SelectedItem = _cmbVAlign.Items.Contains(_selectedElement.VerticalAlign) ? _selectedElement.VerticalAlign : "Middle";
                _cmbBorderStyle.SelectedItem = _cmbBorderStyle.Items.Contains(_selectedElement.BorderStyle) ? _selectedElement.BorderStyle : "Solid";
                _chkRtl.Checked = _selectedElement.IsRtl;
                _chkHidden.Checked = _selectedElement.IsHidden;

                _btnForeColor.BackColor = ParsePreviewColor(_selectedElement.ForeColorHex, Color.Black);
                _btnForeColor.ForeColor = GetContrastFore(_btnForeColor.BackColor);
                _btnBackColor.BackColor = ParsePreviewColor(_selectedElement.BackColorHex, SystemColors.Control);
                _btnBackColor.ForeColor = GetContrastFore(_btnBackColor.BackColor);
                _btnBorderColor.BackColor = ParsePreviewColor(_selectedElement.BorderColorHex, Color.Gray);
                _btnBorderColor.ForeColor = GetContrastFore(_btnBorderColor.BackColor);
            }
            finally
            {
                _suppressPropEvents = false;
            }
        }

        private void UpdateDim(Action<VisualElementModel> updater)
        {
            if (_suppressPropEvents || _selectedElement == null) return;
            updater(_selectedElement);
            MarkDirtyAndRefresh(false);
        }

        private void PickColor(Action<string> assignHex, Button previewBtn)
        {
            if (_selectedElement == null) return;
            using (var dlg = new ColorDialog { FullOpen = true, Color = previewBtn.BackColor })
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    string hex = ColorTranslator.ToHtml(dlg.Color);
                    assignHex(hex);
                    previewBtn.BackColor = dlg.Color;
                    previewBtn.ForeColor = GetContrastFore(dlg.Color);
                    MarkDirtyAndRefresh(false);
                }
            }
        }

        private void MarkDirtyAndRefresh(bool rebindProps = true)
        {
            _isDirty = true;
            _canvas.Invalidate();
            if (rebindProps) BindElementToProperties();
        }

        private void ApplyZoom()
        {
            string txt = (_cmbZoom.Text ?? "125%").Replace("%", "").Trim();
            if (double.TryParse(txt, out double pct))
            {
                _canvas.ZoomFactor = pct / 100.0;
                _canvas.SetBand(_currentBand, _reportWidthCm);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (_selectedElement != null && !(ActiveControl is TextBox) && !(ActiveControl is NumericUpDown) && !(ActiveControl is ComboBox))
            {
                double step = (ModifierKeys & Keys.Shift) == Keys.Shift ? 0.05 : 0.1;
                bool handled = false;

                if (keyData == Keys.Left || keyData == (Keys.Left | Keys.Shift)) { _selectedElement.LeftCm = Math.Max(0, _selectedElement.LeftCm - step); handled = true; }
                else if (keyData == Keys.Right || keyData == (Keys.Right | Keys.Shift)) { _selectedElement.LeftCm += step; handled = true; }
                else if (keyData == Keys.Up || keyData == (Keys.Up | Keys.Shift)) { _selectedElement.TopCm = Math.Max(0, _selectedElement.TopCm - step); handled = true; }
                else if (keyData == Keys.Down || keyData == (Keys.Down | Keys.Shift)) { _selectedElement.TopCm += step; handled = true; }

                if (handled)
                {
                    MarkDirtyAndRefresh(true);
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private bool SaveAndCommit()
        {
            string tempFile = null;
            try
            {
                Cursor = Cursors.WaitCursor;
                tempFile = RdlcVisualLayoutService.SaveVisualBandsToTempFile(_template.ActiveFullPath, _bands, _reportWidthCm);
                ReportValidationResult val = ReportTemplateManagerService.ValidateAndCommitTemplate(tempFile, _template.FileName, "PreEdit");

                if (!val.IsValid)
                {
                    MessageBox.Show(
                        "لم يتم اعتماد التعديل لحماية التقرير:\n\n" + val.GetSummaryText(),
                        "فشل فحص السلامة",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return false;
                }

                _isDirty = false;
                TemplateWasSaved = true;

                string msg = $"تم حفظ واعتماد التعديلات على القالب [{_template.ReportCode}] بنجاح.\nتم أخذ نسخة احتياطية تلقائية قبل الاستبدال.";
                if (val.Warnings.Count > 0) msg += "\n\n" + val.GetSummaryText();

                MessageBox.Show(msg, "تم الاعتماد بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء حفظ القالب:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                Cursor = Cursors.Default;
                try
                {
                    if (!string.IsNullOrEmpty(tempFile) && File.Exists(tempFile))
                        File.Delete(tempFile);
                }
                catch (Exception cleanupEx)
                {
                    System.Diagnostics.Debug.WriteLine($"[ReportDesigner] Failed to delete temp file '{tempFile}': {cleanupEx.Message}");
                }
            }
        }

        private static decimal ClampDec(double val, decimal min, decimal max)
        {
            decimal d = (decimal)Math.Round(val, 2);
            if (d < min) return min;
            if (d > max) return max;
            return d;
        }

        private static Color ParsePreviewColor(string colorStr, Color fallback)
        {
            if (string.IsNullOrWhiteSpace(colorStr) || colorStr.StartsWith("=")) return fallback;
            try { return ColorTranslator.FromHtml(colorStr); } catch { return fallback; }
        }

        private static Color GetContrastFore(Color bg)
        {
            int luma = (int)(bg.R * 0.299 + bg.G * 0.587 + bg.B * 0.114);
            return luma < 140 ? Color.White : Color.Black;
        }

        // =========================================================================
        // لوحة الرسم التفاعلية (سحب وإفلات + تغيير الحجم + مسطرة سنتيمترية)
        // =========================================================================
        private class DesignCanvasPanel : Panel
        {
            private const int RulerHeight = 26;
            private const int MarginPad = 14;
            private const double BasePxPerCm = 37.795;

            private VisualBandModel _band;
            private VisualElementModel _selected;
            private double _maxWidthCm = 18.7;

            private enum DragMode { None, Move, ResizeRight, ResizeLeft, ResizeBottom, ResizeTop, ResizeBottomRight }
            private DragMode _dragMode = DragMode.None;
            private Point _dragStartMouse;
            private double _origLeft, _origTop, _origWidth, _origHeight;

            public double ZoomFactor { get; set; } = 1.25;
            public bool SnapToGrid { get; set; } = true;

            public event Action<VisualElementModel> ElementSelected;
            public event Action<VisualElementModel> ElementChanged;

            public DesignCanvasPanel()
            {
                DoubleBuffered = true;
                BackColor = Color.White;
                BorderStyle = BorderStyle.FixedSingle;
            }

            private double PxPerCm => BasePxPerCm * ZoomFactor;
            private int CmToPxX(double cm) => MarginPad + (int)Math.Round(cm * PxPerCm);
            private int CmToPxY(double cm) => RulerHeight + MarginPad + (int)Math.Round(cm * PxPerCm);

            public void SetBand(VisualBandModel band, double maxWidthCm)
            {
                _band = band;
                _maxWidthCm = maxWidthCm > 1 ? maxWidthCm : 18.7;
                double wCm = Math.Max(_maxWidthCm, band?.WidthCm ?? _maxWidthCm) + 1.5;
                double hCm = Math.Max(2.2, (band?.HeightCm ?? 2.5) + 1.2);

                Width = (int)Math.Ceiling(wCm * PxPerCm) + MarginPad * 2;
                Height = RulerHeight + (int)Math.Ceiling(hCm * PxPerCm) + MarginPad * 2;
                Invalidate();
            }

            public void SelectElement(VisualElementModel el)
            {
                _selected = el;
                Invalidate();
            }

            private Rectangle GetElementRect(VisualElementModel el)
            {
                int x = CmToPxX(el.LeftCm);
                int y = CmToPxY(el.TopCm);
                int w = Math.Max(8, (int)Math.Round(el.WidthCm * PxPerCm));
                int h = el.ElementType == "Line" ? 8 : Math.Max(12, (int)Math.Round(el.HeightCm * PxPerCm));
                return new Rectangle(x, y, w, h);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // 1) المسطرة العلوية بالسنتيمترات
                using (var rulerBg = new SolidBrush(Color.FromArgb(241, 245, 249)))
                    g.FillRectangle(rulerBg, 0, 0, Width, RulerHeight);
                g.DrawLine(Pens.Gray, 0, RulerHeight, Width, RulerHeight);

                using (var rf = new Font("Tahoma", 7.5F))
                {
                    int maxTicks = (int)Math.Ceiling(_maxWidthCm) + 1;
                    for (int cm = 0; cm <= maxTicks; cm++)
                    {
                        int x = CmToPxX(cm);
                        g.DrawLine(Pens.DimGray, x, RulerHeight - 10, x, RulerHeight);
                        g.DrawString(cm.ToString(), rf, Brushes.Black, x + 2, 4);
                        int halfX = CmToPxX(cm + 0.5);
                        g.DrawLine(Pens.Silver, halfX, RulerHeight - 5, halfX, RulerHeight);
                    }
                }

                if (_band == null) return;

                // 2) حدود الشريط + الشبكة الخفيفة
                int bandX = CmToPxX(0);
                int bandY = CmToPxY(0);
                int bandW = (int)Math.Round(_band.WidthCm * PxPerCm);
                int bandH = Math.Max(20, (int)Math.Round(_band.HeightCm * PxPerCm));
                var bandRect = new Rectangle(bandX, bandY, bandW, bandH);

                using (var bBrush = new SolidBrush(Color.FromArgb(252, 253, 255)))
                    g.FillRectangle(bBrush, bandRect);

                using (var gridPen = new Pen(Color.FromArgb(235, 240, 246)))
                {
                    for (double x = 0.5; x < _band.WidthCm; x += 0.5)
                        g.DrawLine(gridPen, CmToPxX(x), bandY, CmToPxX(x), bandY + bandH);
                    for (double y = 0.5; y < _band.HeightCm; y += 0.5)
                        g.DrawLine(gridPen, bandX, CmToPxY(y), bandX + bandW, CmToPxY(y));
                }

                using (var borderPen = new Pen(Color.FromArgb(148, 163, 184), 1F) { DashStyle = DashStyle.Dash })
                    g.DrawRectangle(borderPen, bandRect);

                // خط أحمر للحد الأقصى لعرض الصفحة
                int maxX = CmToPxX(_maxWidthCm);
                using (var limitPen = new Pen(Color.FromArgb(220, 38, 38), 1.5F) { DashStyle = DashStyle.Dot })
                    g.DrawLine(limitPen, maxX, RulerHeight, maxX, Height);

                // 3) رسم العناصر
                foreach (VisualElementModel el in _band.Elements)
                {
                    Rectangle r = GetElementRect(el);
                    bool isSel = (el == _selected);

                    if (el.ElementType == "Line")
                    {
                        using (var lp = new Pen(ParsePreviewColor(el.BorderColorHex, Color.Black), 2F))
                            g.DrawLine(lp, r.Left, r.Top + 4, r.Right, r.Top + 4);
                    }
                    else
                    {
                        Color bg = el.IsHidden
                            ? Color.FromArgb(254, 226, 226)
                            : ParsePreviewColor(el.BackColorHex, Color.White);
                        using (var br = new SolidBrush(bg))
                            g.FillRectangle(br, r);

                        if (!string.Equals(el.BorderStyle, "None", StringComparison.OrdinalIgnoreCase))
                        {
                            using (var bp = new Pen(ParsePreviewColor(el.BorderColorHex, Color.LightGray), 1F))
                            {
                                if (el.BorderStyle == "Dashed") bp.DashStyle = DashStyle.Dash;
                                else if (el.BorderStyle == "Dotted") bp.DashStyle = DashStyle.Dot;
                                g.DrawRectangle(bp, r);
                            }
                        }
                        else
                        {
                            using (var gp = new Pen(Color.FromArgb(215, 222, 232), 1F) { DashStyle = DashStyle.Dot })
                                g.DrawRectangle(gp, r);
                        }

                        string displayTxt = el.IsExpression
                            ? RdlcVisualLayoutService.SimplifyExpressionForDisplay(el.ValueText)
                            : el.ValueText;
                        if (el.IsHidden) displayTxt = "(مخفي) " + displayTxt;

                        float fSize = (float)Math.Max(6.5, el.FontSizePt * ZoomFactor * 0.9);
                        using (var fnt = new Font(string.IsNullOrWhiteSpace(el.FontFamily) ? "Tahoma" : el.FontFamily, fSize, el.IsBold ? FontStyle.Bold : FontStyle.Regular))
                        using (var fg = new SolidBrush(el.IsHidden ? Color.DarkRed : ParsePreviewColor(el.ForeColorHex, Color.Black)))
                        using (var sf = new StringFormat { FormatFlags = StringFormatFlags.NoWrap, Trimming = StringTrimming.EllipsisCharacter })
                        {
                            sf.Alignment = el.TextAlign == "Center" ? StringAlignment.Center
                                : (el.TextAlign == "Left" ? StringAlignment.Near : StringAlignment.Far);
                            sf.LineAlignment = el.VerticalAlign == "Top" ? StringAlignment.Near
                                : (el.VerticalAlign == "Bottom" ? StringAlignment.Far : StringAlignment.Center);

                            g.DrawString(displayTxt, fnt, fg, RectangleF.Inflate(r, -2, -1), sf);
                        }
                    }

                    if (isSel)
                    {
                        using (var sp = new Pen(Color.FromArgb(37, 99, 235), 2F))
                            g.DrawRectangle(sp, r);

                        DrawHandle(g, r.Left, r.Top + r.Height / 2);
                        DrawHandle(g, r.Right, r.Top + r.Height / 2);
                        DrawHandle(g, r.Left + r.Width / 2, r.Bottom);
                        DrawHandle(g, r.Right, r.Bottom);
                    }
                }
            }

            private static void DrawHandle(Graphics g, int cx, int cy)
            {
                var hr = new Rectangle(cx - 3, cy - 3, 7, 7);
                g.FillRectangle(Brushes.White, hr);
                g.DrawRectangle(Pens.RoyalBlue, hr);
            }

            private DragMode HitTestHandle(Rectangle r, Point pt)
            {
                const int tol = 6;
                bool nearRight = Math.Abs(pt.X - r.Right) <= tol && pt.Y >= r.Top - tol && pt.Y <= r.Bottom + tol;
                bool nearLeft = Math.Abs(pt.X - r.Left) <= tol && pt.Y >= r.Top - tol && pt.Y <= r.Bottom + tol;
                bool nearBottom = Math.Abs(pt.Y - r.Bottom) <= tol && pt.X >= r.Left - tol && pt.X <= r.Right + tol;
                bool nearTop = Math.Abs(pt.Y - r.Top) <= tol && pt.X >= r.Left - tol && pt.X <= r.Right + tol;

                if (nearRight && nearBottom) return DragMode.ResizeBottomRight;
                if (nearRight) return DragMode.ResizeRight;
                if (nearLeft) return DragMode.ResizeLeft;
                if (nearBottom) return DragMode.ResizeBottom;
                if (nearTop) return DragMode.ResizeTop;
                if (r.Contains(pt)) return DragMode.Move;
                return DragMode.None;
            }

            protected override void OnMouseDown(MouseEventArgs e)
            {
                base.OnMouseDown(e);
                Focus();
                if (_band == null || e.Button != MouseButtons.Left) return;

                // الأولوية للعنصر المحدد حالياً لاختبار مقابض التحجيم
                if (_selected != null)
                {
                    DragMode dm = HitTestHandle(GetElementRect(_selected), e.Location);
                    if (dm != DragMode.None)
                    {
                        StartDrag(_selected, dm, e.Location);
                        return;
                    }
                }

                // البحث عن عنصر تحت المؤشر
                for (int i = _band.Elements.Count - 1; i >= 0; i--)
                {
                    VisualElementModel el = _band.Elements[i];
                    DragMode dm = HitTestHandle(GetElementRect(el), e.Location);
                    if (dm != DragMode.None)
                    {
                        _selected = el;
                        ElementSelected?.Invoke(_selected);
                        StartDrag(el, dm, e.Location);
                        Invalidate();
                        return;
                    }
                }

                _selected = null;
                ElementSelected?.Invoke(null);
                Invalidate();
            }

            private void StartDrag(VisualElementModel el, DragMode mode, Point mousePt)
            {
                _dragMode = mode;
                _dragStartMouse = mousePt;
                _origLeft = el.LeftCm;
                _origTop = el.TopCm;
                _origWidth = el.WidthCm;
                _origHeight = el.HeightCm;
            }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                if (_band == null) return;

                if (_dragMode == DragMode.None)
                {
                    if (_selected != null)
                    {
                        DragMode hover = HitTestHandle(GetElementRect(_selected), e.Location);
                        switch (hover)
                        {
                            case DragMode.ResizeLeft:
                            case DragMode.ResizeRight: Cursor = Cursors.SizeWE; break;
                            case DragMode.ResizeTop:
                            case DragMode.ResizeBottom: Cursor = Cursors.SizeNS; break;
                            case DragMode.ResizeBottomRight: Cursor = Cursors.SizeNWSE; break;
                            case DragMode.Move: Cursor = Cursors.SizeAll; break;
                            default: Cursor = Cursors.Default; break;
                        }
                    }
                    else Cursor = Cursors.Default;
                    return;
                }

                if (_selected == null) return;

                double dxCm = (e.X - _dragStartMouse.X) / PxPerCm;
                double dyCm = (e.Y - _dragStartMouse.Y) / PxPerCm;

                switch (_dragMode)
                {
                    case DragMode.Move:
                        _selected.LeftCm = Snap(Math.Max(0, _origLeft + dxCm));
                        _selected.TopCm = Snap(Math.Max(0, _origTop + dyCm));
                        break;
                    case DragMode.ResizeRight:
                        _selected.WidthCm = Snap(Math.Max(0.2, _origWidth + dxCm));
                        break;
                    case DragMode.ResizeLeft:
                        double newLeft = Snap(Math.Max(0, _origLeft + dxCm));
                        double diff = newLeft - _origLeft;
                        if (_origWidth - diff >= 0.2)
                        {
                            _selected.LeftCm = newLeft;
                            _selected.WidthCm = Snap(_origWidth - diff);
                        }
                        break;
                    case DragMode.ResizeBottom:
                        _selected.HeightCm = Snap(Math.Max(0.2, _origHeight + dyCm));
                        break;
                    case DragMode.ResizeTop:
                        double newTop = Snap(Math.Max(0, _origTop + dyCm));
                        double diffY = newTop - _origTop;
                        if (_origHeight - diffY >= 0.2)
                        {
                            _selected.TopCm = newTop;
                            _selected.HeightCm = Snap(_origHeight - diffY);
                        }
                        break;
                    case DragMode.ResizeBottomRight:
                        _selected.WidthCm = Snap(Math.Max(0.2, _origWidth + dxCm));
                        _selected.HeightCm = Snap(Math.Max(0.2, _origHeight + dyCm));
                        break;
                }

                ElementChanged?.Invoke(_selected);
                Invalidate();
            }

            protected override void OnMouseUp(MouseEventArgs e)
            {
                base.OnMouseUp(e);
                _dragMode = DragMode.None;
            }

            private double Snap(double cm)
            {
                return SnapToGrid ? Math.Round(cm * 10.0) / 10.0 : Math.Round(cm, 2);
            }
        }
    }
}