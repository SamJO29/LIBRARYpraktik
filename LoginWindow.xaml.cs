using System;
using System.Linq;
using System.Windows;

namespace LibraryPRACTIC
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Введите логин и пароль";
                return;
            }

            try
            {
                using (var db = new LibraryDBEntities())
                {
                    var user = db.Users.FirstOrDefault(u => u.Login == login && u.PasswordHash == password);
                    if (user != null)
                    {
                        MainWindow main = new MainWindow(user);
                        main.Show();
                        this.Close();
                    }
                    else
                    {
                        lblError.Text = "Неверный логин или пароль";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow registerWindow = new RegisterWindow();
            registerWindow.Show();
            this.Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            if (Application.Current.Windows.Count == 0)
            {
                Application.Current.Shutdown();
            }
        }
    }
}