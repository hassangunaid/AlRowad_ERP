# دليل التصدير والمزامنة التلقائية لبنية قاعدة البيانات (`Database/Schema`)

يحتوي هذا المجلد على سكربتات الترحيل (`000`–`004`)، وبإمكانه الآن الاحتفاظ **بلقطة بنية كاملة قابلة للتشغيل من الصفر (بدون بيانات)** ومزامنتها تلقائياً عند وجود أي تحديث في قاعدة البيانات.

## 1. التفعيل التلقائي عند كل `git push` (مرة واحدة فقط على جهازك)
شغّل في **Git Bash** أو **PowerShell** داخل مجلد المشروع:

```bash
powershell -ExecutionPolicy Bypass -File ./Scripts/Install-SchemaAutoSyncHook.ps1
```

بعد ذلك، مع كل `git push`:
- يفحص السكربت بنية `.\SQLEXPRESS` / `AlRowad_ERP_Dev` ويقارن بصمة **SHA-256** مع الملفات الحالية.
- إذا **لم يتغير** شيء ← يكمل الرفع فوراً دون تعديل أي ملف.
- إذا **تغيّرت البنية** (جدول / عمود / فهرس / علاقة / إجراء مخزن / View / دالة / Trigger) ← يحدّث `Database/Schema/`، يحذف ملفات الكائنات المحذوفة، ويُنشئ Commit تلقائياً ثم يطلب إعادة `git push` لرفعها مع الكود.
- إذا كان **SQL Server مغلقاً** ← يتخطى الفحص برسالة تنبيه ولا يعطّل رفع الكود.
- للتخطي لمرة واحدة: `SKIP_SCHEMA_SYNC=1 git push`.

## 2. التشغيل اليدوي أو الفحص فقط
- **تصدير/تحديث البنية عند التغيير فقط:**
  ```bash
  powershell -ExecutionPolicy Bypass -File ./Scripts/Export-SqlSchema.ps1
  ```
- **فحص وجود فروقات دون كتابة أي ملف (`exit 0` محدّث / `exit 2` يوجد فرق):**
  ```bash
  powershell -ExecutionPolicy Bypass -File ./Scripts/Export-SqlSchema.ps1 -CheckOnly
  ```
- **فحص + تصدير + Commit + Push بأمر واحد:**
  ```bash
  powershell -ExecutionPolicy Bypass -File ./Scripts/Sync-SqlSchema.ps1 -AutoCommit -AutoPush
  ```

## 3. الملفات المُنتَجة داخل `Database/Schema/`
- `Full_Database_Schema.sql` — ملف تأسيس واحد شامل وقابل للتشغيل لإنشاء القاعدة الفارغة بالكامل على أي جهاز جديد.
- `Tables/*.sql` · `ForeignKeys/All_ForeignKeys.sql` · `Functions/*.sql` · `Views/*.sql` · `StoredProcedures/*.sql` · `Triggers/*.sql`.
- `SCHEMA_MANIFEST.md` — ملخص الأعداد وبصمة **SHA-256** للبنية الحالية.

> **ملاحظة أمان:** التصدير خاص بالبنية فقط (**Schema Only**) ولا يصدّر أي بيانات أو كلمات سر، ولا يلمس سكربتات الترحيل (`000`–`004`).
