CREATE PROCEDURE [dbo].[GetAllowedCurrencies]
    @AccID NVARCHAR(100),         -- تم التعديل ليقبل كود الحساب النصي
    @ParentAccID NVARCHAR(100) = NULL 
AS
BEGIN
    SET NOCOUNT ON;

    -- إذا كان هناك حساب أب، نجلب فقط العملات المربوطة به (القيد الصارم)
    IF @ParentAccID IS NOT NULL AND @ParentAccID <> ''
    BEGIN
        SELECT c.Cur_ID, c.Cur_Name
        FROM Account_Allowed_Currencies ac
        INNER JOIN Currencies c ON ac.Cur_ID = c.Cur_ID
        WHERE ac.Acc_ID = @ParentAccID AND ac.Is_Active = 1;
    END
    -- جلب العملات الحالية للحساب إذا كنا في وضع التعديل
    ELSE IF @AccID IS NOT NULL AND @AccID <> ''
    BEGIN
        SELECT Cur_ID, Cur_Name FROM Currencies WHERE Is_Active = 1;
    END
    ELSE
    BEGIN
        SELECT Cur_ID, Cur_Name FROM Currencies WHERE Is_Active = 1;
    END
END;
GO
