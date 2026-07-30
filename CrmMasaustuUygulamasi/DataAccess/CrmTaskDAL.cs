using System.Collections.Generic;
using MySql.Data.MySqlClient;
using CrmMasaustuUygulamasi.Models;

namespace CrmMasaustuUygulamasi.DataAccess
{
    public class CrmTaskDAL
    {
        public List<CrmTask> GetAll()
        {
            var list = new List<CrmTask>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM crm_tasks WHERE is_active = 1";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new CrmTask
                        {
                            Id = reader.GetInt32("id"),
                            CustomerId = reader.IsDBNull(reader.GetOrdinal("customer_id"))
                                ? (int?)null
                                : reader.GetInt32("customer_id"),
                            Title = reader.GetString("title"),
                            DueDate = reader.IsDBNull(reader.GetOrdinal("due_date"))
                                ? (System.DateTime?)null
                                : reader.GetDateTime("due_date"),
                            IsDone = reader.GetBoolean("is_done")
                        });
                    }
                }
            }
            return list;
        }

        public void Insert(CrmTask t)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO crm_tasks (customer_id, title, due_date, is_done)
                               VALUES (@customerId, @title, @dueDate, @isDone)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@customerId", (object?)t.CustomerId ?? System.DBNull.Value);
                    cmd.Parameters.AddWithValue("@title", t.Title);
                    cmd.Parameters.AddWithValue("@dueDate", (object?)t.DueDate ?? System.DBNull.Value);
                    cmd.Parameters.AddWithValue("@isDone", t.IsDone);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(CrmTask t)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE crm_tasks SET customer_id=@customerId, title=@title,
                               due_date=@dueDate, is_done=@isDone WHERE id=@id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@customerId", (object?)t.CustomerId ?? System.DBNull.Value);
                    cmd.Parameters.AddWithValue("@title", t.Title); 
                    cmd.Parameters.AddWithValue("@dueDate", (object?)t.DueDate ?? System.DBNull.Value);
                    cmd.Parameters.AddWithValue("@isDone", t.IsDone);
                    cmd.Parameters.AddWithValue("@id", t.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Deactivate(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE crm_tasks SET is_active = 0 WHERE id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}