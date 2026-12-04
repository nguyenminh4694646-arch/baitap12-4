using System.Configuration;
using System.Data.SqlClient;

namespace DAL
{
    public class DBConnection
    {
        public static string ConnectionString
        {
            get
            {
                var conn = ConfigurationManager.ConnectionStrings["BilliardsDB"]?.ConnectionString;
                return string.IsNullOrEmpty(conn)
                    ? @"Data Source=.;Initial Catalog=BilliardsDB;Integrated Security=True"
                    : conn;
            }
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
