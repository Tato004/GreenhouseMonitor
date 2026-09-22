using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media.Animation;

namespace GreenhouseMonitor
{
    public partial class SignUp : Window
    {
        private string filePath = "users.json";

        public SignUp()
        {
            InitializeComponent();
            this.Opacity = 0;
            DoubleAnimation fade = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(0.5));
            this.BeginAnimation(Window.OpacityProperty, fade);
        }

        private void SignUp_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();
            string password = PasswordBox.Visibility == System.Windows.Visibility.Visible
                ? PasswordBox.Password
                : PasswordTextBox.Text;
            string confirmPassword = ConfirmPasswordBox.Visibility == System.Windows.Visibility.Visible
                ? ConfirmPasswordBox.Password
                : ConfirmPasswordTextBox.Text;

            if (username == "" || email == "" || password == "")
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show("Please enter a valid email address!");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match!");
                return;
            }

            List<UserAccount> users = new List<UserAccount>();

            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                users = JsonSerializer.Deserialize<List<UserAccount>>(json) ?? new List<UserAccount>();

                foreach (var u in users)
                {
                    if (u.Username == username)
                    {
                        MessageBox.Show("Username already taken!");
                        return;
                    }
                    if (u.Email.Equals(email, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("An account with this email already exists!");
                        return;
                    }
                }
            }

            string hashedPassword = HashPassword(password);
            users.Add(new UserAccount { Username = username, Email = email, PasswordHash = hashedPassword });

            string updatedJson = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, updatedJson);

            MessageBox.Show("Account created successfully!");
            this.Close();
        }

        // Reveal password on hold
        private void RevealPassword_Down(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            PasswordTextBox.Text = PasswordBox.Password;
            PasswordBox.Visibility = System.Windows.Visibility.Collapsed;
            PasswordTextBox.Visibility = System.Windows.Visibility.Visible;
        }

        private void RevealPassword_Up(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            PasswordBox.Password = PasswordTextBox.Text;
            PasswordTextBox.Visibility = System.Windows.Visibility.Collapsed;
            PasswordBox.Visibility = System.Windows.Visibility.Visible;
        }

        private void RevealConfirm_Down(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            ConfirmPasswordTextBox.Text = ConfirmPasswordBox.Password;
            ConfirmPasswordBox.Visibility = System.Windows.Visibility.Collapsed;
            ConfirmPasswordTextBox.Visibility = System.Windows.Visibility.Visible;
        }

        private void RevealConfirm_Up(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            ConfirmPasswordBox.Password = ConfirmPasswordTextBox.Text;
            ConfirmPasswordTextBox.Visibility = System.Windows.Visibility.Collapsed;
            ConfirmPasswordBox.Visibility = System.Windows.Visibility.Visible;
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

        private static bool IsValidEmail(string email)
        {
            return Regex.IsMatch(email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                RegexOptions.IgnoreCase);
        }

        private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
                SignUp_Click(null, null);
        }
    }
}
