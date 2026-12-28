CREATE TRIGGER TR_Validate_Account_Level_Calculated
ON Accounts
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- التحقق: إذا كان الحساب المضاف أو المعدل له أب (Parent_ID ليس فارغاً)
    -- ومستوى الابن (Account_Level) لا يساوي (مستوى الأب + 1)
    IF EXISTS (
        SELECT 1 
        FROM inserted i
        JOIN Accounts p ON i.Parent_ID = p.Acc_ID
        WHERE i.Parent_ID IS NOT NULL 
          AND i.Parent_ID <> ''
          AND i.Parent_ID <> '0'
          AND i.Parent_ID <> 'root'
          -- الشرط الصارم: مستوى الابن يجب أن يكون تماماً مستوى الأب + 1
          AND i.Account_Level <> (p.Account_Level + 1)
    )
    BEGIN
        -- إلغاء العملية بالكامل وعرض رسالة الخطأ الدستورية
        RAISERROR (N'فشلت العملية! طبقاً لدستور النظام، مستوى الحساب الابن يجب أن يكون تالياً مباشرة لمستوى الحساب الأب (مستوى الأب + 1).', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO
