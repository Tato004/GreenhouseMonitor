using GreenhouseMonitor.Models;
using Microsoft.Win32;
using System;
using System.Windows;
using System.Windows.Controls;

namespace GreenhouseMonitor;

public partial class AddCropWindow : Window
{
    public GardenCropResult? CropResult { get; private set; }


    // =========================
    // ADD MODE
    // =========================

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

        Title =
            "Edit Crop";

        WindowTitleText.Text =
            "✏  Edit Crop";

        WindowSubtitleText.Text =
            "Update the information for this crop.";

        SaveCropButton.Content =
            "Save Changes";


        // Existing crop data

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


        // Growth stage

        SelectComboBoxItem(
            StageComboBox,
            crop.Stage);


        // Status

        SelectComboBoxItem(
            StatusComboBox,
            crop.Status);


        // Preset vegetable

        bool presetFound =
            SelectPresetCrop(
                crop.Name);

        if (!presetFound)
        {
            PresetCropComboBox.SelectedIndex = 0;
        }
    }


    // =========================
    // DEFAULTS
    // =========================

    private void SetupDefaults()
    {
        PlantingDatePicker.SelectedDate =
            DateTime.Today;

        StageComboBox.SelectedIndex =
            1; // Growing

        StatusComboBox.SelectedIndex =
            0; // Healthy

        PresetCropComboBox.SelectedIndex =
            0;
    }


    // =========================
    // PRESET CROP
    // =========================

    private void PresetCropComboBox_SelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (PresetCropComboBox.SelectedItem
            is ComboBoxItem item &&
            item.Content is string selectedCrop &&
            selectedCrop != "Choose vegetable...")
        {
            CropNameTextBox.Text =
                selectedCrop;
        }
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
    // SELECT COMBO ITEM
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
                comboBox.SelectedIndex =
                    i;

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
                Title =
                    "Select Crop Image",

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
    // SAVE / ADD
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


        int plantCount = 1;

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
                    ImagePathTextBox.Text.Trim()
            };


        DialogResult = true;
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
}

