using System.Collections.Generic;
using MySql.Data.MySqlClient;
using CrmApi.Models;

namespace CrmApi.DataAccess
{
    public class ActivityDAL
    {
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