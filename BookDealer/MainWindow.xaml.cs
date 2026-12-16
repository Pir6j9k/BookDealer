using BookDealer.Pages.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BookDealer
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Core.MainWindow = this;
            Core.MainFrame = MainFrame;


            AdminBtn.Visibility = Core.CurrentUser?.Role?.RoleName == "Администратор"
                ? Visibility.Visible
                : Visibility.Collapsed;
            MainFrame.Navigate(new Pages.Books.CatalogPage());
        }

        private void ThemeChangeBtn_Click(object sender, RoutedEventArgs e)
        {
            ThemeManager.SwitchTheme();
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (e.Content is Page page && !string.IsNullOrWhiteSpace(page.Title)) 
            {
                LogoPanel.Visibility = Visibility.Collapsed;
                PageTitleText.Text = page.Title;
                PageTitleText.Visibility = Visibility.Visible;
            }
            else
            {
                LogoPanel.Visibility= Visibility.Visible;
                PageTitleText.Visibility= Visibility.Collapsed;
            }
            bool isCatalog = e.Content is Pages.Books.CatalogPage;
            SearchBorder.Visibility = isCatalog ? Visibility.Visible : Visibility.Collapsed;
            SearchTb.Text = "";

            FavBtn.Tag = e.Content is Pages.Profile.FavoriteBooksPage;
            CartBtn.Tag = e.Content is Pages.Profile.CartPage;
            ProfileBtn.Tag = e.Content is Pages.Profile.ProfilePage || e.Content is Pages.Auth.RegisterPage;
            AdminBtn.Tag = e.Content is Pages.Admin.AdminPage;
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = new TimeSpan(0, 0, 1);
            timer.IsEnabled = true;
            timer.Tick += (o, t) => {
                DateTimeNow.Text = DateTime.Now.ToString();
            };
            timer.Start();
        }
        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack) MainFrame.GoBack(); 
        }

        private void FavBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Pages.Profile.FavoriteBooksPage());
        }

        private void AdminBtn_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser?.Role?.RoleName != "Администратор")
                return;

            MainFrame.Navigate(new Pages.Admin.AdminPage());
        }

        private void CartBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Pages.Profile.CartPage());
        }

        private void ProfileBtn_Click(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser == null || Core.CurrentUser.Role?.RoleName == "Гость")
            {
                var registrationWindow = new AuthWindow(openRegistration: true);
                Application.Current.MainWindow = registrationWindow;
                registrationWindow.Show();
                Closing -= Window_Closing;
                Close();
            }
            else 
                MainFrame.Navigate(new Pages.Profile.ProfilePage());
        }

        private void ExitBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show( "Выйти из профиля?", "Выход", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            Core.CurrentUser = null;
            AuthWindow auth = new AuthWindow();
            Application.Current.MainWindow = auth;
            auth.Show();

            // При обычном закрытии MainWindow показывает диалог подтверждения.
            // При переходе на авторизацию закрываем его без дополнительного вопроса.
            Closing -= Window_Closing;
            Close();
        }
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (MessageBox.Show("Закрыть приложение?", "Выход", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                e.Cancel = true;
        }

        private void SearchTb_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (MainFrame?.Content is Pages.Books.CatalogPage catalog)
                catalog.ApplySearch(SearchTb.Text);
        }
    }
}
