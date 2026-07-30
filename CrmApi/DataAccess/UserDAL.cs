using MySql.Data.MySqlClient;
using CrmApi.Models;

namespace CrmApi.DataAccess
{
    public class UserDAL
    {
        public User? Login(string username, string password)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM users WHERE username=@u AND password=@p AND is_active=1";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                Id = reader.GetInt32("id"),
                                Username = reader.GetString("username"),
                                FullName = reader.GetString("full_name"),
                                Role = reader.GetString("role")
                            };
                        }
                    }
                }
            }
            return null;
        }
    }
}