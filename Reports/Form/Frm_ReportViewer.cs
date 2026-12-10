using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Repositories;
using AlRowad_ERP.UI.Base;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.Reports.Form
{
    public partial class Frm_ReportViewer : BaseEntryForm
    {
        private static object _currentSubreportDataSource;
        private static string _currentSubreportDataSetName;
        private readonly CompanyRepository _companyRepo;

        // فلتر التمرير النظيف والآمن
        private readonly ReportScrollFilter _scrollFilter;
        private static Frm_ReportViewer _activeViewerInstance;

        public Frm_ReportViewer()
        {
            InitializeComponent();
            _companyRepo = new CompanyRepository();

            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            this.ShowInTaskbar = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.Icon = CreateReportIcon();

            // تفعيل فلتر التمرير السليم
            _scrollFilter = new ReportScrollFilter(this);
            Application.AddMessageFilter(_scrollFilter);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_scrollFilter != null)
            {
                Application.RemoveMessageFilter(_scrollFilter);
            }
            if (_activeViewerInstance == this)
            {
                _activeViewerInstance = null;
            }
            base.OnFormClosed(e);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            SetWindowAppUserModelId(this.Handle, "AlRowad.ERP.ReportViewer.IndependentWindow");
        }

        // =========================================================================
        // 🌟 نقاط الدخول المركزية لفتح التقارير
        // =========================================================================
        public static async Task OpenReportTabAsync(
            string reportFileOrPath,
            string dataSetName,
            object dataSource,
            string reportTitle = "تقرير نظام الرواد",
            Dictionary<string, string> extraParameters = null,
            string tabTitle = null)
        {
            if (_activeViewerInstance == null || _activeViewerInstance.IsDisposed)
                _activeViewerInstance = new Frm_ReportViewer();

            if (!_activeViewerInstance.Visible) _activeViewerInstance.Show();
            else
            {
                if (_activeViewerInstance.WindowState == FormWindowState.Minimized)
                    _activeViewerInstance.WindowState = FormWindowState.Maximized;
                _activeViewerInstance.Activate();
            }

            await _activeViewerInstance.LoadReportAsync(reportFileOrPath, dataSetName, dataSource, reportTitle, extraParameters, tabTitle);
        }

        public static async Task OpenDynamicMasterReportTabAsync(
            string childReportFileName,
            string dataSetName,
            object dataSource,
            string reportTitle,
            Dictionary<string, string> extraParameters = null)
        {
            if (_activeViewerInstance == null || _activeViewerInstance.IsDisposed)
                _activeViewerInstance = new Frm_ReportViewer();

            if (!_activeViewerInstance.Visible) _activeViewerInstance.Show();
            else
            {
                if (_activeViewerInstance.WindowState == FormWindowState.Minimized)
                    _activeViewerInstance.WindowState = FormWindowState.Maximized;
                _activeViewerInstance.Activate();
            }

            await _activeViewerInstance.LoadDynamicMasterReportAsync(childReportFileName, dataSetName, dataSource, reportTitle, extraParameters);
        }

        // =========================================================================
        // 🌟 محرك التقارير الديناميكية (الماستر والفرعي)
        // =========================================================================
        public async Task LoadDynamicMasterReportAsync(
            string childReportFileName,
            string dataSetName,
            object dataSource,
            string reportTitle,
            Dictionary<string, string> extraParameters = null)
        {
            _currentSubreportDataSource = dataSource;
            _currentSubreportDataSetName = dataSetName;

            string masterReportPath = ResolveReportPath("Rpt_Master.rdlc");
            string childReportPath = ResolveReportPath(childReportFileName);
            string childReportNameWithoutExt = Path.GetFileNameWithoutExtension(childReportPath);

            ReportViewer reportViewer = new ReportViewer { Dock = DockStyle.Fill, ProcessingMode = ProcessingMode.Local };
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

            reportViewer.LocalReport.SubreportProcessing += LocalReport_SubreportProcessing;

            var companyInfo = await _companyRepo.GetCompanyInfoAsync();
            var allParams = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["NumberFormat"] = SystemConstants.Formatting.DefaultCurrencyFormat,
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

            var definedParamInfo = reportViewer.LocalReport.GetParameters();
            var validParametersToSet = new List<ReportParameter>();

            foreach (var paramInfo in definedParamInfo)
            {
                if (allParams.TryGetValue(paramInfo.Name, out string val))
                    validParametersToSet.Add(new ReportParameter(paramInfo.Name, val));
            }

            if (validParametersToSet.Count > 0)
                reportViewer.LocalReport.SetParameters(validParametersToSet);

            // 🌟 إصلاح التوسيط: إجبار العارض على ملء العرض أولاً لحساب الأبعاد، ثم إعادته لـ 100%
            reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer.ZoomMode = ZoomMode.PageWidth;
            reportViewer.ZoomMode = ZoomMode.Percent;
            reportViewer.ZoomPercent = 100;

            TabPage tabPage = new TabPage(reportTitle) { BackColor = Color.White };
            tabPage.Controls.Add(reportViewer);
            tabControlReports.TabPages.Add(tabPage);
            tabControlReports.SelectedTab = tabPage;
            reportViewer.RefreshReport();
        }

        // =========================================================================
        // 🌟 محرك التقارير العادية
        // =========================================================================
        public async Task LoadReportAsync(
            string reportFileOrPath,
            string dataSetName,
            object dataSource,
            string reportTitle = "تقرير نظام الرواد",
            Dictionary<string, string> extraParameters = null,
            string tabTitle = null)
        {
            try
            {
                string resolvedPath = ResolveReportPath(reportFileOrPath);
                string effectiveTabTitle = !string.IsNullOrWhiteSpace(tabTitle) ? tabTitle : reportTitle;

                TabPage tabPage = new TabPage(effectiveTabTitle) { BackColor = Color.White, Padding = new Padding(4) };
                ReportViewer reportViewer = new ReportViewer { Dock = DockStyle.Fill, ProcessingMode = ProcessingMode.Local };

                reportViewer.LocalReport.DataSources.Clear();
                reportViewer.LocalReport.ReportPath = resolvedPath;

                if (!string.IsNullOrWhiteSpace(dataSetName) && dataSource != null)
                {
                    ReportDataSource rds = new ReportDataSource(dataSetName, dataSource);
                    reportViewer.LocalReport.DataSources.Add(rds);
                }

                var companyInfo = await _companyRepo.GetCompanyInfoAsync();
                var allParams = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["NumberFormat"] = SystemConstants.Formatting.DefaultCurrencyFormat,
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

                var definedParamInfo = reportViewer.LocalReport.GetParameters();
                var validParametersToSet = new List<ReportParameter>();

                foreach (var paramInfo in definedParamInfo)
                {
                    if (allParams.TryGetValue(paramInfo.Name, out string val))
                        validParametersToSet.Add(new ReportParameter(paramInfo.Name, val));
                }

                if (validParametersToSet.Count > 0)
                    reportViewer.LocalReport.SetParameters(validParametersToSet);

                // 🌟 إصلاح التوسيط هنا أيضاً
                reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewer.ZoomMode = ZoomMode.PageWidth;
                reportViewer.ZoomMode = ZoomMode.Percent;
                reportViewer.ZoomPercent = 100;

                tabPage.Controls.Add(reportViewer);
                tabControlReports.TabPages.Add(tabPage);
                tabControlReports.SelectedTab = tabPage;
                reportViewer.RefreshReport();
            }
            catch (Exception ex)
            {
                string detailedError = ex.InnerException?.InnerException?.Message ?? ex.InnerException?.Message ?? ex.Message;
                DatabaseHelper.LogSystemError(detailedError, ex.StackTrace, "Frm_ReportViewer_LoadReportAsync");
                MessageBox.Show($"خطأ تقني في تشغيل التقرير:\n{detailedError}", "خطأ محرك التقارير", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LocalReport_SubreportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(_currentSubreportDataSetName) && _currentSubreportDataSource != null)
            {
                e.DataSources.Clear();
                e.DataSources.Add(new ReportDataSource(_currentSubreportDataSetName, _currentSubreportDataSource));
            }
        }

        public static string ResolveReportPath(string reportFileName)
        {
            if (File.Exists(reportFileName)) return reportFileName;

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

        // =========================================================================
        // 🌟 أيقونة المهام المستقلة
        // =========================================================================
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
            catch { }
        }

        private static Icon CreateReportIcon()
        {
            Bitmap bmp = new Bitmap(32, 32);
            using (Graphics g = Graphics.FromImage(bmp))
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
            }
            return Icon.FromHandle(bmp.GetHicon());
        }

        // =========================================================================
        // 🌟 محرك التمرير الآمن والنظيف (يصلح قفزات الماوس السريعة ولا يعطل اللمس)
        // =========================================================================
        private class ReportScrollFilter : IMessageFilter
        {
            private const int WM_MOUSEWHEEL = 0x020A;
            private const int WM_VSCROLL = 0x0115;
            private const int SB_LINEUP = 0;
            private const int SB_LINEDOWN = 1;

            private readonly Control _ownerForm;

            [DllImport("user32.dll")]
            private static extern IntPtr WindowFromPoint(Point pt);

            [DllImport("user32.dll")]
            private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

            public ReportScrollFilter(Control ownerForm)
            {
                _ownerForm = ownerForm;
            }

            public bool PreFilterMessage(ref Message m)
            {
                if (m.Msg == WM_MOUSEWHEEL && _ownerForm != null && _ownerForm.Visible)
                {
                    if ((Control.ModifierKeys & Keys.Control) == Keys.Control) return false;

                    IntPtr hWndUnderMouse = WindowFromPoint(Cursor.Position);
                    if (hWndUnderMouse != IntPtr.Zero)
                    {
                        int delta = (short)((m.WParam.ToInt64() >> 16) & 0xFFFF);

                        // 🌟 ترك لوحة اللمس (Touchpad) تعمل بسلاسة تامة بنظامها الطبيعي
                        // إشارات اللمس عادةً تكون قيمتها أقل من 120
                        if (Math.Abs(delta) < 120)
                            return false;

                        // 🌟 معالجة بكرة الماوس القوية (Mouse Wheel) لمنع القفزات المبالغ فيها
                        int direction = delta > 0 ? SB_LINEUP : SB_LINEDOWN;
                        int lines = SystemInformation.MouseWheelScrollLines;

                        if (lines <= 0 || lines > 10) lines = 3;

                        for (int i = 0; i < lines; i++)
                        {
                            SendMessage(hWndUnderMouse, WM_VSCROLL, (IntPtr)direction, IntPtr.Zero);
                        }

                        return true;
                    }
                }
                return false; // تمرير باقي الأحداث (مثل PageUp و PageDown) للنظام الافتراضي بأمان
            }
        }
    }
}