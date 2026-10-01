using System;

namespace GreenhouseMonitor.Models
{
    public class MeasurementHistory
    {
        public int Id { get; set; }

        public string Username { get; set; } = string.Empty;

        public string CropName { get; set; } = string.Empty;

        public DateTime Time { get; set; }

        public float Temperature { get; set; }

        public float Humidity { get; set; }

        public int Soil { get; set; }

        public int Light { get; set; }

        public string Condition { get; set; } = string.Empty;
    }
}

