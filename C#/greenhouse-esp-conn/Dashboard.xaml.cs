using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace GreenhouseMonitor
{
    public partial class Dashboard : Window
    {
        private readonly string currentUsername;

        public Dashboard(string username)
        {
            InitializeComponent();

            currentUsername = username;

            ProfileUsername.Text = currentUsername;
            NavUsernameText.Text = currentUsername;

            // Apply saved theme
            ThemeManager.ApplySavedTheme();

            // Open Home page first
            MainFrame.Navigate(new HomePage());

            // Window fade-in animation
            Opacity = 0;

            DoubleAnimation fade =
                new DoubleAnimation(
                    0,
                    1,
                    TimeSpan.FromSeconds(0.5));

            BeginAnimation(
                Window.OpacityProperty,
                fade);

            // Load saved profile picture
            LoadProfilePicture();
        }


        // =========================
        // PROFILE PICTURE
        // =========================

        private void LoadProfilePicture()
        {
            string photoPathFile =
                $"{currentUsername}_photo.txt";

            if (!File.Exists(photoPathFile))
                return;

            try
            {
                string path =
                    File.ReadAllText(photoPathFile).Trim();

                if (string.IsNullOrWhiteSpace(path) ||
                    !File.Exists(path))
                {
                    return;
                }

                BitmapImage image =
                    new BitmapImage();

                image.BeginInit();

                image.UriSource =
                    new Uri(path, UriKind.Absolute);

                // The picture is displayed at roughly 38x38.
                // Decode it slightly larger so it stays sharp
                // without unnecessarily loading a huge image.
                image.DecodePixelWidth = 152;

                image.CacheOption =
                    BitmapCacheOption.OnLoad;

                image.EndInit();

                image.Freeze();

                ImageBrush brush =
                    new ImageBrush(image);

                brush.Stretch =
                    Stretch.UniformToFill;

                brush.AlignmentX =
                    AlignmentX.Center;

                brush.AlignmentY =
                    AlignmentY.Center;

                brush.Freeze();

                ProfileImage.Fill = brush;

                DefaultIcon.Visibility =
                    Visibility.Collapsed;
            }
            catch
            {
                // Ignore invalid profile picture.
            }
        }


        // =========================
        // HOME
        // =========================

        private void Home_Click(
            object sender,
            RoutedEventArgs e)
        {
            ProfilePopup.IsOpen = false;

            MainFrame.Navigate(
                new HomePage());
        }


        // =========================
        // MY GARDEN
        // =========================

        private void MyGarden_Click(
       object sender,
       RoutedEventArgs e)
        {
            ProfilePopup.IsOpen = false;

            MainFrame.Navigate(
                new MyGardenPage(currentUsername));
        }

        // =========================
        // MEASUREMENTS
        // =========================

        private void Measurements_Click(
       object sender,
       RoutedEventArgs e)
        {
            ProfilePopup.IsOpen = false;

            MainFrame.Navigate(
                new MeasurementsPage(currentUsername));
        }


        // =========================
        // GROWING CALENDAR
        // =========================

        private void Calendar_Click(
            object sender,
            RoutedEventArgs e)
        {
            ProfilePopup.IsOpen = false;

            MainFrame.Navigate(
                new GrowingCalendarPage());
        }


        // =========================
        // PROFILE BUTTON
        // =========================

        private void ProfileButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            ProfilePopup.IsOpen = true;

            DoubleAnimation fade =
                new DoubleAnimation(
                    0,
                    1,
                    TimeSpan.FromMilliseconds(200));

            PopupBorder.BeginAnimation(
                UIElement.OpacityProperty,
                fade);

            TranslateTransform transform =
                PopupBorder.RenderTransform
                as TranslateTransform;

            if (transform != null)
            {
                DoubleAnimation slide =
                    new DoubleAnimation(
                        -10,
                        0,
                        TimeSpan.FromMilliseconds(200));

                transform.BeginAnimation(
                    TranslateTransform.YProperty,
                    slide);
            }
        }


        // =========================
        // PROFILE
        // =========================

        private void Profile_Open_Click(
            object sender,
            RoutedEventArgs e)
        {
            ProfilePopup.IsOpen = false;

            MainFrame.Navigate(
                new ProfilePage(currentUsername));
        }


        // =========================
        // SETTINGS
        // =========================

        private void Settings_Open_Click(
            object sender,
            RoutedEventArgs e)
        {
            ProfilePopup.IsOpen = false;

            MainFrame.Navigate(
                new SettingsPage());
        }


        // =========================
        // LOGOUT
        // =========================

        private void Logout_Click(
            object sender,
            RoutedEventArgs e)
        {
            ProfilePopup.IsOpen = false;

            if (File.Exists("staySignedIn.txt"))
            {
                File.Delete("staySignedIn.txt");
            }

            MainWindow login =
                new MainWindow();

            login.Show();

            Close();
        }


        // =========================
        // POPUP HOVER
        // =========================

        private void PopupItem_MouseEnter(
            object sender,
            MouseEventArgs e)
        {
            if (sender is Border border)
            {
                border.Background =
                    new SolidColorBrush(
                        Color.FromRgb(
                            232,
                            245,
                            233));
            }
        }


        private void PopupItem_MouseLeave(
            object sender,
            MouseEventArgs e)
        {
            if (sender is Border border)
            {
                border.Background =
                    Brushes.Transparent;
            }
        }


        // =========================
        // LOGOUT HOVER
        // =========================

        private void LogoutItem_MouseEnter(
            object sender,
            MouseEventArgs e)
        {
            if (sender is Border border)
            {
                border.Background =
                    new SolidColorBrush(
                        Color.FromRgb(
                            255,
                            235,
                            238));
            }
        }


        private void LogoutItem_MouseLeave(
            object sender,
            MouseEventArgs e)
        {
            if (sender is Border border)
            {
                border.Background =
                    Brushes.Transparent;
            }
        }
    }
}