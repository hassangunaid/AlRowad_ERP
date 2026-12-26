using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace AlRowad_ERP.Core.Helpers
{
    public sealed class FriendlyErrorInfo
    {
        public string ErrorCode { get; set; } = "ERR-GEN-999";
        public string Category { get; set; } = "عام";
        public string UserMessage { get; set; } = "حدث خطأ فني غير متوقع.";
        public string SupportHint { get; set; } = "تم تسجيل التفاصيل الفنية تلقائياً للمراجعة.";
    }

    /// <summary>
    /// كتالوج مركزي لترجمة الأخطاء الفنية (SQL، الجداول، الملفات، الصيغ) إلى رسائل عربية مبسّطة
    /// مع رقم خطأ موحّد ليسهل على المستخدم إبلاغ الدعم الفني دون عرض تفاصيل StackTrace مخيفة.
    /// يعمل محلياً دون اتصال بقاعدة البيانات حتى في حال انقطاع الخادم.
    /// </summary>
    public static class ErrorCatalog
    {
        private static readonly Dictionary<int, FriendlyErrorInfo> SqlErrorMap = new Dictionary<int, FriendlyErrorInfo>
        {
            [2627] = new FriendlyErrorInfo
            {
                ErrorCode = "ERR-SQL-001",
                Category = "قاعدة البيانات",
                UserMessage = "القيمة المُدخلة مكررة وموجودة مسبقاً في النظام.",
                SupportHint = "تحقق من عدم تكرار الرقم أو الاسم الفريد ثم أعد المحاولة."
            },
            [2601] = new FriendlyErrorInfo
            {
                ErrorCode = "ERR-SQL-001",
                Category = "قاعدة البيانات",
                UserMessage = "القيمة المُدخلة مكررة وموجودة مسبقاً في النظام.",
                SupportHint = "تحقق من عدم تكرار الرقم أو الاسم الفريد ثم أعد المحاولة."
            },
            [547] = new FriendlyErrorInfo
            {
                ErrorCode = "ERR-SQL-002",
                Category = "قاعدة البيانات",
                UserMessage = "لا يمكن إتمام العملية لوجود بيانات أو حركات أخرى مرتبطة بهذا السجل.",
                SupportHint = "ألغِ الارتباط أو استخدم التعطيل بدلاً من الحذف النهائي."
            },
            [8152] = new FriendlyErrorInfo
            {
                ErrorCode = "ERR-SQL-003",
                Category = "قاعدة البيانات",
                UserMessage = "أحد النصوص المُدخلة أطول من الحد المسموح به في الحقل.",
                SupportHint = "اختصر النص ثم أعد الحفظ."
            },
            [2628] = new FriendlyErrorInfo
            {
                ErrorCode = "ERR-SQL-003",
                Category = "قاعدة البيانات",
                UserMessage = "أحد النصوص المُدخلة أطول من الحد المسموح به في الحقل.",
                SupportHint = "اختصر النص ثم أعد الحفظ."
            },
            [-1] = new FriendlyErrorInfo
            {
                ErrorCode = "ERR-SQL-004",
                Category = "الاتصال بالخادم",
                UserMessage = "تعذر الاتصال بخادم قاعدة البيانات (SQL Server).",
                SupportHint = "تأكد من تشغيل خدمة SQL Server وسلامة الشبكة ثم أعد المحاولة."
            },
            [2] = new FriendlyErrorInfo
            {
                ErrorCode = "ERR-SQL-004",
                Category = "الاتصال بالخادم",
                UserMessage = "تعذر الاتصال بخادم قاعدة البيانات (SQL Server).",
                SupportHint = "تأكد من تشغيل خدمة SQL Server وسلامة الشبكة ثم أعد المحاولة."
            },
            [53] = new FriendlyErrorInfo
            {
                ErrorCode = "ERR-SQL-004",
                Category = "الاتصال بالخادم",
                UserMessage = "تعذر الوصول إلى خادم قاعدة البيانات.",
                SupportHint = "تحقق من اسم الخادم وتشغيل خدمة SQL Server."
            },
            [4060] = new FriendlyErrorInfo
            {
                ErrorCode = "ERR-SQL-004",
                Category = "الاتصال بالخادم",
                UserMessage = "تعذر فتح قاعدة البيانات المطلوبة.",
                SupportHint = "تأكد من وجود قاعدة البيانات وصلاحية الوصول إليها."
            },
            [18456] = new FriendlyErrorInfo
            {
                ErrorCode = "ERR-SQL-005",
                Category = "الاتصال بالخادم",
                UserMessage = "تم رفض تسجيل الدخول إلى خادم قاعدة البيانات.",
                SupportHint = "راجع بيانات الاتصال في ملف الإعدادات App.config."
            },
            [1205] = new FriendlyErrorInfo
            {
                ErrorCode = "ERR-SQL-006",
                Category = "التزامن",
                UserMessage = "حدث تعارض لحظي بسبب تنفيذ عمليتين في نفس الوقت.",
                SupportHint = "انتظر لحظة ثم أعد تنفيذ العملية."
            },
            [-2] = new FriendlyErrorInfo
            {
                ErrorCode = "ERR-SQL-007",
                Category = "الأداء",
                UserMessage = "استغرقت العملية وقتاً أطول من المهلة المحددة.",
                SupportHint = "أعد المحاولة أو ضيّق نطاق البحث/التاريخ."
            }
        };

        public static FriendlyErrorInfo ResolveSqlErrorNumber(int sqlErrorNumber)
        {
            if (SqlErrorMap.TryGetValue(sqlErrorNumber, out FriendlyErrorInfo mapped))
                return mapped;

            return new FriendlyErrorInfo
            {
                ErrorCode = $"ERR-SQL-{Math.Abs(sqlErrorNumber)}",
                Category = "قاعدة البيانات",
                UserMessage = "حدث خطأ أثناء التعامل مع قاعدة البيانات.",
                SupportHint = "تم تسجيل رقم الخطأ والتفاصيل الفنية تلقائياً للمراجعة."
            };
        }

        public static FriendlyErrorInfo Resolve(Exception ex, string context = "")
        {
            if (ex == null)
            {
                return CreateGeneric();
            }

            // فحص خطأ DataGridView (مثل محاولة عرض بايتات غير صالحة كصورة)
            if (string.Equals(context, "DataGridView.DataError", StringComparison.OrdinalIgnoreCase))
            {
                return new FriendlyErrorInfo
                {
                    ErrorCode = "ERR-UI-001",
                    Category = "عرض البيانات",
                    UserMessage = "تعذر عرض إحدى القيم داخل الجدول بالشكل الصحيح.",
                    SupportHint = "تم تجاهل الخطأ تلقائياً لحماية استقرار الشاشة وتسجيله للمراجعة."
                };
            }

            // التقاط SqlException بدون اعتماد مباشر على System.Data.SqlClient لتسهيل الاختبار المستقل
            if (TryExtractSqlErrorNumber(ex, out int sqlErrNum))
            {
                return ResolveSqlErrorNumber(sqlErrNum);
            }

            if (ex is DirectoryNotFoundException || ex is FileNotFoundException || ex is DriveNotFoundException)
            {
                return new FriendlyErrorInfo
                {
                    ErrorCode = "ERR-IO-001",
                    Category = "الملفات والمسارات",
                    UserMessage = "المسار أو الملف المطلوب غير متوفر حالياً.",
                    SupportHint = "تأكد من وجود المجلد أو توصيل القرص الخارجي/السحابي."
                };
            }

            if (ex is UnauthorizedAccessException)
            {
                return new FriendlyErrorInfo
                {
                    ErrorCode = "ERR-IO-002",
                    Category = "الصلاحيات",
                    UserMessage = "لا توجد صلاحية كافية للوصول إلى هذا الملف أو المجلد.",
                    SupportHint = "شغّل النظام بصلاحيات مناسبة أو اختر مجلداً متاحاً للكتابة."
                };
            }

            if (ex is IOException)
            {
                return new FriendlyErrorInfo
                {
                    ErrorCode = "ERR-IO-003",
                    Category = "الملفات والمسارات",
                    UserMessage = "تعذر قراءة الملف أو الكتابة عليه حالياً.",
                    SupportHint = "تأكد من عدم فتح الملف في برنامج آخر ومن توفر مساحة كافية."
                };
            }

            if (ex is FormatException || ex is OverflowException)
            {
                return new FriendlyErrorInfo
                {
                    ErrorCode = "ERR-APP-002",
                    Category = "الإدخال",
                    UserMessage = "صيغة الرقم أو التاريخ المُدخل غير صحيحة أو خارج النطاق المسموح.",
                    SupportHint = "راجع القيم المُدخلة ثم أعد المحاولة."
                };
            }

            if (ex is ArgumentException)
            {
                string msg = ex.Message ?? string.Empty;
                if (msg.IndexOf("Image", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (ex.StackTrace ?? string.Empty).IndexOf("ImageConverter", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (ex.StackTrace ?? string.Empty).IndexOf("Image.FromStream", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return new FriendlyErrorInfo
                    {
                        ErrorCode = "ERR-UI-001",
                        Category = "عرض البيانات",
                        UserMessage = "تعذر عرض إحدى القيم كصورة داخل الجدول أو الشاشة.",
                        SupportHint = "تم تسجيل التفاصيل الفنية تلقائياً لمراجعة ربط العمود."
                    };
                }

                return new FriendlyErrorInfo
                {
                    ErrorCode = "ERR-APP-001",
                    Category = "الإدخال",
                    UserMessage = "إحدى القيم المُمررة غير صالحة.",
                    SupportHint = "راجع المدخلات ثم أعد المحاولة."
                };
            }

            if (ex.InnerException != null)
            {
                return Resolve(ex.InnerException, context);
            }

            return CreateGeneric();
        }

        public static string FormatUserMessage(FriendlyErrorInfo info)
        {
            if (info == null) info = CreateGeneric();
            return $"{info.UserMessage}\n{info.SupportHint}\n\nرقم الخطأ: {info.ErrorCode}";
        }

        private static bool TryExtractSqlErrorNumber(Exception ex, out int errorNumber)
        {
            errorNumber = 0;
            Type t = ex.GetType();
            if (!string.Equals(t.Name, "SqlException", StringComparison.Ordinal))
                return false;

            PropertyInfo prop = t.GetProperty("Number");
            if (prop == null)
                return false;

            object val = prop.GetValue(ex, null);
            if (val is int n)
            {
                errorNumber = n;
                return true;
            }
            return false;
        }

        private static FriendlyErrorInfo CreateGeneric()
        {
            return new FriendlyErrorInfo
            {
                ErrorCode = "ERR-GEN-999",
                Category = "عام",
                UserMessage = "عذراً، حدث خطأ فني غير متوقع.",
                SupportHint = "بياناتك آمنة، وتم تسجيل المشكلة تلقائياً للمراجعة."
            };
        }
    }
}
