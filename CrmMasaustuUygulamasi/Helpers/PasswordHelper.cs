using System;
using System.Security.Cryptography;
using System.Text;

namespace CrmMasaustuUygulamasi.Helpers
{
    // Kullanıcı şifrelerini güvenli bir şekilde hashlemek için kullanılan yardımcı sınıf
    public static class PasswordHelper
    {
        public static string Hash(string plainPassword)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(plainPassword);
                byte[] hashBytes = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hashBytes);
            }
        }
    }
}