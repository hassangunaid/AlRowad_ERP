

-- ========================================================
-- [المرحلة 4]: تحديث الفيو الكلي ليعمل بشكل مرن ونظيف
-- ========================================================
CREATE   VIEW Vw_Full_Accounts_Directory_With_Currencies
AS
SELECT 
    ac.Account_Currency_ID AS [Account_Currency_ID],
    a.Acc_ID AS [رقم_الحساب],
    a.Acc_Name AS [اسم_الحساب],
    a.Acc_Type AS [المستوى], 
    ISNULL(c.Cur_Name, N'---') AS [العملة_المفعلة], 
    CASE 
        WHEN ac.Is_Frozen = 1 THEN N'مجمّدة'
        WHEN ac.Is_Active = 1 THEN N'نشطة'
        ELSE N'---'
    END AS [حالة_العملة]
FROM dbo.Accounts_Chart a
LEFT JOIN dbo.Account_Allowed_Currencies ac ON a.Acc_ID = ac.Acc_ID
LEFT JOIN dbo.Currencies c ON ac.Cur_ID = c.Cur_ID;
GO
