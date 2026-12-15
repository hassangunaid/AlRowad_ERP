using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace AlRowad_ERP.Core
{
    public sealed class RecordLockResult
    {
        public bool IsAcquired { get; set; }
        public bool IsLockedByOther { get; set; }
        public bool IsSameUserOtherWindow { get; set; }
        public int LockedByUserId { get; set; }
        public string LockedByUserName { get; set; } = string.Empty;
        public string MachineName { get; set; } = string.Empty;
        public DateTime? LockedAt { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public static class RecordLockService
    {
        public const int DefaultLeaseMinutes = 5;

        /// <summary>
        /// محاولة حجز قفل حصري ذري على سجل محدد لصالح نافذة محددة.
        /// يمنع التداخل بين مستخدمين مختلفين أو بين نافذتين مفتوحتين لنفس المستخدم.
        /// </summary>
        public static async Task<RecordLockResult> AcquireLockAsync(
            string tableName,
            string recordId,
            int userId,
            string userName,
            string formInstanceId,
            int leaseMinutes = DefaultLeaseMinutes)
        {
            if (string.IsNullOrWhiteSpace(tableName) || string.IsNullOrWhiteSpace(recordId))
                return new RecordLockResult { IsAcquired = true };

            string cleanTable = tableName.Trim();
            string cleanRecordId = recordId.Trim();
            string cleanUser = string.IsNullOrWhiteSpace(userName) ? "مستخدم" : userName.Trim();
            string machine = Environment.MachineName;

            using (SqlConnection conn = await DatabaseHelper.GetConnectionAsync())
            {
                if (conn.State != ConnectionState.Open)
                    await conn.OpenAsync();

                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. تنظيف أي قفل منتهي الصلاحية لنفس السجل
                        using (var cmdCleanup = new SqlCommand(
                            "DELETE FROM dbo.System_Record_Locks WHERE Table_Name = @Table AND Record_ID = @RecordID AND Expires_At <= GETDATE()",
                            conn, trans))
                        {
                            cmdCleanup.Parameters.AddWithValue("@Table", cleanTable);
                            cmdCleanup.Parameters.AddWithValue("@RecordID", cleanRecordId);
                            await cmdCleanup.ExecuteNonQueryAsync();
                        }

                        // 2. فحص ذري بـ UPDLOCK/HOLDLOCK لمنع حجز متزامن في نفس اللحظة
                        string existingFormId = null;
                        int existingUserId = 0;
                        string existingUserName = string.Empty;
                        string existingMachine = string.Empty;
                        DateTime? existingLockedAt = null;

                        using (var cmdCheck = new SqlCommand(@"
                            SELECT Locked_By_User_ID, Locked_By_User_Name, Machine_Name, Form_Instance_ID, Locked_At
                            FROM dbo.System_Record_Locks WITH (UPDLOCK, HOLDLOCK)
                            WHERE Table_Name = @Table AND Record_ID = @RecordID",
                            conn, trans))
                        {
                            cmdCheck.Parameters.AddWithValue("@Table", cleanTable);
                            cmdCheck.Parameters.AddWithValue("@RecordID", cleanRecordId);

                            using (var reader = await cmdCheck.ExecuteReaderAsync())
                            {
                                if (await reader.ReadAsync())
                                {
                                    existingUserId = reader["Locked_By_User_ID"] != DBNull.Value ? Convert.ToInt32(reader["Locked_By_User_ID"]) : 0;
                                    existingUserName = reader["Locked_By_User_Name"]?.ToString() ?? string.Empty;
                                    existingMachine = reader["Machine_Name"]?.ToString() ?? string.Empty;
                                    existingFormId = reader["Form_Instance_ID"]?.ToString() ?? string.Empty;
                                    existingLockedAt = reader["Locked_At"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["Locked_At"]) : null;
                                }
                            }
                        }

                        if (!string.IsNullOrEmpty(existingFormId))
                        {
                            if (string.Equals(existingFormId, formInstanceId, StringComparison.OrdinalIgnoreCase))
                            {
                                // تجديد القفل لنفس النافذة
                                using (var cmdRenew = new SqlCommand(@"
                                    UPDATE dbo.System_Record_Locks
                                    SET Expires_At = DATEADD(MINUTE, @LeaseMinutes, GETDATE())
                                    WHERE Table_Name = @Table AND Record_ID = @RecordID AND Form_Instance_ID = @FormID",
                                    conn, trans))
                                {
                                    cmdRenew.Parameters.AddWithValue("@LeaseMinutes", leaseMinutes);
                                    cmdRenew.Parameters.AddWithValue("@Table", cleanTable);
                                    cmdRenew.Parameters.AddWithValue("@RecordID", cleanRecordId);
                                    cmdRenew.Parameters.AddWithValue("@FormID", formInstanceId);
                                    await cmdRenew.ExecuteNonQueryAsync();
                                }

                                trans.Commit();
                                return new RecordLockResult { IsAcquired = true };
                            }

                            trans.Commit();
                            return BuildLockedByOtherResult(existingUserId, existingUserName, existingMachine, existingLockedAt, userId, machine);
                        }

                        // 3. تسجيل القفل الجديد
                        using (var cmdInsert = new SqlCommand(@"
                            INSERT INTO dbo.System_Record_Locks
                                (Table_Name, Record_ID, Locked_By_User_ID, Locked_By_User_Name, Machine_Name, Form_Instance_ID, Locked_At, Expires_At)
                            VALUES
                                (@Table, @RecordID, @UserID, @UserName, @Machine, @FormID, GETDATE(), DATEADD(MINUTE, @LeaseMinutes, GETDATE()))",
                            conn, trans))
                        {
                            cmdInsert.Parameters.AddWithValue("@Table", cleanTable);
                            cmdInsert.Parameters.AddWithValue("@RecordID", cleanRecordId);
                            cmdInsert.Parameters.AddWithValue("@UserID", userId);
                            cmdInsert.Parameters.AddWithValue("@UserName", cleanUser);
                            cmdInsert.Parameters.AddWithValue("@Machine", machine);
                            cmdInsert.Parameters.AddWithValue("@FormID", formInstanceId);
                            cmdInsert.Parameters.AddWithValue("@LeaseMinutes", leaseMinutes);
                            await cmdInsert.ExecuteNonQueryAsync();
                        }

                        trans.Commit();
                        return new RecordLockResult { IsAcquired = true };
                    }
                    catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
                    {
                        trans.Rollback();
                        return new RecordLockResult
                        {
                            IsAcquired = false,
                            IsLockedByOther = true,
                            Message = "السجل قيد التعديل حالياً من قِبل نافذة أو مستخدم آخر. يرجى المحاولة بعد قليل."
                        };
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// فحص هل السجل مقفول حالياً من قِبل نافذة أو مستخدم آخر (بدون حجز قفل).
        /// </summary>
        public static async Task<RecordLockResult> CheckActiveLockAsync(
            string tableName,
            string recordId,
            int currentUserId,
            string formInstanceId)
        {
            if (string.IsNullOrWhiteSpace(tableName) || string.IsNullOrWhiteSpace(recordId))
                return new RecordLockResult { IsAcquired = true, IsLockedByOther = false };

            string sql = @"
                SELECT Locked_By_User_ID, Locked_By_User_Name, Machine_Name, Form_Instance_ID, Locked_At
                FROM dbo.System_Record_Locks
                WHERE Table_Name = @Table
                  AND Record_ID = @RecordID
                  AND Expires_At > GETDATE()";

            DataTable dt = await DatabaseHelper.GetTableAsync(sql, new[]
            {
                new SqlParameter("@Table", tableName.Trim()),
                new SqlParameter("@RecordID", recordId.Trim())
            });

            if (dt == null || dt.Rows.Count == 0)
                return new RecordLockResult { IsAcquired = true, IsLockedByOther = false };

            DataRow row = dt.Rows[0];
            string existingFormId = row["Form_Instance_ID"]?.ToString() ?? string.Empty;

            if (string.Equals(existingFormId, formInstanceId, StringComparison.OrdinalIgnoreCase))
                return new RecordLockResult { IsAcquired = true, IsLockedByOther = false };

            int lockedUserId = row["Locked_By_User_ID"] != DBNull.Value ? Convert.ToInt32(row["Locked_By_User_ID"]) : 0;
            string lockedUserName = row["Locked_By_User_Name"]?.ToString() ?? string.Empty;
            string lockedMachine = row["Machine_Name"]?.ToString() ?? string.Empty;
            DateTime? lockedAt = row["Locked_At"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["Locked_At"]) : null;

            return BuildLockedByOtherResult(lockedUserId, lockedUserName, lockedMachine, lockedAt, currentUserId, Environment.MachineName);
        }

        /// <summary>
        /// تجديد صلاحية القفل تلقائياً (Heartbeat) طالما الشاشة مفتوحة في وضع التعديل.
        /// </summary>
        public static async Task RenewLockAsync(
            string tableName,
            string recordId,
            string formInstanceId,
            int leaseMinutes = DefaultLeaseMinutes)
        {
            if (string.IsNullOrWhiteSpace(tableName) || string.IsNullOrWhiteSpace(recordId))
                return;

            try
            {
                using (SqlConnection conn = await DatabaseHelper.GetConnectionAsync())
                {
                    if (conn.State != ConnectionState.Open)
                        await conn.OpenAsync();

                    using (var cmd = new SqlCommand(@"
                        UPDATE dbo.System_Record_Locks
                        SET Expires_At = DATEADD(MINUTE, @LeaseMinutes, GETDATE())
                        WHERE Table_Name = @Table AND Record_ID = @RecordID AND Form_Instance_ID = @FormID",
                        conn))
                    {
                        cmd.Parameters.AddWithValue("@LeaseMinutes", leaseMinutes);
                        cmd.Parameters.AddWithValue("@Table", tableName.Trim());
                        cmd.Parameters.AddWithValue("@RecordID", recordId.Trim());
                        cmd.Parameters.AddWithValue("@FormID", formInstanceId);
                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
            catch
            {
                // تجديد صامت في الخلفية لا يوقف الواجهة
            }
        }

        /// <summary>
        /// تحرير القفل عند التراجع أو إغلاق الشاشة.
        /// </summary>
        public static async Task ReleaseLockAsync(string tableName, string recordId, string formInstanceId)
        {
            if (string.IsNullOrWhiteSpace(tableName) || string.IsNullOrWhiteSpace(recordId))
                return;

            try
            {
                using (SqlConnection conn = await DatabaseHelper.GetConnectionAsync())
                {
                    if (conn.State != ConnectionState.Open)
                        await conn.OpenAsync();

                    using (var cmd = new SqlCommand(@"
                        DELETE FROM dbo.System_Record_Locks
                        WHERE Table_Name = @Table AND Record_ID = @RecordID AND Form_Instance_ID = @FormID",
                        conn))
                    {
                        cmd.Parameters.AddWithValue("@Table", tableName.Trim());
                        cmd.Parameters.AddWithValue("@RecordID", recordId.Trim());
                        cmd.Parameters.AddWithValue("@FormID", formInstanceId);
                        await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
            catch
            {
                // في حال انقطاع الاتصال سينتهي القفل تلقائياً بانتهاء Expires_At
            }
        }

        /// <summary>
        /// تحرير القفل ذرياً داخل نفس معاملة الحفظ أو الحذف قبل Commit.
        /// </summary>
        public static async Task ReleaseLockInTransactionAsync(
            string tableName,
            string recordId,
            string formInstanceId,
            SqlTransaction trans)
        {
            if (trans == null || string.IsNullOrWhiteSpace(tableName) || string.IsNullOrWhiteSpace(recordId))
                return;

            using (var cmd = new SqlCommand(@"
                DELETE FROM dbo.System_Record_Locks
                WHERE Table_Name = @Table AND Record_ID = @RecordID AND Form_Instance_ID = @FormID",
                trans.Connection, trans))
            {
                cmd.Parameters.AddWithValue("@Table", tableName.Trim());
                cmd.Parameters.AddWithValue("@RecordID", recordId.Trim());
                cmd.Parameters.AddWithValue("@FormID", formInstanceId);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        private static RecordLockResult BuildLockedByOtherResult(
            int lockedUserId,
            string lockedUserName,
            string lockedMachine,
            DateTime? lockedAt,
            int currentUserId,
            string currentMachine)
        {
            string timeText = lockedAt.HasValue ? lockedAt.Value.ToString("hh:mm:ss tt") : "الآن";
            bool sameUserOtherWindow =
                lockedUserId == currentUserId &&
                string.Equals(lockedMachine, currentMachine, StringComparison.OrdinalIgnoreCase);

            string msg = sameUserOtherWindow
                ? $"هذا السجل مفتوح حالياً للتعديل في نافذة أخرى على جهازك منذ ({timeText}).\nيرجى إنهاء التعديل أو التراجع في النافذة الأخرى أولاً."
                : $"هذا السجل قيد التعديل حالياً من قِبل [{lockedUserName}] على الجهاز [{lockedMachine}] منذ ({timeText}).\nلا يمكن التعديل أو الحذف حتى ينهي عمله.";

            return new RecordLockResult
            {
                IsAcquired = false,
                IsLockedByOther = true,
                IsSameUserOtherWindow = sameUserOtherWindow,
                LockedByUserId = lockedUserId,
                LockedByUserName = lockedUserName,
                MachineName = lockedMachine,
                LockedAt = lockedAt,
                Message = msg
            };
        }
    }
}