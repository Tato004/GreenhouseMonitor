using GreenhouseMonitor.Data;
using GreenhouseMonitor.Models;
using Microsoft.EntityFrameworkCore;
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
    private readonly string currentUsername;

    private readonly List<GardenCrop> crops = new();

    public MyGardenPage(string username)
    {
        InitializeComponent();

        currentUsername = username;

        AppDbContext.EnsureGardenTable();

        LoadCrops();
    }


    // =========================
    // LOAD CROPS
    // =========================

    private void LoadCrops()
    {
        crops.Clear();

        using (AppDbContext db = new AppDbContext())
        {
            List<GardenCrop> savedCrops =
                db.GardenCrops
                  .Where(c =>
                      c.Username == currentUsername)
                  .OrderByDescending(c => c.Id)
                  .ToList();

            bool databaseChanged = false;

            foreach (GardenCrop crop in savedCrops)
            {
                if (RequirementsAreMissing(crop) &&
                    CropRequirementCatalog.TryGet(
                        crop.Name,
                        out CropRequirementCatalog.CropRequirement? requirement))
                {
                    ApplyRequirementDefaults(
                        crop,
                        requirement);

                    databaseChanged = true;
                }
            }

            if (databaseChanged)
            {
                db.SaveChanges();
            }

            crops.AddRange(savedCrops);
        }


        CropItems.Items.Clear();


        // EMPTY STATE

        if (crops.Count == 0)
        {
            TextBlock emptyMessage =
                new TextBlock
                {
                    Text =
                        "🌱  No crops added yet.\n\n" +
                        "Click “+ Add Crop” to add your first vegetable.",

                    FontSize = 17,

                    Foreground =
                        (Brush)FindResource(
                            "SecondaryText"),

                    TextAlignment =
                        TextAlignment.Center,

                    HorizontalAlignment =
                        HorizontalAlignment.Center,

                    VerticalAlignment =
                        VerticalAlignment.Center,

                    Margin =
                        new Thickness(
                            20,
                            30,
                            20,
                            30)
                };

            CropItems.Items.Add(
                emptyMessage);
        }
        else
        {
            foreach (GardenCrop crop in crops)
            {
                CropItems.Items.Add(
                    CreateCropCard(crop));
            }
        }


        // OVERVIEW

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


    // =========================
    // REQUIREMENT REPAIR
    // =========================

    private static bool RequirementsAreMissing(
        GardenCrop crop)
    {
        return crop.MinTemperature == 0 &&
               crop.MaxTemperature == 0 &&
               crop.MinHumidity == 0 &&
               crop.MaxHumidity == 0 &&
               crop.MinSoil == 0 &&
               crop.MaxSoil == 0 &&
               crop.MinLight == 0 &&
               crop.MaxLight == 0;
    }


    private static void ApplyRequirementDefaults(
        GardenCrop crop,
        CropRequirementCatalog.CropRequirement requirement)
    {
        crop.MinTemperature =
            requirement.MinTemperature;

        crop.MaxTemperature =
            requirement.MaxTemperature;

        crop.MinHumidity =
            requirement.MinHumidity;

        crop.MaxHumidity =
            requirement.MaxHumidity;

        crop.MinSoil =
            requirement.MinSoil;

        crop.MaxSoil =
            requirement.MaxSoil;

        crop.MinLight =
            requirement.MinLight;

        crop.MaxLight =
            requirement.MaxLight;
    }


    // =========================
    // CREATE CROP CARD
    // =========================

    private Border CreateCropCard(
        GardenCrop crop)
    {
        Border card =
            new Border
            {
                Width = 330,

                Margin =
                    new Thickness(
                        0,
                        0,
                        15,
                        15),

                Padding =
                    new Thickness(0),

                CornerRadius =
                    new CornerRadius(14),

                BorderThickness =
                    new Thickness(1),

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
                    new CornerRadius(
                        14,
                        14,
                        0,
                        0),

                ClipToBounds = true,

                Background =
                    (Brush)FindResource(
                        "InputBackground")
            };

        Grid imageGrid =
            new Grid();

        Image image =
            new Image
            {
                Stretch =
                    Stretch.UniformToFill
            };

        bool imageLoaded = false;

        if (!string.IsNullOrWhiteSpace(
                crop.ImagePath))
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

                bitmap.DecodePixelWidth =
                    700;

                bitmap.EndInit();

                bitmap.Freeze();

                image.Source =
                    bitmap;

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
                Margin =
                    new Thickness(18)
            };


        TextBlock name =
            new TextBlock
            {
                Text = crop.Name,

                FontSize = 21,

                FontWeight =
                    FontWeights.Bold,

                Foreground =
                    (Brush)FindResource(
                        "AppForeground")
            };

        details.Children.Add(name);


        TextBlock variety =
            new TextBlock
            {
                Text = crop.Variety,

                FontSize = 13,

                Foreground =
                    (Brush)FindResource(
                        "SecondaryText"),

                Margin =
                    new Thickness(
                        0,
                        3,
                        0,
                        14)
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
                    new Thickness(
                        0,
                        3,
                        0,
                        0)
            };

        stagePanel.Children.Add(stageTitle);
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
                    new Thickness(
                        0,
                        3,
                        0,
                        0)
            };

        statusPanel.Children.Add(statusTitle);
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
                    new Thickness(
                        0,
                        14,
                        0,
                        0)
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
                    new Thickness(
                        0,
                        5,
                        0,
                        0)
            };

        details.Children.Add(planted);


        // REQUIREMENTS

        TextBlock requirementsHeader =
            new TextBlock
            {
                Text = "TARGET CONDITIONS",

                FontSize = 10,

                FontWeight =
                    FontWeights.Bold,

                Foreground =
                    (Brush)FindResource(
                        "SecondaryText"),

                Margin =
                    new Thickness(
                        0,
                        14,
                        0,
                        3)
            };

        details.Children.Add(
            requirementsHeader);


        TextBlock requirements =
            new TextBlock
            {
                Text =
                    $"🌡 {crop.MinTemperature:0.#}–{crop.MaxTemperature:0.#} °C   " +
                    $"💧 {crop.MinHumidity:0.#}–{crop.MaxHumidity:0.#}%",

                FontSize = 12,

                Foreground =
                    (Brush)FindResource(
                        "AppForeground"),

                TextWrapping =
                    TextWrapping.Wrap
            };

        details.Children.Add(
            requirements);


        TextBlock sensorTargets =
            new TextBlock
            {
                Text =
                    $"🌱 Soil {crop.MinSoil}–{crop.MaxSoil}   " +
                    $"☀ Light {crop.MinLight}–{crop.MaxLight}",

                FontSize = 11,

                Foreground =
                    (Brush)FindResource(
                        "SecondaryText"),

                Margin =
                    new Thickness(
                        0,
                        4,
                        0,
                        0)
            };

        details.Children.Add(
            sensorTargets);


        // ACTIONS

        Grid actions =
            new Grid
            {
                Margin =
                    new Thickness(
                        0,
                        18,
                        0,
                        0)
            };

        actions.ColumnDefinitions.Add(
            new ColumnDefinition
            {
                Width =
                    new GridLength(
                        1,
                        GridUnitType.Star)
            });

        actions.ColumnDefinitions.Add(
            new ColumnDefinition
            {
                Width =
                    new GridLength(
                        1,
                        GridUnitType.Star)
            });


        Button editButton =
            new Button
            {
                Content = "✏  Edit",

                Tag = crop.Id,

                Height = 36,

                Margin =
                    new Thickness(
                        0,
                        0,
                        5,
                        0),

                Padding =
                    new Thickness(
                        8,
                        4,
                        8,
                        4),

                Background =
                    Brushes.Transparent,

                Foreground =
                    (Brush)FindResource(
                        "AppForeground"),

                BorderBrush =
                    (Brush)FindResource(
                        "BorderBrush")
            };

        editButton.Click +=
            EditCropButton_Click;

        Grid.SetColumn(
            editButton,
            0);

        actions.Children.Add(
            editButton);


        Button deleteButton =
            new Button
            {
                Content = "🗑  Delete",

                Tag = crop.Id,

                Height = 36,

                Margin =
                    new Thickness(
                        5,
                        0,
                        0,
                        0),

                Padding =
                    new Thickness(
                        8,
                        4,
                        8,
                        4),

                Background =
                    Brushes.Transparent,

                Foreground =
                    new SolidColorBrush(
                        Color.FromRgb(
                            198,
                            40,
                            40)),

                BorderBrush =
                    (Brush)FindResource(
                        "BorderBrush")
            };

        deleteButton.Click +=
            DeleteCropButton_Click;

        Grid.SetColumn(
            deleteButton,
            1);

        actions.Children.Add(
            deleteButton);

        details.Children.Add(
            actions);

        content.Children.Add(details);

        card.Child =
            content;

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
            window.Owner =
                owner;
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


        using (AppDbContext db =
               new AppDbContext())
        {
            GardenCrop crop =
                new GardenCrop
                {
                    Username =
                        currentUsername,

                    Name =
                        resultData.Name,

                    Variety =
                        resultData.Variety,

                    PlantingDate =
                        resultData.PlantingDate,

                    Stage =
                        resultData.Stage,

                    Status =
                        resultData.Status,

                    PlantCount =
                        resultData.PlantCount,

                    ImagePath =
                        resultData.ImagePath,

                    MinTemperature =
                        resultData.MinTemperature,

                    MaxTemperature =
                        resultData.MaxTemperature,

                    MinHumidity =
                        resultData.MinHumidity,

                    MaxHumidity =
                        resultData.MaxHumidity,

                    MinSoil =
                        resultData.MinSoil,

                    MaxSoil =
                        resultData.MaxSoil,

                    MinLight =
                        resultData.MinLight,

                    MaxLight =
                        resultData.MaxLight
                };

            db.GardenCrops.Add(crop);

            db.SaveChanges();
        }

        LoadCrops();
    }


    // =========================
    // EDIT CROP
    // =========================

    private void EditCropButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is not Button button ||
            button.Tag is not int cropId)
        {
            return;
        }

        GardenCrop? crop =
            crops.Find(c => c.Id == cropId);

        if (crop == null)
        {
            return;
        }

        AddCropWindow window =
            new AddCropWindow(crop);

        Window? owner =
            Window.GetWindow(this);

        if (owner != null)
        {
            window.Owner =
                owner;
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


        using (AppDbContext db =
               new AppDbContext())
        {
            GardenCrop? existingCrop =
                db.GardenCrops.FirstOrDefault(
                    c =>
                        c.Id == cropId &&
                        c.Username == currentUsername);

            if (existingCrop == null)
            {
                return;
            }

            existingCrop.Name =
                resultData.Name;

            existingCrop.Variety =
                resultData.Variety;

            existingCrop.PlantingDate =
                resultData.PlantingDate;

            existingCrop.Stage =
                resultData.Stage;

            existingCrop.Status =
                resultData.Status;

            existingCrop.PlantCount =
                resultData.PlantCount;

            existingCrop.ImagePath =
                resultData.ImagePath;

            existingCrop.MinTemperature =
                resultData.MinTemperature;

            existingCrop.MaxTemperature =
                resultData.MaxTemperature;

            existingCrop.MinHumidity =
                resultData.MinHumidity;

            existingCrop.MaxHumidity =
                resultData.MaxHumidity;

            existingCrop.MinSoil =
                resultData.MinSoil;

            existingCrop.MaxSoil =
                resultData.MaxSoil;

            existingCrop.MinLight =
                resultData.MinLight;

            existingCrop.MaxLight =
                resultData.MaxLight;

            db.SaveChanges();
        }

        LoadCrops();
    }


    // =========================
    // DELETE CROP
    // =========================

    private void DeleteCropButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is not Button button ||
            button.Tag is not int cropId)
        {
            return;
        }

        GardenCrop? crop =
            crops.Find(c => c.Id == cropId);

        if (crop == null)
        {
            return;
        }

        MessageBoxResult confirmation =
            MessageBox.Show(
                $"Are you sure you want to delete \"{crop.Name}\" from your garden?",
                "Delete Crop",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

        if (confirmation !=
            MessageBoxResult.Yes)
        {
            return;
        }


        using (AppDbContext db =
               new AppDbContext())
        {
            GardenCrop? existingCrop =
                db.GardenCrops.FirstOrDefault(
                    c =>
                        c.Id == cropId &&
                        c.Username == currentUsername);

            if (existingCrop == null)
            {
                return;
            }

            db.GardenCrops.Remove(
                existingCrop);

            db.SaveChanges();
        }

        LoadCrops();
    }
}