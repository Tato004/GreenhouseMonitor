using GreenhouseMonitor.Data;
using GreenhouseMonitor.Models;
using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace GreenhouseMonitor
{
    public partial class ProfilePage : Page
    {
        private readonly string currentUsername;

        public ProfilePage(string username)
        {
            InitializeComponent();

            currentUsername = username;

            UsernameText.Text = username;
            EmailText.Text = GetEmailForUser(username);

            LoadProfile();
        }

        // =========================
        // GET USER EMAIL FROM SQLITE
        // =========================

        private string GetEmailForUser(string username)
        {
            try
            {
                using AppDbContext db = new AppDbContext();

                User? user =
                    db.Users.FirstOrDefault(
                        u => u.Username == username);

                return user?.Email ?? "";
            }
            catch
            {
                return "";
            }
        }

        // =========================
        // UPLOAD PROFILE PHOTO
        // =========================

        private void UploadPhoto_Click(
            object sender,
            RoutedEventArgs e)
        {
            OpenFileDialog dialog =
                new OpenFileDialog();

            dialog.Filter =
                "Image Files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";

            if (dialog.ShowDialog() == true)
            {
                string imagePath =
                    dialog.FileName;

                File.WriteAllText(
                    $"{currentUsername}_photo.txt",
                    imagePath);

                ProfileImageBrush.ImageSource =
                    new BitmapImage(
                        new Uri(
                            imagePath,
                            UriKind.Absolute));

                ProfileImageEllipse.Visibility =
                    Visibility.Visible;

                DefaultAvatarIcon.Visibility =
                    Visibility.Collapsed;

                MessageBox.Show(
                    "Photo updated! Restart the app to see it in the top bar.");
            }
        }

        // =========================
        // REMOVE PROFILE PHOTO
        // =========================

        private void RemovePhoto_Click(
            object sender,
            RoutedEventArgs e)
        {
            string photoFile =
                $"{currentUsername}_photo.txt";

            if (File.Exists(photoFile))
            {
                File.Delete(photoFile);
            }

            ProfileImageBrush.ImageSource =
                null;

            ProfileImageEllipse.Visibility =
                Visibility.Collapsed;

            DefaultAvatarIcon.Visibility =
                Visibility.Visible;
        }

        // =========================
        // SAVE PROFILE INFO
        // =========================

        private void Save_Click(
            object sender,
            RoutedEventArgs e)
        {
            File.WriteAllText(
                $"{currentUsername}_info.txt",
                InfoTextBox.Text);

            MessageBox.Show(
                "Profile saved!");
        }

        // =========================
        // LOAD PROFILE
        // =========================

        private void LoadProfile()
        {
            string photoFile =
                $"{currentUsername}_photo.txt";

            if (File.Exists(photoFile))
            {
                try
                {
                    string path =
                        File.ReadAllText(photoFile).Trim();

                    if (File.Exists(path))
                    {
                        ProfileImageBrush.ImageSource =
                            new BitmapImage(
                                new Uri(
                                    path,
                                    UriKind.Absolute));

                        ProfileImageEllipse.Visibility =
                            Visibility.Visible;

                        DefaultAvatarIcon.Visibility =
                            Visibility.Collapsed;
                    }
                }
                catch
                {
                    // Ignore invalid profile image.
                }
            }

            string infoFile =
                $"{currentUsername}_info.txt";

            if (File.Exists(infoFile))
            {
                InfoTextBox.Text =
                    File.ReadAllText(infoFile);
            }
        }
    }
}