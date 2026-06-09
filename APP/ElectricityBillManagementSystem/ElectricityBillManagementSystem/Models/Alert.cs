using System;
namespace ElectricityBillManagementSystem.Models
{
    // alert model class
    public class Alert : BaseEntity
    {
        private int _userId;
        private string _alertType;
        private string _alertMessage;
        private bool _isRead;
        public int UserID { get => _userId; set => _userId = value; }
        public string AlertType { get => _alertType; set => _alertType = value; }
        public string AlertMessage { get => _alertMessage; set => _alertMessage = value; }
        public bool IsRead { get => _isRead; set => _isRead = value; }
        public Alert()
        {
            _isRead = false;
        }
        public Alert(int userId, string alertType, string alertMessage) : this()
        {
            _userId = userId;
            _alertType = alertType;
            _alertMessage = alertMessage;
        }
        public override string ToString()
        {
            return $"[{_alertType}] {_alertMessage}";
        }
    }
}
