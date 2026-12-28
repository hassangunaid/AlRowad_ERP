# دليل تصدير وحفظ البنية الكاملة لقاعدة البيانات (`Database/Schema`)

يحتوي هذا المجلد حالياً على سكربتات الترحيل (`000`–`004`). وللاحتفاظ **بلقطة بنية كاملة قابلة للتشغيل من الصفر (بدون أي بيانات)** داخل GitHub، شغّل سكربت التصدير المُحدَّث على جهاز Windows المتصل بخادم SQL Server:

## 1. تشغيل التصدير (مرة واحدة أو بعد أي تعديل على الجداول)
افتح **Windows PowerShell** داخل مجلد المشروع (`E:\AlRowad_ERP -001`) وشغّل:

```powershell
powershell -ExecutionPolicy Bypass -File .\Scripts\Export-SqlSchema.ps1
```

*(إذا كان اسم الخادم أو القاعدة مختلفاً عن `.\SQLEXPRESS` و`AlRowad_ERP_Dev`):*

```powershell
powershell -ExecutionPolicy Bypass -File .\Scripts\Export-SqlSchema.ps1 -ServerInstance ".\SQLEXPRESS" -Database "AlRowad_ERP_Dev"
```

## 2. ماذا يُنتج السكربت داخل `Database/Schema/`؟
- `Full_Database_Schema.sql` — **ملف تأسيس واحد شامل وقابل للتشغيل** لإنشاء القاعدة الفارغة بالكامل على أي جهاز جديد (بالترتيب الصحيح: `Schemas` ← `Tables` ← `Indexes` ← `ForeignKeys` ← `Functions` ← `Views` ← `StoredProcedures` ← `Triggers`).
- `Tables/*.sql` — ملف `CREATE TABLE` تنفيذي لكل جدول (مع `IDENTITY`، `DEFAULT`، `PK`، `UNIQUE`، `CHECK`، و`Indexes`).
- `ForeignKeys/All_ForeignKeys.sql` — جميع العلاقات المرجعية.
- `Functions/*.sql` · `Views/*.sql` · `StoredProcedures/*.sql` · `Triggers/*.sql`.
- `SCHEMA_MANIFEST.md` — ملخص أعداد الكائنات وتاريخ آخر تصدير.

## 3. حفظ اللقطة على GitHub
```powershell
git add Database/Schema
git commit -m "chore(db): export full executable SQL schema snapshot"
git push
```

> **ملاحظة أمان:** التصدير خاص بالبنية فقط (**Schema Only**) ولا يصدّر أي بيانات عملاء أو مستخدمين أو كلمات سر.
