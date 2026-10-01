using GreenhouseMonitor.Data;
using GreenhouseMonitor.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;

namespace GreenhouseMonitor
{
    public partial class MeasurementsPage : Page
    {
        private readonly DispatcherTimer sensorTimer;

        private readonly Random random =
            new Random();

        private SerialPort? serialPort;

        private string connectionMode =
            "Simulation";

        private string ipAddress =
            "192.168.1.100";

        private string comPort =
            "COM3";

        private int updateInterval =
            2000;

        private readonly string? currentUsername;

        private static readonly HttpClient httpClient =
            new HttpClient();

        private SensorData? latestSensorData;


        // =========================================================
        // IN-MEMORY HISTORY
        // =========================================================

        private readonly List<MeasurementRecord>
            measurementHistory =
                new List<MeasurementRecord>();

        private const int MaxHistoryRecords = 100;


        // =========================================================
        // CHART DATA
        // =========================================================

        private readonly ObservableCollection<double>
            temperatureValues =
                new ObservableCollection<double>();

        private readonly ObservableCollection<double>
            humidityValues =
                new ObservableCollection<double>();

        private readonly ObservableCollection<double>
            soilValues =
                new ObservableCollection<double>();

        private readonly ObservableCollection<double>
            lightValues =
                new ObservableCollection<double>();

        private readonly List<string>
            chartTimeLabels =
                new List<string>();


        // =========================================================
        // SENSOR DATA
        // =========================================================

        private class SensorData
        {
            public float Temperature { get; set; }

            public float Humidity { get; set; }

            public int Soil { get; set; }

            public int Light { get; set; }

            public string Status { get; set; } =
                "GOOD";
        }


        private class MeasurementRecord
        {
            public DateTime Time { get; set; }

            public float Temperature { get; set; }

            public float Humidity { get; set; }

            public int Soil { get; set; }

            public int Light { get; set; }

            public string Condition { get; set; } =
                "GOOD";

            public string CropName { get; set; } =
                string.Empty;
        }


        private class AppSettings
        {
            public string Theme { get; set; } =
                "Light";

            public int UpdateInterval { get; set; } =
                2000;

            public string ConnectionMode { get; set; } =
                "Simulation";

            public string IPAddress { get; set; } =
                "192.168.1.100";

            public string COMPort { get; set; } =
                "COM3";
        }


        // =========================================================
        // CONSTRUCTORS
        // =========================================================

        public MeasurementsPage()
            : this(null)
        {
        }


        public MeasurementsPage(
            string? username)
        {
            InitializeComponent();

            currentUsername =
                username;

            AppDbContext.EnsureGardenTable();

            InitializeCharts();

            LoadSettings();


            sensorTimer =
                new DispatcherTimer
                {
                    Interval =
                        TimeSpan.FromMilliseconds(
                            updateInterval)
                };

            sensorTimer.Tick +=
                SensorTimer_Tick;


            ConnectionModeComboBox.SelectedIndex =
                connectionMode switch
                {
                    "WiFi" => 1,
                    "USB" => 2,
                    _ => 0
                };


            IpAddressTextBox.Text =
                ipAddress;

            ComPortTextBox.Text =
                comPort;


            LoadCropSelector();

            UpdateCropInformation();


            // Load saved measurements before
            // starting the sensor.
            LoadMeasurementHistory();


            UpdateHistoryUI();

            UpdateCharts();


            StartConnection();

            sensorTimer.Start();
        }


        // =========================================================
        // CROP SELECTOR
        // =========================================================

        private void LoadCropSelector()
        {
            CropComboBox.Items.Clear();


            // Built-in crops

            foreach (
                CropRequirementCatalog.CropRequirement requirement
                in CropRequirementCatalog.All)
            {
                CropComboBox.Items.Add(
                    new ComboBoxItem
                    {
                        Content =
                            requirement.Name
                    });
            }


            // Custom crops saved by this user

            if (!string.IsNullOrWhiteSpace(
                    currentUsername))
            {
                using AppDbContext db =
                    new AppDbContext();

                List<string> customNames =
                    db.GardenCrops
                      .AsNoTracking()
                      .Where(c =>
                          c.Username ==
                          currentUsername)
                      .Select(c => c.Name)
                      .ToList();


                HashSet<string> existingNames =
                    new HashSet<string>(
                        CropRequirementCatalog.All
                            .Select(r => r.Name),
                        StringComparer.OrdinalIgnoreCase);


                foreach (string name in customNames)
                {
                    if (string.IsNullOrWhiteSpace(name))
                        continue;

                    if (existingNames.Add(name))
                    {
                        CropComboBox.Items.Add(
                            new ComboBoxItem
                            {
                                Content = name
                            });
                    }
                }
            }


            if (CropComboBox.Items.Count > 0)
            {
                CropComboBox.SelectedIndex = 0;
            }
        }


        private CropRequirementCatalog.CropRequirement?
            GetSelectedCropRequirements()
        {
            string cropName =
                GetSelectedCrop();


            // First prefer the user's saved garden crop.

            if (!string.IsNullOrWhiteSpace(
                    currentUsername))
            {
                using AppDbContext db =
                    new AppDbContext();

                GardenCrop? savedCrop =
                    db.GardenCrops
                      .AsNoTracking()
                      .Where(c =>
                          c.Username ==
                              currentUsername &&
                          c.Name ==
                              cropName)
                      .OrderByDescending(c => c.Id)
                      .FirstOrDefault();


                if (savedCrop != null &&
                    !RequirementsAreMissing(
                        savedCrop))
                {
                    return new CropRequirementCatalog.CropRequirement
                    {
                        Name =
                            savedCrop.Name,

                        Description =
                            CropRequirementCatalog.TryGet(
                                savedCrop.Name,
                                out CropRequirementCatalog.CropRequirement? builtIn)
                                ? builtIn.Description
                                : "Custom crop using your saved growing requirements.",

                        MinTemperature =
                            savedCrop.MinTemperature,

                        MaxTemperature =
                            savedCrop.MaxTemperature,

                        MinHumidity =
                            savedCrop.MinHumidity,

                        MaxHumidity =
                            savedCrop.MaxHumidity,

                        MinSoil =
                            savedCrop.MinSoil,

                        MaxSoil =
                            savedCrop.MaxSoil,

                        MinLight =
                            savedCrop.MinLight,

                        MaxLight =
                            savedCrop.MaxLight
                    };
                }
            }


            // Fall back to built-in defaults.

            if (CropRequirementCatalog.TryGet(
                    cropName,
                    out CropRequirementCatalog.CropRequirement? requirement))
            {
                return requirement;
            }


            return null;
        }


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


        // =========================================================
        // CHART INITIALIZATION
        // =========================================================

        private void InitializeCharts()
        {
            TemperatureChart.Series =
                new ISeries[]
                {
                    new LineSeries<double>
                    {
                        Name = "Temperature",
                        Values = temperatureValues,
                        Fill = null,
                        GeometrySize = 7
                    }
                };


            HumidityChart.Series =
                new ISeries[]
                {
                    new LineSeries<double>
                    {
                        Name = "Humidity",
                        Values = humidityValues,
                        Fill = null,
                        GeometrySize = 7
                    }
                };


            SoilChart.Series =
                new ISeries[]
                {
                    new LineSeries<double>
                    {
                        Name = "Soil Moisture",
                        Values = soilValues,
                        Fill = null,
                        GeometrySize = 7
                    }
                };


            LightChart.Series =
                new ISeries[]
                {
                    new LineSeries<double>
                    {
                        Name = "Light",
                        Values = lightValues,
                        Fill = null,
                        GeometrySize = 7
                    }
                };


            TemperatureChart.XAxes =
                new Axis[]
                {
                    CreateTimeAxis()
                };

            HumidityChart.XAxes =
                new Axis[]
                {
                    CreateTimeAxis()
                };

            SoilChart.XAxes =
                new Axis[]
                {
                    CreateTimeAxis()
                };

            LightChart.XAxes =
                new Axis[]
                {
                    CreateTimeAxis()
                };
        }


        private Axis CreateTimeAxis()
        {
            return new Axis
            {
                Labels =
                    chartTimeLabels.ToArray()
            };
        }


        // =========================================================
        // SETTINGS
        // =========================================================

        private void LoadSettings()
        {
            try
            {
                string filePath =
                    Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "settings.json");


                if (!File.Exists(filePath))
                    return;


                string json =
                    File.ReadAllText(filePath);


                AppSettings? settings =
                    JsonSerializer.Deserialize<AppSettings>(
                        json);


                if (settings == null)
                    return;


                connectionMode =
                    settings.ConnectionMode;

                ipAddress =
                    settings.IPAddress;

                comPort =
                    settings.COMPort;

                updateInterval =
                    settings.UpdateInterval;


                if (updateInterval <= 0)
                    updateInterval = 2000;
            }
            catch
            {
                connectionMode =
                    "Simulation";

                ipAddress =
                    "192.168.1.100";

                comPort =
                    "COM3";

                updateInterval =
                    2000;
            }
        }


        // =========================================================
        // CONNECTION
        // =========================================================

        private void StartConnection()
        {
            CloseSerialPort();


            if (connectionMode == "USB")
            {
                try
                {
                    serialPort =
                        new SerialPort(
                            comPort,
                            115200);

                    serialPort.DataReceived +=
                        SerialPort_DataReceived;

                    serialPort.Open();
                }
                catch
                {
                    connectionMode =
                        "Simulation";

                    ConnectionModeComboBox.SelectedIndex =
                        0;
                }
            }
        }


        private void CloseSerialPort()
        {
            try
            {
                if (serialPort != null)
                {
                    serialPort.DataReceived -=
                        SerialPort_DataReceived;


                    if (serialPort.IsOpen)
                        serialPort.Close();


                    serialPort.Dispose();

                    serialPort = null;
                }
            }
            catch
            {
            }
        }


        // =========================================================
        // SENSOR TIMER
        // =========================================================

        private async void SensorTimer_Tick(
            object? sender,
            EventArgs e)
        {
            if (connectionMode == "Simulation")
            {
                UpdateSimulation();
            }
            else if (connectionMode == "WiFi")
            {
                await UpdateFromWiFi();
            }
        }


        private void UpdateSimulation()
        {
            SensorData data =
                new SensorData
                {
                    Temperature =
                        random.Next(
                            22,
                            33),

                    Humidity =
                        random.Next(
                            40,
                            81),

                    Soil =
                        random.Next(
                            1000,
                            4000),

                    Light =
                        random.Next(
                            500,
                            3000)
                };


            UpdateUI(data);
        }


        private async Task UpdateFromWiFi()
        {
            try
            {
                string url =
                    $"http://{ipAddress}/data";


                string json =
                    await httpClient.GetStringAsync(
                        url);


                SensorData? data =
                    JsonSerializer.Deserialize<SensorData>(
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });


                if (data != null)
                {
                    UpdateUI(data);
                }
            }
            catch
            {
                StatusText.Text =
                    "CONNECTION ERROR";

                StatusText.Foreground =
                    new SolidColorBrush(
                        Colors.Red);

                AdviceText.Text =
                    "Unable to receive data from the selected connection.";
            }
        }


        // =========================================================
        // USB SERIAL
        // =========================================================

        private SerialDataState serialDataState =
            new SerialDataState();


        private class SerialDataState
        {
            public float Temperature { get; set; }

            public float Humidity { get; set; }

            public int Soil { get; set; }

            public int Light { get; set; }

            public bool HasTemperature { get; set; }

            public bool HasHumidity { get; set; }

            public bool HasSoil { get; set; }

            public bool HasLight { get; set; }
        }


        private void SerialPort_DataReceived(
            object sender,
            SerialDataReceivedEventArgs e)
        {
            try
            {
                string line =
                    serialPort?.ReadLine() ?? "";


                Dispatcher.Invoke(() =>
                {
                    ParseSerialData(line);
                });
            }
            catch
            {
            }
        }


        private void ParseSerialData(
            string line)
        {
            line =
                line.Trim();


            if (line.StartsWith(
                "Temperature:",
                StringComparison.OrdinalIgnoreCase))
            {
                string value =
                    line.Substring(
                        "Temperature:".Length)
                        .Trim();


                if (float.TryParse(
                    value,
                    out float temperature))
                {
                    serialDataState.Temperature =
                        temperature;

                    serialDataState.HasTemperature =
                        true;
                }
            }
            else if (line.StartsWith(
                "Humidity:",
                StringComparison.OrdinalIgnoreCase))
            {
                string value =
                    line.Substring(
                        "Humidity:".Length)
                        .Trim();


                if (float.TryParse(
                    value,
                    out float humidity))
                {
                    serialDataState.Humidity =
                        humidity;

                    serialDataState.HasHumidity =
                        true;
                }
            }
            else if (line.StartsWith(
                "Soil:",
                StringComparison.OrdinalIgnoreCase))
            {
                string value =
                    line.Substring(
                        "Soil:".Length)
                        .Trim();


                if (int.TryParse(
                    value,
                    out int soil))
                {
                    serialDataState.Soil =
                        soil;

                    serialDataState.HasSoil =
                        true;
                }
            }
            else if (line.StartsWith(
                "Light:",
                StringComparison.OrdinalIgnoreCase))
            {
                string value =
                    line.Substring(
                        "Light:".Length)
                        .Trim();


                if (int.TryParse(
                    value,
                    out int light))
                {
                    serialDataState.Light =
                        light;

                    serialDataState.HasLight =
                        true;
                }
            }


            if (serialDataState.HasTemperature &&
                serialDataState.HasHumidity &&
                serialDataState.HasSoil &&
                serialDataState.HasLight)
            {
                SensorData data =
                    new SensorData
                    {
                        Temperature =
                            serialDataState.Temperature,

                        Humidity =
                            serialDataState.Humidity,

                        Soil =
                            serialDataState.Soil,

                        Light =
                            serialDataState.Light
                    };


                UpdateUI(data);


                serialDataState =
                    new SerialDataState();
            }
        }


        // =========================================================
        // UPDATE UI
        // =========================================================

        private void UpdateUI(
            SensorData data)
        {
            latestSensorData =
                data;


            TemperatureValue.Text =
                $"{data.Temperature:F1} °C";

            HumidityValue.Text =
                $"{data.Humidity:F1} %";

            SoilValue.Text =
                data.Soil.ToString();

            LightValue.Text =
                data.Light.ToString();


            EvaluateCropConditions(
                data);


            AddMeasurementToHistory(
                data);
        }


        // =========================================================
        // PERSISTENT HISTORY
        // =========================================================

        private void LoadMeasurementHistory()
        {
            measurementHistory.Clear();


            if (string.IsNullOrWhiteSpace(
                    currentUsername))
            {
                return;
            }


            using AppDbContext db =
                new AppDbContext();

            List<MeasurementHistory> savedMeasurements =
                db.MeasurementHistory
                  .AsNoTracking()
                  .Where(m =>
                      m.Username ==
                      currentUsername)
                  .OrderByDescending(m => m.Time)
                  .Take(MaxHistoryRecords)
                  .ToList();


            foreach (
                MeasurementHistory saved
                in savedMeasurements)
            {
                measurementHistory.Add(
                    new MeasurementRecord
                    {
                        Time =
                            saved.Time,

                        Temperature =
                            saved.Temperature,

                        Humidity =
                            saved.Humidity,

                        Soil =
                            saved.Soil,

                        Light =
                            saved.Light,

                        Condition =
                            saved.Condition,

                        CropName =
                            saved.CropName
                    });
            }
        }


        private void SaveMeasurementToDatabase(
            MeasurementRecord record)
        {
            if (string.IsNullOrWhiteSpace(
                    currentUsername))
            {
                return;
            }


            try
            {
                using AppDbContext db =
                    new AppDbContext();


                MeasurementHistory history =
                    new MeasurementHistory
                    {
                        Username =
                            currentUsername,

                        CropName =
                            record.CropName,

                        Time =
                            record.Time,

                        Temperature =
                            record.Temperature,

                        Humidity =
                            record.Humidity,

                        Soil =
                            record.Soil,

                        Light =
                            record.Light,

                        Condition =
                            record.Condition
                    };


                db.MeasurementHistory.Add(
                    history);

                db.SaveChanges();


                // Keep the database limited to
                // the latest 100 records for this user.
                TrimDatabaseHistory(db);
            }
            catch
            {
                // A database failure should not stop
                // live sensor monitoring.
            }
        }


        private void TrimDatabaseHistory(
            AppDbContext db)
        {
            if (string.IsNullOrWhiteSpace(
                    currentUsername))
            {
                return;
            }


            List<int> idsToDelete =
                db.MeasurementHistory
                  .Where(m =>
                      m.Username ==
                      currentUsername)
                  .OrderByDescending(m => m.Time)
                  .Skip(MaxHistoryRecords)
                  .Select(m => m.Id)
                  .ToList();


            if (idsToDelete.Count == 0)
                return;


            List<MeasurementHistory> recordsToDelete =
                db.MeasurementHistory
                  .Where(m =>
                      idsToDelete.Contains(m.Id))
                  .ToList();


            db.MeasurementHistory.RemoveRange(
                recordsToDelete);

            db.SaveChanges();
        }


        private void AddMeasurementToHistory(
            SensorData data)
        {
            MeasurementRecord record =
                new MeasurementRecord
                {
                    Time =
                        DateTime.Now,

                    Temperature =
                        data.Temperature,

                    Humidity =
                        data.Humidity,

                    Soil =
                        data.Soil,

                    Light =
                        data.Light,

                    Condition =
                        GetCurrentCondition(data),

                    CropName =
                        GetSelectedCrop()
                };


            measurementHistory.Insert(
                0,
                record);


            if (measurementHistory.Count >
                MaxHistoryRecords)
            {
                measurementHistory.RemoveAt(
                    measurementHistory.Count - 1);
            }


            // Persist the same reading.
            SaveMeasurementToDatabase(
                record);


            UpdateHistoryUI();

            UpdateCharts();
        }


        private string GetCurrentCondition(
            SensorData data)
        {
            CropRequirementCatalog.CropRequirement?
                crop =
                    GetSelectedCropRequirements();


            if (crop == null)
            {
                return "UNKNOWN";
            }


            int problems = 0;


            if (data.Temperature <
                    crop.MinTemperature ||
                data.Temperature >
                    crop.MaxTemperature)
            {
                problems++;
            }


            if (data.Humidity <
                    crop.MinHumidity ||
                data.Humidity >
                    crop.MaxHumidity)
            {
                problems++;
            }


            if (data.Soil <
                    crop.MinSoil ||
                data.Soil >
                    crop.MaxSoil)
            {
                problems++;
            }


            if (data.Light <
                    crop.MinLight ||
                data.Light >
                    crop.MaxLight)
            {
                problems++;
            }


            if (problems == 0)
                return "GOOD";


            if (problems == 1)
                return "NEEDS ATTENTION";


            return "UNSUITABLE";
        }


        // =========================================================
        // CHARTS
        // =========================================================

        private void UpdateCharts()
        {
            temperatureValues.Clear();

            humidityValues.Clear();

            soilValues.Clear();

            lightValues.Clear();

            chartTimeLabels.Clear();


            for (
                int i =
                    measurementHistory.Count - 1;
                i >= 0;
                i--)
            {
                MeasurementRecord record =
                    measurementHistory[i];


                temperatureValues.Add(
                    record.Temperature);

                humidityValues.Add(
                    record.Humidity);

                soilValues.Add(
                    record.Soil);

                lightValues.Add(
                    record.Light);


                chartTimeLabels.Add(
                    record.Time.ToString(
                        "HH:mm:ss"));
            }


            TemperatureChart.XAxes =
                new Axis[]
                {
                    CreateTimeAxis()
                };


            HumidityChart.XAxes =
                new Axis[]
                {
                    CreateTimeAxis()
                };


            SoilChart.XAxes =
                new Axis[]
                {
                    CreateTimeAxis()
                };


            LightChart.XAxes =
                new Axis[]
                {
                    CreateTimeAxis()
                };


            if (measurementHistory.Count == 0)
            {
                ChartInfoText.Text =
                    "Charts will appear as measurements are collected.";
            }
            else
            {
                ChartInfoText.Text =
                    $"Showing the latest {measurementHistory.Count} measurement(s).";
            }
        }


        // =========================================================
        // HISTORY TABLE
        // =========================================================

        private void UpdateHistoryUI()
        {
            MeasurementHistoryItems.Items.Clear();


            if (measurementHistory.Count == 0)
            {
                HistoryInfoText.Text =
                    "No measurements recorded yet.";

                return;
            }


            HistoryInfoText.Text =
                $"{measurementHistory.Count} measurement(s) recorded. " +
                $"Keeping the latest {MaxHistoryRecords} readings.";


            foreach (
                MeasurementRecord record
                in measurementHistory)
            {
                Grid row =
                    new Grid
                    {
                        Margin =
                            new Thickness(
                                0,
                                1,
                                0,
                                0)
                    };


                row.ColumnDefinitions.Add(
                    new ColumnDefinition
                    {
                        Width =
                            new GridLength(150)
                    });


                row.ColumnDefinitions.Add(
                    new ColumnDefinition
                    {
                        Width =
                            new GridLength(120)
                    });


                row.ColumnDefinitions.Add(
                    new ColumnDefinition
                    {
                        Width =
                            new GridLength(120)
                    });


                row.ColumnDefinitions.Add(
                    new ColumnDefinition
                    {
                        Width =
                            new GridLength(120)
                    });


                row.ColumnDefinitions.Add(
                    new ColumnDefinition
                    {
                        Width =
                            new GridLength(120)
                    });


                row.ColumnDefinitions.Add(
                    new ColumnDefinition
                    {
                        Width =
                            new GridLength(
                                1,
                                GridUnitType.Star)
                    });


                AddHistoryCell(
                    row,
                    record.Time.ToString(
                        "HH:mm:ss"),
                    0);


                AddHistoryCell(
                    row,
                    $"{record.Temperature:F1} °C",
                    1);


                AddHistoryCell(
                    row,
                    $"{record.Humidity:F1} %",
                    2);


                AddHistoryCell(
                    row,
                    record.Soil.ToString(),
                    3);


                AddHistoryCell(
                    row,
                    record.Light.ToString(),
                    4);


                AddConditionCell(
                    row,
                    record.Condition,
                    5);


                MeasurementHistoryItems.Items.Add(
                    row);
            }
        }


        private void AddHistoryCell(
            Grid row,
            string text,
            int column)
        {
            Border border =
                new Border
                {
                    BorderBrush =
                        FindResource(
                            "BorderBrush")
                            as Brush,

                    BorderThickness =
                        new Thickness(
                            0,
                            0,
                            1,
                            1),

                    Padding =
                        new Thickness(
                            10,
                            8,
                            10,
                            8),

                    Background =
                        FindResource(
                            "CardBackground")
                            as Brush
                };


            TextBlock textBlock =
                new TextBlock
                {
                    Text =
                        text,

                    Foreground =
                        FindResource(
                            "AppForeground")
                            as Brush,

                    VerticalAlignment =
                        VerticalAlignment.Center
                };


            border.Child =
                textBlock;


            Grid.SetColumn(
                border,
                column);


            row.Children.Add(
                border);
        }


        private void AddConditionCell(
            Grid row,
            string condition,
            int column)
        {
            Border border =
                new Border
                {
                    BorderBrush =
                        FindResource(
                            "BorderBrush")
                            as Brush,

                    BorderThickness =
                        new Thickness(
                            0,
                            0,
                            1,
                            1),

                    Padding =
                        new Thickness(
                            10,
                            8,
                            10,
                            8),

                    Background =
                        FindResource(
                            "CardBackground")
                            as Brush
                };


            TextBlock textBlock =
                new TextBlock
                {
                    Text =
                        condition,

                    FontWeight =
                        FontWeights.SemiBold,

                    VerticalAlignment =
                        VerticalAlignment.Center
                };


            if (condition == "GOOD")
            {
                textBlock.Foreground =
                    new SolidColorBrush(
                        Colors.Green);
            }
            else if (
                condition ==
                "NEEDS ATTENTION")
            {
                textBlock.Foreground =
                    new SolidColorBrush(
                        Colors.DarkOrange);
            }
            else
            {
                textBlock.Foreground =
                    new SolidColorBrush(
                        Colors.Red);
            }


            border.Child =
                textBlock;


            Grid.SetColumn(
                border,
                column);


            row.Children.Add(
                border);
        }


        private void ClearHistoryButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            measurementHistory.Clear();


            if (!string.IsNullOrWhiteSpace(
                    currentUsername))
            {
                try
                {
                    using AppDbContext db =
                        new AppDbContext();


                    List<MeasurementHistory>
                        savedRecords =
                            db.MeasurementHistory
                              .Where(m =>
                                  m.Username ==
                                  currentUsername)
                              .ToList();


                    if (savedRecords.Count > 0)
                    {
                        db.MeasurementHistory.RemoveRange(
                            savedRecords);

                        db.SaveChanges();
                    }
                }
                catch
                {
                    // Keep the UI usable even if
                    // database deletion fails.
                }
            }


            UpdateHistoryUI();

            UpdateCharts();
        }


        // =========================================================
        // CROP CONDITION EVALUATION
        // =========================================================

        private void EvaluateCropConditions(
            SensorData data)
        {
            CropRequirementCatalog.CropRequirement?
                crop =
                    GetSelectedCropRequirements();


            if (crop == null)
            {
                TemperatureStatus.Text =
                    "No requirements";

                HumidityStatus.Text =
                    "No requirements";

                SoilStatus.Text =
                    "No requirements";

                LightStatus.Text =
                    "No requirements";

                StatusText.Text =
                    "UNKNOWN";

                StatusText.Foreground =
                    new SolidColorBrush(
                        Colors.DarkOrange);

                AdviceText.Text =
                    "Set growing requirements for this crop in My Garden.";

                return;
            }


            int problems = 0;


            string temperatureResult =
                EvaluateRange(
                    data.Temperature,
                    crop.MinTemperature,
                    crop.MaxTemperature,
                    out bool temperatureGood);


            string humidityResult =
                EvaluateRange(
                    data.Humidity,
                    crop.MinHumidity,
                    crop.MaxHumidity,
                    out bool humidityGood);


            string soilResult =
                EvaluateRange(
                    data.Soil,
                    crop.MinSoil,
                    crop.MaxSoil,
                    out bool soilGood);


            string lightResult =
                EvaluateRange(
                    data.Light,
                    crop.MinLight,
                    crop.MaxLight,
                    out bool lightGood);


            TemperatureStatus.Text =
                temperatureResult;

            HumidityStatus.Text =
                humidityResult;

            SoilStatus.Text =
                soilResult;

            LightStatus.Text =
                lightResult;


            SetStatusColor(
                TemperatureStatus,
                temperatureGood);

            SetStatusColor(
                HumidityStatus,
                humidityGood);

            SetStatusColor(
                SoilStatus,
                soilGood);

            SetStatusColor(
                LightStatus,
                lightGood);


            if (!temperatureGood)
                problems++;

            if (!humidityGood)
                problems++;

            if (!soilGood)
                problems++;

            if (!lightGood)
                problems++;


            if (problems == 0)
            {
                StatusText.Text =
                    "GOOD";

                StatusText.Foreground =
                    new SolidColorBrush(
                        Colors.Green);

                AdviceText.Text =
                    $"Current conditions are suitable for {crop.Name}.";
            }
            else if (problems == 1)
            {
                StatusText.Text =
                    "NEEDS ATTENTION";

                StatusText.Foreground =
                    new SolidColorBrush(
                        Colors.DarkOrange);

                AdviceText.Text =
                    GetCropAdvice(
                        crop,
                        data);
            }
            else
            {
                StatusText.Text =
                    "UNSUITABLE";

                StatusText.Foreground =
                    new SolidColorBrush(
                        Colors.Red);

                AdviceText.Text =
                    GetCropAdvice(
                        crop,
                        data);
            }
        }


        private string EvaluateRange(
            float value,
            float minimum,
            float maximum,
            out bool good)
        {
            if (value < minimum)
            {
                good = false;

                return
                    $"⚠ Low • preferred {minimum:0.#}–{maximum:0.#}";
            }


            if (value > maximum)
            {
                good = false;

                return
                    $"⚠ High • preferred {minimum:0.#}–{maximum:0.#}";
            }


            good = true;


            return
                $"✓ Suitable • {minimum:0.#}–{maximum:0.#}";
        }


        private string GetCropAdvice(
            CropRequirementCatalog.CropRequirement crop,
            SensorData data)
        {
            List<string> problems =
                new List<string>();


            if (data.Temperature <
                crop.MinTemperature)
            {
                problems.Add(
                    "temperature is below the preferred range");
            }
            else if (
                data.Temperature >
                crop.MaxTemperature)
            {
                problems.Add(
                    "temperature is above the preferred range");
            }


            if (data.Humidity <
                crop.MinHumidity)
            {
                problems.Add(
                    "humidity is low");
            }
            else if (
                data.Humidity >
                crop.MaxHumidity)
            {
                problems.Add(
                    "humidity is high");
            }


            if (data.Soil <
                crop.MinSoil)
            {
                problems.Add(
                    "soil moisture is low");
            }
            else if (
                data.Soil >
                crop.MaxSoil)
            {
                problems.Add(
                    "soil moisture is high");
            }


            if (data.Light <
                crop.MinLight)
            {
                problems.Add(
                    "light level is low");
            }
            else if (
                data.Light >
                crop.MaxLight)
            {
                problems.Add(
                    "light level is high");
            }


            if (problems.Count == 0)
            {
                return
                    $"Conditions for {crop.Name} are currently suitable.";
            }


            return
                $"{crop.Name}: " +
                string.Join(
                    ", ",
                    problems) +
                ".";
        }


        private void SetStatusColor(
            TextBlock textBlock,
            bool good)
        {
            textBlock.Foreground =
                good
                    ? new SolidColorBrush(
                        Colors.Green)

                    : new SolidColorBrush(
                        Colors.DarkOrange);
        }


        // =========================================================
        // CROP SELECTION
        // =========================================================

        private string GetSelectedCrop()
        {
            if (CropComboBox.SelectedItem
                is ComboBoxItem item)
            {
                return item.Content?.ToString()
                       ?? "Tomato";
            }


            return "Tomato";
        }


        private void UpdateCropInformation()
        {
            string cropName =
                GetSelectedCrop();


            if (CropRequirementCatalog.TryGet(
                    cropName,
                    out CropRequirementCatalog.CropRequirement? crop))
            {
                SelectedCropText.Text =
                    crop.Name;

                CropDescriptionText.Text =
                    crop.Description;
            }
            else
            {
                SelectedCropText.Text =
                    cropName;

                CropDescriptionText.Text =
                    "Custom crop using your saved growing requirements.";
            }


            if (latestSensorData != null)
            {
                EvaluateCropConditions(
                    latestSensorData);
            }
        }


        private void CropComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (!IsLoaded)
                return;


            UpdateCropInformation();
        }


        // =========================================================
        // CONNECTION MODE
        // =========================================================

        private void ConnectionModeComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (!IsLoaded)
                return;


            if (ConnectionModeComboBox.SelectedItem
                is ComboBoxItem item)
            {
                connectionMode =
                    item.Content?.ToString()
                    ?? "Simulation";


                ipAddress =
                    IpAddressTextBox.Text.Trim();

                comPort =
                    ComPortTextBox.Text.Trim();


                StartConnection();
            }
        }


        // =========================================================
        // PAGE UNLOADED
        // =========================================================

        private void Page_Unloaded(
            object sender,
            RoutedEventArgs e)
        {
            sensorTimer.Stop();

            CloseSerialPort();
        }
    }
}