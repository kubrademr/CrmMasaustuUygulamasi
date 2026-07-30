using System.Collections.Generic;
using MySql.Data.MySqlClient;
using CrmMasaustuUygulamasi.Models;

namespace CrmMasaustuUygulamasi.DataAccess
{
    public class OpportunityDAL
    {
        public List<Opportunity> GetAll()
        {
            var list = new List<Opportunity>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM opportunities WHERE is_active = 1";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Opportunity
                        {
                            Id = reader.GetInt32("id"),
                            CustomerId = reader.GetInt32("customer_id"),
                            Title = reader.GetString("title"),
                            Amount = reader.GetDecimal("amount"),
                            Status = reader.IsDBNull(reader.GetOrdinal("status")) ? "" : reader.GetString("status"),
                            ExpectedCloseDate = reader.IsDBNull(reader.GetOrdinal("expected_close_date"))
                                ? (System.DateTime?)null
                                : reader.GetDateTime("expected_close_date")
                        });
                    }
                }
            }
            return list;
        }

        public void Insert(Opportunity o)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO opportunities (customer_id, title, amount, status, expected_close_date)
                               VALUES (@customerId, @title, @amount, @status, @closeDate)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@customerId", o.CustomerId);
                    cmd.Parameters.AddWithValue("@title", o.Title);
                    cmd.Parameters.AddWithValue("@amount", o.Amount);
                    cmd.Parameters.AddWithValue("@status", o.Status ?? "Beklemede");
                    cmd.Parameters.AddWithValue("@closeDate", (object?)o.ExpectedCloseDate ?? System.DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Opportunity o)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE opportunities SET customer_id=@customerId, title=@title,
                               amount=@amount, status=@status, expected_close_date=@closeDate WHERE id=@id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@customerId", o.CustomerId);
                    cmd.Parameters.AddWithValue("@title", o.Title);
                    cmd.Parameters.AddWithValue("@amount", o.Amount);
                    cmd.Parameters.AddWithValue("@status", o.Status ?? "Beklemede");
                    cmd.Parameters.AddWithValue("@closeDate", (object?)o.ExpectedCloseDate ?? System.DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", o.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Deactivate(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE opportunities SET is_active = 0 WHERE id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}