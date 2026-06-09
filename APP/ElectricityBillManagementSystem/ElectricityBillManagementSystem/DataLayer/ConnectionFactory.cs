using System;
using System.Configuration;
using MySql.Data.MySqlClient;
namespace ElectricityBillManagementSystem.DataLayer
{
    // creates database connections
    public static class ConnectionFactory
    {
        private static string _connectionString;
        public static string ConnectionString
        {
            get
            {
                if (string.IsNullOrEmpty(_connectionString))
                {
                    _connectionString = ConfigurationManager.ConnectionStrings["ElectricityBillDB"]?.ConnectionString
                        ?? "Server=localhost;Port=3306;Database=electricity_bill_db;Uid=root;Pwd=;SslMode=none;";
                }
                return _connectionString;
            }
        }
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}
