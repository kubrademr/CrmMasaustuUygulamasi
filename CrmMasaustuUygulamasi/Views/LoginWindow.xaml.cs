using System.Windows;
using CrmMasaustuUygulamasi.DataAccess;
using CrmMasaustuUygulamasi.Helpers;

namespace CrmMasaustuUygulamasi.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //kullanıcı adı ve şifreyi doğrulama
                var dal = new UserDAL();
                var user = dal.Login(txtUsername.Text.Trim(), txtPassword.Password);

                //girilen bilgiler hatalıysa
                if (user != null)
                {
                    SessionManager.CurrentUser = user; 
                    var mainMenu = new MainWindow(user);
                    mainMenu.Show();
                    this.Close();
                }
                else
                {
                    txtError.Text = "Kullanıcı adı veya şifre hatalı.";
                }
            }
            //hatayı log dosyasına kaydeder
            catch (System.Exception ex)
            {
                Logger.LogError("Giriş sırasında hata", ex);
                txtError.Text = "Veritabanına bağlanılamadı. MySQL servisinin çalıştığından emin olun.";
            }
        }
    }
}