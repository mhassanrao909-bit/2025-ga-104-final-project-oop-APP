using System;
using System.Collections.Generic;
namespace ElectricityBillManagementSystem.Models
{
    // user model class
    public class User : BaseEntity
    {
        private string _fullName;
        private string _email;
        private string _username;
        private string _passwordHash;
        private string _phone;
        private bool _isActive;
        public string FullName { get => _fullName; set => _fullName = value; }
        public string Email { get => _email; set => _email = value; }
        public string Username { get => _username; set => _username = value; }
        public string PasswordHash { get => _passwordHash; set => _passwordHash = value; }
        public string Phone { get => _phone; set => _phone = value; }
        public bool IsActive { get => _isActive; set => _isActive = value; }
        public List<ElectricityBill> Bills { get; set; }
        public Settings UserSettings { get; set; }
        public User()
        {
            _isActive = true;
            Bills = new List<ElectricityBill>();
            UserSettings = new Settings();
        }
        public User(string fullName, string email, string username, string passwordHash, string phone)
            : this()
        {
            _fullName = fullName;
            _email = email;
            _username = username;
            _passwordHash = passwordHash;
            _phone = phone;
        }
        public string GetFullInfo()
        {
            return $"Name: {_fullName}, Email: {_email}, Username: {_username}, Phone: {_phone}";
        }
        public override string ToString()
        {
            return $"User: {_fullName} ({_username})";
        }
    }
}
