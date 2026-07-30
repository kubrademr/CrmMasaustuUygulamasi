using System.IO;
using System.Text;
using System.Windows;
using Microsoft.Win32;
using CrmMasaustuUygulamasi.DataAccess;
using CrmMasaustuUygulamasi.Helpers;
using CrmMasaustuUygulamasi.Models;

namespace CrmMasaustuUygulamasi.Views
{
    public partial class ReportWindow : Window
    {
        private readonly OpportunityDAL _dal = new OpportunityDAL();

        public ReportWindow()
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
                Logger.LogError("Rapor verisi yüklenemedi", ex);
                MessageBox.Show("Veriler yüklenemedi. Bağlantıyı kontrol edin.");
            }
        }

        private void btnExportCsv_Click(object sender, RoutedEventArgs e)
        {
            var saveDialog = new SaveFileDialog { Filter = "CSV Dosyası|*.csv", FileName = "rapor.csv" };
            if (saveDialog.ShowDialog() == true)
            {
                var sb = new StringBuilder();
                sb.AppendLine("ID;Baslik;Tutar;Durum");
                foreach (Opportunity o in dgReport.ItemsSource)
                {
                    sb.AppendLine($"{o.Id};{o.Title};{o.Amount};{o.Status}");
                }
                File.WriteAllText(saveDialog.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Rapor dışa aktarıldı.");
            }
        }
    }
}