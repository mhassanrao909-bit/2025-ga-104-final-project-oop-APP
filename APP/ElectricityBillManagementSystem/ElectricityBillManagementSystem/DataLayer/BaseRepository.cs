using System.Data;
using MySql.Data.MySqlClient;
using ElectricityBillManagementSystem.Interfaces;
using ElectricityBillManagementSystem.Helpers;
namespace ElectricityBillManagementSystem.DataLayer
{
    // base class for repositories
    public abstract class BaseRepository
    {
        protected ILogger _logger;
        protected BaseRepository()
        {
            _logger = Logger.Instance;
        }
        protected MySqlConnection GetConnection()
        {
            return ConnectionFactory.GetConnection();
        }
        protected DataTable ExecuteQuery(string query, params MySqlParameter[] parameters)
        {
            return DatabaseHelper.ExecuteQuery(query, parameters);
        }
        protected int ExecuteNonQuery(string query, params MySqlParameter[] parameters)
        {
            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }
        protected object ExecuteScalar(string query, params MySqlParameter[] parameters)
        {
            return DatabaseHelper.ExecuteScalar(query, parameters);
        }
    }
}
