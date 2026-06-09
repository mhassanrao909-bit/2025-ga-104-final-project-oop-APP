using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using ElectricityBillManagementSystem.Interfaces;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.DataLayer
{
    public class BudgetRepository : BaseRepository, IBudgetRepository
    {
        public Budget GetById(int budgetId)
        {
            try
            {
                DataTable dt = ExecuteQuery("SELECT * FROM Budgets WHERE BudgetID = @id",
                    new MySqlParameter("@id", budgetId));
                return dt.Rows.Count > 0 ? MapToBudget(dt.Rows[0]) : null;
            }
            catch (Exception ex) { _logger.LogError("BudgetRepository.GetById failed", ex); throw; }
        }
        public List<Budget> GetByUserId(int userId)
        {
            List<Budget> budgets = new List<Budget>();
            try
            {
                DataTable dt = ExecuteQuery(
                    "SELECT * FROM Budgets WHERE UserID = @uid ORDER BY BudgetMonth DESC",
                    new MySqlParameter("@uid", userId));
                foreach (DataRow row in dt.Rows)
                    budgets.Add(MapToBudget(row));
            }
            catch (Exception ex) { _logger.LogError("BudgetRepository.GetByUserId failed", ex); throw; }
            return budgets;
        }
        public Budget GetByUserAndMonth(int userId, DateTime month)
        {
            try
            {
                DataTable dt = ExecuteQuery(
                    "SELECT * FROM Budgets WHERE UserID = @uid AND DATE_FORMAT(BudgetMonth, '%Y-%m') = @month",
                    new MySqlParameter("@uid", userId),
                    new MySqlParameter("@month", month.ToString("yyyy-MM")));
                return dt.Rows.Count > 0 ? MapToBudget(dt.Rows[0]) : null;
            }
            catch (Exception ex) { _logger.LogError("GetByUserAndMonth failed", ex); throw; }
        }
        // add budget using stored procedure
        public void Add(Budget budget)
        {
            try
            {
                DatabaseHelper.ExecuteNonQueryStoredProcedure("sp_SetBudget",
                    new MySqlParameter("p_UserID", budget.UserID),
                    new MySqlParameter("p_BudgetMonth", budget.BudgetMonth),
                    new MySqlParameter("p_BudgetAmount", budget.BudgetAmount));
                _logger.LogInfo($"Budget set for {budget.BudgetMonth:MMMM yyyy}: PKR {budget.BudgetAmount:N2}");
            }
            catch (Exception ex) { _logger.LogError("BudgetRepository.Add failed", ex); throw; }
        }
        public void Update(Budget budget)
        {
            try
            {
                ExecuteNonQuery(
                    "UPDATE Budgets SET BudgetAmount = @amount, Status = @status, UpdatedAt = NOW() WHERE BudgetID = @id",
                    new MySqlParameter("@amount", budget.BudgetAmount),
                    new MySqlParameter("@status", budget.Status),
                    new MySqlParameter("@id", budget.Id));
            }
            catch (Exception ex) { _logger.LogError("BudgetRepository.Update failed", ex); throw; }
        }
        public void Delete(int budgetId)
        {
            try
            {
                ExecuteNonQuery("DELETE FROM Budgets WHERE BudgetID = @id",
                    new MySqlParameter("@id", budgetId));
            }
            catch (Exception ex) { _logger.LogError("BudgetRepository.Delete failed", ex); throw; }
        }
        public List<BudgetHistory> GetBudgetHistory(int userId)
        {
            List<BudgetHistory> history = new List<BudgetHistory>();
            try
            {
                DataTable dt = ExecuteQuery(
                    "SELECT * FROM BudgetHistory WHERE UserID = @uid ORDER BY ChangedAt DESC",
                    new MySqlParameter("@uid", userId));
                foreach (DataRow row in dt.Rows)
                    history.Add(MapToBudgetHistory(row));
            }
            catch (Exception ex) { _logger.LogError("GetBudgetHistory failed", ex); throw; }
            return history;
        }
        private Budget MapToBudget(DataRow row)
        {
            return new Budget
            {
                Id = Convert.ToInt32(row["BudgetID"]),
                UserID = Convert.ToInt32(row["UserID"]),
                BudgetMonth = Convert.ToDateTime(row["BudgetMonth"]),
                BudgetAmount = Convert.ToDecimal(row["BudgetAmount"]),
                ActualAmount = row["ActualAmount"] != DBNull.Value ? Convert.ToDecimal(row["ActualAmount"]) : 0,
                Status = row["Status"].ToString(),
                CreatedAt = Convert.ToDateTime(row["CreatedAt"]),
                UpdatedAt = Convert.ToDateTime(row["UpdatedAt"])
            };
        }
        private BudgetHistory MapToBudgetHistory(DataRow row)
        {
            return new BudgetHistory
            {
                Id = Convert.ToInt32(row["HistoryID"]),
                BudgetID = Convert.ToInt32(row["BudgetID"]),
                UserID = Convert.ToInt32(row["UserID"]),
                OldAmount = Convert.ToDecimal(row["OldAmount"]),
                NewAmount = Convert.ToDecimal(row["NewAmount"]),
                ChangeReason = row["ChangeReason"] != DBNull.Value ? row["ChangeReason"].ToString() : "",
                ChangedAt = Convert.ToDateTime(row["ChangedAt"])
            };
        }
    }
}
