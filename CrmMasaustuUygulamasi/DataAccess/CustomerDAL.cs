using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using CrmMasaustuUygulamasi.Models;

namespace CrmMasaustuUygulamasi.DataAccess
{
    public class CustomerDAL
    {
        public List<Customer> GetAll()
        {
            var list = new List<Customer>();
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM customers WHERE is_active = 1";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Customer
                        {
                            Id = reader.GetInt32("id"),
                            CompanyName = reader.GetString("company_name"),
                            TaxNumber = reader.IsDBNull(reader.GetOrdinal("tax_number")) ? "" : reader.GetString("tax_number"),
                            Phone = reader.IsDBNull(reader.GetOrdinal("phone")) ? "" : reader.GetString("phone"),
                            Email = reader.IsDBNull(reader.GetOrdinal("email")) ? "" : reader.GetString("email"),
                            Address = reader.IsDBNull(reader.GetOrdinal("address")) ? "" : reader.GetString("address")
                        });
                    }
                }
            }
            return list;
        }

        public void Insert(Customer c)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO customers (company_name, tax_number, phone, email, address)
                               VALUES (@name, @tax, @phone, @email, @address)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", c.CompanyName);
                    cmd.Parameters.AddWithValue("@tax", c.TaxNumber ?? "");
                    cmd.Parameters.AddWithValue("@phone", c.Phone ?? "");
                    cmd.Parameters.AddWithValue("@email", c.Email ?? "");
                    cmd.Parameters.AddWithValue("@address", c.Address ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Customer c)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE customers SET company_name=@name, tax_number=@tax,
                               phone=@phone, email=@email, address=@address WHERE id=@id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", c.CompanyName);
                    cmd.Parameters.AddWithValue("@tax", c.TaxNumber ?? "");
                    cmd.Parameters.AddWithValue("@phone", c.Phone ?? "");
                    cmd.Parameters.AddWithValue("@email", c.Email ?? "");
                    cmd.Parameters.AddWithValue("@address", c.Address ?? "");
                    cmd.Parameters.AddWithValue("@id", c.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Kalıcı silme yerine "pasif" yapıyoruz (soft delete) — veri kaybını önler
        public void Deactivate(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE customers SET is_active = 0 WHERE id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}