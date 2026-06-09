using System;
namespace ElectricityBillManagementSystem.Models
{
    // prediction model
    public class Prediction : BaseEntity
    {
        private int _userId;
        private DateTime _predictionMonth;
        private decimal _predictedUnits;
        private decimal _predictedAmount;
        private decimal? _actualUnits;
        private decimal? _actualAmount;
        private string _method;
        private decimal? _accuracy;
        public int UserID { get => _userId; set => _userId = value; }
        public DateTime PredictionMonth { get => _predictionMonth; set => _predictionMonth = value; }
        public decimal PredictedUnits { get => _predictedUnits; set => _predictedUnits = value; }
        public decimal PredictedAmount { get => _predictedAmount; set => _predictedAmount = value; }
        public decimal? ActualUnits { get => _actualUnits; set => _actualUnits = value; }
        public decimal? ActualAmount { get => _actualAmount; set => _actualAmount = value; }
        public string Method { get => _method; set => _method = value; }
        public decimal? Accuracy { get => _accuracy; set => _accuracy = value; }
        public Prediction()
        {
            _method = "Moving Average";
        }
        // calculate accuracy
        public decimal CalculateAccuracy()
        {
            if (_actualAmount.HasValue && _actualAmount.Value != 0)
            {
                _accuracy = (1 - Math.Abs(_predictedAmount - _actualAmount.Value) / _actualAmount.Value) * 100;
                return _accuracy.Value;
            }
            return 0;
        }
        public override string ToString()
        {
            return $"Prediction: {_predictionMonth:MMMM yyyy} - {_predictedUnits:N0} units, PKR {_predictedAmount:N2}";
        }
    }
}
