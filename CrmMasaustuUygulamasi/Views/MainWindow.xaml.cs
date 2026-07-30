using System.Windows;
using CrmMasaustuUygulamasi.Models;

namespace CrmMasaustuUygulamasi.Views
{
    public partial class MainWindow : Window
    {
        private readonly User _currentUser;

        public MainWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            txtWelcome.Text = $"Hoş geldin, {_currentUser.FullName}";
        }

        private void btnCustomers_Click(object sender, RoutedEventArgs e)
        {
            new CustomerListWindow().Show();
        }

        private void btnOpportunities_Click(object sender, RoutedEventArgs e)
        {
            new OpportunityListWindow().Show();
        }

        private void btnTasks_Click(object sender, RoutedEventArgs e)
        {
            new TaskListWindow().Show();
        }
        private void btnContacts_Click(object sender, RoutedEventArgs e)
        {
            new ContactListWindow().Show();
        }
        private void btnActivities_Click(object sender, RoutedEventArgs e)
        {
            new ActivityListWindow().Show();
        }
        private void btnReport_Click(object sender, RoutedEventArgs e)
        {
            new ReportWindow().Show();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}