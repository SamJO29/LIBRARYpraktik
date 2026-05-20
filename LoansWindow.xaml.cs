using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace LibraryPRACTIC
{
    public partial class LoansWindow : Window
    {
        public event Action DataChanged;

        public LoansWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new LibraryDBEntities())
            {
                cmbBooks.ItemsSource = db.Books.Where(b => b.AvailableCopies > 0).ToList();
                cmbReaders.ItemsSource = db.Readers.ToList();

                var activeLoans = db.Loans
                    .Where(l => l.DateReturned == null)
                    .Select(l => new
                    {
                        l.Id,
                        l.DateTaken,
                        BookTitle = db.Books.Where(b => b.Id == l.BookId).Select(b => b.Title).FirstOrDefault(),
                        ReaderName = db.Readers.Where(r => r.Id == l.ReaderId).Select(r => r.FullName).FirstOrDefault()
                    })
                    .ToList();

                dgActiveLoans.ItemsSource = activeLoans;
            }
        }

        private void BtnIssue_Click(object sender, RoutedEventArgs e)
        {
            if (cmbBooks.SelectedItem == null)
            {
                MessageBox.Show("Выберите книгу");
                return;
            }

            if (cmbReaders.SelectedItem == null)
            {
                MessageBox.Show("Выберите читателя");
                return;
            }

            var selectedBook = cmbBooks.SelectedItem as Books;
            var selectedReader = cmbReaders.SelectedItem as Readers;

            using (var db = new LibraryDBEntities())
            {
                var book = db.Books.Find(selectedBook.Id);
                if (book == null || book.AvailableCopies <= 0)
                {
                    MessageBox.Show("Книга недоступна");
                    return;
                }

                var loan = new Loans
                {
                    BookId = book.Id,
                    ReaderId = selectedReader.Id,
                    DateTaken = DateTime.Now,
                    DateReturned = null
                };

                db.Loans.Add(loan);
                book.AvailableCopies--;
                db.SaveChanges();

                MessageBox.Show($"Книга \"{book.Title}\" выдана");
                LoadData();
                DataChanged?.Invoke();
            }
        }

        private void BtnReturn_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag == null) return;

            int loanId = (int)button.Tag;

            using (var db = new LibraryDBEntities())
            {
                var loan = db.Loans.Find(loanId);
                if (loan != null && loan.DateReturned == null)
                {
                    loan.DateReturned = DateTime.Now;
                    var book = db.Books.Find(loan.BookId);
                    if (book != null) book.AvailableCopies++;
                    db.SaveChanges();
                    MessageBox.Show("Книга возвращена");
                    LoadData();
                    DataChanged?.Invoke();
                }
            }
        }
    }
}