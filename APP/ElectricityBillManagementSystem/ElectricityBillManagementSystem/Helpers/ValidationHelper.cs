using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
namespace ElectricityBillManagementSystem.Helpers
{
    // validation helper methods
    public static class ValidationHelper
    {
        public static bool IsNullOrEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value);
        }
        public static bool IsValidEmail(string email)
        {
            if (IsNullOrEmpty(email)) return false;
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(email, pattern);
        }
        public static bool IsPositiveNumber(decimal value)
        {
            return value > 0;
        }
        public static bool IsValidDate(DateTime date)
        {
            return date != DateTime.MinValue && date.Year >= 2000;
        }
        public static bool IsPasswordValid(string password)
        {
            return !IsNullOrEmpty(password) && password.Length >= 6;
        }
        public static bool IsPhoneValid(string phone)
        {
            if (IsNullOrEmpty(phone)) return true;
            string pattern = @"^[\d\-\+\(\)\s]{7,15}$";
            return Regex.IsMatch(phone, pattern);
        }
        // hash password using sha256
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
