using System;
using MySql.Data.MySqlClient;
namespace ElectricityBillManagementSystem.DataLayer
{
    // manages database connection testing
    public class DatabaseManager
    {
        private readonly Helpers.Logger _logger;
        public DatabaseManager()
        {
            _logger = Helpers.Logger.Instance;
        }
        public bool TestConnection()
        {
            try
            {
                using (MySqlConnection conn = ConnectionFactory.GetConnection())
                {
                    conn.Open();
                    _logger.LogInfo("Database connection successful.");
                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Database connection failed", ex);
                return false;
            }
        }
        public void Initialize()
        {
            _logger.LogInfo("Initializing Database Manager...");
            if (TestConnection())
                _logger.LogInfo("Database Manager initialized successfully.");
            else
                _logger.LogWarning("Database Manager initialization failed. Check connection settings.");
        }
        public string GetConnectionString()
        {
            string connStr = ConnectionFactory.ConnectionString;
            int pwdStart = connStr.IndexOf("Pwd=", StringComparison.OrdinalIgnoreCase);
            if (pwdStart >= 0)
            {
                int pwdEnd = connStr.IndexOf(';', pwdStart);
                if (pwdEnd >= 0)
                    return connStr.Substring(0, pwdStart) + "Pwd=****" + connStr.Substring(pwdEnd);
            }
            return connStr;
        }
    }
}
