using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace GreenhouseMonitor;

public partial class MyGardenPage : Page
{
    private readonly List<GardenCrop> crops = new()
    {
        new GardenCrop
        {
            Name = "Tomato",
            Variety = "Roma",
            PlantingDate = new DateTime(2026, 5, 10),
            Stage = "Growing",
            Status = "Healthy",
            PlantCount = 10,
            ImagePath = "Images/tomato.jpg"
        },

        new GardenCrop
        {
            Name = "Cucumber",
            Variety = "Green Cucumber",
            PlantingDate = new DateTime(2026, 5, 15),
            Stage = "Growing",
            Status = "Healthy",
            PlantCount = 8,
            ImagePath = "Images/cucumber.jpg"
        },

        new GardenCrop
        {
            Name = "Bell Pepper",
            Variety = "Bell Pepper",
            PlantingDate = new DateTime(2026, 5, 12),
            Stage = "Growing",
            Status = "Healthy",
            PlantCount = 12,
            ImagePath = "Images/bell pepper.jpg"
        }
    };

    public MyGardenPage()
    {
        InitializeComponent();
        LoadCrops();
    }

    private void LoadCrops()
    {
        CropItems.Items.Clear();

        foreach (GardenCrop crop in crops)
        {
            CropItems.Items.Add(
                CreateCropCard(crop));
        }

        TotalCropsText.Text =
            crops.Count.ToString();

        int growing = 0;
        int harvestReady = 0;
        int attention = 0;

        foreach (GardenCrop crop in crops)
        {
            if (crop.Stage == "Growing")
                growing++;

            if (crop.Stage == "Ready to Harvest")
                harvestReady++;

            if (crop.Status == "Needs Attention")
                attention++;
        }

        GrowingCropsText.Text =
            growing.ToString();

        HarvestReadyText.Text =
            harvestReady.ToString();

        AttentionCropsText.Text =
            attention.ToString();

        CropCountText.Text =
            crops.Count == 1
                ? "1 crop"
                : $"{crops.Count} crops";
    }


    private Border CreateCropCard(GardenCrop crop)
    {
        Border card = new Border
        {
            Width = 330,
            Margin = new Thickness(0, 0, 15, 15),
            Padding = new Thickness(0),
            CornerRadius = new CornerRadius(14),
            BorderThickness = new Thickness(1),
            BorderBrush =
                (Brush)FindResource("BorderBrush"),
            Background =
                (Brush)FindResource("CardBackground")
        };

        StackPanel content =
            new StackPanel();


        // IMAGE

        Border imageContainer =
            new Border
            {
                Height = 175,
                CornerRadius =
                    new CornerRadius(14, 14, 0, 0),
                ClipToBounds = true,
                Background =
                    (Brush)FindResource("InputBackground")
            };

        Grid imageGrid = new Grid();

        Image image =
            new Image
            {
                Stretch = Stretch.UniformToFill
            };

        bool imageLoaded = false;

        if (!string.IsNullOrWhiteSpace(crop.ImagePath))
        {
            try
            {
                BitmapImage bitmap =
                    new BitmapImage();

                bitmap.BeginInit();

                if (Path.IsPathRooted(
                        crop.ImagePath))
                {
                    bitmap.UriSource =
                        new Uri(
                            crop.ImagePath,
                            UriKind.Absolute);
                }
                else
                {
                    bitmap.UriSource =
                        new Uri(
                            $"pack://application:,,,/{crop.ImagePath}",
                            UriKind.Absolute);
                }

                bitmap.CacheOption =
                    BitmapCacheOption.OnLoad;

                bitmap.DecodePixelWidth = 700;

                bitmap.EndInit();

                bitmap.Freeze();

                image.Source = bitmap;

                imageLoaded = true;
            }
            catch
            {
                imageLoaded = false;
            }
        }

        if (imageLoaded)
        {
            imageGrid.Children.Add(image);
        }
        else
        {
            TextBlock placeholder =
                new TextBlock
                {
                    Text = "🌱",
                    FontSize = 55,
                    HorizontalAlignment =
                        HorizontalAlignment.Center,
                    VerticalAlignment =
                        VerticalAlignment.Center
                };

            imageGrid.Children.Add(
                placeholder);
        }

        imageContainer.Child =
            imageGrid;

        content.Children.Add(
            imageContainer);


        // DETAILS

        StackPanel details =
            new StackPanel
            {
                Margin = new Thickness(18)
            };


        TextBlock name =
            new TextBlock
            {
                Text = crop.Name,
                FontSize = 21,
                FontWeight = FontWeights.Bold,
                Foreground =
                    (Brush)FindResource("AppForeground")
            };

        details.Children.Add(name);


        TextBlock variety =
            new TextBlock
            {
                Text = crop.Variety,
                FontSize = 13,
                Foreground =
                    (Brush)FindResource("SecondaryText"),
                Margin =
                    new Thickness(0, 3, 0, 14)
            };

        details.Children.Add(variety);


        // STAGE / STATUS

        Grid information =
            new Grid();

        information.ColumnDefinitions.Add(
            new ColumnDefinition
            {
                Width =
                    new GridLength(
                        1,
                        GridUnitType.Star)
            });

        information.ColumnDefinitions.Add(
            new ColumnDefinition
            {
                Width =
                    new GridLength(
                        1,
                        GridUnitType.Star)
            });


        StackPanel stagePanel =
            new StackPanel();

        TextBlock stageTitle =
            new TextBlock
            {
                Text = "STAGE",
                FontSize = 10,
                FontWeight =
                    FontWeights.Bold,
                Foreground =
                    (Brush)FindResource(
                        "SecondaryText")
            };

        TextBlock stage =
            new TextBlock
            {
                Text = crop.Stage,
                FontSize = 14,
                Foreground =
                    (Brush)FindResource(
                        "AppForeground"),
                Margin =
                    new Thickness(0, 3, 0, 0)
            };

        stagePanel.Children.Add(
            stageTitle);

        stagePanel.Children.Add(stage);

        Grid.SetColumn(
            stagePanel,
            0);

        information.Children.Add(
            stagePanel);


        StackPanel statusPanel =
            new StackPanel();

        TextBlock statusTitle =
            new TextBlock
            {
                Text = "STATUS",
                FontSize = 10,
                FontWeight =
                    FontWeights.Bold,
                Foreground =
                    (Brush)FindResource(
                        "SecondaryText")
            };

        TextBlock status =
            new TextBlock
            {
                Text = crop.Status,
                FontSize = 14,
                Foreground =
                    (Brush)FindResource(
                        "AccentBrush"),
                Margin =
                    new Thickness(0, 3, 0, 0)
            };

        statusPanel.Children.Add(
            statusTitle);

        statusPanel.Children.Add(status);

        Grid.SetColumn(
            statusPanel,
            1);

        information.Children.Add(
            statusPanel);

        details.Children.Add(
            information);


        // PLANTS

        TextBlock plants =
            new TextBlock
            {
                Text =
                    crop.PlantCount == 1
                        ? "1 plant"
                        : $"{crop.PlantCount} plants",
                FontSize = 12,
                Foreground =
                    (Brush)FindResource(
                        "SecondaryText"),
                Margin =
                    new Thickness(0, 14, 0, 0)
            };

        details.Children.Add(plants);


        // DATE

        TextBlock planted =
            new TextBlock
            {
                Text =
                    $"Planted {crop.PlantingDate:dd MMM yyyy}",
                FontSize = 12,
                Foreground =
                    (Brush)FindResource(
                        "SecondaryText"),
                Margin =
                    new Thickness(0, 5, 0, 0)
            };

        details.Children.Add(planted);

        content.Children.Add(details);

        card.Child = content;

        return card;
    }


    // =========================
    // ADD CROP
    // =========================

    private void AddCropButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        AddCropWindow window =
            new AddCropWindow();

        Window? owner =
            Window.GetWindow(this);

        if (owner != null)
        {
            window.Owner = owner;
        }

        bool? result =
            window.ShowDialog();

        if (result != true ||
            window.CropResult == null)
        {
            return;
        }

        GardenCropResult resultData =
            window.CropResult;

        crops.Add(
            new GardenCrop
            {
                Name = resultData.Name,
                Variety = resultData.Variety,
                PlantingDate =
                    resultData.PlantingDate,
                Stage = resultData.Stage,
                Status = resultData.Status,
                PlantCount =
                    resultData.PlantCount,
                ImagePath =
                    resultData.ImagePath
            });

        LoadCrops();
    }


    // =========================
    // CROP MODEL
    // =========================

    private class GardenCrop
    {
        public string Name { get; set; } = "";
        public string Variety { get; set; } = "";
        public DateTime PlantingDate { get; set; }
        public string Stage { get; set; } = "";
        public string Status { get; set; } = "";
        public int PlantCount { get; set; }
        public string ImagePath { get; set; } = "";
    }
}
