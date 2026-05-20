using System;
using System.Windows;

namespace LibraryPRACTIC
{
    public partial class AddEditBookWindow : Window
    {
        private Books _editingBook;
        private bool _isEditMode;

        public AddEditBookWindow(Books book = null)
        {
            InitializeComponent();
            if (book != null)
            {
                _isEditMode = true;
                _editingBook = book;
                LoadData();
                Title = "✏️ Редактирование книги";
            }
        }

        private void LoadData()
        {
            txtTitle.Text = _editingBook.Title;
            txtAuthor.Text = _editingBook.Author;
            txtISBN.Text = _editingBook.ISBN;
            txtYear.Text = _editingBook.Year.ToString();
            txtGenre.Text = _editingBook.Genre;
            txtTotalCopies.Text = _editingBook.TotalCopies.ToString();
        }

        private bool Validate()
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Введите автора");
                return false;
            }
            if (!int.TryParse(txtYear.Text, out int year) || year < 0 || year > DateTime.Now.Year)
            {
                MessageBox.Show("Некорректный год");
                return false;
            }
            if (!int.TryParse(txtTotalCopies.Text, out int copies) || copies < 0)
            {
                MessageBox.Show("Некорректное количество");
                return false;
            }
            return true;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return;

            using (var db = new LibraryDBEntities())
            {
                if (_isEditMode)
                {
                    var book = db.Books.Find(_editingBook.Id);
                    if (book != null)
                    {
                        int diff = int.Parse(txtTotalCopies.Text) - book.TotalCopies;
                        book.Title = txtTitle.Text;
                        book.Author = txtAuthor.Text;
                        book.ISBN = txtISBN.Text;
                        book.Year = int.Parse(txtYear.Text);
                        book.Genre = txtGenre.Text;
                        book.TotalCopies = int.Parse(txtTotalCopies.Text);
                        book.AvailableCopies += diff;
                        if (book.AvailableCopies < 0) book.AvailableCopies = 0;
                    }
                }
                else
                {
                    db.Books.Add(new Books
                    {
                        Title = txtTitle.Text,
                        Author = txtAuthor.Text,
                        ISBN = txtISBN.Text,
                        Year = int.Parse(txtYear.Text),
                        Genre = txtGenre.Text,
                        TotalCopies = int.Parse(txtTotalCopies.Text),
                        AvailableCopies = int.Parse(txtTotalCopies.Text)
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