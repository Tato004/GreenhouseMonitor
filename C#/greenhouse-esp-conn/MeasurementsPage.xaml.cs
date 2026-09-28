using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.IO.Ports;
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
        private readonly Random random = new Random();

        private SerialPort? serialPort;
        private string connectionMode = "Simulation";

        private string ipAddress = "192.168.1.100";
        private string comPort = "COM3";

        private int updateInterval = 2000;

        private static readonly HttpClient httpClient =
            new HttpClient();

        private SensorData? latestSensorData;

        private readonly List<MeasurementRecord> measurementHistory =
            new List<MeasurementRecord>();

        private const int MaxHistoryRecords = 100;


        // =========================================================
        // CHART DATA
        // =========================================================

        private readonly ObservableCollection<double> temperatureValues =
            new ObservableCollection<double>();

        private readonly ObservableCollection<double> humidityValues =
            new ObservableCollection<double>();

        private readonly ObservableCollection<double> soilValues =
            new ObservableCollection<double>();

        private readonly ObservableCollection<double> lightValues =
            new ObservableCollection<double>();

        private readonly List<string> chartTimeLabels =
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
            public string Status { get; set; } = "GOOD";
        }


        private class MeasurementRecord
        {
            public DateTime Time { get; set; }

            public float Temperature { get; set; }

            public float Humidity { get; set; }

            public int Soil { get; set; }

            public int Light { get; set; }

            public string Condition { get; set; } = "GOOD";
        }


        private class AppSettings
        {
            public string Theme { get; set; } = "Light";
            public int UpdateInterval { get; set; } = 2000;
            public string ConnectionMode { get; set; } = "Simulation";
            public string IPAddress { get; set; } = "192.168.1.100";
            public string COMPort { get; set; } = "COM3";
        }


        // =========================================================
        // CROP PROFILE
        // =========================================================

        private class CropProfile
        {
            public string Name { get; }
            public string Description { get; }

            public float MinTemperature { get; }
            public float MaxTemperature { get; }

            public float MinHumidity { get; }
            public float MaxHumidity { get; }

            public int MinSoil { get; }
            public int MaxSoil { get; }

            public int MinLight { get; }
            public int MaxLight { get; }


            public CropProfile(
                string name,
                string description,
                float minTemperature,
                float maxTemperature,
                float minHumidity,
                float maxHumidity,
                int minSoil,
                int maxSoil,
                int minLight,
                int maxLight)
            {
                Name = name;
                Description = description;

                MinTemperature = minTemperature;
                MaxTemperature = maxTemperature;

                MinHumidity = minHumidity;
                MaxHumidity = maxHumidity;

                MinSoil = minSoil;
                MaxSoil = maxSoil;

                MinLight = minLight;
                MaxLight = maxLight;
            }
        }


        private readonly Dictionary<string, CropProfile> cropProfiles =
            new Dictionary<string, CropProfile>
            {
                ["Tomato"] = new CropProfile(
                    "Tomato",
                    "Warm-season crop that prefers plenty of sunlight and consistent moisture.",
                    18, 30,
                    50, 70,
                    1000, 2600,
                    1500, 3000),

                ["Cucumber"] = new CropProfile(
                    "Cucumber",
                    "Warm, moisture-loving crop that performs best with regular watering.",
                    20, 30,
                    60, 80,
                    1200, 3000,
                    1400, 3000),

                ["Bell Pepper"] = new CropProfile(
                    "Bell Pepper",
                    "Warm-season crop that needs good light and moderately moist soil.",
                    20, 30,
                    50, 70,
                    1000, 2500,
                    1500, 3000),

                ["Jalapeño"] = new CropProfile(
                    "Jalapeño",
                    "Warm pepper that prefers strong light and evenly moist soil.",
                    20, 32,
                    45, 70,
                    1000, 2500,
                    1600, 3000),

                ["Eggplant"] = new CropProfile(
                    "Eggplant",
                    "Heat-loving crop that performs well in warm, sunny conditions.",
                    22, 32,
                    50, 70,
                    1100, 2700,
                    1700, 3000),

                ["Broccoli"] = new CropProfile(
                    "Broccoli",
                    "Cool-season crop that prefers moderate temperatures and steady moisture.",
                    12, 24,
                    55, 75,
                    1200, 2800,
                    1000, 2600),

                ["Cabbage"] = new CropProfile(
                    "Cabbage",
                    "Cool-season crop that prefers moist soil and moderate temperatures.",
                    12, 24,
                    55, 80,
                    1200, 2800,
                    900, 2500),

                ["Lettuce"] = new CropProfile(
                    "Lettuce",
                    "Cool-season leafy crop that can suffer in excessive heat.",
                    10, 22,
                    55, 75,
                    1200, 2800,
                    700, 2200),

                ["Spinach"] = new CropProfile(
                    "Spinach",
                    "Cool-loving leafy vegetable that prefers moist soil and moderate light.",
                    8, 22,
                    55, 75,
                    1300, 3000,
                    700, 2200),

                ["Carrot"] = new CropProfile(
                    "Carrot",
                    "Root crop that needs loose soil and consistent moisture.",
                    12, 24,
                    50, 70,
                    1200, 2800,
                    1000, 2500),

                ["Onion"] = new CropProfile(
                    "Onion",
                    "Bulb crop that prefers good sunlight and well-drained soil.",
                    13, 27,
                    45, 70,
                    1000, 2600,
                    1200, 2800),

                ["Garlic"] = new CropProfile(
                    "Garlic",
                    "Cool-season bulb crop that prefers good drainage and moderate moisture.",
                    10, 24,
                    45, 70,
                    900, 2400,
                    1000, 2600),

                ["Green Bean"] = new CropProfile(
                    "Green Bean",
                    "Warm-season legume that prefers sunlight and evenly moist soil.",
                    18, 30,
                    50, 70,
                    1100, 2700,
                    1400, 2900),

                ["Corn"] = new CropProfile(
                    "Corn",
                    "Fast-growing warm-season crop that needs strong light and adequate water.",
                    18, 32,
                    50, 75,
                    1300, 3000,
                    1700, 3000),

                ["Pumpkin"] = new CropProfile(
                    "Pumpkin",
                    "Warm-season crop requiring plenty of sunlight and consistent moisture.",
                    18, 30,
                    50, 75,
                    1300, 3000,
                    1500, 3000),

                ["Radish"] = new CropProfile(
                    "Radish",
                    "Fast-growing cool-season root crop that prefers moderate temperatures.",
                    10, 22,
                    50, 70,
                    1100, 2700,
                    900, 2400)
            };


        // =========================================================
        // CONSTRUCTOR
        // =========================================================

        public MeasurementsPage()
        {
            InitializeComponent();

            InitializeCharts();

            LoadSettings();

            sensorTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(updateInterval)
            };

            sensorTimer.Tick += SensorTimer_Tick;


            ConnectionModeComboBox.SelectedIndex =
                connectionMode switch
                {
                    "WiFi" => 1,
                    "USB" => 2,
                    _ => 0

                };


            IpAddressTextBox.Text = ipAddress;
            ComPortTextBox.Text = comPort;


            CropComboBox.SelectedIndex = 0;

            UpdateCropInformation();

            UpdateHistoryUI();

            StartConnection();

            sensorTimer.Start();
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
                Labels = chartTimeLabels.ToArray()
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
                connectionMode = "Simulation";
                ipAddress = "192.168.1.100";
                comPort = "COM3";
                updateInterval = 2000;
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
                    connectionMode = "Simulation";

                    ConnectionModeComboBox.SelectedIndex = 0;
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
                        random.Next(22, 33),

                    Humidity =
                        random.Next(40, 81),

                    Soil =
                        random.Next(1000, 4000),

                    Light =
                        random.Next(500, 3000)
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
                    await httpClient.GetStringAsync(url);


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
                    new SolidColorBrush(Colors.Red);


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


        private void ParseSerialData(string line)
        {
            line = line.Trim();


            if (line.StartsWith(
                "Temperature:",
                StringComparison.OrdinalIgnoreCase))
            {
                string value =
                    line.Substring(
                        "Temperature:".Length).Trim();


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
                        "Humidity:".Length).Trim();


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
                        "Soil:".Length).Trim();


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
                        "Light:".Length).Trim();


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

        private void UpdateUI(SensorData data)
        {
            latestSensorData = data;


            TemperatureValue.Text =
                $"{data.Temperature:F1} °C";


            HumidityValue.Text =
                $"{data.Humidity:F1} %";


            SoilValue.Text =
                data.Soil.ToString();


            LightValue.Text =
                data.Light.ToString();


            EvaluateCropConditions(data);

            AddMeasurementToHistory(data);
        }


        // =========================================================
        // MEASUREMENT HISTORY
        // =========================================================

        private void AddMeasurementToHistory(
            SensorData data)
        {
            MeasurementRecord record =
                new MeasurementRecord
                {
                    Time = DateTime.Now,

                    Temperature =
                        data.Temperature,

                    Humidity =
                        data.Humidity,

                    Soil =
                        data.Soil,

                    Light =
                        data.Light,

                    Condition =
                        GetCurrentCondition(data)
                };


            measurementHistory.Insert(0, record);


            if (measurementHistory.Count >
                MaxHistoryRecords)
            {
                measurementHistory.RemoveAt(
                    measurementHistory.Count - 1);
            }


            UpdateHistoryUI();

            UpdateCharts();
        }


        private string GetCurrentCondition(
            SensorData data)
        {
            string cropName =
                GetSelectedCrop();


            if (!cropProfiles.TryGetValue(
                cropName,
                out CropProfile? crop))
            {
                return "UNKNOWN";
            }


            int problems = 0;


            if (data.Temperature < crop.MinTemperature ||
                data.Temperature > crop.MaxTemperature)
            {
                problems++;
            }


            if (data.Humidity < crop.MinHumidity ||
                data.Humidity > crop.MaxHumidity)
            {
                problems++;
            }


            if (data.Soil < crop.MinSoil ||
                data.Soil > crop.MaxSoil)
            {
                problems++;
            }


            if (data.Light < crop.MinLight ||
                data.Light > crop.MaxLight)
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
        // UPDATE CHARTS
        // =========================================================

        private void UpdateCharts()
        {
            temperatureValues.Clear();
            humidityValues.Clear();
            soilValues.Clear();
            lightValues.Clear();

            chartTimeLabels.Clear();


            // History is newest first.
            // Charts should display oldest -> newest.

            for (int i =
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
                    record.Time.ToString("HH:mm:ss"));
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


            foreach (MeasurementRecord record
                     in measurementHistory)
            {
                Grid row =
                    new Grid
                    {
                        Margin =
                            new Thickness(0, 1, 0, 0)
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
                    record.Time.ToString("HH:mm:ss"),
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


                MeasurementHistoryItems.Items.Add(row);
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
                            "BorderBrush") as Brush,

                    BorderThickness =
                        new Thickness(
                            0, 0, 1, 1),

                    Padding =
                        new Thickness(
                            10, 8, 10, 8),

                    Background =
                        FindResource(
                            "CardBackground") as Brush
                };


            TextBlock textBlock =
                new TextBlock
                {
                    Text = text,

                    Foreground =
                        FindResource(
                            "AppForeground") as Brush,

                    VerticalAlignment =
                        VerticalAlignment.Center
                };


            border.Child = textBlock;


            Grid.SetColumn(
                border,
                column);


            row.Children.Add(border);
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
                            "BorderBrush") as Brush,

                    BorderThickness =
                        new Thickness(
                            0, 0, 1, 1),

                    Padding =
                        new Thickness(
                            10, 8, 10, 8),

                    Background =
                        FindResource(
                            "CardBackground") as Brush
                };


            TextBlock textBlock =
                new TextBlock
                {
                    Text = condition,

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
            else if (condition ==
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


            border.Child = textBlock;


            Grid.SetColumn(
                border,
                column);


            row.Children.Add(border);
        }


        private void ClearHistoryButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            measurementHistory.Clear();

            UpdateHistoryUI();

            UpdateCharts();
        }


        // =========================================================
        // CROP CONDITION EVALUATION
        // =========================================================

        private void EvaluateCropConditions(
            SensorData data)
        {
            string cropName =
                GetSelectedCrop();


            if (!cropProfiles.TryGetValue(
                cropName,
                out CropProfile? crop))
            {
                return;
            }


            int problems = 0;


            string temperatureResult =
                EvaluateRange(
                    data.Temperature,
                    crop.MinTemperature,
                    crop.MaxTemperature,
                    "Temperature",
                    out bool temperatureGood);


            string humidityResult =
                EvaluateRange(
                    data.Humidity,
                    crop.MinHumidity,
                    crop.MaxHumidity,
                    "Humidity",
                    out bool humidityGood);


            string soilResult =
                EvaluateRange(
                    data.Soil,
                    crop.MinSoil,
                    crop.MaxSoil,
                    "Soil moisture",
                    out bool soilGood);


            string lightResult =
                EvaluateRange(
                    data.Light,
                    crop.MinLight,
                    crop.MaxLight,
                    "Light",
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
            string name,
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
            CropProfile crop,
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
            else if (data.Temperature >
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
            else if (data.Humidity >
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
            else if (data.Soil >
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
            else if (data.Light >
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
                string.Join(", ", problems) +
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


            if (cropProfiles.TryGetValue(
                cropName,
                out CropProfile? crop))
            {
                SelectedCropText.Text =
                    crop.Name;


                CropDescriptionText.Text =
                    crop.Description;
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