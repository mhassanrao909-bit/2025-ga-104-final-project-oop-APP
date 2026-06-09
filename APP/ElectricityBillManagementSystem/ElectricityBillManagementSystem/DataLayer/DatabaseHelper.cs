using System;
using System.Data;
using MySql.Data.MySqlClient;
namespace ElectricityBillManagementSystem.DataLayer
{
    // helper methods for database queries
    public static class DatabaseHelper
    {
        public static DataTable ExecuteQuery(string query, params MySqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = ConnectionFactory.GetConnection())
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters);
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Helpers.Logger.Instance.LogError("DatabaseHelper.ExecuteQuery failed", ex);
                    throw;
                }
            }
            return dt;
        }
        public static int ExecuteNonQuery(string query, params MySqlParameter[] parameters)
        {
            using (MySqlConnection conn = ConnectionFactory.GetConnection())
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters);
                        return cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    Helpers.Logger.Instance.LogError("DatabaseHelper.ExecuteNonQuery failed", ex);
                    throw;
                }
            }
        }
        public static object ExecuteScalar(string query, params MySqlParameter[] parameters)
        {
            using (MySqlConnection conn = ConnectionFactory.GetConnection())
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters);
                        return cmd.ExecuteScalar();
                    }
                }
                catch (Exception ex)
                {
                    Helpers.Logger.Instance.LogError("DatabaseHelper.ExecuteScalar failed", ex);
                    throw;
                }
            }
        }
        // run stored procedure and return data
        public static DataTable ExecuteStoredProcedure(string procedureName, params MySqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection conn = ConnectionFactory.GetConnection())
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters);
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Helpers.Logger.Instance.LogError($"DatabaseHelper.ExecuteStoredProcedure [{procedureName}] failed", ex);
                    throw;
                }
            }
            return dt;
        }
        public static int ExecuteNonQueryStoredProcedure(string procedureName, params MySqlParameter[] parameters)
        {
            using (MySqlConnection conn = ConnectionFactory.GetConnection())
            {
                try
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(procedureName, conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        if (parameters != null)
                            cmd.Parameters.AddRange(parameters);
                        return cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    Helpers.Logger.Instance.LogError($"DatabaseHelper.ExecuteNonQuerySP [{procedureName}] failed", ex);
                    throw;
                }
            }
        }
    }
}
