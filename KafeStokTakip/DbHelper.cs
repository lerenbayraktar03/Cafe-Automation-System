using Microsoft.Data.SqlClient;

namespace KafeStokTakip
{
    public class DbHelper
    {
        private string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=KafeOtomasyonDB;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;Connection Timeout=5;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}