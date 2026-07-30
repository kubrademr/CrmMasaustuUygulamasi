using System.Collections.Generic;
using MySql.Data.MySqlClient;
using CrmMasaustuUygulamasi.Models;

namespace CrmMasaustuUygulamasi.DataAccess
{
    public class ActivityDAL
    {
        // Veritabanındaki aktif aktiviteleri liste olarak getirmek için
        public List<Activity> GetAll()
        {
            var list = new List<Activity>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM activities WHERE is_active = 1";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Activity
                        {
                            Id = reader.GetInt32("id"),
                            CustomerId = reader.GetInt32("customer_id"),
                            ActivityType = reader.GetString("activity_type"),
                            Description = reader.IsDBNull(reader.GetOrdinal("description")) ? "" : reader.GetString("description"),
                            ActivityDate = reader.GetDateTime("activity_date")
                        });
                    }
                }
            }
            return list;
        }

        // Veritabanına yeni aktivite eklemek
        public void Insert(Activity a)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO activities (customer_id, activity_type, description)
                               VALUES (@customerId, @type, @description)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@customerId", a.CustomerId);
                    cmd.Parameters.AddWithValue("@type", a.ActivityType);
                    cmd.Parameters.AddWithValue("@description", a.Description ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        //Seçilen aktiviteyi güncellemek
        public void Update(Activity a)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE activities SET customer_id=@customerId, activity_type=@type,
                               description=@description WHERE id=@id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@customerId", a.CustomerId);
                    cmd.Parameters.AddWithValue("@type", a.ActivityType);
                    cmd.Parameters.AddWithValue("@description", a.Description ?? "");
                    cmd.Parameters.AddWithValue("@id", a.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        //Aktiviteyi pasif hale getirmek
        public void Deactivate(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE activities SET is_active = 0 WHERE id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}