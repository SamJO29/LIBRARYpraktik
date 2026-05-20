using System;
using System.Linq;
using System.Windows;

namespace LibraryPRACTIC
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;
            string confirmPassword = txtConfirmPassword.Password;

            if (string.IsNullOrEmpty(login))
            {
                lblError.Text = "Введите логин";
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                lblError.Text = "Введите пароль";
                return;
            }

            if (password != confirmPassword)
            {
                lblError.Text = "Пароли не совпадают";
                return;
            }

            if (password.Length < 3)
            {
                lblError.Text = "Пароль должен быть не менее 3 символов";
                return;
            }

            try
            {
                using (var db = new LibraryDBEntities())
                {
                    if (db.Users.Any(u => u.Login == login))
                    {
                        lblError.Text = "Логин уже существует";
                        return;
                    }

                    var newUser = new Users
                    {
                        Login = login,
                        PasswordHash = password
                    };

                    db.Users.Add(newUser);
                    db.SaveChanges();

                    MessageBox.Show("Регистрация успешна!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    LoginWindow loginWindow = new LoginWindow();
                    loginWindow.Show();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void BtnGoToLogin_Click(object sender, RoutedEventArgs e)
        {
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}