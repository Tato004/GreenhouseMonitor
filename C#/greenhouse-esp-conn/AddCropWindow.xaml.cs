using GreenhouseMonitor.Data;
using GreenhouseMonitor.Models;
using Microsoft.Win32;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace GreenhouseMonitor;

public partial class AddCropWindow : Window
{
    public GardenCropResult? CropResult { get; private set; }

    public AddCropWindow()
    {
        InitializeComponent();

        SetupDefaults();
    }


    // =========================
    // EDIT MODE
    // =========================

    public AddCropWindow(GardenCrop crop)
    {
        InitializeComponent();

        SetupDefaults();

        Title = "Edit Crop";

        WindowTitleText.Text = "✏  Edit Crop";

        WindowSubtitleText.Text =
            "Update the information for this crop.";

        SaveCropButton.Content =
            "Save Changes";


        CropNameTextBox.Text =
            crop.Name;

        VarietyTextBox.Text =
            crop.Variety;

        PlantingDatePicker.SelectedDate =
            crop.PlantingDate;

        PlantCountTextBox.Text =
            crop.PlantCount.ToString();

        ImagePathTextBox.Text =
            crop.ImagePath;


        SelectComboBoxItem(
            StageComboBox,
            crop.Stage);

        SelectComboBoxItem(
            StatusComboBox,
            crop.Status);


        bool presetFound =
            SelectPresetCrop(crop.Name);

        if (!presetFound)
        {
            PresetCropComboBox.SelectedIndex = 0;
        }


        // Always restore the saved values.
        // This is important for custom requirements.

        MinTemperatureTextBox.Text =
            FormatNumber(crop.MinTemperature);

        MaxTemperatureTextBox.Text =
            FormatNumber(crop.MaxTemperature);

        MinHumidityTextBox.Text =
            FormatNumber(crop.MinHumidity);

        MaxHumidityTextBox.Text =
            FormatNumber(crop.MaxHumidity);

        MinSoilTextBox.Text =
            crop.MinSoil.ToString();

        MaxSoilTextBox.Text =
            crop.MaxSoil.ToString();

        MinLightTextBox.Text =
            crop.MinLight.ToString();

        MaxLightTextBox.Text =
            crop.MaxLight.ToString();
    }


    // =========================
    // DEFAULTS
    // =========================

    private void SetupDefaults()
    {
        PlantingDatePicker.SelectedDate =
            DateTime.Today;

        StageComboBox.SelectedIndex =
            1;

        StatusComboBox.SelectedIndex =
            0;

        PresetCropComboBox.SelectedIndex =
            0;
    }


    // =========================
    // PRESET VEGETABLE
    // =========================

    private void PresetCropComboBox_SelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (PresetCropComboBox.SelectedItem
            is not ComboBoxItem item)
        {
            return;
        }

        string selectedCrop =
            item.Content?.ToString() ?? "";

        if (string.IsNullOrWhiteSpace(selectedCrop) ||
            selectedCrop == "Choose vegetable...")
        {
            return;
        }


        CropNameTextBox.Text =
            selectedCrop;


        if (CropRequirementCatalog.TryGet(
                selectedCrop,
                out CropRequirementCatalog.CropRequirement? requirement))
        {
            FillRequirements(requirement);
        }
    }


    private void FillRequirements(
        CropRequirementCatalog.CropRequirement requirement)
    {
        MinTemperatureTextBox.Text =
            FormatNumber(requirement.MinTemperature);

        MaxTemperatureTextBox.Text =
            FormatNumber(requirement.MaxTemperature);

        MinHumidityTextBox.Text =
            FormatNumber(requirement.MinHumidity);

        MaxHumidityTextBox.Text =
            FormatNumber(requirement.MaxHumidity);

        MinSoilTextBox.Text =
            requirement.MinSoil.ToString();

        MaxSoilTextBox.Text =
            requirement.MaxSoil.ToString();

        MinLightTextBox.Text =
            requirement.MinLight.ToString();

        MaxLightTextBox.Text =
            requirement.MaxLight.ToString();
    }


    private bool SelectPresetCrop(
        string cropName)
    {
        for (int i = 0;
             i < PresetCropComboBox.Items.Count;
             i++)
        {
            if (PresetCropComboBox.Items[i]
                is ComboBoxItem item &&
                item.Content is string name &&
                string.Equals(
                    name,
                    cropName,
                    StringComparison.OrdinalIgnoreCase))
            {
                PresetCropComboBox.SelectedIndex =
                    i;

                return true;
            }
        }

        return false;
    }


    // =========================
    // COMBO SELECTION
    // =========================

    private static void SelectComboBoxItem(
        ComboBox comboBox,
        string value)
    {
        for (int i = 0;
             i < comboBox.Items.Count;
             i++)
        {
            if (comboBox.Items[i]
                is ComboBoxItem item &&
                item.Content is string text &&
                string.Equals(
                    text,
                    value,
                    StringComparison.OrdinalIgnoreCase))
            {
                comboBox.SelectedIndex = i;

                return;
            }
        }

        comboBox.SelectedIndex = 0;
    }


    // =========================
    // IMAGE
    // =========================

    private void BrowseImageButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        OpenFileDialog dialog =
            new OpenFileDialog
            {
                Title = "Select Crop Image",

                Filter =
                    "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.webp"
            };

        if (dialog.ShowDialog(this) == true)
        {
            ImagePathTextBox.Text =
                dialog.FileName;
        }
    }


    // =========================
    // CANCEL
    // =========================

    private void CancelButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        DialogResult = false;
    }


    // =========================
    // SAVE
    // =========================

    private void AddCropButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        string name =
            CropNameTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show(
                "Please select a vegetable or type a custom crop name.",
                "Missing Crop Name",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            CropNameTextBox.Focus();

            return;
        }


        string variety =
            VarietyTextBox.Text.Trim();


        if (!TryReadFloat(
                MinTemperatureTextBox.Text,
                out float minTemperature) ||
            !TryReadFloat(
                MaxTemperatureTextBox.Text,
                out float maxTemperature) ||
            !TryReadFloat(
                MinHumidityTextBox.Text,
                out float minHumidity) ||
            !TryReadFloat(
                MaxHumidityTextBox.Text,
                out float maxHumidity) ||
            !TryReadInt(
                MinSoilTextBox.Text,
                out int minSoil) ||
            !TryReadInt(
                MaxSoilTextBox.Text,
                out int maxSoil) ||
            !TryReadInt(
                MinLightTextBox.Text,
                out int minLight) ||
            !TryReadInt(
                MaxLightTextBox.Text,
                out int maxLight))
        {
            MessageBox.Show(
                "Please enter valid numbers for all growing requirements.",
                "Invalid Requirements",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }


        if (minTemperature >= maxTemperature)
        {
            MessageBox.Show(
                "Minimum temperature must be lower than maximum temperature.",
                "Invalid Temperature Range",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }


        if (minHumidity >= maxHumidity)
        {
            MessageBox.Show(
                "Minimum humidity must be lower than maximum humidity.",
                "Invalid Humidity Range",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }


        if (minSoil >= maxSoil)
        {
            MessageBox.Show(
                "Minimum soil moisture must be lower than maximum soil moisture.",
                "Invalid Soil Range",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }


        if (minLight >= maxLight)
        {
            MessageBox.Show(
                "Minimum light must be lower than maximum light.",
                "Invalid Light Range",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }


        if (!TryReadPlantCount(
                out int plantCount))
        {
            return;
        }


        string stage =
            StageComboBox.Text.Trim();

        string status =
            StatusComboBox.Text.Trim();


        CropResult =
            new GardenCropResult
            {
                Name =
                    name,

                Variety =
                    string.IsNullOrWhiteSpace(variety)
                        ? "Unspecified variety"
                        : variety,

                PlantingDate =
                    PlantingDatePicker.SelectedDate
                    ?? DateTime.Today,

                Stage =
                    string.IsNullOrWhiteSpace(stage)
                        ? "Growing"
                        : stage,

                Status =
                    string.IsNullOrWhiteSpace(status)
                        ? "Healthy"
                        : status,

                PlantCount =
                    plantCount,

                ImagePath =
                    ImagePathTextBox.Text.Trim(),

                MinTemperature =
                    minTemperature,

                MaxTemperature =
                    maxTemperature,

                MinHumidity =
                    minHumidity,

                MaxHumidity =
                    maxHumidity,

                MinSoil =
                    minSoil,

                MaxSoil =
                    maxSoil,

                MinLight =
                    minLight,

                MaxLight =
                    maxLight
            };


        DialogResult = true;
    }


    // =========================
    // VALIDATION
    // =========================

    private bool TryReadPlantCount(
        out int plantCount)
    {
        if (!int.TryParse(
                PlantCountTextBox.Text.Trim(),
                out plantCount) ||
            plantCount < 1)
        {
            MessageBox.Show(
                "Please enter a valid number of plants.",
                "Invalid Plant Count",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            PlantCountTextBox.Focus();

            return false;
        }

        return true;
    }


    private static bool TryReadFloat(
        string text,
        out float value)
    {
        return float.TryParse(
            text.Trim(),
            NumberStyles.Float,
            CultureInfo.CurrentCulture,
            out value);
    }


    private static bool TryReadInt(
        string text,
        out int value)
    {
        return int.TryParse(
            text.Trim(),
            out value);
    }


    private static string FormatNumber(
        float value)
    {
        return value.ToString(
            "0.##",
            CultureInfo.CurrentCulture);
    }
}


public class GardenCropResult
{
    public string Name { get; set; } = "";

    public string Variety { get; set; } = "";

    public DateTime PlantingDate { get; set; }

    public string Stage { get; set; } = "";

    public string Status { get; set; } = "";

    public int PlantCount { get; set; }

    public string ImagePath { get; set; } = "";

    public float MinTemperature { get; set; }

    public float MaxTemperature { get; set; }

    public float MinHumidity { get; set; }

    public float MaxHumidity { get; set; }

    public int MinSoil { get; set; }

    public int MaxSoil { get; set; }

    public int MinLight { get; set; }

    public int MaxLight { get; set; }
}