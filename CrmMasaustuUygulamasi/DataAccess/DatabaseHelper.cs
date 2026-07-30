using System;
using System.Configuration;
using MySql.Data.MySqlClient;

namespace CrmMasaustuUygulamasi.DataAccess
{
    public static class DatabaseHelper
    {
        // App.config dosyasındaki veritabanı bağlantı bilgisini okuyor.
        private static readonly string ConnectionString =
            ConfigurationManager.ConnectionStrings["CrmConnection"].ConnectionString;

        // Yeni bir MySQL bağlantısı oluşturup geri döndürüyor.
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}