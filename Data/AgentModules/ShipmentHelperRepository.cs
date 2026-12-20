using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data
{
    public class ShipmentHelperRepository
    {
        public const int MinReasonLength = 10;

        #region الاستعلامات (جلب الحمولات النشطة أو المؤرشفة + تفاصيل السطور)

        public async Task<List<ShipmentHelperSummaryDto>> GetShipmentsAsync(bool archivedOnly, string searchText = "")
        {
            string cleanSearch = searchText?.Trim() ?? string.Empty;

            string sql = $@"
                SELECT
                    H.{SystemConstants.Columns.Shipment_ID},
                    H.{SystemConstants.Columns.Shipment_Code},
                    H.{SystemConstants.Columns.Receipt_Date},
                    ISNULL(H.{SystemConstants.Columns.Driver_Name}, N'') AS Driver_Name,
                    ISNULL(H.{SystemConstants.Columns.Vehicle_Number}, N'') AS Vehicle_Number,
                    ISNULL(H.Status_Code, N'ESTIMATED') AS Status_Code,
                    ISNULL(ST.Status_Name_Ar, ISNULL(H.Status_Code, N'ESTIMATED')) AS Status_Name_Ar,
                    ISNULL(H.{SystemConstants.Columns.Total_Estimated_Value}, 0) AS Total_Estimated_Value,
                    ISNULL(H.{SystemConstants.Columns.Total_Actual_Value}, 0) AS Total_Actual_Value,
                    ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) AS Is_Deleted,
                    H.RowVersion,
                    ISNULL(UU.Full_Name, ISNULL(UU.Username, ISNULL(UC.Full_Name, ISNULL(UC.Username, N'')))) AS Updated_By_Name,
                    ISNULL(H.{SystemConstants.AuditFields.UpdatedAt}, H.{SystemConstants.AuditFields.CreatedAt}) AS Updated_At,
                    ISNULL(Agg.TotalLines, 0) AS Total_Lines,
                    ISNULL(Agg.EvaluatedLines, 0) AS Evaluated_Lines,
                    ISNULL(Agg.InvoicedLines, 0) AS Invoiced_Lines,
                    ISNULL(Aud.Notes, N'') AS Last_Audit_Note
                FROM {SystemConstants.Tables.Shipment_Receipt_Headers} H
                LEFT JOIN dbo.Shipment_Statuses ST ON H.Status_Code = ST.Status_Code
                LEFT JOIN dbo.Users UC ON H.{SystemConstants.AuditFields.CreatedBy} = UC.User_ID
                LEFT JOIN dbo.Users UU ON H.{SystemConstants.AuditFields.UpdatedBy} = UU.User_ID
                OUTER APPLY (
                    SELECT
                        COUNT(1) AS TotalLines,
                        SUM(CASE WHEN ISNULL(D.Is_Invoiced_To_Farmer, 0) = 1 THEN 1 ELSE 0 END) AS InvoicedLines,
                        SUM(CASE WHEN ISNULL(D.Actual_Price, 0) > 0
                                   OR ISNULL(D.Actual_Total, 0) > 0
                                   OR ISNULL(D.Net_Amount, 0) > 0
                                   OR ISNULL(D.Agency_Discount_Amount, 0) > 0
                                   OR ISNULL(D.Zakat_Amount, 0) > 0
                                   OR ISNULL(D.Discount_Numeric, 0) > 0
                                   OR ISNULL(D.Extra_Expense, 0) > 0
                                 THEN 1 ELSE 0 END) AS EvaluatedLines
                    FROM {SystemConstants.Tables.Shipment_Receipt_Details} D
                    WHERE D.{SystemConstants.Columns.Shipment_ID} = H.{SystemConstants.Columns.Shipment_ID}
                ) Agg
                OUTER APPLY (
                    SELECT TOP 1 L.Notes
                    FROM dbo.System_Audit_Log L
                    WHERE L.Table_Name = @TableName
                      AND L.Record_ID = CAST(H.{SystemConstants.Columns.Shipment_ID} AS NVARCHAR(200))
                    ORDER BY L.Log_ID DESC
                ) Aud
                WHERE ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) = @IsDeleted
                  AND (@Search = N''
                       OR H.{SystemConstants.Columns.Shipment_Code} LIKE @SearchLike
                       OR H.{SystemConstants.Columns.Driver_Name} LIKE @SearchLike
                       OR ISNULL(H.{SystemConstants.Columns.Vehicle_Number}, N'') LIKE @SearchLike)
                ORDER BY H.{SystemConstants.Columns.Shipment_ID} DESC";

            DataTable dt = await DatabaseHelper.GetTableAsync(sql, new[]
            {
                new SqlParameter("@TableName", SqlDbType.NVarChar, 200) { Value = SystemConstants.Tables.Shipment_Receipt_Headers },
                new SqlParameter("@IsDeleted", SqlDbType.Bit) { Value = archivedOnly },
                new SqlParameter("@Search", SqlDbType.NVarChar, 200) { Value = cleanSearch },
                new SqlParameter("@SearchLike", SqlDbType.NVarChar, 210) { Value = $"%{cleanSearch}%" }
            });

            var list = new List<ShipmentHelperSummaryDto>();
            if (dt == null) return list;

            foreach (DataRow r in dt.Rows)
            {
                list.Add(new ShipmentHelperSummaryDto
                {
                    Shipment_ID = Convert.ToInt32(r["Shipment_ID"]),
                    Shipment_Code = r["Shipment_Code"]?.ToString()?.Trim() ?? string.Empty,
                    Receipt_Date = r["Receipt_Date"] != DBNull.Value ? Convert.ToDateTime(r["Receipt_Date"]) : DateTime.Today,
                    Driver_Name = r["Driver_Name"]?.ToString()?.Trim() ?? string.Empty,
                    Vehicle_Number = r["Vehicle_Number"]?.ToString()?.Trim() ?? string.Empty,
                    Status_Code = r["Status_Code"]?.ToString()?.Trim() ?? "ESTIMATED",
                    Status_Name_Ar = r["Status_Name_Ar"]?.ToString()?.Trim() ?? string.Empty,
                    Total_Estimated_Value = r["Total_Estimated_Value"] != DBNull.Value ? Convert.ToDecimal(r["Total_Estimated_Value"]) : 0m,
                    Total_Actual_Value = r["Total_Actual_Value"] != DBNull.Value ? Convert.ToDecimal(r["Total_Actual_Value"]) : 0m,
                    Total_Lines = r["Total_Lines"] != DBNull.Value ? Convert.ToInt32(r["Total_Lines"]) : 0,
                    Evaluated_Lines = r["Evaluated_Lines"] != DBNull.Value ? Convert.ToInt32(r["Evaluated_Lines"]) : 0,
                    Invoiced_Lines = r["Invoiced_Lines"] != DBNull.Value ? Convert.ToInt32(r["Invoiced_Lines"]) : 0,
                    Is_Deleted = r["Is_Deleted"] != DBNull.Value && Convert.ToBoolean(r["Is_Deleted"]),
                    RowVersion = r["RowVersion"] != DBNull.Value ? (byte[])r["RowVersion"] : null,
                    Updated_By_Name = r["Updated_By_Name"]?.ToString()?.Trim() ?? string.Empty,
                    Updated_At = r["Updated_At"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(r["Updated_At"]) : null,
                    Last_Audit_Note = r["Last_Audit_Note"]?.ToString()?.Trim() ?? string.Empty
                });
            }

            return list;
        }

        public async Task<List<ShipmentHelperLineDto>> GetShipmentLinesAsync(int shipmentId, SqlTransaction trans = null)
        {
            var list = new List<ShipmentHelperLineDto>();
            if (shipmentId <= 0) return list;

            string sql = $@"
                SELECT
                    D.Detail_ID,
                    ISNULL(S.Supp_Name, D.{SystemConstants.Columns.Farmer_ID}) AS Farmer_Name,
                    ISNULL(I.Item_Name, CAST(D.{SystemConstants.Columns.Item_ID} AS NVARCHAR(50))) AS Item_Name,
                    ISNULL(U.Unit_Name, CAST(D.{SystemConstants.Columns.Unit_ID} AS NVARCHAR(50))) AS Unit_Name,
                    ISNULL(D.{SystemConstants.Columns.Quantity}, 0) AS Quantity,
                    ISNULL(D.{SystemConstants.Columns.Estimated_Discount}, 0) AS Estimated_Discount,
                    ISNULL(D.{SystemConstants.Columns.Estimated_Price}, 0) AS Estimated_Price,
                    ISNULL(D.Estimated_Total, 0) AS Estimated_Total,
                    ISNULL(D.Actual_Price, 0) AS Actual_Price,
                    ISNULL(D.Discount_Numeric, 0) AS Discount_Numeric,
                    ISNULL(D.Agency_Discount_Amount, 0) AS Agency_Discount_Amount,
                    ISNULL(D.Zakat_Amount, 0) AS Zakat_Amount,
                    ISNULL(D.Net_Amount, 0) AS Net_Amount,
                    ISNULL(D.Is_Invoiced_To_Farmer, 0) AS Is_Invoiced_To_Farmer,
                    ISNULL(D.{SystemConstants.Columns.Notes}, N'') AS Notes
                FROM {SystemConstants.Tables.Shipment_Receipt_Details} D
                LEFT JOIN {SystemConstants.Tables.Suppliers} S ON D.{SystemConstants.Columns.Farmer_ID} = S.Supp_ID
                LEFT JOIN {SystemConstants.Tables.Items} I ON D.{SystemConstants.Columns.Item_ID} = I.Item_ID
                LEFT JOIN {SystemConstants.Tables.Units} U ON D.{SystemConstants.Columns.Unit_ID} = U.Unit_ID
                WHERE D.{SystemConstants.Columns.Shipment_ID} = @ShipmentID
                ORDER BY D.Detail_ID ASC";

            DataTable dt = await DatabaseHelper.GetTableAsync(sql, new[]
            {
                new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId }
            }, trans);

            if (dt == null) return list;

            foreach (DataRow r in dt.Rows)
            {
                bool isInvoiced = r["Is_Invoiced_To_Farmer"] != DBNull.Value && Convert.ToBoolean(r["Is_Invoiced_To_Farmer"]);
                decimal actualPrice = r["Actual_Price"] != DBNull.Value ? Convert.ToDecimal(r["Actual_Price"]) : 0m;

                list.Add(new ShipmentHelperLineDto
                {
                    Detail_ID = Convert.ToInt32(r["Detail_ID"]),
                    Farmer_Name = r["Farmer_Name"]?.ToString()?.Trim() ?? string.Empty,
                    Item_Name = r["Item_Name"]?.ToString()?.Trim() ?? string.Empty,
                    Unit_Name = r["Unit_Name"]?.ToString()?.Trim() ?? string.Empty,
                    Quantity = Convert.ToDecimal(r["Quantity"]),
                    Estimated_Discount = Convert.ToDecimal(r["Estimated_Discount"]),
                    Estimated_Price = Convert.ToDecimal(r["Estimated_Price"]),
                    Estimated_Total = Convert.ToDecimal(r["Estimated_Total"]),
                    Actual_Price = actualPrice,
                    Discount_Numeric = Convert.ToDecimal(r["Discount_Numeric"]),
                    Agency_Discount_Amount = Convert.ToDecimal(r["Agency_Discount_Amount"]),
                    Zakat_Amount = Convert.ToDecimal(r["Zakat_Amount"]),
                    Net_Amount = Convert.ToDecimal(r["Net_Amount"]),
                    Is_Invoiced_To_Farmer = isInvoiced,
                    Invoice_Status_Text = isInvoiced ? "مفوتر" : (actualPrice > 0m ? "مُقيّم" : "تقديري"),
                    Notes = r["Notes"]?.ToString()?.Trim() ?? string.Empty
                });
            }

            return list;
        }

        #endregion

        #region العمليات الرقابية الثلاث (الإلغاء/الأرشفة، فك التقييم، الاستعادة) — ACID + Lock + Audit

        /// <summary>
        /// 1. إلغاء / أرشفة حمولة تقديرية فقط (غير مُقيّمة نهائياً وغير مفوترة)
        /// </summary>
        public async Task<ShipmentHelperActionResult> CancelShipmentAsync(ShipmentHelperActionRequest req)
        {
            var preCheck = ValidateActionRequest(req);
            if (!preCheck.Success) return preCheck;

            string tableName = SystemConstants.Tables.Shipment_Receipt_Headers;
            string recordKey = req.ShipmentId.ToString();

            var lockRes = await RecordLockService.AcquireLockAsync(
                tableName, recordKey, req.UserId, req.UserName, req.FormInstanceId);

            if (!lockRes.IsAcquired)
                return ShipmentHelperActionResult.Fail(lockRes.Message);

            string failureReason = null;
            string successMessage = null;

            try
            {
                bool committed = await DatabaseHelper.ExecuteTransactionAsync(async (trans) =>
                {
                    try
                    {
                        var live = await ReadLiveShipmentForActionAsync(req.ShipmentId, trans);
                        if (!live.Exists)
                            throw new InvalidOperationException("لم يتم العثور على الحمولة المحددة.");
                        if (live.IsDeleted)
                            throw new InvalidOperationException("هذه الحمولة ملغاة/مؤرشفة مسبقاً.");
                        if (!AreRowVersionsEqual(req.ExpectedRowVersion, live.RowVersion))
                            throw new InvalidOperationException("تضارب تزامن: تم تعديل هذه الحمولة من شاشة أخرى أثناء استعراضك لها. يرجى الضغط على «تحديث» أولاً.");

                        if (live.InvoicedLines > 0 || live.ActiveInvoiceLinks > 0 ||
                            string.Equals(live.StatusCode, "INVOICED", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(live.StatusCode, "PARTIALLY_INVOICED", StringComparison.OrdinalIgnoreCase))
                        {
                            throw new InvalidOperationException(
                                "حظر رقابي: لا يمكن إلغاء هذه الحمولة لوجود سطور مُنزّلة في فواتير شراء مزارعين.");
                        }

                        if (live.EvaluatedLines > 0 || live.TotalActualValue > 0m ||
                            !string.Equals(live.StatusCode, "ESTIMATED", StringComparison.OrdinalIgnoreCase))
                        {
                            throw new InvalidOperationException(
                                "حظر رقابي: هذه الحمولة خضعت للتقييم الفعلي (كلياً أو جزئياً) ولا يجوز إلغاؤها مباشرة.\nاستخدم خيار «فك التقييم الفعلي» أولاً.");
                        }

                        var linesSnapshot = await GetShipmentLinesAsync(req.ShipmentId, trans);
                        string oldSnapshot = BuildAuditSnapshot(live, linesSnapshot);

                        string updateSql = $@"
                            UPDATE {SystemConstants.Tables.Shipment_Receipt_Headers}
                            SET {SystemConstants.Columns.Is_Deleted} = 1,
                                Status_Code = N'CANCELLED',
                                {SystemConstants.AuditFields.UpdatedBy} = @UserId,
                                {SystemConstants.AuditFields.UpdatedAt} = GETDATE()
                            WHERE {SystemConstants.Columns.Shipment_ID} = @ShipmentID
                              AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                              AND RowVersion = @OldRowVersion";

                        int affected = await DatabaseHelper.ExecuteNonQueryAsync(updateSql, new[]
                        {
                            new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = req.ShipmentId },
                            new SqlParameter("@UserId", SqlDbType.Int) { Value = req.UserId > 0 ? (object)req.UserId : DBNull.Value },
                            new SqlParameter("@OldRowVersion", SqlDbType.Timestamp) { Value = live.RowVersion ?? (object)DBNull.Value }
                        }, trans);

                        if (affected == 0)
                            throw new InvalidOperationException("تضارب تزامن أثناء تنفيذ الإلغاء؛ يرجى تحديث القائمة والمحاولة مجدداً.");

                        await WriteAuditLogInTransactionAsync(
                            recordId: recordKey,
                            actionType: "ARCHIVE_CANCEL",
                            userId: req.UserId,
                            oldValues: oldSnapshot,
                            newValues: $"Is_Deleted=1 | Status_Code=CANCELLED | Shipment_Code={live.ShipmentCode}",
                            notes: $"إلغاء وأرشفة حمولة تقديرية عبر المحرك المساعد — السبب: {req.Reason.Trim()}",
                            trans: trans);

                        await RecordLockService.ReleaseLockInTransactionAsync(tableName, recordKey, req.FormInstanceId, trans);
                        successMessage = $"تم إلغاء وأرشفة الحمولة رقم [{live.ShipmentCode}] بنجاح وتوثيقها في سجل التدقيق.\nيمكن استعادتها في أي وقت من تبويب الأرشيف.";
                    }
                    catch (Exception ex)
                    {
                        failureReason = ex.Message;
                        throw;
                    }
                });

                if (committed && string.IsNullOrEmpty(failureReason))
                    return ShipmentHelperActionResult.Ok(successMessage);

                return ShipmentHelperActionResult.Fail(failureReason ?? "تعذّر إتمام عملية الإلغاء.");
            }
            catch (Exception ex)
            {
                return ShipmentHelperActionResult.Fail(failureReason ?? ex.Message);
            }
            finally
            {
                await RecordLockService.ReleaseLockAsync(tableName, recordKey, req.FormInstanceId);
            }
        }

        /// <summary>
        /// 2. فك التقييم الفعلي لحمولة غير مفوترة وتصفير حقول التقييم مع حفظ لقطة التقييم القديمة في سجل التدقيق
        /// </summary>
        public async Task<ShipmentHelperActionResult> ResetEvaluationAsync(ShipmentHelperActionRequest req)
        {
            var preCheck = ValidateActionRequest(req);
            if (!preCheck.Success) return preCheck;

            string tableName = SystemConstants.Tables.Shipment_Receipt_Headers;
            string recordKey = req.ShipmentId.ToString();

            var lockRes = await RecordLockService.AcquireLockAsync(
                tableName, recordKey, req.UserId, req.UserName, req.FormInstanceId);

            if (!lockRes.IsAcquired)
                return ShipmentHelperActionResult.Fail(lockRes.Message);

            string failureReason = null;
            string successMessage = null;

            try
            {
                bool committed = await DatabaseHelper.ExecuteTransactionAsync(async (trans) =>
                {
                    try
                    {
                        var live = await ReadLiveShipmentForActionAsync(req.ShipmentId, trans);
                        if (!live.Exists)
                            throw new InvalidOperationException("لم يتم العثور على الحمولة المحددة.");
                        if (live.IsDeleted)
                            throw new InvalidOperationException("هذه الحمولة ملغاة في الأرشيف؛ قم باستعادتها أولاً إن لزم الأمر.");
                        if (!AreRowVersionsEqual(req.ExpectedRowVersion, live.RowVersion))
                            throw new InvalidOperationException("تضارب تزامن: تم تعديل هذه الحمولة من شاشة أخرى أثناء استعراضك لها. يرجى الضغط على «تحديث» أولاً.");

                        if (live.InvoicedLines > 0 || live.ActiveInvoiceLinks > 0 ||
                            string.Equals(live.StatusCode, "INVOICED", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(live.StatusCode, "PARTIALLY_INVOICED", StringComparison.OrdinalIgnoreCase))
                        {
                            throw new InvalidOperationException(
                                "حظر رقابي: لا يمكن فك التقييم الفعلي لهذه الحمولة لأن بعض أو كل سطورها مُنزّلة في فواتير شراء مزارعين.\nيجب عكس فواتير المزارعين المرتبطة أولاً.");
                        }

                        if (live.EvaluatedLines == 0 && live.TotalActualValue <= 0m &&
                            string.Equals(live.StatusCode, "ESTIMATED", StringComparison.OrdinalIgnoreCase))
                        {
                            throw new InvalidOperationException("هذه الحمولة تقديرية بالفعل ولا يوجد عليها تقييم فعلي لفكّه.");
                        }

                        var linesSnapshot = await GetShipmentLinesAsync(req.ShipmentId, trans);
                        string oldSnapshot = BuildAuditSnapshot(live, linesSnapshot);

                        // تصفير حقول التقييم الفعلي فقط دون المساس ببيانات التقدير الأولي
                        string resetDetailsSql = $@"
                            UPDATE {SystemConstants.Tables.Shipment_Receipt_Details}
                            SET Actual_Price = 0,
                                Actual_Total = 0,
                                Discount_Numeric = 0,
                                Agency_Discount_Amount = 0,
                                Zakat_Amount = 0,
                                Extra_Expense = 0,
                                Net_Amount = 0
                            WHERE {SystemConstants.Columns.Shipment_ID} = @ShipmentID
                              AND ISNULL(Is_Invoiced_To_Farmer, 0) = 0";

                        await DatabaseHelper.ExecuteNonQueryAsync(resetDetailsSql, new[]
                        {
                            new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = req.ShipmentId }
                        }, trans);

                        string resetHeaderSql = $@"
                            UPDATE {SystemConstants.Tables.Shipment_Receipt_Headers}
                            SET {SystemConstants.Columns.Total_Actual_Value} = 0,
                                Status_Code = N'ESTIMATED',
                                {SystemConstants.AuditFields.UpdatedBy} = @UserId,
                                {SystemConstants.AuditFields.UpdatedAt} = GETDATE()
                            WHERE {SystemConstants.Columns.Shipment_ID} = @ShipmentID
                              AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                              AND RowVersion = @OldRowVersion";

                        int affected = await DatabaseHelper.ExecuteNonQueryAsync(resetHeaderSql, new[]
                        {
                            new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = req.ShipmentId },
                            new SqlParameter("@UserId", SqlDbType.Int) { Value = req.UserId > 0 ? (object)req.UserId : DBNull.Value },
                            new SqlParameter("@OldRowVersion", SqlDbType.Timestamp) { Value = live.RowVersion ?? (object)DBNull.Value }
                        }, trans);

                        if (affected == 0)
                            throw new InvalidOperationException("تضارب تزامن أثناء فك التقييم الفعلي؛ يرجى التحديث والمحاولة مجدداً.");

                        await WriteAuditLogInTransactionAsync(
                            recordId: recordKey,
                            actionType: "RESET_EVALUATION",
                            userId: req.UserId,
                            oldValues: oldSnapshot,
                            newValues: $"Status_Code=ESTIMATED | Total_Actual_Value=0.00 | ResetLines={linesSnapshot.Count}",
                            notes: $"فك التقييم الفعلي وإعادة الحمولة إلى تقديري عبر المحرك المساعد — السبب: {req.Reason.Trim()}",
                            trans: trans);

                        await RecordLockService.ReleaseLockInTransactionAsync(tableName, recordKey, req.FormInstanceId, trans);
                        successMessage = $"تم فك التقييم الفعلي للحمولة رقم [{live.ShipmentCode}] وإعادتها إلى حالة «تقديري (ESTIMATED)» مع حفظ لقطة التقييم السابقة في سجل التدقيق.";
                    }
                    catch (Exception ex)
                    {
                        failureReason = ex.Message;
                        throw;
                    }
                });

                if (committed && string.IsNullOrEmpty(failureReason))
                    return ShipmentHelperActionResult.Ok(successMessage);

                return ShipmentHelperActionResult.Fail(failureReason ?? "تعذّر إتمام عملية فك التقييم.");
            }
            catch (Exception ex)
            {
                return ShipmentHelperActionResult.Fail(failureReason ?? ex.Message);
            }
            finally
            {
                await RecordLockService.ReleaseLockAsync(tableName, recordKey, req.FormInstanceId);
            }
        }

        /// <summary>
        /// 3. استعادة حمولة ملغاة من الأرشيف مع فحص عدم تعارض رقم المستند وإعادة ضبط الحالة الدقيقة
        /// </summary>
        public async Task<ShipmentHelperActionResult> RestoreCancelledShipmentAsync(ShipmentHelperActionRequest req)
        {
            var preCheck = ValidateActionRequest(req);
            if (!preCheck.Success) return preCheck;

            string tableName = SystemConstants.Tables.Shipment_Receipt_Headers;
            string recordKey = req.ShipmentId.ToString();

            var lockRes = await RecordLockService.AcquireLockAsync(
                tableName, recordKey, req.UserId, req.UserName, req.FormInstanceId);

            if (!lockRes.IsAcquired)
                return ShipmentHelperActionResult.Fail(lockRes.Message);

            string failureReason = null;
            string successMessage = null;

            try
            {
                bool committed = await DatabaseHelper.ExecuteTransactionAsync(async (trans) =>
                {
                    try
                    {
                        var live = await ReadLiveShipmentForActionAsync(req.ShipmentId, trans);
                        if (!live.Exists)
                            throw new InvalidOperationException("لم يتم العثور على الحمولة المحددة.");
                        if (!live.IsDeleted)
                            throw new InvalidOperationException("هذه الحمولة نشطة بالفعل وليست في الأرشيف.");
                        if (!AreRowVersionsEqual(req.ExpectedRowVersion, live.RowVersion))
                            throw new InvalidOperationException("تضارب تزامن: تم تعديل حالة هذه الحمولة من شاشة أخرى. يرجى الضغط على «تحديث» أولاً.");

                        // التحقق من عدم وجود حمولة نشطة أخرى بنفس Shipment_Code لمنع الازدواجية
                        object dupCodeObj = await DatabaseHelper.ExecuteScalarAsync($@"
                            SELECT COUNT(1)
                            FROM {SystemConstants.Tables.Shipment_Receipt_Headers} WITH (UPDLOCK, HOLDLOCK)
                            WHERE LTRIM(RTRIM({SystemConstants.Columns.Shipment_Code})) = @Code
                              AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 0
                              AND {SystemConstants.Columns.Shipment_ID} <> @ShipmentID",
                            new[]
                            {
                                new SqlParameter("@Code", SqlDbType.NVarChar, 60) { Value = live.ShipmentCode },
                                new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = req.ShipmentId }
                            }, trans);

                        if (dupCodeObj != null && dupCodeObj != DBNull.Value && Convert.ToInt32(dupCodeObj) > 0)
                        {
                            throw new InvalidOperationException(
                                $"تعذّرت الاستعادة: يوجد بالفعل حمولة نشطة حالياً برقم المستند [{live.ShipmentCode}].");
                        }

                        string restoredStatus;
                        if (live.TotalLines > 0 && live.EvaluatedLines == live.TotalLines)
                            restoredStatus = "EVALUATED";
                        else if (live.EvaluatedLines > 0)
                            restoredStatus = "UNDER_EVALUATION";
                        else
                            restoredStatus = "ESTIMATED";

                        string restoreSql = $@"
                            UPDATE {SystemConstants.Tables.Shipment_Receipt_Headers}
                            SET {SystemConstants.Columns.Is_Deleted} = 0,
                                Status_Code = @RestoredStatus,
                                {SystemConstants.AuditFields.UpdatedBy} = @UserId,
                                {SystemConstants.AuditFields.UpdatedAt} = GETDATE()
                            WHERE {SystemConstants.Columns.Shipment_ID} = @ShipmentID
                              AND ISNULL({SystemConstants.Columns.Is_Deleted}, 0) = 1
                              AND RowVersion = @OldRowVersion";

                        int affected = await DatabaseHelper.ExecuteNonQueryAsync(restoreSql, new[]
                        {
                            new SqlParameter("@RestoredStatus", SqlDbType.NVarChar, 40) { Value = restoredStatus },
                            new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = req.ShipmentId },
                            new SqlParameter("@UserId", SqlDbType.Int) { Value = req.UserId > 0 ? (object)req.UserId : DBNull.Value },
                            new SqlParameter("@OldRowVersion", SqlDbType.Timestamp) { Value = live.RowVersion ?? (object)DBNull.Value }
                        }, trans);

                        if (affected == 0)
                            throw new InvalidOperationException("تضارب تزامن أثناء الاستعادة؛ يرجى التحديث والمحاولة مجدداً.");

                        await WriteAuditLogInTransactionAsync(
                            recordId: recordKey,
                            actionType: "RESTORE_SHIPMENT",
                            userId: req.UserId,
                            oldValues: $"Is_Deleted=1 | Status_Code={live.StatusCode} | Shipment_Code={live.ShipmentCode}",
                            newValues: $"Is_Deleted=0 | Status_Code={restoredStatus} | Shipment_Code={live.ShipmentCode}",
                            notes: $"استعادة حمولة ملغاة من الأرشيف عبر المحرك المساعد — السبب: {req.Reason.Trim()}",
                            trans: trans);

                        await RecordLockService.ReleaseLockInTransactionAsync(tableName, recordKey, req.FormInstanceId, trans);
                        successMessage = $"تمت استعادة الحمولة رقم [{live.ShipmentCode}] بنجاح بحالة ({restoredStatus}) وتوثيقها في سجل التدقيق.";
                    }
                    catch (Exception ex)
                    {
                        failureReason = ex.Message;
                        throw;
                    }
                });

                if (committed && string.IsNullOrEmpty(failureReason))
                    return ShipmentHelperActionResult.Ok(successMessage);

                return ShipmentHelperActionResult.Fail(failureReason ?? "تعذّر إتمام عملية الاستعادة.");
            }
            catch (Exception ex)
            {
                return ShipmentHelperActionResult.Fail(failureReason ?? ex.Message);
            }
            finally
            {
                await RecordLockService.ReleaseLockAsync(tableName, recordKey, req.FormInstanceId);
            }
        }

        #endregion

        #region الدوال المساعدة الداخلية (القراءة الذرية، التزامن، والتدقيق)

        private sealed class LiveShipmentState
        {
            public bool Exists { get; set; }
            public int ShipmentId { get; set; }
            public string ShipmentCode { get; set; }
            public string DriverName { get; set; }
            public string StatusCode { get; set; }
            public bool IsDeleted { get; set; }
            public decimal TotalEstimatedValue { get; set; }
            public decimal TotalActualValue { get; set; }
            public int TotalLines { get; set; }
            public int EvaluatedLines { get; set; }
            public int InvoicedLines { get; set; }
            public int ActiveInvoiceLinks { get; set; }
            public byte[] RowVersion { get; set; }
        }

        private async Task<LiveShipmentState> ReadLiveShipmentForActionAsync(int shipmentId, SqlTransaction trans)
        {
            string sql = $@"
                SELECT
                    H.{SystemConstants.Columns.Shipment_ID},
                    ISNULL(H.{SystemConstants.Columns.Shipment_Code}, N'') AS Shipment_Code,
                    ISNULL(H.{SystemConstants.Columns.Driver_Name}, N'') AS Driver_Name,
                    ISNULL(H.Status_Code, N'ESTIMATED') AS Status_Code,
                    ISNULL(H.{SystemConstants.Columns.Is_Deleted}, 0) AS Is_Deleted,
                    ISNULL(H.{SystemConstants.Columns.Total_Estimated_Value}, 0) AS Total_Estimated_Value,
                    ISNULL(H.{SystemConstants.Columns.Total_Actual_Value}, 0) AS Total_Actual_Value,
                    H.RowVersion,
                    (SELECT COUNT(1)
                     FROM {SystemConstants.Tables.Shipment_Receipt_Details} D
                     WHERE D.{SystemConstants.Columns.Shipment_ID} = H.{SystemConstants.Columns.Shipment_ID}) AS TotalLines,
                    (SELECT COUNT(1)
                     FROM {SystemConstants.Tables.Shipment_Receipt_Details} D
                     WHERE D.{SystemConstants.Columns.Shipment_ID} = H.{SystemConstants.Columns.Shipment_ID}
                       AND ISNULL(D.Is_Invoiced_To_Farmer, 0) = 1) AS InvoicedLines,
                    (SELECT COUNT(1)
                     FROM dbo.Farmer_Invoices_Details FID
                     INNER JOIN {SystemConstants.Tables.Shipment_Receipt_Details} SRD
                             ON FID.Source_Shipment_Detail_ID = SRD.Detail_ID
                     INNER JOIN dbo.Farmer_Invoices_Header FIH
                             ON FID.Invoice_ID = FIH.Invoice_ID
                     WHERE SRD.{SystemConstants.Columns.Shipment_ID} = H.{SystemConstants.Columns.Shipment_ID}
                       AND ISNULL(FIH.Is_Deleted, 0) = 0) AS ActiveInvoiceLinks,
                    (SELECT COUNT(1)
                     FROM {SystemConstants.Tables.Shipment_Receipt_Details} D
                     WHERE D.{SystemConstants.Columns.Shipment_ID} = H.{SystemConstants.Columns.Shipment_ID}
                       AND (ISNULL(D.Actual_Price, 0) > 0
                         OR ISNULL(D.Actual_Total, 0) > 0
                         OR ISNULL(D.Net_Amount, 0) > 0
                         OR ISNULL(D.Agency_Discount_Amount, 0) > 0
                         OR ISNULL(D.Zakat_Amount, 0) > 0
                         OR ISNULL(D.Discount_Numeric, 0) > 0
                         OR ISNULL(D.Extra_Expense, 0) > 0)) AS EvaluatedLines
                FROM {SystemConstants.Tables.Shipment_Receipt_Headers} H WITH (UPDLOCK, HOLDLOCK)
                WHERE H.{SystemConstants.Columns.Shipment_ID} = @ShipmentID";

            DataTable dt = await DatabaseHelper.GetTableAsync(sql, new[]
            {
                new SqlParameter("@ShipmentID", SqlDbType.Int) { Value = shipmentId }
            }, trans);

            if (dt == null || dt.Rows.Count == 0)
                return new LiveShipmentState { Exists = false };

            DataRow r = dt.Rows[0];
            return new LiveShipmentState
            {
                Exists = true,
                ShipmentId = Convert.ToInt32(r["Shipment_ID"]),
                ShipmentCode = r["Shipment_Code"]?.ToString()?.Trim() ?? string.Empty,
                DriverName = r["Driver_Name"]?.ToString()?.Trim() ?? string.Empty,
                StatusCode = r["Status_Code"]?.ToString()?.Trim() ?? "ESTIMATED",
                IsDeleted = Convert.ToBoolean(r["Is_Deleted"]),
                TotalEstimatedValue = Convert.ToDecimal(r["Total_Estimated_Value"]),
                TotalActualValue = Convert.ToDecimal(r["Total_Actual_Value"]),
                TotalLines = Convert.ToInt32(r["TotalLines"]),
                EvaluatedLines = Convert.ToInt32(r["EvaluatedLines"]),
                InvoicedLines = Convert.ToInt32(r["InvoicedLines"]),
                ActiveInvoiceLinks = Convert.ToInt32(r["ActiveInvoiceLinks"]),
                RowVersion = r["RowVersion"] != DBNull.Value ? (byte[])r["RowVersion"] : null
            };
        }

        private static ShipmentHelperActionResult ValidateActionRequest(ShipmentHelperActionRequest req)
        {
            if (req == null || req.ShipmentId <= 0)
                return ShipmentHelperActionResult.Fail("يرجى تحديد حمولة صالحة من القائمة أولاً.");

            string reason = req.Reason?.Trim() ?? string.Empty;
            if (reason.Length < MinReasonLength)
                return ShipmentHelperActionResult.Fail($"يرجى كتابة سبب واضح وموثّق للإجراء (لا يقل عن {MinReasonLength} أحرف).");

            if (reason.Length > 400)
                return ShipmentHelperActionResult.Fail("نص السبب يتجاوز الحد الأقصى المسموح (400 حرف).");

            return ShipmentHelperActionResult.Ok(string.Empty);
        }

        private static bool AreRowVersionsEqual(byte[] expected, byte[] live)
        {
            if (expected == null) return true;
            if (live == null || expected.Length != live.Length) return false;

            for (int i = 0; i < expected.Length; i++)
            {
                if (expected[i] != live[i]) return false;
            }
            return true;
        }

        private static string BuildAuditSnapshot(LiveShipmentState h, List<ShipmentHelperLineDto> lines)
        {
            var sb = new StringBuilder();
            sb.Append($"حمولة: {h.ShipmentCode} (#{h.ShipmentId}) | السائق: {h.DriverName} | ");
            sb.Append($"الحالة: {h.StatusCode} | تقديري: {h.TotalEstimatedValue:N2} | فعلي: {h.TotalActualValue:N2}");

            if (lines != null && lines.Count > 0)
            {
                sb.Append($" || السطور({lines.Count}): ");
                for (int i = 0; i < lines.Count; i++)
                {
                    var l = lines[i];
                    if (i > 0) sb.Append(" ; ");
                    sb.Append($"[#{l.Detail_ID}: {l.Farmer_Name}/{l.Item_Name}|كمية={l.Quantity:N2}|تقديري={l.Estimated_Price:N2}|فعلي={l.Actual_Price:N2}|خصم={l.Discount_Numeric:N2}|وكالة={l.Agency_Discount_Amount:N2}|زكاة={l.Zakat_Amount:N2}|صافي={l.Net_Amount:N2}]");
                }
            }

            return sb.ToString();
        }

        private async Task WriteAuditLogInTransactionAsync(
            string recordId,
            string actionType,
            int userId,
            string oldValues,
            string newValues,
            string notes,
            SqlTransaction trans)
        {
            string sql = @"
                INSERT INTO dbo.System_Audit_Log
                (Table_Name, Record_ID, Action_Type, User_ID, Action_Timestamp, Old_Values, New_Values, Notes)
                VALUES
                (@TableName, @RecordID, @ActionType, @UserId, GETDATE(), @OldValues, @NewValues, @Notes)";

            await DatabaseHelper.ExecuteNonQueryAsync(sql, new[]
            {
                new SqlParameter("@TableName", SqlDbType.NVarChar, 200) { Value = SystemConstants.Tables.Shipment_Receipt_Headers },
                new SqlParameter("@RecordID", SqlDbType.NVarChar, 200) { Value = recordId },
                new SqlParameter("@ActionType", SqlDbType.NVarChar, 40) { Value = actionType },
                new SqlParameter("@UserId", SqlDbType.Int) { Value = userId > 0 ? userId : 1 },
                new SqlParameter("@OldValues", SqlDbType.NVarChar, -1) { Value = string.IsNullOrWhiteSpace(oldValues) ? (object)DBNull.Value : oldValues },
                new SqlParameter("@NewValues", SqlDbType.NVarChar, -1) { Value = string.IsNullOrWhiteSpace(newValues) ? (object)DBNull.Value : newValues },
                new SqlParameter("@Notes", SqlDbType.NVarChar, 500) { Value = string.IsNullOrWhiteSpace(notes) ? (object)DBNull.Value : notes }
            }, trans);
        }

        #endregion
    }
}
