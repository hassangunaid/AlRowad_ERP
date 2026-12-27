using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Repositories;
using AlRowad_ERP.Services.Reports;
using AlRowad_ERP.UI.Base;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.Reports.Form
{
    public enum ReportPageOrientation
    {
        Portrait = 0,   // A4 عمودي -> Rpt_Master.rdlc
        Landscape = 1   // A4 أفقي  -> Rpt_Master_Landscape.rdlc
    }

    public partial class Frm_ReportViewer : BaseEntryForm
    {
        private readonly CompanyRepository _companyRepo;
        private readonly ReportScrollFilter _scrollFilter;
        private readonly HashSet<string> _attemptedRecoveryFiles =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        private ReportViewer _reportViewer;
        private string _currentReportCode = string.Empty;
        private string _currentReportName = string.Empty;
        private string _currentReportFullPath = string.Empty;
        private string _currentMasterName = string.Empty;
        private string _currentDataSetName = string.Empty;
        private static Icon _cachedReportIcon;

        public Frm_ReportViewer()
        {
            InitializeComponent();
            _companyRepo = new CompanyRepository();

            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.ShowInTaskbar = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.Icon = GetCachedReportIcon();

            _scrollFilter = new ReportScrollFilter(this);
            Application.AddMessageFilter(_scrollFilter);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Icon reportIcon = GetCachedReportIcon();
            if (reportIcon != null && !this.IsDisposed)
                this.Icon = reportIcon;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            SetWindowAppUserModelId(this.Handle, "AlRowad.ERP.ReportViewer.IndependentWindow");
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_scrollFilter != null)
            {
                Application.RemoveMessageFilter(_scrollFilter);
            }

            if (_reportViewer != null && !_reportViewer.IsDisposed)
            {
                try
                {
                    _reportViewer.LocalReport.ReleaseSandboxAppDomain();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Frm_ReportViewer.ReleaseSandboxAppDomain skipped: {ex.Message}");
                }

                _reportViewer.Dispose();
                _reportViewer = null;
            }

            base.OnFormClosed(e);
        }

        #region نقاط الدخول المركزية (نافذة مستقلة لكل تقرير + توافق رجعي)

        public static Task OpenReportWindowAsync(
            string reportFileOrPath,
            string dataSetName,
            object dataSource,
            string reportTitle = "تقرير نظام الرواد",
            Dictionary<string, string> extraParameters = null,
            string windowTitle = null,
            ReportPageOrientation orientation = ReportPageOrientation.Portrait)
        {
            var viewerForm = new Frm_ReportViewer();
            viewerForm.Show();
            viewerForm.BringToFront();
            viewerForm.Activate();

            return viewerForm.LoadReportAsync(
                reportFileOrPath,
                dataSetName,
                dataSource,
                reportTitle,
                extraParameters,
                windowTitle,
                orientation);
        }

        public static Task OpenDynamicMasterReportWindowAsync(
            string childReportFileName,
            string dataSetName,
            object dataSource,
            string reportTitle,
            Dictionary<string, string> extraParameters = null,
            ReportPageOrientation orientation = ReportPageOrientation.Portrait,
            string windowTitle = null)
        {
            var viewerForm = new Frm_ReportViewer();
            viewerForm.Show();
            viewerForm.BringToFront();
            viewerForm.Activate();

            return viewerForm.LoadDynamicMasterReportAsync(
                childReportFileName,
                dataSetName,
                dataSource,
                reportTitle,
                extraParameters,
                orientation,
                windowTitle);
        }

        // توافق رجعي لجميع الشاشات القديمة في النظام دون أي تعديل عليها
        public static Task OpenReportTabAsync(
            string reportFileOrPath,
            string dataSetName,
            object dataSource,
            string reportTitle = "تقرير نظام الرواد",
            Dictionary<string, string> extraParameters = null,
            string tabTitle = null)
        {
            return OpenReportWindowAsync(
                reportFileOrPath,
                dataSetName,
                dataSource,
                reportTitle,
                extraParameters,
                tabTitle);
        }

        public static Task OpenDynamicMasterReportTabAsync(
            string childReportFileName,
            string dataSetName,
            object dataSource,
            string reportTitle,
            Dictionary<string, string> extraParameters = null,
            ReportPageOrientation orientation = ReportPageOrientation.Portrait)
        {
            return OpenDynamicMasterReportWindowAsync(
                childReportFileName,
                dataSetName,
                dataSource,
                reportTitle,
                extraParameters,
                orientation);
        }

        #endregion

        #region محرك التحميل الديناميكي (الأب العمودي / الأفقي + الفرعي) والعادي

        private static string ResolveMasterFileName(ReportPageOrientation orientation)
        {
            return orientation == ReportPageOrientation.Landscape
                ? "Rpt_Master_Landscape.rdlc"
                : "Rpt_Master.rdlc";
        }

        public async Task LoadDynamicMasterReportAsync(
            string childReportFileName,
            string dataSetName,
            object dataSource,
            string reportTitle,
            Dictionary<string, string> extraParameters = null,
            ReportPageOrientation orientation = ReportPageOrientation.Portrait,
            string windowTitle = null)
        {
            try
            {
                string effectiveTitle = !string.IsNullOrWhiteSpace(windowTitle)
                    ? windowTitle
                    : (reportTitle ?? "تقرير نظام الرواد");

                string masterFileName = ResolveMasterFileName(orientation);
                string masterReportPath = ResolveReportPath(masterFileName);
                string childReportPath = ResolveReportPath(childReportFileName);
                string childReportNameWithoutExt = Path.GetFileNameWithoutExtension(childReportPath);

                ApplyReportIdentity(effectiveTitle, childReportPath, dataSetName, masterFileName);

                ReportViewer reportViewer = CreateConfiguredViewer();
                reportViewer.LocalReport.DataSources.Clear();

                string masterXml = File.ReadAllText(masterReportPath);
                masterXml = masterXml.Replace("CHILD_REPORT_PLACEHOLDER", childReportNameWithoutExt);

                using (var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(masterXml)))
                {
                    reportViewer.LocalReport.LoadReportDefinition(stream);
                }

                using (var childReader = new StreamReader(childReportPath, System.Text.Encoding.UTF8))
                {
                    reportViewer.LocalReport.LoadSubreportDefinition(childReportNameWithoutExt, childReader);
                }

                reportViewer.LocalReport.SubreportProcessing += (sender, e) =>
                {
                    if (!string.IsNullOrWhiteSpace(dataSetName) && dataSource != null)
                    {
                        e.DataSources.Clear();
                        e.DataSources.Add(new ReportDataSource(dataSetName, dataSource));
                    }
                };

                await ApplyStandardParametersAsync(reportViewer.LocalReport, reportTitle, extraParameters);
                ApplyPageAndDisplaySettings(reportViewer, orientation);

                MountViewer(reportViewer);
            }
            catch (Exception ex)
            {
                string detailedError = ex.InnerException?.InnerException?.Message
                    ?? ex.InnerException?.Message
                    ?? ex.Message;

                DatabaseHelper.LogSystemError(detailedError, ex.StackTrace, "Frm_ReportViewer_LoadDynamicMasterReportAsync");

                string masterFileName = ResolveMasterFileName(orientation);
                if (TryOfferAutoRecovery(childReportFileName, detailedError) ||
                    TryOfferAutoRecovery(masterFileName, detailedError))
                {
                    await LoadDynamicMasterReportAsync(
                        childReportFileName, dataSetName, dataSource, reportTitle, extraParameters, orientation, windowTitle);
                    return;
                }

                MessageBox.Show($"خطأ تقني في تشغيل التقرير:\n{detailedError}", "خطأ محرك التقارير", MessageBoxButtons.OK, MessageBoxIcon.Error);

                if (!this.IsDisposed)
                    this.Close();
            }
        }

        public async Task LoadReportAsync(
            string reportFileOrPath,
            string dataSetName,
            object dataSource,
            string reportTitle = "تقرير نظام الرواد",
            Dictionary<string, string> extraParameters = null,
            string windowTitle = null,
            ReportPageOrientation orientation = ReportPageOrientation.Portrait)
        {
            try
            {
                string effectiveTitle = !string.IsNullOrWhiteSpace(windowTitle)
                    ? windowTitle
                    : (reportTitle ?? "تقرير نظام الرواد");

                string resolvedPath = ResolveReportPath(reportFileOrPath);
                ApplyReportIdentity(effectiveTitle, resolvedPath, dataSetName, "مستقل (بدون قالب أب)");

                ReportViewer reportViewer = CreateConfiguredViewer();
                reportViewer.LocalReport.DataSources.Clear();
                reportViewer.LocalReport.ReportPath = resolvedPath;

                if (!string.IsNullOrWhiteSpace(dataSetName) && dataSource != null)
                {
                    reportViewer.LocalReport.DataSources.Add(new ReportDataSource(dataSetName, dataSource));
                }

                await ApplyStandardParametersAsync(reportViewer.LocalReport, reportTitle, extraParameters);
                ApplyPageAndDisplaySettings(reportViewer, orientation);

                MountViewer(reportViewer);
            }
            catch (Exception ex)
            {
                string detailedError = ex.InnerException?.InnerException?.Message
                    ?? ex.InnerException?.Message
                    ?? ex.Message;

                DatabaseHelper.LogSystemError(detailedError, ex.StackTrace, "Frm_ReportViewer_LoadReportAsync");

                if (TryOfferAutoRecovery(reportFileOrPath, detailedError))
                {
                    await LoadReportAsync(
                        reportFileOrPath, dataSetName, dataSource, reportTitle, extraParameters, windowTitle, orientation);
                    return;
                }

                MessageBox.Show($"خطأ تقني في تشغيل التقرير:\n{detailedError}", "خطأ محرك التقارير", MessageBoxButtons.OK, MessageBoxIcon.Error);

                if (!this.IsDisposed)
                    this.Close();
            }
        }

        private static ReportViewer CreateConfiguredViewer()
        {
            return new ReportViewer
            {
                Dock = DockStyle.Fill,
                ProcessingMode = ProcessingMode.Local,
                RightToLeft = RightToLeft.No
            };
        }

        private async Task ApplyStandardParametersAsync(
            LocalReport localReport,
            string reportTitle,
            Dictionary<string, string> extraParameters)
        {
            var companyInfo = await _companyRepo.GetCompanyInfoAsync();
            var allParams = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["NumberFormat"] = SystemSettingsHelper.GetFormatString(NumericCategory.AccountingAmount),
                ["CompanyNameAr"] = companyInfo?.Company_Name_Ar ?? string.Empty,
                ["CompanyNameEn"] = companyInfo?.Company_Name_En ?? string.Empty,
                ["CompanyActivityDesc"] = companyInfo?.Company_Activity_Desc ?? string.Empty,
                ["CompanyAddress"] = companyInfo?.Address ?? string.Empty,
                ["CompanyPhone"] = companyInfo?.Phone ?? string.Empty,
                ["TaxNumber"] = companyInfo?.Tax_Number ?? string.Empty,
                ["CommercialRecord"] = companyInfo?.Commercial_Record ?? string.Empty,
                ["CompanyLogo"] = companyInfo?.Logo != null ? Convert.ToBase64String(companyInfo.Logo) : string.Empty,
                ["ReportTitle"] = reportTitle ?? "تقرير نظام الرواد",
                ["PrintDate"] = $"تاريخ الطباعة: {DateTime.Now:yyyy/MM/dd HH:mm} | المستخدم: {SystemConstants.CurrentUser?.Username ?? "System"}"
            };

            if (extraParameters != null)
            {
                foreach (var kvp in extraParameters)
                    allParams[kvp.Key] = kvp.Value ?? string.Empty;
            }

            var definedParamInfo = localReport.GetParameters();
            var validParametersToSet = new List<ReportParameter>();

            foreach (var paramInfo in definedParamInfo)
            {
                if (allParams.TryGetValue(paramInfo.Name, out string val))
                    validParametersToSet.Add(new ReportParameter(paramInfo.Name, val));
            }

            if (validParametersToSet.Count > 0)
                localReport.SetParameters(validParametersToSet);
        }

        private static void ApplyPageAndDisplaySettings(ReportViewer reportViewer, ReportPageOrientation orientation)
        {
            var pageSettings = new PageSettings
            {
                Landscape = (orientation == ReportPageOrientation.Landscape),
                PaperSize = new PaperSize("A4", 827, 1169),
                Margins = new Margins(20, 20, 20, 20)
            };

            reportViewer.SetPageSettings(pageSettings);
            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.PageWidth;
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 100;
        }

        private void MountViewer(ReportViewer reportViewer)
        {
            if (this.IsDisposed || pnlReportHost == null || pnlReportHost.IsDisposed)
                return;

            if (_reportViewer != null && !_reportViewer.IsDisposed)
            {
                pnlReportHost.Controls.Remove(_reportViewer);
                _reportViewer.Dispose();
            }

            _reportViewer = reportViewer;
            pnlReportHost.Controls.Clear();
            pnlReportHost.Controls.Add(_reportViewer);
            _reportViewer.RefreshReport();
        }

        public static string ResolveReportPath(string reportFileName)
        {
            if (File.Exists(reportFileName)) return reportFileName;

            string activeCustomPath = ReportTemplateManagerService.ResolveActiveTemplatePath(reportFileName);
            if (!string.IsNullOrWhiteSpace(activeCustomPath) && File.Exists(activeCustomPath))
                return activeCustomPath;

            string fileNameOnly = Path.GetFileName(reportFileName);
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string projectDir = Path.GetFullPath(Path.Combine(baseDir, @"..\..\"));

            string[] candidatePaths = new[]
            {
                Path.Combine(projectDir, "Reports", "Templates", fileNameOnly),
                Path.Combine(projectDir, "Reports", fileNameOnly),
                Path.Combine(baseDir, "Reports", "Templates", fileNameOnly),
                Path.Combine(baseDir, "Reports", fileNameOnly),
                Path.Combine(baseDir, fileNameOnly)
            };

            foreach (var path in candidatePaths)
            {
                if (File.Exists(path)) return path;
            }

            throw new FileNotFoundException($"لم يتم العثور على ملف التقرير ({fileNameOnly}) في أي من المسارات المعتمدة.");
        }

        #endregion

        #region الأيقونة وعزل شريط المهام

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr hIcon);

        [DllImport("shell32.dll", SetLastError = true)]
        private static extern int SHGetPropertyStoreForWindow(IntPtr handle, ref Guid riid, [Out, MarshalAs(UnmanagedType.Interface)] out IPropertyStore propertyStore);

        [ComImport, Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IPropertyStore
        {
            int GetCount([Out] out uint cProps);
            int GetAt([In] uint iProp, out PropertyKey pkey);
            int GetValue([In] ref PropertyKey key, [Out] out PropVariant pv);
            int SetValue([In] ref PropertyKey key, [In] ref PropVariant pv);
            int Commit();
        }

        [StructLayout(LayoutKind.Sequential, Pack = 4)]
        private struct PropertyKey { public Guid fmtid; public uint pid; }

        [StructLayout(LayoutKind.Explicit)]
        private struct PropVariant { [FieldOffset(0)] public ushort vt; [FieldOffset(8)] public IntPtr pszVal; }

        private static void SetWindowAppUserModelId(IntPtr hwnd, string appId)
        {
            try
            {
                Guid iid = new Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99");
                if (SHGetPropertyStoreForWindow(hwnd, ref iid, out IPropertyStore store) == 0 && store != null)
                {
                    PropertyKey pkey = new PropertyKey { fmtid = new Guid("9F4C2855-9F79-4B39-A8D0-E1D42DE1D5F3"), pid = 5 };
                    PropVariant pv = new PropVariant { vt = 31, pszVal = Marshal.StringToCoTaskMemUni(appId) };
                    store.SetValue(ref pkey, ref pv);
                    store.Commit();
                    Marshal.FreeCoTaskMem(pv.pszVal);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Frm_ReportViewer.SetAppUserModelId skipped: {ex.Message}");
            }
        }

        private static Icon GetCachedReportIcon()
        {
            if (_cachedReportIcon != null) return _cachedReportIcon;

            using (var bmp = new Bitmap(32, 32))
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (Brush bgBrush = new SolidBrush(Color.FromArgb(0, 78, 152))) g.FillRectangle(bgBrush, 2, 2, 28, 28);
                using (Brush pageBrush = new SolidBrush(Color.White)) g.FillRectangle(pageBrush, 6, 5, 20, 22);
                using (Pen linePen = new Pen(Color.FromArgb(0, 78, 152), 2))
                {
                    g.DrawLine(linePen, 9, 10, 23, 10);
                    g.DrawLine(linePen, 9, 15, 23, 15);
                    g.DrawLine(linePen, 9, 20, 18, 20);
                }

                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    using (var temp = Icon.FromHandle(hIcon))
                    {
                        _cachedReportIcon = (Icon)temp.Clone();
                    }
                }
                finally
                {
                    DestroyIcon(hIcon);
                }
            }

            return _cachedReportIcon;
        }

        #endregion

        #region محرك التمرير الآمن المعزول لكل نافذة

        private class ReportScrollFilter : IMessageFilter
        {
            private const int WM_MOUSEWHEEL = 0x020A;
            private const int WM_VSCROLL = 0x0115;
            private const int SB_LINEUP = 0;
            private const int SB_LINEDOWN = 1;
            private const uint GA_ROOT = 2;

            private readonly System.Windows.Forms.Form _ownerForm;

            [DllImport("user32.dll")]
            private static extern IntPtr WindowFromPoint(Point pt);

            [DllImport("user32.dll")]
            private static extern IntPtr GetAncestor(IntPtr hWnd, uint gaFlags);

            [DllImport("user32.dll")]
            private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

            public ReportScrollFilter(System.Windows.Forms.Form ownerForm)
            {
                _ownerForm = ownerForm;
            }

            public bool PreFilterMessage(ref Message m)
            {
                if (m.Msg == WM_MOUSEWHEEL &&
                    _ownerForm != null &&
                    !_ownerForm.IsDisposed &&
                    _ownerForm.Visible &&
                    _ownerForm.IsHandleCreated)
                {
                    if ((Control.ModifierKeys & Keys.Control) == Keys.Control) return false;

                    IntPtr hWndUnderMouse = WindowFromPoint(Cursor.Position);
                    if (hWndUnderMouse == IntPtr.Zero) return false;

                    if (GetAncestor(hWndUnderMouse, GA_ROOT) != _ownerForm.Handle)
                        return false;

                    int delta = (short)((m.WParam.ToInt64() >> 16) & 0xFFFF);

                    if (Math.Abs(delta) < 120)
                        return false;

                    int direction = delta > 0 ? SB_LINEUP : SB_LINEDOWN;
                    int lines = SystemInformation.MouseWheelScrollLines;
                    if (lines <= 0 || lines > 10) lines = 3;

                    for (int i = 0; i < lines; i++)
                    {
                        SendMessage(hWndUnderMouse, WM_VSCROLL, (IntPtr)direction, IntPtr.Zero);
                    }

                    return true;
                }

                return false;
            }
        }

        #endregion

        #region هوية التقرير والترميز واختصار المطور F12 والاستعادة التلقائية

        private void ApplyReportIdentity(
            string effectiveTitle,
            string reportFullPath,
            string dataSetName,
            string masterFileName)
        {
            _currentReportFullPath = reportFullPath ?? string.Empty;
            _currentReportName = Path.GetFileNameWithoutExtension(_currentReportFullPath);
            _currentReportCode = ReportTemplateManagerService.ExtractReportCode(_currentReportName);
            _currentDataSetName = dataSetName ?? string.Empty;
            _currentMasterName = masterFileName ?? string.Empty;

            this.Text = $"{effectiveTitle} [{_currentReportCode}] - نظام الرواد ERP";
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F12 && !string.IsNullOrWhiteSpace(_currentReportName))
            {
                ShowReportIdentityDialog();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ShowReportIdentityDialog()
        {
            try
            {
                string fileNameWithExt = Path.GetFileName(_currentReportFullPath);
                Clipboard.SetText(fileNameWithExt);

                string info =
                    $"رمز التقرير: {_currentReportCode}\n" +
                    $"اسم الملف: {fileNameWithExt}\n" +
                    $"القالب الأب: {_currentMasterName}\n" +
                    $"مصدر البيانات (DataSet): {_currentDataSetName}\n" +
                    $"المسار الفعلي:\n{_currentReportFullPath}\n\n" +
                    "تم نسخ اسم الملف إلى الحافظة تلقائياً.\n" +
                    "هل تريد فتح مجلد التقرير وتحديد الملف للتعديل؟";

                DialogResult dr = MessageBox.Show(
                    info,
                    $"هوية التقرير [{_currentReportCode}]",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information,
                    MessageBoxDefaultButton.Button2,
                    MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);

                if (dr == DialogResult.Yes && File.Exists(_currentReportFullPath))
                {
                    Process.Start("explorer.exe", $"/select,\"{_currentReportFullPath}\"");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذّر عرض هوية التقرير: {ex.Message}", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool TryOfferAutoRecovery(string reportFileName, string detailedError)
        {
            if (string.IsNullOrWhiteSpace(reportFileName))
                return false;

            string key = Path.GetFileName(reportFileName);
            if (_attemptedRecoveryFiles.Contains(key))
                return false;

            if (!ReportTemplateManagerService.HasRecoverableBackupOrFactory(key))
                return false;

            _attemptedRecoveryFiles.Add(key);
            string code = ReportTemplateManagerService.ExtractReportCode(Path.GetFileNameWithoutExtension(key));

            DialogResult answer = MessageBox.Show(
                $"تعذّر تشغيل التقرير [{code}] ({key}) بسبب خطأ في القالب:\n{detailedError}\n\n" +
                "هل تريد استعادة آخر نسخة احتياطية سليمة (أو نسخة المصنع) وإعادة فتح التقرير فوراً؟",
                "الاستعادة التلقائية لقالب التقرير",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);

            if (answer != DialogResult.Yes)
                return false;

            if (ReportTemplateManagerService.RestoreLatestBackupOrFactory(key, out string restoredFrom))
            {
                MessageBox.Show(
                    $"تمت استعادة التقرير [{code}] بنجاح من: {restoredFrom}.\nسيُعاد فتح التقرير الآن.",
                    "تمت الاستعادة بنجاح",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information,
                    MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
                return true;
            }

            return false;
        }

        #endregion
    }
}
