using System.Data;
using System.Data.SqlClient;

namespace demoPTTH.DAL
{
    public class DatabaseHelper
    {
        private static string connectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\C#\DemoQLNhanSu\DemoQLNhanSu.mdf;Integrated Security=True";

        public static DataTable GetData(string sql)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter dap = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                dap.Fill(dt);
                return dt;
            }
        }
    }
}
