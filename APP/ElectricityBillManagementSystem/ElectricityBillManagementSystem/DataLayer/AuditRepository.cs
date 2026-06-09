using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.DataLayer
{
    public class AuditRepository : BaseRepository
    {
        // log an action to audit table
        public void LogAction(int userId, string action, string tableName, int recordId, string oldValue = null, string newValue = null)
        {
            try
            {
                ExecuteNonQuery(
                    @"INSERT INTO AuditLogs (UserID, Action, TableName, RecordID, OldValue, NewValue, ActionDate)
                      VALUES (@uid, @action, @table, @recordId, @old, @new, NOW())",
                    new MySqlParameter("@uid", userId),
                    new MySqlParameter("@action", action),
                    new MySqlParameter("@table", tableName),
                    new MySqlParameter("@recordId", recordId),
                    new MySqlParameter("@old", (object)oldValue ?? DBNull.Value),
                    new MySqlParameter("@new", (object)newValue ?? DBNull.Value));
            }
            catch (Exception ex) { _logger.LogError("AuditRepository.LogAction failed", ex); }
        }
        public List<AuditLog> GetByUserId(int userId)
        {
            List<AuditLog> logs = new List<AuditLog>();
            DataTable dt = ExecuteQuery(
                "SELECT * FROM AuditLogs WHERE UserID = @uid ORDER BY ActionDate DESC",
                new MySqlParameter("@uid", userId));
            foreach (DataRow row in dt.Rows)
                logs.Add(MapToAuditLog(row));
            return logs;
        }
        public List<AuditLog> GetRecent(int count = 20)
        {
            List<AuditLog> logs = new List<AuditLog>();
            DataTable dt = ExecuteQuery(
                "SELECT * FROM AuditLogs ORDER BY ActionDate DESC LIMIT @count",
                new MySqlParameter("@count", count));
            foreach (DataRow row in dt.Rows)
                logs.Add(MapToAuditLog(row));
            return logs;
        }
        private AuditLog MapToAuditLog(DataRow row)
        {
            return new AuditLog
            {
                Id = Convert.ToInt32(row["LogID"]),
                UserID = row["UserID"] != DBNull.Value ? Convert.ToInt32(row["UserID"]) : 0,
                Action = row["Action"].ToString(),
                TableName = row["TableName"].ToString(),
                RecordID = row["RecordID"] != DBNull.Value ? Convert.ToInt32(row["RecordID"]) : 0,
                OldValue = row["OldValue"] != DBNull.Value ? row["OldValue"].ToString() : null,
                NewValue = row["NewValue"] != DBNull.Value ? row["NewValue"].ToString() : null,
                ActionDate = Convert.ToDateTime(row["ActionDate"])
            };
        }
    }
}
