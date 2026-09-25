using GreenhouseMonitor.Data;
using GreenhouseMonitor.Models;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media.Animation;

namespace GreenhouseMonitor
{
    public partial class SignUp : Window
    {
        public SignUp()
        {
            InitializeComponent();

            Opacity = 0;

            DoubleAnimation fade =
                new DoubleAnimation(
                    0,
                    1,
                    TimeSpan.FromSeconds(0.5));

            BeginAnimation(
                Window.OpacityProperty,
                fade);
        }

        private void SignUp_Click(
            object sender,
            RoutedEventArgs e)
        {
            string username =
                UsernameTextBox.Text.Trim();

            string email =
                EmailTextBox.Text.Trim();

            string password =
                PasswordBox.Visibility == Visibility.Visible
                    ? PasswordBox.Password
                    : PasswordTextBox.Text;

            string confirmPassword =
                ConfirmPasswordBox.Visibility == Visibility.Visible
                    ? ConfirmPasswordBox.Password
                    : ConfirmPasswordTextBox.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please fill all fields!",
                    "Sign Up",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (!IsValidEmail(email))
            {
                MessageBox.Show(
                    "Please enter a valid email address!",
                    "Sign Up",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show(
                    "Passwords do not match!",
                    "Sign Up",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            try
            {
                using AppDbContext db =
                    new AppDbContext();

                // Check username
                bool usernameExists =
                    db.Users.Any(
                        u => u.Username.ToLower() ==
                             username.ToLower());

                if (usernameExists)
                {
                    MessageBox.Show(
                        "Username already taken!",
                        "Sign Up",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                // Check email
                bool emailExists =
                    db.Users.Any(
                        u => u.Email.ToLower() ==
                             email.ToLower());

                if (emailExists)
                {
                    MessageBox.Show(
                        "An account with this email already exists!",
                        "Sign Up",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                string hashedPassword =
                    HashPassword(password);

                User newUser =
                    new User
                    {
                        Username = username,
                        Email = email,
                        PasswordHash = hashedPassword,
                        CreatedAt = DateTime.UtcNow
                    };

                db.Users.Add(newUser);

                db.SaveChanges();

                MessageBox.Show(
                    "Account created successfully!",
                    "Sign Up",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not create the account.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void RevealPassword_Down(
            object sender,
            System.Windows.Input.MouseButtonEventArgs e)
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
            System.Windows.Input.MouseButtonEventArgs e)
        {
            PasswordBox.Password =
                PasswordTextBox.Text;

            PasswordTextBox.Visibility =
                Visibility.Collapsed;

            PasswordBox.Visibility =
                Visibility.Visible;
        }

        private void RevealConfirm_Down(
            object sender,
            System.Windows.Input.MouseButtonEventArgs e)
        {
            ConfirmPasswordTextBox.Text =
                ConfirmPasswordBox.Password;

            ConfirmPasswordBox.Visibility =
                Visibility.Collapsed;

            ConfirmPasswordTextBox.Visibility =
                Visibility.Visible;
        }

        private void RevealConfirm_Up(
            object sender,
            System.Windows.Input.MouseButtonEventArgs e)
        {
            ConfirmPasswordBox.Password =
                ConfirmPasswordTextBox.Text;

            ConfirmPasswordTextBox.Visibility =
                Visibility.Collapsed;

            ConfirmPasswordBox.Visibility =
                Visibility.Visible;
        }

        public static string HashPassword(
            string password)
        {
            using SHA256 sha =
                SHA256.Create();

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

        private static bool IsValidEmail(
            string email)
        {
            return Regex.IsMatch(
                email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                RegexOptions.IgnoreCase);
        }

        private void Window_KeyDown(
            object sender,
            System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key ==
                System.Windows.Input.Key.Enter)
            {
                SignUp_Click(
                    null,
                    null);
            }
        }
    }
}