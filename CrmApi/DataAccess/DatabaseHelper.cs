using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;

namespace CrmApi.DataAccess
{
    public static class DatabaseHelper
    {
        private static string _connectionString=" ";

        // Program.cs içinde uygulama başlarken bir kere çağrılacak
        public static void Initialize(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("CrmConnection") 
             ?? throw new InvalidOperationException("Connection string bulunamadı.");
        }

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}