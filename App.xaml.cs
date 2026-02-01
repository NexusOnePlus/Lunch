using System.Configuration;
using System.Data;
using System.Windows;
using Lunch.Services;

namespace Lunch;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        Logger.Log("=== APLICACIÓN INICIADA ===");
        base.OnStartup(e);
    }

    private void Application_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
    {
        Logger.LogError(e.Exception, "Unhandled UI Exception");
        MessageBox.Show($"Error fatal: {e.Exception.Message}\nRevisa debug_log.txt", "Lunch Crash", MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true; // Evita que se cierre de golpe si es posible
    }
}

