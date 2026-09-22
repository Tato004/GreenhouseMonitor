using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace GreenhouseMonitor
{
    public class UserAccount
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
    }

    public partial class MainWindow : Window
    {
        private string filePath = "users.json";

        public MainWindow()
        {
            InitializeComponent();

            this.Opacity = 0;
            DoubleAnimation fade = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(0.5));
            this.BeginAnimation(Window.OpacityProperty, fade);

            if (File.Exists("staySignedIn.txt"))
            {
                string username = File.ReadAllText("staySignedIn.txt");
                Dashboard dashboard = new Dashboard(username);
                dashboard.Show();
                this.Close();
            }
        }

        public static string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailTextBox.Text.Trim();
            string password = PasswordBox.Visibility == Visibility.Visible
                ? PasswordBox.Password
                : PasswordTextBox.Text;
            string hashedPassword = HashPassword(password);

            if (!File.Exists(filePath))
            {
                MessageBox.Show("No users found. Please sign up.");
                return;
            }

            string json = File.ReadAllText(filePath);
            var users = JsonSerializer.Deserialize<List<UserAccount>>(json) ?? new List<UserAccount>();

            foreach (var u in users)
            {
                if (u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && u.PasswordHash == hashedPassword)
                {
                    if (StaySignedInCheckBox.IsChecked == true)
                        File.WriteAllText("staySignedIn.txt", u.Username);

                    Dashboard dashboard = new Dashboard(u.Username);
                    dashboard.Show();
                    this.Close();
                    return;
                }
            }

            MessageBox.Show("Invalid email or password!");
        }

        private void RevealPassword_Down(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            PasswordTextBox.Text = PasswordBox.Password;
            PasswordBox.Visibility = Visibility.Collapsed;
            PasswordTextBox.Visibility = Visibility.Visible;
        }

        private void RevealPassword_Up(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            PasswordBox.Password = PasswordTextBox.Text;
            PasswordTextBox.Visibility = Visibility.Collapsed;
            PasswordBox.Visibility = Visibility.Visible;
        }

        private void SignUpText_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {
            SignUpText.Foreground = new SolidColorBrush(Color.FromRgb(13, 71, 161));
        }

        private void SignUpText_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            SignUpText.Foreground = new SolidColorBrush(Color.FromRgb(21, 101, 192));
        }

        private void SignUpText_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            SignUp signup = new SignUp();
            signup.ShowDialog();
        }

        private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
                Login_Click(null, null);
        }
    }
}
