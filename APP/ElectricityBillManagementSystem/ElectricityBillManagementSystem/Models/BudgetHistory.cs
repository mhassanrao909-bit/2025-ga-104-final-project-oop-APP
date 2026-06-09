using System;
namespace ElectricityBillManagementSystem.Models
{
    // tracks budget changes
    public class BudgetHistory : BaseEntity
    {
        private int _budgetId;
        private int _userId;
        private decimal _oldAmount;
        private decimal _newAmount;
        private string _changeReason;
        private DateTime _changedAt;
        public int BudgetID { get => _budgetId; set => _budgetId = value; }
        public int UserID { get => _userId; set => _userId = value; }
        public decimal OldAmount { get => _oldAmount; set => _oldAmount = value; }
        public decimal NewAmount { get => _newAmount; set => _newAmount = value; }
        public string ChangeReason { get => _changeReason; set => _changeReason = value; }
        public DateTime ChangedAt { get => _changedAt; set => _changedAt = value; }
        public BudgetHistory()
        {
            _changedAt = DateTime.Now;
        }
        public override string ToString()
        {
            return $"Budget Change: PKR {_oldAmount:N2} → PKR {_newAmount:N2} on {_changedAt:dd/MM/yyyy}";
        }
    }
}
