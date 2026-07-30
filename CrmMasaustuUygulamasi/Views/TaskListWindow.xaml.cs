using System.Windows;
using System.Windows.Input;
using CrmMasaustuUygulamasi.DataAccess;
using CrmMasaustuUygulamasi.Helpers;
using CrmMasaustuUygulamasi.Models;

namespace CrmMasaustuUygulamasi.Views
{
    public partial class TaskListWindow : Window
    {
        private readonly CrmTaskDAL _dal = new CrmTaskDAL();

        public TaskListWindow()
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
                dgTasks.ItemsSource = _dal.GetAll();
            }
            catch (System.Exception ex)
            {
                Logger.LogError("Görev listesi yüklenemedi", ex);
                MessageBox.Show("Veriler yüklenemedi. Bağlantıyı kontrol edin.");
            }
        }

        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            var detail = new TaskDetailWindow(null);
            detail.ShowDialog();
            LoadData();
        }

        private void dgTasks_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (dgTasks.SelectedItem is CrmTask selected)
            {
                var detail = new TaskDetailWindow(selected);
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

            if (dgTasks.SelectedItem is CrmTask selected)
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