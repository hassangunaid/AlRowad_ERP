
CREATE PROCEDURE dbo.sp_GetExtendedAccountStatement
    @FromDate               DATETIME,
    @ToDate                 DATETIME,
    @ParentAccountFrom      NVARCHAR(200) = NULL,
    @ParentAccountTo        NVARCHAR(200) = NULL,
    @AnalyticAccountFrom    NVARCHAR(200) = NULL,
    @AnalyticAccountTo      NVARCHAR(200) = NULL,
    @IncludeSubAccounts     BIT           = 1,
    @HideZeroBalance        BIT           = 1,
    @ShowOpeningBalanceRow  BIT           = 1,
    @CurrencyID             INT           = NULL,
    @CurrencyMode           INT           = 0,
    @ViewMode               INT           = 1,
    @PostingMode            INT           = 2,
    @ShowDocumentDetails    BIT           = 0,
    @DocumentType           INT           = 0,
    @SearchText             NVARCHAR(300) = NULL,
    @AmountFrom             DECIMAL(18,2) = NULL,
    @AmountTo               DECIMAL(18,2) = NULL,
    @ShowAuditInfo          BIT           = 0
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @FromDateClean   DATETIME      = CAST(@FromDate AS DATE);
    DECLARE @ToDateExclusive DATETIME      = DATEADD(DAY, 1, CAST(@ToDate AS DATE));
    DECLARE @ParentFrom      NVARCHAR(200) = NULLIF(LTRIM(RTRIM(@ParentAccountFrom)), N'');
    DECLARE @ParentTo        NVARCHAR(200) = NULLIF(LTRIM(RTRIM(@ParentAccountTo)), N'');
    DECLARE @AnalyticFrom    NVARCHAR(200) = NULLIF(LTRIM(RTRIM(@AnalyticAccountFrom)), N'');
    DECLARE @AnalyticTo      NVARCHAR(200) = NULLIF(LTRIM(RTRIM(@AnalyticAccountTo)), N'');
    DECLARE @SearchClean     NVARCHAR(300) = NULLIF(LTRIM(RTRIM(@SearchText)), N'');
    DECLARE @CurFilter       INT           = CASE WHEN ISNULL(@CurrencyID, 0) > 0 THEN @CurrencyID ELSE NULL END;

    IF @ParentFrom IS NOT NULL AND @ParentTo IS NULL SET @ParentTo = @ParentFrom;
    IF @AnalyticFrom IS NOT NULL AND @AnalyticTo IS NULL SET @AnalyticTo = @AnalyticFrom;

    DECLARE @IncludeUnposted  BIT = CASE WHEN @PostingMode IN (1, 3, 5) THEN 1 ELSE 0 END;
    DECLARE @IncludeShipments BIT = CASE WHEN @PostingMode IN (3, 4, 5, 6) THEN 1 ELSE 0 END;
    DECLARE @EvaluatedOnly    BIT = CASE WHEN @PostingMode IN (3, 4) THEN 1 ELSE 0 END;

    DECLARE @LocalCurID   INT           = 1;
    DECLARE @LocalCurName NVARCHAR(200) = N'ريال';

    SELECT TOP 1
        @LocalCurID   = Cur_ID,
        @LocalCurName = Cur_Name
    FROM dbo.Currencies
    WHERE ISNULL(Is_Deleted, 0) = 0
      AND (ISNULL(Is_Local_Currency, 0) = 1 OR ISNULL(Is_Base_Currency, 0) = 1)
    ORDER BY ISNULL(Is_Local_Currency, 0) DESC, ISNULL(Is_Base_Currency, 0) DESC, Cur_ID ASC;

    CREATE TABLE #TargetAccounts
    (
        Acc_ID          NVARCHAR(200) COLLATE DATABASE_DEFAULT NOT NULL PRIMARY KEY,
        Acc_Name        NVARCHAR(500) NULL,
        Parent_Acc_ID   NVARCHAR(200) NULL,
        Parent_Acc_Name NVARCHAR(500) NULL,
        Account_Level   INT           NULL
    );

    ;WITH ParentSeed AS (
        SELECT LTRIM(RTRIM(a.Acc_ID)) AS Acc_ID
        FROM dbo.Accounts a
        WHERE (@ParentFrom IS NULL OR LTRIM(RTRIM(a.Acc_ID)) >= @ParentFrom)
          AND (@ParentTo   IS NULL OR LTRIM(RTRIM(a.Acc_ID)) <= @ParentTo)
    ),
    RecursiveBranch AS (
        SELECT Acc_ID FROM ParentSeed
        UNION ALL
        SELECT LTRIM(RTRIM(c.Acc_ID))
        FROM dbo.Accounts c
        INNER JOIN RecursiveBranch rb
            ON LTRIM(RTRIM(c.Parent_ID)) = rb.Acc_ID
        WHERE @IncludeSubAccounts = 1
          AND LTRIM(RTRIM(c.Acc_ID)) <> LTRIM(RTRIM(c.Parent_ID))
    )
    INSERT INTO #TargetAccounts (Acc_ID, Acc_Name, Parent_Acc_ID, Parent_Acc_Name, Account_Level)
    SELECT DISTINCT
        LTRIM(RTRIM(a.Acc_ID)) AS Acc_ID,
        a.Acc_Name,
        ISNULL(LTRIM(RTRIM(p.Acc_ID)), N'') AS Parent_Acc_ID,
        ISNULL(p.Acc_Name, N'') AS Parent_Acc_Name,
        a.Account_Level
    FROM dbo.Accounts a
    LEFT JOIN dbo.Accounts p
        ON LTRIM(RTRIM(p.Acc_ID)) = LTRIM(RTRIM(a.Parent_ID))
    WHERE (
            (@ParentFrom IS NULL AND @ParentTo IS NULL)
            OR LTRIM(RTRIM(a.Acc_ID)) IN (SELECT Acc_ID FROM RecursiveBranch)
          )
      AND (@AnalyticFrom IS NULL OR LTRIM(RTRIM(a.Acc_ID)) >= @AnalyticFrom)
      AND (@AnalyticTo   IS NULL OR LTRIM(RTRIM(a.Acc_ID)) <= @AnalyticTo)
      AND (
            @AnalyticFrom IS NOT NULL
            OR @AnalyticTo IS NOT NULL
            OR @ParentFrom IS NOT NULL
            OR ISNULL(a.Account_Level, 5) = 5
          )
    OPTION (MAXRECURSION 30);

    CREATE TABLE #AllMovements
    (
        Acc_ID                 NVARCHAR(200) COLLATE DATABASE_DEFAULT NOT NULL,
        Journal_ID             INT           NOT NULL,
        Source_ID              INT           NOT NULL,
        Display_Doc_No         NVARCHAR(100) NULL,
        Entry_Type             INT           NOT NULL,
        Doc_Category           INT           NOT NULL,
        Doc_Type_Name          NVARCHAR(150) NULL,
        Trans_Date             DATETIME      NOT NULL,
        Description            NVARCHAR(1000) NULL,
        Document_Details_Text  NVARCHAR(MAX) NULL,
        Original_Cur_ID        INT           NOT NULL,
        Original_Cur_Name      NVARCHAR(200) NULL,
        Exchange_Rate          DECIMAL(18,4) NOT NULL,
        Eff_Currency_ID        INT           NOT NULL,
        Eff_Currency_Name      NVARCHAR(200) NULL,
        Debit                  DECIMAL(18,2) NOT NULL,
        Credit                 DECIMAL(18,2) NOT NULL,
        Foreign_Debit          DECIMAL(18,2) NOT NULL,
        Foreign_Credit         DECIMAL(18,2) NOT NULL,
        Post_Status            NVARCHAR(100) NULL,
        Created_By_Name        NVARCHAR(200) NULL,
        Created_At             DATETIME      NULL,
        Updated_At             DATETIME      NULL
    );

    INSERT INTO #AllMovements
    SELECT
        ta.Acc_ID,
        je.Journal_ID,
        COALESCE(cv.Voucher_ID, mjv.Voucher_ID, fih.Invoice_ID, abih.Invoice_ID, je.Journal_ID) AS Source_ID,
        COALESCE(NULLIF(LTRIM(RTRIM(je.Display_Doc_No)), N''), NULLIF(LTRIM(RTRIM(je.Reference_No)), N''), CAST(je.Journal_ID AS NVARCHAR(50))) AS Display_Doc_No,
        ISNULL(je.Entry_Type, 1) AS Entry_Type,
        CASE
            WHEN fih.Invoice_ID IS NOT NULL  THEN 4
            WHEN abih.Invoice_ID IS NOT NULL THEN 5
            WHEN mjv.Voucher_ID IS NOT NULL  THEN 3
            WHEN ISNULL(cv.Doc_Type_ID, je.Entry_Type) = 1 THEN 1
            WHEN ISNULL(cv.Doc_Type_ID, je.Entry_Type) = 2 THEN 2
            ELSE 3
        END AS Doc_Category,
        COALESCE(
            CASE WHEN fih.Invoice_ID  IS NOT NULL THEN N'فاتورة شراء مزارع' END,
            CASE WHEN abih.Invoice_ID IS NOT NULL THEN N'فاتورة مشتري مزاد' END,
            dt.Doc_Name,
            jt.Type_Name_Ar,
            N'قيد محاسبي'
        ) AS Doc_Type_Name,
        je.Entry_Date AS Trans_Date,
        ISNULL(NULLIF(LTRIM(RTRIM(jd.Description)), N''), ISNULL(LTRIM(RTRIM(je.Description)), N'')) AS Description,
        CASE
            WHEN @ShowDocumentDetails = 0 THEN N''
            WHEN fih.Invoice_ID IS NOT NULL THEN
                ISNULL(STUFF((
                    SELECT N' | ' + ISNULL(i.Item_Name, N'')
                           + N' (' + CAST(CAST(fd.Quantity AS DECIMAL(18,2)) AS NVARCHAR(30))
                           + N' ' + ISNULL(u.Unit_Name, N'')
                           + N' × ' + CAST(CAST(fd.Actual_Price AS DECIMAL(18,2)) AS NVARCHAR(30))
                           + N' = ' + CAST(CAST(fd.Net_Amount AS DECIMAL(18,2)) AS NVARCHAR(30)) + N')'
                    FROM dbo.Farmer_Invoices_Details fd
                    LEFT JOIN dbo.Items i ON i.Item_ID = fd.Item_ID
                    LEFT JOIN dbo.Units u ON u.Unit_ID = fd.Unit_ID
                    WHERE fd.Invoice_ID = fih.Invoice_ID
                    FOR XML PATH(''), TYPE
                ).value('.', 'NVARCHAR(MAX)'), 1, 3, N''), N'')
            ELSE
                ISNULL(STUFF((
                    SELECT N' | ' + ISNULL(oppA.Acc_Name, opp.Acc_ID)
                           + CASE WHEN ISNULL(opp.Debit, 0) > 0
                                  THEN N' (مدين: ' + CAST(CAST(opp.Debit AS DECIMAL(18,2)) AS NVARCHAR(30)) + N')'
                                  ELSE N' (دائن: ' + CAST(CAST(opp.Credit AS DECIMAL(18,2)) AS NVARCHAR(30)) + N')'
                             END
                    FROM dbo.Journal_Details opp
                    LEFT JOIN dbo.Accounts oppA ON LTRIM(RTRIM(oppA.Acc_ID)) = LTRIM(RTRIM(opp.Acc_ID))
                    WHERE opp.Journal_ID = je.Journal_ID
                      AND opp.Journal_Detail_ID <> jd.Journal_Detail_ID
                    FOR XML PATH(''), TYPE
                ).value('.', 'NVARCHAR(MAX)'), 1, 3, N''), N'')
        END AS Document_Details_Text,
        ISNULL(jd.Cur_ID, @LocalCurID) AS Original_Cur_ID,
        ISNULL(c.Cur_Name, @LocalCurName) AS Original_Cur_Name,
        CASE WHEN ISNULL(jd.Exchange_Rate, 0) > 0 THEN jd.Exchange_Rate ELSE 1.0000 END AS Exchange_Rate,
        CASE WHEN @CurrencyMode = 1 THEN @LocalCurID ELSE ISNULL(jd.Cur_ID, @LocalCurID) END AS Eff_Currency_ID,
        CASE WHEN @CurrencyMode = 1 THEN @LocalCurName ELSE ISNULL(c.Cur_Name, @LocalCurName) END AS Eff_Currency_Name,
        CASE
            WHEN @CurrencyMode = 1 THEN ISNULL(jd.Debit, 0)
            WHEN ISNULL(c.Is_Local_Currency, 0) = 1 OR ISNULL(c.Is_Base_Currency, 0) = 1 OR ISNULL(jd.Exchange_Rate, 1) = 1
                 THEN ISNULL(jd.Debit, 0)
            WHEN ISNULL(jd.Foreign_Debit, 0) > 0 THEN jd.Foreign_Debit
            ELSE ROUND(ISNULL(jd.Debit, 0) / NULLIF(ISNULL(jd.Exchange_Rate, 1), 0), 2)
        END AS Debit,
        CASE
            WHEN @CurrencyMode = 1 THEN ISNULL(jd.Credit, 0)
            WHEN ISNULL(c.Is_Local_Currency, 0) = 1 OR ISNULL(c.Is_Base_Currency, 0) = 1 OR ISNULL(jd.Exchange_Rate, 1) = 1
                 THEN ISNULL(jd.Credit, 0)
            WHEN ISNULL(jd.Foreign_Credit, 0) > 0 THEN jd.Foreign_Credit
            ELSE ROUND(ISNULL(jd.Credit, 0) / NULLIF(ISNULL(jd.Exchange_Rate, 1), 0), 2)
        END AS Credit,
        ISNULL(jd.Foreign_Debit, 0)  AS Foreign_Debit,
        ISNULL(jd.Foreign_Credit, 0) AS Foreign_Credit,
        CASE WHEN ISNULL(je.Is_Posted, 0) = 1 THEN N'مرحّل' ELSE N'غير مرحّل' END AS Post_Status,
        CASE WHEN @ShowAuditInfo = 1 THEN COALESCE(u.Full_Name, u.Username, N'') ELSE N'' END AS Created_By_Name,
        CASE WHEN @ShowAuditInfo = 1 THEN COALESCE(cv.Created_At, mjv.Created_At, fih.Created_At) ELSE NULL END AS Created_At,
        CASE WHEN @ShowAuditInfo = 1 THEN COALESCE(cv.Updated_At, mjv.Updated_At, fih.Updated_At) ELSE NULL END AS Updated_At
    FROM dbo.Journal_Details jd
    INNER JOIN dbo.Journal_Entries je
        ON je.Journal_ID = jd.Journal_ID
    INNER JOIN #TargetAccounts ta
        ON ta.Acc_ID = LTRIM(RTRIM(jd.Acc_ID))
    LEFT JOIN dbo.Currencies c
        ON c.Cur_ID = ISNULL(jd.Cur_ID, @LocalCurID)
    LEFT JOIN dbo.Doc_Types dt
        ON dt.Doc_Type_ID = je.Entry_Type
    LEFT JOIN dbo.Journal_Types jt
        ON jt.Type_ID = je.Entry_Type
    OUTER APPLY (
        SELECT TOP 1 v.Voucher_ID, v.Doc_Type_ID, v.Created_By, v.Created_At, v.Updated_At
        FROM dbo.Cash_Vouchers v
        WHERE LTRIM(RTRIM(v.Voucher_No)) = LTRIM(RTRIM(je.Reference_No))
          AND v.Doc_Type_ID = je.Entry_Type
        ORDER BY v.Voucher_ID DESC
    ) cv
    OUTER APPLY (
        SELECT TOP 1 m.Voucher_ID, m.Created_By, m.Created_At, m.Updated_At
        FROM dbo.Manual_Journal_Vouchers m
        WHERE LTRIM(RTRIM(m.Voucher_No)) = LTRIM(RTRIM(je.Reference_No))
        ORDER BY m.Voucher_ID DESC
    ) mjv
    OUTER APPLY (
        SELECT TOP 1 f.Invoice_ID, f.Created_By, f.Created_At, f.Updated_At
        FROM dbo.Farmer_Invoices_Header f
        WHERE f.Ledger_Journal_ID = je.Journal_ID
          AND ISNULL(f.Is_Deleted, 0) = 0
        ORDER BY f.Invoice_ID DESC
    ) fih
    OUTER APPLY (
        SELECT TOP 1 b.Invoice_ID
        FROM dbo.Auction_Buyer_Invoices_Header b
        WHERE b.Ledger_Journal_ID = je.Journal_ID
        ORDER BY b.Invoice_ID DESC
    ) abih
    LEFT JOIN dbo.Users u
        ON u.User_ID = COALESCE(cv.Created_By, mjv.Created_By, fih.Created_By)
    WHERE je.Entry_Date < @ToDateExclusive
      AND (@IncludeUnposted = 1 OR ISNULL(je.Is_Posted, 0) = 1)
      AND (@CurFilter IS NULL OR ISNULL(jd.Cur_ID, @LocalCurID) = @CurFilter);

    IF @IncludeShipments = 1 AND (@DocumentType = 0) AND (@CurFilter IS NULL OR @CurFilter = @LocalCurID)
    BEGIN
        INSERT INTO #AllMovements
        SELECT
            ta.Acc_ID,
            0 AS Journal_ID,
            sh.Shipment_ID AS Source_ID,
            sh.Shipment_Code AS Display_Doc_No,
            6 AS Entry_Type,
            6 AS Doc_Category,
            CASE
                WHEN sh.Status_Code = N'EVALUATED' OR ISNULL(sd.Actual_Price, 0) > 0
                     THEN N'حمولة مقيّمة (غير مفوترة)'
                ELSE N'حمولة تقديرية (غير مفوترة)'
            END AS Doc_Type_Name,
            sh.Receipt_Date AS Trans_Date,
            N'حمولة رقم ' + ISNULL(sh.Shipment_Code, N'')
                + N' - ' + ISNULL(i.Item_Name, N'')
                + CASE WHEN NULLIF(LTRIM(RTRIM(sd.Notes)), N'') IS NOT NULL THEN N' | ' + LTRIM(RTRIM(sd.Notes)) ELSE N'' END AS Description,
            CASE
                WHEN @ShowDocumentDetails = 0 THEN N''
                ELSE N'الصنف: ' + ISNULL(i.Item_Name, N'')
                     + N' | الوحدة: ' + ISNULL(u.Unit_Name, N'')
                     + N' | الكمية: ' + CAST(CAST(sd.Quantity AS DECIMAL(18,2)) AS NVARCHAR(30))
                     + N' | السائق: ' + ISNULL(sh.Driver_Name, N'-')
                     + CASE WHEN NULLIF(LTRIM(RTRIM(sh.Vehicle_Number)), N'') IS NOT NULL
                            THEN N' | المركبة: ' + LTRIM(RTRIM(sh.Vehicle_Number))
                            ELSE N'' END
            END AS Document_Details_Text,
            @LocalCurID   AS Original_Cur_ID,
            @LocalCurName AS Original_Cur_Name,
            1.0000        AS Exchange_Rate,
            @LocalCurID   AS Eff_Currency_ID,
            @LocalCurName AS Eff_Currency_Name,
            0.00          AS Debit,
            CAST(
                CASE
                    WHEN @EvaluatedOnly = 1 THEN
                        CASE WHEN ISNULL(sd.Net_Amount, 0) > 0 THEN sd.Net_Amount ELSE ISNULL(sd.Actual_Total, 0) END
                    ELSE
                        CASE
                            WHEN ISNULL(sd.Net_Amount, 0) > 0   THEN sd.Net_Amount
                            WHEN ISNULL(sd.Actual_Total, 0) > 0 THEN sd.Actual_Total
                            ELSE ISNULL(sd.Estimated_Total, 0)
                        END
                END AS DECIMAL(18,2)
            ) AS Credit,
            0.00 AS Foreign_Debit,
            0.00 AS Foreign_Credit,
            CASE
                WHEN sh.Status_Code = N'EVALUATED' OR ISNULL(sd.Actual_Price, 0) > 0
                     THEN N'مقيّمة غير مفوترة'
                ELSE N'تقديرية غير مفوترة'
            END AS Post_Status,
            CASE WHEN @ShowAuditInfo = 1 THEN COALESCE(usr.Full_Name, usr.Username, N'') ELSE N'' END AS Created_By_Name,
            CASE WHEN @ShowAuditInfo = 1 THEN sh.Created_At ELSE NULL END AS Created_At,
            CASE WHEN @ShowAuditInfo = 1 THEN sh.Updated_At ELSE NULL END AS Updated_At
        FROM dbo.Shipment_Receipt_Details sd
        INNER JOIN dbo.Shipment_Receipt_Headers sh
            ON sh.Shipment_ID = sd.Shipment_ID
        INNER JOIN dbo.Suppliers sup
            ON LTRIM(RTRIM(sup.Supp_ID)) = LTRIM(RTRIM(sd.Farmer_ID))
           AND ISNULL(sup.Is_Deleted, 0) = 0
        INNER JOIN #TargetAccounts ta
            ON ta.Acc_ID = LTRIM(RTRIM(sup.Acc_ID))
        LEFT JOIN dbo.Items i ON i.Item_ID = sd.Item_ID
        LEFT JOIN dbo.Units u ON u.Unit_ID = sd.Unit_ID
        LEFT JOIN dbo.Users usr ON usr.User_ID = sh.Created_By
        WHERE ISNULL(sh.Is_Deleted, 0) = 0
          AND sh.Status_Code <> N'CANCELLED'
          AND ISNULL(sd.Is_Invoiced_To_Farmer, 0) = 0
          AND sd.Farmer_Invoice_ID IS NULL
          AND sh.Receipt_Date < @ToDateExclusive
          AND (
                @EvaluatedOnly = 0
                OR sh.Status_Code = N'EVALUATED'
                OR ISNULL(sd.Actual_Price, 0) > 0
              );
    END

    IF @DocumentType > 0
    BEGIN
        DELETE FROM #AllMovements WHERE Doc_Category <> @DocumentType;
    END

    ;WITH OpeningCTE AS (
        SELECT
            Acc_ID,
            Eff_Currency_ID,
            Eff_Currency_Name,
            SUM(Debit - Credit) AS Opening_Net
        FROM #AllMovements
        WHERE Trans_Date < @FromDateClean
           OR Entry_Type = 0
        GROUP BY Acc_ID, Eff_Currency_ID, Eff_Currency_Name
    ),
    PeriodCTE AS (
        SELECT *
        FROM #AllMovements
        WHERE Trans_Date >= @FromDateClean
          AND Trans_Date <  @ToDateExclusive
          AND Entry_Type <> 0
          AND (
                @SearchClean IS NULL
                OR Description LIKE N'%' + @SearchClean + N'%'
                OR Display_Doc_No LIKE N'%' + @SearchClean + N'%'
                OR Document_Details_Text LIKE N'%' + @SearchClean + N'%'
              )
          AND (
                @AmountFrom IS NULL
                OR (CASE WHEN Debit > Credit THEN Debit ELSE Credit END) >= @AmountFrom
              )
          AND (
                @AmountTo IS NULL
                OR (CASE WHEN Debit > Credit THEN Debit ELSE Credit END) <= @AmountTo
              )
    ),
    ActiveAccountCurrency AS (
        SELECT Acc_ID, Eff_Currency_ID, Eff_Currency_Name FROM OpeningCTE WHERE @ShowOpeningBalanceRow = 1
        UNION
        SELECT Acc_ID, Eff_Currency_ID, Eff_Currency_Name FROM PeriodCTE
        UNION
        SELECT ta.Acc_ID, @LocalCurID, @LocalCurName
        FROM #TargetAccounts ta
        WHERE @HideZeroBalance = 0
    ),
    FilteredAccountCurrency AS (
        SELECT
            aac.Acc_ID,
            aac.Eff_Currency_ID,
            aac.Eff_Currency_Name,
            CASE WHEN @ShowOpeningBalanceRow = 1 THEN ISNULL(op.Opening_Net, 0.00) ELSE 0.00 END AS Opening_Net,
            ISNULL(ps.Period_Debit, 0.00) AS Period_Debit,
            ISNULL(ps.Period_Credit, 0.00) AS Period_Credit,
            ISNULL(ps.Mov_Count, 0) AS Mov_Count
        FROM ActiveAccountCurrency aac
        LEFT JOIN OpeningCTE op
            ON op.Acc_ID = aac.Acc_ID AND op.Eff_Currency_ID = aac.Eff_Currency_ID
        LEFT JOIN (
            SELECT
                Acc_ID,
                Eff_Currency_ID,
                SUM(Debit) AS Period_Debit,
                SUM(Credit) AS Period_Credit,
                COUNT(1) AS Mov_Count
            FROM PeriodCTE
            GROUP BY Acc_ID, Eff_Currency_ID
        ) ps
            ON ps.Acc_ID = aac.Acc_ID AND ps.Eff_Currency_ID = aac.Eff_Currency_ID
        WHERE @HideZeroBalance = 0
           OR ISNULL(ps.Mov_Count, 0) > 0
           OR (@ShowOpeningBalanceRow = 1 AND ISNULL(op.Opening_Net, 0.00) <> 0.00)
    )
    SELECT
        ta.Parent_Acc_ID,
        ta.Parent_Acc_Name,
        ta.Acc_ID,
        ta.Acc_Name,
        res.Row_Type,
        res.Currency_ID,
        res.Currency_Name,
        res.Original_Cur_Name,
        res.Exchange_Rate,
        res.Trans_Date,
        res.Journal_ID,
        res.Source_ID,
        res.Display_Doc_No,
        res.Doc_Type_Name,
        res.Description,
        res.Document_Details_Text,
        res.Opening_Balance,
        res.Debit,
        res.Credit,
        res.Foreign_Debit,
        res.Foreign_Credit,
        res.Post_Status,
        res.Created_By_Name,
        res.Created_At,
        res.Updated_At,
        res.Movements_Count
    FROM (
        SELECT
            fac.Acc_ID,
            2 AS Row_Type,
            fac.Eff_Currency_ID AS Currency_ID,
            fac.Eff_Currency_Name AS Currency_Name,
            fac.Eff_Currency_Name AS Original_Cur_Name,
            CAST(1.0000 AS DECIMAL(18,4)) AS Exchange_Rate,
            @ToDate AS Trans_Date,
            0 AS Journal_ID,
            0 AS Source_ID,
            N'' AS Display_Doc_No,
            N'ملخص حركة الحساب' AS Doc_Type_Name,
            N'إجمالي حركات الفترة (' + CAST(fac.Mov_Count AS NVARCHAR(20)) + N' حركة)' AS Description,
            N'' AS Document_Details_Text,
            fac.Opening_Net AS Opening_Balance,
            CASE WHEN @ShowOpeningBalanceRow = 1 AND fac.Opening_Net > 0 THEN fac.Opening_Net ELSE 0.00 END + fac.Period_Debit  AS Debit,
            CASE WHEN @ShowOpeningBalanceRow = 1 AND fac.Opening_Net < 0 THEN ABS(fac.Opening_Net) ELSE 0.00 END + fac.Period_Credit AS Credit,
            CAST(0.00 AS DECIMAL(18,2)) AS Foreign_Debit,
            CAST(0.00 AS DECIMAL(18,2)) AS Foreign_Credit,
            N'' AS Post_Status,
            N'' AS Created_By_Name,
            CAST(NULL AS DATETIME) AS Created_At,
            CAST(NULL AS DATETIME) AS Updated_At,
            fac.Mov_Count AS Movements_Count
        FROM FilteredAccountCurrency fac
        WHERE @ViewMode = 2

        UNION ALL

        SELECT
            fac.Acc_ID,
            0 AS Row_Type,
            fac.Eff_Currency_ID AS Currency_ID,
            fac.Eff_Currency_Name AS Currency_Name,
            fac.Eff_Currency_Name AS Original_Cur_Name,
            CAST(1.0000 AS DECIMAL(18,4)) AS Exchange_Rate,
            @FromDateClean AS Trans_Date,
            0 AS Journal_ID,
            0 AS Source_ID,
            N'' AS Display_Doc_No,
            N'' AS Doc_Type_Name,
            N'الرصيد الإفتتاحي' AS Description,
            N'' AS Document_Details_Text,
            fac.Opening_Net AS Opening_Balance,
            CASE WHEN fac.Opening_Net > 0 THEN fac.Opening_Net ELSE 0.00 END AS Debit,
            CASE WHEN fac.Opening_Net < 0 THEN ABS(fac.Opening_Net) ELSE 0.00 END AS Credit,
            CAST(0.00 AS DECIMAL(18,2)) AS Foreign_Debit,
            CAST(0.00 AS DECIMAL(18,2)) AS Foreign_Credit,
            N'' AS Post_Status,
            N'' AS Created_By_Name,
            CAST(NULL AS DATETIME) AS Created_At,
            CAST(NULL AS DATETIME) AS Updated_At,
            0 AS Movements_Count
        FROM FilteredAccountCurrency fac
        WHERE @ViewMode IN (1, 3)
          AND @ShowOpeningBalanceRow = 1

        UNION ALL

        SELECT
            p.Acc_ID,
            1 AS Row_Type,
            p.Eff_Currency_ID AS Currency_ID,
            p.Eff_Currency_Name AS Currency_Name,
            p.Original_Cur_Name,
            p.Exchange_Rate,
            p.Trans_Date,
            p.Journal_ID,
            p.Source_ID,
            p.Display_Doc_No,
            p.Doc_Type_Name,
            p.Description,
            p.Document_Details_Text,
            fac.Opening_Net AS Opening_Balance,
            p.Debit,
            p.Credit,
            p.Foreign_Debit,
            p.Foreign_Credit,
            p.Post_Status,
            p.Created_By_Name,
            p.Created_At,
            p.Updated_At,
            1 AS Movements_Count
        FROM PeriodCTE p
        INNER JOIN FilteredAccountCurrency fac
            ON fac.Acc_ID = p.Acc_ID AND fac.Eff_Currency_ID = p.Eff_Currency_ID
        WHERE @ViewMode IN (1, 3)
    ) res
    INNER JOIN #TargetAccounts ta
        ON ta.Acc_ID = res.Acc_ID
    ORDER BY
        CASE WHEN @ViewMode = 3 THEN ta.Parent_Acc_ID ELSE N'' END,
        ta.Acc_ID,
        res.Currency_ID,
        res.Row_Type,
        res.Trans_Date,
        res.Journal_ID,
        res.Source_ID;

    DROP TABLE #AllMovements;
    DROP TABLE #TargetAccounts;
END
GO
