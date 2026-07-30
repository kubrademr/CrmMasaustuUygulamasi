using System;
using System.Windows;
using CrmMasaustuUygulamasi.DataAccess;
using CrmMasaustuUygulamasi.Helpers;
using CrmMasaustuUygulamasi.Models;

namespace CrmMasaustuUygulamasi.Views
{
    public partial class TaskDetailWindow : Window
    {
        private readonly CrmTaskDAL _dal = new CrmTaskDAL();
        private readonly CrmTask? _task;

        public TaskDetailWindow(CrmTask? task)
        {
            InitializeComponent();
            _task = task;

            if (_task != null)
            {
                txtTitle.Text = _task.Title;
                txtDueDate.Text = _task.DueDate?.ToString("yyyy-MM-dd HH:mm");
                chkIsDone.IsChecked = _task.IsDone;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Başlık boş bırakılamaz.");
                return;
            }

            DateTime? dueDate = null;
            if (DateTime.TryParse(txtDueDate.Text, out DateTime parsed))
                dueDate = parsed;

            try
            {
                var t = new CrmTask
                {
                    Id = _task?.Id ?? 0,
                    Title = txtTitle.Text.Trim(),
                    DueDate = dueDate,
                    IsDone = chkIsDone.IsChecked ?? false
                };

                if (_task == null)
                    _dal.Insert(t);
                else
                    _dal.Update(t);

                this.Close();
            }
            catch (Exception ex)
            {
                Logger.LogError("Görev kaydedilemedi", ex);
                MessageBox.Show("Kayıt sırasında hata oluştu.");
            }
        }
    }
}
