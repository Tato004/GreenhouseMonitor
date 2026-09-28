using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Media.Effects;

namespace GreenhouseMonitor
{
    public partial class GrowingCalendarPage : Page
    {
        private class CalendarVegetable
        {
            public string Name { get; set; } = "";
            public string Emoji { get; set; } = "";
            public string Description { get; set; } = "";
            public string PlantInfo { get; set; } = "";
            public string GrowingInfo { get; set; } = "";
            public string HarvestInfo { get; set; } = "";

            public List<int> PlantMonths { get; set; } = new();
            public List<int> GrowingMonths { get; set; } = new();
            public List<int> HarvestMonths { get; set; } = new();
        }

        private readonly List<CalendarVegetable> vegetables;

        public GrowingCalendarPage()
        {
            InitializeComponent();

            vegetables = CreateCalendarData();

            MonthComboBox.Items.Clear();

            for (int i = 1; i <= 12; i++)
            {
                MonthComboBox.Items.Add(GetMonthName(i));
            }

            MonthComboBox.SelectedIndex = DateTime.Now.Month - 1;

            Loaded += GrowingCalendarPage_Loaded;
        }

        private void GrowingCalendarPage_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            DisplayCalendar(DateTime.Now.Month);
        }

        private void MonthComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (MonthComboBox.SelectedIndex < 0)
                return;

            int month = MonthComboBox.SelectedIndex + 1;

            DisplayCalendar(month);
        }

        private void DisplayCalendar(int month)
        {
            if (PlantNowPanel == null ||
                GrowingPanel == null ||
                HarvestPanel == null ||
                ComingSoonPanel == null)
            {
                return;
            }

            PlantNowPanel.Children.Clear();
            GrowingPanel.Children.Clear();
            HarvestPanel.Children.Clear();
            ComingSoonPanel.Children.Clear();

            List<CalendarVegetable> plantNow =
                vegetables
                    .Where(v => v.PlantMonths.Contains(month))
                    .ToList();

            List<CalendarVegetable> growing =
                vegetables
                    .Where(v =>
                        v.GrowingMonths.Contains(month) &&
                        !v.PlantMonths.Contains(month) &&
                        !v.HarvestMonths.Contains(month))
                    .ToList();

            List<CalendarVegetable> harvest =
                vegetables
                    .Where(v => v.HarvestMonths.Contains(month))
                    .ToList();

            int nextMonth = month == 12 ? 1 : month + 1;

            List<CalendarVegetable> comingSoon =
                vegetables
                    .Where(v =>
                        v.PlantMonths.Contains(nextMonth) &&
                        !v.PlantMonths.Contains(month))
                    .ToList();

            foreach (CalendarVegetable vegetable in plantNow)
            {
                PlantNowPanel.Children.Add(
                    CreateCalendarCard(vegetable, "plant"));
            }

            foreach (CalendarVegetable vegetable in growing)
            {
                GrowingPanel.Children.Add(
                    CreateCalendarCard(vegetable, "growing"));
            }

            foreach (CalendarVegetable vegetable in harvest)
            {
                HarvestPanel.Children.Add(
                    CreateCalendarCard(vegetable, "harvest"));
            }

            foreach (CalendarVegetable vegetable in comingSoon)
            {
                ComingSoonPanel.Children.Add(
                    CreateCalendarCard(vegetable, "coming"));
            }

            if (plantNow.Count == 0)
            {
                PlantNowPanel.Children.Add(
                    CreateEmptyMessage("Nothing specific to plant this month."));
            }

            if (growing.Count == 0)
            {
                GrowingPanel.Children.Add(
                    CreateEmptyMessage("No crops are listed as actively growing."));
            }

            if (harvest.Count == 0)
            {
                HarvestPanel.Children.Add(
                    CreateEmptyMessage("No major harvests are listed for this month."));
            }

            if (comingSoon.Count == 0)
            {
                ComingSoonPanel.Children.Add(
                    CreateEmptyMessage("No major planting period is coming next month."));
            }
        }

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

        // FIXED:
        // Vegetable image filenames keep their spaces.
        //
        // Example:
        // "Brussels Sprouts" -> "brussels sprouts.jpg"
        // "Green Bean"       -> "green bean.jpg"
        // "Sweet Potato"     -> "sweet potato.jpg"
        private ImageSource? GetVegetableImage(string vegetableName)
        {
            try
            {
                string fileName =
                    vegetableName
                        .ToLowerInvariant()
                        .Replace("'", "");

                Uri imageUri = new Uri(
                    $"pack://application:,,,/GreenhouseMonitor;component/Images/Vegetables/{fileName}.jpg",
                    UriKind.Absolute);

                BitmapImage image = new BitmapImage();

                image.BeginInit();
                image.UriSource = imageUri;
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.EndInit();

                return image;
            }
            catch
            {
                return null;
            }
        }

        private Border CreateCalendarCard(
            CalendarVegetable vegetable,
            string status)
        {
            Border card = new Border
            {
                Width = 190,
                Height = 245,
                Margin = new Thickness(8),
                Padding = new Thickness(10),
                CornerRadius = new CornerRadius(14),
                Background =
                    (Brush)FindResource("CardBackground"),
                BorderBrush =
                    (Brush)FindResource("BorderBrush"),
                BorderThickness = new Thickness(1),
                Cursor = Cursors.Hand
            };

            StackPanel content = new StackPanel();

            Grid imageContainer = new Grid
            {
                Height = 125
            };

            ImageSource? imageSource =
                GetVegetableImage(vegetable.Name);

            if (imageSource != null)
            {
                Image image = new Image
                {
                    Source = imageSource,
                    Stretch = Stretch.UniformToFill
                };

                imageContainer.Children.Add(image);
            }
            else
            {
                TextBlock emoji = new TextBlock
                {
                    Text = vegetable.Emoji,
                    FontSize = 58,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };

                imageContainer.Children.Add(emoji);
            }

            content.Children.Add(imageContainer);

            TextBlock name = new TextBlock
            {
                Text = vegetable.Name,
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground =
                    (Brush)FindResource("AppForeground"),
                HorizontalAlignment = HorizontalAlignment.Center,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 8, 0, 4)
            };

            content.Children.Add(name);

            TextBlock statusText = new TextBlock
            {
                Text = GetStatusText(status),
                FontSize = 13,
                Foreground =
                    (Brush)FindResource("SecondaryText"),
                HorizontalAlignment = HorizontalAlignment.Center,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap
            };

            content.Children.Add(statusText);

            TextBlock clickText = new TextBlock
            {
                Text = "Click for details",
                FontSize = 11,
                Foreground =
                    (Brush)FindResource("SecondaryText"),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 6, 0, 0),
                Opacity = 0.75
            };

            content.Children.Add(clickText);

            card.Child = content;

            card.MouseEnter += (sender, e) =>
            {
                card.BorderBrush =
                    (Brush)FindResource("AccentBrush");

                ScaleTransform scale =
                    new ScaleTransform(1.03, 1.03);

                card.RenderTransform = scale;
                card.RenderTransformOrigin =
                    new Point(0.5, 0.5);

                DoubleAnimation animation =
                    new DoubleAnimation
                    {
                        To = 1.03,
                        Duration =
                            new Duration(
                                TimeSpan.FromMilliseconds(120))
                    };

                scale.BeginAnimation(
                    ScaleTransform.ScaleXProperty,
                    animation);

                scale.BeginAnimation(
                    ScaleTransform.ScaleYProperty,
                    animation);
            };

            card.MouseLeave += (sender, e) =>
            {
                card.BorderBrush =
                    (Brush)FindResource("BorderBrush");

                ScaleTransform scale =
                    card.RenderTransform as ScaleTransform
                    ?? new ScaleTransform(1, 1);

                card.RenderTransform = scale;

                DoubleAnimation animation =
                    new DoubleAnimation
                    {
                        To = 1.0,
                        Duration =
                            new Duration(
                                TimeSpan.FromMilliseconds(120))
                    };

                scale.BeginAnimation(
                    ScaleTransform.ScaleXProperty,
                    animation);

                scale.BeginAnimation(
                    ScaleTransform.ScaleYProperty,
                    animation);
            };

            card.MouseLeftButtonUp += (sender, e) =>
            {
                ShowCalendarDetails(
                    vegetable,
                    status);
            };

            return card;
        }

        private TextBlock CreateEmptyMessage(string message)
        {
            return new TextBlock
            {
                Text = message,
                FontSize = 15,
                Foreground =
                    (Brush)FindResource("SecondaryText"),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(12),
                HorizontalAlignment = HorizontalAlignment.Center
            };
        }

        private string GetStatusText(string status)
        {
            return status switch
            {
                "plant" => "🌱 Plant now",
                "growing" => "🌿 Growing",
                "harvest" => "🧺 Harvest",
                "coming" => "⏭️ Coming soon",
                _ => ""
            };
        }

        private string GetCardInformation(
            CalendarVegetable vegetable,
            string status)
        {
            return status switch
            {
                "plant" => vegetable.PlantInfo,
                "growing" => vegetable.GrowingInfo,
                "harvest" => vegetable.HarvestInfo,
                "coming" =>
                    $"Planting period begins in {GetMonthName(
                        DateTime.Now.Month == 12
                            ? 1
                            : DateTime.Now.Month + 1)}.",
                _ => vegetable.Description
            };
        }

        private void ShowCalendarDetails(
            CalendarVegetable vegetable,
            string status)
        {
            string information =
                GetCardInformation(
                    vegetable,
                    status);

            string message =
                $"{vegetable.Emoji} {vegetable.Name}\n\n" +
                $"{vegetable.Description}\n\n" +
                $"{GetStatusText(status)}\n\n" +
                $"{information}";

            MessageBox.Show(
                message,
                $"{vegetable.Name} — Growing Calendar",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private List<CalendarVegetable> CreateCalendarData()
        {
            return new List<CalendarVegetable>
            {
                new CalendarVegetable
                {
                    Name = "Garlic",
                    Emoji = "🧄",
                    Description = "A cool-season bulb that benefits from autumn planting.",
                    PlantMonths = new List<int> { 9, 10, 11 },
                    GrowingMonths = new List<int> { 10, 11, 12, 1, 2, 3, 4, 5 },
                    HarvestMonths = new List<int> { 5, 6 },
                    PlantInfo = "Plant cloves in autumn, preferably October–November. Plant individual cloves with the pointed end upward.",
                    GrowingInfo = "Garlic develops through the cool months and continues bulb formation during spring.",
                    HarvestInfo = "Harvest when several lower leaves have turned yellow/brown and the bulbs have reached good size."
                },

                new CalendarVegetable
                {
                    Name = "Onion",
                    Emoji = "🧅",
                    Description = "A versatile crop that can be grown from sets or seed.",
                    PlantMonths = new List<int> { 2, 3, 9, 10, 11 },
                    GrowingMonths = new List<int> { 3, 4, 5, 6, 7, 8, 9, 10 },
                    HarvestMonths = new List<int> { 6, 7, 8, 9 },
                    PlantInfo = "For spring planting, sow or plant sets from February–April. Autumn planting is also possible for suitable varieties.",
                    GrowingInfo = "Keep the bed weed-free and avoid excessive nitrogen once bulbs begin swelling.",
                    HarvestInfo = "Harvest bulb onions when the tops bend over and the foliage begins drying."
                },

                new CalendarVegetable
                {
                    Name = "Tomato",
                    Emoji = "🍅",
                    Description = "A warm-season crop that needs plenty of sunlight.",
                    PlantMonths = new List<int> { 2, 3, 4, 5 },
                    GrowingMonths = new List<int> { 4, 5, 6, 7, 8, 9, 10 },
                    HarvestMonths = new List<int> { 6, 7, 8, 9, 10 },
                    PlantInfo = "Start seeds indoors around February–March. Transplant outdoors after the danger of damaging cold has passed, usually late April–May.",
                    GrowingInfo = "Give tomatoes full sun, support tall plants, and water deeply and consistently.",
                    HarvestInfo = "Harvest ripe fruit regularly. In warm Georgian conditions, production can continue well into September or October."
                },

                new CalendarVegetable
                {
                    Name = "Cucumber",
                    Emoji = "🥒",
                    Description = "A fast-growing warm-season vine.",
                    PlantMonths = new List<int> { 4, 5, 6 },
                    GrowingMonths = new List<int> { 5, 6, 7, 8, 9 },
                    HarvestMonths = new List<int> { 6, 7, 8, 9 },
                    PlantInfo = "Sow outdoors once soil and weather are warm, generally from late April through June.",
                    GrowingInfo = "Provide regular moisture and plenty of sunlight. Trellising can save space.",
                    HarvestInfo = "Pick cucumbers frequently while they are young and firm."
                },

                new CalendarVegetable
                {
                    Name = "Pepper",
                    Emoji = "🌶️",
                    Description = "A warm-season crop with a long growing period.",
                    PlantMonths = new List<int> { 2, 3, 4, 5 },
                    GrowingMonths = new List<int> { 5, 6, 7, 8, 9, 10 },
                    HarvestMonths = new List<int> { 7, 8, 9, 10 },
                    PlantInfo = "Start seeds indoors in February–March. Transplant outdoors once temperatures are reliably warm.",
                    GrowingInfo = "Peppers need warmth, sunlight, and consistent watering during fruit development.",
                    HarvestInfo = "Harvest green peppers when mature, or leave them longer for full color and stronger flavor."
                },

                new CalendarVegetable
                {
                    Name = "Eggplant",
                    Emoji = "🍆",
                    Description = "A heat-loving vegetable suited to hot Georgian summers.",
                    PlantMonths = new List<int> { 2, 3, 4, 5 },
                    GrowingMonths = new List<int> { 5, 6, 7, 8, 9, 10 },
                    HarvestMonths = new List<int> { 7, 8, 9, 10 },
                    PlantInfo = "Start seeds indoors in February–March and transplant outdoors after consistent warm weather.",
                    GrowingInfo = "Eggplant grows particularly well during hot summer weather with adequate water.",
                    HarvestInfo = "Pick fruit while glossy and firm before seeds become large and the flesh becomes coarse."
                },

                new CalendarVegetable
                {
                    Name = "Zucchini",
                    Emoji = "🥒",
                    Description = "A productive summer squash that grows quickly.",
                    PlantMonths = new List<int> { 4, 5, 6 },
                    GrowingMonths = new List<int> { 5, 6, 7, 8, 9 },
                    HarvestMonths = new List<int> { 6, 7, 8, 9 },
                    PlantInfo = "Sow outdoors from late April through June once the soil has warmed.",
                    GrowingInfo = "Give plants plenty of space, sunlight, and regular water.",
                    HarvestInfo = "Harvest young fruits frequently to keep plants producing."
                },

                new CalendarVegetable
                {
                    Name = "Pumpkin",
                    Emoji = "🎃",
                    Description = "A warm-season vine requiring substantial space.",
                    PlantMonths = new List<int> { 4, 5 },
                    GrowingMonths = new List<int> { 5, 6, 7, 8, 9, 10 },
                    HarvestMonths = new List<int> { 9, 10 },
                    PlantInfo = "Plant after the danger of cold has passed, generally April–May.",
                    GrowingInfo = "Allow plenty of room for vines and keep moisture reasonably consistent while fruits develop.",
                    HarvestInfo = "Harvest when fruits are fully mature and the rind has hardened."
                },

                new CalendarVegetable
                {
                    Name = "Lettuce",
                    Emoji = "🥬",
                    Description = "A cool-season leafy crop that dislikes extreme summer heat.",
                    PlantMonths = new List<int> { 2, 3, 4, 9, 10, 11 },
                    GrowingMonths = new List<int> { 3, 4, 5, 9, 10, 11, 12 },
                    HarvestMonths = new List<int> { 4, 5, 6, 10, 11, 12 },
                    PlantInfo = "Best planted in spring and autumn. Avoid the hottest part of summer.",
                    GrowingInfo = "Keep soil evenly moist and harvest before plants bolt in hot weather.",
                    HarvestInfo = "Harvest outer leaves continuously or cut the whole head."
                },

                new CalendarVegetable
                {
                    Name = "Cabbage",
                    Emoji = "🥬",
                    Description = "A cool-season brassica suitable for spring and autumn crops.",
                    PlantMonths = new List<int> { 2, 3, 4, 8, 9, 10 },
                    GrowingMonths = new List<int> { 3, 4, 5, 9, 10, 11, 12, 1 },
                    HarvestMonths = new List<int> { 5, 6, 10, 11, 12, 1 },
                    PlantInfo = "Start spring crops from February–April and autumn crops from August–October.",
                    GrowingInfo = "Protect young plants from cabbage pests and keep moisture consistent.",
                    HarvestInfo = "Harvest firm heads before they split."
                },

                new CalendarVegetable
                {
                    Name = "Broccoli",
                    Emoji = "🥦",
                    Description = "A cool-season brassica that performs best outside extreme heat.",
                    PlantMonths = new List<int> { 2, 3, 8, 9 },
                    GrowingMonths = new List<int> { 3, 4, 5, 9, 10, 11, 12 },
                    HarvestMonths = new List<int> { 5, 6, 10, 11, 12 },
                    PlantInfo = "Plant in early spring or late summer for an autumn crop.",
                    GrowingInfo = "Keep plants well watered and monitor for cabbage worms and other brassica pests.",
                    HarvestInfo = "Cut the main head while the buds are tight, before yellow flowers open."
                },

                new CalendarVegetable
                {
                    Name = "Cauliflower",
                    Emoji = "🥦",
                    Description = "A cool-season brassica requiring steady growing conditions.",
                    PlantMonths = new List<int> { 2, 3, 8, 9 },
                    GrowingMonths = new List<int> { 3, 4, 5, 9, 10, 11 },
                    HarvestMonths = new List<int> { 5, 6, 10, 11, 12 },
                    PlantInfo = "Grow as a spring or autumn crop, avoiding the strongest summer heat.",
                    GrowingInfo = "Consistent moisture is important for forming compact heads.",
                    HarvestInfo = "Harvest when the head is firm and compact."
                },

                new CalendarVegetable
                {
                    Name = "Spinach",
                    Emoji = "🌿",
                    Description = "A cool-season leafy vegetable.",
                    PlantMonths = new List<int> { 2, 3, 9, 10, 11 },
                    GrowingMonths = new List<int> { 3, 4, 5, 9, 10, 11, 12, 1 },
                    HarvestMonths = new List<int> { 4, 5, 10, 11, 12, 1 },
                    PlantInfo = "Sow during cool periods in early spring or autumn.",
                    GrowingInfo = "Spinach grows quickly in cool weather but bolts during prolonged heat.",
                    HarvestInfo = "Pick young leaves continuously or harvest mature plants."
                },

                new CalendarVegetable
                {
                    Name = "Kale",
                    Emoji = "🥬",
                    Description = "A hardy leafy brassica that tolerates cool weather.",
                    PlantMonths = new List<int> { 2, 3, 8, 9, 10 },
                    GrowingMonths = new List<int> { 3, 4, 5, 9, 10, 11, 12, 1 },
                    HarvestMonths = new List<int> { 5, 6, 10, 11, 12, 1 },
                    PlantInfo = "Plant in early spring or late summer/autumn.",
                    GrowingInfo = "Kale can continue growing through cool weather with protection when necessary.",
                    HarvestInfo = "Harvest the lower leaves first and allow the central growing point to continue."
                },

                new CalendarVegetable
                {
                    Name = "Swiss Chard",
                    Emoji = "🥬",
                    Description = "A leafy crop that tolerates more heat than spinach.",
                    PlantMonths = new List<int> { 3, 4, 5, 9, 10 },
                    GrowingMonths = new List<int> { 4, 5, 6, 7, 8, 9, 10, 11 },
                    HarvestMonths = new List<int> { 5, 6, 7, 8, 9, 10, 11 },
                    PlantInfo = "Sow in spring or early autumn.",
                    GrowingInfo = "Keep harvesting outer leaves to encourage new growth.",
                    HarvestInfo = "Pick individual leaves as needed throughout the growing season."
                },

                new CalendarVegetable
                {
                    Name = "Arugula",
                    Emoji = "🌿",
                    Description = "A fast-growing cool-season leafy green.",
                    PlantMonths = new List<int> { 3, 4, 9, 10, 11 },
                    GrowingMonths = new List<int> { 3, 4, 5, 9, 10, 11, 12 },
                    HarvestMonths = new List<int> { 4, 5, 10, 11, 12 },
                    PlantInfo = "Sow in early spring or autumn.",
                    GrowingInfo = "Hot weather makes arugula more likely to bolt and become strongly peppery.",
                    HarvestInfo = "Harvest young leaves for a milder flavor."
                },

                new CalendarVegetable
                {
                    Name = "Carrot",
                    Emoji = "🥕",
                    Description = "A root crop that prefers loose, stone-free soil.",
                    PlantMonths = new List<int> { 2, 3, 4, 9, 10 },
                    GrowingMonths = new List<int> { 3, 4, 5, 6, 9, 10, 11, 12 },
                    HarvestMonths = new List<int> { 5, 6, 7, 10, 11, 12, 1 },
                    PlantInfo = "Sow directly into loose soil during spring or autumn.",
                    GrowingInfo = "Keep the seedbed evenly moist during germination and avoid compacted soil.",
                    HarvestInfo = "Harvest when roots reach the desired size."
                },

                new CalendarVegetable
                {
                    Name = "Beetroot",
                    Emoji = "🫜",
                    Description = "A reliable root crop for cool and moderate weather.",
                    PlantMonths = new List<int> { 3, 4, 5, 9, 10 },
                    GrowingMonths = new List<int> { 4, 5, 6, 9, 10, 11, 12 },
                    HarvestMonths = new List<int> { 5, 6, 7, 10, 11, 12 },
                    PlantInfo = "Sow directly in spring or early autumn.",
                    GrowingInfo = "Thin seedlings so roots have enough space to develop.",
                    HarvestInfo = "Harvest roots when they reach a useful size; young leaves are also edible."
                },

                new CalendarVegetable
                {
                    Name = "Radish",
                    Emoji = "🌱",
                    Description = "A very fast-growing root crop.",
                    PlantMonths = new List<int> { 2, 3, 4, 9, 10, 11 },
                    GrowingMonths = new List<int> { 3, 4, 5, 9, 10, 11, 12 },
                    HarvestMonths = new List<int> { 4, 5, 10, 11, 12 },
                    PlantInfo = "Sow directly every few weeks during cool weather for continuous harvests.",
                    GrowingInfo = "Hot weather can make radishes woody or overly spicy.",
                    HarvestInfo = "Pull when roots reach the desired size."
                },

                new CalendarVegetable
                {
                    Name = "Turnip",
                    Emoji = "🫜",
                    Description = "A cool-season root crop with edible greens.",
                    PlantMonths = new List<int> { 3, 4, 8, 9, 10 },
                    GrowingMonths = new List<int> { 4, 5, 9, 10, 11, 12 },
                    HarvestMonths = new List<int> { 5, 6, 10, 11, 12, 1 },
                    PlantInfo = "Plant in spring or late summer/autumn.",
                    GrowingInfo = "Keep plants growing steadily for tender roots.",
                    HarvestInfo = "Harvest roots before they become excessively large and woody."
                },

                new CalendarVegetable
                {
                    Name = "Potato",
                    Emoji = "🥔",
                    Description = "A cool-season tuber crop that prefers loose soil.",
                    PlantMonths = new List<int> { 2, 3, 4 },
                    GrowingMonths = new List<int> { 3, 4, 5, 6, 7 },
                    HarvestMonths = new List<int> { 6, 7, 8 },
                    PlantInfo = "Plant seed potatoes in late winter or spring once soil conditions allow.",
                    GrowingInfo = "Hill soil around developing plants and avoid prolonged waterlogging.",
                    HarvestInfo = "Harvest new potatoes earlier or wait until foliage dies back for mature storage potatoes."
                },

                new CalendarVegetable
                {
                    Name = "Sweet Potato",
                    Emoji = "🍠",
                    Description = "A heat-loving crop with a long warm growing season.",
                    PlantMonths = new List<int> { 5, 6 },
                    GrowingMonths = new List<int> { 6, 7, 8, 9, 10 },
                    HarvestMonths = new List<int> { 9, 10 },
                    PlantInfo = "Plant slips outdoors once the soil is warm and frost is no longer a concern.",
                    GrowingInfo = "Requires a long warm season and well-drained soil.",
                    HarvestInfo = "Harvest before cold weather and allow roots to cure before storage."
                },

                new CalendarVegetable
                {
                    Name = "Leek",
                    Emoji = "🧅",
                    Description = "A hardy allium with a long growing period.",
                    PlantMonths = new List<int> { 2, 3, 4, 8, 9 },
                    GrowingMonths = new List<int> { 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 },
                    HarvestMonths = new List<int> { 6, 7, 10, 11, 12, 1 },
                    PlantInfo = "Start early spring crops or establish late-summer/autumn plantings.",
                    GrowingInfo = "Gradually mound soil around stems if a longer white section is desired.",
                    HarvestInfo = "Harvest when stems have reached useful thickness."
                },

                new CalendarVegetable
                {
                    Name = "Pea",
                    Emoji = "🫛",
                    Description = "A cool-season legume that dislikes extreme heat.",
                    PlantMonths = new List<int> { 2, 3, 9, 10 },
                    GrowingMonths = new List<int> { 3, 4, 5, 9, 10, 11 },
                    HarvestMonths = new List<int> { 5, 6, 11, 12 },
                    PlantInfo = "Sow in early spring or autumn while temperatures are moderate.",
                    GrowingInfo = "Provide support for climbing varieties and keep soil reasonably moist.",
                    HarvestInfo = "Pick green pods regularly while peas are tender."
                },

                new CalendarVegetable
                {
                    Name = "Green Bean",
                    Emoji = "🫘",
                    Description = "A warm-season legume that grows quickly.",
                    PlantMonths = new List<int> { 4, 5, 6, 7 },
                    GrowingMonths = new List<int> { 5, 6, 7, 8, 9 },
                    HarvestMonths = new List<int> { 6, 7, 8, 9 },
                    PlantInfo = "Direct sow after the soil has warmed, with repeated sowings possible through early summer.",
                    GrowingInfo = "Provide support for climbing beans and regular water during flowering and pod formation.",
                    HarvestInfo = "Pick pods frequently while they are young and tender."
                },

                new CalendarVegetable
                {
                    Name = "Corn",
                    Emoji = "🌽",
                    Description = "A warm-season crop that needs sun and space.",
                    PlantMonths = new List<int> { 4, 5 },
                    GrowingMonths = new List<int> { 5, 6, 7, 8, 9 },
                    HarvestMonths = new List<int> { 7, 8, 9 },
                    PlantInfo = "Sow after the soil has warmed, usually April–May.",
                    GrowingInfo = "Plant in blocks rather than one long row when possible to improve pollination.",
                    HarvestInfo = "For sweet corn, harvest when kernels are full and milky. For dry corn, leave ears longer until kernels harden."
                },

                new CalendarVegetable
                {
                    Name = "Chickpea",
                    Emoji = "🫘",
                    Description = "A relatively drought-tolerant cool-season legume.",
                    PlantMonths = new List<int> { 3, 4 },
                    GrowingMonths = new List<int> { 4, 5, 6, 7 },
                    HarvestMonths = new List<int> { 7, 8 },
                    PlantInfo = "Sow in early spring once soil can be worked.",
                    GrowingInfo = "Avoid excessive watering and provide good drainage.",
                    HarvestInfo = "For dry chickpeas, allow pods and plants to dry before harvesting."
                },

                new CalendarVegetable
                {
                    Name = "Soybean",
                    Emoji = "🫘",
                    Description = "A warm-season legume requiring a long growing season.",
                    PlantMonths = new List<int> { 4, 5 },
                    GrowingMonths = new List<int> { 5, 6, 7, 8, 9 },
                    HarvestMonths = new List<int> { 8, 9, 10 },
                    PlantInfo = "Sow once the soil has warmed well in spring.",
                    GrowingInfo = "Keep plants growing steadily during flowering and pod development.",
                    HarvestInfo = "Harvest green soybeans when pods are plump, or leave them to mature for dry beans."
                },

                new CalendarVegetable
                {
                    Name = "Okra",
                    Emoji = "🌿",
                    Description = "A heat-loving vegetable that performs well in hot summers.",
                    PlantMonths = new List<int> { 5, 6 },
                    GrowingMonths = new List<int> { 6, 7, 8, 9, 10 },
                    HarvestMonths = new List<int> { 7, 8, 9, 10 },
                    PlantInfo = "Sow after the soil becomes reliably warm.",
                    GrowingInfo = "Okra loves heat and sunlight. Keep plants watered during very dry periods.",
                    HarvestInfo = "Pick young pods every few days before they become tough."
                },

                new CalendarVegetable
                {
                    Name = "Melon",
                    Emoji = "🍈",
                    Description = "A warm-season vine requiring heat and plenty of sunlight.",
                    PlantMonths = new List<int> { 4, 5 },
                    GrowingMonths = new List<int> { 5, 6, 7, 8, 9 },
                    HarvestMonths = new List<int> { 7, 8, 9 },
                    PlantInfo = "Plant after the soil has warmed in April–May.",
                    GrowingInfo = "Provide plenty of sunlight and space for vines.",
                    HarvestInfo = "Harvest when the fruit develops its characteristic aroma and signs of maturity."
                },

                new CalendarVegetable
                {
                    Name = "Watermelon",
                    Emoji = "🍉",
                    Description = "A heat-loving vine particularly suited to hot summers.",
                    PlantMonths = new List<int> { 4, 5 },
                    GrowingMonths = new List<int> { 5, 6, 7, 8, 9 },
                    HarvestMonths = new List<int> { 7, 8, 9 },
                    PlantInfo = "Sow after the soil becomes warm, usually April–May.",
                    GrowingInfo = "Give vines plenty of room, sunlight, and adequate water during fruit development.",
                    HarvestInfo = "Look for several maturity signs such as a dried tendril and a yellowing ground spot."
                },

                new CalendarVegetable
                {
                    Name = "Basil",
                    Emoji = "🌿",
                    Description = "A warm-season herb that dislikes cold temperatures.",
                    PlantMonths = new List<int> { 4, 5, 6 },
                    GrowingMonths = new List<int> { 5, 6, 7, 8, 9, 10 },
                    HarvestMonths = new List<int> { 6, 7, 8, 9, 10 },
                    PlantInfo = "Start indoors or sow outdoors after the weather becomes consistently warm.",
                    GrowingInfo = "Pinch growing tips regularly to encourage branching and delay flowering.",
                    HarvestInfo = "Harvest leaves throughout the warm season."
                },

                new CalendarVegetable
                {
                    Name = "Parsley",
                    Emoji = "🌿",
                    Description = "A hardy herb that grows well during cool periods.",
                    PlantMonths = new List<int> { 2, 3, 9, 10 },
                    GrowingMonths = new List<int> { 3, 4, 5, 6, 9, 10, 11, 12, 1 },
                    HarvestMonths = new List<int> { 4, 5, 6, 10, 11, 12, 1 },
                    PlantInfo = "Sow in spring or autumn. Germination can be slow.",
                    GrowingInfo = "Keep the seedbed moist during germination and harvest outer stems first.",
                    HarvestInfo = "Cut stems from the outside of the plant as needed."
                },

                new CalendarVegetable
                {
                    Name = "Dill",
                    Emoji = "🌿",
                    Description = "A fast-growing herb that prefers moderate temperatures.",
                    PlantMonths = new List<int> { 3, 4, 5, 9, 10 },
                    GrowingMonths = new List<int> { 4, 5, 6, 7, 8, 9, 10 },
                    HarvestMonths = new List<int> { 5, 6, 7, 8, 10, 11 },
                    PlantInfo = "Direct sow in spring or autumn.",
                    GrowingInfo = "Avoid disturbing the deep root once established.",
                    HarvestInfo = "Harvest leaves before heavy flowering or allow seed heads to mature."
                },

                new CalendarVegetable
                {
                    Name = "Coriander",
                    Emoji = "🌿",
                    Description = "A cool-season herb that bolts quickly in hot weather.",
                    PlantMonths = new List<int> { 3, 4, 9, 10, 11 },
                    GrowingMonths = new List<int> { 3, 4, 5, 9, 10, 11, 12 },
                    HarvestMonths = new List<int> { 4, 5, 10, 11, 12 },
                    PlantInfo = "Sow in spring or autumn rather than during peak summer heat.",
                    GrowingInfo = "Succession sowing provides a more continuous supply of leaves.",
                    HarvestInfo = "Harvest leaves young or allow plants to flower and produce coriander seed."
                },

                new CalendarVegetable
                {
                    Name = "Fennel",
                    Emoji = "🌿",
                    Description = "An aromatic herb with a long growing period.",
                    PlantMonths = new List<int> { 3, 4, 5, 9 },
                    GrowingMonths = new List<int> { 4, 5, 6, 7, 8, 9, 10 },
                    HarvestMonths = new List<int> { 6, 7, 8, 9, 10 },
                    PlantInfo = "Sow in spring or early autumn depending on the desired harvest.",
                    GrowingInfo = "Give plants adequate space and sunlight.",
                    HarvestInfo = "Harvest leaves as needed or allow seed heads to mature."
                },

                new CalendarVegetable
                {
                    Name = "Mustard Greens",
                    Emoji = "🌿",
                    Description = "A quick-growing cool-season leafy crop.",
                    PlantMonths = new List<int> { 3, 4, 9, 10, 11 },
                    GrowingMonths = new List<int> { 3, 4, 5, 9, 10, 11, 12 },
                    HarvestMonths = new List<int> { 4, 5, 10, 11, 12 },
                    PlantInfo = "Sow directly during cool weather in spring or autumn.",
                    GrowingInfo = "Hot conditions encourage bolting and stronger flavors.",
                    HarvestInfo = "Harvest young leaves for a milder taste."
                },

                new CalendarVegetable
                {
                    Name = "Pak Choi",
                    Emoji = "🥬",
                    Description = "A fast-growing Asian brassica that prefers cool weather.",
                    PlantMonths = new List<int> { 3, 4, 9, 10 },
                    GrowingMonths = new List<int> { 4, 5, 9, 10, 11, 12 },
                    HarvestMonths = new List<int> { 5, 6, 10, 11, 12 },
                    PlantInfo = "Grow in spring or autumn and avoid peak summer heat.",
                    GrowingInfo = "Keep plants well watered for tender stems.",
                    HarvestInfo = "Harvest young plants whole or remove outer leaves."
                },

                new CalendarVegetable
                {
                    Name = "Brussels Sprouts",
                    Emoji = "🥬",
                    Description = "A long-season brassica that prefers cool weather.",
                    PlantMonths = new List<int> { 2, 3, 7, 8 },
                    GrowingMonths = new List<int> { 4, 5, 6, 7, 8, 9, 10, 11, 12 },
                    HarvestMonths = new List<int> { 10, 11, 12, 1 },
                    PlantInfo = "Start plants early enough to allow a long growing period before cool-season harvest.",
                    GrowingInfo = "Plants develop slowly and benefit from a long season with moderate temperatures.",
                    HarvestInfo = "Harvest sprouts from the lower stem upward when they become firm."
                },

                new CalendarVegetable
                {
                    Name = "Kohlrabi",
                    Emoji = "🥬",
                    Description = "A fast-growing brassica grown for its swollen stem.",
                    PlantMonths = new List<int> { 3, 4, 9, 10 },
                    GrowingMonths = new List<int> { 4, 5, 9, 10, 11, 12 },
                    HarvestMonths = new List<int> { 5, 6, 10, 11, 12 },
                    PlantInfo = "Sow or transplant in spring or autumn.",
                    GrowingInfo = "Rapid growth and adequate moisture help produce tender stems.",
                    HarvestInfo = "Harvest when the swollen stem is still young and tender."
                },

                new CalendarVegetable
                {
                    Name = "Parsnip",
                    Emoji = "🫜",
                    Description = "A slow-growing root crop that tolerates cool weather.",
                    PlantMonths = new List<int> { 2, 3, 4 },
                    GrowingMonths = new List<int> { 3, 4, 5, 6, 7, 8, 9, 10 },
                    HarvestMonths = new List<int> { 10, 11, 12, 1 },
                    PlantInfo = "Sow directly in early spring because germination is slow.",
                    GrowingInfo = "Keep the seedbed moist during the long germination period.",
                    HarvestInfo = "Roots can be harvested in autumn and winter."
                },

                new CalendarVegetable
                {
                    Name = "Rutabaga",
                    Emoji = "🫜",
                    Description = "A cool-season root crop suited to autumn and winter harvest.",
                    PlantMonths = new List<int> { 7, 8, 9 },
                    GrowingMonths = new List<int> { 8, 9, 10, 11, 12, 1 },
                    HarvestMonths = new List<int> { 10, 11, 12, 1 },
                    PlantInfo = "Sow in late summer for an autumn/winter crop.",
                    GrowingInfo = "Keep growth steady and protect young plants from brassica pests.",
                    HarvestInfo = "Harvest roots once they reach a useful size."
                },

                new CalendarVegetable
                {
                    Name = "Daikon",
                    Emoji = "🫜",
                    Description = "A fast-growing radish with long roots.",
                    PlantMonths = new List<int> { 3, 4, 8, 9, 10 },
                    GrowingMonths = new List<int> { 4, 5, 9, 10, 11, 12 },
                    HarvestMonths = new List<int> { 5, 6, 10, 11, 12 },
                    PlantInfo = "Grow in spring or autumn when temperatures are moderate.",
                    GrowingInfo = "Loose, deep soil helps long roots develop properly.",
                    HarvestInfo = "Harvest before roots become excessively large or woody."
                },

                new CalendarVegetable
                {
                    Name = "Artichoke",
                    Emoji = "🌿",
                    Description = "A perennial vegetable that needs space and a long growing season.",
                    PlantMonths = new List<int> { 2, 3, 4 },
                    GrowingMonths = new List<int> { 3, 4, 5, 6, 7, 8, 9 },
                    HarvestMonths = new List<int> { 5, 6, 7, 8 },
                    PlantInfo = "Establish plants in late winter or spring once suitable planting conditions arrive.",
                    GrowingInfo = "Give plants plenty of room and fertile, well-drained soil.",
                    HarvestInfo = "Cut immature flower heads before the flowers open."
                },

                new CalendarVegetable
                {
                    Name = "Asparagus",
                    Emoji = "🌿",
                    Description = "A perennial crop that can remain productive for many years.",
                    PlantMonths = new List<int> { 2, 3, 4 },
                    GrowingMonths = new List<int> { 3, 4, 5, 6, 7, 8, 9 },
                    HarvestMonths = new List<int> { 4, 5, 6 },
                    PlantInfo = "Establish crowns in late winter or spring in a permanent bed.",
                    GrowingInfo = "Allow plants to develop strong fern growth after the harvest period.",
                    HarvestInfo = "Harvest young spears during the spring harvest window without exhausting young plants."
                },

                new CalendarVegetable
                {
                    Name = "Horseradish",
                    Emoji = "🌿",
                    Description = "A hardy perennial grown mainly for its pungent roots.",
                    PlantMonths = new List<int> { 2, 3, 10, 11 },
                    GrowingMonths = new List<int> { 3, 4, 5, 6, 7, 8, 9, 10, 11 },
                    HarvestMonths = new List<int> { 10, 11, 12 },
                    PlantInfo = "Plant root pieces in late winter/early spring or autumn.",
                    GrowingInfo = "Horseradish is vigorous and should be planted where it can remain contained.",
                    HarvestInfo = "Harvest mature roots in autumn once the foliage begins to die back."
                }
            };
        }
    }
}