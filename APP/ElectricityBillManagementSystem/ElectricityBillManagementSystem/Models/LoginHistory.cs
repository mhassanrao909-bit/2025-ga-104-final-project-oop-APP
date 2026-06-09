using System;
namespace ElectricityBillManagementSystem.Models
{
    // login history model
    public class LoginHistory : BaseEntity
    {
        private int _userId;
        private DateTime _loginTime;
        private DateTime? _logoutTime;
        private string _ipAddress;
        private string _status;
        public int UserID { get => _userId; set => _userId = value; }
        public DateTime LoginTime { get => _loginTime; set => _loginTime = value; }
        public DateTime? LogoutTime { get => _logoutTime; set => _logoutTime = value; }
        public string IPAddress { get => _ipAddress; set => _ipAddress = value; }
        public string Status { get => _status; set => _status = value; }
        public LoginHistory()
        {
            _loginTime = DateTime.Now;
            _status = "Success";
            _ipAddress = "127.0.0.1";
        }
        public TimeSpan? GetSessionDuration()
        {
            if (_logoutTime.HasValue)
                return _logoutTime.Value - _loginTime;
            return null;
        }
        public override string ToString()
        {
            return $"Login: {_loginTime:dd/MM/yyyy HH:mm} - Status: {_status}";
        }
    }
}
