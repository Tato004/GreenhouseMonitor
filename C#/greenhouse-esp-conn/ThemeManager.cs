using System;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;

namespace GreenhouseMonitor
{
    public static class ThemeManager
    {
        private static readonly string SettingsFile =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");

        public static void ApplySavedTheme()
        {
            string theme = "Light";

            try
            {
                if (File.Exists(SettingsFile))
                {
                    string json = File.ReadAllText(SettingsFile);

                    using JsonDocument document = JsonDocument.Parse(json);

                    if (document.RootElement.TryGetProperty(
                        "Theme",
                        out JsonElement themeElement))
                    {
                        theme = themeElement.GetString() ?? "Light";
                    }
                }
            }
            catch
            {
                theme = "Light";
            }

            ApplyTheme(theme);
        }

        public static void ApplyTheme(string theme)
        {
            bool dark =
                theme.Equals(
                    "Dark",
                    StringComparison.OrdinalIgnoreCase);

            if (Application.Current == null)
                return;

            if (dark)
            {
                Application.Current.Resources["AppBackground"] =
                    new SolidColorBrush(
                        Color.FromRgb(25, 25, 25));

                Application.Current.Resources["AppForeground"] =
                    new SolidColorBrush(
                        Color.FromRgb(240, 240, 240));

                Application.Current.Resources["CardBackground"] =
                    new SolidColorBrush(
                        Color.FromRgb(38, 38, 38));

                Application.Current.Resources["InputBackground"] =
                    new SolidColorBrush(
                        Color.FromRgb(50, 50, 50));

                Application.Current.Resources["BorderBrush"] =
                    new SolidColorBrush(
                        Color.FromRgb(75, 75, 75));

                Application.Current.Resources["SecondaryText"] =
                    new SolidColorBrush(
                        Color.FromRgb(180, 180, 180));
            }
            else
            {
                Application.Current.Resources["AppBackground"] =
                    new SolidColorBrush(
                        Color.FromRgb(240, 247, 242));

                Application.Current.Resources["AppForeground"] =
                    new SolidColorBrush(
                        Color.FromRgb(30, 40, 35));

                Application.Current.Resources["CardBackground"] =
                    new SolidColorBrush(
                        Colors.White);

                Application.Current.Resources["InputBackground"] =
                    new SolidColorBrush(
                        Color.FromRgb(248, 250, 249));

                Application.Current.Resources["BorderBrush"] =
                    new SolidColorBrush(
                        Color.FromRgb(210, 220, 214));

                Application.Current.Resources["SecondaryText"] =
                    new SolidColorBrush(
                        Color.FromRgb(100, 110, 105));
            }
        }
    }
}