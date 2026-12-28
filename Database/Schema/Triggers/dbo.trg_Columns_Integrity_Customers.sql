-- 1. 🎯 مشغل الحماية المتبادلة والتوليد الآلي لحسابات العملاء
CREATE   TRIGGER trg_Columns_Integrity_Customers
ON Customers
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRANSACTION;

    BEGIN TRY
        DECLARE @Cust_ID NVARCHAR(50), @Cust_Name NVARCHAR(250), @Acc_ID NVARCHAR(50), @Parent_ID NVARCHAR(50);
        SELECT @Cust_ID = Cust_ID, @Cust_Name = Cust_Name, @Acc_ID = Acc_ID FROM inserted;
        
        -- اشتقاق رقم حساب الأب تلقائياً من أول 6 خانات للرقم الممرر
        SET @Parent_ID = SUBSTRING(@Acc_ID, 1, 6);

        -- الشرط الصارم: إذا لم يكن الحساب المالي موجوداً في الدليل، قم بزراعته فوراً بالترميز العربي
        IF NOT EXISTS (SELECT 1 FROM Accounts WHERE Acc_ID = @Acc_ID)
        BEGIN
            INSERT INTO Accounts (Acc_ID, Acc_Name, Is_Stopped, Account_Level, Parent_ID, Acc_Type, Acc_Nature, Report_Type)
            VALUES (@Acc_ID, N'حساب العميل: ' + @Cust_Name, 0, 5, @Parent_ID, 1, 1, 1);
        END

        -- إتمام عملية حفظ كرت العميل بأمان بعد استيفاء الشرط المحاسبي التبادلي
        INSERT INTO Customers (Cust_ID, Cust_Name, Cust_Phone, Cust_Address, Acc_ID)
        SELECT Cust_ID, Cust_Name, Cust_Phone, Cust_Address, Acc_ID FROM inserted;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW; -- إطلاق الاستثناء صريحاً ليراه كود السي شارب في الواجهة
    END CATCH
END;
GO
