using System.Collections.Generic;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.Interfaces
{
    // prediction repository interface
    public interface IPredictionRepository
    {
        Prediction GetById(int predictionId);
        List<Prediction> GetByUserId(int userId);
        void Add(Prediction prediction);
        Prediction PredictNextBill(int userId, int monthsToAverage);
        void UpdateActual(int predictionId, decimal actualUnits, decimal actualAmount);
    }
}
