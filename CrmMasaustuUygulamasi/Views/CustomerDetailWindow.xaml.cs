using System.Windows;
using CrmMasaustuUygulamasi.DataAccess;
using CrmMasaustuUygulamasi.Helpers;
using CrmMasaustuUygulamasi.Models;

namespace CrmMasaustuUygulamasi.Views
{
    public partial class CustomerDetailWindow : Window
    {
        private readonly CustomerDAL _dal = new CustomerDAL();
        private readonly Customer? _customer;

        // customer null ise "yeni kayıt", doluysa "düzenleme" modu
        public CustomerDetailWindow(Customer customer)
        {
            InitializeComponent();
            _customer = customer;

            if (_customer != null)
            {
                txtCompanyName.Text = _customer.CompanyName;
                txtTaxNumber.Text = _customer.TaxNumber;
                txtPhone.Text = _customer.Phone;
                txtEmail.Text = _customer.Email;
                txtAddress.Text = _customer.Address;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCompanyName.Text))
            {
                MessageBox.Show("Firma adı boş bırakılamaz.");
                return;
            }

            try
            {
                var c = new Customer
                {
                    Id = _customer?.Id ?? 0,
                    CompanyName = txtCompanyName.Text.Trim(),
                    TaxNumber = txtTaxNumber.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Address = txtAddress.Text.Trim()
                };

                if (_customer == null)
                    _dal.Insert(c);
                else
                    _dal.Update(c);

                this.Close();
            }
            catch (System.Exception ex)
            {
                Logger.LogError("Müşteri kaydedilemedi", ex);
                MessageBox.Show("Kayıt sırasında hata oluştu.");
            }
        }
    }
}