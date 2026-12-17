using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Threading;

namespace Shoe1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Uri iconUri = new Uri("pack://application:,,,/res/Icon.ico", UriKind.Absolute);
            Icon = BitmapFrame.Create(iconUri);
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            DispatcherTimer timer = new DispatcherTimer();
            timer.Interval = new TimeSpan(0, 0, 1);
            timer.Tick += (o, t) => { DateTimeNow.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"); };
            timer.Start();

            MainFrame.Navigate(new Pages.LoginPage());
        }

        public void SetCurrentUser(string fullName, bool isLoggedIn)
        {
            UserFioText.Text = fullName;
            ButtonLogout.Visibility = isLoggedIn ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ButtonBack_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
        }

        private void ButtonLogout_Click(object sender, RoutedEventArgs e)
        {
            SetCurrentUser(string.Empty, false);
            MainFrame.Navigate(new Pages.LoginPage());
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            ButtonBack.Visibility = MainFrame.CanGoBack ? Visibility.Visible : Visibility.Hidden;

            if (MainFrame.Content is Page page)
            {
                PageTitle.Text = string.IsNullOrWhiteSpace(page.Title) ? "ООО «Обувь»" : page.Title;
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите закрыть окно?", "Подтверждение выхода",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
            {
                e.Cancel = true;
            }
        }
    }
}
