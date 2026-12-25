using AlRowad_ERP.Models.Reports;
using AlRowad_ERP.Services.Reports;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace AlRowad_ERP.UI.Reports
{
    public class Frm_ReportTemplatesManager : Form
    {
        private List<ReportTemplateInfo> _allTemplates = new List<ReportTemplateInfo>();
        private string _customBuilderPath = string.Empty;

        private TextBox _txtSearch;
        private DataGridView _dgvTemplates;
        private ListBox _lstBackups;
        private Label _lblStatus;
        private Button _btnVisualEdit;
        private Button _btnBuilderEdit;
        private Button _btnManualBackup;
        private Button _btnRestoreSelected;
        private Button _btnRestoreFactory;
        private Button _btnValidate;

        public Frm_ReportTemplatesManager()
        {
            InitializeManagerUi();
            LoadTemplatesGrid();
        }

        private void InitializeManagerUi()
        {
            Text = "إدارة وتخصيص قوالب التقارير والنسخ الاحتياطية - نظام الرواد ERP";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Size = new Size(1160, 680);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Tahoma", 9F);
            BackColor = Color.FromArgb(248, 250, 252);

            // 1) ترويسة إرشادية عليا
            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 112,
                BackColor = Color.FromArgb(15, 41, 66),
                Padding = new Padding(12)
            };

            var lblTitle = new Label
            {
                Text = "مركز إدارة وتخصيص قوالب التقارير (بدون Visual Studio)",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Tahoma", 11.5F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            var lblNote = new Label
            {
                Text = "حماية تلقائية: يأخذ النظام نسخة احتياطية إجبارية قبل أي تعديل، ويفحص سلامة القالب قبل اعتماده، ويتيح الاستعادة الفورية أو ضبط المصنع بضغطة زر.",
                Dock = DockStyle.Top,
                Height = 24,
                Font = new Font("Tahoma", 8.5F),
                ForeColor = Color.FromArgb(191, 219, 254),
                TextAlign = ContentAlignment.MiddleRight
            };

            var btnPickFolder = MakeActionBtn("تغيير مجلد القوالب...", Color.FromArgb(3, 105, 161), 150);
            btnPickFolder.Click += (s, e) =>
            {
                using (var fbd = new FolderBrowserDialog
                {
                    Description = "اختر مجلد قوالب التقارير (Templates) الذي يحتوي على ملفات .rdlc",
                    SelectedPath = ReportTemplateManagerService.GetActiveTemplatesDirectory()
                })
                {
                    if (fbd.ShowDialog(this) == DialogResult.OK)
                    {
                        ReportTemplateManagerService.SetCustomTemplatesDirectory(fbd.SelectedPath);
                        LoadTemplatesGrid();
                    }
                }
            };


            var pnlActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false
            };

            _btnVisualEdit = MakeActionBtn("تعديل في المصمم المدمج", Color.FromArgb(37, 99, 235), 185);
            _btnVisualEdit.Click += (s, e) => OpenVisualDesigner();

            _btnBuilderEdit = MakeActionBtn("تعديل متقدم (Report Builder)", Color.FromArgb(124, 58, 237), 205);
            _btnBuilderEdit.Click += async (s, e) => await OpenInReportBuilderAsync();

            _btnManualBackup = MakeActionBtn("نسخة احتياطية الآن", Color.FromArgb(13, 148, 136), 145);
            _btnManualBackup.Click += (s, e) => TakeManualBackup();

            _btnValidate = MakeActionBtn("فحص السلامة", Color.FromArgb(71, 85, 105), 115);
            _btnValidate.Click += (s, e) => ValidateSelectedTemplate();

            _btnRestoreFactory = MakeActionBtn("استعادة ضبط المصنع", Color.FromArgb(185, 28, 28), 155);
            _btnRestoreFactory.Click += (s, e) => RestoreFactory();

            var btnOpenFolder = MakeActionBtn("فتح المجلد", Color.FromArgb(51, 65, 85), 95);
            btnOpenFolder.Click += (s, e) =>
            {
                string dir = ReportTemplateManagerService.GetActiveTemplatesDirectory();
                if (Directory.Exists(dir)) Process.Start("explorer.exe", dir);
            };

            pnlActions.Controls.AddRange(new Control[]
            {
                _btnVisualEdit, _btnBuilderEdit, _btnManualBackup, _btnValidate, _btnRestoreFactory, btnOpenFolder
            });

            pnlTop.Controls.Add(pnlActions);
            pnlTop.Controls.Add(lblNote);
            pnlTop.Controls.Add(lblTitle);

            // 2) شريط البحث
            var pnlSearch = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(12, 6, 12, 6) };
            var lblSearch = new Label { Text = "بحث بالرمز أو الاسم:", Dock = DockStyle.Right, Width = 135, TextAlign = ContentAlignment.MiddleRight };
            _txtSearch = new TextBox { Dock = DockStyle.Fill, Font = new Font("Tahoma", 9.5F) };
            _txtSearch.TextChanged += (s, e) => BindFilteredTemplates();
            pnlSearch.Controls.Add(_txtSearch);
            pnlSearch.Controls.Add(lblSearch);

            // 3) المحتوى الرئيسي (جدول القوالب + لوحة النسخ الاحتياطية)
            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 330,
                Padding = new Padding(12, 0, 12, 8)
            };

            _dgvTemplates = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoGenerateColumns = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowTemplate = { Height = 28 }
            };

            _dgvTemplates.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ReportCode", HeaderText = "الرمز", FillWeight = 12 });
            _dgvTemplates.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DisplayNameAr", HeaderText = "اسم التقرير", FillWeight = 32 });
            _dgvTemplates.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FileName", HeaderText = "ملف القالب", FillWeight = 28 });
            _dgvTemplates.Columns.Add(new DataGridViewTextBoxColumn { Name = "ColStatus", HeaderText = "الحالة", FillWeight = 11 });
            _dgvTemplates.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "BackupCount", HeaderText = "النسخ", FillWeight = 7 });
            _dgvTemplates.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LastModified", HeaderText = "آخر تعديل", FillWeight = 16, DefaultCellStyle = { Format = "yyyy/MM/dd HH:mm" } });

            _dgvTemplates.CellFormatting += (s, e) =>
            {
                if (_dgvTemplates.Columns[e.ColumnIndex].Name == "ColStatus" && e.RowIndex >= 0)
                {
                    var item = _dgvTemplates.Rows[e.RowIndex].DataBoundItem as ReportTemplateInfo;
                    if (item != null)
                    {
                        e.Value = item.IsCustomized ? "معدّل" : "أصلي (مصنع)";
                        e.CellStyle.ForeColor = item.IsCustomized ? Color.FromArgb(180, 83, 9) : Color.FromArgb(21, 128, 61);
                        e.CellStyle.Font = new Font(_dgvTemplates.Font, FontStyle.Bold);
                    }
                }
            };
            _dgvTemplates.SelectionChanged += (s, e) => LoadSelectedReportBackups();
            _dgvTemplates.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) OpenVisualDesigner(); };

            split.Panel1.Controls.Add(_dgvTemplates);

            // لوحة النسخ الاحتياطية السفلية
            var grpBak = new GroupBox
            {
                Text = "سجل النسخ الاحتياطية للتقرير المحدد (للاستعادة الفورية عند الحاجة)",
                Dock = DockStyle.Fill,
                Padding = new Padding(8)
            };

            var pnlBakBtns = new Panel { Dock = DockStyle.Left, Width = 195, Padding = new Padding(6) };
            _btnRestoreSelected = MakeActionBtn("استعادة النسخة المحددة", Color.FromArgb(217, 119, 6), 180);
            _btnRestoreSelected.Dock = DockStyle.Top;
            _btnRestoreSelected.Click += (s, e) => RestoreSelectedBackup();
            pnlBakBtns.Controls.Add(_btnRestoreSelected);

            _lstBackups = new ListBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Tahoma", 9F),
                DisplayMember = "DisplayText"
            };

            grpBak.Controls.Add(_lstBackups);
            grpBak.Controls.Add(pnlBakBtns);
            split.Panel2.Controls.Add(grpBak);

            // 4) شريط الحالة السفلي
            _lblStatus = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 28,
                BackColor = Color.FromArgb(226, 232, 240),
                ForeColor = Color.FromArgb(15, 41, 66),
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(10, 0, 10, 0)
            };

            Controls.Add(split);
            Controls.Add(pnlSearch);
            Controls.Add(pnlTop);
            Controls.Add(_lblStatus);
        }

        private static Button MakeActionBtn(string text, Color bg, int width)
        {
            return new Button
            {
                Text = text,
                BackColor = bg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Width = width,
                Height = 32,
                Font = new Font("Tahoma", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(4, 3, 0, 0)
            };
        }

        private ReportTemplateInfo GetSelectedTemplate()
        {
            if (_dgvTemplates.CurrentRow == null) return null;
            return _dgvTemplates.CurrentRow.DataBoundItem as ReportTemplateInfo;
        }

        private void LoadTemplatesGrid(string selectFileName = null)
        {
            _allTemplates = ReportTemplateManagerService.GetAllTemplates();
            BindFilteredTemplates(selectFileName);
            _lblStatus.Text = $"مجلد القوالب النشط: {ReportTemplateManagerService.GetActiveTemplatesDirectory()}  |  إجمالي القوالب: {_allTemplates.Count}";
        }

        private void BindFilteredTemplates(string selectFileName = null)
        {
            string q = (_txtSearch.Text ?? string.Empty).Trim();
            List<ReportTemplateInfo> list = string.IsNullOrWhiteSpace(q)
                ? _allTemplates
                : _allTemplates.Where(t =>
                    (t.ReportCode != null && t.ReportCode.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (t.DisplayNameAr != null && t.DisplayNameAr.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (t.FileName != null && t.FileName.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();

            _dgvTemplates.DataSource = null;
            _dgvTemplates.DataSource = list;

            if (!string.IsNullOrWhiteSpace(selectFileName))
            {
                foreach (DataGridViewRow row in _dgvTemplates.Rows)
                {
                    var item = row.DataBoundItem as ReportTemplateInfo;
                    if (item != null && string.Equals(item.FileName, selectFileName, StringComparison.OrdinalIgnoreCase))
                    {
                        row.Selected = true;
                        _dgvTemplates.CurrentCell = row.Cells[0];
                        break;
                    }
                }
            }

            LoadSelectedReportBackups();
        }

        private void LoadSelectedReportBackups()
        {
            var tpl = GetSelectedTemplate();
            _lstBackups.DataSource = null;
            if (tpl == null) return;

            var backups = ReportTemplateManagerService.GetBackupsForReport(tpl.FileName);
            _lstBackups.DataSource = backups;
            _btnRestoreSelected.Enabled = backups.Count > 0;
            _btnRestoreFactory.Enabled = tpl.HasFactoryCopy;
        }

        private void OpenVisualDesigner()
        {
            var tpl = GetSelectedTemplate();
            if (tpl == null) return;

            using (var dlg = new Frm_VisualReportDesigner(tpl))
            {
                dlg.ShowDialog(this);
                if (dlg.TemplateWasSaved)
                    LoadTemplatesGrid(tpl.FileName);
            }
        }

        private async System.Threading.Tasks.Task OpenInReportBuilderAsync()
        {
            var tpl = GetSelectedTemplate();
            if (tpl == null) return;

            string exePath = ReportTemplateManagerService.FindReportBuilderExePath(_customBuilderPath);
            if (string.IsNullOrWhiteSpace(exePath))
            {
                DialogResult dr = MessageBox.Show(
                    "لم يتم العثور تلقائياً على برنامج Microsoft Report Builder على هذا الجهاز.\n\n" +
                    "• اضغط (نعم) لتحديد ملف MSReportBuilder.exe يدوياً إذا كان مثبّتاً لديك.\n" +
                    "• اضغط (لا) للإلغاء (يمكنك تحميل Microsoft Report Builder مجاناً من موقع مايكروسوفت لتعديلات التقارير المتقدمة).",
                    "برنامج التعديل المتقدم غير مثبّت",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (dr != DialogResult.Yes) return;

                using (var ofd = new OpenFileDialog
                {
                    Title = "حدد ملف MSReportBuilder.exe",
                    Filter = "Microsoft Report Builder|MSReportBuilder.exe|Executable|*.exe"
                })
                {
                    if (ofd.ShowDialog(this) != DialogResult.OK) return;
                    _customBuilderPath = ofd.FileName;
                    exePath = _customBuilderPath;
                }
            }

            try
            {
                SetBusy(true, $"جاري تعديل القالب [{tpl.ReportCode}] في Report Builder... احفظ وأغلق البرنامج لاعتماد التعديلات تلقائياً.");
                var outcome = await ReportTemplateManagerService.EditWithReportBuilderAsync(tpl.FileName, exePath);

                if (outcome.Item1)
                {
                    string msg = outcome.Item3;
                    if (outcome.Item2.Warnings.Count > 0) msg += "\n\n" + outcome.Item2.GetSummaryText();
                    MessageBox.Show(msg, "تم اعتماد التعديل", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTemplatesGrid(tpl.FileName);
                }
                else if (!outcome.Item2.IsValid)
                {
                    MessageBox.Show(outcome.Item3 + "\n\n" + outcome.Item2.GetSummaryText(), "تم رفض التعديل لحماية التقرير", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    LoadTemplatesGrid(tpl.FileName);
                }
                else
                {
                    MessageBox.Show(outcome.Item3, "معلومة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadTemplatesGrid(tpl.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تشغيل Report Builder:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false, $"مجلد القوالب النشط: {ReportTemplateManagerService.GetActiveTemplatesDirectory()}  |  إجمالي القوالب: {_allTemplates.Count}");
            }
        }

        private void TakeManualBackup()
        {
            var tpl = GetSelectedTemplate();
            if (tpl == null) return;

            try
            {
                string path = ReportTemplateManagerService.CreateMandatoryBackup(tpl.FileName, "Manual");
                MessageBox.Show($"تم حفظ نسخة احتياطية بنجاح:\n{Path.GetFileName(path)}", "نسخ احتياطي", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTemplatesGrid(tpl.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذّر إنشاء النسخة الاحتياطية:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ValidateSelectedTemplate()
        {
            var tpl = GetSelectedTemplate();
            if (tpl == null) return;

            var res = ReportTemplateManagerService.ValidateRdlcFile(tpl.ActiveFullPath, tpl.FileName);
            if (res.IsValid)
            {
                string txt = $"القالب [{tpl.ReportCode}] سليم 100% وجاهز للطباعة.";
                if (res.Warnings.Count > 0) txt += "\n\n" + res.GetSummaryText();
                MessageBox.Show(txt, "نتيجة الفحص", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"تم اكتشاف مشكلة في القالب [{tpl.ReportCode}]:\n\n" + res.GetSummaryText(), "نتيجة الفحص", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RestoreSelectedBackup()
        {
            var tpl = GetSelectedTemplate();
            var bak = _lstBackups.SelectedItem as ReportBackupInfo;
            if (tpl == null || bak == null) return;

            if (MessageBox.Show($"هل تريد استعادة التقرير [{tpl.ReportCode}] إلى النسخة المؤرّخة:\n{bak.DisplayText}؟",
                "تأكيد الاستعادة", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                ReportTemplateManagerService.RestoreSpecificBackup(tpl.FileName, bak.FullPath);
                MessageBox.Show("تمت الاستعادة بنجاح.", "استعادة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTemplatesGrid(tpl.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذّرت الاستعادة:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RestoreFactory()
        {
            var tpl = GetSelectedTemplate();
            if (tpl == null) return;

            if (MessageBox.Show($"هل تريد إعادة القالب [{tpl.ReportCode}] ({tpl.DisplayNameAr}) إلى نسخة ضبط المصنع الأصلية؟\n(سيتم حفظ نسخة احتياطية من التعديل الحالي قبل الاستعادة).",
                "تأكيد استعادة المصنع", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                ReportTemplateManagerService.RestoreFactoryDefault(tpl.FileName);
                MessageBox.Show("تمت استعادة نسخة المصنع بنجاح.", "ضبط المصنع", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadTemplatesGrid(tpl.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذّرت استعادة نسخة المصنع:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetBusy(bool busy, string statusText)
        {
            UseWaitCursor = busy;
            _btnVisualEdit.Enabled = !busy;
            _btnBuilderEdit.Enabled = !busy;
            _btnManualBackup.Enabled = !busy;
            _btnRestoreFactory.Enabled = !busy;
            _btnValidate.Enabled = !busy;
            _lblStatus.Text = statusText;
        }
    }
}