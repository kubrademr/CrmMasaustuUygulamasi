using System.Windows;
using System.Windows.Input;
using CrmMasaustuUygulamasi.DataAccess;
using CrmMasaustuUygulamasi.Helpers;
using CrmMasaustuUygulamasi.Models;

namespace CrmMasaustuUygulamasi.Views
{
    public partial class ContactListWindow : Window
    {
        private readonly ContactDAL _dal = new ContactDAL();

        public ContactListWindow()
        {
            InitializeComponent();
            LoadData();

            // Yetki kontrolü: sadece admin pasif yapabilir
            btnDeactivate.IsEnabled = SessionManager.IsAdmin;
        }

        private void LoadData()
        {
            try
            {
                dgContacts.ItemsSource = _dal.GetAll();
            }
            catch (System.Exception ex)
            {
                Logger.LogError("Görüşme notları yüklenemedi", ex);
                MessageBox.Show("Veriler yüklenemedi. Bağlantıyı kontrol edin.");
            }
        }

        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            var detail = new ContactDetailWindow(null);
            detail.ShowDialog();
            LoadData();
        }

        private void dgContacts_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgContacts.SelectedItem is Contact selected)
            {
                var detail = new ContactDetailWindow(selected);
                detail.ShowDialog();
                LoadData();
            }
        }

        private void btnDeactivate_Click(object sender, RoutedEventArgs e)
        {
            if (!SessionManager.IsAdmin)
            {
                MessageBox.Show("Bu işlem için yetkiniz yok.");
                return;
            }

            if (dgContacts.SelectedItem is Contact selected)
            {
                var result = MessageBox.Show($"'{selected.ContactName}' ile ilgili not pasif yapılsın mı?",
                    "Onay", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    _dal.Deactivate(selected.Id);
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Lütfen listeden bir kayıt seçin.");
            }
        }
    }
}