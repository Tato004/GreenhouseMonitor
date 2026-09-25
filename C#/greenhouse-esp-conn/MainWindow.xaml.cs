using GreenhouseMonitor.Data;
using GreenhouseMonitor.Models;
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace GreenhouseMonitor
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // The login screen always uses the clean light theme.
            // The Dashboard and other pages can still use the
            // user's selected light/dark theme.
            ThemeManager.ApplyTheme("Light");

            Opacity = 0;

            DoubleAnimation fade =
                new DoubleAnimation(
                    0,
                    1,
                    TimeSpan.FromSeconds(0.5));

            BeginAnimation(
                Window.OpacityProperty,
                fade);

            // Check if the user previously selected
            // "Stay signed in".
            if (File.Exists("staySignedIn.txt"))
            {
                string username =
                    File.ReadAllText("staySignedIn.txt").Trim();

                if (!string.IsNullOrWhiteSpace(username))
                {
                    Dashboard dashboard =
                        new Dashboard(username);

                    dashboard.Show();
                    Close();
                }
            }
        }

        public static string HashPassword(string password)
        {
            using SHA256 sha = SHA256.Create();

            byte[] bytes =
                sha.ComputeHash(
                    Encoding.UTF8.GetBytes(password));

            StringBuilder builder =
                new StringBuilder();

            foreach (byte b in bytes)
            {
                builder.Append(
                    b.ToString("x2"));
            }

            return builder.ToString();
        }

        private void Login_Click(
            object sender,
            RoutedEventArgs e)
        {
            string email =
                EmailTextBox.Text.Trim();

            string password =
                PasswordBox.Visibility == Visibility.Visible
                    ? PasswordBox.Password
                    : PasswordTextBox.Text;

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter your email and password.",
                    "Login",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            string hashedPassword =
                HashPassword(password);

            try
            {
                using AppDbContext db =
                    new AppDbContext();

                User? user =
                    db.Users.FirstOrDefault(
                        u =>
                            u.Email.ToLower() ==
                            email.ToLower() &&
                            u.PasswordHash ==
                            hashedPassword);

                if (user == null)
                {
                    MessageBox.Show(
                        "Invalid email or password!",
                        "Login",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);

                    return;
                }

                if (StaySignedInCheckBox.IsChecked == true)
                {
                    File.WriteAllText(
                        "staySignedIn.txt",
                        user.Username);
                }
                else
                {
                    if (File.Exists("staySignedIn.txt"))
                    {
                        File.Delete(
                            "staySignedIn.txt");
                    }
                }

                Dashboard dashboard =
                    new Dashboard(user.Username);

                dashboard.Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not connect to the database.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void RevealPassword_Down(
            object sender,
            MouseButtonEventArgs e)
        {
            PasswordTextBox.Text =
                PasswordBox.Password;

            PasswordBox.Visibility =
                Visibility.Collapsed;

            PasswordTextBox.Visibility =
                Visibility.Visible;
        }

        private void RevealPassword_Up(
            object sender,
            MouseButtonEventArgs e)
        {
            PasswordBox.Password =
                PasswordTextBox.Text;

            PasswordTextBox.Visibility =
                Visibility.Collapsed;

            PasswordBox.Visibility =
                Visibility.Visible;
        }

        private void SignUpText_MouseEnter(
            object sender,
            MouseEventArgs e)
        {
            SignUpText.Foreground =
                new SolidColorBrush(
                    Color.FromRgb(
                        13,
                        71,
                        161));
        }

        private void SignUpText_MouseLeave(
            object sender,
            MouseEventArgs e)
        {
            SignUpText.Foreground =
                new SolidColorBrush(
                    Color.FromRgb(
                        21,
                        101,
                        192));
        }

        private void SignUpText_Click(
            object sender,
            MouseButtonEventArgs e)
        {
            SignUp signup =
                new SignUp();

            signup.ShowDialog();
        }

        private void Window_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                Login_Click(
                    null,
                    null);
            }
        }
    }
}