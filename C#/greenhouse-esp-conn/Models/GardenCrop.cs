using System;
using System.ComponentModel.DataAnnotations;

namespace GreenhouseMonitor.Models
{
    public class GardenCrop
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Variety { get; set; } = string.Empty;

        public DateTime PlantingDate { get; set; }

        [Required]
        [MaxLength(50)]
        public string Stage { get; set; } = "Growing";

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Healthy";

        public int PlantCount { get; set; }

        public string ImagePath { get; set; } = string.Empty;

        // =========================
        // GROWING REQUIREMENTS
        // =========================

        public float MinTemperature { get; set; }

        public float MaxTemperature { get; set; }

        public float MinHumidity { get; set; }

        public float MaxHumidity { get; set; }

        public int MinSoil { get; set; }

        public int MaxSoil { get; set; }

        public int MinLight { get; set; }

        public int MaxLight { get; set; }
    }
}