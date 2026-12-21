using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BikeDrive.Pages
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (login.Length == 0 || password.Length == 0)
            {
                Helper.ShowWarning("Введите логин и пароль, либо войдите как гость.");
                return;
            }

            User user;
            try
            {
                user = Entities.GetContext().Users
                    .FirstOrDefault(u => u.Login == login && u.Password == password);
            }
            catch (Exception ex)
            {
                Helper.ShowError("Не удалось подключиться к базе данных. Проверьте, что скрипт db/schema.sql "
                    + "выполнен и строка подключения в App.config верна.\n\n" + Helper.GetFullMessage(ex));
                return;
            }

            if (user == null)
            {
                Helper.ShowError("Неверный логин или пароль. Проверьте введённые данные и попробуйте ещё раз.");
                PasswordBox.Clear();
                return;
            }

            Helper.CurrentUser = user;
            OpenProductList();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage());
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            Helper.CurrentUser = null;
            OpenProductList();
        }

        private void OpenProductList()
        {
            try
            {
                NavigationService.Navigate(new ProductListPage());
            }
            catch (Exception ex)
            {
                Helper.CurrentUser = null;
                Helper.ShowError("Не удалось открыть список товаров.\n\n" + ex);
            }
        }
    }
}
