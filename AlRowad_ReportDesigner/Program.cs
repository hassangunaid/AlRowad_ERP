using AlRowad_ERP.Services.Reports;
using AlRowad_ERP.UI.Reports;
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AlRowad_ReportDesigner
{
    internal static class Program
    {
        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [STAThread]
        private static void Main(string[] args)
        {
            if (Environment.OSVersion.Version.Major >= 6)
                SetProcessDPIAware();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (args != null && args.Length > 0 && Directory.Exists(args[0]))
            {
                ReportTemplateManagerService.SetCustomTemplatesDirectory(args[0]);
            }

            Application.Run(new Frm_ReportTemplatesManager());
        }
    }
}