CREATE TRIGGER TR_Protect_Account_Level_Change
ON Accounts
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- التحقق: لو تم تغيير مستوى حساب (له عملات مربوطة) إلى مستوى رئيسي أقل من 4
    IF EXISTS (
        SELECT 1 
        FROM inserted i
        JOIN deleted d ON i.Acc_ID = d.Acc_ID
        JOIN Account_Allowed_Currencies ac ON i.Acc_ID = ac.Acc_ID
        WHERE i.Account_Level NOT IN (4, 5) AND d.Account_Level IN (4, 5)
    )
    BEGIN
        RAISERROR (N'عذراً، لا يمكن تحويل هذا الحساب إلى حساب رئيسي لأنه يحتوي على عملات مسموحة مربوطة به بالفعل.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO
