using GreenhouseMonitor.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Data.Common;
using System.IO;

namespace GreenhouseMonitor.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        public DbSet<GardenCrop> GardenCrops { get; set; }

        public DbSet<MeasurementHistory> MeasurementHistory { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            string databasePath =
                Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "GreenhouseMonitor.db");

            optionsBuilder.UseSqlite(
                $"Data Source={databasePath}");
        }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<GardenCrop>()
                .ToTable("GardenCrops");

            modelBuilder.Entity<GardenCrop>()
                .HasIndex(c => c.Username);

            modelBuilder.Entity<MeasurementHistory>()
                .ToTable("MeasurementHistory");

            modelBuilder.Entity<MeasurementHistory>()
                .HasIndex(m => m.Username);

            modelBuilder.Entity<MeasurementHistory>()
                .HasIndex(m => m.Time);
        }

        public static void EnsureGardenTable()
        {
            using AppDbContext context = new AppDbContext();

            // =========================================================
            // GARDEN CROPS
            // =========================================================

            context.Database.ExecuteSqlRaw("""
                CREATE TABLE IF NOT EXISTS GardenCrops
                (
                    Id INTEGER NOT NULL
                        CONSTRAINT PK_GardenCrops
                        PRIMARY KEY AUTOINCREMENT,

                    Username TEXT NOT NULL,

                    Name TEXT NOT NULL,

                    Variety TEXT NOT NULL,

                    PlantingDate TEXT NOT NULL,

                    Stage TEXT NOT NULL,

                    Status TEXT NOT NULL,

                    PlantCount INTEGER NOT NULL,

                    ImagePath TEXT NOT NULL
                );
                """);

            EnsureColumn(
                context,
                "MinTemperature",
                "REAL NOT NULL DEFAULT 0");

            EnsureColumn(
                context,
                "MaxTemperature",
                "REAL NOT NULL DEFAULT 0");

            EnsureColumn(
                context,
                "MinHumidity",
                "REAL NOT NULL DEFAULT 0");

            EnsureColumn(
                context,
                "MaxHumidity",
                "REAL NOT NULL DEFAULT 0");

            EnsureColumn(
                context,
                "MinSoil",
                "INTEGER NOT NULL DEFAULT 0");

            EnsureColumn(
                context,
                "MaxSoil",
                "INTEGER NOT NULL DEFAULT 0");

            EnsureColumn(
                context,
                "MinLight",
                "INTEGER NOT NULL DEFAULT 0");

            EnsureColumn(
                context,
                "MaxLight",
                "INTEGER NOT NULL DEFAULT 0");

            context.Database.ExecuteSqlRaw("""
                CREATE INDEX IF NOT EXISTS IX_GardenCrops_Username
                ON GardenCrops (Username);
                """);


            // =========================================================
            // MEASUREMENT HISTORY
            // =========================================================

            context.Database.ExecuteSqlRaw("""
                CREATE TABLE IF NOT EXISTS MeasurementHistory
                (
                    Id INTEGER NOT NULL
                        CONSTRAINT PK_MeasurementHistory
                        PRIMARY KEY AUTOINCREMENT,

                    Username TEXT NOT NULL,

                    CropName TEXT NOT NULL,

                    Time TEXT NOT NULL,

                    Temperature REAL NOT NULL,

                    Humidity REAL NOT NULL,

                    Soil INTEGER NOT NULL,

                    Light INTEGER NOT NULL,

                    Condition TEXT NOT NULL DEFAULT ''
                );
                """);

            // Add Condition to an existing MeasurementHistory table
            // created before the Condition property existed.
            EnsureMeasurementHistoryColumn(
                context,
                "Condition",
                "TEXT NOT NULL DEFAULT ''");

            context.Database.ExecuteSqlRaw("""
                CREATE INDEX IF NOT EXISTS IX_MeasurementHistory_Username
                ON MeasurementHistory (Username);
                """);

            context.Database.ExecuteSqlRaw("""
                CREATE INDEX IF NOT EXISTS IX_MeasurementHistory_Time
                ON MeasurementHistory (Time);
                """);
        }

        // =============================================================
        // GARDEN CROP COLUMN MIGRATION
        // =============================================================

        private static void EnsureColumn(
            AppDbContext context,
            string columnName,
            string definition)
        {
            DbConnection connection =
                context.Database.GetDbConnection();

            bool wasClosed =
                connection.State != ConnectionState.Open;

            if (wasClosed)
                connection.Open();

            try
            {
                using DbCommand command =
                    connection.CreateCommand();

                command.CommandText =
                    "PRAGMA table_info(GardenCrops);";

                using DbDataReader reader =
                    command.ExecuteReader();

                bool exists = false;

                while (reader.Read())
                {
                    string existingName =
                        reader.GetString(1);

                    if (string.Equals(
                        existingName,
                        columnName,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        exists = true;
                        break;
                    }
                }

                reader.Close();

                if (!exists)
                {
                    context.Database.ExecuteSqlRaw(
                        $"ALTER TABLE GardenCrops " +
                        $"ADD COLUMN {columnName} {definition};");
                }
            }
            finally
            {
                if (wasClosed)
                    connection.Close();
            }
        }

        // =============================================================
        // MEASUREMENT HISTORY COLUMN MIGRATION
        // =============================================================

        private static void EnsureMeasurementHistoryColumn(
            AppDbContext context,
            string columnName,
            string definition)
        {
            DbConnection connection =
                context.Database.GetDbConnection();

            bool wasClosed =
                connection.State != ConnectionState.Open;

            if (wasClosed)
                connection.Open();

            try
            {
                using DbCommand command =
                    connection.CreateCommand();

                command.CommandText =
                    "PRAGMA table_info(MeasurementHistory);";

                using DbDataReader reader =
                    command.ExecuteReader();

                bool exists = false;

                while (reader.Read())
                {
                    string existingName =
                        reader.GetString(1);

                    if (string.Equals(
                        existingName,
                        columnName,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        exists = true;
                        break;
                    }
                }

                reader.Close();

                if (!exists)
                {
                    context.Database.ExecuteSqlRaw(
                        $"ALTER TABLE MeasurementHistory " +
                        $"ADD COLUMN {columnName} {definition};");
                }
            }
            finally
            {
                if (wasClosed)
                    connection.Close();
            }
        }
    }
}

