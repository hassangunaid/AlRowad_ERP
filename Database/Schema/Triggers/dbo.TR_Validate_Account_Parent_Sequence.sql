CREATE TRIGGER TR_Validate_Account_Parent_Sequence
ON Accounts
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- التحقق: إذا كان الحساب له أب (Parent_ID ليس فارغاً) 
    -- ورقم الحساب (Acc_ID) لا يبدأ بنص رقم الأب (Parent_ID)
    IF EXISTS (
        SELECT 1 
        FROM inserted i
        WHERE i.Parent_ID IS NOT NULL 
          AND i.Parent_ID <> ''
          AND i.Parent_ID <> '0'
          AND i.Parent_ID <> 'root'
          -- الشرط السحري: إذا كان رقم الحساب لا يبدأ برقم الأب
          AND i.Acc_ID NOT LIKE i.Parent_ID + '%'
    )
    BEGIN
        -- إلغاء العملية وعرض رسالة الخطأ الدستورية
        RAISERROR (N'فشلت العملية! طبقاً لدستور النظام، يجب أن يبدأ رقم الحساب الفرعي برقم الحساب الأب التابع له (التسلسل الشجري الذكي معطل أو خاطئ).', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO
