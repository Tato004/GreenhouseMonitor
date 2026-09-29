using System;
using System.Collections.Generic;

namespace GreenhouseMonitor.Data;

public static class CropRequirementCatalog
{
    public sealed class CropRequirement
    {
        public string Name { get; init; } = "";
        public string Description { get; init; } = "";

        public float MinTemperature { get; init; }
        public float MaxTemperature { get; init; }

        public float MinHumidity { get; init; }
        public float MaxHumidity { get; init; }

        public int MinSoil { get; init; }
        public int MaxSoil { get; init; }

        public int MinLight { get; init; }
        public int MaxLight { get; init; }
    }

    private static readonly Dictionary<string, CropRequirement> requirements =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["Tomato"] = new CropRequirement
            {
                Name = "Tomato",
                Description = "Warm-season crop that prefers plenty of sunlight and consistent moisture.",
                MinTemperature = 18,
                MaxTemperature = 30,
                MinHumidity = 50,
                MaxHumidity = 70,
                MinSoil = 1000,
                MaxSoil = 2600,
                MinLight = 1500,
                MaxLight = 3000
            },

            ["Cucumber"] = new CropRequirement
            {
                Name = "Cucumber",
                Description = "Warm, moisture-loving crop that performs best with regular watering.",
                MinTemperature = 20,
                MaxTemperature = 30,
                MinHumidity = 60,
                MaxHumidity = 80,
                MinSoil = 1200,
                MaxSoil = 3000,
                MinLight = 1400,
                MaxLight = 3000
            },

            ["Bell Pepper"] = new CropRequirement
            {
                Name = "Bell Pepper",
                Description = "Warm-season crop that needs good light and moderately moist soil.",
                MinTemperature = 20,
                MaxTemperature = 30,
                MinHumidity = 50,
                MaxHumidity = 70,
                MinSoil = 1000,
                MaxSoil = 2500,
                MinLight = 1500,
                MaxLight = 3000
            },

            ["Jalapeño"] = new CropRequirement
            {
                Name = "Jalapeño",
                Description = "Warm pepper that prefers strong light and evenly moist soil.",
                MinTemperature = 20,
                MaxTemperature = 32,
                MinHumidity = 45,
                MaxHumidity = 70,
                MinSoil = 1000,
                MaxSoil = 2500,
                MinLight = 1600,
                MaxLight = 3000
            },

            ["Eggplant"] = new CropRequirement
            {
                Name = "Eggplant",
                Description = "Heat-loving crop that performs well in warm, sunny conditions.",
                MinTemperature = 22,
                MaxTemperature = 32,
                MinHumidity = 50,
                MaxHumidity = 70,
                MinSoil = 1100,
                MaxSoil = 2700,
                MinLight = 1700,
                MaxLight = 3000
            },

            ["Broccoli"] = new CropRequirement
            {
                Name = "Broccoli",
                Description = "Cool-season crop that prefers moderate temperatures and steady moisture.",
                MinTemperature = 12,
                MaxTemperature = 24,
                MinHumidity = 55,
                MaxHumidity = 75,
                MinSoil = 1200,
                MaxSoil = 2800,
                MinLight = 1000,
                MaxLight = 2600
            },

            ["Cabbage"] = new CropRequirement
            {
                Name = "Cabbage",
                Description = "Cool-season crop that prefers moist soil and moderate temperatures.",
                MinTemperature = 12,
                MaxTemperature = 24,
                MinHumidity = 55,
                MaxHumidity = 80,
                MinSoil = 1200,
                MaxSoil = 2800,
                MinLight = 900,
                MaxLight = 2500
            },

            ["Lettuce"] = new CropRequirement
            {
                Name = "Lettuce",
                Description = "Cool-season leafy crop that can suffer in excessive heat.",
                MinTemperature = 10,
                MaxTemperature = 22,
                MinHumidity = 55,
                MaxHumidity = 75,
                MinSoil = 1200,
                MaxSoil = 2800,
                MinLight = 700,
                MaxLight = 2200
            },

            ["Spinach"] = new CropRequirement
            {
                Name = "Spinach",
                Description = "Cool-loving leafy vegetable that prefers moist soil and moderate light.",
                MinTemperature = 8,
                MaxTemperature = 22,
                MinHumidity = 55,
                MaxHumidity = 75,
                MinSoil = 1300,
                MaxSoil = 3000,
                MinLight = 700,
                MaxLight = 2200
            },

            ["Carrot"] = new CropRequirement
            {
                Name = "Carrot",
                Description = "Root crop that needs loose soil and consistent moisture.",
                MinTemperature = 12,
                MaxTemperature = 24,
                MinHumidity = 50,
                MaxHumidity = 70,
                MinSoil = 1200,
                MaxSoil = 2800,
                MinLight = 1000,
                MaxLight = 2500
            },

            ["Onion"] = new CropRequirement
            {
                Name = "Onion",
                Description = "Bulb crop that prefers good sunlight and well-drained soil.",
                MinTemperature = 13,
                MaxTemperature = 27,
                MinHumidity = 45,
                MaxHumidity = 70,
                MinSoil = 1000,
                MaxSoil = 2600,
                MinLight = 1200,
                MaxLight = 2800
            },

            ["Garlic"] = new CropRequirement
            {
                Name = "Garlic",
                Description = "Cool-season bulb crop that prefers good drainage and moderate moisture.",
                MinTemperature = 10,
                MaxTemperature = 24,
                MinHumidity = 45,
                MaxHumidity = 70,
                MinSoil = 900,
                MaxSoil = 2400,
                MinLight = 1000,
                MaxLight = 2600
            },

            ["Green Bean"] = new CropRequirement
            {
                Name = "Green Bean",
                Description = "Warm-season legume that prefers sunlight and evenly moist soil.",
                MinTemperature = 18,
                MaxTemperature = 30,
                MinHumidity = 50,
                MaxHumidity = 70,
                MinSoil = 1100,
                MaxSoil = 2700,
                MinLight = 1400,
                MaxLight = 2900
            },

            ["Corn"] = new CropRequirement
            {
                Name = "Corn",
                Description = "Fast-growing warm-season crop that needs strong light and adequate water.",
                MinTemperature = 18,
                MaxTemperature = 32,
                MinHumidity = 50,
                MaxHumidity = 75,
                MinSoil = 1300,
                MaxSoil = 3000,
                MinLight = 1700,
                MaxLight = 3000
            },

            ["Pumpkin"] = new CropRequirement
            {
                Name = "Pumpkin",
                Description = "Warm-season crop requiring plenty of sunlight and consistent moisture.",
                MinTemperature = 18,
                MaxTemperature = 30,
                MinHumidity = 50,
                MaxHumidity = 75,
                MinSoil = 1300,
                MaxSoil = 3000,
                MinLight = 1500,
                MaxLight = 3000
            },

            ["Radish"] = new CropRequirement
            {
                Name = "Radish",
                Description = "Fast-growing cool-season root crop that prefers moderate temperatures.",
                MinTemperature = 10,
                MaxTemperature = 22,
                MinHumidity = 50,
                MaxHumidity = 70,
                MinSoil = 1100,
                MaxSoil = 2700,
                MinLight = 900,
                MaxLight = 2400
            }
        };

    public static IReadOnlyCollection<CropRequirement> All =>
        requirements.Values;

    public static bool TryGet(
        string name,
        out CropRequirement? requirement)
    {
        return requirements.TryGetValue(
            name,
            out requirement);
    }
}