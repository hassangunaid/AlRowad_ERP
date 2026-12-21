using System;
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

            // =========================================================
            // 2. فحص ومطابقة سلامة قاعدة البيانات تلقائياً (Schema Integrity Check)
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
            // 3. بوابة المصادقة (Security Gate)
            // =========================================================
            using (var loginForm = new LongUesr())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // =========================================================
                    // 4. إطلاق مجدول النسخ الاحتياطي التلقائي في الخلفية
                    // =========================================================
                    AutoBackupScheduler.Start();

                    // 5. بناء الشاشة الرئيسية وإدارتها داخل بيئة آمنة
                    MainForm frmMain = new MainForm();
                    try
                    {
                        // 6. تفعيل الرادار العائم (FormMonitor)
                        FormMonitor.راقب_الشاشة(frmMain);

                        // 7. عرض الشاشة الرئيسية بشكل منفصل
                        frmMain.Show();

                        // 8. تشغيل التطبيق في الذاكرة الحرة ليعمل محرك الترصيد بحرية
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

        static void HandleSystemException(Exception ex, string threadType)
        {
            if (ex == null) return;

            try
            {
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, threadType);
            }
            catch
            {
                // إذا فشل الاتصال نتجاهله منعاً لخطأ مزدوج
            }

            MessageBox.Show(
                SystemConstants.Messages.UnexpectedSystemError,
                SystemConstants.Messages.SystemProtectionTitle,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        #endregion

    }
}