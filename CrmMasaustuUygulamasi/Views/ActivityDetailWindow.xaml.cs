using System.Windows;
using CrmMasaustuUygulamasi.DataAccess;
using CrmMasaustuUygulamasi.Helpers;
using CrmMasaustuUygulamasi.Models;

namespace CrmMasaustuUygulamasi.Views
{
    public partial class ActivityDetailWindow : Window
    {
        private readonly ActivityDAL _dal = new ActivityDAL();
        private readonly Activity? _activity;

        public ActivityDetailWindow(Activity activity)
        {
            InitializeComponent();
            _activity = activity;

            if (_activity != null)
            {
                txtCustomerId.Text = _activity.CustomerId.ToString();
                txtActivityType.Text = _activity.ActivityType;
                txtDescription.Text = _activity.Description;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtActivityType.Text) || !int.TryParse(txtCustomerId.Text, out int customerId))
            {
                MessageBox.Show("Aktivite türü boş olamaz ve Müşteri ID sayı olmalı.");
                return;
            }

            try
            {
                var a = new Activity
                {
                    Id = _activity?.Id ?? 0,
                    CustomerId = customerId,
                    ActivityType = txtActivityType.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };

                if (_activity == null)
                    _dal.Insert(a);
                else
                    _dal.Update(a);

                this.Close();
            }
            catch (System.Exception ex)
            {
                Logger.LogError("Aktivite kaydedilemedi", ex);
                MessageBox.Show("Kayıt sırasında hata oluştu.");
            }
        }
    }
}