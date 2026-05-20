using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace LibraryPRACTIC
{
    public partial class ReadersWindow : Window
    {
        private List<Readers> _allReaders;

        public ReadersWindow()
        {
            InitializeComponent();
            LoadReaders();
        }

        private void LoadReaders()
        {
            using (var db = new LibraryDBEntities())
            {
                _allReaders = db.Readers.ToList();
                ApplySearch();
            }
        }

        private void ApplySearch()
        {
            var query = _allReaders.AsEnumerable();
            string search = txtSearch.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(r => r.FullName.ToLower().Contains(search) ||
                                        (r.Phone != null && r.Phone.ToLower().Contains(search)) ||
                                        (r.Email != null && r.Email.ToLower().Contains(search)));
            }
            dgReaders.ItemsSource = query.ToList();
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            ApplySearch();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddEditReaderWindow();
            if (addWindow.ShowDialog() == true) LoadReaders();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgReaders.SelectedItem as Readers;
            if (selected == null)
            {
                MessageBox.Show("Выберите читателя");
                return;
            }
            var editWindow = new AddEditReaderWindow(selected);
            if (editWindow.ShowDialog() == true) LoadReaders();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgReaders.SelectedItem as Readers;
            if (selected == null) return;

            using (var db = new LibraryDBEntities())
            {
                var hasActiveLoans = db.Loans.Any(l => l.ReaderId == selected.Id && l.DateReturned == null);
                if (hasActiveLoans)
                {
                    MessageBox.Show("У читателя есть невозвращённые книги");
                    return;
                }
                if (MessageBox.Show($"Удалить {selected.FullName}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    var reader = db.Readers.Find(selected.Id);
                    if (reader != null)
                    {
                        db.Readers.Remove(reader);
                        db.SaveChanges();
                    }
                }
            }
            LoadReaders();
        }
    }
}