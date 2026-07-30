using System.IO;
using System.Text;
using System.Windows;
using Microsoft.Win32;
using CrmMasaustuUygulamasi.DataAccess;
using CrmMasaustuUygulamasi.Helpers;
using CrmMasaustuUygulamasi.Models;

namespace CrmMasaustuUygulamasi.Views
{
    public partial class CustomerReportWindow : Window
    {
        private readonly CustomerDAL _dal = new CustomerDAL();

        public CustomerReportWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                dgReport.ItemsSource = _dal.GetAll();
            }
            catch (System.Exception ex)
            {
                Logger.LogError("Müşteri raporu yüklenemedi", ex);
                MessageBox.Show("Veriler yüklenemedi. Bağlantıyı kontrol edin.");
            }
        }

        private void btnExportCsv_Click(object sender, RoutedEventArgs e)
        {
            var saveDialog = new SaveFileDialog { Filter = "CSV Dosyası|*.csv", FileName = "musteri_raporu.csv" };
            if (saveDialog.ShowDialog() == true)
            {
                var sb = new StringBuilder();
                sb.AppendLine("ID;Firma;Telefon;Eposta");
                foreach (Customer c in dgReport.ItemsSource)
                {
                    sb.AppendLine($"{c.Id};{c.CompanyName};{c.Phone};{c.Email}");
                }
                File.WriteAllText(saveDialog.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Rapor dışa aktarıldı.");
            }
        }
    }
}
