using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;

namespace AlRowad_ERP.Infrastructure.Services
{
    public static class AutoBackupScheduler
    {
        private static Timer _timer;
        private static int _isProcessing = 0;

        public static void Start()
        {
            Stop();
            // يبدأ المؤقت بعد دقيقتين من إقلاع النظام، ثم يفحص كل ساعة
            _timer = new Timer(async _ => await CheckAndExecuteBackupAsync().ConfigureAwait(false), null, TimeSpan.FromMinutes(2), TimeSpan.FromHours(1));
        }

        public static void Stop()
        {
            var current = Interlocked.Exchange(ref _timer, null);
            if (current != null)
            {
                current.Change(Timeout.Infinite, 0);
                current.Dispose();
            }
        }

        private static async Task CheckAndExecuteBackupAsync()
        {
            if (Interlocked.CompareExchange(ref _isProcessing, 1, 0) != 0)
                return;

            try
            {
                string query = $"SELECT TOP 1 * FROM System_Backup_Settings WHERE {SystemConstants.AuditFields.IsDeleted} = 0";
                DataTable dt = await DatabaseHelper.GetTableAsync(query).ConfigureAwait(false);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    bool isAutoBackupEnabled = row["Auto_Backup_Enabled"] != DBNull.Value && Convert.ToBoolean(row["Auto_Backup_Enabled"]);
                    if (!isAutoBackupEnabled) return;

                    string localPath = row["Backup_Path"]?.ToString()?.Trim();
                    if (string.IsNullOrWhiteSpace(localPath)) return;

                    int intervalHours = row["Backup_Interval_Hours"] != DBNull.Value ? Convert.ToInt32(row["Backup_Interval_Hours"]) : 24;
                    if (intervalHours < 1) intervalHours = 1;

                    int maxFiles = row["Max_Backup_Files"] != DBNull.Value ? Convert.ToInt32(row["Max_Backup_Files"]) : 7;
                    if (maxFiles < 1) maxFiles = 1;

                    int settingId = Convert.ToInt32(row["Setting_Id"]);

                    // قراءة إعدادات النسخ السحابي / الشبكي (Google Drive / OneDrive / Network)
                    bool isCloudEnabled = row.Table.Columns.Contains("Cloud_Backup_Enabled")
                        && row["Cloud_Backup_Enabled"] != DBNull.Value
                        && Convert.ToBoolean(row["Cloud_Backup_Enabled"]);

                    string cloudPath = row.Table.Columns.Contains("Cloud_Backup_Path")
                        ? row["Cloud_Backup_Path"]?.ToString()
                        : string.Empty;

                    DateTime? lastBackup = row["Last_Backup_Date"] != DBNull.Value
                        ? Convert.ToDateTime(row["Last_Backup_Date"])
                        : (DateTime?)null;

                    // التحقق مما إذا استحق موعد النسخ الدوري
                    if (!lastBackup.HasValue || (DateTime.Now - lastBackup.Value).TotalHours >= intervalHours)
                    {
                        BackupExecutionResult result = await BackupEngine.ExecuteBackupAsync(
                            DatabaseHelper.GetCurrentConnectionString(),
                            localPath,
                            maxFiles,
                            isCloudEnabled,
                            cloudPath).ConfigureAwait(false);

                        if (result.LocalBackupSucceeded)
                        {
                            string updateSql = "UPDATE System_Backup_Settings SET Last_Backup_Date = GETDATE() WHERE Setting_Id = @Id";
                            SqlParameter[] p = { new SqlParameter("@Id", settingId) };
                            await DatabaseHelper.ExecuteNonQueryAsync(updateSql, p).ConfigureAwait(false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                DatabaseHelper.LogSystemError(ex.Message, ex.StackTrace, "AutoBackup_Background");
            }
            finally
            {
                Interlocked.Exchange(ref _isProcessing, 0);
            }
        }
    }
}