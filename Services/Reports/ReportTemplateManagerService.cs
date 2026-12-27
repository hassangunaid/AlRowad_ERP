using AlRowad_ERP.Core;
using AlRowad_ERP.Models.Reports;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;

namespace AlRowad_ERP.Services.Reports
{
    public static class ReportTemplateManagerService
    {
        private const string FactoryFolderName = "_Factory";
        private const string UserBackupsFolderName = "_UserBackups";
        private const string ProgramDataAppFolder = "AlRowad_ERP";
        private static string _customTemplatesDir = string.Empty;

        private static readonly Dictionary<string, string> _friendlyNames =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Rpt_Master"] = "القالب الأب الموحد (الترويسة والتذييل - عمودي)",
                ["Rpt_Master_Landscape"] = "القالب الأب الموحد (الترويسة والتذييل - أفقي)",
                ["RPT01_AccountStatement"] = "كشف الحساب (المستقل)",
                ["RPT02_AccountStatementContent"] = "كشف الحساب الرسمي",
                ["RPT03_ExtendedAccountStatement_Portrait"] = "كشف الحساب الموسّع (عمودي)",
                ["RPT04_ExtendedAccountStatement_Landscape"] = "كشف الحساب الموسّع (أفقي - عملات أجنبية)",
                ["RPT05_ReceiptVoucherContent"] = "سند قبض",
                ["RPT06_PaymentVoucherContent"] = "سند صرف",
                ["RPT07_ShipmentContent"] = "كشف تحميل الحمولة",
                ["RPT08_ShipmentEvaluationContent"] = "كشف التقييم الفعلي للحمولة",
                ["RPT09_FarmerInvoiceContent"] = "فاتورة شراء مزارع",
                ["RPT10_ShipmentReceipt11"] = "إيصال استلام الحمولة (بديل)",
                ["RPT11_MarketerOperations_Portrait"] = "تقرير عمليات الوكيل المسوّق (عمودي)",
                ["RPT12_MarketerOperations_Landscape"] = "تقرير عمليات الوكيل المسوّق (أفقي)",
                ["RPT13_MarketerManifest_Portrait"] = "كشف وملخص تحميل البوابير",
                ["RPT14_MarketerItemSummary_Portrait"] = "خلاصة الأصناف ومتوسط تكلفة السلة"
            };

        // =========================================================================
        // 1. إدارة المسارات الذكية (بيئة التطوير + التطبيق المستقل + بيئة العميل UAC)
        // =========================================================================
        public static void SetCustomTemplatesDirectory(string directoryPath)
        {
            if (string.IsNullOrWhiteSpace(directoryPath))
            {
                _customTemplatesDir = string.Empty;
                return;
            }

            if (!Directory.Exists(directoryPath))
                throw new DirectoryNotFoundException($"المجلد المحدد غير موجود: {directoryPath}");

            _customTemplatesDir = Path.GetFullPath(directoryPath);
        }

        public static string GetBundledTemplatesDirectory()
        {
            if (!string.IsNullOrWhiteSpace(_customTemplatesDir) && Directory.Exists(_customTemplatesDir))
                return _customTemplatesDir;

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidates = new[]
            {
                Path.GetFullPath(Path.Combine(baseDir, @"..\..\Reports\Templates")),     // تطوير من داخل AlRowad_ERP
                Path.GetFullPath(Path.Combine(baseDir, @"..\..\..\Reports\Templates")),  // تطوير من داخل AlRowad_ReportDesigner
                Path.Combine(baseDir, "Reports", "Templates")                            // نسخة النشر Release بجوار البرنامج
            };

            foreach (string dir in candidates)
            {
                if (Directory.Exists(dir) && Directory.GetFiles(dir, "*.rdlc").Length > 0)
                    return dir;
            }

            string fallback = Path.Combine(baseDir, "Reports", "Templates");
            if (!Directory.Exists(fallback)) Directory.CreateDirectory(fallback);
            return fallback;
        }

        public static string GetActiveTemplatesDirectory()
        {
            if (!string.IsNullOrWhiteSpace(_customTemplatesDir) && Directory.Exists(_customTemplatesDir))
                return _customTemplatesDir;

            string bundled = GetBundledTemplatesDirectory();
            if (CanWriteToDirectory(bundled))
                return bundled;

            string commonData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            string writableDir = Path.Combine(commonData, ProgramDataAppFolder, "Reports", "Templates");
            if (!Directory.Exists(writableDir))
                Directory.CreateDirectory(writableDir);

            // مزامنة أي قوالب جديدة من مجلد البرنامج عند أول تشغيل أو بعد تحديث النظام
            if (Directory.Exists(bundled))
            {
                foreach (string src in Directory.GetFiles(bundled, "*.rdlc"))
                {
                    string dst = Path.Combine(writableDir, Path.GetFileName(src));
                    if (!File.Exists(dst))
                        File.Copy(src, dst, false);
                }
            }

            return writableDir;
        }

        public static string ResolveActiveTemplatePath(string reportFileName)
        {
            if (string.IsNullOrWhiteSpace(reportFileName))
                return null;

            string fileNameOnly = Path.GetFileName(reportFileName);
            string activePath = Path.Combine(GetActiveTemplatesDirectory(), fileNameOnly);
            if (File.Exists(activePath))
                return activePath;

            string bundledPath = Path.Combine(GetBundledTemplatesDirectory(), fileNameOnly);
            if (File.Exists(bundledPath))
                return bundledPath;

            return null;
        }

        public static string GetFactoryDirectory()
        {
            string dir = Path.Combine(GetActiveTemplatesDirectory(), FactoryFolderName);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            return dir;
        }

        public static string GetBackupsRootDirectory()
        {
            string dir = Path.Combine(GetActiveTemplatesDirectory(), UserBackupsFolderName);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            return dir;
        }

        public static string GetReportBackupsDirectory(string reportFileName)
        {
            string key = Path.GetFileNameWithoutExtension(reportFileName ?? string.Empty);
            string dir = Path.Combine(GetBackupsRootDirectory(), key);
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            return dir;
        }

        // =========================================================================
        // 2. حفظ نسخ المصنع المحمية + جلب قائمة القوالب والنسخ الاحتياطية
        // =========================================================================
        public static void EnsureFactorySnapshots()
        {
            string activeDir = GetActiveTemplatesDirectory();
            string bundledDir = GetBundledTemplatesDirectory();
            string factoryDir = GetFactoryDirectory();

            IEnumerable<string> sourceFiles = Directory.Exists(bundledDir)
                ? Directory.GetFiles(bundledDir, "*.rdlc")
                : Directory.GetFiles(activeDir, "*.rdlc");

            foreach (string src in sourceFiles)
            {
                string fileName = Path.GetFileName(src);
                string factoryFile = Path.Combine(factoryDir, fileName);
                if (!File.Exists(factoryFile))
                {
                    File.Copy(src, factoryFile, false);
                    try
                    {
                        File.SetAttributes(factoryFile, FileAttributes.ReadOnly);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"[ReportTemplate] ReadOnly attribute skipped: {ex.Message}");
                        DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "ReportTemplate.SetReadOnly");
                    }
                }
            }
        }

        public static List<ReportTemplateInfo> GetAllTemplates()
        {
            EnsureFactorySnapshots();

            string activeDir = GetActiveTemplatesDirectory();
            string factoryDir = GetFactoryDirectory();
            var result = new List<ReportTemplateInfo>();

            if (!Directory.Exists(activeDir))
                return result;

            foreach (string fullPath in Directory.GetFiles(activeDir, "*.rdlc").OrderBy(p => Path.GetFileName(p)))
            {
                string fileName = Path.GetFileName(fullPath);
                string nameNoExt = Path.GetFileNameWithoutExtension(fullPath);
                string factoryPath = Path.Combine(factoryDir, fileName);
                bool hasFactory = File.Exists(factoryPath);

                bool isCustomized = false;
                if (hasFactory)
                {
                    isCustomized = !AreFilesIdentical(fullPath, factoryPath);
                }

                string backupDir = GetReportBackupsDirectory(fileName);
                int backupCount = Directory.Exists(backupDir)
                    ? Directory.GetFiles(backupDir, "*.rdlc").Length
                    : 0;

                string displayName;
                if (!_friendlyNames.TryGetValue(nameNoExt, out displayName))
                    displayName = nameNoExt;

                result.Add(new ReportTemplateInfo
                {
                    ReportCode = ExtractReportCode(nameNoExt),
                    FileName = fileName,
                    DisplayNameAr = displayName,
                    IsMasterTemplate = nameNoExt.StartsWith("Rpt_Master", StringComparison.OrdinalIgnoreCase),
                    IsCustomized = isCustomized,
                    HasFactoryCopy = hasFactory,
                    BackupCount = backupCount,
                    ActiveFullPath = fullPath,
                    FactoryFullPath = hasFactory ? factoryPath : string.Empty,
                    LastModified = File.GetLastWriteTime(fullPath)
                });
            }

            return result
                .OrderBy(t => t.IsMasterTemplate ? 0 : 1)
                .ThenBy(t => t.ReportCode, StringComparer.OrdinalIgnoreCase)
                .ThenBy(t => t.FileName, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public static List<ReportBackupInfo> GetBackupsForReport(string reportFileName)
        {
            string dir = GetReportBackupsDirectory(reportFileName);
            var list = new List<ReportBackupInfo>();
            if (!Directory.Exists(dir)) return list;

            foreach (string path in Directory.GetFiles(dir, "*.rdlc").OrderByDescending(p => File.GetCreationTime(p)))
            {
                var fi = new FileInfo(path);
                string reason = "نسخة يدوية";
                if (fi.Name.IndexOf("_PreEdit_", StringComparison.OrdinalIgnoreCase) >= 0)
                    reason = "تلقائية قبل التعديل";
                else if (fi.Name.IndexOf("_PreBuilder_", StringComparison.OrdinalIgnoreCase) >= 0)
                    reason = "تلقائية قبل Report Builder";
                else if (fi.Name.IndexOf("_PreRestore_", StringComparison.OrdinalIgnoreCase) >= 0)
                    reason = "تلقائية قبل الاستعادة";

                list.Add(new ReportBackupInfo
                {
                    BackupFileName = fi.Name,
                    FullPath = fi.FullName,
                    CreatedAt = fi.LastWriteTime,
                    SizeBytes = fi.Length,
                    ReasonLabel = reason
                });
            }

            return list;
        }

        // =========================================================================
        // 3. النسخ الاحتياطي الإجباري + الاستعادة الفورية + ضبط المصنع
        // =========================================================================
        public static string CreateMandatoryBackup(string reportFileName, string tag = "PreEdit")
        {
            EnsureFactorySnapshots();

            string activePath = ResolveActiveTemplatePath(reportFileName);
            if (string.IsNullOrWhiteSpace(activePath) || !File.Exists(activePath))
                throw new FileNotFoundException("لم يتم العثور على ملف التقرير لنسخه احتياطياً.", reportFileName);

            string nameNoExt = Path.GetFileNameWithoutExtension(activePath);
            string backupDir = GetReportBackupsDirectory(activePath);
            string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);
            string backupName = $"{nameNoExt}_{tag}_{stamp}.rdlc";
            string destPath = Path.Combine(backupDir, backupName);

            File.Copy(activePath, destPath, true);
            return destPath;
        }

        public static bool HasRecoverableBackupOrFactory(string reportFileName)
        {
            if (string.IsNullOrWhiteSpace(reportFileName)) return false;

            string fileName = Path.GetFileName(reportFileName);
            string backupDir = GetReportBackupsDirectory(fileName);
            if (Directory.Exists(backupDir) && Directory.GetFiles(backupDir, "*.rdlc").Length > 0)
                return true;

            string factoryPath = Path.Combine(GetFactoryDirectory(), fileName);
            return File.Exists(factoryPath);
        }

        public static bool RestoreLatestBackupOrFactory(string reportFileName, out string restoredSourceLabel)
        {
            restoredSourceLabel = string.Empty;
            string fileName = Path.GetFileName(reportFileName);
            var backups = GetBackupsForReport(fileName);

            foreach (var bak in backups)
            {
                var check = ValidateRdlcFile(bak.FullPath, fileName);
                if (check.IsValid)
                {
                    RestoreFromSourcePath(fileName, bak.FullPath, createPreRestoreBackup: false);
                    restoredSourceLabel = $"النسخة الاحتياطية ({bak.CreatedAt:yyyy/MM/dd HH:mm})";
                    return true;
                }
            }

            string factoryPath = Path.Combine(GetFactoryDirectory(), fileName);
            if (File.Exists(factoryPath))
            {
                RestoreFromSourcePath(fileName, factoryPath, createPreRestoreBackup: false);
                restoredSourceLabel = "نسخة ضبط المصنع الأصلية";
                return true;
            }

            return false;
        }

        public static void RestoreSpecificBackup(string reportFileName, string backupFullPath)
        {
            if (!File.Exists(backupFullPath))
                throw new FileNotFoundException("ملف النسخة الاحتياطية غير موجود.", backupFullPath);

            RestoreFromSourcePath(Path.GetFileName(reportFileName), backupFullPath, createPreRestoreBackup: true);
        }

        public static void RestoreFactoryDefault(string reportFileName)
        {
            EnsureFactorySnapshots();
            string fileName = Path.GetFileName(reportFileName);
            string factoryPath = Path.Combine(GetFactoryDirectory(), fileName);
            if (!File.Exists(factoryPath))
                throw new FileNotFoundException("لا توجد نسخة مصنع محفوظة لهذا التقرير.", factoryPath);

            RestoreFromSourcePath(fileName, factoryPath, createPreRestoreBackup: true);
        }

        private static void RestoreFromSourcePath(string fileName, string sourceFullPath, bool createPreRestoreBackup)
        {
            string activeDir = GetActiveTemplatesDirectory();
            string activePath = Path.Combine(activeDir, fileName);

            if (createPreRestoreBackup && File.Exists(activePath))
            {
                try
                {
                    CreateMandatoryBackup(fileName, "PreRestore");
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[ReportTemplate] PreRestore backup failed: {ex.Message}");
                    DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "ReportTemplate.PreRestoreBackup");
                }
            }

            File.Copy(sourceFullPath, activePath, true);
            try
            {
                File.SetAttributes(activePath, FileAttributes.Normal);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportTemplate] Normal attribute reset skipped: {ex.Message}");
            }
            SyncToBinDebugIfDev(fileName, activePath);
        }

        // =========================================================================
        // 4. فحص السلامة الشامل قبل الاعتماد (Pre-Flight Validation)
        // =========================================================================
        public static ReportValidationResult ValidateRdlcFile(string candidateFullPath, string targetReportFileName)
        {
            var res = new ReportValidationResult { IsValid = true };

            if (string.IsNullOrWhiteSpace(candidateFullPath) || !File.Exists(candidateFullPath))
            {
                res.IsValid = false;
                res.Errors.Add("ملف التقرير غير موجود.");
                return res;
            }

            XmlDocument doc = new XmlDocument();
            try
            {
                doc.Load(candidateFullPath);
            }
            catch (Exception ex)
            {
                res.IsValid = false;
                res.Errors.Add("بنية XML غير صالحة: " + ex.Message);
                return res;
            }

            if (doc.DocumentElement == null || !string.Equals(doc.DocumentElement.LocalName, "Report", StringComparison.OrdinalIgnoreCase))
            {
                res.IsValid = false;
                res.Errors.Add("الملف ليس تعريف تقرير RDLC/RDL صالحاً.");
                return res;
            }

            string ns = doc.DocumentElement.NamespaceURI;
            var nsm = new XmlNamespaceManager(doc.NameTable);
            nsm.AddNamespace("r", ns);

            bool isMaster = Path.GetFileNameWithoutExtension(targetReportFileName)
                .StartsWith("Rpt_Master", StringComparison.OrdinalIgnoreCase);

            // 1) حماية العنصر الوهمي في القالب الأب
            if (isMaster)
            {
                string rawText = File.ReadAllText(candidateFullPath, Encoding.UTF8);
                if (rawText.IndexOf("CHILD_REPORT_PLACEHOLDER", StringComparison.Ordinal) < 0)
                {
                    res.IsValid = false;
                    res.Errors.Add("تم حذف العنصر الأساسي (CHILD_REPORT_PLACEHOLDER) من القالب الأب؛ لا يمكن اعتماده.");
                }
            }

            // 2) التحقق من بقاء أسماء الـ DataSets مطابقة لنسخة المصنع
            string factoryPath = Path.Combine(GetFactoryDirectory(), Path.GetFileName(targetReportFileName));
            if (File.Exists(factoryPath))
            {
                var expectedDataSets = ReadDataSetNames(factoryPath);
                var currentDataSets = ReadDataSetNames(candidateFullPath);

                foreach (string ds in expectedDataSets)
                {
                    if (!currentDataSets.Contains(ds))
                    {
                        res.IsValid = false;
                        res.Errors.Add($"تم حذف أو تغيير اسم مصدر البيانات المطلوب ({ds}).");
                    }
                }
            }

            // 3) التحقق من عدم تكرار أسماء العناصر الرسومية
            var itemTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { "Textbox", "Rectangle", "Tablix", "Image", "Line", "Subreport", "Chart", "List", "Matrix", "Table" };

            var seenItemNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            XmlNodeList namedNodes = doc.SelectNodes("//*[@Name]");
            if (namedNodes != null)
            {
                foreach (XmlNode node in namedNodes)
                {
                    if (itemTypes.Contains(node.LocalName))
                    {
                        string nm = node.Attributes["Name"].Value;
                        if (!seenItemNames.Add(nm))
                        {
                            res.IsValid = false;
                            res.Errors.Add($"يوجد عنصر مكرر الاسم داخل التقرير ({nm}).");
                        }
                    }
                }
            }

            // 4) اختبار التحميل الفعلي في محرك Microsoft ReportViewer داخل الذاكرة
            if (res.IsValid)
            {
                LocalReport probe = null;
                try
                {
                    probe = new LocalReport();
                    using (var reader = new StreamReader(candidateFullPath, Encoding.UTF8))
                    {
                        probe.LoadReportDefinition(reader);
                    }
                    // يجبر المحرك على تحليل التعريف والتعبيرات والمعاملات
                    probe.GetParameters();
                }
                catch (Exception ex)
                {
                    string msg = ex.InnerException?.InnerException?.Message
                        ?? ex.InnerException?.Message
                        ?? ex.Message;
                    res.IsValid = false;
                    res.Errors.Add("رفض محرك التقارير تشغيل التعريف المعدّل: " + msg);
                }
                finally
                {
                    if (probe != null)
                    {
                        try { probe.ReleaseSandboxAppDomain(); }
                        catch (Exception ex) { Debug.WriteLine($"[ReportTemplate] ReleaseSandboxAppDomain failed: {ex.Message}"); }
                        try { probe.Dispose(); }
                        catch (Exception ex) { Debug.WriteLine($"[ReportTemplate] Probe Dispose failed: {ex.Message}"); }
                    }
                }
            }

            // 5) تحذير عرض الصفحة فقط (لا يمنع الحفظ)
            XmlNode widthNode = doc.SelectSingleNode("//r:ReportSection/r:Width", nsm);
            if (widthNode != null)
            {
                double wCm = ParseDimensionToCm(widthNode.InnerText);
                bool isLandscape = targetReportFileName.IndexOf("Landscape", StringComparison.OrdinalIgnoreCase) >= 0;
                double maxAllowed = isLandscape ? 27.7 : 19.0;
                if (wCm > maxAllowed + 0.05)
                {
                    res.Warnings.Add($"عرض التقرير ({wCm:0.##} سم) يتجاوز العرض القياسي ({maxAllowed:0.##} سم) وقد يسبّب صفحة إضافية فارغة عند الطباعة.");
                }
            }

            return res;
        }

        public static ReportValidationResult ValidateAndCommitTemplate(string tempFilePath, string targetReportFileName, string backupTag = "PreEdit")
        {
            var validation = ValidateRdlcFile(tempFilePath, targetReportFileName);
            if (!validation.IsValid)
                return validation;

            string fileName = Path.GetFileName(targetReportFileName);
            CreateMandatoryBackup(fileName, backupTag);

            string activePath = Path.Combine(GetActiveTemplatesDirectory(), fileName);
            File.Copy(tempFilePath, activePath, true);
            try { File.SetAttributes(activePath, FileAttributes.Normal); }
            catch (Exception ex) { Debug.WriteLine($"[ReportTemplate] SetAttributes(Normal) skipped: {ex.Message}"); }
            SyncToBinDebugIfDev(fileName, activePath);

            return validation;
        }

        // =========================================================================
        // 5. جسر التعديل المتقدم: Microsoft Report Builder (بدون Visual Studio)
        // =========================================================================
        public static string FindReportBuilderExePath(string customPath = null)
        {
            if (!string.IsNullOrWhiteSpace(customPath) && File.Exists(customPath))
                return customPath;

            var candidates = new List<string>
            {
                @"C:\Program Files (x86)\Microsoft Report Builder\MSReportBuilder.exe",
                @"C:\Program Files\Microsoft Report Builder\MSReportBuilder.exe",
                @"C:\Program Files (x86)\Microsoft Power BI Report Builder\MSReportBuilder.exe",
                @"C:\Program Files\Microsoft Power BI Report Builder\MSReportBuilder.exe",
                @"C:\Program Files (x86)\Microsoft SQL Server\Report Builder 3.0\MSReportBuilder.exe",
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Microsoft\Report Builder\MSReportBuilder.exe")
            };

            foreach (string path in candidates)
            {
                if (File.Exists(path)) return path;
            }

            return null;
        }

        public static async Task<Tuple<bool, ReportValidationResult, string>> EditWithReportBuilderAsync(
            string reportFileName,
            string reportBuilderExePath)
        {
            EnsureFactorySnapshots();
            string fileName = Path.GetFileName(reportFileName);
            string activePath = ResolveActiveTemplatePath(fileName);
            if (string.IsNullOrWhiteSpace(activePath) || !File.Exists(activePath))
                throw new FileNotFoundException("ملف التقرير غير موجود.", fileName);

            // 1) نسخة احتياطية إجبارية قبل فتح المصمم الخارجي
            string backupPath = CreateMandatoryBackup(fileName, "PreBuilder");

            // 2) تجهيز نسخة .rdl مؤقتة لأن Report Builder يفتح امتداد .rdl مباشرة
            string tempDir = Path.Combine(Path.GetTempPath(), "AlRowad_ReportBuilder");
            if (!Directory.Exists(tempDir)) Directory.CreateDirectory(tempDir);

            string tempRdl = Path.Combine(
                tempDir,
                Path.GetFileNameWithoutExtension(fileName) + "_" + DateTime.Now.ToString("HHmmss", CultureInfo.InvariantCulture) + ".rdl");

            File.Copy(activePath, tempRdl, true);
            DateTime beforeWrite = File.GetLastWriteTimeUtc(tempRdl);

            // 3) تشغيل Report Builder والانتظار غير المتزامن حتى يُغلقه المستخدم
            var psi = new ProcessStartInfo
            {
                FileName = reportBuilderExePath,
                Arguments = $"\"{tempRdl}\"",
                UseShellExecute = true
            };

            using (Process proc = Process.Start(psi))
            {
                if (proc != null)
                {
                    await Task.Run(() => proc.WaitForExit());
                }
            }

            if (!File.Exists(tempRdl))
                return Tuple.Create(false, new ReportValidationResult { IsValid = true }, "تم إلغاء العملية.");

            DateTime afterWrite = File.GetLastWriteTimeUtc(tempRdl);
            if (afterWrite <= beforeWrite && AreFilesIdentical(activePath, tempRdl))
            {
                TryDeleteFile(tempRdl);
                return Tuple.Create(false, new ReportValidationResult { IsValid = true }, "لم يتم إجراء أو حفظ أي تعديلات على القالب.");
            }

            // 4) فحص السلامة التلقائي قبل اعتماد التعديل
            var validation = ValidateRdlcFile(tempRdl, fileName);
            if (!validation.IsValid)
            {
                TryDeleteFile(tempRdl);
                return Tuple.Create(false, validation, "تم رفض اعتماد التقرير المعدّل لحماية النظام، وبقيت النسخة السليمة عاملة.");
            }

            File.Copy(tempRdl, activePath, true);
            SyncToBinDebugIfDev(fileName, activePath);
            TryDeleteFile(tempRdl);

            return Tuple.Create(true, validation, $"تم اعتماد تعديلات التقرير بنجاح. (النسخة الاحتياطية محفوظة باسم: {Path.GetFileName(backupPath)})");
        }

        // =========================================================================
        // 6. دوال مساعدة
        // =========================================================================
        public static string ExtractReportCode(string reportName)
        {
            if (string.IsNullOrWhiteSpace(reportName)) return "RPT-00";
            if (reportName.StartsWith("Rpt_Master_Landscape", StringComparison.OrdinalIgnoreCase)) return "MASTER-L";
            if (reportName.StartsWith("Rpt_Master", StringComparison.OrdinalIgnoreCase)) return "MASTER-P";

            Match m = Regex.Match(reportName, @"RPT[-_]?(\d+)", RegexOptions.IgnoreCase);
            return m.Success ? $"RPT-{m.Groups[1].Value}" : "RPT-00";
        }

        public static double ParseDimensionToCm(string dimText)
        {
            if (string.IsNullOrWhiteSpace(dimText)) return 0.0;
            Match m = Regex.Match(dimText.Trim(), @"^([0-9]+(?:\.[0-9]+)?)\s*(cm|mm|in|pt)?$", RegexOptions.IgnoreCase);
            if (!m.Success) return 0.0;

            double val = double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
            string unit = m.Groups[2].Value.ToLowerInvariant();
            switch (unit)
            {
                case "mm": return val / 10.0;
                case "in": return val * 2.54;
                case "pt": return val * 2.54 / 72.0;
                default: return val;
            }
        }

        public static string FormatCm(double cm)
        {
            if (cm < 0) cm = 0;
            return Math.Round(cm, 3).ToString("0.###", CultureInfo.InvariantCulture) + "cm";
        }

        private static HashSet<string> ReadDataSetNames(string rdlcPath)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var doc = new XmlDocument();
                doc.Load(rdlcPath);
                var nsm = new XmlNamespaceManager(doc.NameTable);
                nsm.AddNamespace("r", doc.DocumentElement.NamespaceURI);
                XmlNodeList nodes = doc.SelectNodes("//r:DataSets/r:DataSet[@Name]", nsm);
                if (nodes != null)
                {
                    foreach (XmlNode n in nodes)
                        set.Add(n.Attributes["Name"].Value);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportTemplate] XML dataset scan failed: {ex.Message}");
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "ReportTemplate.XmlScan");
            }
            return set;
        }

        private static bool CanWriteToDirectory(string dir)
        {
            try
            {
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                string probe = Path.Combine(dir, ".write_test_" + Guid.NewGuid().ToString("N") + ".tmp");
                File.WriteAllText(probe, "ok");
                File.Delete(probe);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static void SyncToBinDebugIfDev(string fileName, string activePath)
        {
            try
            {
                string binTemplates = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", "Templates");
                if (Directory.Exists(binTemplates))
                {
                    string binPath = Path.Combine(binTemplates, fileName);
                    if (!string.Equals(Path.GetFullPath(binPath), Path.GetFullPath(activePath), StringComparison.OrdinalIgnoreCase))
                        File.Copy(activePath, binPath, true);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[ReportTemplate] SyncToBinDebug skipped: {ex.Message}");
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "ReportTemplate.SyncToBinDebug");
            }
        }

        private static bool AreFilesIdentical(string pathA, string pathB)
        {
            try
            {
                byte[] a = File.ReadAllBytes(pathA);
                byte[] b = File.ReadAllBytes(pathB);
                if (a.Length != b.Length) return false;
                for (int i = 0; i < a.Length; i++)
                    if (a[i] != b[i]) return false;
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static void TryDeleteFile(string path)
        {
            try { if (File.Exists(path)) File.Delete(path); }
            catch (Exception ex) { Debug.WriteLine($"[ReportTemplate] Temp delete skipped ({path}): {ex.Message}"); }
        }
    }
}