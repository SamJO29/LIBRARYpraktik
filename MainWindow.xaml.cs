using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace LibraryPRACTIC
{
    public partial class MainWindow : Window
    {
        private Users _currentUser;
        private List<Books> _allBooks;
        private List<string> _genres;

        public MainWindow()
        {
            InitializeComponent();
        }

        public MainWindow(Users user)
        {
            InitializeComponent();
            _currentUser = user;
            lblUser.Text = $"Пользователь: {user.Login}";
            LoadBooks();
            LoadGenres();
        }

        private void LoadBooks()
        {
            try
            {
                using (var db = new LibraryDBEntities())
                {
                    _allBooks = db.Books.ToList();
                    ApplyFiltersAndSort();
                }
                UpdateStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки книг: {ex.Message}");
            }
        }

        private void LoadGenres()
        {
            try
            {
                using (var db = new LibraryDBEntities())
                {
                    _genres = db.Books.Select(b => b.Genre).Where(g => g != null).Distinct().OrderBy(g => g).ToList();
                    cmbGenreFilter.Items.Clear();
                    cmbGenreFilter.Items.Add("Все");
                    foreach (var genre in _genres)
                    {
                        cmbGenreFilter.Items.Add(genre);
                    }
                    cmbGenreFilter.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки жанров: {ex.Message}");
            }
        }

        private void ApplyFiltersAndSort()
        {
            if (_allBooks == null) return;

            var query = _allBooks.AsEnumerable();

            string searchText = txtSearch.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(searchText))
            {
                query = query.Where(b => b.Title.ToLower().Contains(searchText) ||
                                         b.Author.ToLower().Contains(searchText));
            }

            if (cmbGenreFilter.SelectedItem != null && cmbGenreFilter.SelectedItem.ToString() != "Все")
            {
                string selectedGenre = cmbGenreFilter.SelectedItem.ToString();
                query = query.Where(b => b.Genre == selectedGenre);
            }

            string sortBy = (cmbSortBy.SelectedItem as ComboBoxItem)?.Content.ToString();
            switch (sortBy)
            {
                case "По названию (А-Я)": query = query.OrderBy(b => b.Title); break;
                case "По названию (Я-А)": query = query.OrderByDescending(b => b.Title); break;
                case "По автору (А-Я)": query = query.OrderBy(b => b.Author); break;
                case "По автору (Я-А)": query = query.OrderByDescending(b => b.Author); break;
                case "По году (возрастание)": query = query.OrderBy(b => b.Year); break;
                case "По году (убывание)": query = query.OrderByDescending(b => b.Year); break;
                default: query = query.OrderBy(b => b.Title); break;
            }

            dgBooks.ItemsSource = query.ToList();
        }

        private void UpdateStatus()
        {
            if (_allBooks != null && dgBooks.Items != null)
            {
                int totalBooks = _allBooks.Sum(b => b.TotalCopies);
                int totalAvailable = _allBooks.Sum(b => b.AvailableCopies);
                int displayed = dgBooks.Items.Count;

                lblStatus.Text = $"📚 Всего экземпляров: {totalBooks} | Доступно: {totalAvailable} | Найдено: {displayed}";
            }
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            ApplyFiltersAndSort();
            UpdateStatus();
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = "";
            cmbGenreFilter.SelectedIndex = 0;
            cmbSortBy.SelectedIndex = 0;
            ApplyFiltersAndSort();
            UpdateStatus();
        }

        private void CmbSortBy_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFiltersAndSort();
            UpdateStatus();
        }

        private void CmbGenreFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFiltersAndSort();
            UpdateStatus();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddEditBookWindow();
            if (addWindow.ShowDialog() == true) LoadBooks();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgBooks.SelectedItem as Books;
            if (selected == null)
            {
                MessageBox.Show("Выберите книгу");
                return;
            }
            var editWindow = new AddEditBookWindow(selected);
            if (editWindow.ShowDialog() == true) LoadBooks();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgBooks.SelectedItem as Books;
            if (selected == null) return;

            if (MessageBox.Show($"Удалить \"{selected.Title}\"?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    using (var db = new LibraryDBEntities())
                    {
                        var hasActiveLoans = db.Loans.Any(l => l.BookId == selected.Id && l.DateReturned == null);
                        if (hasActiveLoans)
                        {
                            MessageBox.Show("Нельзя удалить книгу, которая выдана");
                            return;
                        }
                        var book = db.Books.Find(selected.Id);
                        if (book != null)
                        {
                            db.Books.Remove(book);
                            db.SaveChanges();
                        }
                    }
                    LoadBooks();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}");
                }
            }
        }

        private void BtnReaders_Click(object sender, RoutedEventArgs e)
        {
            var readersWindow = new ReadersWindow();
            readersWindow.ShowDialog();
        }

        private void BtnLoans_Click(object sender, RoutedEventArgs e)
        {
            var loansWindow = new LoansWindow();
            loansWindow.DataChanged += () =>
            {
                Dispatcher.Invoke(() =>
                {
                    LoadBooks();
                    UpdateStatus();
                });
            };
            loansWindow.ShowDialog();
            LoadBooks();
            UpdateStatus();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Выйти?", "", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                LoginWindow loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
        }
    }
}