using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace GreenhouseMonitor
{
    public partial class SettingsPage : Page
    {
        private const string SettingsFile = "settings.json";


    public SettingsPage()
        {
            InitializeComponent();

            LoadSettings();
        }


        // =========================
        // LOAD SETTINGS
        // =========================
        private void LoadSettings()
        {
            try
            {
                if (File.Exists(SettingsFile))
                {
                    string json = File.ReadAllText(SettingsFile);

                    AppSettings settings =
                        JsonSerializer.Deserialize<AppSettings>(json);

                    if (settings != null)
                    {
                        ThemeComboBox.SelectedIndex =
                            settings.Theme == "Dark" ? 1 : 0;

                        IntervalComboBox.SelectedIndex =
                            GetIntervalIndex(settings.UpdateInterval);

                        ConnectionModeComboBox.SelectedIndex =
                            GetConnectionIndex(settings.ConnectionMode);

                        IPAddressTextBox.Text =
                            settings.IPAddress;

                        COMPortTextBox.Text =
                            settings.COMPort;

                        return;
                    }
                }

                // Default settings
                ThemeComboBox.SelectedIndex = 0;
                IntervalComboBox.SelectedIndex = 1;
                ConnectionModeComboBox.SelectedIndex = 0;
                IPAddressTextBox.Text = "192.168.1.100";
                COMPortTextBox.Text = "COM3";
            }
            catch
            {
                SetDefaultSettings();
            }
        }


        // =========================
        // SAVE SETTINGS
        // =========================
        private void SaveSettings_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                string theme =
                    ((ComboBoxItem)ThemeComboBox.SelectedItem)?.Content?.ToString()
                    ?? "Light";

                int updateInterval = 2000;

                if (IntervalComboBox.SelectedItem is ComboBoxItem intervalItem)
                {
                    int.TryParse(
                        intervalItem.Tag?.ToString(),
                        out updateInterval);
                }

                string connectionMode =
                    ((ComboBoxItem)ConnectionModeComboBox.SelectedItem)?.Content?.ToString()
                    ?? "Simulation";

                string ipAddress =
                    IPAddressTextBox.Text.Trim();

                string comPort =
                    COMPortTextBox.Text.Trim();


                AppSettings settings = new AppSettings
                {
                    Theme = theme,
                    UpdateInterval = updateInterval,
                    ConnectionMode = connectionMode,
                    IPAddress = ipAddress,
                    COMPort = comPort
                };


                string json =
                    JsonSerializer.Serialize(
                        settings,
                        new JsonSerializerOptions
                        {
                            WriteIndented = true
                        });


                File.WriteAllText(
                    SettingsFile,
                    json);


                ApplyTheme(theme);


                StatusMessage.Text =
                    "✓ Settings saved successfully.";

                StatusMessage.Foreground =
                    new SolidColorBrush(
                        Color.FromRgb(46, 125, 50));
            }
            catch (Exception ex)
            {
                StatusMessage.Text =
                    $"Could not save settings: {ex.Message}";

                StatusMessage.Foreground =
                    new SolidColorBrush(
                        Color.FromRgb(211, 47, 47));
            }
        }


        // =========================
        // RESET SETTINGS
        // =========================
        private void ResetSettings_Click(
            object sender,
            RoutedEventArgs e)
        {
            MessageBoxResult result =
                MessageBox.Show(
                    "Reset all settings to their default values?",
                    "Reset Settings",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);


            if (result != MessageBoxResult.Yes)
                return;


            try
            {
                if (File.Exists(SettingsFile))
                {
                    File.Delete(SettingsFile);
                }

                SetDefaultSettings();

                ApplyTheme("Light");

                StatusMessage.Text =
                    "✓ Settings reset to defaults.";

                StatusMessage.Foreground =
                    new SolidColorBrush(
                        Color.FromRgb(46, 125, 50));
            }
            catch (Exception ex)
            {
                StatusMessage.Text =
                    $"Could not reset settings: {ex.Message}";

                StatusMessage.Foreground =
                    new SolidColorBrush(
                        Color.FromRgb(211, 47, 47));
            }
        }


        // =========================
        // DEFAULT SETTINGS
        // =========================
        private void SetDefaultSettings()
        {
            ThemeComboBox.SelectedIndex = 0;

            IntervalComboBox.SelectedIndex = 1;

            ConnectionModeComboBox.SelectedIndex = 0;

            IPAddressTextBox.Text =
                "192.168.1.100";

            COMPortTextBox.Text =
                "COM3";
        }


        // =========================
        // INTERVAL INDEX
        // =========================
        private int GetIntervalIndex(int interval)
        {
            switch (interval)
            {
                case 1000:
                    return 0;

                case 2000:
                    return 1;

                case 5000:
                    return 2;

                case 10000:
                    return 3;

                default:
                    return 1;
            }
        }


        // =========================
        // CONNECTION INDEX
        // =========================
        private int GetConnectionIndex(string connection)
        {
            switch (connection)
            {
                case "WiFi":
                    return 1;

                case "USB":
                    return 2;

                default:
                    return 0;
            }
        }


        // =========================
        // THEME
        // =========================
        private void ApplyTheme(string theme)
        {
            if (theme == "Dark")
            {
                Application.Current.Resources["AppBackground"] =
                    new SolidColorBrush(
                        Color.FromRgb(30, 30, 30));

                Application.Current.Resources["AppForeground"] =
                    new SolidColorBrush(
                        Colors.White);
            }
            else
            {
                Application.Current.Resources["AppBackground"] =
                    new SolidColorBrush(
                        Color.FromRgb(241, 248, 233));

                Application.Current.Resources["AppForeground"] =
                    new SolidColorBrush(
                        Colors.Black);
            }
        }


        // =========================
        // SETTINGS MODEL
        // =========================
        public class AppSettings
        {
            public string Theme { get; set; } = "Light";

            public int UpdateInterval { get; set; } = 2000;

            public string ConnectionMode { get; set; } = "Simulation";

            public string IPAddress { get; set; } = "192.168.1.100";

            public string COMPort { get; set; } = "COM3";
        }
    }

}
