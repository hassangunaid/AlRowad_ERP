-- =====================================================================
-- 004_Create_Error_Catalog.sql (اختياري / مرجعي لقراءة وتوثيق الأكواد)
-- الغرض: قاعدة بيانات مرجعية لأكواد الأخطاء الموحّدة في نظام الرواد ERP
--        بحيث يستطيع الدعم الفني أو شاشة مساعدة مستقبلية استعراض معنى كل
--        رمز خطأ (مثل ERR-UI-001 أو ERR-SQL-002) والحل المقترح.
-- ملاحظة: المحرك ErrorCatalog.cs يعمل مباشرة دون الحاجة لوجود هذا الجدول
--         لضمان إظهار الرسائل المبسطة حتى لو انقطع الاتصال بـ SQL Server.
-- =====================================================================

IF OBJECT_ID(N'dbo.System_Error_Catalog', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.System_Error_Catalog
    (
        Error_Code       NVARCHAR(30)  NOT NULL
            CONSTRAINT PK_System_Error_Catalog PRIMARY KEY,
        Category         NVARCHAR(60)  NOT NULL,
        Friendly_Message NVARCHAR(300) NOT NULL,
        Support_Hint     NVARCHAR(300) NULL,
        Technical_Note   NVARCHAR(300) NULL,
        Is_Active        BIT NOT NULL
            CONSTRAINT DF_ErrorCatalog_IsActive DEFAULT (1)
    );
END
GO

DECLARE @Seed TABLE (Code NVARCHAR(30), Cat NVARCHAR(60), Msg NVARCHAR(300), Hint NVARCHAR(300), Note NVARCHAR(300));
INSERT INTO @Seed VALUES
    (N'ERR-SQL-001', N'قاعدة البيانات',  N'القيمة المُدخلة مكررة وموجودة مسبقاً في النظام.',                          N'تحقق من عدم تكرار الرقم أو الاسم الفريد.',                  N'SQL Error 2627 / 2601'),
    (N'ERR-SQL-002', N'قاعدة البيانات',  N'لا يمكن إتمام العملية لوجود حركات مرتبطة بهذا السجل.',                    N'استخدم التعطيل بدلاً من الحذف النهائي.',                     N'SQL Error 547'),
    (N'ERR-SQL-003', N'قاعدة البيانات',  N'أحد النصوص المُدخلة أطول من الحد المسموح به.',                             N'اختصر النص ثم أعد الحفظ.',                                   N'SQL Error 8152 / 2628'),
    (N'ERR-SQL-004', N'الاتصال بالخادم', N'تعذر الاتصال بخادم قاعدة البيانات (SQL Server).',                         N'تأكد من تشغيل خدمة SQL Server وسلامة الشبكة.',              N'SQL Error -1 / 2 / 53 / 4060'),
    (N'ERR-SQL-005', N'الاتصال بالخادم', N'تم رفض تسجيل الدخول إلى خادم قاعدة البيانات.',                            N'راجع سلسلة الاتصال في App.config.',                          N'SQL Error 18456'),
    (N'ERR-SQL-006', N'التزامن',         N'حدث تعارض لحظي بسبب تنفيذ عمليتين في نفس الوقت.',                         N'انتظر لحظة ثم أعد تنفيذ العملية.',                           N'SQL Error 1205 Deadlock'),
    (N'ERR-SQL-007', N'الأداء',          N'استغرقت العملية وقتاً أطول من المهلة المحددة.',                           N'أعد المحاولة أو ضيّق نطاق البحث.',                          N'SQL Error -2 Timeout'),
    (N'ERR-UI-001',  N'عرض البيانات',    N'تعذر عرض إحدى القيم داخل الجدول بالشكل الصحيح.',                          N'تم تجاهل الخطأ تلقائياً لحماية الشاشة وتسجيله.',            N'DataGridView.DataError / ImageConverter'),
    (N'ERR-IO-001',  N'الملفات والمسارات',N'المسار أو الملف المطلوب غير متوفر حالياً.',                              N'تأكد من وجود المجلد أو توصيل القرص الخارجي/السحابي.',       N'DirectoryNotFound / FileNotFound / DriveNotFound'),
    (N'ERR-IO-002',  N'الصلاحيات',       N'لا توجد صلاحية كافية للوصول إلى هذا الملف أو المجلد.',                   N'اختر مجلداً متاحاً للكتابة أو تحقق من صلاحيات المستخدم.',   N'UnauthorizedAccessException'),
    (N'ERR-IO-003',  N'الملفات والمسارات',N'تعذر قراءة الملف أو الكتابة عليه حالياً.',                               N'تأكد من عدم فتح الملف ببرنامج آخر وتوفر مساحة كافية.',      N'IOException'),
    (N'ERR-APP-001', N'الإدخال',         N'إحدى القيم المُمررة غير صالحة.',                                          N'راجع المدخلات ثم أعد المحاولة.',                             N'ArgumentException'),
    (N'ERR-APP-002', N'الإدخال',         N'صيغة الرقم أو التاريخ المُدخل غير صحيحة أو خارج النطاق المسموح.',         N'راجع القيم المُدخلة ثم أعد المحاولة.',                       N'FormatException / OverflowException'),
    (N'ERR-GEN-999', N'عام',             N'عذراً، حدث خطأ فني غير متوقع.',                                            N'بياناتك آمنة، وتم تسجيل المشكلة تلقائياً للمراجعة.',        N'Fallback uncategorized exception');

INSERT INTO dbo.System_Error_Catalog (Error_Code, Category, Friendly_Message, Support_Hint, Technical_Note, Is_Active)
SELECT s.Code, s.Cat, s.Msg, s.Hint, s.Note, 1
FROM @Seed s
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.System_Error_Catalog e WHERE e.Error_Code = s.Code
);
GO
