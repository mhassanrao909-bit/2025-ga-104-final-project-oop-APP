using System;
namespace ElectricityBillManagementSystem.Models
{
    // consumption record model
    public class ConsumptionRecord : BaseEntity
    {
        private int _billId;
        private int _userId;
        private DateTime _recordMonth;
        private decimal _unitsConsumed;
        private decimal _amountCharged;
        private decimal _previousUnits;
        private decimal _unitDifference;
        public int BillID { get => _billId; set => _billId = value; }
        public int UserID { get => _userId; set => _userId = value; }
        public DateTime RecordMonth { get => _recordMonth; set => _recordMonth = value; }
        public decimal UnitsConsumed { get => _unitsConsumed; set => _unitsConsumed = value; }
        public decimal AmountCharged { get => _amountCharged; set => _amountCharged = value; }
        public decimal PreviousUnits { get => _previousUnits; set => _previousUnits = value; }
        public decimal UnitDifference { get => _unitDifference; set => _unitDifference = value; }
        public ConsumptionRecord() { }
        public decimal CalculateDifference()
        {
            _unitDifference = _unitsConsumed - _previousUnits;
            return _unitDifference;
        }
        public override string ToString()
        {
            return $"Consumption: {_recordMonth:MMMM yyyy} - {_unitsConsumed} units (Diff: {_unitDifference:+#;-#;0})";
        }
    }
}
