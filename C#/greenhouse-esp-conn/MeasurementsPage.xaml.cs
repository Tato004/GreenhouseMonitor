using System;
using System.IO;
using System.IO.Ports;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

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

        private static readonly HttpClient httpClient = new HttpClient();

        private class SensorData
        {
            public float Temperature { get; set; }
            public float Humidity { get; set; }
            public int Soil { get; set; }
            public int Light { get; set; }
            public string Status { get; set; } = "GOOD";
        }

        private class AppSettings
        {
            public string Theme { get; set; } = "Light";
            public int UpdateInterval { get; set; } = 2000;
            public string ConnectionMode { get; set; } = "Simulation";
            public string IPAddress { get; set; } = "192.168.1.100";
            public string COMPort { get; set; } = "COM3";
        }

        public MeasurementsPage()
        {
            InitializeComponent();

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

            StartConnection();

            sensorTimer.Start();
        }

        private void LoadSettings()
        {
            try
            {
                string filePath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "settings.json");

                if (!File.Exists(filePath))
                    return;

                string json = File.ReadAllText(filePath);

                AppSettings? settings =
                    JsonSerializer.Deserialize<AppSettings>(json);

                if (settings == null)
                    return;

                connectionMode = settings.ConnectionMode;
                ipAddress = settings.IPAddress;
                comPort = settings.COMPort;
                updateInterval = settings.UpdateInterval;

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

        private void StartConnection()
        {
            CloseSerialPort();

            if (connectionMode == "USB")
            {
                try
                {
                    serialPort = new SerialPort(
                        comPort,
                        115200);

                    serialPort.DataReceived += SerialPort_DataReceived;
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
                    serialPort.DataReceived -= SerialPort_DataReceived;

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

        private async void SensorTimer_Tick(object? sender, EventArgs e)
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
            SensorData data = new SensorData
            {
                Temperature = random.Next(22, 33),
                Humidity = random.Next(40, 81),
                Soil = random.Next(1000, 4000),
                Light = random.Next(500, 3000)
            };

            data.Status = CalculateStatus(data);

            UpdateUI(data);
        }

        private async Task UpdateFromWiFi()
        {
            try
            {
                string url = $"http://{ipAddress}/data";

                string json = await httpClient.GetStringAsync(url);

                SensorData? data =
                    JsonSerializer.Deserialize<SensorData>(
                        json,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                if (data != null)
                {
                    data.Status = CalculateStatus(data);
                    UpdateUI(data);
                }
            }
            catch
            {
                StatusText.Text = "CONNECTION ERROR";
                StatusText.Foreground =
                    new SolidColorBrush(Colors.Red);
            }
        }

        private void SerialPort_DataReceived(
            object sender,
            SerialDataReceivedEventArgs e)
        {
            try
            {
                string line = serialPort?.ReadLine() ?? "";

                Dispatcher.Invoke(() =>
                {
                    ParseSerialData(line);
                });
            }
            catch
            {
            }
        }

        private float serialTemperature;
        private float serialHumidity;
        private int serialSoil;
        private int serialLight;

        private void ParseSerialData(string line)
        {
            line = line.Trim();

            if (line.StartsWith("Temperature:",
                    StringComparison.OrdinalIgnoreCase))
            {
                string value = line.Substring(
                    "Temperature:".Length).Trim();

                float.TryParse(value, out serialTemperature);
            }
            else if (line.StartsWith("Humidity:",
                     StringComparison.OrdinalIgnoreCase))
            {
                string value = line.Substring(
                    "Humidity:".Length).Trim();

                float.TryParse(value, out serialHumidity);
            }
            else if (line.StartsWith("Soil:",
                     StringComparison.OrdinalIgnoreCase))
            {
                string value = line.Substring(
                    "Soil:".Length).Trim();

                int.TryParse(value, out serialSoil);
            }
            else if (line.StartsWith("Light:",
                     StringComparison.OrdinalIgnoreCase))
            {
                string value = line.Substring(
                    "Light:".Length).Trim();

                int.TryParse(value, out serialLight);
            }
            else if (line.StartsWith("Plant Status:",
                     StringComparison.OrdinalIgnoreCase))
            {
                string status = line.Substring(
                    "Plant Status:".Length).Trim();

                StatusText.Text = status;
            }

            SensorData data = new SensorData
            {
                Temperature = serialTemperature,
                Humidity = serialHumidity,
                Soil = serialSoil,
                Light = serialLight
            };

            data.Status = CalculateStatus(data);

            UpdateUI(data);
        }

        private string CalculateStatus(SensorData data)
        {
            if (data.Soil < 1000 ||
                data.Temperature > 38 ||
                data.Temperature < 10 ||
                data.Humidity < 20 ||
                data.Light < 500)
            {
                return "BAD";
            }

            if (data.Soil < 2000 ||
                data.Temperature > 30 ||
                data.Humidity < 40 ||
                data.Light < 1500)
            {
                return "NORMAL";
            }

            return "GOOD";
        }

        private void UpdateUI(SensorData data)
        {
            TemperatureValue.Text =
                $"{data.Temperature:F1} °C";

            HumidityValue.Text =
                $"{data.Humidity:F1} %";

            SoilValue.Text =
                data.Soil.ToString();

            LightValue.Text =
                data.Light.ToString();

            StatusText.Text =
                data.Status;

            switch (data.Status)
            {
                case "GOOD":
                    StatusText.Foreground =
                        new SolidColorBrush(Colors.Green);
                    break;

                case "NORMAL":
                    StatusText.Foreground =
                        new SolidColorBrush(Colors.DarkOrange);
                    break;

                case "BAD":
                    StatusText.Foreground =
                        new SolidColorBrush(Colors.Red);
                    break;
            }
        }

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
                    item.Content?.ToString() ?? "Simulation";

                ipAddress =
                    IpAddressTextBox.Text.Trim();

                comPort =
                    ComPortTextBox.Text.Trim();

                StartConnection();
            }
        }

        private void Page_Unloaded(
            object sender,
            RoutedEventArgs e)
        {
            sensorTimer.Stop();
            CloseSerialPort();
        }
    }
}