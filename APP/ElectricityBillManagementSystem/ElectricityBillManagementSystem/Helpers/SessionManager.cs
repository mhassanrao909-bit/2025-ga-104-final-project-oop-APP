using System;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.Helpers
{
    // manages user session
    public static class SessionManager
    {
        private static User _currentUser;
        public static User CurrentUser
        {
            get => _currentUser;
            private set => _currentUser = value;
        }
        public static int CurrentUserID
        {
            get => _currentUser != null ? _currentUser.Id : 0;
        }
        public static bool IsLoggedIn
        {
            get => _currentUser != null;
        }
        public static void SetSession(User user)
        {
            _currentUser = user;
        }
        public static void ClearSession()
        {
            _currentUser = null;
        }
        public static string GetCurrentUsername()
        {
            return _currentUser != null ? _currentUser.Username : "Guest";
        }
    }
}
