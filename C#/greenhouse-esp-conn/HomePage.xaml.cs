using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace GreenhouseMonitor
{
    public partial class HomePage : Page
    {
        private readonly List<Vegetable> vegetables = new();

        public HomePage()
        {
            InitializeComponent();

            CreateVegetables();
            DisplayVegetables();
        }


        private void CreateVegetables()
        {
            vegetables.AddRange(new List<Vegetable>
            {
                new Vegetable(
                    "Tomato",
                    "🍅",
                    "Fruit vegetables",
                    "Warm-season vegetable that needs plenty of sunlight and consistent moisture.",
                    "Water deeply when the top layer of soil begins to dry.",
                    "Full sun is best.",
                    "Warm conditions. Protect from frost.",
                    "Rich, fertile and well-drained soil.",
                    "Aphids, whiteflies, fungal diseases and blossom-end rot.",
                    "Keep watering consistent, especially when fruits are developing.",
                    "Botanically, a tomato is a fruit, although it is commonly used as a vegetable."
                ),

                new Vegetable(
                    "Cucumber",
                    "🥒",
                    "Fruit vegetables",
                    "Fast-growing crop that prefers warmth, sunlight and regular watering.",
                    "Keep the soil evenly moist without leaving it waterlogged.",
                    "Full sun.",
                    "Warm temperatures are preferred.",
                    "Fertile soil with good drainage.",
                    "Powdery mildew, aphids, cucumber beetles and spider mites.",
                    "Give cucumbers support to climb if growing vertically.",
                    "Cucumbers contain a very high percentage of water."
                ),

                new Vegetable(
                    "Bell Pepper",
                    "🫑",
                    "Fruit vegetables",
                    "Warm-season crop that produces sweet, colorful fruits.",
                    "Water regularly while avoiding constantly wet soil.",
                    "Full sun.",
                    "Warm conditions; sensitive to frost.",
                    "Fertile, well-drained soil.",
                    "Aphids, spider mites and fungal diseases.",
                    "Do not plant peppers outside until cold temperatures have passed.",
                    "Green, yellow, orange and red peppers can be different stages of ripeness."
                ),

                new Vegetable(
                    "Jalapeño",
                    "🌶️",
                    "Fruit vegetables",
                    "Hot pepper that enjoys warm conditions and plenty of sunlight.",
                    "Keep moisture consistent, especially during flowering and fruiting.",
                    "Full sun.",
                    "Warm temperatures.",
                    "Well-drained fertile soil.",
                    "Aphids, spider mites and fungal problems.",
                    "Avoid overwatering because pepper roots dislike waterlogged soil.",
                    "Jalapeños can become hotter as the fruit matures."
                ),

                new Vegetable(
                    "Eggplant",
                    "🍆",
                    "Fruit vegetables",
                    "Warm-season crop with large leaves and heat-loving fruits.",
                    "Water deeply and regularly.",
                    "Full sun.",
                    "Warm weather is ideal.",
                    "Fertile, well-drained soil.",
                    "Aphids, flea beetles and spider mites.",
                    "Mulching can help keep soil moisture more stable.",
                    "Eggplant belongs to the same plant family as tomatoes and peppers."
                ),

                new Vegetable(
                    "Zucchini",
                    "🥒",
                    "Fruit vegetables",
                    "Fast-growing squash that can produce large harvests from a few plants.",
                    "Water regularly at the base of the plant.",
                    "Full sun.",
                    "Warm conditions.",
                    "Rich, well-drained soil.",
                    "Powdery mildew, squash bugs and vine borers.",
                    "Harvest young fruits regularly to encourage continued production.",
                    "Zucchini fruits can grow extremely quickly in warm weather."
                ),

                new Vegetable(
                    "Pumpkin",
                    "🎃",
                    "Fruit vegetables",
                    "Large squash plant that needs plenty of space to grow.",
                    "Water deeply and consistently.",
                    "Full sun.",
                    "Warm temperatures.",
                    "Rich soil with plenty of organic matter.",
                    "Powdery mildew, squash bugs and vine borers.",
                    "Give vines plenty of room or train them carefully.",
                    "Pumpkins are botanically fruits because they develop from flowers."
                ),

                new Vegetable(
                    "Broccoli",
                    "🥦",
                    "Other",
                    "Cool-season crop grown mainly for its large flower head.",
                    "Keep soil evenly moist.",
                    "Full sun to partial shade.",
                    "Prefers cool to moderate temperatures.",
                    "Fertile soil rich in organic matter.",
                    "Cabbage worms, aphids and slugs.",
                    "Harvest the main head while the buds are still tightly closed.",
                    "The broccoli head is actually a collection of unopened flower buds."
                ),

                new Vegetable(
                    "Cauliflower",
                    "🥦",
                    "Other",
                    "Cool-season crop that produces a compact white or colored flower head.",
                    "Regular moisture is important.",
                    "Full sun.",
                    "Cool to moderate temperatures.",
                    "Fertile, well-drained soil.",
                    "Cabbage worms, aphids and slugs.",
                    "Avoid large swings between dry and wet soil.",
                    "The edible cauliflower head is made of undeveloped flower structures."
                ),

                new Vegetable(
                    "Cabbage",
                    "🥬",
                    "Leafy vegetables",
                    "Hardy leafy crop that grows best during cooler weather.",
                    "Keep soil consistently moist.",
                    "Full sun to partial shade.",
                    "Cool to moderate temperatures.",
                    "Fertile soil with good drainage.",
                    "Cabbage worms, aphids and slugs.",
                    "Inspect leaves regularly for caterpillars and eggs.",
                    "Cabbage belongs to the same species as broccoli and cauliflower."
                ),

                new Vegetable(
                    "Lettuce",
                    "🥬",
                    "Leafy vegetables",
                    "Fast-growing leafy vegetable that prefers cool conditions.",
                    "Keep soil lightly and consistently moist.",
                    "Full sun in cool weather; some shade in heat.",
                    "Cool temperatures are best.",
                    "Moist, fertile soil.",
                    "Aphids, slugs and snails.",
                    "Provide afternoon shade when temperatures become very high.",
                    "Lettuce can become bitter when exposed to excessive heat."
                ),

                new Vegetable(
                    "Spinach",
                    "🌿",
                    "Leafy vegetables",
                    "Nutrient-rich leafy crop that prefers cool weather.",
                    "Keep soil evenly moist.",
                    "Full sun to partial shade.",
                    "Cool weather.",
                    "Fertile soil with good drainage.",
                    "Aphids, leaf miners and slugs.",
                    "Harvest outer leaves first to extend the harvest.",
                    "Spinach is a good cool-season crop and can tolerate light frost."
                ),

                new Vegetable(
                    "Kale",
                    "🥬",
                    "Leafy vegetables",
                    "Hardy leafy green that tolerates cooler conditions well.",
                    "Water regularly, especially during dry periods.",
                    "Full sun to partial shade.",
                    "Cool to moderate temperatures.",
                    "Fertile, well-drained soil.",
                    "Cabbage worms, aphids and slugs.",
                    "Remove damaged leaves and inspect the underside for caterpillars.",
                    "Cold weather can make kale leaves taste sweeter."
                ),

                new Vegetable(
                    "Arugula",
                    "🌿",
                    "Leafy vegetables",
                    "Peppery leafy green that grows quickly.",
                    "Keep soil evenly moist.",
                    "Full sun to partial shade.",
                    "Cool temperatures are preferred.",
                    "Fertile, well-drained soil.",
                    "Flea beetles, aphids and slugs.",
                    "Harvest young leaves for a milder flavor.",
                    "Arugula can become much more peppery during hot weather."
                ),

                new Vegetable(
                    "Swiss Chard",
                    "🥬",
                    "Leafy vegetables",
                    "Colorful leafy vegetable that can produce for a long period.",
                    "Water regularly.",
                    "Full sun to partial shade.",
                    "Cool to moderate temperatures.",
                    "Fertile, well-drained soil.",
                    "Aphids, leaf miners and slugs.",
                    "Harvest outer leaves while leaving the center growing point intact.",
                    "Chard can have red, yellow, pink or white stems."
                ),

                new Vegetable(
                    "Bok Choy",
                    "🥬",
                    "Leafy vegetables",
                    "Asian leafy vegetable with crisp stems and tender leaves.",
                    "Keep soil consistently moist.",
                    "Full sun to partial shade.",
                    "Cool weather.",
                    "Fertile, moisture-retaining soil.",
                    "Cabbage worms, flea beetles and slugs.",
                    "Grow during cooler weather to reduce bolting.",
                    "Bok choy is also known as pak choi."
                ),

                new Vegetable(
                    "Carrot",
                    "🥕",
                    "Root vegetables",
                    "Root crop that develops best in loose, stone-free soil.",
                    "Keep soil moist during germination and early growth.",
                    "Full sun.",
                    "Cool to moderate temperatures.",
                    "Loose, deep and well-drained soil.",
                    "Carrot rust flies, aphids and root diseases.",
                    "Avoid compacted soil because it can cause crooked roots.",
                    "Carrot roots can be orange, purple, yellow, white or red."
                ),

                new Vegetable(
                    "Radish",
                    "🌱",
                    "Root vegetables",
                    "Very fast-growing root crop suitable for small spaces.",
                    "Water regularly to keep roots from becoming tough.",
                    "Full sun to partial shade.",
                    "Cool weather.",
                    "Loose, well-drained soil.",
                    "Flea beetles, aphids and root pests.",
                    "Harvest promptly because mature radishes can become woody.",
                    "Some radish varieties can be ready in only a few weeks."
                ),

                new Vegetable(
                    "Beetroot",
                    "🟣",
                    "Root vegetables",
                    "Root vegetable grown for both its roots and edible leaves.",
                    "Keep soil evenly moist.",
                    "Full sun to partial shade.",
                    "Cool to moderate temperatures.",
                    "Loose, fertile soil.",
                    "Leaf miners, aphids and fungal diseases.",
                    "Thin seedlings so roots have enough space to develop.",
                    "Beet leaves are edible and can be cooked like other greens."
                ),

                new Vegetable(
                    "Turnip",
                    "🌱",
                    "Root vegetables",
                    "Fast-growing cool-season root crop.",
                    "Water consistently.",
                    "Full sun to partial shade.",
                    "Cool weather.",
                    "Loose, fertile soil.",
                    "Flea beetles, aphids and cabbage worms.",
                    "Harvest roots while they are still young and tender.",
                    "Both the root and leaves can be eaten."
                ),

                new Vegetable(
                    "Parsnip",
                    "🥕",
                    "Root vegetables",
                    "Hardy root vegetable related to carrots.",
                    "Keep soil moist during germination and early growth.",
                    "Full sun.",
                    "Cool weather.",
                    "Deep, loose soil.",
                    "Aphids, root flies and fungal diseases.",
                    "Remove stones and compacted soil before planting.",
                    "Frost can improve the sweetness of parsnip roots."
                ),

                new Vegetable(
                    "Potato",
                    "🥔",
                    "Root vegetables",
                    "Tuber crop that develops underground on the plant's stems.",
                    "Water consistently while tubers are developing.",
                    "Full sun.",
                    "Cool to moderate temperatures.",
                    "Loose, well-drained soil.",
                    "Colorado potato beetles, aphids and late blight.",
                    "Hill soil around developing plants to protect tubers from sunlight.",
                    "The potato is technically a modified underground stem called a tuber."
                ),

                new Vegetable(
                    "Sweet Potato",
                    "🍠",
                    "Root vegetables",
                    "Warm-season crop grown for its sweet underground storage roots.",
                    "Water regularly during establishment and root development.",
                    "Full sun.",
                    "Warm temperatures.",
                    "Loose, well-drained soil.",
                    "Weevils, wireworms and fungal problems.",
                    "Give vines enough room to spread.",
                    "Sweet potatoes are not closely related to ordinary potatoes."
                ),

                new Vegetable(
                    "Onion",
                    "🧅",
                    "Alliums",
                    "Bulb crop that needs a long growing period for large bulbs.",
                    "Water regularly while bulbs are forming.",
                    "Full sun.",
                    "Cool conditions early, warmer conditions during bulb formation.",
                    "Fertile, well-drained soil.",
                    "Thrips, onion flies and fungal diseases.",
                    "Stop heavy watering as bulbs approach maturity and leaves begin falling.",
                    "Onions belong to the same genus as garlic and leeks."
                ),

                new Vegetable(
                    "Garlic",
                    "🧄",
                    "Alliums",
                    "Hardy bulb crop commonly planted in autumn or early winter.",
                    "Water during active growth but avoid waterlogged soil.",
                    "Full sun.",
                    "Cool weather during early growth.",
                    "Loose, fertile and well-drained soil.",
                    "Thrips, mites and fungal diseases.",
                    "Allow the soil to dry somewhat as bulbs mature.",
                    "Each garlic clove can grow into a new garlic bulb."
                ),

                new Vegetable(
                    "Leek",
                    "🌱",
                    "Alliums",
                    "Long-season allium grown for its thick white and green stalk.",
                    "Keep soil evenly moist.",
                    "Full sun.",
                    "Cool to moderate temperatures.",
                    "Fertile, well-drained soil.",
                    "Thrips, onion flies and fungal diseases.",
                    "Gradually mound soil around the base to produce a longer white stem.",
                    "Leeks are closely related to onions and garlic."
                ),

                new Vegetable(
                    "Shallot",
                    "🧅",
                    "Alliums",
                    "Small bulb crop that produces clusters of bulbs.",
                    "Water regularly during active growth.",
                    "Full sun.",
                    "Cool to moderate conditions.",
                    "Well-drained fertile soil.",
                    "Thrips and fungal diseases.",
                    "Avoid excessive nitrogen because it can encourage leaves over bulbs.",
                    "One planted shallot can produce several new bulbs."
                ),

                new Vegetable(
                    "Chives",
                    "🌿",
                    "Alliums",
                    "Perennial herb with mild onion-flavored leaves.",
                    "Keep soil moderately moist.",
                    "Full sun to partial shade.",
                    "Cool to moderate temperatures.",
                    "Fertile, well-drained soil.",
                    "Aphids and fungal diseases.",
                    "Cut leaves regularly to encourage fresh growth.",
                    "Chive flowers are edible and attractive to pollinators."
                ),

                new Vegetable(
                    "Green Bean",
                    "🫘",
                    "Legumes",
                    "Productive warm-season crop that can be grown as a bush or climbing plant.",
                    "Water regularly during flowering and pod development.",
                    "Full sun.",
                    "Warm weather.",
                    "Fertile, well-drained soil.",
                    "Aphids, bean beetles and fungal diseases.",
                    "Harvest pods frequently to encourage more production.",
                    "Beans can help add nitrogen to the soil through their root bacteria."
                ),

                new Vegetable(
                    "Pea",
                    "🫛",
                    "Legumes",
                    "Cool-season legume grown for sweet edible seeds and pods.",
                    "Keep soil evenly moist.",
                    "Full sun to partial shade.",
                    "Cool weather.",
                    "Fertile, well-drained soil.",
                    "Aphids, pea moths and fungal diseases.",
                    "Provide climbing support for tall varieties.",
                    "Peas can fix atmospheric nitrogen through bacteria living in their roots."
                ),

                new Vegetable(
                    "Corn",
                    "🌽",
                    "Other",
                    "Tall warm-season crop that needs sunlight, nutrients and adequate water.",
                    "Water deeply during flowering and ear development.",
                    "Full sun.",
                    "Warm weather.",
                    "Fertile, moisture-retaining soil.",
                    "Stink bugs, corn borers and fungal diseases.",
                    "Plant corn in blocks rather than one long row for better pollination.",
                    "Corn is wind-pollinated and plants pollinate each other."
                ),

                new Vegetable(
                    "Asparagus",
                    "🌱",
                    "Other",
                    "Long-lived perennial vegetable grown for its young shoots.",
                    "Keep soil moderately moist.",
                    "Full sun.",
                    "Cool to moderate conditions.",
                    "Deep, fertile and well-drained soil.",
                    "Asparagus beetles and fungal diseases.",
                    "Prepare the planting area carefully because asparagus can produce for many years.",
                    "A well-established asparagus bed can remain productive for many years."
                ),

                new Vegetable(
                    "Celery",
                    "🌿",
                    "Other",
                    "Cool-season crop requiring consistent moisture for crisp stalks.",
                    "Keep soil consistently moist.",
                    "Full sun to partial shade.",
                    "Cool temperatures.",
                    "Rich, moisture-retaining soil.",
                    "Aphids, leaf miners and fungal diseases.",
                    "Do not allow the soil to dry out severely.",
                    "Celery contains a large amount of water."
                ),

                new Vegetable(
                    "Okra",
                    "🌿",
                    "Fruit vegetables",
                    "Heat-loving plant producing edible green pods.",
                    "Water regularly during flowering and pod production.",
                    "Full sun.",
                    "Hot weather.",
                    "Fertile, well-drained soil.",
                    "Aphids, stink bugs and fungal diseases.",
                    "Harvest pods while they are young and tender.",
                    "Okra flowers are related to hibiscus flowers."
                ),

                new Vegetable(
                    "Fennel",
                    "🌿",
                    "Other",
                    "Aromatic plant grown for its bulb, leaves and seeds.",
                    "Water moderately and consistently.",
                    "Full sun.",
                    "Cool to moderate conditions.",
                    "Well-drained fertile soil.",
                    "Aphids and fungal diseases.",
                    "Give bulb fennel enough space to develop properly.",
                    "Fennel has a distinctive anise-like flavor."
                ),

                new Vegetable(
                    "Kohlrabi",
                    "🥬",
                    "Other",
                    "Cool-season vegetable with a swollen edible stem above the soil.",
                    "Keep soil evenly moist.",
                    "Full sun.",
                    "Cool weather.",
                    "Fertile, well-drained soil.",
                    "Cabbage worms, flea beetles and aphids.",
                    "Harvest when the swollen stem is still tender.",
                    "The edible part of kohlrabi is actually a swollen stem."
                ),

                new Vegetable(
                    "Collard Greens",
                    "🥬",
                    "Leafy vegetables",
                    "Hardy leafy green related to cabbage and kale.",
                    "Water regularly.",
                    "Full sun to partial shade.",
                    "Cool to moderate temperatures.",
                    "Fertile soil.",
                    "Cabbage worms, aphids and slugs.",
                    "Harvest the outer leaves first so the plant can continue growing.",
                    "Collards can tolerate cooler temperatures better than many leafy greens."
                ),

                new Vegetable(
                    "Mustard Greens",
                    "🌿",
                    "Leafy vegetables",
                    "Fast-growing leafy crop with a strong peppery flavor.",
                    "Keep soil moist.",
                    "Full sun to partial shade.",
                    "Cool weather.",
                    "Fertile, well-drained soil.",
                    "Flea beetles, aphids and cabbage worms.",
                    "Harvest young leaves for a milder flavor.",
                    "Hot weather can make mustard greens significantly more pungent."
                ),

                new Vegetable(
                    "Daikon",
                    "🌱",
                    "Root vegetables",
                    "Large Japanese radish that develops long white roots.",
                    "Water consistently.",
                    "Full sun.",
                    "Cool weather.",
                    "Deep, loose soil.",
                    "Flea beetles, aphids and root pests.",
                    "Remove stones and compacted soil so roots can grow straight.",
                    "Some daikon varieties can grow very large."
                ),

                new Vegetable(
                    "Rutabaga",
                    "🟣",
                    "Root vegetables",
                    "Hardy root crop that grows well in cool conditions.",
                    "Keep soil evenly moist.",
                    "Full sun.",
                    "Cool weather.",
                    "Fertile, well-drained soil.",
                    "Flea beetles, cabbage worms and aphids.",
                    "Harvest roots before they become excessively large and tough.",
                    "Rutabaga is sometimes called Swedish turnip."
                ),

                new Vegetable(
                    "Watercress",
                    "🌿",
                    "Leafy vegetables",
                    "Peppery leafy green that naturally grows in very moist conditions.",
                    "Needs consistently moist conditions.",
                    "Partial shade to full sun with adequate water.",
                    "Cool to moderate temperatures.",
                    "Moist, nutrient-rich growing medium.",
                    "Aphids, slugs and fungal diseases.",
                    "Never allow the growing medium to dry completely.",
                    "Watercress is one of the oldest leafy vegetables known to be cultivated."
                ),

                new Vegetable(
                    "Endive",
                    "🥬",
                    "Leafy vegetables",
                    "Leafy crop with a slightly bitter flavor.",
                    "Keep soil evenly moist.",
                    "Full sun to partial shade.",
                    "Cool temperatures.",
                    "Fertile, well-drained soil.",
                    "Aphids, slugs and fungal diseases.",
                    "Cool conditions help produce tender leaves.",
                    "Endive's mild bitterness makes it useful in salads and cooking."
                ),

                new Vegetable(
                    "Artichoke",
                    "🌿",
                    "Other",
                    "Perennial vegetable grown for its immature flower head.",
                    "Water deeply during active growth.",
                    "Full sun.",
                    "Mild to moderate conditions.",
                    "Deep, fertile and well-drained soil.",
                    "Aphids, slugs and fungal diseases.",
                    "Give mature plants plenty of space.",
                    "The part we eat is an immature flower bud."
                ),

                new Vegetable(
                    "Cress",
                    "🌿",
                    "Leafy vegetables",
                    "Very fast-growing leafy green with a peppery flavor.",
                    "Keep growing medium consistently moist.",
                    "Partial shade to full sun.",
                    "Cool temperatures.",
                    "Moist, fertile growing medium.",
                    "Aphids and slugs.",
                    "Harvest young leaves frequently.",
                    "Garden cress can be ready to harvest very quickly."
                ),

                new Vegetable(
                    "Squash",
                    "🎃",
                    "Fruit vegetables",
                    "Warm-season crop producing large edible fruits on spreading vines.",
                    "Water deeply and consistently.",
                    "Full sun.",
                    "Warm weather.",
                    "Rich, well-drained soil.",
                    "Squash bugs, vine borers and powdery mildew.",
                    "Give vines enough room to spread.",
                    "Squash flowers are edible and can be stuffed or fried."
                ),

                new Vegetable(
                    "Watermelon",
                    "🍉",
                    "Fruit vegetables",
                    "Warm-season vine crop that needs heat, space and plenty of sunlight.",
                    "Water deeply during fruit development.",
                    "Full sun.",
                    "Hot weather.",
                    "Warm, fertile, well-drained soil.",
                    "Aphids, spider mites and fungal diseases.",
                    "Avoid irregular watering when fruits are developing.",
                    "Watermelons are botanically berries known as pepos."
                ),

                new Vegetable(
                    "Melon",
                    "🍈",
                    "Fruit vegetables",
                    "Warm-season vine crop producing sweet aromatic fruits.",
                    "Water consistently until fruit is nearly mature.",
                    "Full sun.",
                    "Warm to hot weather.",
                    "Fertile, well-drained soil.",
                    "Aphids, spider mites and powdery mildew.",
                    "Reduce watering slightly as fruits approach maturity.",
                    "Melons need a long warm growing season."
                ),

                new Vegetable(
                    "Brussels Sprouts",
                    "🥬",
                    "Leafy vegetables",
                    "Tall cool-season plant producing many small cabbage-like sprouts.",
                    "Keep soil evenly moist.",
                    "Full sun.",
                    "Cool temperatures.",
                    "Fertile, well-drained soil.",
                    "Cabbage worms, aphids and slugs.",
                    "Cool weather helps the sprouts develop better flavor.",
                    "The edible sprouts grow along the main stem of the plant."
                ),

                new Vegetable(
                    "Bitter Melon",
                    "🥒",
                    "Fruit vegetables",
                    "Warm-season climbing plant producing distinctive bitter fruits.",
                    "Water regularly while avoiding waterlogged soil.",
                    "Full sun.",
                    "Hot weather.",
                    "Fertile, well-drained soil.",
                    "Aphids, spider mites and fungal diseases.",
                    "Provide a trellis or other climbing support.",
                    "The fruit becomes more bitter as it matures."
                ),

                new Vegetable(
                    "Amaranth Greens",
                    "🌿",
                    "Leafy vegetables",
                    "Heat-tolerant leafy vegetable that can be harvested young.",
                    "Water during dry periods.",
                    "Full sun to partial shade.",
                    "Warm weather.",
                    "Fertile, well-drained soil.",
                    "Aphids, leaf miners and fungal diseases.",
                    "Harvest young leaves regularly to encourage new growth.",
                    "Amaranth greens are eaten in many cuisines around the world."
                ),

                new Vegetable(
                    "Romanesco",
                    "🥦",
                    "Other",
                    "Distinctive green vegetable related to broccoli and cauliflower.",
                    "Keep soil evenly moist.",
                    "Full sun.",
                    "Cool to moderate temperatures.",
                    "Fertile, well-drained soil.",
                    "Cabbage worms, aphids and slugs.",
                    "Grow during cooler weather for better head development.",
                    "Romanesco has a naturally occurring fractal-like spiral pattern."
                ),

                new Vegetable(
                    "Jerusalem Artichoke",
                    "🌻",
                    "Root vegetables",
                    "Tall plant grown for its edible underground tubers.",
                    "Water during dry periods.",
                    "Full sun.",
                    "Cool to moderate conditions.",
                    "Loose, well-drained soil.",
                    "Aphids and fungal diseases.",
                    "Give plants plenty of space because they can grow very tall.",
                    "Despite its name, it is not closely related to the globe artichoke."
                )
            });
        }


        private void DisplayVegetables()
        {
            VegetablePanel.Children.Clear();

            string search =
                SearchTextBox?.Text?.Trim().ToLower() ?? "";

            string category =
                GetSelectedCategory();

            List<Vegetable> filtered =
                vegetables
                    .Where(v =>
                        string.IsNullOrWhiteSpace(search) ||
                        v.Name.ToLower().Contains(search) ||
                        v.Category.ToLower().Contains(search))
                    .Where(v =>
                        category == "All vegetables" ||
                        v.Category == category)
                    .ToList();

            foreach (Vegetable vegetable in filtered)
            {
                VegetablePanel.Children.Add(
                    CreateVegetableCard(vegetable));
            }

            ResultsText.Text =
                $"{filtered.Count} vegetable" +
                (filtered.Count == 1 ? "" : "s");
        }


        private Border CreateVegetableCard(
            Vegetable vegetable)
        {
            Border card =
                new Border
                {
                    Width = 190,
                    Height = 155,
                    Margin = new Thickness(6),
                    Padding = new Thickness(15),
                    Background =
                        (Brush)FindResource("CardBackground"),
                    BorderBrush =
                        (Brush)FindResource("BorderBrush"),
                    BorderThickness =
                        new Thickness(1),
                    CornerRadius =
                        new CornerRadius(12),
                    Cursor =
                        System.Windows.Input.Cursors.Hand
                };

            StackPanel content =
                new StackPanel();

            TextBlock emoji =
                new TextBlock
                {
                    Text = vegetable.Emoji,
                    FontSize = 32,
                    HorizontalAlignment =
                        HorizontalAlignment.Center
                };

            TextBlock name =
                new TextBlock
                {
                    Text = vegetable.Name,
                    FontSize = 17,
                    FontWeight = FontWeights.Bold,
                    Foreground =
                        (Brush)FindResource("AppForeground"),
                    HorizontalAlignment =
                        HorizontalAlignment.Center,
                    TextAlignment =
                        TextAlignment.Center,
                    TextWrapping =
                        TextWrapping.Wrap,
                    Margin =
                        new Thickness(0, 7, 0, 3)
                };

            TextBlock category =
                new TextBlock
                {
                    Text = vegetable.Category,
                    FontSize = 12,
                    Foreground =
                        (Brush)FindResource("AccentBrush"),
                    HorizontalAlignment =
                        HorizontalAlignment.Center
                };

            TextBlock hint =
                new TextBlock
                {
                    Text = GetShortHint(vegetable),
                    FontSize = 11,
                    Foreground =
                        (Brush)FindResource("SecondaryText"),
                    HorizontalAlignment =
                        HorizontalAlignment.Center,
                    TextAlignment =
                        TextAlignment.Center,
                    TextWrapping =
                        TextWrapping.Wrap,
                    Margin =
                        new Thickness(0, 5, 0, 0)
                };

            content.Children.Add(emoji);
            content.Children.Add(name);
            content.Children.Add(category);
            content.Children.Add(hint);

            card.Child = content;

            card.MouseLeftButtonUp +=
                (sender, e) =>
                {
                    ShowDetails(vegetable);
                };

            card.MouseEnter +=
                (sender, e) =>
                {
                    card.BorderBrush =
                        (Brush)FindResource("AccentBrush");
                };

            card.MouseLeave +=
                (sender, e) =>
                {
                    card.BorderBrush =
                        (Brush)FindResource("BorderBrush");
                };

            return card;
        }


        private string GetShortHint(
            Vegetable vegetable)
        {
            if (vegetable.Category ==
                "Leafy vegetables")
            {
                return "Cool • Moist";
            }

            if (vegetable.Category ==
                "Root vegetables")
            {
                return "Loose soil";
            }

            if (vegetable.Category ==
                "Alliums")
            {
                return "Sun • Drainage";
            }

            if (vegetable.Category ==
                "Legumes")
            {
                return "Sun • Support";
            }

            if (vegetable.Category ==
                "Fruit vegetables")
            {
                return "Warm • Sun";
            }

            return "Sun • Good soil";
        }


        private string GetSelectedCategory()
        {
            if (CategoryComboBox.SelectedItem
                is ComboBoxItem item)
            {
                return item.Content?.ToString()
                       ?? "All vegetables";
            }

            return "All vegetables";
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
            if (!IsLoaded)
                return;

            DisplayVegetables();
        }


        private void ShowDetails(
            Vegetable vegetable)
        {
            DetailName.Text =
                vegetable.Name;

            DetailEmoji.Text =
                vegetable.Emoji;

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


        private class Vegetable
        {
            public string Name { get; }
            public string Emoji { get; }
            public string Category { get; }
            public string Description { get; }
            public string Watering { get; }
            public string Light { get; }
            public string Temperature { get; }
            public string Soil { get; }
            public string Problems { get; }
            public string Tip { get; }
            public string Fact { get; }

            public Vegetable(
                string name,
                string emoji,
                string category,
                string description,
                string watering,
                string light,
                string temperature,
                string soil,
                string problems,
                string tip,
                string fact)
            {
                Name = name;
                Emoji = emoji;
                Category = category;
                Description = description;
                Watering = watering;
                Light = light;
                Temperature = temperature;
                Soil = soil;
                Problems = problems;
                Tip = tip;
                Fact = fact;
            }
        }
    }
}