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
        private readonly string settingsFile;

        private class AppSettings
        {
            public string Theme { get; set; } = "Light";
            public int UpdateInterval { get; set; } = 2000;
            public string ConnectionMode { get; set; } = "Simulation";
            public string IPAddress { get; set; } = "192.168.1.100";
            public string COMPort { get; set; } = "COM3";
        }

        public SettingsPage()
        {
            InitializeComponent();

            settingsFile = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "settings.json");

            LoadSettings();
        }

        private void LoadSettings()
        {
            try
            {
                if (!File.Exists(settingsFile))
                {
                    SetDefaultSettings();
                    return;
                }

                string json = File.ReadAllText(settingsFile);

                AppSettings? settings =
                    JsonSerializer.Deserialize<AppSettings>(json);

                if (settings == null)
                {
                    SetDefaultSettings();
                    return;
                }

                // Select the theme that is CURRENTLY active.
                if (Application.Current.Resources["AppBackground"]
                    is SolidColorBrush backgroundBrush)
                {
                    Color color = backgroundBrush.Color;

                    bool isDark =
                        color.R < 100 &&
                        color.G < 100 &&
                        color.B < 100;

                    ThemeComboBox.SelectedIndex =
                        isDark ? 1 : 0;
                }
                else
                {
                    ThemeComboBox.SelectedIndex = 0;
                }

                SetIntervalSelection(settings.UpdateInterval);

                ConnectionModeComboBox.SelectedIndex =
                    settings.ConnectionMode switch
                    {
                        "WiFi" => 1,
                        "USB" => 2,
                        _ => 0
                    };

                IpAddressTextBox.Text =
                    settings.IPAddress;

                ComPortTextBox.Text =
                    settings.COMPort;
            }
            catch
            {
                SetDefaultSettings();
            }
        }

        private void SetDefaultSettings()
        {
            ThemeComboBox.SelectedIndex = 0;

            IntervalComboBox.SelectedIndex = 1;

            ConnectionModeComboBox.SelectedIndex = 0;

            IpAddressTextBox.Text =
                "192.168.1.100";

            ComPortTextBox.Text =
                "COM3";
        }

        private void SetIntervalSelection(int interval)
        {
            switch (interval)
            {
                case 1000:
                    IntervalComboBox.SelectedIndex = 0;
                    break;

                case 5000:
                    IntervalComboBox.SelectedIndex = 2;
                    break;

                case 10000:
                    IntervalComboBox.SelectedIndex = 3;
                    break;

                default:
                    IntervalComboBox.SelectedIndex = 1;
                    break;
            }
        }

        private void SaveSettings_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                string theme =
                    ThemeComboBox.SelectedIndex == 1
                        ? "Dark"
                        : "Light";

                int interval = 2000;

                if (IntervalComboBox.SelectedItem
                    is ComboBoxItem intervalItem &&
                    int.TryParse(
                        intervalItem.Tag?.ToString(),
                        out int parsedInterval))
                {
                    interval = parsedInterval;
                }

                string connectionMode = "Simulation";

                if (ConnectionModeComboBox.SelectedItem
                    is ComboBoxItem connectionItem)
                {
                    connectionMode =
                        connectionItem.Content?.ToString()
                        ?? "Simulation";
                }

                AppSettings settings = new AppSettings
                {
                    Theme = theme,
                    UpdateInterval = interval,
                    ConnectionMode = connectionMode,
                    IPAddress =
                        IpAddressTextBox.Text.Trim(),
                    COMPort =
                        ComPortTextBox.Text.Trim()
                };

                string json =
                    JsonSerializer.Serialize(
                        settings,
                        new JsonSerializerOptions
                        {
                            WriteIndented = true
                        });

                File.WriteAllText(
                    settingsFile,
                    json);

                ThemeManager.ApplyTheme(theme);

                StatusMessage.Text =
                    "Settings saved successfully.";

                StatusMessage.Visibility =
                    Visibility.Visible;
            }
            catch (Exception ex)
            {
                StatusMessage.Text =
                    "Error saving settings: "
                    + ex.Message;

                StatusMessage.Visibility =
                    Visibility.Visible;
            }
        }

        private void ResetSettings_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                if (File.Exists(settingsFile))
                    File.Delete(settingsFile);

                SetDefaultSettings();

                ThemeManager.ApplyTheme("Light");

                StatusMessage.Text =
                    "Settings reset to default.";

                StatusMessage.Visibility =
                    Visibility.Visible;
            }
            catch (Exception ex)
            {
                StatusMessage.Text =
                    "Error resetting settings: "
                    + ex.Message;

                StatusMessage.Visibility =
                    Visibility.Visible;
            }
        }

        private void ThemeComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (!IsLoaded)
                return;

            string theme =
                ThemeComboBox.SelectedIndex == 1
                    ? "Dark"
                    : "Light";

            ThemeManager.ApplyTheme(theme);
        }
    }
}