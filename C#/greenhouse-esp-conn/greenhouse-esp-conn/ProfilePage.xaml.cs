using Microsoft.Win32;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace GreenhouseMonitor
{
    public partial class ProfilePage : Page
    {
        private string currentUsername;
        private string usersFilePath = "users.json";

        public ProfilePage(string username)
        {
            InitializeComponent();

            currentUsername = username;
            UsernameText.Text = username;
            EmailText.Text = GetEmailForUser(username);

            LoadProfile();
        }

        private string GetEmailForUser(string username)
        {
            if (!File.Exists(usersFilePath)) return "";

            string json = File.ReadAllText(usersFilePath);
            var users = JsonSerializer.Deserialize<List<UserAccount>>(json) ?? new List<UserAccount>();

            foreach (var u in users)
                if (u.Username == username)
                    return u.Email;

            return "";
        }

        private void UploadPhoto_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Image Files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";

            if (dialog.ShowDialog() == true)
            {
                string imagePath = dialog.FileName;
                File.WriteAllText($"{currentUsername}_photo.txt", imagePath);
                ProfileImageBrush.ImageSource = new BitmapImage(new System.Uri(imagePath));
                ProfileImageEllipse.Visibility = Visibility.Visible;
                DefaultAvatarIcon.Visibility = Visibility.Collapsed;
                MessageBox.Show("Photo updated! Restart the app to see it in the top bar.");
            }
        }

        private void RemovePhoto_Click(object sender, RoutedEventArgs e)
        {
            if (File.Exists($"{currentUsername}_photo.txt"))
                File.Delete($"{currentUsername}_photo.txt");

            ProfileImageBrush.ImageSource = null;
            ProfileImageEllipse.Visibility = Visibility.Collapsed;
            DefaultAvatarIcon.Visibility = Visibility.Visible;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            File.WriteAllText($"{currentUsername}_info.txt", InfoTextBox.Text);
            MessageBox.Show("Profile saved!");
        }

        private void LoadProfile()
        {
            if (File.Exists($"{currentUsername}_photo.txt"))
            {
                string path = File.ReadAllText($"{currentUsername}_photo.txt");
                ProfileImageBrush.ImageSource = new BitmapImage(new System.Uri(path));
                ProfileImageEllipse.Visibility = Visibility.Visible;
                DefaultAvatarIcon.Visibility = Visibility.Collapsed;
            }

            if (File.Exists($"{currentUsername}_info.txt"))
                InfoTextBox.Text = File.ReadAllText($"{currentUsername}_info.txt");
        }
    }
}
