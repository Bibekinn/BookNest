using System;
using System.Configuration;
using System.Data.SqlClient;

namespace BookNest.Data
{
    public class DbHelper
    {
        private static readonly string _connString = ConfigurationManager.ConnectionStrings["BookNestConnection"].ConnectionString;

        public static SqlConnection GetConnection()
        {
            SqlConnection conn = new SqlConnection(_connString);
            return conn;
        }

        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    return conn.State == System.Data.ConnectionState.Open;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
