-- 🚀 تحديث الـ View ليقوم بجلب اسم العملة بدلاً من الكود الرقمي
CREATE   VIEW Vw_Account_Active_Currencies
AS
SELECT 
    a.Acc_ID AS [رقم_الحساب],
    a.Acc_Name AS [اسم_الحساب],
    a.Account_Level AS [المستوى],
    -- 👈 تعديل عبقري: جلب اسم العملة من جدول العملات مباشرة
    c.Cur_Name AS [العملة_المفعلة], 
    CASE 
        WHEN ac.Is_Frozen = 1 THEN N'مجمّدة'
        ELSE N'نشطة'
    END AS [حالة_العملة]
FROM dbo.Account_Allowed_Currencies ac
INNER JOIN dbo.Accounts a ON LTRIM(RTRIM(a.Acc_ID)) = LTRIM(RTRIM(ac.Acc_ID))
-- 👈 ربط جدول العملات الأساسي (تأكد من أن اسم الجدول Currencies واسم الحقل Cur_Name مطابق عندك)
INNER JOIN dbo.Currencies c ON ac.Cur_ID = c.Cur_ID 
WHERE ac.Is_Active = 1;
GO
