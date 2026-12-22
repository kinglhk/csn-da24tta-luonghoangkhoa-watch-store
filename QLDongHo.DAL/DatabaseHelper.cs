using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QLDongHo.DAL
{
    public static class DatabaseHelper
    {
        private static string _overrideConnectionString;

        public static string ConnectionString
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_overrideConnectionString))
                    return _overrideConnectionString;

                var setting = ConfigurationManager.ConnectionStrings["QLDongHoConnection"];
                if (setting != null && !string.IsNullOrWhiteSpace(setting.ConnectionString))
                    return setting.ConnectionString;

                return @"Data Source=.\SQLEXPRESS;Initial Catalog=QLDongHo;Integrated Security=True";
            }
        }

        public static void SetConnectionString(string connectionString)
        {
            _overrideConnectionString = connectionString;
        }

        public static bool TestConnection(string connectionString, out string errorMessage)
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    errorMessage = string.Empty;
                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static SqlConnection OpenConnection()
        {
            var conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        public static DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            using (var conn = OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public static DataTable ExecuteProcedure(string procName, params SqlParameter[] parameters)
        {
            using (var conn = OpenConnection())
            using (var cmd = new SqlCommand(procName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (var conn = OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (var conn = OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteScalar();
            }
        }

        public static object DbVal(object value)
        {
            if (value == null) return DBNull.Value;
            var s = value as string;
            if (s != null && string.IsNullOrWhiteSpace(s)) return DBNull.Value;
            return value;
        }

        public static string GenerateNextCode(string tableName, string columnName, string prefix, int numberWidth, SqlConnection conn = null, SqlTransaction tran = null)
        {
            string sql = string.Format(
                "SELECT TOP 1 {0} FROM {1} WHERE {0} LIKE @Prefix + '%' ORDER BY LEN({0}) DESC, {0} DESC",
                columnName, tableName);

            object result;
            if (conn != null)
            {
                using (var cmd = new SqlCommand(sql, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@Prefix", prefix);
                    result = cmd.ExecuteScalar();
                }
            }
            else
            {
                result = ExecuteScalar(sql, new SqlParameter("@Prefix", prefix));
            }

            int nextNum = 1;
            if (result != null && result != DBNull.Value)
            {
                string lastCode = result.ToString();
                if (lastCode.Length > prefix.Length)
                {
                    int parsed;
                    if (int.TryParse(lastCode.Substring(prefix.Length), out parsed))
                        nextNum = parsed + 1;
                }
            }

            return prefix + nextNum.ToString("D" + numberWidth);
        }
    }
}
