using System.Collections.Generic;
using MySql.Data.MySqlClient;
using CrmApi.Models;

namespace CrmApi.DataAccess
{
    public class ContactDAL
    {
        public List<Contact> GetAll()
        {
            var list = new List<Contact>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM contacts WHERE is_active = 1";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Contact
                        {
                            Id = reader.GetInt32("id"),
                            CustomerId = reader.GetInt32("customer_id"),
                            ContactName = reader.GetString("contact_name"),
                            Note = reader.IsDBNull(reader.GetOrdinal("note")) ? "" : reader.GetString("note"),
                            ContactDate = reader.GetDateTime("contact_date")
                        });
                    }
                }
            }
            return list;
        }

        public void Insert(Contact c)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO contacts (customer_id, contact_name, note)
                               VALUES (@customerId, @name, @note)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@customerId", c.CustomerId);
                    cmd.Parameters.AddWithValue("@name", c.ContactName);
                    cmd.Parameters.AddWithValue("@note", c.Note ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Contact c)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE contacts SET customer_id=@customerId, contact_name=@name,
                               note=@note WHERE id=@id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@customerId", c.CustomerId);
                    cmd.Parameters.AddWithValue("@name", c.ContactName);
                    cmd.Parameters.AddWithValue("@note", c.Note ?? "");
                    cmd.Parameters.AddWithValue("@id", c.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Deactivate(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE contacts SET is_active = 0 WHERE id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}