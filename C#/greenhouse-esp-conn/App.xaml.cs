using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using GreenhouseMonitor.Data;

namespace GreenhouseMonitor
{
    public partial class App : Application
    {
        protected override void OnStartup(
            StartupEventArgs e)
        {
            base.OnStartup(e);

            DatabaseInitializer.Initialize();

            EventManager.RegisterClassHandler(
                typeof(ComboBox),
                UIElement.PreviewMouseWheelEvent,
                new MouseWheelEventHandler(
                    ComboBox_PreviewMouseWheel));
        }

        private static void ComboBox_PreviewMouseWheel(
            object sender,
            MouseWheelEventArgs e)
        {
            if (sender is ComboBox comboBox &&
                !comboBox.IsDropDownOpen)
            {
                e.Handled = true;
            }
        }
    }
}