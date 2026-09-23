using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace GreenhouseMonitor
{
    public partial class Dashboard : Window
    {
        private string currentUsername;


    public Dashboard(string username)
        {
            InitializeComponent();

            currentUsername = username;

            ProfileUsername.Text = currentUsername;

            NavUsernameText.Text = currentUsername;


            // Open Home page first.
            MainFrame.Navigate(new HomePage());


            // Window fade-in animation.
            this.Opacity = 0;

            DoubleAnimation fade =
                new DoubleAnimation(
                    0,
                    1,
                    TimeSpan.FromSeconds(0.5));

            this.BeginAnimation(
                Window.OpacityProperty,
                fade);


            // Load saved profile picture.
            string photoPathFile =
                $"{currentUsername}_photo.txt";


            if (System.IO.File.Exists(photoPathFile))
            {
                string path =
                    System.IO.File.ReadAllText(photoPathFile);


                var btn = ProfileButton;


                var ellipse =
                    (Ellipse)btn.Template.FindName(
                        "ProfileImage",
                        btn);


                var brush =
                    (ImageBrush)btn.Template.FindName(
                        "TopProfileBrush",
                        btn);


                var icon =
                    (TextBlock)btn.Template.FindName(
                        "DefaultIcon",
                        btn);


                if (ellipse != null &&
                    brush != null &&
                    icon != null)
                {
                    try
                    {
                        brush.ImageSource =
                            new System.Windows.Media.Imaging.BitmapImage(
                                new Uri(path));

                        ellipse.Visibility =
                            Visibility.Visible;

                        icon.Visibility =
                            Visibility.Collapsed;
                    }
                    catch
                    {
                        // Ignore invalid profile image.
                    }
                }
            }
        }


        // =========================
        // HOME
        // =========================
        private void Home_Click(
            object sender,
            RoutedEventArgs e)
        {
            MainFrame.Navigate(
                new HomePage());
        }


        // =========================
        // PROFILE
        // =========================
        private void Profile_Open_Click(
            object sender,
            System.Windows.Input.MouseButtonEventArgs e)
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
            System.Windows.Input.MouseButtonEventArgs e)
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
            System.Windows.Input.MouseButtonEventArgs e)
        {
            if (System.IO.File.Exists(
                "staySignedIn.txt"))
            {
                System.IO.File.Delete(
                    "staySignedIn.txt");
            }


            MainWindow login =
                new MainWindow();

            login.Show();

            this.Close();
        }


        // =========================
        // PROFILE HOVER
        // =========================
        private void ProfileArea_MouseEnter(
            object sender,
            System.Windows.Input.MouseEventArgs e)
        {
            // Hover handled by XAML.
        }


        private void ProfileArea_MouseLeave(
            object sender,
            System.Windows.Input.MouseEventArgs e)
        {
            // Hover handled by XAML.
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
                (TranslateTransform)
                PopupBorder.RenderTransform;


            DoubleAnimation slide =
                new DoubleAnimation(
                    -10,
                    0,
                    TimeSpan.FromMilliseconds(200));


            transform.BeginAnimation(
                TranslateTransform.YProperty,
                slide);
        }


        // =========================
        // POPUP HOVER
        // =========================
        private void PopupItem_MouseEnter(
            object sender,
            System.Windows.Input.MouseEventArgs e)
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
            System.Windows.Input.MouseEventArgs e)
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
            System.Windows.Input.MouseEventArgs e)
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
            System.Windows.Input.MouseEventArgs e)
        {
            if (sender is Border border)
            {
                border.Background =
                    Brushes.Transparent;
            }
        }
    }


}
