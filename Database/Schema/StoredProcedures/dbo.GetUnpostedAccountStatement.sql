
CREATE PROCEDURE [dbo].[GetUnpostedAccountStatement]
    @AccID NVARCHAR(100),
    @FromDate DATETIME,
    @ToDate DATETIME,
    @CurrencyID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @StartDate DATETIME = CAST(@FromDate AS DATE);
    DECLARE @EndDateExclusive DATETIME = DATEADD(DAY, 1, CAST(@ToDate AS DATE));

    ;WITH AllTransactions AS (
        SELECT
            je.Journal_ID AS Source_ID,
            je.Entry_Date AS Trans_Date,
            ISNULL(NULLIF(LTRIM(RTRIM(d.Description)), N''), ISNULL(NULLIF(LTRIM(RTRIM(je.Description)), N''), N'قيد يومية')) AS Description,
            CASE
                WHEN ISNULL(d.Cur_ID, 1) <> 1 AND ISNULL(d.Foreign_Debit, 0) > 0
                    THEN CAST(d.Foreign_Debit AS DECIMAL(18,2))
                ELSE CAST(ISNULL(d.Debit, 0.00) AS DECIMAL(18,2))
            END AS Debit,
            CASE
                WHEN ISNULL(d.Cur_ID, 1) <> 1 AND ISNULL(d.Foreign_Credit, 0) > 0
                    THEN CAST(d.Foreign_Credit AS DECIMAL(18,2))
                ELSE CAST(ISNULL(d.Credit, 0.00) AS DECIMAL(18,2))
            END AS Credit,
            CASE
                WHEN ISNULL(je.Is_Posted, 0) = 1 THEN N'مرحّل'
                ELSE N'غير مرحّل (مسودة)'
            END AS Post_Status,
            ISNULL(d.Cur_ID, 1) AS Currency_ID,
            ISNULL(c.Cur_Name, N'ريال يمني') AS Currency_Name,
            ISNULL(je.Entry_Type, 1) AS Entry_Type
        FROM dbo.Journal_Details d
        INNER JOIN dbo.Journal_Entries je ON d.Journal_ID = je.Journal_ID
        LEFT JOIN dbo.Currencies c ON ISNULL(d.Cur_ID, 1) = c.Cur_ID
        WHERE LTRIM(RTRIM(d.Acc_ID)) = LTRIM(RTRIM(@AccID))
          AND je.Entry_Date < @EndDateExclusive
          AND (@CurrencyID IS NULL OR @CurrencyID = 0 OR ISNULL(d.Cur_ID, 1) = @CurrencyID)
    ),
    ActiveCurrencies AS (
        SELECT DISTINCT Currency_ID, Currency_Name FROM AllTransactions
    ),
    OpeningBalancesPerCurrency AS (
        SELECT
            ac.Currency_ID,
            ac.Currency_Name,
            ISNULL(SUM(t.Debit - t.Credit), 0.00) AS OpeningBalance
        FROM ActiveCurrencies ac
        LEFT JOIN AllTransactions t
            ON ac.Currency_ID = t.Currency_ID
           AND (t.Trans_Date < @StartDate OR t.Entry_Type = 0)
        GROUP BY ac.Currency_ID, ac.Currency_Name
    ),
    StatementCTE AS (
        SELECT
            0 AS Source_ID,
            @StartDate AS Trans_Date,
            N'الرصيد الإفتتاحي' AS Description,
            CASE WHEN OpeningBalance >= 0 THEN ABS(OpeningBalance) ELSE 0.00 END AS Debit,
            CASE WHEN OpeningBalance < 0  THEN ABS(OpeningBalance) ELSE 0.00 END AS Credit,
            N'' AS Post_Status,
            Currency_ID,
            Currency_Name,
            0 AS OrderSort
        FROM OpeningBalancesPerCurrency

        UNION ALL

        SELECT
            Source_ID,
            Trans_Date,
            Description,
            Debit,
            Credit,
            Post_Status,
            Currency_ID,
            Currency_Name,
            1 AS OrderSort
        FROM AllTransactions
        WHERE Trans_Date >= @StartDate
          AND Trans_Date < @EndDateExclusive
          AND Entry_Type <> 0
    )
    SELECT
        Source_ID,
        Trans_Date,
        Description,
        Debit,
        Credit,
        Post_Status,
        Currency_ID,
        Currency_Name,
        SUM(Debit - Credit) OVER (
            PARTITION BY Currency_ID
            ORDER BY OrderSort, Trans_Date, Source_ID
            ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
        ) AS Running_Balance
    FROM StatementCTE
    ORDER BY Currency_ID, OrderSort, Trans_Date, Source_ID;
END
GO
