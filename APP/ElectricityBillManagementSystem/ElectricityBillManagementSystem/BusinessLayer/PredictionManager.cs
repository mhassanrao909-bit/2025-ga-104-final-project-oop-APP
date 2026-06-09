using System;
using System.Collections.Generic;
using System.Linq;
using ElectricityBillManagementSystem.DataLayer;
using ElectricityBillManagementSystem.Helpers;
using ElectricityBillManagementSystem.Interfaces;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.BusinessLayer
{
    // handles bill prediction using moving average
    public class PredictionManager : BaseManager
    {
        private PredictionRepository _predRepo;
        private BillManager _billManager;
        public PredictionManager(BillManager billManager) : base(Logger.Instance, null)
        {
            _predRepo = new PredictionRepository();
            _billManager = billManager;
        }
        public PredictionManager() : base(Logger.Instance, null)
        {
            _predRepo = new PredictionRepository();
            _billManager = new BillManager();
        }
        public Prediction PredictNextBill(int userId, int monthsToAverage = 3)
        {
            try
            {
                var bills = _billManager.GetAllBills(userId);
                if (bills.Count < monthsToAverage)
                    throw new InvalidOperationException(
                        $"Need at least {monthsToAverage} months of data. You have {bills.Count}.");
                var recentBills = bills.OrderByDescending(b => b.BillMonth)
                    .Take(monthsToAverage).ToList();
                List<decimal> unitsList = recentBills.Select(b => b.UnitsConsumed).ToList();
                List<decimal> costList = recentBills.Select(b => b.CostPerUnit).ToList();
                List<decimal> additionalList = recentBills.Select(b => b.AdditionalCharges).ToList();
                decimal predictedUnits = CalculateMovingAverage(unitsList, monthsToAverage);
                decimal avgCostPerUnit = CalculateMovingAverage(costList, monthsToAverage);
                decimal avgAdditional = CalculateMovingAverage(additionalList, monthsToAverage);
                decimal predictedAmount = (predictedUnits * avgCostPerUnit) + avgAdditional;
                DateTime nextMonth = bills.OrderByDescending(b => b.BillMonth)
                    .First().BillMonth.AddMonths(1);
                Prediction prediction = new Prediction
                {
                    UserID = userId,
                    PredictionMonth = nextMonth,
                    PredictedUnits = Math.Round(predictedUnits, 2),
                    PredictedAmount = Math.Round(predictedAmount, 2),
                    Method = "Moving Average"
                };
                _predRepo.Add(prediction);
                LogInfo($"Prediction generated: {nextMonth:MMMM yyyy} = {predictedUnits:N0} units, PKR {predictedAmount:N2}");
                return prediction;
            }
            catch (Exception ex) { LogError("PredictNextBill failed", ex); throw; }
        }
        public List<Prediction> GetPredictionHistory(int userId)
        {
            return _predRepo.GetByUserId(userId);
        }
        public decimal CalculateMovingAverage(List<decimal> values, int period)
        {
            if (values == null || values.Count == 0) return 0;
            int count = Math.Min(period, values.Count);
            decimal sum = 0;
            for (int i = 0; i < count; i++)
                sum += values[i];
            return sum / count;
        }
        public List<decimal> GetConsumptionTrend(int userId)
        {
            var bills = _billManager.GetAllBills(userId);
            return bills.OrderBy(b => b.BillMonth)
                .Select(b => b.UnitsConsumed).ToList();
        }
    }
}
