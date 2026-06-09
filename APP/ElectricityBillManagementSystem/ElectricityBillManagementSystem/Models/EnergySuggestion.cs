using System;
namespace ElectricityBillManagementSystem.Models
{
    // energy suggestion model
    public class EnergySuggestion : BaseEntity
    {
        private int _userId;
        private int? _billId;
        private string _category;
        private string _suggestionText;
        private string _priority;
        public int UserID { get => _userId; set => _userId = value; }
        public int? BillID { get => _billId; set => _billId = value; }
        public string Category { get => _category; set => _category = value; }
        public string SuggestionText { get => _suggestionText; set => _suggestionText = value; }
        public string Priority { get => _priority; set => _priority = value; }
        public EnergySuggestion()
        {
            _priority = "Medium";
        }
        public EnergySuggestion(int userId, string category, string suggestionText, string priority) : this()
        {
            _userId = userId;
            _category = category;
            _suggestionText = suggestionText;
            _priority = priority;
        }
        public override string ToString()
        {
            return $"[{_priority}] {_category}: {_suggestionText}";
        }
    }
}
