using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using ElectricityBillManagementSystem.DataLayer;
using ElectricityBillManagementSystem.Helpers;
using ElectricityBillManagementSystem.Interfaces;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.BusinessLayer
{
    // manages report generation
    public class ReportManager : BaseManager
    {
        private ReportRepository _reportRepo;
        private PDFGenerator _pdfGenerator;
        public ReportManager() : base(Logger.Instance, null)
        {
            _reportRepo = new ReportRepository();
            _pdfGenerator = new PDFGenerator();
        }
        public DataTable GenerateMonthlyReport(int userId, int year, int month)
        {
            try
            {
                return DatabaseHelper.ExecuteQuery(
                    @"SELECT BillID, DATE_FORMAT(BillMonth,'%M %Y') as Month, MeterNumber,
                      UnitsConsumed, CostPerUnit, AdditionalCharges, TotalAmount, Status
                      FROM Bills WHERE UserID = @uid AND YEAR(BillMonth) = @yr AND MONTH(BillMonth) = @mn
                      ORDER BY BillMonth",
                    new MySqlParameter("@uid", userId),
                    new MySqlParameter("@yr", year),
                    new MySqlParameter("@mn", month));
            }
            catch (Exception ex) { LogError("GenerateMonthlyReport failed", ex); throw; }
        }
        public DataTable GenerateYearlyReport(int userId, int year)
        {
            try
            {
                return DatabaseHelper.ExecuteQuery(
                    @"SELECT BillID, DATE_FORMAT(BillMonth,'%M %Y') as Month, MeterNumber,
                      UnitsConsumed, CostPerUnit, AdditionalCharges, TotalAmount, Status
                      FROM Bills WHERE UserID = @uid AND YEAR(BillMonth) = @yr
                      ORDER BY BillMonth",
                    new MySqlParameter("@uid", userId),
                    new MySqlParameter("@yr", year));
            }
            catch (Exception ex) { LogError("GenerateYearlyReport failed", ex); throw; }
        }
        public DataTable GenerateBudgetReport(int userId)
        {
            try
            {
                return DatabaseHelper.ExecuteQuery(
                    @"SELECT BudgetID, DATE_FORMAT(BudgetMonth,'%M %Y') as Month,
                      BudgetAmount, ActualAmount,
                      (BudgetAmount - ActualAmount) as Remaining, Status
                      FROM Budgets WHERE UserID = @uid ORDER BY BudgetMonth DESC",
                    new MySqlParameter("@uid", userId));
            }
            catch (Exception ex) { LogError("GenerateBudgetReport failed", ex); throw; }
        }
        public DataTable GeneratePredictionReport(int userId)
        {
            try
            {
                return DatabaseHelper.ExecuteQuery(
                    @"SELECT PredictionID, DATE_FORMAT(PredictionMonth,'%M %Y') as Month,
                      PredictedUnits, PredictedAmount, COALESCE(ActualUnits, 0) as ActualUnits,
                      COALESCE(ActualAmount, 0) as ActualAmount,
                      Method, COALESCE(Accuracy, 0) as Accuracy
                      FROM Predictions WHERE UserID = @uid ORDER BY PredictionMonth DESC",
                    new MySqlParameter("@uid", userId));
            }
            catch (Exception ex) { LogError("GeneratePredictionReport failed", ex); throw; }
        }
        // export data to pdf file
        public void ExportToPDF(DataTable data, string filePath, string reportTitle)
        {
            try
            {
                _pdfGenerator.GenerateFromDataTable(data, filePath, reportTitle);
                LogInfo($"PDF exported: {filePath}");
            }
            catch (Exception ex) { LogError("ExportToPDF failed", ex); throw; }
        }
        public void SaveReportRecord(int userId, string reportType, DateTime startDate, DateTime endDate, string filePath)
        {
            try
            {
                Report report = new Report
                {
                    UserID = userId,
                    ReportType = reportType,
                    StartDate = startDate,
                    EndDate = endDate,
                    FilePath = filePath
                };
                _reportRepo.Add(report);
            }
            catch (Exception ex) { LogError("SaveReportRecord failed", ex); }
        }
    }
}
