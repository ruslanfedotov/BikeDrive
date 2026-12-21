using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace BikeDrive
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LogoImage.Source = Helper.LoadImage("images\\icon.png");
            SetWindowIcon();
            MainFrame.Navigate(new Pages.LoginPage());
        }

        private void SetWindowIcon()
        {
            try
            {
                string iconPath = System.IO.Path.Combine(Helper.BaseDirectory, "images\\icon.ico");
                Icon = BitmapFrame.Create(new Uri(iconPath, UriKind.Absolute));
            }
            catch (Exception)
            {
                // Без иконки окна приложение работает так же
            }
        }

        // После каждого перехода обновляем заголовок, ФИО и кнопки
        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            var page = MainFrame.Content as Page;
            string title = page != null ? page.Title : "";
            PageTitleText.Text = title;
            Title = "ВелосипедДрайв - " + title;

            bool isStartPage = page is Pages.LoginPage || page is Pages.ProductListPage;
            BackButton.IsEnabled = MainFrame.CanGoBack && !isStartPage;
            BackButton.Visibility = page is Pages.LoginPage ? Visibility.Collapsed : Visibility.Visible;

            bool loggedIn = !(page is Pages.LoginPage || page is Pages.RegisterPage);
            LogoutButton.Visibility = loggedIn ? Visibility.Visible : Visibility.Collapsed;
            UserNameText.Text = Helper.CurrentUser != null && loggedIn ? Helper.CurrentUser.FullName : "";
            if (Helper.CurrentUser == null && loggedIn)
            {
                UserNameText.Text = "Гость";
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Helper.Confirm("Вы действительно хотите выйти на экран входа?"))
            {
                return;
            }
            Helper.CurrentUser = null;
            Cart.Clear();
            while (MainFrame.CanGoBack)
            {
                MainFrame.RemoveBackEntry();
            }
            MainFrame.Navigate(new Pages.LoginPage());
        }
    }
}
