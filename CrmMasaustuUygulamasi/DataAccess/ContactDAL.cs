using System.Collections.Generic;
using MySql.Data.MySqlClient;
using CrmMasaustuUygulamasi.Models;

namespace CrmMasaustuUygulamasi.DataAccess
{
    public class ContactDAL
    {
        // Veritabanındaki aktif görüşme kayıtlarını liste olarak getirmek için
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

        // Belirli bir müşteriye ait aktif görüşme kayıtlarını getirmek için
        public List<Contact> GetByCustomerId(int customerId)
        {
            var list = new List<Contact>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM contacts WHERE is_active = 1 AND customer_id = @customerId";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@customerId", customerId);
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
            }
            return list;
        }

        // Yeni görüşme kaydını veritabanına ekleme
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

        // Seçilen görüşme kaydını güncelleme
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

        // Görüşme kaydını silmek yerine pasif hale getirmek için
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