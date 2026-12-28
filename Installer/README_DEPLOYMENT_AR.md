# دليل تجهيز ونشر نسخة الإنتاج (Release) — نظام الرواد ERP

## 1. المتطلبات المسبقة على جهاز البناء
- Visual Studio 2022 (مع حزمة `.NET Framework 4.8.1 Developer Pack`).
- (اختياري لبناء ملف `Setup.exe`) برنامج **Inno Setup 6**.
- (اختياري لتضمين الخط تلقائياً) نسخ ملفات `Cairo-Regular.ttf` و`Cairo-Bold.ttf` داخل المجلد `Installer\Fonts\`.

## 2. خطوات بناء حزمة الإنتاج
1. افتح **Developer PowerShell for Visual Studio** داخل مجلد المستودع.
2. نفّذ:
   ```powershell
   .\Installer\Build_Release_Package.ps1
   ```
3. ينتج عن السكربت:
   - مجلد جاهز للنسخ المباشر: `dist\Release_Stage\` (يضم `AlRowad_ERP.exe`, جميع الـ DLLs, `Reports\Templates\` مع قوالب `_Factory`, `SqlServerTypes\`, `Assets\Icons\`, `PHOTO\MianForm.jpg`, `Database\Schema\`).
   - ملف تثبيت احترافي (عند توفر Inno Setup 6): `dist\Installer\AlRowad_ERP_Setup_1.0.0.exe`.

> **حماية تحديثات العميل:** يحافظ المثبّت على ملف `AlRowad_ERP.exe.config` الحالي عند الترقية (`onlyifdoesntexist`) حتى لا تُمسح سلاسل الاتصال الخاصة بالعميل.

## 3. المتطلبات على جهاز العميل
1. **Windows 10 / 11** مع **.NET Framework 4.8.1** (يفحص المثبّت وجوده تلقائياً).
2. **SQL Server Express 2019 / 2022** (أو إصدار Standard/Enterprise).
3. **خط `Cairo`** (يُثبّت تلقائياً إن أُدرج في `Installer\Fonts\`، أو يدوياً عبر النقر بالزر الأيمن → Install for all users).
4. **صورة خلفية الشاشة الرئيسية (اختيارية):** يبحث النظام تلقائياً بالترتيب عن:
   - `Assets\MainForm.jpg`
   - `Assets\MainForm.png`
   - `PHOTO\MainForm.jpg`
   - `PHOTO\MianForm.jpg`
   وإن لم يوجد أي منها يستخدم الخلفية المدمجة داخل البرنامج تلقائياً.

## 4. تجهيز قاعدة البيانات (تثبيت جديد أو ترقية)
### أ) تثبيت جديد (قاعدة فارغة تماماً)
أنشئ قاعدة بيانات فارغة باسم `AlRowad_ERP_Prod` ثم افتح ملف **`Database\Schema\Full_Database_Schema.sql`** في SSMS واضغط `Ctrl+A` ثم `F5`.
*(يشمل جميع الجداول الـ 57+، الفهارس، العلاقات، الدوال، العروض، الإجراءات المخزنة، والـ Triggers — بدون أي بيانات).*

### ب) ترقية قاعدة قائمة
نفّذ السكربتات بالترتيب داخل SSMS (اضغط `Ctrl+A` ثم `F5` في كل ملف):
1. `Database\Schema\001_Ensure_Password_Hash_Length.sql`
2. `Database\Schema\002_Create_User_Permissions.sql`
3. `Database\Schema\003_Create_System_Settings.sql`
4. `Database\Schema\004_Create_Error_Catalog.sql`
5. `Database\Schema\005_Allow_Null_Audit_User_And_Journal_Audit_Fields.sql`
6. `Database\Schema\000_Verify_Schema_Migrations.sql` *(للفحص والتأكد أن البنود `001`–`005` كلها `OK`)*

## 5. ضبط `AlRowad_ERP.exe.config` عند العميل
- عدّل `Server=` في سلسلة الاتصال `AlRowad_ERP_Prod` لتطابق خادم العميل (مثلاً `.\SQLEXPRESS` أو اسم الخادم/المنفذ).
- يُفضَّل استخدام **Windows Authentication (`Trusted_Connection=True`)** أو حساب SQL بصلاحيات محددة لقاعدة النظام فقط (تجنّب `sa`).
- لتفعيل **وحدة الصيانة الفنية المعزولة** (التي تُفتح بإدخال كلمة سرها في شاشة الدخول)، شغّل `Scripts\Generate_VendorRestorePasswordHash.ps1` لدى الشركة المصنّعة فقط وضع السطر الناتج داخل `<appSettings>` في مفتاح `VendorRestorePasswordHash`. *(مقفل افتراضياً إذا تُرك فارغاً).*
- في حال استخدام خادم نسخ احتياطي بعيد، اضبط `PreMigrationBackupPath` على مسار يراه خادم SQL Server نفسه.

## 6. التحقق الأول بعد التثبيت
- افتح البرنامج وسجّل الدخول بمدير النظام (تتم ترقية كلمات المرور القديمة تلقائياً إلى `PBKDF2`).
- افتح شاشة **إدارة الصلاحيات** واضغط **مزامنة الشاشات** للتأكد من تسجيل جميع الـ **24** شاشة بالأسماء العربية.
- افتح شاشة **النسخ الاحتياطي** وأنشئ نسخة احتياطية كاملة، ثم نفّذ **فحص واختبار الاستعادة** على قاعدة `*_RestoreTest` المعزولة.
- راجع القائمة الكاملة للاختبارات في: `Docs\FINAL_TESTING_CHECKLIST_AR.md`.
