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
            Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "settings.json");

        public static void ApplySavedTheme()
        {
            string theme = "Light";

            try
            {
                if (File.Exists(SettingsFile))
                {
                    string json =
                        File.ReadAllText(SettingsFile);

                    using JsonDocument document =
                        JsonDocument.Parse(json);

                    if (document.RootElement.TryGetProperty(
                        "Theme",
                        out JsonElement themeElement))
                    {
                        theme =
                            themeElement.GetString()
                            ?? "Light";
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
                // =========================
                // DARK THEME
                // =========================

                SetResource(
                    "AppBackground",
                    Color.FromRgb(25, 25, 25));

                SetResource(
                    "AppForeground",
                    Color.FromRgb(245, 245, 245));

                SetResource(
                    "CardBackground",
                    Color.FromRgb(38, 38, 38));

                SetResource(
                    "InputBackground",
                    Color.FromRgb(50, 50, 50));

                SetResource(
                    "BorderBrush",
                    Color.FromRgb(80, 80, 80));

                SetResource(
                    "SecondaryText",
                    Color.FromRgb(190, 190, 190));

                SetResource(
                    "AccentBrush",
                    Color.FromRgb(76, 175, 80));

                // Additional colors used by controls
                SetResource(
                    "ControlBackground",
                    Color.FromRgb(50, 50, 50));

                SetResource(
                    "ControlForeground",
                    Color.FromRgb(245, 245, 245));

                SetResource(
                    "ControlBorder",
                    Color.FromRgb(90, 90, 90));

                SetResource(
                    "ControlHover",
                    Color.FromRgb(65, 65, 65));

                SetResource(
                    "ControlSelected",
                    Color.FromRgb(76, 175, 80));

                SetResource(
                    "ControlSelectedText",
                    Colors.White);
            }
            else
            {
                // =========================
                // LIGHT THEME
                // =========================

                SetResource(
                    "AppBackground",
                    Color.FromRgb(240, 247, 242));

                SetResource(
                    "AppForeground",
                    Color.FromRgb(30, 40, 35));

                SetResource(
                    "CardBackground",
                    Colors.White);

                SetResource(
                    "InputBackground",
                    Color.FromRgb(248, 250, 249));

                SetResource(
                    "BorderBrush",
                    Color.FromRgb(210, 220, 214));

                SetResource(
                    "SecondaryText",
                    Color.FromRgb(100, 110, 105));

                SetResource(
                    "AccentBrush",
                    Color.FromRgb(46, 125, 50));

                // Additional colors used by controls
                SetResource(
                    "ControlBackground",
                    Colors.White);

                SetResource(
                    "ControlForeground",
                    Color.FromRgb(30, 40, 35));

                SetResource(
                    "ControlBorder",
                    Color.FromRgb(210, 220, 214));

                SetResource(
                    "ControlHover",
                    Color.FromRgb(235, 243, 237));

                SetResource(
                    "ControlSelected",
                    Color.FromRgb(46, 125, 50));

                SetResource(
                    "ControlSelectedText",
                    Colors.White);
            }
        }

        private static void SetResource(
            string key,
            Color color)
        {
            Application.Current.Resources[key] =
                new SolidColorBrush(color);
        }
    }
}