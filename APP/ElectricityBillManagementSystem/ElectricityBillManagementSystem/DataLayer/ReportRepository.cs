using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using ElectricityBillManagementSystem.Interfaces;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.DataLayer
{
    // handles report database operations
    public class ReportRepository : BaseRepository, IReportRepository
    {
        public Report GetById(int reportId)
        {
            DataTable dt = ExecuteQuery("SELECT * FROM Reports WHERE ReportID = @id",
                new MySqlParameter("@id", reportId));
            return dt.Rows.Count > 0 ? MapToReport(dt.Rows[0]) : null;
        }
        public List<Report> GetByUserId(int userId)
        {
            List<Report> reports = new List<Report>();
            DataTable dt = ExecuteQuery("SELECT * FROM Reports WHERE UserID = @uid ORDER BY GeneratedAt DESC",
                new MySqlParameter("@uid", userId));
            foreach (DataRow row in dt.Rows)
                reports.Add(MapToReport(row));
            return reports;
        }
        public void Add(Report report)
        {
            ExecuteNonQuery(
                @"INSERT INTO Reports (UserID, ReportType, StartDate, EndDate, FilePath)
                  VALUES (@uid, @type, @start, @end, @path)",
                new MySqlParameter("@uid", report.UserID),
                new MySqlParameter("@type", report.ReportType),
                new MySqlParameter("@start", report.StartDate),
                new MySqlParameter("@end", report.EndDate),
                new MySqlParameter("@path", report.FilePath ?? ""));
        }
        public List<Report> GetByType(int userId, string reportType)
        {
            List<Report> reports = new List<Report>();
            DataTable dt = ExecuteQuery(
                "SELECT * FROM Reports WHERE UserID = @uid AND ReportType = @type ORDER BY GeneratedAt DESC",
                new MySqlParameter("@uid", userId),
                new MySqlParameter("@type", reportType));
            foreach (DataRow row in dt.Rows)
                reports.Add(MapToReport(row));
            return reports;
        }
        private Report MapToReport(DataRow row)
        {
            return new Report
            {
                Id = Convert.ToInt32(row["ReportID"]),
                UserID = Convert.ToInt32(row["UserID"]),
                ReportType = row["ReportType"].ToString(),
                StartDate = Convert.ToDateTime(row["StartDate"]),
                EndDate = Convert.ToDateTime(row["EndDate"]),
                FilePath = row["FilePath"] != DBNull.Value ? row["FilePath"].ToString() : "",
                CreatedAt = Convert.ToDateTime(row["GeneratedAt"])
            };
        }
    }
}
