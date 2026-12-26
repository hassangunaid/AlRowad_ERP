using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Forms;
using AlRowad_ERP.Infrastructure.Database;
using AlRowad_ERP.Infrastructure.Services;

namespace AlRowad_ERP.Core
{
    static class Program
    {
        /// <summary>
        /// نقطة الانطلاق الرئيسية لتطبيق الرواد ERP
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // =========================================================
            // 1. تفعيل الحارس الأخير (الاصطياد الشامل للأخطاء)
            // =========================================================
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += new System.Threading.ThreadExceptionEventHandler(Application_ThreadException);
            AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);
            TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;

            // =========================================================
            // 2. منع ارتداد النوافذ واهتزاز الحجم في شاشات ويندوز الحديثة
            // =========================================================
            if (Environment.OSVersion.Version.Major >= 6)
            {
                SetProcessDPIAware();
            }

            // =========================================================
            // 3. فحص ومطابقة سلامة قاعدة البيانات تلقائياً (Schema Integrity Check)
            // =========================================================
            try
            {
                DatabasePatcher.EnsureSchemaIntegrityAsync().GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "Schema_Patcher_Startup");
                MessageBox.Show(
                    $"تعذر إتمام عملية الفحص التلقائي لسلامة قاعدة البيانات:\n{ex.Message}",
                    SystemConstants.Messages.SystemProtectionTitle,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

#if DEBUG
            // =========================================================
            // بيئة التطوير: شاشة الإطلاق السريع للمطورين
            // =========================================================
            // هذه الشاشة تظهر للمطور فقط ولا يتم تجميعها في نسخة العميل
            using (var launcher = new DevelopmentLauncherForm())
            {
                var result = launcher.ShowDialog();

                // إذا قام المطور بإغلاق شاشة الإطلاق (X) ولم يختر "فتح النظام كاملاً"، ننهي البرنامج
                if (result != DialogResult.OK)
                {
                    return;
                }
            }
#endif

            // =========================================================
            // 4. بوابة المصادقة (Security Gate)
            // =========================================================
            using (var loginForm = new LongUesr())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // =========================================================
                    // 5. إطلاق مجدول النسخ الاحتياطي التلقائي في الخلفية
                    // =========================================================
                    AutoBackupScheduler.Start();

                    // 6. بناء الشاشة الرئيسية وإدارتها داخل بيئة آمنة
                    MainForm frmMain = new MainForm();
                    try
                    {
                        // 7. تفعيل الرادار العائم (FormMonitor)
                        FormMonitor.راقب_الشاشة(frmMain);

                        // 8. عرض الشاشة الرئيسية بشكل منفصل
                        frmMain.Show();

                        // 9. تشغيل التطبيق في الذاكرة الحرة ليعمل محرك الترصيد بحرية
                        Application.Run();
                    }
                    finally
                    {
                        // هندسة الذاكرة: إيقاف مجدول الخلفية وتفريغ الموارد بنظافة تامة
                        AutoBackupScheduler.Stop();

                        if (frmMain != null && !frmMain.IsDisposed)
                        {
                            frmMain.Dispose();
                        }
                    }
                }
                else
                {
                    Application.Exit();
                }
            }
        }

        #region محرك الاصطياد والتسجيل المركزي (الحارس الأخير)

        static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            HandleSystemException(e.Exception, "UI_Thread");
        }

        static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = e.ExceptionObject as Exception;
            HandleSystemException(ex, "Non_UI_Thread");
        }

        static void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
        {
            try
            {
                DatabaseHelper.LogSystemError(e.Exception?.Message, e.Exception?.StackTrace, "Unobserved_Task");
            }
            catch
            {
                // منع أي خطأ مزدوج أثناء تسجيل استثناء خلفي
            }
            e.SetObserved();
        }

        static void HandleSystemException(Exception ex, string threadType)
        {
            if (ex == null) return;

            FriendlyErrorInfo info = ErrorCatalog.Resolve(ex, threadType);

            try
            {
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, $"{threadType} [{info.ErrorCode}]");
            }
            catch
            {
                // إذا فشل الاتصال نتجاهله منعاً لخطأ مزدوج
            }

            MessageBox.Show(
                ErrorCatalog.FormatUserMessage(info),
                SystemConstants.Messages.SystemProtectionTitle,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        #endregion

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();
    }
}