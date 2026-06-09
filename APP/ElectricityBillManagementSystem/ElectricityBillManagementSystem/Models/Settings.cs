using System;
namespace ElectricityBillManagementSystem.Models
{
    // settings model
    public class Settings : BaseEntity
    {
        private int _userId;
        private string _theme;
        private string _language;
        private bool _notificationsEnabled;
        private bool _alertsEnabled;
        private string _currency;
        public int UserID { get => _userId; set => _userId = value; }
        public string Theme { get => _theme; set => _theme = value; }
        public string Language { get => _language; set => _language = value; }
        public bool NotificationsEnabled { get => _notificationsEnabled; set => _notificationsEnabled = value; }
        public bool AlertsEnabled { get => _alertsEnabled; set => _alertsEnabled = value; }
        public string Currency { get => _currency; set => _currency = value; }
        public Settings()
        {
            _theme = "Light";
            _language = "English";
            _notificationsEnabled = true;
            _alertsEnabled = true;
            _currency = "PKR";
        }
        public override string ToString()
        {
            return $"Settings: Theme={_theme}, Lang={_language}, Currency={_currency}";
        }
    }
}
