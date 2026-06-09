using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using ElectricityBillManagementSystem.Interfaces;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.DataLayer
{
    // handles bill database operations
    public class BillRepository : BaseRepository, IBillRepository
    {
        public ElectricityBill GetById(int billId)
        {
            try
            {
                DataTable dt = ExecuteQuery("SELECT * FROM Bills WHERE BillID = @id",
                    new MySqlParameter("@id", billId));
                return dt.Rows.Count > 0 ? MapToBill(dt.Rows[0]) : null;
            }
            catch (Exception ex) { _logger.LogError("BillRepository.GetById failed", ex); throw; }
        }
        public List<ElectricityBill> GetByUserId(int userId)
        {
            List<ElectricityBill> bills = new List<ElectricityBill>();
            try
            {
                DataTable dt = ExecuteQuery(
                    "SELECT * FROM Bills WHERE UserID = @uid ORDER BY BillMonth DESC",
                    new MySqlParameter("@uid", userId));
                foreach (DataRow row in dt.Rows)
                    bills.Add(MapToBill(row));
            }
            catch (Exception ex) { _logger.LogError("BillRepository.GetByUserId failed", ex); throw; }
            return bills;
        }
        public List<ElectricityBill> GetAll()
        {
            List<ElectricityBill> bills = new List<ElectricityBill>();
            DataTable dt = ExecuteQuery("SELECT * FROM Bills ORDER BY BillMonth DESC");
            foreach (DataRow row in dt.Rows)
                bills.Add(MapToBill(row));
            return bills;
        }
        public void Add(ElectricityBill bill)
        {
            try
            {
                DatabaseHelper.ExecuteNonQueryStoredProcedure("sp_AddBill",
                    new MySqlParameter("p_UserID", bill.UserID),
                    new MySqlParameter("p_MeterNumber", bill.MeterNumber),
                    new MySqlParameter("p_BillMonth", bill.BillMonth),
                    new MySqlParameter("p_UnitsConsumed", bill.UnitsConsumed),
                    new MySqlParameter("p_CostPerUnit", bill.CostPerUnit),
                    new MySqlParameter("p_AdditionalCharges", bill.AdditionalCharges),
                    new MySqlParameter("p_BillDate", bill.BillDate),
                    new MySqlParameter("p_DueDate", bill.DueDate));
                _logger.LogInfo($"Bill added for UserID {bill.UserID}: {bill.BillMonth:MMMM yyyy}");
            }
            catch (Exception ex) { _logger.LogError("BillRepository.Add failed", ex); throw; }
        }
        public void Update(ElectricityBill bill)
        {
            try
            {
                DatabaseHelper.ExecuteNonQueryStoredProcedure("sp_UpdateBill",
                    new MySqlParameter("p_BillID", bill.Id),
                    new MySqlParameter("p_MeterNumber", bill.MeterNumber),
                    new MySqlParameter("p_UnitsConsumed", bill.UnitsConsumed),
                    new MySqlParameter("p_CostPerUnit", bill.CostPerUnit),
                    new MySqlParameter("p_AdditionalCharges", bill.AdditionalCharges),
                    new MySqlParameter("p_BillDate", bill.BillDate),
                    new MySqlParameter("p_DueDate", bill.DueDate),
                    new MySqlParameter("p_Status", bill.Status));
                _logger.LogInfo($"Bill updated: #{bill.Id}");
            }
            catch (Exception ex) { _logger.LogError("BillRepository.Update failed", ex); throw; }
        }
        public void Delete(int billId)
        {
            try
            {
                DatabaseHelper.ExecuteNonQueryStoredProcedure("sp_DeleteBill",
                    new MySqlParameter("p_BillID", billId));
                _logger.LogInfo($"Bill deleted: #{billId}");
            }
            catch (Exception ex) { _logger.LogError("BillRepository.Delete failed", ex); throw; }
        }
        public List<ElectricityBill> Search(int userId, DateTime? startDate, DateTime? endDate, string meterNumber)
        {
            List<ElectricityBill> bills = new List<ElectricityBill>();
            try
            {
                string query = "SELECT * FROM Bills WHERE UserID = @uid";
                List<MySqlParameter> pars = new List<MySqlParameter>();
                pars.Add(new MySqlParameter("@uid", userId));
                if (startDate.HasValue)
                {
                    query += " AND BillMonth >= @start";
                    pars.Add(new MySqlParameter("@start", startDate.Value));
                }
                if (endDate.HasValue)
                {
                    query += " AND BillMonth <= @end";
                    pars.Add(new MySqlParameter("@end", endDate.Value));
                }
                if (!string.IsNullOrEmpty(meterNumber))
                {
                    query += " AND MeterNumber LIKE @meter";
                    pars.Add(new MySqlParameter("@meter", "%" + meterNumber + "%"));
                }
                query += " ORDER BY BillMonth DESC";
                DataTable dt = DatabaseHelper.ExecuteQuery(query, pars.ToArray());
                foreach (DataRow row in dt.Rows)
                    bills.Add(MapToBill(row));
            }
            catch (Exception ex) { _logger.LogError("BillRepository.Search failed", ex); throw; }
            return bills;
        }
        public ElectricityBill GetHighestBill(int userId)
        {
            try
            {
                DataTable dt = ExecuteQuery(
                    "SELECT * FROM Bills WHERE UserID = @uid ORDER BY TotalAmount DESC LIMIT 1",
                    new MySqlParameter("@uid", userId));
                return dt.Rows.Count > 0 ? MapToBill(dt.Rows[0]) : null;
            }
            catch (Exception ex) { _logger.LogError("GetHighestBill failed", ex); throw; }
        }
        public ElectricityBill GetLowestBill(int userId)
        {
            try
            {
                DataTable dt = ExecuteQuery(
                    "SELECT * FROM Bills WHERE UserID = @uid ORDER BY TotalAmount ASC LIMIT 1",
                    new MySqlParameter("@uid", userId));
                return dt.Rows.Count > 0 ? MapToBill(dt.Rows[0]) : null;
            }
            catch (Exception ex) { _logger.LogError("GetLowestBill failed", ex); throw; }
        }
        public decimal GetAverageAmount(int userId)
        {
            try
            {
                object result = ExecuteScalar(
                    "SELECT COALESCE(AVG(TotalAmount), 0) FROM Bills WHERE UserID = @uid",
                    new MySqlParameter("@uid", userId));
                return Convert.ToDecimal(result);
            }
            catch (Exception ex) { _logger.LogError("GetAverageAmount failed", ex); throw; }
        }
        public List<ElectricityBill> GetMonthlyBills(int userId, int year)
        {
            List<ElectricityBill> bills = new List<ElectricityBill>();
            try
            {
                DataTable dt = ExecuteQuery(
                    "SELECT * FROM Bills WHERE UserID = @uid AND YEAR(BillMonth) = @year ORDER BY BillMonth ASC",
                    new MySqlParameter("@uid", userId),
                    new MySqlParameter("@year", year));
                foreach (DataRow row in dt.Rows)
                    bills.Add(MapToBill(row));
            }
            catch (Exception ex) { _logger.LogError("GetMonthlyBills failed", ex); throw; }
            return bills;
        }
        private ElectricityBill MapToBill(DataRow row)
        {
            return new ElectricityBill
            {
                Id = Convert.ToInt32(row["BillID"]),
                UserID = Convert.ToInt32(row["UserID"]),
                MeterNumber = row["MeterNumber"].ToString(),
                BillMonth = Convert.ToDateTime(row["BillMonth"]),
                UnitsConsumed = Convert.ToDecimal(row["UnitsConsumed"]),
                CostPerUnit = Convert.ToDecimal(row["CostPerUnit"]),
                AdditionalCharges = row["AdditionalCharges"] != DBNull.Value ? Convert.ToDecimal(row["AdditionalCharges"]) : 0,
                TotalAmount = Convert.ToDecimal(row["TotalAmount"]),
                BillDate = Convert.ToDateTime(row["BillDate"]),
                DueDate = Convert.ToDateTime(row["DueDate"]),
                Status = row["Status"].ToString(),
                CreatedAt = Convert.ToDateTime(row["CreatedAt"]),
                UpdatedAt = Convert.ToDateTime(row["UpdatedAt"])
            };
        }
    }
}
