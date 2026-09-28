using Microsoft.Win32;
using System;
using System.Windows;
using System.Windows.Controls;

namespace GreenhouseMonitor;

public partial class AddCropWindow : Window
{
    public GardenCropResult? CropResult { get; private set; }

    public AddCropWindow()
    {
        InitializeComponent();

        PlantingDatePicker.SelectedDate = DateTime.Today;

        StageComboBox.SelectedIndex = 1;   // Growing
        StatusComboBox.SelectedIndex = 0;  // Healthy
        PresetCropComboBox.SelectedIndex = 0;
    }

    private void PresetCropComboBox_SelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (PresetCropComboBox.SelectedItem
            is ComboBoxItem item &&
            item.Content is string selectedCrop &&
            selectedCrop != "Choose vegetable...")
        {
            CropNameTextBox.Text = selectedCrop;
        }
    }

    private void BrowseImageButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        OpenFileDialog dialog = new OpenFileDialog
        {
            Title = "Select Crop Image",
            Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.webp"
        };

        if (dialog.ShowDialog(this) == true)
        {
            ImagePathTextBox.Text = dialog.FileName;
        }
    }

    private void CancelButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void AddCropButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        string name = CropNameTextBox.Text.Trim();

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

        CropResult = new GardenCropResult
        {
            Name = name,

            Variety = string.IsNullOrWhiteSpace(variety)
                ? "Unspecified variety"
                : variety,

            PlantingDate =
                PlantingDatePicker.SelectedDate
                ?? DateTime.Today,

            Stage = string.IsNullOrWhiteSpace(stage)
                ? "Growing"
                : stage,

            Status = string.IsNullOrWhiteSpace(status)
                ? "Healthy"
                : status,

            PlantCount = plantCount,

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