using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace GreenhouseMonitor
{
    public partial class GrowingCalendarPage : Page
    {
        private class CalendarVegetable
        {
            public string Name { get; set; } = "";
            public string Emoji { get; set; } = "";

            public int[] PlantMonths { get; set; } = Array.Empty<int>();
            public int[] GrowingMonths { get; set; } = Array.Empty<int>();
            public int[] HarvestMonths { get; set; } = Array.Empty<int>();

            public string PlantInfo { get; set; } = "";
            public string HarvestInfo { get; set; } = "";
        }


        private readonly List<CalendarVegetable> vegetables;


        public GrowingCalendarPage()
        {
            vegetables = CreateCalendarData();

            InitializeComponent();

            Loaded += GrowingCalendarPage_Loaded;
        }


        // =========================================================
        // PAGE LOADED
        // =========================================================

        private void GrowingCalendarPage_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            int currentMonth = DateTime.Now.Month;

            if (MonthComboBox.Items.Count >= currentMonth)
            {
                MonthComboBox.SelectedIndex =
                    currentMonth - 1;
            }

            DisplayCalendar(currentMonth);
        }


        // =========================================================
        // MONTH SELECTION
        // =========================================================

        private void MonthComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (!IsLoaded)
                return;

            int month =
                MonthComboBox.SelectedIndex + 1;

            if (month < 1 || month > 12)
                return;

            DisplayCalendar(month);
        }


        // =========================================================
        // DISPLAY CALENDAR
        // =========================================================

        private void DisplayCalendar(int month)
        {
            PlantNowPanel.Children.Clear();
            GrowingPanel.Children.Clear();
            HarvestPanel.Children.Clear();
            ComingSoonPanel.Children.Clear();

            string monthName =
                GetMonthName(month);

            MonthDescriptionText.Text =
                $"Growing activities and suitable crops for {monthName}.";


            List<CalendarVegetable> plantNow =
                vegetables
                    .Where(v => v.PlantMonths.Contains(month))
                    .ToList();

            List<CalendarVegetable> growing =
                vegetables
                    .Where(v => v.GrowingMonths.Contains(month))
                    .ToList();

            List<CalendarVegetable> harvest =
                vegetables
                    .Where(v => v.HarvestMonths.Contains(month))
                    .ToList();


            int nextMonth =
                month == 12
                    ? 1
                    : month + 1;


            List<CalendarVegetable> comingSoon =
                vegetables
                    .Where(v =>
                        v.PlantMonths.Contains(nextMonth))
                    .ToList();


            PlantNowDescription.Text =
                plantNow.Count == 0
                    ? "There are no main planting periods listed for this month."
                    : $"{plantNow.Count} crop{(plantNow.Count == 1 ? "" : "s")} suitable for starting in {monthName}.";


            GrowingDescription.Text =
                growing.Count == 0
                    ? "No main growing periods are listed for this month."
                    : $"{growing.Count} crop{(growing.Count == 1 ? "" : "s")} commonly growing during {monthName}.";


            HarvestDescription.Text =
                harvest.Count == 0
                    ? "There are no main harvest periods listed for this month."
                    : $"{harvest.Count} crop{(harvest.Count == 1 ? "" : "s")} can commonly be harvested in {monthName}.";


            ComingSoonDescription.Text =
                comingSoon.Count == 0
                    ? "No main planting periods are listed for next month."
                    : $"Prepare for these crops next month ({GetMonthName(nextMonth)}).";


            foreach (CalendarVegetable vegetable in plantNow)
            {
                PlantNowPanel.Children.Add(
                    CreateCalendarCard(
                        vegetable,
                        "Plant"));
            }


            foreach (CalendarVegetable vegetable in growing)
            {
                GrowingPanel.Children.Add(
                    CreateCalendarCard(
                        vegetable,
                        "Growing"));
            }


            foreach (CalendarVegetable vegetable in harvest)
            {
                HarvestPanel.Children.Add(
                    CreateCalendarCard(
                        vegetable,
                        "Harvest"));
            }


            foreach (CalendarVegetable vegetable in comingSoon)
            {
                ComingSoonPanel.Children.Add(
                    CreateCalendarCard(
                        vegetable,
                        "Coming Soon"));
            }
        }


        // =========================================================
        // MONTH NAME
        // =========================================================

        private string GetMonthName(int month)
        {
            return month switch
            {
                1 => "January",
                2 => "February",
                3 => "March",
                4 => "April",
                5 => "May",
                6 => "June",
                7 => "July",
                8 => "August",
                9 => "September",
                10 => "October",
                11 => "November",
                12 => "December",
                _ => ""
            };
        }


        // =========================================================
        // IMAGE
        // =========================================================

        private ImageSource? GetVegetableImage(
            CalendarVegetable vegetable)
        {
            try
            {
                string fileName =
                    vegetable.Name.ToLowerInvariant() + ".jpg";

                string resourcePath =
                    $"/GreenhouseMonitor;component/Images/Vegetables/{fileName}";

                BitmapImage image =
                    new BitmapImage(
                        new Uri(
                            resourcePath,
                            UriKind.RelativeOrAbsolute));

                return image;
            }
            catch
            {
                return null;
            }
        }


        // =========================================================
        // CALENDAR CARD
        // =========================================================

        private Border CreateCalendarCard(
            CalendarVegetable vegetable,
            string status)
        {
            Border card = new Border
            {
                Width = 215,
                Height = 245,
                Margin = new Thickness(8),
                Background =
                    (Brush)FindResource("CardBackground"),
                BorderBrush =
                    (Brush)FindResource("BorderBrush"),
                BorderThickness =
                    new Thickness(1),
                CornerRadius =
                    new CornerRadius(16),
                Cursor =
                    Cursors.Hand
            };


            Grid cardGrid = new Grid();


            cardGrid.RowDefinitions.Add(
                new RowDefinition
                {
                    Height = new GridLength(120)
                });


            cardGrid.RowDefinitions.Add(
                new RowDefinition
                {
                    Height =
                        new GridLength(
                            1,
                            GridUnitType.Star)
                });


            // =====================================================
            // IMAGE
            // =====================================================

            Border imageArea = new Border
            {
                Background =
                    (Brush)FindResource(
                        "InputBackground"),

                CornerRadius =
                    new CornerRadius(
                        15,
                        15,
                        0,
                        0),

                ClipToBounds = true
            };


            ImageSource? source =
                GetVegetableImage(vegetable);


            if (source != null)
            {
                Image image =
                    new Image
                    {
                        Source = source,
                        Stretch =
                            Stretch.UniformToFill,
                        HorizontalAlignment =
                            HorizontalAlignment.Stretch,
                        VerticalAlignment =
                            VerticalAlignment.Stretch
                    };

                imageArea.Child = image;
            }
            else
            {
                TextBlock emoji =
                    new TextBlock
                    {
                        Text =
                            vegetable.Emoji,
                        FontSize = 58,
                        HorizontalAlignment =
                            HorizontalAlignment.Center,
                        VerticalAlignment =
                            VerticalAlignment.Center
                    };

                imageArea.Child = emoji;
            }


            Grid.SetRow(
                imageArea,
                0);

            cardGrid.Children.Add(
                imageArea);


            // =====================================================
            // INFORMATION
            // =====================================================

            StackPanel information =
                new StackPanel
                {
                    Margin =
                        new Thickness(
                            14,
                            10,
                            14,
                            10)
                };


            TextBlock name =
                new TextBlock
                {
                    Text =
                        vegetable.Name,
                    FontSize = 17,
                    FontWeight =
                        FontWeights.Bold,
                    Foreground =
                        (Brush)FindResource(
                            "AppForeground"),
                    TextWrapping =
                        TextWrapping.Wrap
                };


            information.Children.Add(name);


            TextBlock statusText =
                new TextBlock
                {
                    Text =
                        GetStatusText(
                            status),
                    FontSize = 12,
                    FontWeight =
                        FontWeights.SemiBold,
                    Foreground =
                        (Brush)FindResource(
                            "AccentBrush"),
                    Margin =
                        new Thickness(
                            0,
                            3,
                            0,
                            5)
                };


            information.Children.Add(
                statusText);


            TextBlock info =
                new TextBlock
                {
                    Text =
                        GetCardInformation(
                            vegetable,
                            status),
                    FontSize = 12,
                    Foreground =
                        (Brush)FindResource(
                            "SecondaryText"),
                    TextWrapping =
                        TextWrapping.Wrap,
                    MaxHeight = 42
                };


            information.Children.Add(info);


            Grid.SetRow(
                information,
                1);

            cardGrid.Children.Add(
                information);


            card.Child =
                cardGrid;


            // =====================================================
            // CLICK
            // =====================================================

            card.MouseLeftButtonUp +=
                (sender, e) =>
                {
                    ShowCalendarDetails(
                        vegetable,
                        status);
                };


            // =====================================================
            // HOVER
            // =====================================================

            card.MouseEnter +=
                (sender, e) =>
                {
                    card.BorderBrush =
                        (Brush)FindResource(
                            "AccentBrush");

                    card.BorderThickness =
                        new Thickness(2);

                    card.RenderTransform =
                        new ScaleTransform(
                            1.02,
                            1.02);

                    card.RenderTransformOrigin =
                        new Point(
                            0.5,
                            0.5);
                };


            card.MouseLeave +=
                (sender, e) =>
                {
                    card.BorderBrush =
                        (Brush)FindResource(
                            "BorderBrush");

                    card.BorderThickness =
                        new Thickness(1);

                    card.RenderTransform =
                        new ScaleTransform(
                            1,
                            1);
                };


            return card;
        }


        // =========================================================
        // STATUS TEXT
        // =========================================================

        private string GetStatusText(
            string status)
        {
            return status switch
            {
                "Plant" =>
                    "🌱 Plant this month",

                "Growing" =>
                    "🌿 Growing season",

                "Harvest" =>
                    "🧺 Harvest season",

                "Coming Soon" =>
                    "⏭️ Prepare for next month",

                _ =>
                    status
            };
        }


        // =========================================================
        // CARD INFORMATION
        // =========================================================

        private string GetCardInformation(
            CalendarVegetable vegetable,
            string status)
        {
            return status switch
            {
                "Plant" =>
                    vegetable.PlantInfo,

                "Harvest" =>
                    vegetable.HarvestInfo,

                "Growing" =>
                    "Keep the crop watered and monitor its growth.",

                "Coming Soon" =>
                    $"Planting begins next month.",

                _ =>
                    ""
            };
        }


        // =========================================================
        // DETAILS
        // =========================================================

        private void ShowCalendarDetails(
            CalendarVegetable vegetable,
            string status)
        {
            string information;

            if (status == "Plant")
            {
                information =
                    vegetable.PlantInfo;
            }
            else if (status == "Harvest")
            {
                information =
                    vegetable.HarvestInfo;
            }
            else if (status == "Coming Soon")
            {
                information =
                    "This crop is approaching its main planting period. Prepare the soil, seeds or planting material in advance.";
            }
            else
            {
                information =
                    "This crop is normally growing during this part of the season. Monitor moisture, pests and plant development.";
            }


            MessageBox.Show(
                $"{vegetable.Emoji}  {vegetable.Name}\n\n" +
                $"{GetStatusText(status)}\n\n" +
                information,
                "Growing Calendar",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }


        // =========================================================
        // CALENDAR DATA
        // =========================================================

        private List<CalendarVegetable> CreateCalendarData()
        {
            return new List<CalendarVegetable>
            {
                // =================================================
                // GARLIC
                // =================================================

                new CalendarVegetable
                {
                    Name = "Garlic",
                    Emoji = "🧄",

                    PlantMonths = new[] { 10, 11 },

                    GrowingMonths =
                        new[] { 10, 11, 12, 1, 2, 3, 4, 5 },

                    HarvestMonths =
                        new[] { 5, 6 },

                    PlantInfo =
                        "Plant individual cloves in autumn, with the pointed end facing upward. Keep the soil well drained.",

                    HarvestInfo =
                        "Garlic is commonly harvested in late spring or early summer when the lower leaves begin to dry."
                },


                // =================================================
                // ONION
                // =================================================

                new CalendarVegetable
                {
                    Name = "Onion",
                    Emoji = "🧅",

                    PlantMonths =
                        new[] { 2, 3, 10, 11 },

                    GrowingMonths =
                        new[] { 3, 4, 5, 6, 7 },

                    HarvestMonths =
                        new[] { 6, 7, 8 },

                    PlantInfo =
                        "Onions can be started from seed or sets depending on the variety and season.",

                    HarvestInfo =
                        "Harvest when the bulbs have reached their mature size and the leaves begin to fall over."
                },


                // =================================================
                // TOMATO
                // =================================================

                new CalendarVegetable
                {
                    Name = "Tomato",
                    Emoji = "🍅",

                    PlantMonths =
                        new[] { 2, 3, 4 },

                    GrowingMonths =
                        new[] { 4, 5, 6, 7, 8, 9 },

                    HarvestMonths =
                        new[] { 6, 7, 8, 9, 10 },

                    PlantInfo =
                        "Start seeds under protection in late winter or early spring. Transplant outdoors after cold nights have passed.",

                    HarvestInfo =
                        "Harvest ripe or nearly ripe fruits regularly throughout the warm season."
                },


                // =================================================
                // CUCUMBER
                // =================================================

                new CalendarVegetable
                {
                    Name = "Cucumber",
                    Emoji = "🥒",

                    PlantMonths =
                        new[] { 4, 5 },

                    GrowingMonths =
                        new[] { 5, 6, 7, 8 },

                    HarvestMonths =
                        new[] { 6, 7, 8, 9 },

                    PlantInfo =
                        "Sow after the soil has warmed. Cucumbers dislike cold soil and cold nights.",

                    HarvestInfo =
                        "Pick cucumbers frequently while they are young and firm to encourage continued production."
                },


                // =================================================
                // PEPPER
                // =================================================

                new CalendarVegetable
                {
                    Name = "Pepper",
                    Emoji = "🌶️",

                    PlantMonths =
                        new[] { 2, 3, 4 },

                    GrowingMonths =
                        new[] { 4, 5, 6, 7, 8, 9 },

                    HarvestMonths =
                        new[] { 7, 8, 9, 10 },

                    PlantInfo =
                        "Start peppers early under protection and transplant once temperatures are reliably warm.",

                    HarvestInfo =
                        "Harvest peppers when they reach the desired size and color."
                },


                // =================================================
                // EGGPLANT
                // =================================================

                new CalendarVegetable
                {
                    Name = "Eggplant",
                    Emoji = "🍆",

                    PlantMonths =
                        new[] { 2, 3, 4 },

                    GrowingMonths =
                        new[] { 5, 6, 7, 8, 9 },

                    HarvestMonths =
                        new[] { 7, 8, 9, 10 },

                    PlantInfo =
                        "Start seedlings early and transplant into warm soil after the danger of cold weather has passed.",

                    HarvestInfo =
                        "Harvest while fruits are glossy and firm before the seeds become too mature."
                },


                // =================================================
                // ZUCCHINI
                // =================================================

                new CalendarVegetable
                {
                    Name = "Zucchini",
                    Emoji = "🥒",

                    PlantMonths =
                        new[] { 4, 5 },

                    GrowingMonths =
                        new[] { 5, 6, 7, 8 },

                    HarvestMonths =
                        new[] { 6, 7, 8, 9 },

                    PlantInfo =
                        "Sow directly once the soil is warm. Leave plenty of space between plants.",

                    HarvestInfo =
                        "Pick young zucchini frequently. Small fruits are usually tender and productive plants keep producing when harvested often."
                },


                // =================================================
                // PUMPKIN
                // =================================================

                new CalendarVegetable
                {
                    Name = "Pumpkin",
                    Emoji = "🎃",

                    PlantMonths =
                        new[] { 4, 5 },

                    GrowingMonths =
                        new[] { 5, 6, 7, 8, 9 },

                    HarvestMonths =
                        new[] { 9, 10 },

                    PlantInfo =
                        "Plant after the soil has warmed. Give vines plenty of space.",

                    HarvestInfo =
                        "Harvest when fruits have reached mature color and the stem begins to dry."
                },


                // =================================================
                // LETTUCE
                // =================================================

                new CalendarVegetable
                {
                    Name = "Lettuce",
                    Emoji = "🥬",

                    PlantMonths =
                        new[] { 2, 3, 4, 9, 10, 11 },

                    GrowingMonths =
                        new[] { 3, 4, 5, 9, 10, 11, 12 },

                    HarvestMonths =
                        new[] { 4, 5, 6, 10, 11, 12 },

                    PlantInfo =
                        "Lettuce is best started during cooler periods. Protect it from extreme summer heat.",

                    HarvestInfo =
                        "Harvest young leaves or whole heads before plants become bitter or bolt."
                },


                // =================================================
                // CABBAGE
                // =================================================

                new CalendarVegetable
                {
                    Name = "Cabbage",
                    Emoji = "🥬",

                    PlantMonths =
                        new[] { 2, 3, 4, 8, 9 },

                    GrowingMonths =
                        new[] { 3, 4, 5, 9, 10, 11, 12 },

                    HarvestMonths =
                        new[] { 5, 6, 10, 11, 12 },

                    PlantInfo =
                        "Cabbage prefers cool weather. Start seedlings according to the desired spring or autumn crop.",

                    HarvestInfo =
                        "Harvest firm heads before they split."
                },


                // =================================================
                // BROCCOLI
                // =================================================

                new CalendarVegetable
                {
                    Name = "Broccoli",
                    Emoji = "🥦",

                    PlantMonths =
                        new[] { 2, 3, 8, 9 },

                    GrowingMonths =
                        new[] { 3, 4, 5, 9, 10, 11 },

                    HarvestMonths =
                        new[] { 5, 6, 10, 11 },

                    PlantInfo =
                        "Grow broccoli during cool periods. Avoid extreme heat during head formation.",

                    HarvestInfo =
                        "Cut the main head while the flower buds are still tightly closed."
                },


                // =================================================
                // CAULIFLOWER
                // =================================================

                new CalendarVegetable
                {
                    Name = "Cauliflower",
                    Emoji = "🥦",

                    PlantMonths =
                        new[] { 2, 3, 8, 9 },

                    GrowingMonths =
                        new[] { 3, 4, 5, 9, 10, 11 },

                    HarvestMonths =
                        new[] { 5, 6, 10, 11 },

                    PlantInfo =
                        "Cauliflower grows best during cool, stable weather.",

                    HarvestInfo =
                        "Harvest when the head is firm and compact."
                },


                // =================================================
                // SPINACH
                // =================================================

                new CalendarVegetable
                {
                    Name = "Spinach",
                    Emoji = "🌿",

                    PlantMonths =
                        new[] { 2, 3, 9, 10, 11 },

                    GrowingMonths =
                        new[] { 3, 4, 5, 9, 10, 11, 12 },

                    HarvestMonths =
                        new[] { 4, 5, 10, 11, 12 },

                    PlantInfo =
                        "Sow during cool weather. Avoid the hottest part of summer.",

                    HarvestInfo =
                        "Harvest outer leaves while they are young and tender."
                },


                // =================================================
                // KALE
                // =================================================

                new CalendarVegetable
                {
                    Name = "Kale",
                    Emoji = "🥬",

                    PlantMonths =
                        new[] { 2, 3, 8, 9, 10 },

                    GrowingMonths =
                        new[] { 3, 4, 5, 9, 10, 11, 12 },

                    HarvestMonths =
                        new[] { 5, 6, 10, 11, 12 },

                    PlantInfo =
                        "Kale tolerates cooler conditions and is useful for autumn and spring growing.",

                    HarvestInfo =
                        "Pick the lower leaves regularly while allowing the central growing point to remain."
                },


                // =================================================
                // SWISS CHARD
                // =================================================

                new CalendarVegetable
                {
                    Name = "Swiss Chard",
                    Emoji = "🥬",

                    PlantMonths =
                        new[] { 3, 4, 5, 9, 10 },

                    GrowingMonths =
                        new[] { 4, 5, 6, 7, 8, 9, 10, 11 },

                    HarvestMonths =
                        new[] { 5, 6, 7, 8, 9, 10, 11 },

                    PlantInfo =
                        "Chard can be planted during much of the growing season and handles moderate heat.",

                    HarvestInfo =
                        "Harvest outer leaves while leaving the center intact."
                },


                // =================================================
                // ARUGULA
                // =================================================

                new CalendarVegetable
                {
                    Name = "Arugula",
                    Emoji = "🌿",

                    PlantMonths =
                        new[] { 3, 4, 9, 10, 11 },

                    GrowingMonths =
                        new[] { 3, 4, 5, 9, 10, 11, 12 },

                    HarvestMonths =
                        new[] { 4, 5, 10, 11, 12 },

                    PlantInfo =
                        "Sow during cool periods for the best flavor and slower bolting.",

                    HarvestInfo =
                        "Harvest young leaves for a milder, more tender crop."
                },


                // =================================================
                // CARROT
                // =================================================

                new CalendarVegetable
                {
                    Name = "Carrot",
                    Emoji = "🥕",

                    PlantMonths =
                        new[] { 2, 3, 4, 9, 10 },

                    GrowingMonths =
                        new[] { 3, 4, 5, 9, 10, 11, 12 },

                    HarvestMonths =
                        new[] { 5, 6, 7, 10, 11, 12 },

                    PlantInfo =
                        "Sow directly into loose, stone-free soil. Keep the seedbed moist during germination.",

                    HarvestInfo =
                        "Harvest when roots reach the desired size. Loose soil makes harvesting easier."
                },


                // =================================================
                // BEETROOT
                // =================================================

                new CalendarVegetable
                {
                    Name = "Beetroot",
                    Emoji = "🫜",

                    PlantMonths =
                        new[] { 3, 4, 5, 9, 10 },

                    GrowingMonths =
                        new[] { 4, 5, 6, 9, 10, 11 },

                    HarvestMonths =
                        new[] { 5, 6, 7, 10, 11, 12 },

                    PlantInfo =
                        "Sow directly into loose soil during cool or moderate weather.",

                    HarvestInfo =
                        "Harvest roots once they reach a useful size while they are still tender."
                },


                // =================================================
                // RADISH
                // =================================================

                new CalendarVegetable
                {
                    Name = "Radish",
                    Emoji = "🌱",

                    PlantMonths =
                        new[] { 2, 3, 4, 9, 10, 11 },

                    GrowingMonths =
                        new[] { 3, 4, 5, 9, 10, 11, 12 },

                    HarvestMonths =
                        new[] { 4, 5, 10, 11, 12 },

                    PlantInfo =
                        "Radishes are excellent for quick cool-season crops. Sow directly into the soil.",

                    HarvestInfo =
                        "Harvest promptly because mature roots can become woody or hot."
                },


                // =================================================
                // TURNIP
                // =================================================

                new CalendarVegetable
                {
                    Name = "Turnip",
                    Emoji = "🫜",

                    PlantMonths =
                        new[] { 3, 4, 8, 9, 10 },

                    GrowingMonths =
                        new[] { 4, 5, 9, 10, 11, 12 },

                    HarvestMonths =
                        new[] { 5, 6, 10, 11, 12 },

                    PlantInfo =
                        "Plant during cool periods for tender roots and greens.",

                    HarvestInfo =
                        "Harvest young roots for the best texture."
                },


                // =================================================
                // POTATO
                // =================================================

                new CalendarVegetable
                {
                    Name = "Potato",
                    Emoji = "🥔",

                    PlantMonths =
                        new[] { 2, 3, 4 },

                    GrowingMonths =
                        new[] { 3, 4, 5, 6, 7 },

                    HarvestMonths =
                        new[] { 6, 7, 8 },

                    PlantInfo =
                        "Plant seed potatoes when the soil is workable and no severe frost is expected.",

                    HarvestInfo =
                        "New potatoes can be harvested earlier, while mature potatoes are harvested after the foliage dies back."
                },


                // =================================================
                // SWEET POTATO
                // =================================================

                new CalendarVegetable
                {
                    Name = "Sweet Potato",
                    Emoji = "🍠",

                    PlantMonths =
                        new[] { 4, 5 },

                    GrowingMonths =
                        new[] { 5, 6, 7, 8, 9 },

                    HarvestMonths =
                        new[] { 9, 10 },

                    PlantInfo =
                        "Plant slips only after the soil has become properly warm.",

                    HarvestInfo =
                        "Harvest before cold weather damages the plants and storage roots."
                },


                // =================================================
                // LEEK
                // =================================================

                new CalendarVegetable
                {
                    Name = "Leek",
                    Emoji = "🌱",

                    PlantMonths =
                        new[] { 2, 3, 4, 8, 9 },

                    GrowingMonths =
                        new[] { 3, 4, 5, 6, 9, 10, 11, 12 },

                    HarvestMonths =
                        new[] { 6, 7, 10, 11, 12 },

                    PlantInfo =
                        "Start leeks during cool periods and transplant when seedlings are established.",

                    HarvestInfo =
                        "Leeks can be harvested once the stems have reached a useful size."
                },


                // =================================================
                // PEA
                // =================================================

                new CalendarVegetable
                {
                    Name = "Pea",
                    Emoji = "🫛",

                    PlantMonths =
                        new[] { 2, 3, 9, 10 },

                    GrowingMonths =
                        new[] { 3, 4, 5, 9, 10, 11 },

                    HarvestMonths =
                        new[] { 5, 6, 11 },

                    PlantInfo =
                        "Peas prefer cool weather. Sow before the weather becomes very hot.",

                    HarvestInfo =
                        "Harvest pods regularly while they are tender."
                },


                // =================================================
                // GREEN BEAN
                // =================================================

                new CalendarVegetable
                {
                    Name = "Green Bean",
                    Emoji = "🫘",

                    PlantMonths =
                        new[] { 4, 5, 6, 7 },

                    GrowingMonths =
                        new[] { 5, 6, 7, 8, 9 },

                    HarvestMonths =
                        new[] { 6, 7, 8, 9 },

                    PlantInfo =
                        "Sow once the soil is warm. Climbing varieties need support.",

                    HarvestInfo =
                        "Pick pods frequently while they are young to encourage continued production."
                },


                // =================================================
                // CORN
                // =================================================

                new CalendarVegetable
                {
                    Name = "Corn",
                    Emoji = "🌽",

                    PlantMonths =
                        new[] { 4, 5 },

                    GrowingMonths =
                        new[] { 5, 6, 7, 8, 9 },

                    HarvestMonths =
                        new[] { 7, 8, 9 },

                    PlantInfo =
                        "Plant after the soil warms. Blocks of plants improve pollination.",

                    HarvestInfo =
                        "Sweet corn is generally harvested when kernels are full and milky."
                },


                // =================================================
                // CHICKPEA
                // =================================================

                new CalendarVegetable
                {
                    Name = "Chickpea",
                    Emoji = "🫘",

                    PlantMonths =
                        new[] { 3, 4 },

                    GrowingMonths =
                        new[] { 4, 5, 6, 7 },

                    HarvestMonths =
                        new[] { 7, 8 },

                    PlantInfo =
                        "Sow in well-drained soil during cool to moderate weather.",

                    HarvestInfo =
                        "Harvest green pods for fresh use or allow plants to dry for mature chickpeas."
                },


                // =================================================
                // SOYBEAN
                // =================================================

                new CalendarVegetable
                {
                    Name = "Soybean",
                    Emoji = "🫘",

                    PlantMonths =
                        new[] { 4, 5 },

                    GrowingMonths =
                        new[] { 5, 6, 7, 8, 9 },

                    HarvestMonths =
                        new[] { 8, 9, 10 },

                    PlantInfo =
                        "Plant after the soil has warmed sufficiently.",

                    HarvestInfo =
                        "Harvest green soybeans when pods are full, or allow them to mature and dry."
                },


                // =================================================
                // OKRA
                // =================================================

                new CalendarVegetable
                {
                    Name = "Okra",
                    Emoji = "🌱",

                    PlantMonths =
                        new[] { 4, 5 },

                    GrowingMonths =
                        new[] { 5, 6, 7, 8, 9 },

                    HarvestMonths =
                        new[] { 7, 8, 9, 10 },

                    PlantInfo =
                        "Okra needs warm soil and warm weather. Sow after the cold period has passed.",

                    HarvestInfo =
                        "Harvest young pods regularly before they become tough and fibrous."
                },


                // =================================================
                // MELON
                // =================================================

                new CalendarVegetable
                {
                    Name = "Melon",
                    Emoji = "🍈",

                    PlantMonths =
                        new[] { 4, 5 },

                    GrowingMonths =
                        new[] { 5, 6, 7, 8, 9 },

                    HarvestMonths =
                        new[] { 7, 8, 9 },

                    PlantInfo =
                        "Plant in warm soil with plenty of sunlight and room for vines.",

                    HarvestInfo =
                        "Harvest when the fruit develops mature color, aroma and other signs of ripeness."
                },


                // =================================================
                // WATERMELON
                // =================================================

                new CalendarVegetable
                {
                    Name = "Watermelon",
                    Emoji = "🍉",

                    PlantMonths =
                        new[] { 4, 5 },

                    GrowingMonths =
                        new[] { 5, 6, 7, 8, 9 },

                    HarvestMonths =
                        new[] { 7, 8, 9 },

                    PlantInfo =
                        "Wait for warm soil and give the vines plenty of space.",

                    HarvestInfo =
                        "Harvest when the fruit shows several maturity signs, including a dried tendril and a changing ground spot."
                },


                // =================================================
                // BASIL
                // =================================================

                new CalendarVegetable
                {
                    Name = "Basil",
                    Emoji = "🌿",

                    PlantMonths =
                        new[] { 4, 5 },

                    GrowingMonths =
                        new[] { 5, 6, 7, 8, 9 },

                    HarvestMonths =
                        new[] { 6, 7, 8, 9, 10 },

                    PlantInfo =
                        "Plant after temperatures become reliably warm.",

                    HarvestInfo =
                        "Harvest leaves regularly before flowering for continued leaf production."
                },


                // =================================================
                // PARSLEY
                // =================================================

                new CalendarVegetable
                {
                    Name = "Parsley",
                    Emoji = "🌿",

                    PlantMonths =
                        new[] { 2, 3, 9, 10 },

                    GrowingMonths =
                        new[] { 3, 4, 5, 9, 10, 11, 12 },

                    HarvestMonths =
                        new[] { 4, 5, 6, 10, 11, 12 },

                    PlantInfo =
                        "Parsley prefers moderate temperatures and can be established in spring or autumn.",

                    HarvestInfo =
                        "Harvest outer stems first so the center can continue producing."
                },


                // =================================================
                // DILL
                // =================================================

                new CalendarVegetable
                {
                    Name = "Dill",
                    Emoji = "🌿",

                    PlantMonths =
                        new[] { 3, 4, 5, 9, 10 },

                    GrowingMonths =
                        new[] { 4, 5, 6, 7, 9, 10 },

                    HarvestMonths =
                        new[] { 5, 6, 7, 8, 10, 11 },

                    PlantInfo =
                        "Direct sow dill because it develops a long taproot.",

                    HarvestInfo =
                        "Harvest leaves before flowering or allow plants to flower and produce seeds."
                },


                // =================================================
                // CORIANDER
                // =================================================

                new CalendarVegetable
                {
                    Name = "Coriander",
                    Emoji = "🌿",

                    PlantMonths =
                        new[] { 3, 4, 9, 10, 11 },

                    GrowingMonths =
                        new[] { 3, 4, 5, 9, 10, 11 },

                    HarvestMonths =
                        new[] { 4, 5, 10, 11, 12 },

                    PlantInfo =
                        "Sow during cooler periods because coriander bolts quickly in strong heat.",

                    HarvestInfo =
                        "Harvest leaves young, or allow plants to flower and form seeds."
                },


                // =================================================
                // FENNEL
                // =================================================

                new CalendarVegetable
                {
                    Name = "Fennel",
                    Emoji = "🌿",

                    PlantMonths =
                        new[] { 3, 4, 5, 9 },

                    GrowingMonths =
                        new[] { 4, 5, 6, 7, 8, 9, 10 },

                    HarvestMonths =
                        new[] { 6, 7, 8, 9, 10 },

                    PlantInfo =
                        "Give fennel plenty of space and grow it in fertile, well-drained soil.",

                    HarvestInfo =
                        "Harvest leaves and seeds as needed; bulb-forming types are harvested when the base swells."
                },


                // =================================================
                // MUSTARD GREENS
                // =================================================

                new CalendarVegetable
                {
                    Name = "Mustard Greens",
                    Emoji = "🌿",

                    PlantMonths =
                        new[] { 3, 4, 9, 10, 11 },

                    GrowingMonths =
                        new[] { 3, 4, 5, 9, 10, 11, 12 },

                    HarvestMonths =
                        new[] { 4, 5, 10, 11, 12 },

                    PlantInfo =
                        "Sow during cool weather for tender leaves.",

                    HarvestInfo =
                        "Harvest young leaves regularly for the best texture and flavor."
                },


                // =================================================
                // PAK CHOI
                // =================================================

                new CalendarVegetable
                {
                    Name = "Pak Choi",
                    Emoji = "🥬",

                    PlantMonths =
                        new[] { 3, 4, 9, 10 },

                    GrowingMonths =
                        new[] { 4, 5, 9, 10, 11 },

                    HarvestMonths =
                        new[] { 5, 6, 10, 11 },

                    PlantInfo =
                        "Grow pak choi during cooler periods to reduce bolting.",

                    HarvestInfo =
                        "Harvest young plants whole or pick outer leaves as needed."
                },


                // =================================================
                // BRUSSELS SPROUTS
                // =================================================

                new CalendarVegetable
                {
                    Name = "Brussels Sprouts",
                    Emoji = "🥬",

                    PlantMonths =
                        new[] { 2, 3, 4, 7, 8 },

                    GrowingMonths =
                        new[] { 4, 5, 6, 7, 8, 9, 10, 11 },

                    HarvestMonths =
                        new[] { 10, 11, 12, 1 },

                    PlantInfo =
                        "Start early enough to give plants a long growing season before the coolest harvest period.",

                    HarvestInfo =
                        "Harvest firm sprouts from the lower part of the stem upward."
                },


                // =================================================
                // KOHLRABI
                // =================================================

                new CalendarVegetable
                {
                    Name = "Kohlrabi",
                    Emoji = "🥬",

                    PlantMonths =
                        new[] { 3, 4, 9, 10 },

                    GrowingMonths =
                        new[] { 4, 5, 9, 10, 11 },

                    HarvestMonths =
                        new[] { 5, 6, 10, 11 },

                    PlantInfo =
                        "Grow kohlrabi during cool weather for tender swollen stems.",

                    HarvestInfo =
                        "Harvest before the swollen stem becomes oversized and woody."
                },


                // =================================================
                // PARSNIP
                // =================================================

                new CalendarVegetable
                {
                    Name = "Parsnip",
                    Emoji = "🥕",

                    PlantMonths =
                        new[] { 2, 3, 4 },

                    GrowingMonths =
                        new[] { 3, 4, 5, 6, 7, 8, 9 },

                    HarvestMonths =
                        new[] { 10, 11, 12, 1 },

                    PlantInfo =
                        "Sow directly into deep, loose soil. Germination can be slow.",

                    HarvestInfo =
                        "Parsnips are often harvested after cool weather because it can improve sweetness."
                },


                // =================================================
                // RUTABAGA
                // =================================================

                new CalendarVegetable
                {
                    Name = "Rutabaga",
                    Emoji = "🫜",

                    PlantMonths =
                        new[] { 7, 8, 9 },

                    GrowingMonths =
                        new[] { 8, 9, 10, 11, 12 },

                    HarvestMonths =
                        new[] { 10, 11, 12, 1 },

                    PlantInfo =
                        "Plant for an autumn and winter crop during the cooler part of the season.",

                    HarvestInfo =
                        "Harvest roots once they reach a useful size and remain tender."
                },


                // =================================================
                // DAIKON
                // =================================================

                new CalendarVegetable
                {
                    Name = "Daikon",
                    Emoji = "🥕",

                    PlantMonths =
                        new[] { 3, 4, 8, 9, 10 },

                    GrowingMonths =
                        new[] { 4, 5, 9, 10, 11 },

                    HarvestMonths =
                        new[] { 5, 6, 10, 11, 12 },

                    PlantInfo =
                        "Sow directly into deep, loose soil. Autumn sowings can work especially well.",

                    HarvestInfo =
                        "Harvest before roots become excessively large or woody."
                },


                // =================================================
                // ARTICHOKE
                // =================================================

                new CalendarVegetable
                {
                    Name = "Artichoke",
                    Emoji = "🌿",

                    PlantMonths =
                        new[] { 2, 3, 4 },

                    GrowingMonths =
                        new[] { 3, 4, 5, 6, 7, 8, 9 },

                    HarvestMonths =
                        new[] { 5, 6, 7, 8 },

                    PlantInfo =
                        "Artichokes need space and a long growing period.",

                    HarvestInfo =
                        "Harvest immature flower buds before they open."
                },


                // =================================================
                // ASPARAGUS
                // =================================================

                new CalendarVegetable
                {
                    Name = "Asparagus",
                    Emoji = "🌱",

                    PlantMonths =
                        new[] { 2, 3, 4 },

                    GrowingMonths =
                        new[] { 3, 4, 5, 6, 7, 8 },

                    HarvestMonths =
                        new[] { 4, 5, 6 },

                    PlantInfo =
                        "Establish asparagus carefully because a bed can remain productive for many years.",

                    HarvestInfo =
                        "Harvest young shoots during the spring harvest period, especially from established plants."
                },


                // =================================================
                // HORSERADISH
                // =================================================

                new CalendarVegetable
                {
                    Name = "Horseradish",
                    Emoji = "🌿",

                    PlantMonths =
                        new[] { 2, 3, 10, 11 },

                    GrowingMonths =
                        new[] { 3, 4, 5, 6, 7, 8, 9, 10 },

                    HarvestMonths =
                        new[] { 10, 11, 12 },

                    PlantInfo =
                        "Plant root cuttings in deep, loose soil where the plant can remain for several years.",

                    HarvestInfo =
                        "Harvest mature roots in autumn or when the roots have reached a useful size."
                }
            };
        }
    }
}