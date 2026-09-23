using System;
using System.IO.Ports;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace GreenhouseMonitor
{
    public partial class HomePage : Page
    {
        private static readonly HttpClient client = new HttpClient();


    private Timer timer;
        private SerialPort serialPort;

        private string esp32Url = "http://192.168.1.100/data";

        private float _temp;
        private float _humidity;
        private int _soil;
        private int _light;
        private string _status = "";

        private enum ConnectionMode
        {
            Simulation,
            WiFi,
            USB
        }

        private ConnectionMode mode = ConnectionMode.Simulation;

        public HomePage()
        {
            InitializeComponent();

            // Start updating sensor data every 2 seconds.
            timer = new Timer(FetchData, null, 0, 2000);
        }


        private async void FetchData(object state)
        {
            try
            {
                SensorData data = null;


                // =========================
                // SIMULATION MODE
                // =========================
                if (mode == ConnectionMode.Simulation)
                {
                    var random = new Random();

                    data = new SensorData
                    {
                        temperature = (float)(22 + random.NextDouble() * 10),
                        humidity = (float)(40 + random.NextDouble() * 40),
                        soil = random.Next(1000, 4000),
                        light = random.Next(500, 3000)
                    };
                }


                // =========================
                // WIFI MODE
                // =========================
                else if (mode == ConnectionMode.WiFi)
                {
                    string json = await client.GetStringAsync(esp32Url);

                    data = JsonSerializer.Deserialize<SensorData>(json);
                }


                // =========================
                // USB MODE
                // =========================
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


                // =========================
                // CALCULATE PLANT STATUS
                // =========================
                if (data != null && mode != ConnectionMode.USB)
                {
                    if (data.soil < 1000 ||
                        data.temperature > 38 ||
                        data.temperature < 10 ||
                        data.humidity < 20 ||
                        data.light < 500)
                    {
                        data.status = "BAD";
                    }
                    else if (data.soil < 2000 ||
                             data.temperature > 30 ||
                             data.humidity < 40 ||
                             data.light < 1500)
                    {
                        data.status = "NORMAL";
                    }
                    else
                    {
                        data.status = "GOOD";
                    }
                }


                // =========================
                // UPDATE UI
                // =========================
                if (data != null)
                {
                    Dispatcher.Invoke(() =>
                    {
                        TemperatureValue.Text =
                            $"{data.temperature:F1} °C";

                        HumidityValue.Text =
                            $"{data.humidity:F1} %";

                        SoilValue.Text =
                            $"{data.soil}";

                        LightValue.Text =
                            $"{data.light}";

                        StatusText.Text =
                            $"🌿 {data.status}";


                        // Change status color.
                        if (data.status == "GOOD")
                        {
                            StatusText.Foreground =
                                new SolidColorBrush(Color.FromRgb(46, 125, 50));
                        }
                        else if (data.status == "NORMAL")
                        {
                            StatusText.Foreground =
                                new SolidColorBrush(Color.FromRgb(245, 124, 0));
                        }
                        else if (data.status == "BAD")
                        {
                            StatusText.Foreground =
                                new SolidColorBrush(Color.FromRgb(211, 47, 47));
                        }
                    });
                }
            }
            catch
            {
                // Ignore temporary connection errors.
            }
        }


        // =========================
        // USB SERIAL DATA
        // =========================
        private void Serial_DataReceived(
            object sender,
            SerialDataReceivedEventArgs e)
        {
            try
            {
                string line = serialPort.ReadLine().Trim();


                if (line.StartsWith("Temperature:"))
                {
                    float.TryParse(
                        line.Replace("Temperature:", "")
                            .Replace("C", "")
                            .Trim(),
                        out _temp);
                }

                else if (line.StartsWith("Humidity:"))
                {
                    float.TryParse(
                        line.Replace("Humidity:", "")
                            .Replace("%", "")
                            .Trim(),
                        out _humidity);
                }

                else if (line.StartsWith("Soil:"))
                {
                    int.TryParse(
                        line.Replace("Soil:", "")
                            .Trim(),
                        out _soil);
                }

                else if (line.StartsWith("Light:"))
                {
                    int.TryParse(
                        line.Replace("Light:", "")
                            .Trim(),
                        out _light);
                }

                else if (line.StartsWith("Plant Status:"))
                {
                    _status =
                        line.Replace("Plant Status:", "")
                            .Trim();
                }
            }
            catch
            {
                // Ignore malformed serial data.
            }
        }


        // =========================
        // WIFI CONNECTION
        // =========================
        private void ConnectWiFi_Click(
            object sender,
            RoutedEventArgs e)
        {
            string ip = IPTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(ip))
            {
                ConnectionStatus.Text = "Enter an IP address";
                ConnectionStatus.Foreground =
                    new SolidColorBrush(Color.FromRgb(211, 47, 47));

                return;
            }

            esp32Url = $"http://{ip}/data";

            mode = ConnectionMode.WiFi;

            ConnectionStatus.Text = $"WiFi: {ip}";
            ConnectionStatus.Foreground =
                new SolidColorBrush(Color.FromRgb(46, 125, 50));
        }


        // =========================
        // USB CONNECTION
        // =========================
        private void ConnectUSB_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                if (serialPort != null && serialPort.IsOpen)
                {
                    serialPort.Close();
                }


                serialPort = new SerialPort(
                    COMTextBox.Text.Trim(),
                    115200);

                serialPort.DataReceived += Serial_DataReceived;

                serialPort.Open();

                mode = ConnectionMode.USB;

                ConnectionStatus.Text =
                    $"USB: {COMTextBox.Text.Trim()}";

                ConnectionStatus.Foreground =
                    new SolidColorBrush(Color.FromRgb(46, 125, 50));
            }
            catch (Exception ex)
            {
                ConnectionStatus.Text =
                    $"Error: {ex.Message}";

                ConnectionStatus.Foreground =
                    new SolidColorBrush(Color.FromRgb(211, 47, 47));
            }
        }


        // =========================
        // SIMULATION MODE
        // =========================
        private void SimulationMode_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                if (serialPort != null && serialPort.IsOpen)
                {
                    serialPort.Close();
                }
            }
            catch
            {
                // Ignore close errors.
            }


            mode = ConnectionMode.Simulation;

            ConnectionStatus.Text = "Simulation";

            ConnectionStatus.Foreground =
                new SolidColorBrush(Color.FromRgb(46, 125, 50));
        }
    }


    // =========================
    // SENSOR DATA MODEL
    // =========================
    public class SensorData
    {
        public float temperature { get; set; }

        public float humidity { get; set; }

        public int soil { get; set; }

        public int light { get; set; }

        public string status { get; set; }
    }

}
