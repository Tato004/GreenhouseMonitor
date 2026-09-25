using GreenhouseMonitor.Data;

namespace GreenhouseMonitor.Data
{
    public static class DatabaseInitializer
    {
        public static void Initialize()
        {
            using AppDbContext db = new AppDbContext();

            // Create the SQLite database and tables
            // if they do not already exist.
            db.Database.EnsureCreated();
        }
    }
}