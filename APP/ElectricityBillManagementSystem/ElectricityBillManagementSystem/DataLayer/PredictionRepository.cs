using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using ElectricityBillManagementSystem.Interfaces;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.DataLayer
{
    public class PredictionRepository : BaseRepository, IPredictionRepository
    {
        public Prediction GetById(int predictionId)
        {
            try
            {
                DataTable dt = ExecuteQuery("SELECT * FROM Predictions WHERE PredictionID = @id",
                    new MySqlParameter("@id", predictionId));
                return dt.Rows.Count > 0 ? MapToPrediction(dt.Rows[0]) : null;
            }
            catch (Exception ex) { _logger.LogError("PredictionRepository.GetById failed", ex); throw; }
        }
        public List<Prediction> GetByUserId(int userId)
        {
            List<Prediction> predictions = new List<Prediction>();
            try
            {
                DataTable dt = ExecuteQuery(
                    "SELECT * FROM Predictions WHERE UserID = @uid ORDER BY CreatedAt DESC",
                    new MySqlParameter("@uid", userId));
                foreach (DataRow row in dt.Rows)
                    predictions.Add(MapToPrediction(row));
            }
            catch (Exception ex) { _logger.LogError("PredictionRepository.GetByUserId failed", ex); throw; }
            return predictions;
        }
        public void Add(Prediction prediction)
        {
            try
            {
                ExecuteNonQuery(
                    @"INSERT INTO Predictions (UserID, PredictionMonth, PredictedUnits, PredictedAmount, Method)
                      VALUES (@uid, @month, @units, @amount, @method)",
                    new MySqlParameter("@uid", prediction.UserID),
                    new MySqlParameter("@month", prediction.PredictionMonth),
                    new MySqlParameter("@units", prediction.PredictedUnits),
                    new MySqlParameter("@amount", prediction.PredictedAmount),
                    new MySqlParameter("@method", prediction.Method));
            }
            catch (Exception ex) { _logger.LogError("PredictionRepository.Add failed", ex); throw; }
        }
        // predict next bill using stored procedure
        public Prediction PredictNextBill(int userId, int monthsToAverage)
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteStoredProcedure("sp_PredictNextBill",
                    new MySqlParameter("p_UserID", userId),
                    new MySqlParameter("p_MonthsToAverage", monthsToAverage));
                if (dt.Rows.Count > 0)
                    return MapToPrediction(dt.Rows[0]);
                return null;
            }
            catch (Exception ex) { _logger.LogError("PredictNextBill failed", ex); throw; }
        }
        public void UpdateActual(int predictionId, decimal actualUnits, decimal actualAmount)
        {
            try
            {
                decimal predictedAmount = 0;
                var pred = GetById(predictionId);
                if (pred != null) predictedAmount = pred.PredictedAmount;
                decimal accuracy = actualAmount != 0
                    ? (1 - Math.Abs(predictedAmount - actualAmount) / actualAmount) * 100 : 0;
                ExecuteNonQuery(
                    @"UPDATE Predictions SET ActualUnits = @units, ActualAmount = @amount, Accuracy = @accuracy
                      WHERE PredictionID = @id",
                    new MySqlParameter("@units", actualUnits),
                    new MySqlParameter("@amount", actualAmount),
                    new MySqlParameter("@accuracy", accuracy),
                    new MySqlParameter("@id", predictionId));
            }
            catch (Exception ex) { _logger.LogError("UpdateActual failed", ex); throw; }
        }
        private Prediction MapToPrediction(DataRow row)
        {
            return new Prediction
            {
                Id = Convert.ToInt32(row["PredictionID"]),
                UserID = Convert.ToInt32(row["UserID"]),
                PredictionMonth = Convert.ToDateTime(row["PredictionMonth"]),
                PredictedUnits = Convert.ToDecimal(row["PredictedUnits"]),
                PredictedAmount = Convert.ToDecimal(row["PredictedAmount"]),
                ActualUnits = row["ActualUnits"] != DBNull.Value ? Convert.ToDecimal(row["ActualUnits"]) : (decimal?)null,
                ActualAmount = row["ActualAmount"] != DBNull.Value ? Convert.ToDecimal(row["ActualAmount"]) : (decimal?)null,
                Method = row["Method"].ToString(),
                Accuracy = row["Accuracy"] != DBNull.Value ? Convert.ToDecimal(row["Accuracy"]) : (decimal?)null,
                CreatedAt = Convert.ToDateTime(row["CreatedAt"])
            };
        }
    }
}
