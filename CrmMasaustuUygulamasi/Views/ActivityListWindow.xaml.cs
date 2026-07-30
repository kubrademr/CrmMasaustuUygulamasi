using System.Windows;
using System.Windows.Input;
using CrmMasaustuUygulamasi.DataAccess;
using CrmMasaustuUygulamasi.Helpers;
using CrmMasaustuUygulamasi.Models;

namespace CrmMasaustuUygulamasi.Views
{
    public partial class ActivityListWindow : Window
    {
        private readonly ActivityDAL _dal = new ActivityDAL();

        public ActivityListWindow()
        {
            InitializeComponent();
            LoadData();

            // Yetki kontrolü, sadece admin pasif yapabilir
            btnDeactivate.IsEnabled = SessionManager.IsAdmin;
        }

        private void LoadData()
        {
            try
            {
                dgActivities.ItemsSource = _dal.GetAll();
            }
            catch (System.Exception ex)
            {
                Logger.LogError("Aktivite listesi yüklenemedi", ex);
                MessageBox.Show("Veriler yüklenemedi. Bağlantıyı kontrol edin.");
            }
        }

        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            var detail = new ActivityDetailWindow(null);
            detail.ShowDialog();
            LoadData();
        }

        private void dgActivities_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgActivities.SelectedItem is Activity selected)
            {
                var detail = new ActivityDetailWindow(selected);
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

            if (dgActivities.SelectedItem is Activity selected)
            {
                var result = MessageBox.Show($"Bu aktivite pasif yapılsın mı?",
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