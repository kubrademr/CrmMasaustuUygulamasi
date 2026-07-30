using System.Linq;
using System.Windows;
using System.Windows.Input;
using CrmMasaustuUygulamasi.DataAccess;
using CrmMasaustuUygulamasi.Helpers;
using CrmMasaustuUygulamasi.Models;

namespace CrmMasaustuUygulamasi.Views
{
    public partial class CustomerListWindow : Window
    {
        //müşteri tablosu  üstünde db işlemleri gerçekleştirmek için
        private readonly CustomerDAL _dal = new CustomerDAL();

        public CustomerListWindow()
        {
            InitializeComponent();
            LoadData();

            //yetki kontrolü yapılır, bir tek admin pasif yapabilir
            btnDeactivate.IsEnabled = SessionManager.IsAdmin;
        }

        private void LoadData()
        {
            try
            {
                dgCustomers.ItemsSource = _dal.GetAll();
            }
            catch (System.Exception ex)
            {
                Logger.LogError("Müşteri listesi yüklenemedi", ex);
                MessageBox.Show("Veriler yüklenemedi. Bağlantıyı kontrol edin.");
            }
        }

        private void btnFilter_Click(object sender, RoutedEventArgs e)
        {
            var all = _dal.GetAll();
            var filtered = all.Where(c => c.CompanyName.ToLower()
                                .Contains(txtFilter.Text.ToLower())).ToList();
            dgCustomers.ItemsSource = filtered;
        }

        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            var detail = new CustomerDetailWindow(null);
            detail.ShowDialog();
            LoadData(); 
        }

        private void dgCustomers_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgCustomers.SelectedItem is Customer selected)
            {
                var detail = new CustomerDetailWindow(selected);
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

            if (dgCustomers.SelectedItem is Customer selected)
            {
                var result = MessageBox.Show($"'{selected.CompanyName}' pasif yapılsın mı?",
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