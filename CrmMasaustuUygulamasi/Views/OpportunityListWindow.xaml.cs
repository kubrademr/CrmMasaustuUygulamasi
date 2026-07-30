using System.Windows;
using System.Windows.Input;
using CrmMasaustuUygulamasi.DataAccess;
using CrmMasaustuUygulamasi.Helpers;
using CrmMasaustuUygulamasi.Models;

namespace CrmMasaustuUygulamasi.Views
{
    public partial class OpportunityListWindow : Window
    {
        private readonly OpportunityDAL _dal = new OpportunityDAL();

        public OpportunityListWindow()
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
                dgOpportunities.ItemsSource = _dal.GetAll();
            }
            catch (System.Exception ex)
            {
                Logger.LogError("Fırsat listesi yüklenemedi", ex);
                MessageBox.Show("Veriler yüklenemedi. Bağlantıyı kontrol edin.");
            }
        }

        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            var detail = new OpportunityDetailWindow(null);
            detail.ShowDialog();
            LoadData();
        }

        private void dgOpportunities_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgOpportunities.SelectedItem is Opportunity selected)
            {
                var detail = new OpportunityDetailWindow(selected);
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

            if (dgOpportunities.SelectedItem is Opportunity selected)
            {
                var result = MessageBox.Show($"'{selected.Title}' pasif yapılsın mı?",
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