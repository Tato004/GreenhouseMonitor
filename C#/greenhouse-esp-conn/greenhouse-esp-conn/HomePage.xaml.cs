using System;
using System.IO.Ports;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Windows.Controls;

namespace GreenhouseMonitor
{
    public partial class HomePage : Page
    {
        private static readonly HttpClient client = new HttpClient();
        private Timer timer;
        private SerialPort serialPort;

        private string esp32Url = "http://192.168.1.100/data";
        private float _temp, _humidity;
        private int _soil, _light;
        private string _status = "";

        private enum ConnectionMode { Simulation, WiFi, USB }
        private ConnectionMode mode = ConnectionMode.Simulation;

        public HomePage()
        {
            InitializeComponent();
            timer = new Timer(FetchData, null, 0, 2000);
        }

        private async void FetchData(object state)
        {
            try
            {
                SensorData data = null;

                if (mode == ConnectionMode.Simulation)
                {
                    var random = new Random();
                    data = new SensorData
                    {
                        temperature = (float)(22 + random.NextDouble() * 10),
                        humidity = (float)(40 + random.NextDouble() * 40),
                        soil = random.Next(1000, 4000),
                        light = random.Next(500, 3000),
                    };
                }
                else if (mode == ConnectionMode.WiFi)
                {
                    string json = await client.GetStringAsync(esp32Url);
                    data = JsonSerializer.Deserialize<SensorData>(json);
                }
                else if (mode == ConnectionMode.USB)
                {
                    data = new SensorData
                    {
                        temperature = _temp,
                        humidity = _humidity,
                        soil = _soil,
                        light = _light,
                        status = _status
                    };
                }

                if (data != null && mode != ConnectionMode.USB)
                {
                    if (data.soil < 1000 || data.temperature > 38 || data.temperature < 10 || data.humidity < 20 || data.light < 500)
                        data.status = "BAD";
                    else if (data.soil < 2000 || data.temperature > 30 || data.humidity < 40 || data.light < 1500)
                        data.status = "NORMAL";
                    else
                        data.status = "GOOD";
                }

                if (data != null)
                {
                    Dispatcher.Invoke(() =>
                    {
                        TemperatureText.Text = $"Temperature: {data.temperature:F1} °C";
                        HumidityText.Text = $"Humidity: {data.humidity:F1} %";
                        SoilText.Text = $"Soil: {data.soil}";
                        LightText.Text = $"Light: {data.light}";
                        StatusText.Text = $"🌿 Plant Status: {data.status}";
                    });
                }
            }
            catch { }
        }

        private void Serial_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string line = serialPort.ReadLine().Trim();
            if (line.StartsWith("Temperature:")) float.TryParse(line.Replace("Temperature:", "").Replace("C", "").Trim(), out _temp);
            else if (line.StartsWith("Humidity:")) float.TryParse(line.Replace("Humidity:", "").Replace("%", "").Trim(), out _humidity);
            else if (line.StartsWith("Soil:")) int.TryParse(line.Replace("Soil:", "").Trim(), out _soil);
            else if (line.StartsWith("Light:")) int.TryParse(line.Replace("Light:", "").Trim(), out _light);
            else if (line.StartsWith("Plant Status:")) _status = line.Replace("Plant Status:", "").Trim();
        }

        private void ConnectWiFi_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            esp32Url = $"http://{IPTextBox.Text}/data";
            mode = ConnectionMode.WiFi;
            ConnectionStatus.Text = $"WiFi: {IPTextBox.Text}";
        }

        private void ConnectUSB_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            try
            {
                if (serialPort != null && serialPort.IsOpen)
                    serialPort.Close();

                serialPort = new SerialPort(COMTextBox.Text, 115200);
                serialPort.DataReceived += Serial_DataReceived;
                serialPort.Open();
                mode = ConnectionMode.USB;
                ConnectionStatus.Text = $"USB: {COMTextBox.Text}";
            }
            catch (Exception ex)
            {
                ConnectionStatus.Text = $"Error: {ex.Message}";
            }
        }

        private void SimulationMode_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            if (serialPort != null && serialPort.IsOpen)
                serialPort.Close();
            mode = ConnectionMode.Simulation;
            ConnectionStatus.Text = "Simulation";
        }
    }

    public class SensorData
    {
        public float temperature { get; set; }
        public float humidity { get; set; }
        public int soil { get; set; }
        public int light { get; set; }
        public string status { get; set; }
    }
}