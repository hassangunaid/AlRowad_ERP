CREATE   TRIGGER trg_Columns_Integrity_Suppliers
ON Suppliers
INSTEAD OF INSERT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRANSACTION;

    BEGIN TRY
        DECLARE @Supp_ID NVARCHAR(50), @Supp_Name NVARCHAR(250), @Acc_ID NVARCHAR(50), @Parent_ID NVARCHAR(50);
        SELECT @Supp_ID = Supp_ID, @Supp_Name = Supp_Name, @Acc_ID = Acc_ID FROM inserted;
        
        -- اشتقاق رقم حساب الأب شجرياً من أول 6 خانات للرقم الممرر (210101 مثلاً)
        SET @Parent_ID = SUBSTRING(@Acc_ID, 1, 6);

        -- الشرط الصارم: إذا لم يكن الحساب المالي موجوداً في الدليل، قم بزراعته فوراً تلبية للتلازم التبادلي
        -- (طبيعة الحساب 2 دائن للموردين، والتقرير 1 ميزانية عمومية)
        IF NOT EXISTS (SELECT 1 FROM Accounts WHERE Acc_ID = @Acc_ID)
        BEGIN
            INSERT INTO Accounts (Acc_ID, Acc_Name, Is_Stopped, Account_Level, Parent_ID, Acc_Type, Acc_Nature, Report_Type)
            VALUES (@Acc_ID, N'حساب المورد: ' + @Supp_Name, 0, 5, @Parent_ID, 1, 2, 1);
        END

        -- إتمام عملية حفظ كرت المورد بأمان في جدول الموردين بعد استيفاء الشرط المحاسبي
        INSERT INTO Suppliers (Supp_ID, Supp_Name, Supp_Phone, Supp_Address, Acc_ID)
        SELECT Supp_ID, Supp_Name, Supp_Phone, Supp_Address, Acc_ID FROM inserted;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        -- التراجع الآمن عن العملية كاملة في حال حدوث أي استثناء حماية للبيانات
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW; -- إعادة إطلاق الاستثناء صريحاً ليلتقطه كود السي شارب في الواجهة الخلفية
    END CATCH
END;
GO
