using GreenhouseMonitor.Models;
using Microsoft.EntityFrameworkCore;
using System;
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
            // USER

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();


            // GARDEN CROP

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

            context.Database.ExecuteSqlRaw(
                """
                CREATE INDEX IF NOT EXISTS IX_GardenCrops_Username
                ON GardenCrops (Username);
                """);
        }
    }
}

