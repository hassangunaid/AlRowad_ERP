
CREATE PROCEDURE dbo.sp_GetMarketerOperationsReport
(
    @FromDate          DATETIME      = NULL,
    @ToDate            DATETIME      = NULL,
    @DateReference     INT           = 1,    -- 1=تاريخ الحمولة/العملية، 2=تاريخ فاتورة المزارع
    @ReportMode        INT           = 1,    -- 1..5 السابقة | 6=كشف تحميل البوابير التفصيلي | 7=ملخص البوابير المضغوط | 8=خلاصة الأصناف ومتوسط تكلفة السلة
    @GroupByMode       INT           = 0,    -- 0=بدون، 1=المزارع، 2=الصنف والوحدة، 3=السائق والمركبة، 4=رقم الحمولة، 5=اليوم، 6=الشهر
    @SortByMode        INT           = 1,    -- 1=التاريخ تصاعدي، 2=التاريخ تنازلي، 3=الأعلى كمية، 4=الأعلى صافي قيمة، 5=الأعلى انحرافاً

    @FarmerFrom        NVARCHAR(100) = NULL,
    @FarmerTo          NVARCHAR(100) = NULL,
    @ItemID            INT           = NULL,
    @UnitID            INT           = NULL,
    @DriverFilter      NVARCHAR(240) = NULL,
    @StatusCode        NVARCHAR(40)  = NULL,
    @InvoiceStatus     INT           = 0,    -- 0=الكل، 1=مفوتر فقط، 2=غير مفوتر فقط
    @SourceType        INT           = 0,    -- 0=الكل، 1=منزّل من حمولة فقط، 2=إدخال مباشر فقط

    @ShipmentCodeFrom  NVARCHAR(60)  = NULL,
    @ShipmentCodeTo    NVARCHAR(60)  = NULL,
    @InvoiceCodeFrom   NVARCHAR(60)  = NULL,
    @InvoiceCodeTo     NVARCHAR(60)  = NULL,
    @QtyFrom           DECIMAL(18,2) = NULL,
    @QtyTo             DECIMAL(18,2) = NULL,
    @PriceFrom         DECIMAL(18,2) = NULL,
    @PriceTo           DECIMAL(18,2) = NULL,
    @VarianceFilter    INT           = 0,    -- 0=الكل، 1=ذات فارق فقط، 2=الفعلي أقل من التقديري، 3=الفعلي أعلى من التقديري
    @SearchText        NVARCHAR(300) = NULL,
    @PriceBasis        INT           = 0     -- 0=تلقائي (فعلي ثم تقديري)، 1=تقديري فقط، 2=فعلي فقط
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @FarmerFrom       = NULLIF(LTRIM(RTRIM(@FarmerFrom)), N'');
    SET @FarmerTo         = NULLIF(LTRIM(RTRIM(@FarmerTo)), N'');
    SET @DriverFilter     = NULLIF(LTRIM(RTRIM(@DriverFilter)), N'');
    SET @StatusCode       = NULLIF(LTRIM(RTRIM(@StatusCode)), N'');
    SET @ShipmentCodeFrom = NULLIF(LTRIM(RTRIM(@ShipmentCodeFrom)), N'');
    SET @ShipmentCodeTo   = NULLIF(LTRIM(RTRIM(@ShipmentCodeTo)), N'');
    SET @InvoiceCodeFrom  = NULLIF(LTRIM(RTRIM(@InvoiceCodeFrom)), N'');
    SET @InvoiceCodeTo    = NULLIF(LTRIM(RTRIM(@InvoiceCodeTo)), N'');
    SET @SearchText       = NULLIF(LTRIM(RTRIM(@SearchText)), N'');

    IF @ItemID <= 0 SET @ItemID = NULL;
    IF @UnitID <= 0 SET @UnitID = NULL;

    DECLARE @EffectiveGroupBy INT = CASE WHEN @ReportMode = 4 AND @GroupByMode = 0 THEN 1 ELSE @GroupByMode END;

    -- معامل التحويل المرجعي لكل صنف من Item_Units (السلة=2 مقابل نصف السلة=1)
    ;WITH ItemBasketFactor AS
    (
        SELECT
            Item_ID,
            MAX(CASE WHEN ISNULL(Conversion_Factor, 0) > 0 THEN Conversion_Factor ELSE CAST(1.0 AS DECIMAL(18,4)) END) AS Max_Factor
        FROM dbo.Item_Units
        GROUP BY Item_ID
    ),
    InvoiceLineStats AS
    (
        SELECT
            FD.Invoice_ID,
            COUNT(1) AS LineCnt,
            SUM(ABS(ISNULL(FD.Net_Amount, 0))) AS SumLineNet
        FROM dbo.Farmer_Invoices_Details FD
        INNER JOIN dbo.Farmer_Invoices_Header FH
            ON FH.Invoice_ID = FD.Invoice_ID
           AND ISNULL(FH.Is_Deleted, 0) = 0
        GROUP BY FD.Invoice_ID
    ),
    ShipmentSourced AS
    (
        SELECT
            SD.Detail_ID AS Line_Order_ID,
            CAST(SH.Receipt_Date AS DATETIME) AS Operation_Date,
            CAST(Inv.Invoice_Date AS DATETIME) AS Invoice_Date,
            SH.Shipment_ID,
            ISNULL(SH.Shipment_Code, N'') AS Shipment_Code,
            ISNULL(Inv.Invoice_ID, 0) AS Invoice_ID,
            ISNULL(Inv.Invoice_Code, N'') AS Invoice_Code,
            CAST(1 AS INT) AS Source_Type,
            N'حمولة / تقييم' AS Source_Type_Label,
            ISNULL(SH.Status_Code, N'ESTIMATED') AS Status_Code,
            ISNULL(SS.Status_Name_Ar, ISNULL(SH.Status_Code, N'')) AS Status_Name_Ar,
            CAST(CASE WHEN ISNULL(SD.Is_Invoiced_To_Farmer, 0) = 1 OR Inv.Invoice_ID IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS Is_Invoiced,
            ISNULL(SD.Farmer_ID, N'') AS Farmer_ID,
            ISNULL(S.Supp_Name, ISNULL(SD.Farmer_ID, N'')) AS Farmer_Name,
            ISNULL(SD.Item_ID, 0) AS Item_ID,
            ISNULL(I.Item_Name, CAST(SD.Item_ID AS NVARCHAR(50))) AS Item_Name,
            ISNULL(SD.Unit_ID, 0) AS Unit_ID,
            ISNULL(U.Unit_Name, CAST(SD.Unit_ID AS NVARCHAR(50))) AS Unit_Name,
            ISNULL(NULLIF(LTRIM(RTRIM(Inv.Driver_Name)), N''), ISNULL(SH.Driver_Name, N'')) AS Driver_Name,
            ISNULL(NULLIF(LTRIM(RTRIM(Inv.Vehicle_Number)), N''), ISNULL(SH.Vehicle_Number, N'')) AS Vehicle_Number,

            CAST(CASE
                    WHEN ISNULL(IU.Conversion_Factor, 0) > 0 THEN IU.Conversion_Factor
                    WHEN ISNULL(U.Conversion_Factor, 0) > 0  THEN U.Conversion_Factor
                    ELSE 1.0
                 END AS DECIMAL(18,4)) AS Line_Factor,
            CAST(CASE
                    WHEN ISNULL(IBF.Max_Factor, 0) > 1.0 THEN IBF.Max_Factor
                    WHEN ISNULL(U.Unit_Name, N'') LIKE N'%نص%' THEN 2.0
                    WHEN ISNULL(IU.Conversion_Factor, 0) > 0 THEN IU.Conversion_Factor
                    ELSE 1.0
                 END AS DECIMAL(18,4)) AS Ref_Basket_Factor,

            CAST(ISNULL(Inv.Quantity, ISNULL(SD.Quantity, 0)) AS DECIMAL(18,2)) AS Quantity,
            CAST(ISNULL(SD.Estimated_Discount, 0) AS DECIMAL(18,2)) AS Estimated_Discount,
            CAST(ISNULL(Inv.Count_Discount, ISNULL(SD.Discount_Numeric, 0)) AS DECIMAL(18,2)) AS Count_Discount,
            CAST(ISNULL(SD.Estimated_Price, 0) AS DECIMAL(18,4)) AS Estimated_Price,
            CAST(ISNULL(Inv.Actual_Price, ISNULL(SD.Actual_Price, 0)) AS DECIMAL(18,4)) AS Actual_Price,
            CAST(ISNULL(SD.Estimated_Total, 0) AS DECIMAL(18,4)) AS Raw_Estimated_Total,
            CAST(CASE WHEN ISNULL(Inv.Line_Gross_Amount, 0) > 0 THEN Inv.Line_Gross_Amount ELSE ISNULL(SD.Actual_Total, 0) END AS DECIMAL(18,4)) AS Raw_Actual_Total,

            CAST(ISNULL(Inv.Agency_Discount_Amount, ISNULL(SD.Agency_Discount_Amount, 0)) AS DECIMAL(18,2)) AS Agency_Discount_Amount,
            CAST(ISNULL(Inv.Zakat_Amount, ISNULL(SD.Zakat_Amount, 0)) AS DECIMAL(18,2)) AS Zakat_Amount,
            CAST(
                CASE
                    WHEN ISNULL(SD.Office_Discount_Amount, 0) > 0 THEN SD.Office_Discount_Amount
                    WHEN Inv.Invoice_ID IS NOT NULL AND ISNULL(Inv.Header_Office_Discount, 0) > 0 THEN
                        CASE
                            WHEN ISNULL(Inv.SumLineNet, 0) > 0 THEN ROUND(Inv.Header_Office_Discount * (ABS(ISNULL(Inv.Net_Amount, 0)) / Inv.SumLineNet), 2)
                            ELSE ROUND(Inv.Header_Office_Discount / NULLIF(Inv.LineCnt, 0), 2)
                        END
                    ELSE 0
                END AS DECIMAL(18,2)
            ) AS Office_Discount_Amount,
            CAST(
                CASE
                    WHEN Inv.Invoice_ID IS NOT NULL AND ISNULL(Inv.Header_Other_Discount, 0) > 0 THEN
                        CASE
                            WHEN ISNULL(Inv.SumLineNet, 0) > 0 THEN ROUND(Inv.Header_Other_Discount * (ABS(ISNULL(Inv.Net_Amount, 0)) / Inv.SumLineNet), 2)
                            ELSE ROUND(Inv.Header_Other_Discount / NULLIF(Inv.LineCnt, 0), 2)
                        END
                    ELSE 0
                END AS DECIMAL(18,2)
            ) AS Other_Discount_Amount,
            CAST(ISNULL(Inv.Extra_Expense, ISNULL(SD.Extra_Expense, 0)) AS DECIMAL(18,2)) AS Extra_Expense,
            CAST(ISNULL(Inv.Net_Amount, ISNULL(SD.Net_Amount, 0)) AS DECIMAL(18,2)) AS Raw_Net_Amount,

            LTRIM(RTRIM(CONCAT(
                ISNULL(NULLIF(LTRIM(RTRIM(SD.Notes)), N''), N''),
                CASE WHEN NULLIF(LTRIM(RTRIM(SD.Notes)), N'') IS NOT NULL AND NULLIF(LTRIM(RTRIM(Inv.Line_Notes)), N'') IS NOT NULL THEN N' | ' ELSE N'' END,
                ISNULL(NULLIF(LTRIM(RTRIM(Inv.Line_Notes)), N''), N''),
                CASE WHEN (NULLIF(LTRIM(RTRIM(SD.Notes)), N'') IS NOT NULL OR NULLIF(LTRIM(RTRIM(Inv.Line_Notes)), N'') IS NOT NULL)
                          AND NULLIF(LTRIM(RTRIM(SH.Notes)), N'') IS NOT NULL THEN N' | ' ELSE N'' END,
                ISNULL(NULLIF(LTRIM(RTRIM(SH.Notes)), N''), N'')
            ))) AS Notes,

            ISNULL(NULLIF(LTRIM(RTRIM(UC.Full_Name)), N''), ISNULL(UC.Username, N'')) AS Created_By_Name,
            ISNULL(Inv.Created_At, SH.Created_At) AS Created_At,
            ISNULL(Inv.Updated_At, SH.Updated_At) AS Updated_At
        FROM dbo.Shipment_Receipt_Details SD
        INNER JOIN dbo.Shipment_Receipt_Headers SH
            ON SH.Shipment_ID = SD.Shipment_ID
           AND ISNULL(SH.Is_Deleted, 0) = 0
        LEFT JOIN dbo.Shipment_Statuses SS ON SS.Status_Code = SH.Status_Code
        LEFT JOIN dbo.Suppliers S          ON S.Supp_ID = SD.Farmer_ID
        LEFT JOIN dbo.Items I              ON I.Item_ID = SD.Item_ID
        LEFT JOIN dbo.Units U              ON U.Unit_ID = SD.Unit_ID
        LEFT JOIN dbo.Item_Units IU        ON IU.Item_ID = SD.Item_ID AND IU.Unit_ID = SD.Unit_ID
        LEFT JOIN ItemBasketFactor IBF     ON IBF.Item_ID = SD.Item_ID
        LEFT JOIN dbo.Users UC             ON UC.User_ID = SH.Created_By
        OUTER APPLY
        (
            SELECT TOP 1
                FH.Invoice_ID, FH.Invoice_Code, FH.Invoice_Date, FH.Created_At, FH.Updated_At,
                ISNULL(FH.Office_Discount_Amount, 0) AS Header_Office_Discount,
                ISNULL(FH.Other_Discount_Amount, 0) AS Header_Other_Discount,
                FD.Quantity,
                ISNULL(FD.Count_Discount, ISNULL(FD.Discount_Numeric, 0)) AS Count_Discount,
                FD.Actual_Price, ISNULL(FD.Line_Gross_Amount, 0) AS Line_Gross_Amount,
                FD.Agency_Discount_Amount, FD.Zakat_Amount, FD.Extra_Expense,
                FD.Net_Amount, FD.Driver_Name, FD.Vehicle_Number, FD.Notes AS Line_Notes,
                ISNULL(LS.LineCnt, 1) AS LineCnt,
                ISNULL(LS.SumLineNet, 0) AS SumLineNet
            FROM dbo.Farmer_Invoices_Details FD
            INNER JOIN dbo.Farmer_Invoices_Header FH
                ON FH.Invoice_ID = FD.Invoice_ID AND ISNULL(FH.Is_Deleted, 0) = 0
            LEFT JOIN InvoiceLineStats LS ON LS.Invoice_ID = FH.Invoice_ID
            WHERE FD.Source_Shipment_Detail_ID = SD.Detail_ID
            ORDER BY FH.Invoice_ID DESC
        ) Inv
    ),
    DirectInvoices AS
    (
        SELECT
            FD.Detail_ID AS Line_Order_ID,
            CAST(FH.Invoice_Date AS DATETIME) AS Operation_Date,
            CAST(FH.Invoice_Date AS DATETIME) AS Invoice_Date,
            CAST(0 AS INT) AS Shipment_ID,
            N'' AS Shipment_Code,
            FH.Invoice_ID,
            ISNULL(FH.Invoice_Code, N'') AS Invoice_Code,
            CAST(2 AS INT) AS Source_Type,
            N'إدخال مباشر' AS Source_Type_Label,
            N'DIRECT_INVOICE' AS Status_Code,
            N'فاتورة مباشرة' AS Status_Name_Ar,
            CAST(1 AS BIT) AS Is_Invoiced,
            ISNULL(FH.Farmer_ID, N'') AS Farmer_ID,
            ISNULL(S.Supp_Name, ISNULL(FH.Farmer_ID, N'')) AS Farmer_Name,
            ISNULL(FD.Item_ID, 0) AS Item_ID,
            ISNULL(I.Item_Name, CAST(FD.Item_ID AS NVARCHAR(50))) AS Item_Name,
            ISNULL(FD.Unit_ID, 0) AS Unit_ID,
            ISNULL(U.Unit_Name, CAST(FD.Unit_ID AS NVARCHAR(50))) AS Unit_Name,
            ISNULL(FD.Driver_Name, N'') AS Driver_Name,
            ISNULL(FD.Vehicle_Number, N'') AS Vehicle_Number,

            CAST(CASE
                    WHEN ISNULL(IU.Conversion_Factor, 0) > 0 THEN IU.Conversion_Factor
                    WHEN ISNULL(U.Conversion_Factor, 0) > 0  THEN U.Conversion_Factor
                    ELSE 1.0
                 END AS DECIMAL(18,4)) AS Line_Factor,
            CAST(CASE
                    WHEN ISNULL(IBF.Max_Factor, 0) > 1.0 THEN IBF.Max_Factor
                    WHEN ISNULL(U.Unit_Name, N'') LIKE N'%نص%' THEN 2.0
                    WHEN ISNULL(IU.Conversion_Factor, 0) > 0 THEN IU.Conversion_Factor
                    ELSE 1.0
                 END AS DECIMAL(18,4)) AS Ref_Basket_Factor,

            CAST(ISNULL(FD.Quantity, 0) AS DECIMAL(18,2)) AS Quantity,
            CAST(0 AS DECIMAL(18,2)) AS Estimated_Discount,
            CAST(ISNULL(FD.Count_Discount, ISNULL(FD.Discount_Numeric, 0)) AS DECIMAL(18,2)) AS Count_Discount,
            CAST(0 AS DECIMAL(18,4)) AS Estimated_Price,
            CAST(ISNULL(FD.Actual_Price, 0) AS DECIMAL(18,4)) AS Actual_Price,
            CAST(0 AS DECIMAL(18,4)) AS Raw_Estimated_Total,
            CAST(ISNULL(FD.Line_Gross_Amount, 0) AS DECIMAL(18,4)) AS Raw_Actual_Total,

            CAST(ISNULL(FD.Agency_Discount_Amount, 0) AS DECIMAL(18,2)) AS Agency_Discount_Amount,
            CAST(ISNULL(FD.Zakat_Amount, 0) AS DECIMAL(18,2)) AS Zakat_Amount,
            CAST(
                CASE
                    WHEN ISNULL(FH.Office_Discount_Amount, 0) > 0 THEN
                        CASE
                            WHEN ISNULL(LS.SumLineNet, 0) > 0 THEN ROUND(FH.Office_Discount_Amount * (ABS(ISNULL(FD.Net_Amount, 0)) / LS.SumLineNet), 2)
                            ELSE ROUND(FH.Office_Discount_Amount / NULLIF(LS.LineCnt, 0), 2)
                        END
                    ELSE 0
                END AS DECIMAL(18,2)
            ) AS Office_Discount_Amount,
            CAST(
                CASE
                    WHEN ISNULL(FH.Other_Discount_Amount, 0) > 0 THEN
                        CASE
                            WHEN ISNULL(LS.SumLineNet, 0) > 0 THEN ROUND(FH.Other_Discount_Amount * (ABS(ISNULL(FD.Net_Amount, 0)) / LS.SumLineNet), 2)
                            ELSE ROUND(FH.Other_Discount_Amount / NULLIF(LS.LineCnt, 0), 2)
                        END
                    ELSE 0
                END AS DECIMAL(18,2)
            ) AS Other_Discount_Amount,
            CAST(ISNULL(FD.Extra_Expense, 0) AS DECIMAL(18,2)) AS Extra_Expense,
            CAST(ISNULL(FD.Net_Amount, 0) AS DECIMAL(18,2)) AS Raw_Net_Amount,

            LTRIM(RTRIM(CONCAT(
                ISNULL(NULLIF(LTRIM(RTRIM(FD.Notes)), N''), N''),
                CASE WHEN NULLIF(LTRIM(RTRIM(FD.Notes)), N'') IS NOT NULL AND NULLIF(LTRIM(RTRIM(FH.Notes)), N'') IS NOT NULL THEN N' | ' ELSE N'' END,
                ISNULL(NULLIF(LTRIM(RTRIM(FH.Notes)), N''), N'')
            ))) AS Notes,

            ISNULL(NULLIF(LTRIM(RTRIM(UC.Full_Name)), N''), ISNULL(UC.Username, N'')) AS Created_By_Name,
            FH.Created_At,
            FH.Updated_At
        FROM dbo.Farmer_Invoices_Details FD
        INNER JOIN dbo.Farmer_Invoices_Header FH
            ON FH.Invoice_ID = FD.Invoice_ID AND ISNULL(FH.Is_Deleted, 0) = 0
        LEFT JOIN InvoiceLineStats LS      ON LS.Invoice_ID = FH.Invoice_ID
        LEFT JOIN dbo.Suppliers S          ON S.Supp_ID = FH.Farmer_ID
        LEFT JOIN dbo.Items I              ON I.Item_ID = FD.Item_ID
        LEFT JOIN dbo.Units U              ON U.Unit_ID = FD.Unit_ID
        LEFT JOIN dbo.Item_Units IU        ON IU.Item_ID = FD.Item_ID AND IU.Unit_ID = FD.Unit_ID
        LEFT JOIN ItemBasketFactor IBF     ON IBF.Item_ID = FD.Item_ID
        LEFT JOIN dbo.Users UC             ON UC.User_ID = FH.Created_By
        WHERE ISNULL(FD.Source_Shipment_Detail_ID, 0) = 0
    ),
    UnifiedRaw AS
    (
        SELECT * FROM ShipmentSourced
        UNION ALL
        SELECT * FROM DirectInvoices
    ),
    Enriched AS
    (
        SELECT
            U.*,
            CAST(CASE WHEN (U.Quantity - U.Count_Discount) > 0 THEN (U.Quantity - U.Count_Discount) ELSE 0 END AS DECIMAL(18,2)) AS Net_Quantity,
            CAST(
                CASE
                    WHEN U.Raw_Estimated_Total > 0 THEN ROUND(U.Raw_Estimated_Total, 2)
                    ELSE ROUND((CASE WHEN (U.Quantity - U.Estimated_Discount) > 0 THEN (U.Quantity - U.Estimated_Discount) ELSE 0 END) * U.Estimated_Price, 2)
                END AS DECIMAL(18,2)
            ) AS Estimated_Total,
            CAST(
                CASE
                    WHEN U.Raw_Actual_Total > 0 THEN ROUND(U.Raw_Actual_Total, 2)
                    ELSE ROUND((CASE WHEN (U.Quantity - U.Count_Discount) > 0 THEN (U.Quantity - U.Count_Discount) ELSE 0 END) * U.Actual_Price, 2)
                END AS DECIMAL(18,2)
            ) AS Actual_Gross_Total,
            CAST(U.Agency_Discount_Amount + U.Zakat_Amount + U.Office_Discount_Amount + U.Other_Discount_Amount + U.Extra_Expense AS DECIMAL(18,2)) AS Total_All_Discounts,
            CAST(
                CASE
                    WHEN U.Raw_Net_Amount <> 0 THEN U.Raw_Net_Amount
                    WHEN U.Actual_Price > 0 OR U.Raw_Actual_Total > 0 THEN
                        (CASE WHEN U.Raw_Actual_Total > 0 THEN ROUND(U.Raw_Actual_Total, 2)
                              ELSE ROUND((CASE WHEN (U.Quantity - U.Count_Discount) > 0 THEN (U.Quantity - U.Count_Discount) ELSE 0 END) * U.Actual_Price, 2) END)
                        - (U.Agency_Discount_Amount + U.Zakat_Amount + U.Office_Discount_Amount + U.Other_Discount_Amount + U.Extra_Expense)
                    ELSE 0
                END AS DECIMAL(18,2)
            ) AS Net_Amount,
            CASE
                WHEN U.Source_Type = 2 THEN N'مفوتر (إدخال مباشر)'
                WHEN U.Is_Invoiced = 1 THEN N'مكتمل (مفوتر)'
                WHEN U.Status_Code = N'CANCELLED' THEN N'ملغى'
                WHEN U.Actual_Price > 0 OR U.Raw_Actual_Total > 0 OR U.Raw_Net_Amount > 0 OR U.Status_Code IN (N'EVALUATED', N'PARTIALLY_INVOICED')
                    THEN N'مقيّم بانتظار الفوترة'
                ELSE N'بانتظار التقييم الفعلي'
            END AS Pipeline_Stage,
            CASE
                WHEN U.Is_Invoiced = 1 OR U.Status_Code = N'CANCELLED' THEN 0
                ELSE DATEDIFF(DAY, CAST(U.Operation_Date AS DATE), CAST(GETDATE() AS DATE))
            END AS Pending_Days,
            CAST(U.Line_Factor / NULLIF(U.Ref_Basket_Factor, 0) AS DECIMAL(18,6)) AS Scale_To_Basket,
            CAST(CASE WHEN U.Line_Factor < U.Ref_Basket_Factor OR U.Unit_Name LIKE N'%نص%' THEN 1 ELSE 0 END AS BIT) AS Is_Half_Unit
        FROM UnifiedRaw U
    ),
    WithManifestCalc AS
    (
        SELECT
            E.*,
            CAST(CASE WHEN E.Source_Type = 1 AND (E.Actual_Price > 0 OR E.Actual_Gross_Total > 0) THEN E.Actual_Price - E.Estimated_Price ELSE 0 END AS DECIMAL(18,4)) AS Price_Variance,
            CAST(CASE WHEN E.Source_Type = 1 AND (E.Actual_Price > 0 OR E.Actual_Gross_Total > 0) THEN E.Actual_Gross_Total - E.Estimated_Total ELSE 0 END AS DECIMAL(18,2)) AS Value_Variance,
            CAST(CASE WHEN E.Source_Type = 1 AND (E.Actual_Price > 0 OR E.Actual_Gross_Total > 0) AND E.Estimated_Total > 0
                      THEN ROUND(((E.Actual_Gross_Total - E.Estimated_Total) / E.Estimated_Total) * 100.0, 2) ELSE 0 END AS DECIMAL(18,2)) AS Variance_Percent,

            -- تحويل الأنصاف إلى سلات وفق معامل التحويل في Item_Units
            CAST(CASE WHEN E.Is_Half_Unit = 1 THEN E.Quantity ELSE 0 END AS DECIMAL(18,2)) AS Half_Quantity,
            CAST(ROUND(E.Quantity * E.Scale_To_Basket, 2) AS DECIMAL(18,2)) AS Basket_Quantity,
            CAST(ROUND(
                (CASE
                    WHEN @PriceBasis = 1 THEN E.Estimated_Discount
                    WHEN @PriceBasis = 2 THEN E.Count_Discount
                    WHEN (E.Actual_Price > 0 OR E.Actual_Gross_Total > 0) THEN E.Count_Discount
                    ELSE E.Estimated_Discount
                 END) * E.Scale_To_Basket, 2) AS DECIMAL(18,2)) AS Basket_Discount,
            CAST(
                CASE
                    WHEN @PriceBasis = 1 THEN E.Estimated_Price
                    WHEN @PriceBasis = 2 THEN E.Actual_Price
                    WHEN (E.Actual_Price > 0 OR E.Actual_Gross_Total > 0) THEN E.Actual_Price
                    ELSE E.Estimated_Price
                END AS DECIMAL(18,4)) AS Basis_Raw_Price,
            CAST(
                CASE
                    WHEN @PriceBasis = 1 THEN E.Estimated_Total
                    WHEN @PriceBasis = 2 THEN E.Actual_Gross_Total
                    WHEN (E.Actual_Price > 0 OR E.Actual_Gross_Total > 0) THEN E.Actual_Gross_Total
                    ELSE E.Estimated_Total
                END AS DECIMAL(18,2)) AS Basis_Raw_Total
        FROM Enriched E
    ),
    WithBasketNet AS
    (
        SELECT
            W.*,
            CAST(CASE WHEN (W.Basket_Quantity - W.Basket_Discount) > 0 THEN (W.Basket_Quantity - W.Basket_Discount) ELSE 0 END AS DECIMAL(18,2)) AS Basket_Net_Quantity,
            CAST(
                CASE
                    WHEN (W.Basket_Quantity - W.Basket_Discount) <= 0 THEN 0
                    WHEN W.Basis_Raw_Total > 0 THEN ROUND(W.Basis_Raw_Total, 2)
                    ELSE ROUND((W.Basket_Quantity - W.Basket_Discount) * (W.Basis_Raw_Price / NULLIF(W.Scale_To_Basket, 0)), 2)
                END AS DECIMAL(18,2)) AS Manifest_Total
        FROM WithManifestCalc W
    ),
    Filtered AS
    (
        SELECT
            V.*,
            -- سعر السلة بدقة 4 خانات، مع 0 عند تصفير صافي الكمية
            CAST(
                CASE
                    WHEN V.Basket_Net_Quantity <= 0 THEN 0
                    WHEN V.Manifest_Total > 0 THEN ROUND(CAST(V.Manifest_Total AS DECIMAL(18,6)) / CAST(V.Basket_Net_Quantity AS DECIMAL(18,6)), 4)
                    WHEN V.Basis_Raw_Price > 0 THEN ROUND(CAST(V.Basis_Raw_Price AS DECIMAL(18,6)) / NULLIF(V.Scale_To_Basket, 0), 4)
                    ELSE 0
                END AS DECIMAL(18,4)) AS Basket_Unit_Price,
            -- كشف السعر الكسري (لفة): مثل 10000 ÷ 3 = 3333.3333 -> 1 | أما 11000 ÷ 4 = 2750 أو صافي الكمية 0 -> 0
            CAST(
                CASE
                    WHEN V.Basket_Net_Quantity > 0 AND V.Manifest_Total > 0
                         AND ABS(
                             (CAST(V.Manifest_Total AS DECIMAL(18,6)) / CAST(V.Basket_Net_Quantity AS DECIMAL(18,6)))
                             - ROUND(CAST(V.Manifest_Total AS DECIMAL(18,6)) / CAST(V.Basket_Net_Quantity AS DECIMAL(18,6)), 2)
                         ) >= 0.0005
                    THEN 1
                    ELSE 0
                END AS BIT) AS Is_Laffa,
            CASE @EffectiveGroupBy
                WHEN 1 THEN ISNULL(V.Farmer_ID, N'')
                WHEN 2 THEN CONCAT(CAST(V.Item_ID AS NVARCHAR(20)), N'-', CAST(V.Unit_ID AS NVARCHAR(20)))
                WHEN 3 THEN CONCAT(ISNULL(V.Driver_Name, N'غير محدد'), N'|', ISNULL(V.Vehicle_Number, N''))
                WHEN 4 THEN CASE WHEN V.Shipment_ID > 0 THEN V.Shipment_Code ELSE CONCAT(N'INV-', V.Invoice_Code) END
                WHEN 5 THEN CONVERT(NVARCHAR(10), V.Operation_Date, 111)
                WHEN 6 THEN CONVERT(NVARCHAR(7), V.Operation_Date, 111)
                ELSE N'ALL'
            END AS Group_Key,
            CASE @EffectiveGroupBy
                WHEN 1 THEN CONCAT(N'المزارع: ', V.Farmer_ID, N' - ', V.Farmer_Name)
                WHEN 2 THEN CONCAT(N'الصنف: ', V.Item_Name, N' (', V.Unit_Name, N')')
                WHEN 3 THEN CONCAT(N'السائق: ', ISNULL(NULLIF(V.Driver_Name, N''), N'غير محدد'),
                                   CASE WHEN NULLIF(V.Vehicle_Number, N'') IS NOT NULL THEN CONCAT(N' | المركبة: ', V.Vehicle_Number) ELSE N'' END)
                WHEN 4 THEN CASE
                                WHEN V.Shipment_ID > 0 THEN CONCAT(N'حمولة رقم: ', V.Shipment_Code, N' (', CONVERT(NVARCHAR(10), V.Operation_Date, 111), N') - ', V.Driver_Name)
                                ELSE CONCAT(N'فاتورة مباشرة رقم: ', V.Invoice_Code, N' (', CONVERT(NVARCHAR(10), V.Operation_Date, 111), N')')
                            END
                WHEN 5 THEN CONCAT(N'تاريخ اليوم: ', CONVERT(NVARCHAR(10), V.Operation_Date, 111))
                WHEN 6 THEN CONCAT(N'الشهر: ', CONVERT(NVARCHAR(7), V.Operation_Date, 111))
                ELSE N'كافة العمليات'
            END AS Group_Title
        FROM WithBasketNet V
        WHERE
            (
                (@ReportMode = 1)
                OR (@ReportMode = 2 AND V.Source_Type = 1)
                OR (@ReportMode = 3 AND V.Is_Invoiced = 1)
                OR (@ReportMode = 4)
                OR (@ReportMode = 5 AND V.Is_Invoiced = 0 AND V.Status_Code <> N'CANCELLED')
                OR (@ReportMode IN (6, 7, 8) AND V.Source_Type = 1 AND V.Status_Code <> N'CANCELLED')
            )
            AND (
                (@DateReference = 2 AND V.Invoice_Date IS NOT NULL
                    AND (@FromDate IS NULL OR CAST(V.Invoice_Date AS DATE) >= CAST(@FromDate AS DATE))
                    AND (@ToDate   IS NULL OR CAST(V.Invoice_Date AS DATE) <= CAST(@ToDate   AS DATE)))
                OR
                (@DateReference <> 2
                    AND (@FromDate IS NULL OR CAST(V.Operation_Date AS DATE) >= CAST(@FromDate AS DATE))
                    AND (@ToDate   IS NULL OR CAST(V.Operation_Date AS DATE) <= CAST(@ToDate   AS DATE)))
            )
            AND (@FarmerFrom IS NULL OR V.Farmer_ID >= @FarmerFrom)
            AND (@FarmerTo   IS NULL OR V.Farmer_ID <= @FarmerTo)
            AND (@ItemID IS NULL OR V.Item_ID = @ItemID)
            AND (@UnitID IS NULL OR V.Unit_ID = @UnitID)
            AND (@DriverFilter IS NULL OR V.Driver_Name LIKE N'%' + @DriverFilter + N'%' OR V.Vehicle_Number LIKE N'%' + @DriverFilter + N'%')
            AND (@StatusCode IS NULL OR V.Status_Code = @StatusCode)
            AND (@InvoiceStatus = 0 OR (@InvoiceStatus = 1 AND V.Is_Invoiced = 1) OR (@InvoiceStatus = 2 AND V.Is_Invoiced = 0))
            AND (@SourceType = 0 OR V.Source_Type = @SourceType)
            AND (@ShipmentCodeFrom IS NULL OR (V.Shipment_Code <> N'' AND V.Shipment_Code >= @ShipmentCodeFrom))
            AND (@ShipmentCodeTo   IS NULL OR (V.Shipment_Code <> N'' AND V.Shipment_Code <= @ShipmentCodeTo))
            AND (@InvoiceCodeFrom  IS NULL OR (V.Invoice_Code  <> N'' AND V.Invoice_Code  >= @InvoiceCodeFrom))
            AND (@InvoiceCodeTo    IS NULL OR (V.Invoice_Code  <> N'' AND V.Invoice_Code  <= @InvoiceCodeTo))
            AND (@QtyFrom   IS NULL OR V.Quantity     >= @QtyFrom)
            AND (@QtyTo     IS NULL OR V.Quantity     <= @QtyTo)
            AND (@PriceFrom IS NULL OR V.Actual_Price >= @PriceFrom)
            AND (@PriceTo   IS NULL OR V.Actual_Price <= @PriceTo)
            AND (@VarianceFilter = 0 OR (@VarianceFilter = 1 AND V.Value_Variance <> 0) OR (@VarianceFilter = 2 AND V.Value_Variance < 0) OR (@VarianceFilter = 3 AND V.Value_Variance > 0))
            AND (
                @SearchText IS NULL
                OR V.Notes LIKE N'%' + @SearchText + N'%'
                OR V.Shipment_Code LIKE N'%' + @SearchText + N'%'
                OR V.Invoice_Code LIKE N'%' + @SearchText + N'%'
                OR V.Farmer_Name LIKE N'%' + @SearchText + N'%'
                OR V.Item_Name LIKE N'%' + @SearchText + N'%'
                OR V.Driver_Name LIKE N'%' + @SearchText + N'%'
                OR V.Vehicle_Number LIKE N'%' + @SearchText + N'%'
            )
    )
    SELECT *
    INTO #FilteredMarketerOps
    FROM Filtered;

    -- =========================================================================
    -- النمط 6: كشف تحميل البوابير التفصيلي (Row_Kind=1 تفاصيل + Row_Kind=3 ملخص أصناف لكل بابور)
    -- والنمط 7: ملخص البوابير المضغوط (Row_Kind=3 فقط لكل بابور)
    -- =========================================================================
    IF @ReportMode IN (6, 7)
    BEGIN
        SELECT
            M.Row_Kind, M.Group_Key, M.Group_Title,
            M.Operation_Date, M.Invoice_Date, M.Shipment_ID, M.Shipment_Code, M.Invoice_ID, M.Invoice_Code,
            M.Source_Type, M.Source_Type_Label, M.Status_Code, M.Status_Name_Ar, M.Is_Invoiced, M.Pipeline_Stage, M.Pending_Days,
            M.Farmer_ID, M.Farmer_Name, M.Item_ID, M.Item_Name, M.Unit_ID, M.Unit_Name, M.Driver_Name, M.Vehicle_Number,
            M.Quantity, M.Estimated_Discount, M.Count_Discount, M.Net_Quantity,
            M.Estimated_Price, M.Actual_Price, M.Min_Actual_Price, M.Max_Actual_Price, M.Avg_Actual_Price,
            M.Price_Variance, M.Estimated_Total, M.Actual_Gross_Total, M.Value_Variance, M.Variance_Percent,
            M.Agency_Discount_Amount, M.Zakat_Amount, M.Office_Discount_Amount, M.Other_Discount_Amount, M.Extra_Expense, M.Total_All_Discounts, M.Net_Amount,
            M.Shipments_Count, M.Invoices_Count, M.Lines_Count, M.Notes, M.Created_By_Name, M.Created_At, M.Updated_At,
            M.Half_Quantity, M.Basket_Quantity, M.Basket_Discount, M.Basket_Net_Quantity, M.Basket_Unit_Price, M.Manifest_Total, M.Is_Laffa
        FROM
        (
            -- سطور التفاصيل (للنمط 6 فقط)
            SELECT
                CAST(1 AS INT) AS Row_Kind,
                CAST(F.Shipment_ID AS NVARCHAR(50)) AS Group_Key,
                CONCAT(N'البابور / ', ISNULL(NULLIF(F.Driver_Name, N''), N'غير محدد'),
                       CASE WHEN NULLIF(F.Vehicle_Number, N'') IS NOT NULL THEN CONCAT(N' (', F.Vehicle_Number, N')') ELSE N'' END,
                       N'  |  حمولة رقم: ', F.Shipment_Code,
                       N'  |  التاريخ: ', CONVERT(NVARCHAR(10), F.Operation_Date, 111)) AS Group_Title,
                F.Operation_Date, F.Invoice_Date, F.Shipment_ID, F.Shipment_Code, F.Invoice_ID, F.Invoice_Code,
                F.Source_Type, F.Source_Type_Label, F.Status_Code, F.Status_Name_Ar, F.Is_Invoiced, F.Pipeline_Stage, F.Pending_Days,
                F.Farmer_ID, F.Farmer_Name, F.Item_ID, F.Item_Name, F.Unit_ID, F.Unit_Name, F.Driver_Name, F.Vehicle_Number,
                F.Quantity, F.Estimated_Discount, F.Count_Discount, F.Net_Quantity,
                F.Estimated_Price, F.Actual_Price, F.Actual_Price AS Min_Actual_Price, F.Actual_Price AS Max_Actual_Price, F.Actual_Price AS Avg_Actual_Price,
                F.Price_Variance, F.Estimated_Total, F.Actual_Gross_Total, F.Value_Variance, F.Variance_Percent,
                F.Agency_Discount_Amount, F.Zakat_Amount, F.Office_Discount_Amount, F.Other_Discount_Amount, F.Extra_Expense, F.Total_All_Discounts, F.Net_Amount,
                CAST(1 AS INT) AS Shipments_Count, CASE WHEN F.Invoice_ID > 0 THEN 1 ELSE 0 END AS Invoices_Count, CAST(1 AS INT) AS Lines_Count,
                F.Notes, F.Created_By_Name, F.Created_At, F.Updated_At,
                F.Half_Quantity, F.Basket_Quantity, F.Basket_Discount, F.Basket_Net_Quantity, F.Basket_Unit_Price, F.Manifest_Total, F.Is_Laffa,
                F.Line_Order_ID
            FROM #FilteredMarketerOps F
            WHERE @ReportMode = 6

            UNION ALL

            -- سطور ملخص الأصناف لكل بابور (تظهر أسفل كل بابور في النمط 6، وتشكل جسم النمط 7)
            SELECT
                CAST(3 AS INT) AS Row_Kind,
                CAST(F.Shipment_ID AS NVARCHAR(50)) AS Group_Key,
                CONCAT(N'البابور / ', ISNULL(NULLIF(MAX(F.Driver_Name), N''), N'غير محدد'),
                       CASE WHEN NULLIF(MAX(F.Vehicle_Number), N'') IS NOT NULL THEN CONCAT(N' (', MAX(F.Vehicle_Number), N')') ELSE N'' END,
                       N'  |  حمولة رقم: ', MAX(F.Shipment_Code),
                       N'  |  التاريخ: ', CONVERT(NVARCHAR(10), MIN(F.Operation_Date), 111)) AS Group_Title,
                MIN(F.Operation_Date) AS Operation_Date, MAX(F.Invoice_Date) AS Invoice_Date,
                F.Shipment_ID, MAX(F.Shipment_Code) AS Shipment_Code, CAST(0 AS INT) AS Invoice_ID, N'' AS Invoice_Code,
                CAST(1 AS INT) AS Source_Type, N'ملخص بابور' AS Source_Type_Label, MAX(F.Status_Code) AS Status_Code, MAX(F.Status_Name_Ar) AS Status_Name_Ar,
                CAST(0 AS BIT) AS Is_Invoiced, N'' AS Pipeline_Stage, CAST(0 AS INT) AS Pending_Days,
                N'' AS Farmer_ID, CONCAT(N'إجمالي ', MAX(F.Item_Name)) AS Farmer_Name,
                F.Item_ID, MAX(F.Item_Name) AS Item_Name, CAST(0 AS INT) AS Unit_ID, N'' AS Unit_Name,
                MAX(F.Driver_Name) AS Driver_Name, MAX(F.Vehicle_Number) AS Vehicle_Number,
                CAST(SUM(F.Quantity) AS DECIMAL(18,2)), CAST(SUM(F.Estimated_Discount) AS DECIMAL(18,2)),
                CAST(SUM(F.Count_Discount) AS DECIMAL(18,2)), CAST(SUM(F.Net_Quantity) AS DECIMAL(18,2)),
                CAST(0 AS DECIMAL(18,4)), CAST(0 AS DECIMAL(18,4)), CAST(0 AS DECIMAL(18,4)), CAST(0 AS DECIMAL(18,4)), CAST(0 AS DECIMAL(18,4)),
                CAST(0 AS DECIMAL(18,4)), CAST(SUM(F.Estimated_Total) AS DECIMAL(18,2)), CAST(SUM(F.Actual_Gross_Total) AS DECIMAL(18,2)),
                CAST(SUM(F.Value_Variance) AS DECIMAL(18,2)), CAST(0 AS DECIMAL(18,2)),
                CAST(SUM(F.Agency_Discount_Amount) AS DECIMAL(18,2)), CAST(SUM(F.Zakat_Amount) AS DECIMAL(18,2)),
                CAST(SUM(F.Office_Discount_Amount) AS DECIMAL(18,2)), CAST(SUM(F.Other_Discount_Amount) AS DECIMAL(18,2)),
                CAST(SUM(F.Extra_Expense) AS DECIMAL(18,2)), CAST(SUM(F.Total_All_Discounts) AS DECIMAL(18,2)),
                CAST(SUM(F.Net_Amount) AS DECIMAL(18,2)),
                CAST(1 AS INT) AS Shipments_Count, COUNT(DISTINCT NULLIF(F.Invoice_ID, 0)) AS Invoices_Count, COUNT(1) AS Lines_Count,
                N'' AS Notes, N'' AS Created_By_Name, CAST(NULL AS DATETIME), CAST(NULL AS DATETIME),
                CAST(SUM(F.Half_Quantity) AS DECIMAL(18,2)) AS Half_Quantity,
                CAST(SUM(F.Basket_Quantity) AS DECIMAL(18,2)) AS Basket_Quantity,
                CAST(SUM(F.Basket_Discount) AS DECIMAL(18,2)) AS Basket_Discount,
                CAST(SUM(F.Basket_Net_Quantity) AS DECIMAL(18,2)) AS Basket_Net_Quantity,
                CAST(CASE WHEN SUM(F.Basket_Net_Quantity) > 0 THEN ROUND(SUM(F.Manifest_Total) / SUM(F.Basket_Net_Quantity), 2) ELSE 0 END AS DECIMAL(18,4)) AS Basket_Unit_Price,
                CAST(SUM(F.Manifest_Total) AS DECIMAL(18,2)) AS Manifest_Total,
                CAST(0 AS BIT) AS Is_Laffa,
                CAST(0 AS INT) AS Line_Order_ID
            FROM #FilteredMarketerOps F
            GROUP BY F.Shipment_ID, F.Item_ID
        ) M
        ORDER BY M.Operation_Date ASC, M.Shipment_ID ASC, M.Row_Kind ASC, M.Item_ID ASC, M.Line_Order_ID ASC;
    END
    -- =========================================================================
    -- النمط 8: خلاصة الأصناف ومتوسط تكلفة السلة عبر البوابير (نموذج.pdf ص 5-6)
    -- =========================================================================
    ELSE IF @ReportMode = 8
    BEGIN
        SELECT
            CAST(4 AS INT) AS Row_Kind,
            CAST(F.Item_ID AS NVARCHAR(50)) AS Group_Key,
            MAX(F.Item_Name) AS Group_Title,
            MIN(F.Operation_Date) AS Operation_Date,
            MAX(F.Invoice_Date) AS Invoice_Date,
            F.Shipment_ID,
            MAX(F.Shipment_Code) AS Shipment_Code,
            CAST(0 AS INT) AS Invoice_ID,
            N'' AS Invoice_Code,
            CAST(1 AS INT) AS Source_Type,
            N'خلاصة صنف' AS Source_Type_Label,
            MAX(F.Status_Code) AS Status_Code,
            MAX(F.Status_Name_Ar) AS Status_Name_Ar,
            CAST(0 AS BIT) AS Is_Invoiced,
            N'' AS Pipeline_Stage,
            CAST(0 AS INT) AS Pending_Days,
            N'' AS Farmer_ID,
            ISNULL(NULLIF(MAX(F.Driver_Name), N''), MAX(F.Shipment_Code)) AS Farmer_Name,
            F.Item_ID,
            MAX(F.Item_Name) AS Item_Name,
            CAST(0 AS INT) AS Unit_ID,
            N'سلة' AS Unit_Name,
            MAX(F.Driver_Name) AS Driver_Name,
            MAX(F.Vehicle_Number) AS Vehicle_Number,

            CAST(SUM(F.Quantity) AS DECIMAL(18,2)) AS Quantity,
            CAST(SUM(F.Estimated_Discount) AS DECIMAL(18,2)) AS Estimated_Discount,
            CAST(SUM(F.Count_Discount) AS DECIMAL(18,2)) AS Count_Discount,
            CAST(SUM(F.Net_Quantity) AS DECIMAL(18,2)) AS Net_Quantity,
            CAST(0 AS DECIMAL(18,4)) AS Estimated_Price,
            CAST(CASE WHEN SUM(F.Basket_Net_Quantity) > 0 THEN ROUND(SUM(F.Manifest_Total) / SUM(F.Basket_Net_Quantity), 2) ELSE 0 END AS DECIMAL(18,4)) AS Actual_Price,
            CAST(ISNULL(MIN(NULLIF(F.Basket_Unit_Price, 0)), 0) AS DECIMAL(18,4)) AS Min_Actual_Price,
            CAST(ISNULL(MAX(NULLIF(F.Basket_Unit_Price, 0)), 0) AS DECIMAL(18,4)) AS Max_Actual_Price,
            CAST(CASE WHEN SUM(F.Basket_Net_Quantity) > 0 THEN ROUND(SUM(F.Manifest_Total) / SUM(F.Basket_Net_Quantity), 2) ELSE 0 END AS DECIMAL(18,4)) AS Avg_Actual_Price,
            CAST(0 AS DECIMAL(18,4)) AS Price_Variance,
            CAST(SUM(F.Estimated_Total) AS DECIMAL(18,2)) AS Estimated_Total,
            CAST(SUM(F.Actual_Gross_Total) AS DECIMAL(18,2)) AS Actual_Gross_Total,
            CAST(SUM(F.Value_Variance) AS DECIMAL(18,2)) AS Value_Variance,
            CAST(0 AS DECIMAL(18,2)) AS Variance_Percent,
            CAST(SUM(F.Agency_Discount_Amount) AS DECIMAL(18,2)) AS Agency_Discount_Amount,
            CAST(SUM(F.Zakat_Amount) AS DECIMAL(18,2)) AS Zakat_Amount,
            CAST(SUM(F.Office_Discount_Amount) AS DECIMAL(18,2)) AS Office_Discount_Amount,
            CAST(SUM(F.Other_Discount_Amount) AS DECIMAL(18,2)) AS Other_Discount_Amount,
            CAST(SUM(F.Extra_Expense) AS DECIMAL(18,2)) AS Extra_Expense,
            CAST(SUM(F.Total_All_Discounts) AS DECIMAL(18,2)) AS Total_All_Discounts,
            CAST(SUM(F.Net_Amount) AS DECIMAL(18,2)) AS Net_Amount,
            CAST(1 AS INT) AS Shipments_Count,
            COUNT(DISTINCT NULLIF(F.Invoice_ID, 0)) AS Invoices_Count,
            COUNT(1) AS Lines_Count,
            N'' AS Notes,
            N'' AS Created_By_Name,
            CAST(NULL AS DATETIME) AS Created_At,
            CAST(NULL AS DATETIME) AS Updated_At,

            CAST(SUM(F.Half_Quantity) AS DECIMAL(18,2)) AS Half_Quantity,
            CAST(SUM(F.Basket_Quantity) AS DECIMAL(18,2)) AS Basket_Quantity,
            CAST(SUM(F.Basket_Discount) AS DECIMAL(18,2)) AS Basket_Discount,
            CAST(SUM(F.Basket_Net_Quantity) AS DECIMAL(18,2)) AS Basket_Net_Quantity,
            CAST(CASE WHEN SUM(F.Basket_Net_Quantity) > 0 THEN ROUND(SUM(F.Manifest_Total) / SUM(F.Basket_Net_Quantity), 2) ELSE 0 END AS DECIMAL(18,4)) AS Basket_Unit_Price,
            CAST(SUM(F.Manifest_Total) AS DECIMAL(18,2)) AS Manifest_Total,
            CAST(0 AS BIT) AS Is_Laffa
        FROM #FilteredMarketerOps F
        GROUP BY F.Item_ID, F.Shipment_ID
        ORDER BY F.Item_ID ASC, MIN(F.Operation_Date) ASC, F.Shipment_ID ASC;
    END
    -- =========================================================================
    -- النمط 4: التجميعي متعدد الأبعاد (كما هو)
    -- =========================================================================
    ELSE IF @ReportMode = 4
    BEGIN
        SELECT
            CAST(2 AS INT) AS Row_Kind, F.Group_Key, F.Group_Title,
            MIN(F.Operation_Date) AS Operation_Date, MAX(F.Invoice_Date) AS Invoice_Date,
            CAST(0 AS INT) AS Shipment_ID, CASE WHEN @EffectiveGroupBy = 4 THEN MAX(F.Shipment_Code) ELSE N'' END AS Shipment_Code,
            CAST(0 AS INT) AS Invoice_ID, N'' AS Invoice_Code, CAST(0 AS INT) AS Source_Type, N'تجميعي' AS Source_Type_Label,
            N'' AS Status_Code, N'' AS Status_Name_Ar, CAST(0 AS BIT) AS Is_Invoiced,
            CONCAT(N'حمولات: ', CAST(COUNT(DISTINCT NULLIF(F.Shipment_ID, 0)) AS NVARCHAR(20)), N' | فواتير: ', CAST(COUNT(DISTINCT NULLIF(F.Invoice_ID, 0)) AS NVARCHAR(20))) AS Pipeline_Stage,
            ISNULL(MAX(F.Pending_Days), 0) AS Pending_Days,
            CASE WHEN @EffectiveGroupBy = 1 THEN MAX(F.Farmer_ID) ELSE N'' END AS Farmer_ID,
            CASE WHEN @EffectiveGroupBy = 1 THEN MAX(F.Farmer_Name) ELSE F.Group_Title END AS Farmer_Name,
            CASE WHEN @EffectiveGroupBy = 2 THEN MAX(F.Item_ID) ELSE 0 END AS Item_ID,
            CASE WHEN @EffectiveGroupBy = 2 THEN MAX(F.Item_Name) ELSE N'' END AS Item_Name,
            CASE WHEN @EffectiveGroupBy = 2 THEN MAX(F.Unit_ID) ELSE 0 END AS Unit_ID,
            CASE WHEN @EffectiveGroupBy = 2 THEN MAX(F.Unit_Name) ELSE N'' END AS Unit_Name,
            CASE WHEN @EffectiveGroupBy = 3 THEN MAX(F.Driver_Name) ELSE N'' END AS Driver_Name,
            CASE WHEN @EffectiveGroupBy = 3 THEN MAX(F.Vehicle_Number) ELSE N'' END AS Vehicle_Number,
            CAST(SUM(F.Quantity) AS DECIMAL(18,2)) AS Quantity,
            CAST(SUM(F.Estimated_Discount) AS DECIMAL(18,2)) AS Estimated_Discount,
            CAST(SUM(F.Count_Discount) AS DECIMAL(18,2)) AS Count_Discount,
            CAST(SUM(F.Net_Quantity) AS DECIMAL(18,2)) AS Net_Quantity,
            CAST(ISNULL(AVG(NULLIF(F.Estimated_Price, 0)), 0) AS DECIMAL(18,4)) AS Estimated_Price,
            CAST(CASE WHEN SUM(F.Net_Quantity) > 0 THEN SUM(F.Actual_Gross_Total) / SUM(F.Net_Quantity) ELSE 0 END AS DECIMAL(18,4)) AS Actual_Price,
            CAST(ISNULL(MIN(NULLIF(F.Actual_Price, 0)), 0) AS DECIMAL(18,4)) AS Min_Actual_Price,
            CAST(ISNULL(MAX(NULLIF(F.Actual_Price, 0)), 0) AS DECIMAL(18,4)) AS Max_Actual_Price,
            CAST(CASE WHEN SUM(F.Net_Quantity) > 0 THEN SUM(F.Actual_Gross_Total) / SUM(F.Net_Quantity) ELSE 0 END AS DECIMAL(18,4)) AS Avg_Actual_Price,
            CAST(ISNULL(CASE WHEN SUM(F.Net_Quantity) > 0 THEN SUM(F.Actual_Gross_Total) / SUM(F.Net_Quantity) ELSE 0 END, 0) - ISNULL(AVG(NULLIF(F.Estimated_Price, 0)), 0) AS DECIMAL(18,4)) AS Price_Variance,
            CAST(SUM(F.Estimated_Total) AS DECIMAL(18,2)) AS Estimated_Total,
            CAST(SUM(F.Actual_Gross_Total) AS DECIMAL(18,2)) AS Actual_Gross_Total,
            CAST(SUM(F.Value_Variance) AS DECIMAL(18,2)) AS Value_Variance,
            CAST(CASE WHEN SUM(F.Estimated_Total) > 0 THEN ROUND((SUM(F.Value_Variance) / SUM(F.Estimated_Total)) * 100.0, 2) ELSE 0 END AS DECIMAL(18,2)) AS Variance_Percent,
            CAST(SUM(F.Agency_Discount_Amount) AS DECIMAL(18,2)) AS Agency_Discount_Amount,
            CAST(SUM(F.Zakat_Amount) AS DECIMAL(18,2)) AS Zakat_Amount,
            CAST(SUM(F.Office_Discount_Amount) AS DECIMAL(18,2)) AS Office_Discount_Amount,
            CAST(SUM(F.Other_Discount_Amount) AS DECIMAL(18,2)) AS Other_Discount_Amount,
            CAST(SUM(F.Extra_Expense) AS DECIMAL(18,2)) AS Extra_Expense,
            CAST(SUM(F.Total_All_Discounts) AS DECIMAL(18,2)) AS Total_All_Discounts,
            CAST(SUM(F.Net_Amount) AS DECIMAL(18,2)) AS Net_Amount,
            COUNT(DISTINCT NULLIF(F.Shipment_ID, 0)) AS Shipments_Count,
            COUNT(DISTINCT NULLIF(F.Invoice_ID, 0)) AS Invoices_Count,
            COUNT(1) AS Lines_Count,
            N'' AS Notes, N'' AS Created_By_Name, CAST(NULL AS DATETIME) AS Created_At, CAST(NULL AS DATETIME) AS Updated_At,
            CAST(SUM(F.Half_Quantity) AS DECIMAL(18,2)) AS Half_Quantity,
            CAST(SUM(F.Basket_Quantity) AS DECIMAL(18,2)) AS Basket_Quantity,
            CAST(SUM(F.Basket_Discount) AS DECIMAL(18,2)) AS Basket_Discount,
            CAST(SUM(F.Basket_Net_Quantity) AS DECIMAL(18,2)) AS Basket_Net_Quantity,
            CAST(CASE WHEN SUM(F.Basket_Net_Quantity) > 0 THEN ROUND(SUM(F.Manifest_Total) / SUM(F.Basket_Net_Quantity), 2) ELSE 0 END AS DECIMAL(18,4)) AS Basket_Unit_Price,
            CAST(SUM(F.Manifest_Total) AS DECIMAL(18,2)) AS Manifest_Total,
            CAST(0 AS BIT) AS Is_Laffa
        FROM #FilteredMarketerOps F
        GROUP BY F.Group_Key, F.Group_Title
        ORDER BY
            CASE WHEN @SortByMode = 3 THEN SUM(F.Quantity) END DESC,
            CASE WHEN @SortByMode = 4 THEN SUM(F.Net_Amount) END DESC,
            CASE WHEN @SortByMode = 5 THEN ABS(SUM(F.Value_Variance)) END DESC,
            CASE WHEN @SortByMode = 2 THEN MAX(F.Operation_Date) END DESC,
            CASE WHEN @SortByMode = 1 THEN MIN(F.Operation_Date) END ASC,
            F.Group_Key ASC;
    END
    -- =========================================================================
    -- الأنماط 1، 2، 3، 5 (كما هي)
    -- =========================================================================
    ELSE
    BEGIN
        SELECT
            CAST(1 AS INT) AS Row_Kind, F.Group_Key, F.Group_Title,
            F.Operation_Date, F.Invoice_Date, F.Shipment_ID, F.Shipment_Code, F.Invoice_ID, F.Invoice_Code,
            F.Source_Type, F.Source_Type_Label, F.Status_Code, F.Status_Name_Ar, F.Is_Invoiced, F.Pipeline_Stage, F.Pending_Days,
            F.Farmer_ID, F.Farmer_Name, F.Item_ID, F.Item_Name, F.Unit_ID, F.Unit_Name, F.Driver_Name, F.Vehicle_Number,
            F.Quantity, F.Estimated_Discount, F.Count_Discount, F.Net_Quantity,
            F.Estimated_Price, F.Actual_Price, F.Actual_Price AS Min_Actual_Price, F.Actual_Price AS Max_Actual_Price, F.Actual_Price AS Avg_Actual_Price,
            F.Price_Variance, F.Estimated_Total, F.Actual_Gross_Total, F.Value_Variance, F.Variance_Percent,
            F.Agency_Discount_Amount, F.Zakat_Amount, F.Office_Discount_Amount, F.Other_Discount_Amount, F.Extra_Expense, F.Total_All_Discounts, F.Net_Amount,
            CASE WHEN F.Shipment_ID > 0 THEN 1 ELSE 0 END AS Shipments_Count,
            CASE WHEN F.Invoice_ID  > 0 THEN 1 ELSE 0 END AS Invoices_Count,
            CAST(1 AS INT) AS Lines_Count,
            F.Notes, F.Created_By_Name, F.Created_At, F.Updated_At,
            F.Half_Quantity, F.Basket_Quantity, F.Basket_Discount, F.Basket_Net_Quantity, F.Basket_Unit_Price, F.Manifest_Total, F.Is_Laffa
        FROM #FilteredMarketerOps F
        ORDER BY
            CASE WHEN @EffectiveGroupBy <> 0 THEN F.Group_Key ELSE N'' END ASC,
            CASE WHEN @SortByMode = 3 THEN F.Quantity END DESC,
            CASE WHEN @SortByMode = 4 THEN F.Net_Amount END DESC,
            CASE WHEN @SortByMode = 5 THEN ABS(F.Value_Variance) END DESC,
            CASE WHEN @SortByMode = 2 THEN F.Operation_Date END DESC,
            CASE WHEN @SortByMode = 1 THEN F.Operation_Date END ASC,
            F.Shipment_ID ASC, F.Invoice_ID ASC, F.Line_Order_ID ASC;
    END

    DROP TABLE #FilteredMarketerOps;
END
GO
