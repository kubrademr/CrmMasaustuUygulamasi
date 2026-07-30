using System.Windows;
using CrmMasaustuUygulamasi.DataAccess;
using CrmMasaustuUygulamasi.Helpers;
using CrmMasaustuUygulamasi.Models;

namespace CrmMasaustuUygulamasi.Views
{
    public partial class OpportunityDetailWindow : Window
    {
        private readonly OpportunityDAL _dal = new OpportunityDAL();
        private readonly Opportunity? _opportunity;

        public OpportunityDetailWindow(Opportunity opportunity)
        {
            InitializeComponent();
            _opportunity = opportunity;

            if (_opportunity != null)
            {
                txtCustomerId.Text = _opportunity.CustomerId.ToString();
                txtTitle.Text = _opportunity.Title;
                txtAmount.Text = _opportunity.Amount.ToString();
                txtStatus.Text = _opportunity.Status;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || !int.TryParse(txtCustomerId.Text, out int customerId))
            {
                MessageBox.Show("Başlık boş olamaz ve Müşteri ID sayı olmalı.");
                return;
            }

            decimal.TryParse(txtAmount.Text, out decimal amount);

            try
            {
                var o = new Opportunity
                {
                    Id = _opportunity?.Id ?? 0,
                    CustomerId = customerId,
                    Title = txtTitle.Text.Trim(),
                    Amount = amount,
                    Status = string.IsNullOrWhiteSpace(txtStatus.Text) ? "Beklemede" : txtStatus.Text.Trim()
                };

                if (_opportunity == null)
                    _dal.Insert(o);
                else
                    _dal.Update(o);

                this.Close();
            }
            catch (System.Exception ex)
            {
                Logger.LogError("Fırsat kaydedilemedi", ex);
                MessageBox.Show("Kayıt sırasında hata oluştu.");
            }
        }
    }
}