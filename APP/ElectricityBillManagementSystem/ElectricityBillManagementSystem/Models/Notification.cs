using System;
namespace ElectricityBillManagementSystem.Models
{
    // notification model
    public class Notification : BaseEntity
    {
        private int _userId;
        private string _title;
        private string _message;
        private string _notificationType;
        private bool _isRead;
        public int UserID { get => _userId; set => _userId = value; }
        public string Title { get => _title; set => _title = value; }
        public string Message { get => _message; set => _message = value; }
        public string NotificationType { get => _notificationType; set => _notificationType = value; }
        public bool IsRead { get => _isRead; set => _isRead = value; }
        public Notification()
        {
            _notificationType = "Info";
            _isRead = false;
        }
        public void MarkAsRead()
        {
            _isRead = true;
        }
        public override string ToString()
        {
            return $"[{_notificationType}] {_title}: {_message}";
        }
    }
}
