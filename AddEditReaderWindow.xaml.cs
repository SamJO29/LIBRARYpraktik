using System;
using System.Windows;

namespace LibraryPRACTIC
{
    public partial class AddEditReaderWindow : Window
    {
        private Readers _editingReader;
        private bool _isEditMode;

        public AddEditReaderWindow(Readers reader = null)
        {
            InitializeComponent();
            if (reader != null)
            {
                _isEditMode = true;
                _editingReader = reader;
                txtFullName.Text = reader.FullName;
                txtPhone.Text = reader.Phone;
                txtEmail.Text = reader.Email;
                Title = "✏️ Редактирование читателя";
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО");
                return;
            }

            using (var db = new LibraryDBEntities())
            {
                if (_isEditMode)
                {
                    var reader = db.Readers.Find(_editingReader.Id);
                    if (reader != null)
                    {
                        reader.FullName = txtFullName.Text;
                        reader.Phone = txtPhone.Text;
                        reader.Email = txtEmail.Text;
                    }
                }
                else
                {
                    db.Readers.Add(new Readers
                    {
                        FullName = txtFullName.Text,
                        Phone = txtPhone.Text,
                        Email = txtEmail.Text,
                        RegistrationDate = DateTime.Now
                    });
                }
                db.SaveChanges();
            }
            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}