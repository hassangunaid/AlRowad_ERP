using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace AlRowad_ERP.Data
{
    public sealed class BackupSettingsDto
    {
        public int SettingId { get; set; }
        public string BackupPath { get; set; } = @"D:\AlRowad_Backups";
        public bool AutoBackupEnabled { get; set; } = true;
        public int BackupIntervalHours { get; set; } = 24;
        public int MaxBackupFiles { get; set; } = 7;
        public bool CloudBackupEnabled { get; set; }
        public string CloudBackupPath { get; set; } = string.Empty;
        public DateTime? LastBackupDate { get; set; }
    }

    public static class BackupSettingsRepository
    {
        public static async Task<BackupSettingsDto> GetActiveSettingsAsync()
        {
            string query = $"SELECT TOP 1 * FROM System_Backup_Settings WHERE {SystemConstants.AuditFields.IsDeleted} = 0";
            DataTable dt = await DatabaseHelper.GetTableAsync(query);
            if (dt == null || dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];
            return new BackupSettingsDto
            {
                SettingId = Convert.ToInt32(row["Setting_Id"]),
                BackupPath = row["Backup_Path"]?.ToString() ?? string.Empty,
                AutoBackupEnabled = row["Auto_Backup_Enabled"] != DBNull.Value && Convert.ToBoolean(row["Auto_Backup_Enabled"]),
                BackupIntervalHours = row["Backup_Interval_Hours"] != DBNull.Value ? Convert.ToInt32(row["Backup_Interval_Hours"]) : 24,
                MaxBackupFiles = row["Max_Backup_Files"] != DBNull.Value ? Convert.ToInt32(row["Max_Backup_Files"]) : 7,
                CloudBackupEnabled = row.Table.Columns.Contains("Cloud_Backup_Enabled")
                    && row["Cloud_Backup_Enabled"] != DBNull.Value
                    && Convert.ToBoolean(row["Cloud_Backup_Enabled"]),
                CloudBackupPath = row.Table.Columns.Contains("Cloud_Backup_Path")
                    ? row["Cloud_Backup_Path"]?.ToString() ?? string.Empty
                    : string.Empty,
                LastBackupDate = row["Last_Backup_Date"] != DBNull.Value
                    ? (DateTime?)Convert.ToDateTime(row["Last_Backup_Date"])
                    : null
            };
        }

        public static async Task<int> SaveSettingsAsync(BackupSettingsDto dto, int userId, SqlTransaction transaction)
        {
            string query = dto.SettingId == 0
                ? $@"INSERT INTO System_Backup_Settings
                    (Backup_Path, Auto_Backup_Enabled, Backup_Interval_Hours, Max_Backup_Files, Cloud_Backup_Enabled, Cloud_Backup_Path, {SystemConstants.AuditFields.CreatedBy})
                    VALUES (@Path, @Enabled, @Interval, @MaxFiles, @CloudEnabled, @CloudPath, @UserId);
                    SELECT SCOPE_IDENTITY();"
                : @"UPDATE System_Backup_Settings
                    SET Backup_Path = @Path,
                        Auto_Backup_Enabled = @Enabled,
                        Backup_Interval_Hours = @Interval,
                        Max_Backup_Files = @MaxFiles,
                        Cloud_Backup_Enabled = @CloudEnabled,
                        Cloud_Backup_Path = @CloudPath,
                        Modified_At = GETDATE(),
                        Modified_By = @UserId
                    WHERE Setting_Id = @Id;";

            using (var cmd = new SqlCommand(query, transaction.Connection, transaction))
            {
                cmd.Parameters.Add("@Path", SqlDbType.NVarChar, 500).Value = dto.BackupPath?.Trim() ?? string.Empty;
                cmd.Parameters.Add("@Enabled", SqlDbType.Bit).Value = dto.AutoBackupEnabled;
                cmd.Parameters.Add("@Interval", SqlDbType.Int).Value = dto.BackupIntervalHours;
                cmd.Parameters.Add("@MaxFiles", SqlDbType.Int).Value = dto.MaxBackupFiles;
                cmd.Parameters.Add("@CloudEnabled", SqlDbType.Bit).Value = dto.CloudBackupEnabled;
                cmd.Parameters.Add("@CloudPath", SqlDbType.NVarChar, 500).Value = (object)(dto.CloudBackupPath?.Trim()) ?? DBNull.Value;
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

                if (dto.SettingId > 0)
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = dto.SettingId;
                    await cmd.ExecuteNonQueryAsync();
                    return dto.SettingId;
                }

                object newId = await cmd.ExecuteScalarAsync();
                return newId != null && newId != DBNull.Value ? Convert.ToInt32(newId) : 0;
            }
        }

        public static async Task UpdateLastBackupDateAsync(int settingId)
        {
            if (settingId <= 0) return;
            string updateQuery = "UPDATE System_Backup_Settings SET Last_Backup_Date = GETDATE() WHERE Setting_Id = @Id";
            await DatabaseHelper.ExecuteNonQueryAsync(updateQuery, new[] { new SqlParameter("@Id", SqlDbType.Int) { Value = settingId } });
        }
    }
}
