using AlRowad_ERP.Core;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace AlRowad_ERP.Data
{
    public static class DocTypeRepository
    {
        public static void SaveDocType(
            string docTypeId,
            string docName,
            string moduleName,
            bool isEdit,
            int userId,
            SqlTransaction trans)
        {
            string sqlQuery = isEdit
                ? @"UPDATE Doc_Types
                    SET Doc_Name = @Doc_Name,
                        Module_Name = @Module_Name,
                        Updated_By = @Updated_By,
                        Updated_At = @Updated_At
                    WHERE Doc_Type_ID = @Doc_Type_ID"
                : @"INSERT INTO Doc_Types
                    (Doc_Type_ID, Doc_Name, Module_Name, Created_By, Created_At)
                    VALUES (@Doc_Type_ID, @Doc_Name, @Module_Name, @Created_By, @Created_At)";

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Doc_Type_ID", docTypeId),
                new SqlParameter("@Doc_Name", docName),
                new SqlParameter("@Module_Name", string.IsNullOrWhiteSpace(moduleName) ? (object)DBNull.Value : moduleName)
            };

            if (isEdit)
            {
                parameters.Add(new SqlParameter("@Updated_By", userId));
                parameters.Add(new SqlParameter("@Updated_At", DateTime.Now));
            }
            else
            {
                parameters.Add(new SqlParameter("@Created_By", userId));
                parameters.Add(new SqlParameter("@Created_At", DateTime.Now));
            }

            DatabaseHelper.ExecuteNonQuery(sqlQuery, parameters.ToArray(), trans);

            if (isEdit)
            {
                string newValues = $"الاسم: {docName} | الموديول: {moduleName}";
                DatabaseHelper.LogAuditTransaction(
                    trans,
                    "Doc_Types",
                    docTypeId,
                    "UPDATE",
                    "تم الحفظ المسبق",
                    newValues,
                    "تعديل أنواع المستندات",
                    userId);
            }
        }
    }
}
