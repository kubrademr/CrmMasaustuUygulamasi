using MySql.Data.MySqlClient;
using CrmMasaustuUygulamasi.Models;
using CrmMasaustuUygulamasi.Helpers; 
namespace CrmMasaustuUygulamasi.DataAccess
{
    public class UserDAL
    {
        public User? Login(string username, string password)
        {
            string hashedPassword = PasswordHelper.Hash(password);

            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM users WHERE username=@u AND password=@p AND is_active=1";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", hashedPassword); //hash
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