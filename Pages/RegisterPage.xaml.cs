using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace BikeDrive.Pages
{
    public partial class RegisterPage : Page
    {
        private const string ClientRoleName = "Авторизированный клиент";

        public RegisterPage()
        {
            InitializeComponent();
        }

        // В ФИО разрешены только буквы, пробел и дефис
        private void FullName_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, @"^[А-Яа-яЁё\- ]+$");
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string fullName = Regex.Replace(FullNameTextBox.Text.Trim(), @"\s+", " ");
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;

            string errors = Validate(fullName, login, password);
            if (errors.Length > 0)
            {
                Helper.ShowError("Исправьте ошибки и повторите регистрацию:\n\n" + errors);
                return;
            }

            try
            {
                var db = Entities.GetContext();
                var role = db.Roles.First(r => r.Name == ClientRoleName);
                var user = new User
                {
                    FullName = fullName,
                    Login = login,
                    Password = password,
                    RoleId = role.RoleId,
                    Role = role
                };
                db.Users.Add(user);
                db.SaveChanges();

                // После регистрации пользователь сразу входит в систему
                Helper.CurrentUser = user;
                Helper.ShowInfo("Регистрация прошла успешно. Добро пожаловать, " + fullName + "!");
                NavigationService.Navigate(new ProductListPage());
            }
            catch (Exception ex)
            {
                Helper.ShowError("Не удалось зарегистрировать пользователя.\n\n" + Helper.GetFullMessage(ex));
            }
        }

        private string Validate(string fullName, string login, string password)
        {
            string errors = "";

            if (!Regex.IsMatch(fullName, @"^[А-Яа-яЁё\-]+( [А-Яа-яЁё\-]+){1,3}$"))
            {
                errors += "- Введите ФИО русскими буквами: минимум фамилия и имя через пробел.\n";
            }

            if (login.Length < 3 || login.Contains(" "))
            {
                errors += "- Логин должен содержать не менее 3 символов и не содержать пробелов.\n";
            }
            else if (Entities.GetContext().Users.Any(u => u.Login == login))
            {
                errors += "- Пользователь с таким логином уже существует. Придумайте другой логин.\n";
            }

            if (password.Length < 6)
            {
                errors += "- Пароль должен содержать не менее 6 символов.\n";
            }
            else if (password != PasswordRepeatBox.Password)
            {
                errors += "- Пароли не совпадают. Введите одинаковый пароль в обоих полях.\n";
            }

            return errors;
        }
    }
}
