using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace foodhub.Com_codes
{
    internal class Database_connection
    {
        private static string connectionString =
        Environment.GetEnvironmentVariable("FOODHUB_DB_CONNECTION") ?? @"Data Source=.\SQLEXPRESS;Initial Catalog=food_hub;Integrated Security=True;Encrypt=False";

        public static SqlConnection GetConnection()
        {
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            return sqlConnection;
        }
    }
}
