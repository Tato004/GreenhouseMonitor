using System.Windows;
using GreenhouseMonitor.Data;

namespace GreenhouseMonitor
{
    public partial class App : Application
    {
        protected override void OnStartup(
            StartupEventArgs e)
        {
            base.OnStartup(e);

            // Create the SQLite database
            // and migrate existing users.json accounts.
            DatabaseInitializer.Initialize();
        }
    }
}