using System;
using System.IO;

namespace CrmMasaustuUygulamasi.Helpers
{
    // Uygulamada oluşan hataları dosyaya kaydetmek için kullanılan yardımcı sınıf
    public static class Logger
    {
        // Hata kayıtlarının tutulacağı dosyanın yolu
        private static readonly string LogPath = "hata_log.txt";

        public static void LogError(string message, Exception ex = null)
        {
            string entry = $"[{DateTime.Now}] {message} {ex?.Message}";
            File.AppendAllText(LogPath, entry + Environment.NewLine);
        }
    }
}