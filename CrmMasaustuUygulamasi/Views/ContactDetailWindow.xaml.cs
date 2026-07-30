using System.Windows;
using CrmMasaustuUygulamasi.DataAccess;
using CrmMasaustuUygulamasi.Helpers;
using CrmMasaustuUygulamasi.Models;

namespace CrmMasaustuUygulamasi.Views
{
    public partial class ContactDetailWindow : Window
    {
        private readonly ContactDAL _dal = new ContactDAL();
        private readonly Contact? _contact;

        public ContactDetailWindow(Contact contact)
        {
            InitializeComponent();
            _contact = contact;

            if (_contact != null)
            {
                txtCustomerId.Text = _contact.CustomerId.ToString();
                txtContactName.Text = _contact.ContactName;
                txtNote.Text = _contact.Note;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtContactName.Text) || !int.TryParse(txtCustomerId.Text, out int customerId))
            {
                MessageBox.Show("Görüşülen kişi boş olamaz ve Müşteri ID sayı olmalı.");
                return;
            }

            try
            {
                var c = new Contact
                {
                    Id = _contact?.Id ?? 0,
                    CustomerId = customerId,
                    ContactName = txtContactName.Text.Trim(),
                    Note = txtNote.Text.Trim()
                };

                if (_contact == null)
                    _dal.Insert(c);
                else
                    _dal.Update(c);

                this.Close();
            }
            catch (System.Exception ex)
            {
                Logger.LogError("Görüşme notu kaydedilemedi", ex);
                MessageBox.Show("Kayıt sırasında hata oluştu.");
            }
        }
    }
}