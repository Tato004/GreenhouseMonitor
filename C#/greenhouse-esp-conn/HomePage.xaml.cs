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
    public partial class HomePage : Page
    {
        private class Vegetable
        {
            public string Name { get; set; } = "";
            public string Emoji { get; set; } = "";
            public string Category { get; set; } = "";
            public string Description { get; set; } = "";
            public string Watering { get; set; } = "";
            public string Light { get; set; } = "";
            public string Temperature { get; set; } = "";
            public string Soil { get; set; } = "";
            public string Problems { get; set; } = "";
            public string Tip { get; set; } = "";
            public string Fact { get; set; } = "";
        }

        private readonly List<Vegetable> vegetables;

        public HomePage()
        {
            vegetables = CreateVegetables();

            InitializeComponent();

            Loaded += HomePage_Loaded;
        }

        private void HomePage_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            DisplayVegetables();
        }

        // =========================================================
        // DISPLAY / SEARCH / FILTER
        // =========================================================

        private void DisplayVegetables()
        {
            if (VegetablePanel == null)
                return;

            VegetablePanel.Children.Clear();

            string searchText =
                SearchTextBox?.Text?.Trim().ToLowerInvariant() ?? "";

            string selectedCategory = "All vegetables";

            if (CategoryComboBox?.SelectedItem is ComboBoxItem item)
            {
                selectedCategory =
                    item.Content?.ToString() ?? "All vegetables";
            }

            IEnumerable<Vegetable> filtered = vegetables;

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filtered = filtered.Where(v =>
                    v.Name.ToLowerInvariant().Contains(searchText) ||
                    v.Category.ToLowerInvariant().Contains(searchText) ||
                    v.Description.ToLowerInvariant().Contains(searchText));
            }

            if (selectedCategory != "All vegetables")
            {
                filtered = filtered.Where(v =>
                    v.Category == selectedCategory);
            }

            List<Vegetable> results = filtered.ToList();

            ResultsText.Text =
                $"{results.Count} vegetables";

            foreach (Vegetable vegetable in results)
            {
                VegetablePanel.Children.Add(
                    CreateVegetableCard(vegetable));
            }
        }

        private void SearchTextBox_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            DisplayVegetables();
        }

        private void CategoryComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            DisplayVegetables();
        }

        // =========================================================
        // IMAGE
        // =========================================================

        private ImageSource? GetVegetableImage(
            Vegetable vegetable)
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
        // VEGETABLE CARD
        // =========================================================

        private Border CreateVegetableCard(
            Vegetable vegetable)
        {
            Border card = new Border
            {
                Width = 235,
                Height = 285,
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
                    Height =
                        new GridLength(135)
                });

            cardGrid.RowDefinitions.Add(
                new RowDefinition
                {
                    Height =
                        new GridLength(
                            1,
                            GridUnitType.Star)
                });

            // -----------------------------------------------------
            // PHOTO AREA
            // -----------------------------------------------------

            Border visualArea = new Border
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
                Image vegetableImage =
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

                visualArea.Child =
                    vegetableImage;
            }
            else
            {
                TextBlock emoji =
                    new TextBlock
                    {
                        Text =
                            vegetable.Emoji,
                        FontSize = 65,
                        HorizontalAlignment =
                            HorizontalAlignment.Center,
                        VerticalAlignment =
                            VerticalAlignment.Center
                    };

                visualArea.Child =
                    emoji;
            }

            Grid.SetRow(
                visualArea,
                0);

            cardGrid.Children.Add(
                visualArea);

            // -----------------------------------------------------
            // INFORMATION
            // -----------------------------------------------------

            StackPanel information =
                new StackPanel
                {
                    Margin =
                        new Thickness(
                            15,
                            12,
                            15,
                            12)
                };

            TextBlock name =
                new TextBlock
                {
                    Text =
                        vegetable.Name,
                    FontSize = 18,
                    FontWeight =
                        FontWeights.Bold,
                    Foreground =
                        (Brush)FindResource(
                            "AppForeground"),
                    TextWrapping =
                        TextWrapping.Wrap
                };

            information.Children.Add(
                name);

            TextBlock category =
                new TextBlock
                {
                    Text =
                        vegetable.Category,
                    FontSize = 12,
                    Foreground =
                        (Brush)FindResource(
                            "AccentBrush"),
                    Margin =
                        new Thickness(
                            0,
                            3,
                            0,
                            8)
                };

            information.Children.Add(
                category);

            TextBlock hint =
                new TextBlock
                {
                    Text =
                        GetShortHint(
                            vegetable),
                    FontSize = 12,
                    Foreground =
                        (Brush)FindResource(
                            "SecondaryText"),
                    TextWrapping =
                        TextWrapping.Wrap
                };

            information.Children.Add(
                hint);

            // -----------------------------------------------------
            // VIEW DETAILS
            // -----------------------------------------------------

            Grid bottomRow =
                new Grid
                {
                    Margin =
                        new Thickness(
                            0,
                            10,
                            0,
                            0)
                };

            bottomRow.ColumnDefinitions.Add(
                new ColumnDefinition
                {
                    Width =
                        new GridLength(
                            1,
                            GridUnitType.Star)
                });

            bottomRow.ColumnDefinitions.Add(
                new ColumnDefinition
                {
                    Width =
                        GridLength.Auto
                });

            TextBlock viewText =
                new TextBlock
                {
                    Text =
                        "View details",
                    FontSize = 12,
                    FontWeight =
                        FontWeights.SemiBold,
                    Foreground =
                        (Brush)FindResource(
                            "AccentBrush"),
                    VerticalAlignment =
                        VerticalAlignment.Center
                };

            Grid.SetColumn(
                viewText,
                0);

            bottomRow.Children.Add(
                viewText);

            TextBlock arrow =
                new TextBlock
                {
                    Text = "→",
                    FontSize = 18,
                    FontWeight =
                        FontWeights.Bold,
                    Foreground =
                        (Brush)FindResource(
                            "AccentBrush"),
                    VerticalAlignment =
                        VerticalAlignment.Center
                };

            Grid.SetColumn(
                arrow,
                1);

            bottomRow.Children.Add(
                arrow);

            information.Children.Add(
                bottomRow);

            Grid.SetRow(
                information,
                1);

            cardGrid.Children.Add(
                information);

            card.Child =
                cardGrid;

            // -----------------------------------------------------
            // CLICK
            // -----------------------------------------------------

            card.MouseLeftButtonUp +=
                (sender, e) =>
                {
                    ShowDetails(
                        vegetable);
                };

            // -----------------------------------------------------
            // HOVER
            // -----------------------------------------------------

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
        // SHORT CARD HINT
        // =========================================================

        private string GetShortHint(
            Vegetable vegetable)
        {
            return vegetable.Category switch
            {
                "Leafy vegetables" =>
                    "Cool • Moist",

                "Root vegetables" =>
                    "Loose soil",

                "Alliums" =>
                    "Sun • Drainage",

                "Legumes" =>
                    "Sun • Support",

                "Fruit vegetables" =>
                    "Warm • Sun",

                _ =>
                    "Sun • Good soil"
            };
        }

        // =========================================================
        // DETAILS
        // =========================================================

        private void ShowDetails(
            Vegetable vegetable)
        {
            DetailName.Text =
                vegetable.Name;

            DetailImage.Source =
                GetVegetableImage(
                    vegetable);

            DetailCategory.Text =
                vegetable.Category;

            DetailDescription.Text =
                vegetable.Description;

            DetailWatering.Text =
                vegetable.Watering;

            DetailLight.Text =
                vegetable.Light;

            DetailTemperature.Text =
                vegetable.Temperature;

            DetailSoil.Text =
                vegetable.Soil;

            DetailProblems.Text =
                vegetable.Problems;

            DetailTip.Text =
                vegetable.Tip;

            DetailFact.Text =
                vegetable.Fact;

            DetailsOverlay.Visibility =
                Visibility.Visible;
        }

        private void CloseDetails_Click(
            object sender,
            RoutedEventArgs e)
        {
            DetailsOverlay.Visibility =
                Visibility.Collapsed;
        }

        // =========================================================
        // VEGETABLE DATA
        // =========================================================

        private List<Vegetable> CreateVegetables()
        {
            return new List<Vegetable>
            {
                new Vegetable
                {
                    Name = "Tomato",
                    Emoji = "🍅",
                    Category = "Fruit vegetables",
                    Description = "A warm-season crop that produces fruit over a long growing period.",
                    Watering = "Water deeply and regularly. Keep soil evenly moist without waterlogging.",
                    Light = "Full sun, ideally 6–8 hours per day.",
                    Temperature = "Best growth around 20–30°C.",
                    Soil = "Rich, fertile, well-drained soil with plenty of organic matter.",
                    Problems = "Late blight, early blight, aphids, whiteflies, blossom-end rot.",
                    Tip = "Support plants with stakes or cages and remove lower leaves touching the soil.",
                    Fact = "Tomatoes are botanically fruits, although they are commonly used as vegetables."
                },

                new Vegetable
                {
                    Name = "Cucumber",
                    Emoji = "🥒",
                    Category = "Fruit vegetables",
                    Description = "A fast-growing warm-season vine that produces best with consistent moisture.",
                    Watering = "Keep soil consistently moist, especially during flowering and fruit formation.",
                    Light = "Full sun.",
                    Temperature = "Best around 21–30°C.",
                    Soil = "Fertile, loose, well-drained soil rich in organic matter.",
                    Problems = "Powdery mildew, downy mildew, cucumber beetles, aphids.",
                    Tip = "Use a trellis to save space and keep fruits cleaner.",
                    Fact = "Cucumbers contain a very high percentage of water."
                },

                new Vegetable
                {
                    Name = "Pepper",
                    Emoji = "🌶️",
                    Category = "Fruit vegetables",
                    Description = "A warm-season crop available in sweet and hot varieties.",
                    Watering = "Water regularly while avoiding constantly saturated soil.",
                    Light = "Full sun.",
                    Temperature = "Best around 21–30°C.",
                    Soil = "Warm, fertile, well-drained soil.",
                    Problems = "Aphids, mites, blossom-end rot, fungal diseases.",
                    Tip = "Do not plant peppers outdoors until the soil and nights are warm.",
                    Fact = "Hot peppers get their heat mainly from capsaicin."
                },

                new Vegetable
                {
                    Name = "Eggplant",
                    Emoji = "🍆",
                    Category = "Fruit vegetables",
                    Description = "A heat-loving plant that needs a long warm growing season.",
                    Watering = "Water deeply and consistently.",
                    Light = "Full sun.",
                    Temperature = "Best around 22–30°C.",
                    Soil = "Fertile, warm, well-drained soil.",
                    Problems = "Flea beetles, aphids, spider mites, fungal diseases.",
                    Tip = "Harvest fruits while they are glossy and firm.",
                    Fact = "Eggplant belongs to the same plant family as tomatoes and peppers."
                },

                new Vegetable
                {
                    Name = "Zucchini",
                    Emoji = "🥒",
                    Category = "Fruit vegetables",
                    Description = "A productive summer squash that can produce many fruits from a single plant.",
                    Watering = "Water deeply at the base when the soil begins to dry.",
                    Light = "Full sun.",
                    Temperature = "Best around 18–30°C.",
                    Soil = "Rich, fertile and well-drained.",
                    Problems = "Powdery mildew, squash bugs, vine borers.",
                    Tip = "Harvest young fruits frequently to encourage continued production.",
                    Fact = "Zucchini is a type of summer squash."
                },

                new Vegetable
                {
                    Name = "Pumpkin",
                    Emoji = "🎃",
                    Category = "Fruit vegetables",
                    Description = "A large trailing vine requiring significant space and nutrients.",
                    Watering = "Deep watering is important during fruit development.",
                    Light = "Full sun.",
                    Temperature = "Best around 18–30°C.",
                    Soil = "Very fertile, rich soil with good drainage.",
                    Problems = "Powdery mildew, squash bugs, vine borers.",
                    Tip = "Give vines plenty of space or train them away from other crops.",
                    Fact = "Pumpkins are botanically berries known as pepos."
                },

                new Vegetable
                {
                    Name = "Lettuce",
                    Emoji = "🥬",
                    Category = "Leafy vegetables",
                    Description = "A cool-season leafy crop that grows quickly.",
                    Watering = "Keep soil evenly moist.",
                    Light = "Full sun in cool weather; partial shade during hot weather.",
                    Temperature = "Best around 10–20°C.",
                    Soil = "Loose, fertile soil with good moisture retention.",
                    Problems = "Slugs, snails, aphids, bolting.",
                    Tip = "Harvest outer leaves gradually instead of waiting for the entire plant.",
                    Fact = "Lettuce was cultivated thousands of years ago."
                },

                new Vegetable
                {
                    Name = "Cabbage",
                    Emoji = "🥬",
                    Category = "Leafy vegetables",
                    Description = "A cool-season crop that forms a dense head of leaves.",
                    Watering = "Water regularly and deeply.",
                    Light = "Full sun.",
                    Temperature = "Best around 13–21°C.",
                    Soil = "Fertile, moisture-retentive but well-drained soil.",
                    Problems = "Cabbage worms, aphids, slugs, snails.",
                    Tip = "Check the undersides of leaves regularly for caterpillar eggs and larvae.",
                    Fact = "Cabbage is closely related to broccoli, cauliflower and kale."
                },

                new Vegetable
                {
                    Name = "Broccoli",
                    Emoji = "🥦",
                    Category = "Leafy vegetables",
                    Description = "A cool-season crop grown mainly for its flower head.",
                    Watering = "Keep moisture consistent throughout growth.",
                    Light = "Full sun.",
                    Temperature = "Best around 13–21°C.",
                    Soil = "Fertile, rich and well-drained.",
                    Problems = "Cabbage worms, aphids, flea beetles.",
                    Tip = "Harvest the main head before the individual flowers open.",
                    Fact = "The part we eat is actually a collection of unopened flower buds."
                },

                new Vegetable
                {
                    Name = "Cauliflower",
                    Emoji = "🥦",
                    Category = "Leafy vegetables",
                    Description = "A cool-season crop that produces a compact edible flower head.",
                    Watering = "Keep soil consistently moist.",
                    Light = "Full sun.",
                    Temperature = "Best around 15–20°C.",
                    Soil = "Rich, fertile, well-drained soil.",
                    Problems = "Cabbage worms, aphids, clubroot.",
                    Tip = "Avoid temperature extremes during head formation.",
                    Fact = "Cauliflower can naturally occur in white, purple, orange and green forms."
                },

                new Vegetable
                {
                    Name = "Spinach",
                    Emoji = "🌿",
                    Category = "Leafy vegetables",
                    Description = "A fast-growing leafy green that prefers cool weather.",
                    Watering = "Keep soil consistently moist.",
                    Light = "Full sun in cool weather; partial shade when hot.",
                    Temperature = "Best around 10–20°C.",
                    Soil = "Fertile soil rich in organic matter.",
                    Problems = "Leaf miners, aphids, downy mildew, bolting.",
                    Tip = "Harvest young leaves frequently for tender greens.",
                    Fact = "Spinach is relatively high in iron and several vitamins."
                },

                new Vegetable
                {
                    Name = "Kale",
                    Emoji = "🥬",
                    Category = "Leafy vegetables",
                    Description = "A hardy leafy green capable of tolerating cooler temperatures.",
                    Watering = "Water when the upper soil begins to dry.",
                    Light = "Full sun to partial shade.",
                    Temperature = "Best around 13–24°C.",
                    Soil = "Fertile, well-drained soil.",
                    Problems = "Cabbage worms, aphids, flea beetles.",
                    Tip = "Harvest the lower leaves first and allow the center to continue growing.",
                    Fact = "Cold weather can make kale leaves taste sweeter."
                },

                new Vegetable
                {
                    Name = "Swiss Chard",
                    Emoji = "🥬",
                    Category = "Leafy vegetables",
                    Description = "A colorful leafy crop that can produce repeatedly over a long season.",
                    Watering = "Keep soil moderately moist.",
                    Light = "Full sun to partial shade.",
                    Temperature = "Best around 15–25°C.",
                    Soil = "Fertile, moisture-retentive and well-drained.",
                    Problems = "Leaf miners, aphids, fungal diseases.",
                    Tip = "Harvest outer leaves while leaving the central growing point intact.",
                    Fact = "Swiss chard belongs to the same species as beet."
                },

                new Vegetable
                {
                    Name = "Arugula",
                    Emoji = "🌿",
                    Category = "Leafy vegetables",
                    Description = "A fast-growing leafy green with a peppery flavor.",
                    Watering = "Keep soil evenly moist.",
                    Light = "Full sun to partial shade.",
                    Temperature = "Best in cool weather.",
                    Soil = "Loose, fertile soil.",
                    Problems = "Flea beetles, aphids, bolting.",
                    Tip = "Harvest young leaves for a milder flavor.",
                    Fact = "Arugula has been eaten around the Mediterranean for centuries."
                },

                new Vegetable
                {
                    Name = "Carrot",
                    Emoji = "🥕",
                    Category = "Root vegetables",
                    Description = "A root crop that requires loose soil for straight roots.",
                    Watering = "Keep soil consistently moist during germination and early growth.",
                    Light = "Full sun.",
                    Temperature = "Best around 15–21°C.",
                    Soil = "Deep, loose, stone-free soil.",
                    Problems = "Carrot fly, root diseases, forked roots.",
                    Tip = "Thin seedlings early so roots have enough room to develop.",
                    Fact = "Carrots were originally cultivated in colors including purple and yellow."
                },

                new Vegetable
                {
                    Name = "Beetroot",
                    Emoji = "🫜",
                    Category = "Root vegetables",
                    Description = "A cool-season root crop grown for its edible swollen root and leaves.",
                    Watering = "Keep soil evenly moist.",
                    Light = "Full sun to partial shade.",
                    Temperature = "Best around 10–24°C.",
                    Soil = "Loose, fertile soil without large stones.",
                    Problems = "Leaf miners, aphids, fungal diseases.",
                    Tip = "Do not allow the soil to dry completely during root formation.",
                    Fact = "Beet leaves are edible and can be cooked like other leafy greens."
                },

                new Vegetable
                {
                    Name = "Radish",
                    Emoji = "🌱",
                    Category = "Root vegetables",
                    Description = "One of the fastest-growing root vegetables.",
                    Watering = "Keep soil evenly moist for tender roots.",
                    Light = "Full sun to partial shade.",
                    Temperature = "Best around 10–20°C.",
                    Soil = "Loose, light soil.",
                    Problems = "Flea beetles, root maggots, bolting.",
                    Tip = "Harvest promptly because mature roots can become woody.",
                    Fact = "Some radish varieties mature in only a few weeks."
                },

                new Vegetable
                {
                    Name = "Turnip",
                    Emoji = "🫜",
                    Category = "Root vegetables",
                    Description = "A cool-season root crop producing edible roots and greens.",
                    Watering = "Water consistently.",
                    Light = "Full sun.",
                    Temperature = "Best around 10–20°C.",
                    Soil = "Loose, fertile and well-drained.",
                    Problems = "Flea beetles, cabbage worms, root diseases.",
                    Tip = "Harvest while roots are still young and tender.",
                    Fact = "Turnip greens are also highly useful as a leafy vegetable."
                },

                new Vegetable
                {
                    Name = "Potato",
                    Emoji = "🥔",
                    Category = "Root vegetables",
                    Description = "A cool-season tuber crop grown underground.",
                    Watering = "Provide consistent moisture, especially during tuber formation.",
                    Light = "Full sun.",
                    Temperature = "Best around 15–21°C.",
                    Soil = "Loose, fertile, well-drained soil.",
                    Problems = "Colorado potato beetles, late blight, early blight.",
                    Tip = "Hill soil around developing plants to protect tubers from sunlight.",
                    Fact = "The potato is a stem tuber rather than a true root."
                },

                new Vegetable
                {
                    Name = "Sweet Potato",
                    Emoji = "🍠",
                    Category = "Root vegetables",
                    Description = "A warm-season crop producing nutritious underground storage roots.",
                    Watering = "Water regularly while plants establish, then moderately.",
                    Light = "Full sun.",
                    Temperature = "Best around 21–30°C.",
                    Soil = "Loose, sandy or loamy soil.",
                    Problems = "Weevils, fungal diseases, root rot.",
                    Tip = "Avoid overly rich nitrogen fertilizer because it encourages leaves instead of roots.",
                    Fact = "Sweet potato is not closely related to the common potato."
                },

                new Vegetable
                {
                    Name = "Onion",
                    Emoji = "🧅",
                    Category = "Alliums",
                    Description = "A bulb-forming crop that can be grown from seed, sets or transplants.",
                    Watering = "Keep moisture consistent while bulbs develop.",
                    Light = "Full sun.",
                    Temperature = "Depends on variety, generally cool during early growth.",
                    Soil = "Loose, fertile, well-drained soil.",
                    Problems = "Thrips, onion maggots, fungal diseases.",
                    Tip = "Reduce watering as bulbs approach maturity and leaves begin falling.",
                    Fact = "Onions have been cultivated for thousands of years."
                },

                new Vegetable
                {
                    Name = "Garlic",
                    Emoji = "🧄",
                    Category = "Alliums",
                    Description = "A hardy bulb crop usually planted from individual cloves.",
                    Watering = "Water during active growth but avoid waterlogged soil.",
                    Light = "Full sun.",
                    Temperature = "Prefers cool conditions during early development.",
                    Soil = "Loose, fertile and very well-drained.",
                    Problems = "Rust, fungal diseases, nematodes.",
                    Tip = "Plant individual cloves with the pointed end facing upward.",
                    Fact = "Garlic belongs to the same genus as onions and leeks."
                },

                new Vegetable
                {
                    Name = "Leek",
                    Emoji = "🌱",
                    Category = "Alliums",
                    Description = "A long-season allium grown for its thick white and green stalk.",
                    Watering = "Keep soil consistently moist.",
                    Light = "Full sun.",
                    Temperature = "Prefers cool to moderate conditions.",
                    Soil = "Deep, fertile, well-drained soil.",
                    Problems = "Thrips, leek moth, fungal diseases.",
                    Tip = "Gradually mound soil around the base to increase the white portion.",
                    Fact = "Leeks are closely related to onions and garlic."
                },

                new Vegetable
                {
                    Name = "Pea",
                    Emoji = "🫛",
                    Category = "Legumes",
                    Description = "A cool-season legume that grows quickly in suitable conditions.",
                    Watering = "Keep soil evenly moist during flowering and pod development.",
                    Light = "Full sun.",
                    Temperature = "Best around 13–20°C.",
                    Soil = "Fertile, well-drained soil.",
                    Problems = "Powdery mildew, aphids, pea moth.",
                    Tip = "Provide support for climbing varieties.",
                    Fact = "Peas are legumes and can contribute nitrogen to the soil."
                },

                new Vegetable
                {
                    Name = "Green Bean",
                    Emoji = "🫘",
                    Category = "Legumes",
                    Description = "A productive warm-season crop available as bush or climbing varieties.",
                    Watering = "Water consistently during flowering and pod development.",
                    Light = "Full sun.",
                    Temperature = "Best around 18–30°C.",
                    Soil = "Fertile, well-drained soil.",
                    Problems = "Bean beetles, aphids, rust, fungal diseases.",
                    Tip = "Pick pods regularly to encourage more production.",
                    Fact = "Green beans are harvested while their pods are still young."
                },

                new Vegetable
                {
                    Name = "Lentil",
                    Emoji = "🫘",
                    Category = "Legumes",
                    Description = "A cool-season legume grown mainly for its edible seeds.",
                    Watering = "Moderate watering; avoid waterlogged soil.",
                    Light = "Full sun.",
                    Temperature = "Prefers cool to moderate conditions.",
                    Soil = "Well-drained soil with moderate fertility.",
                    Problems = "Aphids, fungal diseases, weeds.",
                    Tip = "Avoid excessive nitrogen because lentils can fix their own nitrogen.",
                    Fact = "Lentils are among the oldest cultivated crops."
                },

                new Vegetable
                {
                    Name = "Corn",
                    Emoji = "🌽",
                    Category = "Other",
                    Description = "A tall warm-season grass grown for its sweet or grain-producing ears.",
                    Watering = "Needs reliable moisture, especially around flowering and ear development.",
                    Light = "Full sun.",
                    Temperature = "Best around 18–32°C.",
                    Soil = "Deep, fertile, nutrient-rich soil.",
                    Problems = "Corn earworm, stink bugs, fungal diseases.",
                    Tip = "Plant in blocks rather than a single row to improve pollination.",
                    Fact = "Corn is wind-pollinated and each silk connects to a potential kernel."
                },

                new Vegetable
                {
                    Name = "Celery",
                    Emoji = "🌿",
                    Category = "Other",
                    Description = "A moisture-loving crop grown for its crisp stalks.",
                    Watering = "Requires consistently moist soil.",
                    Light = "Full sun to partial shade.",
                    Temperature = "Prefers cool conditions.",
                    Soil = "Rich, fertile soil with high moisture retention.",
                    Problems = "Leaf miners, aphids, fungal diseases.",
                    Tip = "Do not allow celery to dry out.",
                    Fact = "Celery is mostly water by weight."
                },

                new Vegetable
                {
                    Name = "Parsley",
                    Emoji = "🌿",
                    Category = "Other",
                    Description = "A hardy herb grown for its aromatic leaves.",
                    Watering = "Water when the soil surface begins to dry.",
                    Light = "Full sun to partial shade.",
                    Temperature = "Prefers moderate temperatures.",
                    Soil = "Fertile, well-drained soil.",
                    Problems = "Aphids, carrot fly, fungal diseases.",
                    Tip = "Harvest outer stems first and allow the center to continue growing.",
                    Fact = "Parsley is a member of the carrot family."
                },

                new Vegetable
                {
                    Name = "Dill",
                    Emoji = "🌿",
                    Category = "Other",
                    Description = "A fast-growing aromatic herb commonly used fresh or dried.",
                    Watering = "Moderate and consistent watering.",
                    Light = "Full sun.",
                    Temperature = "Prefers cool to moderate conditions.",
                    Soil = "Well-drained soil.",
                    Problems = "Aphids, caterpillars, fungal diseases.",
                    Tip = "Direct sowing works well because dill develops a long taproot.",
                    Fact = "Dill flowers are attractive to many beneficial insects."
                },

                new Vegetable
                {
                    Name = "Basil",
                    Emoji = "🌿",
                    Category = "Other",
                    Description = "A warm-season herb with strongly aromatic leaves.",
                    Watering = "Water when the upper soil begins to dry.",
                    Light = "Full sun.",
                    Temperature = "Best around 20–30°C.",
                    Soil = "Fertile, well-drained soil.",
                    Problems = "Aphids, whiteflies, fungal diseases.",
                    Tip = "Pinch flower buds to encourage continued leaf production.",
                    Fact = "Basil belongs to the mint family."
                },

                new Vegetable
                {
                    Name = "Coriander",
                    Emoji = "🌿",
                    Category = "Other",
                    Description = "A cool-season herb grown for both leaves and seeds.",
                    Watering = "Keep soil moderately moist.",
                    Light = "Full sun to partial shade.",
                    Temperature = "Prefers cool to moderate conditions.",
                    Soil = "Loose, well-drained soil.",
                    Problems = "Aphids, powdery mildew, bolting.",
                    Tip = "Sow repeatedly for a continuous supply because plants bolt quickly in heat.",
                    Fact = "The leaves and dried seeds of coriander have different flavors."
                },

                new Vegetable
                {
                    Name = "Fennel",
                    Emoji = "🌿",
                    Category = "Other",
                    Description = "An aromatic plant grown for its leaves, seeds or swollen bulb-like base.",
                    Watering = "Moderate and consistent watering.",
                    Light = "Full sun.",
                    Temperature = "Prefers moderate temperatures.",
                    Soil = "Fertile, well-drained soil.",
                    Problems = "Aphids, fungal diseases.",
                    Tip = "Give plants plenty of space because fennel can become large.",
                    Fact = "Fennel has a distinctive licorice-like aroma."
                },

                new Vegetable
                {
                    Name = "Turnip Greens",
                    Emoji = "🌿",
                    Category = "Leafy vegetables",
                    Description = "Tender leaves harvested from turnip plants.",
                    Watering = "Keep soil evenly moist.",
                    Light = "Full sun to partial shade.",
                    Temperature = "Prefers cool conditions.",
                    Soil = "Fertile, loose soil.",
                    Problems = "Flea beetles, aphids, cabbage worms.",
                    Tip = "Harvest young leaves for the best texture.",
                    Fact = "Turnip greens are often harvested before the roots fully mature."
                },

                new Vegetable
                {
                    Name = "Mustard Greens",
                    Emoji = "🌿",
                    Category = "Leafy vegetables",
                    Description = "Fast-growing leafy greens with a spicy flavor.",
                    Watering = "Keep soil evenly moist.",
                    Light = "Full sun to partial shade.",
                    Temperature = "Best in cool weather.",
                    Soil = "Fertile, well-drained soil.",
                    Problems = "Flea beetles, aphids, cabbage worms.",
                    Tip = "Harvest young leaves frequently.",
                    Fact = "Mustard greens belong to the same family as cabbage and broccoli."
                },

                new Vegetable
                {
                    Name = "Pak Choi",
                    Emoji = "🥬",
                    Category = "Leafy vegetables",
                    Description = "A fast-growing Asian leafy vegetable with crisp stalks.",
                    Watering = "Keep soil consistently moist.",
                    Light = "Full sun to partial shade.",
                    Temperature = "Best around 15–22°C.",
                    Soil = "Rich, fertile and well-drained.",
                    Problems = "Flea beetles, cabbage worms, slugs.",
                    Tip = "Grow during cooler periods to reduce bolting.",
                    Fact = "Pak choi is also known as bok choy."
                },

                new Vegetable
                {
                    Name = "Brussels Sprouts",
                    Emoji = "🥬",
                    Category = "Leafy vegetables",
                    Description = "A long-season brassica producing many small cabbage-like heads along a tall stem.",
                    Watering = "Keep soil evenly moist.",
                    Light = "Full sun.",
                    Temperature = "Prefers cool weather.",
                    Soil = "Fertile, firm but well-drained soil.",
                    Problems = "Cabbage worms, aphids, clubroot.",
                    Tip = "Remove lower leaves as sprouts develop to improve airflow.",
                    Fact = "Brussels sprouts develop along the main stem rather than forming one large head."
                },

                new Vegetable
                {
                    Name = "Kohlrabi",
                    Emoji = "🥬",
                    Category = "Root vegetables",
                    Description = "A fast-growing brassica producing a swollen edible stem.",
                    Watering = "Keep moisture consistent.",
                    Light = "Full sun.",
                    Temperature = "Best in cool weather.",
                    Soil = "Fertile, loose and well-drained.",
                    Problems = "Flea beetles, cabbage worms, aphids.",
                    Tip = "Harvest when the swollen stem is still young and tender.",
                    Fact = "The edible part of kohlrabi is technically a swollen stem."
                },

                new Vegetable
                {
                    Name = "Parsnip",
                    Emoji = "🥕",
                    Category = "Root vegetables",
                    Description = "A long-season root vegetable with a sweet flavor that develops in cool weather.",
                    Watering = "Keep soil moist during germination and early growth.",
                    Light = "Full sun.",
                    Temperature = "Prefers cool conditions.",
                    Soil = "Deep, loose, stone-free soil.",
                    Problems = "Carrot fly, root diseases, weeds.",
                    Tip = "Germination can be slow, so keep the seedbed moist.",
                    Fact = "Parsnips can become sweeter after exposure to cold temperatures."
                },

                new Vegetable
                {
                    Name = "Rutabaga",
                    Emoji = "🫜",
                    Category = "Root vegetables",
                    Description = "A cool-season root crop related to turnips.",
                    Watering = "Keep soil evenly moist.",
                    Light = "Full sun.",
                    Temperature = "Prefers cool weather.",
                    Soil = "Loose, fertile and well-drained.",
                    Problems = "Flea beetles, cabbage worms, root diseases.",
                    Tip = "Harvest before roots become excessively large and woody.",
                    Fact = "Rutabaga is sometimes called Swedish turnip."
                },

                new Vegetable
                {
                    Name = "Daikon",
                    Emoji = "🥕",
                    Category = "Root vegetables",
                    Description = "A long white radish commonly used in Asian cuisine.",
                    Watering = "Maintain consistent moisture.",
                    Light = "Full sun.",
                    Temperature = "Best in cool weather.",
                    Soil = "Deep, loose, stone-free soil.",
                    Problems = "Flea beetles, root maggots, bolting.",
                    Tip = "Deep soil helps daikon develop long straight roots.",
                    Fact = "Some daikon varieties can grow very large."
                },

                new Vegetable
                {
                    Name = "Chickpea",
                    Emoji = "🫘",
                    Category = "Legumes",
                    Description = "A drought-tolerant legume grown for its edible seeds.",
                    Watering = "Moderate watering; avoid excessive moisture.",
                    Light = "Full sun.",
                    Temperature = "Prefers moderate temperatures.",
                    Soil = "Well-drained soil.",
                    Problems = "Aphids, fungal diseases, pod borers.",
                    Tip = "Good drainage is especially important for chickpeas.",
                    Fact = "Chickpeas are also called garbanzo beans."
                },

                new Vegetable
                {
                    Name = "Soybean",
                    Emoji = "🫘",
                    Category = "Legumes",
                    Description = "A warm-season legume grown for its protein-rich seeds.",
                    Watering = "Regular moisture during flowering and pod development.",
                    Light = "Full sun.",
                    Temperature = "Best around 20–30°C.",
                    Soil = "Fertile, well-drained soil.",
                    Problems = "Bean beetles, aphids, fungal diseases.",
                    Tip = "Avoid waterlogged soil.",
                    Fact = "Soybeans are used to make many foods including tofu and soy milk."
                },

                new Vegetable
                {
                    Name = "Okra",
                    Emoji = "🌱",
                    Category = "Fruit vegetables",
                    Description = "A heat-loving crop producing edible green pods.",
                    Watering = "Water regularly during establishment and pod formation.",
                    Light = "Full sun.",
                    Temperature = "Best around 24–32°C.",
                    Soil = "Warm, fertile, well-drained soil.",
                    Problems = "Aphids, spider mites, fungal diseases.",
                    Tip = "Harvest pods while young because they become fibrous quickly.",
                    Fact = "Okra belongs to the same botanical family as hibiscus."
                },

                new Vegetable
                {
                    Name = "Melon",
                    Emoji = "🍈",
                    Category = "Fruit vegetables",
                    Description = "A warm-season vine crop producing sweet fruits.",
                    Watering = "Water deeply and consistently while fruits develop.",
                    Light = "Full sun.",
                    Temperature = "Best around 21–30°C.",
                    Soil = "Warm, fertile, well-drained soil.",
                    Problems = "Powdery mildew, aphids, spider mites.",
                    Tip = "Reduce watering slightly as fruits approach full maturity.",
                    Fact = "Melons belong to the cucumber family."
                },

                new Vegetable
                {
                    Name = "Watermelon",
                    Emoji = "🍉",
                    Category = "Fruit vegetables",
                    Description = "A heat-loving trailing vine producing large juicy fruits.",
                    Watering = "Needs regular deep watering during growth and fruit development.",
                    Light = "Full sun.",
                    Temperature = "Best around 24–32°C.",
                    Soil = "Warm, fertile, sandy or loamy soil.",
                    Problems = "Aphids, spider mites, powdery mildew.",
                    Tip = "Give vines plenty of room to spread.",
                    Fact = "Watermelon is botanically classified as a type of berry called a pepo."
                },

                new Vegetable
                {
                    Name = "Artichoke",
                    Emoji = "🌿",
                    Category = "Other",
                    Description = "A perennial vegetable grown for its immature flower buds.",
                    Watering = "Water regularly during active growth.",
                    Light = "Full sun.",
                    Temperature = "Prefers mild temperatures.",
                    Soil = "Deep, fertile and well-drained.",
                    Problems = "Aphids, slugs, fungal diseases.",
                    Tip = "Allow plenty of space because mature plants can become large.",
                    Fact = "The edible artichoke is actually an unopened flower bud."
                },

                new Vegetable
                {
                    Name = "Asparagus",
                    Emoji = "🌱",
                    Category = "Other",
                    Description = "A long-lived perennial vegetable producing edible young shoots.",
                    Watering = "Keep soil moderately moist, especially during establishment.",
                    Light = "Full sun.",
                    Temperature = "Prefers moderate temperatures.",
                    Soil = "Deep, fertile, very well-drained soil.",
                    Problems = "Asparagus beetles, rust, root diseases.",
                    Tip = "Prepare the soil carefully because an asparagus bed can remain productive for many years.",
                    Fact = "A well-established asparagus bed can produce for decades."
                },

                new Vegetable
                {
                    Name = "Horseradish",
                    Emoji = "🌿",
                    Category = "Root vegetables",
                    Description = "A hardy perennial grown mainly for its pungent root.",
                    Watering = "Moderate watering once established.",
                    Light = "Full sun to partial shade.",
                    Temperature = "Very hardy and tolerant of cool weather.",
                    Soil = "Deep, loose and well-drained soil.",
                    Problems = "Leaf diseases, flea beetles.",
                    Tip = "Plant it where spreading roots will not become a problem.",
                    Fact = "The root's strong flavor develops after the root is cut or grated."
                }
            };
        }
    }
}