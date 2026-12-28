# دليل وقائمة الاختبارات النهائية لنظام الرواد ERP (قبل تسليم الإنتاج)

> **ما هو هذا الملف؟**
> هذا الملف **ورقة فحص بشرية (Checklist)** وليس برنامجاً يُشغَّل.
> استخدمه خطوةً بخطوة على جهاز **Windows / Visual Studio** للتحقق من جميع التحديثات حتى **PR #28**.
> لا يلزم اختباره كله دفعة واحدة — نفّذ كل قسم بهدوء، وضع `[x]` أمام كل بند ناجح، وصوّر أي خطأ يظهر.

---

## ملخص الحالة المرجعية المتوقعة
- **الفرع:** `AlRowad_ERP001` (محدّث حتى **PR #28**)
- **مشروع التطبيق:** `AlRowad_ERP001.csproj` (`210` ملف `Compile` · `55` `EmbeddedResource` · `0` مخالفات `SubType=Form`)
- **الاختبارات الآلية (`AlRowad_ERP.Tests`):** **`49 passed, 0 failed`**
- **سكربتات الترحيل (`Database/Schema/`):** `001`–`005` + فحص `000_Verify_Schema_Migrations.sql`
- **لقطة البنية الكاملة:** `Database/Schema/Full_Database_Schema.sql` (مزامنة تلقائية عبر `pre-push` hook)
- **قوالب التقارير:** **`32`** ملف `.rdlc`
- **قرارات مقصودة لا تُغيَّر حالياً:**
  - `UserRepository.MinPasswordLength = 1` (للعمل المحلي السريع).
  - إبقاء `UQ_Acc_ID` في `dbo.Accounts` (لارتباطه بـ `8` علاقات مرجعية فعّالة).

---

## 1. سحب التحديث والبناء (Visual Studio — Debug و Release)
> **الهدف:** التأكد أن الحل يبني بنجاح بدون أي خطأ ترجمة، وأن الملفات المقسّمة ظاهرة بترتيبها.

- [ ] نفّذ في **Git Bash** داخل مجلد المشروع:
  ```bash
  git checkout AlRowad_ERP001
  git pull origin AlRowad_ERP001
  ```
- [ ] افتح الحل في **Visual Studio** وتأكد من وجود **`12` ملفاً جزئياً (`partial`)** متداخلاً تحت ملفاتها الأم:
  - `Data/AccountRepository.cs` ← `AccountRepository.OpeningBalances.cs`
  - `Data/AgentModules/FarmerInvoiceRepository.cs` ← `FarmerInvoiceRepository.Crud.cs`
  - `Infrastructure/Services/BackupEngine.cs` ← `BackupEngine.Restore.cs`
  - `UI/Forms/AccountsForm.cs` ← `AccountsForm.Crud.cs`
  - `UI/Forms/AgentModules/FarmerInvoiceForm.cs` ← `.Crud.cs` + `.SearchAndPrint.cs`
  - `UI/Forms/AgentModules/ShipmentReceiptForm.cs` ← `.Crud.cs` + `.SearchAndPrint.cs`
  - `UI/Forms/Accounts/Frm_OpeningBalances.cs` ← `.Crud.cs`
  - `UI/Forms/Paymentvoucher.cs` ← `.Crud.cs`
  - `UI/Forms/ReceiptVoucher.cs` ← `.Crud.cs`
  - `UI/Forms/Items.cs` ← `.Crud.cs`
- [ ] نفّذ **`Clean Solution`** ثم **`Rebuild Solution`** بوضع **`Debug`** ← المطلوب: **`0 Errors`**.
- [ ] نفّذ **`Clean Solution`** ثم **`Rebuild Solution`** بوضع **`Release`** ← المطلوب: **`0 Errors`**.
- [ ] *(اختياري إن توفّر .NET 8 SDK)* شغّل الاختبارات الآلية:
  ```bash
  dotnet run --project AlRowad_ERP.Tests/AlRowad_ERP.Tests.csproj -p:UseAppHost=false
  ```
  المطلوب: **`49 passed, 0 failed`**.

---

## 2. قاعدة البيانات والترحيلات والمزامنة التلقائية
> **تنبيه في SSMS:** افتح الملف واضغط `Ctrl+A` ثم `F5` (لا تظلّل كلمة واحدة).

- [ ] طبّق السكربتات بالترتيب على **`AlRowad_ERP_Dev`** (ثم **`AlRowad_ERP_Prod`** عند الترقية):
  1. `Database\Schema\001_Ensure_Password_Hash_Length.sql`
  2. `Database\Schema\002_Create_User_Permissions.sql`
  3. `Database\Schema\003_Create_System_Settings.sql`
  4. `Database\Schema\004_Create_Error_Catalog.sql`
  5. `Database\Schema\005_Allow_Null_Audit_User_And_Journal_Audit_Fields.sql`
- [ ] شغّل `Database\Schema\000_Verify_Schema_Migrations.sql` وتأكد من:
  - [ ] **`001`:** `Password_Hash` بحجم `NVARCHAR(255)` ووجود `SuperAdmin` نشط واحد على الأقل (`OK`).
  - [ ] **`002`:** جدولا `Permissions` و`User_Permissions` موجودان (`24/24` شاشة).
  - [ ] **`003`:** `System_Settings` يحتوي `7/7` مفاتيح عشرية (`OK`).
  - [ ] **`004`:** `System_Error_Catalog` موجود وممتلئ (`OK`).
  - [ ] **`005`:** `System_Audit_Log.User_ID` يقبل `NULL`، وجدول `Journal_Entries` يحتوي الأعمدة الـ `5` (`Created_By`, `Created_At`, `Updated_By`, `Updated_At`, `RowVersion`) بحالة **`OK`**.
- [ ] تحقق من عمل **المزامنة التلقائية للبنية**:
  - [ ] عند تنفيذ `git push` عادي في Git Bash يظهر `Connecting to .\SQLEXPRESS / AlRowad_ERP_Dev ...` ثم `SCHEMA_CHANGED=false` (أو يحدّث `Database/Schema/` تلقائياً إن تغيّرت البنية).
  - [ ] بعد تطبيق الترحيل `005` ورفع التعديل، تأكد من اختفاء ملفات `*diagram*` الزائدة من `Database/Schema/` وتحديث `Full_Database_Schema.sql`.

---

## 3. الدخول، التشفير، الصلاحيات، وزر `tree_form`
- [ ] **الدخول والترقية التلقائية للتشفير:** سجّل الدخول بمستخدم كلمة مروره قديمة ← ينجح الدخول وتُرقّى كلمة المرور تلقائياً إلى `PBKDF2`.
- [ ] **شاشة المستخدمين (`Frm_Users`):**
  - [ ] تفتح بدون أي خطأ `RowVersion` أو `ERR-UI-001`.
  - [ ] إنشاء مستخدم اختباري بكلمة سر من حرف/رقم واحد ← تُقبل وتُحفظ مشفّرة.
  - [ ] تعديل كلمة السر من داخل نفس الشاشة ← ينجح التعديل ويعمل في الدخول الجديد.
  - [ ] عدم ظهور كلمة السر النصية أو البصمة في `System_Audit_Log`.
- [ ] **شاشة الصلاحيات (`Frm_Permissions`):**
  - [ ] الضغط على **«مزامنة الشاشات»** ← تظهر الشاشات الـ **24** بأسمائها العربية.
  - [ ] إعطاء مستخدم تجريبي صلاحية **`View` فقط** لشاشة واحدة ← يُمنع فعلياً من الإضافة/التعديل/الحذف/الطباعة ومن فتح الشاشات الأخرى.
- [ ] **زر `tree_form` (في `Debug` و`Release`):**
  - [ ] يفتح **`Frm_QuickScreenNavigator`** وليس `DevelopmentLauncherForm`.
  - [ ] البحث العربي الفوري والتصفية حسب الإدارة يعملان.
  - [ ] **لا** تظهر فيه شاشات الصيانة الفنية (`Frm_VendorMaintenanceConsole`, `Frm_VendorRestoreConfirm`) حتى للمدير.
- [ ] التأكد أن `DevelopmentLauncherForm` لا يظهر أبداً في وضع **`Release`**.

---

## 4. وحدة الصيانة الفنية المعزولة (من شاشة تسجيل الدخول فقط)
> **تنبيه:** لا يُوجد زر ظاهر لهذه الوحدة على شاشة الدخول ولا داخل النظام — تُفتح حصراً بكلمة سر الصيانة في حقل كلمة السر بشاشة `LongUesr`.

- [ ] **تفعيل كلمة سر الصيانة** (مرة واحدة إن لم تُضبط بعد):
  ```powershell
  powershell -ExecutionPolicy Bypass -File ./Scripts/Generate_VendorRestorePasswordHash.ps1
  ```
  ثم ضع السطر `<add key="VendorRestorePasswordHash" value="PBKDF2$..." />` داخل `<appSettings>` في `App.config` أو `AlRowad_ERP.exe.config` *(دون رفع كلمة السر إلى Git)*.
- [ ] **التحقق من العزل:**
  - [ ] شاشة الدخول `LongUesr` بنفس شكلها وزري «دخــول» و«الغاء» بدون أي زر إضافي.
  - [ ] شاشة `FrmBackupSettings` لا تحتوي زر **«استعادة فعلية»**.
- [ ] **التحقق من الدخول الصامت والقفل المؤقت:**
  - [ ] ترك رقم المستخدم فارغاً وإدخال كلمة سر خاطئة **3 مرات** ← يظهر القفل المؤقت لمدة **دقيقتين**.
  - [ ] إدخال كلمة سر الصيانة الصحيحة + «دخــول» (مع رقم مستخدم فارغ أو مملوء بـ «تذكرني») ← تفتح **`Frm_VendorMaintenanceConsole`**.
  - [ ] عند إغلاق وحدة الصيانة تعود مباشرةً إلى شاشة تسجيل الدخول دون فتح جلسة مستخدم.
- [ ] **اختبار الاستعادة الفعلية على `AlRowad_ERP_Dev` فقط:**
  - [ ] تبويب **«الاستعادة الفعلية للبيانات»** يعرض الأسماء الكاملة لملفات `.bak` بدون قصّ.
  - [ ] فحص السلامة (`VERIFYONLY`) ينجح.
  - [ ] عند الضغط على **«استعادة فعلية»** تُرفض كتابة اسم قاعدة غير مطابق.
  - [ ] عند تأكيد الاسم الصحيح + كلمة سر الصيانة ← يُنشئ ملف **`*_BeforeRestore_*.bak`** ويتحقق منه، يستعيد القاعدة، يعيدها لـ `MULTI_USER`، يكتب سطراً في **`AlRowad_Restore_Audit.log`**، ويسجّل العملية في **`System_Audit_Log`** (`User_ID = NULL` بعد ترحيل `005`)، ثم يعرض إعادة تشغيل البرنامج.
- [ ] **تبويب «إعدادات الصيانة والأمان»:**
  - [ ] يعرض الخادم/القاعدة/نمط الاتصال بدون أي كلمة سر.
  - [ ] توليد بصمة جديدة ونسخها يعمل بسلاسة.

---

## 5. الواجهة الرئيسية، الثيمات، وملاءمة الشاشة
- [ ] فتح **`MainForm`** في `Debug` و`Release` ← **لا يوجد وميض/تكرار** للخلفية عند الفتح أو تغيير الحجم.
- [ ] اختبار الخلفية الخارجية الاختيارية: وضع `Assets\MainForm.jpg` بجوار البرنامج ← تظهر بدون قفل الملف، وعند حذفها تعود للخلفية المدمجة.
- [ ] **`Frm_ThemeManager`:** الجزء العلوي مثبت عند التمرير، وعند تطبيق ثيم لا تتداخل الحقول في `Frm_Users` / `Frm_ModuleSettings` / `Frm_Permissions` / `Frm_ChangePassword`.
- [ ] **عدم اختفاء الأزرار السفلية خلف شريط المهام** (خصوصاً عند Scaling 125%):
  - [ ] `Frm_AccountStatement` · `Frm_OpeningBalances` · `ShipmentReceiptForm` · `ShipmentEvaluationForm` · `FarmerInvoiceForm` · `ReceiptVoucher` · `Paymentvoucher`.

---

## 6. الأدلة الأساسية
- [ ] **`AccountsForm` (+ `AccountsForm.Crud.cs`):** عرض الشجرة، عملات الحساب، إضافة حساب فرعي يرث الطبيعة ونوع التقرير.
- [ ] **`UnitsForm`:** عرض/إضافة/تعديل/حذف وحدة تجريبية + بيانات التدقيق.
- [ ] **`Currencies`:** عرض تاريخ أسعار الصرف وحفظ سعر جديد.
- [ ] **`Customers` و`Suppliers`:** توليد رقم الحساب من الأب وتحميل العملات وحفظ التعديلات.
- [ ] **`Items` (+ `Items.Crud.cs`):** إضافة وحدة أساسية/إضافية، منع التكرار أو الوحدة غير الموجودة، حفظ وتعديل وحذف صنف تجريبي.
- [ ] **`AgencySettingsForm`:** حفظ وإعادة تحميل جميع الحقول والـ `11` حساباً مرتبطاً.
- [ ] **`DriverForm`:** عرض/إضافة/تعديل/حذف منطقي لسائق تجريبي.

---

## 7. العمليات المالية والمحاسبية *(على `AlRowad_ERP_Dev` أولاً)*
- [ ] **`Paymentvoucher` (+ `.Crud.cs`):** التبديل بين صندوق/بنك، تحميل العملات، العملة الأجنبية وسعر الصرف، **الحفظ يُنشئ قيداً متوازناً بحالة مسودة (`Is_Posted = 0`)**، وإعادة الفتح والتعديل والحذف بدون `DataError`.
- [ ] **`ReceiptVoucher` (+ `.Crud.cs`):** نفس الفحص مع عكس اتجاه القيد (`الصندوق مدين / التفاصيل دائنة`).
- [ ] **`Frm_OpeningBalances` (+ `.Crud.cs`):**
  - [ ] فتح القيد الافتتاحي الموجود بدون `DataError`.
  - [ ] الضغط على **`F9`** في عمود رقم الحساب يفتح البحث ويملاً الرقم والاسم.
  - [ ] الدمج الذكي لا يكرّر `(حساب + عملة)`.
  - [ ] تسجيل `Old_Values` و`New_Values` في `System_Audit_Log`.

---

## 8. دورة الوكيل المسوّق / المزارع
- [ ] **`ShipmentReceiptForm` (+ `.Crud.cs` + `.SearchAndPrint.cs`):** الحالات بالعربية، تصفير المعرّف عند المسح، حفظ/تعديل/طباعة RDLC/بحث `F9`.
- [ ] **`ShipmentEvaluationForm`:** تسعير فعلي وحفظ.
- [ ] **`FarmerInvoiceForm` (+ `.Crud.cs` + `.SearchAndPrint.cs`):** إنزال السطور المقيّمة من `Frm_FarmerInvoiceSourceDialog`، مزج سطر يدوي (`Source_Shipment_Detail_ID = NULL`) مع سطر منزّل، حفظ وطباعة RDLC.

---

## 9. التقارير، الخانات العشرية، الأخطاء، والنسخ الاحتياطي
- [ ] **`Frm_ModuleSettings`:** تغيير الخانات العشرية والتحقق من انعكاسها في التقارير العامة.
- [ ] **`Frm_AccountStatement` و`Frm_AccountStatementOptionsDialog`:** فلترة العملات، تخصيص `0..6` خانات للطباعة السريعة، والرجوع للافتراضي.
- [ ] **`Frm_MarketerOperationsReport`:** فلترة الحالات والوحدات والطباعة.
- [ ] **`Frm_ReportViewer`:** فتح وإغلاق عدة تقارير متتالية بدون تعليق.
- [ ] **`ErrorCatalog`:** محاكاة خطأ والتحقق من ظهور رسالة عربية مبسطة تحمل رمزاً (`ERR-SQL-...` أو `ERR-UI-001`).
- [ ] **`FrmBackupSettings`:** رفض مسار غير صالح، أخذ نسخة كاملة مع `CHECKSUM`، فحص `VERIFYONLY`، اختبار الاستعادة المعزولة (`*_RestoreTest`)، ثم حذف قاعدة الاختبار فقط.

---

## 10. حزمة التثبيت والنشر (`Release`)
- [ ] تشغيل `powershell -ExecutionPolicy Bypass -File ./Installer/Build_Release_Package.ps1` من **Developer PowerShell for Visual Studio**.
- [ ] التحقق من وجود `dist\Release_Stage\` وفيه:
  - [ ] `AlRowad_ERP.exe` و`AlRowad_ERP.exe.config`
  - [ ] `Reports\Templates\` (**`32`** ملف `.rdlc` شاملة `_Factory\`)
  - [ ] `SqlServerTypes\x64\` و`x86\` · `Assets\Icons\` · `PHOTO\MianForm.jpg`
  - [ ] `Database\Schema\` (شاملاً `000`–`005` و`Full_Database_Schema.sql`)
  - [ ] **خلو** المجلد من `*.pdb` وملفات التوثيق `*.xml`.
- [ ] *(عند توفر Inno Setup 6)* اختبار `dist\Installer\AlRowad_ERP_Setup_1.0.0.exe` على جهاز نظيف، والتأكد من بقاء `AlRowad_ERP.exe.config` عند الترقية.

---

## 11. جدول الاعتماد النهائي
| القسم | النتيجة (`ناجح` / `يحتاج تعديل`) | ملاحظات / صورة / رمز خطأ |
|---|---|---|
| 1. البناء (`Debug` / `Release`) | | |
| 2. ترحيلات SQL (`001`–`005`) والمزامنة التلقائية | | |
| 3. الدخول، التشفير، الصلاحيات، و`tree_form` | | |
| 4. وحدة الصيانة الفنية المعزولة | | |
| 5. `MainForm` والثيمات ومقاسات الشاشات | | |
| 6. الأدلة الأساسية | | |
| 7. السندات والأرصدة الافتتاحية | | |
| 8. دورة المزارع | | |
| 9. التقارير، الأخطاء، والنسخ/`_RestoreTest` | | |
| 10. حزمة التثبيت `Release` | | |

- **تاريخ الاختبار:** `____ / __ / 202_`
- **اسم المختبِر:** `____________________`
- **القرار النهائي:** `[ ] معتمد للإنتاج (10/10)` — `[ ] يحتاج إصلاحات مسجّلة أعلاه`
