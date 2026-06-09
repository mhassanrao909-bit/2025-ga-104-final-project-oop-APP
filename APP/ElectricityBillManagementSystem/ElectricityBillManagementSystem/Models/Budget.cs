using System;
using System.Collections.Generic;
namespace ElectricityBillManagementSystem.Models
{
    // budget model class
    public class Budget : BaseEntity
    {
        private int _userId;
        private DateTime _budgetMonth;
        private decimal _budgetAmount;
        private decimal _actualAmount;
        private string _status;
        public int UserID { get => _userId; set => _userId = value; }
        public DateTime BudgetMonth { get => _budgetMonth; set => _budgetMonth = value; }
        public decimal BudgetAmount { get => _budgetAmount; set => _budgetAmount = value; }
        public decimal ActualAmount { get => _actualAmount; set => _actualAmount = value; }
        public string Status { get => _status; set => _status = value; }
        public List<BudgetHistory> History { get; set; }
        public Budget()
        {
            _status = "Active";
            _actualAmount = 0;
            History = new List<BudgetHistory>();
        }
        public bool IsExceeded()
        {
            return _actualAmount > _budgetAmount;
        }
        // gets remaining budget
        public decimal GetRemainingAmount()
        {
            return _budgetAmount - _actualAmount;
        }
        public double GetUsagePercentage()
        {
            if (_budgetAmount == 0) return 0;
            return (double)(_actualAmount / _budgetAmount) * 100;
        }
        public override string ToString()
        {
            return $"Budget: {_budgetMonth:MMMM yyyy} - PKR {_budgetAmount:N2} (Status: {_status})";
        }
    }
}
