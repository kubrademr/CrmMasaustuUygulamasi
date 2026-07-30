using System.IO;
using System.Text;
using System.Windows;
using Microsoft.Win32;
using CrmMasaustuUygulamasi.DataAccess;
using CrmMasaustuUygulamasi.Helpers;
using CrmMasaustuUygulamasi.Models;

namespace CrmMasaustuUygulamasi.Views
{
    public partial class TaskReportWindow : Window
    {
        private readonly CrmTaskDAL _dal = new CrmTaskDAL();

        public TaskReportWindow()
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
                Logger.LogError("Görev raporu yüklenemedi", ex);
                MessageBox.Show("Veriler yüklenemedi. Bağlantıyı kontrol edin.");
            }
        }

        private void btnExportCsv_Click(object sender, RoutedEventArgs e)
        {
            var saveDialog = new SaveFileDialog { Filter = "CSV Dosyası|*.csv", FileName = "gorev_raporu.csv" };
            if (saveDialog.ShowDialog() == true)
            {
                var sb = new StringBuilder();
                sb.AppendLine("ID;Baslik;SonTarih;Tamamlandi");
                foreach (CrmTask t in dgReport.ItemsSource)
                {
                    sb.AppendLine($"{t.Id};{t.Title};{t.DueDate};{t.IsDone}");
                }
                File.WriteAllText(saveDialog.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Rapor dışa aktarıldı.");
            }
        }
    }
}