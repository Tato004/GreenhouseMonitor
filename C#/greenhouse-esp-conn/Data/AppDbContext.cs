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
        }


        // =========================
        // GARDEN TABLE INITIALIZATION
        // =========================

        public static void EnsureGardenTable()
        {
            using AppDbContext context =
                new AppDbContext();

            context.Database.ExecuteSqlRaw(
                """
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


            // Add new requirement columns
            // to older databases safely.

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


            context.Database.ExecuteSqlRaw(
                """
                CREATE INDEX IF NOT EXISTS IX_GardenCrops_Username
                ON GardenCrops (Username);
                """);
        }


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
            {
                connection.Open();
            }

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
                        $"ALTER TABLE GardenCrops ADD COLUMN {columnName} {definition};");
                }
            }
            finally
            {
                if (wasClosed)
                {
                    connection.Close();
                }
            }
        }
    }
}