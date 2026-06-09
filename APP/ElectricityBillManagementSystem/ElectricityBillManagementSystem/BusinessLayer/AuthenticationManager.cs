using System;
using System.Data;
using MySql.Data.MySqlClient;
using ElectricityBillManagementSystem.DataLayer;
using ElectricityBillManagementSystem.Helpers;
using ElectricityBillManagementSystem.Interfaces;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.BusinessLayer
{
    // handles login, register, and session
    public class AuthenticationManager : BaseManager
    {
        private UserRepository _userRepo;
        public AuthenticationManager() : base(Logger.Instance, null)
        {
            _userRepo = new UserRepository();
        }
        public AuthenticationManager(ILogger logger, IValidator validator)
            : base(logger, validator)
        {
            _userRepo = new UserRepository();
        }
        public User Login(string username, string password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                    throw new ArgumentException("Username and password are required.");
                string passwordHash = ValidationHelper.HashPassword(password);
                bool isValid = _userRepo.ValidateCredentials(username, passwordHash);
                if (!isValid)
                    throw new UnauthorizedAccessException("Invalid username or password.");
                User user = _userRepo.GetByUsername(username);
                if (user == null)
                    throw new UnauthorizedAccessException("User account not found.");
                if (!user.IsActive)
                    throw new UnauthorizedAccessException("Account is deactivated.");
                SessionManager.SetSession(user);
                LogLoginHistory(user.Id, "Success");
                LogInfo($"User logged in: {username}");
                return user;
            }
            catch (Exception ex)
            {
                LogError("Login failed", ex);
                throw;
            }
        }
        // register a new user
        public void Register(string fullName, string email, string username,
            string password, string confirmPassword, string phone)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fullName))
                    throw new ArgumentException("Full name is required.");
                if (string.IsNullOrWhiteSpace(email) || !ValidationHelper.IsValidEmail(email))
                    throw new ArgumentException("Valid email address is required.");
                if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
                    throw new ArgumentException("Username must be at least 3 characters.");
                if (!ValidationHelper.IsPasswordValid(password))
                    throw new ArgumentException("Password must be at least 6 characters.");
                if (password != confirmPassword)
                    throw new ArgumentException("Passwords do not match.");
                if (_userRepo.UsernameExists(username))
                    throw new ArgumentException("Username already taken.");
                if (_userRepo.EmailExists(email))
                    throw new ArgumentException("Email already registered.");
                User user = new User(fullName, email, username,
                    ValidationHelper.HashPassword(password), phone);
                _userRepo.Add(user);
                LogInfo($"New user registered: {username}");
            }
            catch (Exception ex)
            {
                LogError("Registration failed", ex);
                throw;
            }
        }
        public void ChangePassword(int userId, string currentPassword, string newPassword, string confirmNewPassword)
        {
            try
            {
                User user = _userRepo.GetById(userId);
                if (user == null) throw new Exception("User not found.");
                string currentHash = ValidationHelper.HashPassword(currentPassword);
                if (user.PasswordHash != currentHash)
                    throw new ArgumentException("Current password is incorrect.");
                if (!ValidationHelper.IsPasswordValid(newPassword))
                    throw new ArgumentException("New password must be at least 6 characters.");
                if (newPassword != confirmNewPassword)
                    throw new ArgumentException("New passwords do not match.");
                _userRepo.UpdatePassword(userId, ValidationHelper.HashPassword(newPassword));
                LogInfo($"Password changed for UserID: {userId}");
            }
            catch (Exception ex) { LogError("ChangePassword failed", ex); throw; }
        }
        public void Logout()
        {
            try
            {
                if (SessionManager.IsLoggedIn)
                {
                    LogLogoutHistory(SessionManager.CurrentUserID);
                    LogInfo($"User logged out: {SessionManager.GetCurrentUsername()}");
                    SessionManager.ClearSession();
                }
            }
            catch (Exception ex) { LogError("Logout failed", ex); }
        }
        public User GetCurrentUser()
        {
            return SessionManager.CurrentUser;
        }
        public void UpdateProfile(User user)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(user.FullName))
                    throw new ArgumentException("Full name is required.");
                _userRepo.Update(user);
                User updated = _userRepo.GetById(user.Id);
                SessionManager.SetSession(updated);
                LogInfo($"Profile updated for: {user.Username}");
            }
            catch (Exception ex) { LogError("UpdateProfile failed", ex); throw; }
        }
        private void LogLoginHistory(int userId, string status)
        {
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO LoginHistory (UserID, LoginTime, IPAddress, Status) VALUES (@uid, NOW(), '127.0.0.1', @status)",
                    new MySqlParameter("@uid", userId),
                    new MySqlParameter("@status", status));
            }
            catch { }
        }
        private void LogLogoutHistory(int userId)
        {
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    @"UPDATE LoginHistory SET LogoutTime = NOW()
                      WHERE UserID = @uid AND LogoutTime IS NULL
                      ORDER BY LoginTime DESC LIMIT 1",
                    new MySqlParameter("@uid", userId));
            }
            catch { }
        }
    }
}
