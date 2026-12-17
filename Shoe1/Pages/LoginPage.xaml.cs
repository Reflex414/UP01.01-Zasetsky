using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Shoe1.Pages
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void TextBoxLogin_TextChanged(object sender, TextChangedEventArgs e)
        {
            txtHintLogin.Visibility = string.IsNullOrEmpty(TextBoxLogin.Text)
                ? Visibility.Visible
                : Visibility.Hidden;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            txtHintPass.Visibility = string.IsNullOrEmpty(PasswordBox.Password)
                ? Visibility.Visible
                : Visibility.Hidden;
        }

        private void ButtonEnter_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextBoxLogin.Text) || string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                MessageBox.Show("Введите логин и пароль!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string inputLogin = TextBoxLogin.Text.Trim();
            string inputPassword = PasswordBox.Password;

            try
            {
                using (var db = new ShoeStoreDBEntities())
                {
                    var user = db.AccountUsers
                        .Include(u => u.UserRole)
                        .FirstOrDefault(u => u.EmailLogin == inputLogin && u.PassCode == inputPassword);

                    if (user == null)
                    {
                        MessageBox.Show("Пользователь с такими данными не найден!", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    string fullName = $"{user.Surname} {user.GivenName} {user.Patronymic}".Trim();
                    string roleName = user.UserRole != null ? user.UserRole.RoleName : "Пользователь";

                    if (Application.Current.MainWindow is MainWindow mainWindow)
                    {
                        mainWindow.SetCurrentUser(fullName, true);
                    }

                    NavigationService?.Navigate(new ProductsPage(user));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ButtonGuest_Click(object sender, RoutedEventArgs e)
        {
            if (Application.Current.MainWindow is MainWindow mainWindow)
            {
                mainWindow.SetCurrentUser("Гость", true);
            }

            NavigationService?.Navigate(new ProductsPage(null));
        }
    }
}
