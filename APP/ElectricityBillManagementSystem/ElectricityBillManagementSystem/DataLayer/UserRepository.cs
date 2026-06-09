using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using ElectricityBillManagementSystem.Interfaces;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.DataLayer
{
    // handles user database operations
    public class UserRepository : BaseRepository, IUserRepository
    {
        public User GetById(int userId)
        {
            try
            {
                DataTable dt = ExecuteQuery(
                    "SELECT * FROM Users WHERE UserID = @id",
                    new MySqlParameter("@id", userId));
                return dt.Rows.Count > 0 ? MapToUser(dt.Rows[0]) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError("UserRepository.GetById failed", ex);
                throw;
            }
        }
        public User GetByUsername(string username)
        {
            try
            {
                DataTable dt = ExecuteQuery(
                    "SELECT * FROM Users WHERE Username = @username",
                    new MySqlParameter("@username", username));
                return dt.Rows.Count > 0 ? MapToUser(dt.Rows[0]) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError("UserRepository.GetByUsername failed", ex);
                throw;
            }
        }
        public User GetByEmail(string email)
        {
            try
            {
                DataTable dt = ExecuteQuery(
                    "SELECT * FROM Users WHERE Email = @email",
                    new MySqlParameter("@email", email));
                return dt.Rows.Count > 0 ? MapToUser(dt.Rows[0]) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError("UserRepository.GetByEmail failed", ex);
                throw;
            }
        }
        public List<User> GetAll()
        {
            List<User> users = new List<User>();
            try
            {
                DataTable dt = ExecuteQuery("SELECT * FROM Users");
                foreach (DataRow row in dt.Rows)
                    users.Add(MapToUser(row));
            }
            catch (Exception ex)
            {
                _logger.LogError("UserRepository.GetAll failed", ex);
                throw;
            }
            return users;
        }
        // register new user with transaction
        public void Add(User user)
        {
            using (MySqlConnection conn = GetConnection())
            {
                conn.Open();
                MySqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    string userSql = @"INSERT INTO Users (FullName, Email, Username, PasswordHash, Phone, IsActive)
                                       VALUES (@fullName, @email, @username, @passwordHash, @phone, @isActive);
                                       SELECT LAST_INSERT_ID();";
                    MySqlCommand cmd = new MySqlCommand(userSql, conn, transaction);
                    cmd.Parameters.AddWithValue("@fullName", user.FullName);
                    cmd.Parameters.AddWithValue("@email", user.Email);
                    cmd.Parameters.AddWithValue("@username", user.Username);
                    cmd.Parameters.AddWithValue("@passwordHash", user.PasswordHash);
                    cmd.Parameters.AddWithValue("@phone", user.Phone ?? "");
                    cmd.Parameters.AddWithValue("@isActive", user.IsActive ? 1 : 0);
                    int userId = Convert.ToInt32(cmd.ExecuteScalar());
                    user.Id = userId;
                    string roleSql = "INSERT INTO UserRoles (UserID, RoleID) VALUES (@userId, 2)";
                    MySqlCommand roleCmd = new MySqlCommand(roleSql, conn, transaction);
                    roleCmd.Parameters.AddWithValue("@userId", userId);
                    roleCmd.ExecuteNonQuery();
                    string settingsSql = @"INSERT INTO Settings (UserID, Theme, Language, NotificationsEnabled, AlertsEnabled, Currency)
                                          VALUES (@userId, 'Light', 'English', 1, 1, 'PKR')";
                    MySqlCommand settingsCmd = new MySqlCommand(settingsSql, conn, transaction);
                    settingsCmd.Parameters.AddWithValue("@userId", userId);
                    settingsCmd.ExecuteNonQuery();
                    transaction.Commit();
                    _logger.LogInfo($"User registered successfully: {user.Username} (ID: {userId})");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError("User registration failed, transaction rolled back", ex);
                    throw;
                }
            }
        }
        public void Update(User user)
        {
            try
            {
                ExecuteNonQuery(
                    @"UPDATE Users SET FullName = @fullName, Email = @email, Phone = @phone,
                      UpdatedAt = NOW() WHERE UserID = @id",
                    new MySqlParameter("@fullName", user.FullName),
                    new MySqlParameter("@email", user.Email),
                    new MySqlParameter("@phone", user.Phone ?? ""),
                    new MySqlParameter("@id", user.Id));
                _logger.LogInfo($"User updated: {user.Username}");
            }
            catch (Exception ex)
            {
                _logger.LogError("UserRepository.Update failed", ex);
                throw;
            }
        }
        public void Delete(int userId)
        {
            try
            {
                ExecuteNonQuery("DELETE FROM Users WHERE UserID = @id",
                    new MySqlParameter("@id", userId));
            }
            catch (Exception ex)
            {
                _logger.LogError("UserRepository.Delete failed", ex);
                throw;
            }
        }
        public bool ValidateCredentials(string username, string passwordHash)
        {
            try
            {
                object result = ExecuteScalar(
                    "SELECT COUNT(*) FROM Users WHERE Username = @username AND PasswordHash = @hash AND IsActive = 1",
                    new MySqlParameter("@username", username),
                    new MySqlParameter("@hash", passwordHash));
                return Convert.ToInt32(result) > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError("ValidateCredentials failed", ex);
                throw;
            }
        }
        public bool UsernameExists(string username)
        {
            object result = ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE Username = @username",
                new MySqlParameter("@username", username));
            return Convert.ToInt32(result) > 0;
        }
        public bool EmailExists(string email)
        {
            object result = ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE Email = @email",
                new MySqlParameter("@email", email));
            return Convert.ToInt32(result) > 0;
        }
        public void UpdatePassword(int userId, string newPasswordHash)
        {
            try
            {
                ExecuteNonQuery(
                    "UPDATE Users SET PasswordHash = @hash, UpdatedAt = NOW() WHERE UserID = @id",
                    new MySqlParameter("@hash", newPasswordHash),
                    new MySqlParameter("@id", userId));
                _logger.LogInfo($"Password updated for UserID: {userId}");
            }
            catch (Exception ex)
            {
                _logger.LogError("UpdatePassword failed", ex);
                throw;
            }
        }
        private User MapToUser(DataRow row)
        {
            return new User
            {
                Id = Convert.ToInt32(row["UserID"]),
                FullName = row["FullName"].ToString(),
                Email = row["Email"].ToString(),
                Username = row["Username"].ToString(),
                PasswordHash = row["PasswordHash"].ToString(),
                Phone = row["Phone"] != DBNull.Value ? row["Phone"].ToString() : "",
                IsActive = Convert.ToBoolean(row["IsActive"]),
                CreatedAt = Convert.ToDateTime(row["CreatedAt"]),
                UpdatedAt = Convert.ToDateTime(row["UpdatedAt"])
            };
        }
    }
}
