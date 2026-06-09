using System;
using System.Collections.Generic;
namespace ElectricityBillManagementSystem.Models
{
    // electricity bill model
    public class ElectricityBill : BaseEntity
    {
        private int _userId;
        private string _meterNumber;
        private DateTime _billMonth;
        private decimal _unitsConsumed;
        private decimal _costPerUnit;
        private decimal _additionalCharges;
        private decimal _totalAmount;
        private DateTime _billDate;
        private DateTime _dueDate;
        private string _status;
        public int UserID { get => _userId; set => _userId = value; }
        public string MeterNumber { get => _meterNumber; set => _meterNumber = value; }
        public DateTime BillMonth { get => _billMonth; set => _billMonth = value; }
        public decimal UnitsConsumed { get => _unitsConsumed; set => _unitsConsumed = value; }
        public decimal CostPerUnit { get => _costPerUnit; set => _costPerUnit = value; }
        public decimal AdditionalCharges { get => _additionalCharges; set => _additionalCharges = value; }
        public decimal TotalAmount { get => _totalAmount; set => _totalAmount = value; }
        public DateTime BillDate { get => _billDate; set => _billDate = value; }
        public DateTime DueDate { get => _dueDate; set => _dueDate = value; }
        public string Status { get => _status; set => _status = value; }
        public List<EnergySuggestion> Suggestions { get; set; }
        public ElectricityBill()
        {
            _status = "Unpaid";
            _additionalCharges = 0;
            Suggestions = new List<EnergySuggestion>();
        }
        // calculate total bill amount
        public decimal CalculateTotalAmount()
        {
            _totalAmount = (_unitsConsumed * _costPerUnit) + _additionalCharges;
            return _totalAmount;
        }
        public bool IsOverdue()
        {
            return _dueDate < DateTime.Now && _status != "Paid";
        }
        public override string ToString()
        {
            return $"Bill #{Id} - {_billMonth:MMMM yyyy} - Units: {_unitsConsumed} - Total: PKR {_totalAmount:N2}";
        }
    }
}
