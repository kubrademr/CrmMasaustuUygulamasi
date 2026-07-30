using CrmMasaustuUygulamasi.Models;

namespace CrmMasaustuUygulamasi.Helpers
{
    // Giriş yapan kullanıcının oturum bilgilerini uygulama boyunca saklamak için
    public static class SessionManager
    {
        public static User? CurrentUser { get; set; }

        public static bool IsAdmin => CurrentUser != null && CurrentUser.Role == "admin";
    }
}