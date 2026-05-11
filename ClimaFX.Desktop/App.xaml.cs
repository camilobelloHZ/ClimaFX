using System.IO;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ClimaFX.Desktop.Services;
using ClimaFX.Desktop.ViewModels;
using System.Windows;

namespace ClimaFX.Desktop;

public partial class App : Application
{
    private readonly ServiceProvider _serviceProvider;

    public App()
    {
        // Agregar manejadores de excepciones globales
        AppDomain.CurrentDomain.UnhandledException += (s, e) =>
        {
            MessageBox.Show($"Error no manejado: {e.ExceptionObject}", "Error Fatal", MessageBoxButton.OK, MessageBoxImage.Error);
            Environment.Exit(1);
        };

        DispatcherUnhandledException += (s, e) =>
        {
            MessageBox.Show($"Error en dispatcher: {e.Exception.Message}\n\n{e.Exception.StackTrace}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        };

        try
        {
            var services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error durante la inicialización de servicios: {ex.Message}\n\n{ex.StackTrace}", "Error de Inicialización", MessageBoxButton.OK, MessageBoxImage.Error);
            throw;
        }
    }

    private void ConfigureServices(IServiceCollection services)
    {
        // Las claves están embebidas para que el .exe funcione solo.
        // Si existe appsettings.json junto al ejecutable, sus valores sobreescriben los predeterminados.
        var defaults = new Dictionary<string, string?>
        {
            ["ApiKeys:WeatherApiKey"]      = "ecab38b558ec26b241b10c140319ce89",
            ["ApiKeys:ExchangeRateApiKey"] = "",
            ["Logging:LogLevel:Default"]   = "Warning"
        };

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(defaults)
            .AddJsonFile(
                Path.Combine(AppContext.BaseDirectory, "appsettings.json"),
                optional: true,
                reloadOnChange: false)
            .Build();

        services.AddSingleton<IConfiguration>(configuration);
        services.AddSingleton<IApiKeyProvider, ApiKeyProvider>();
        
        services.AddHttpClient<IWeatherService, WeatherService>()
            .ConfigureHttpClient(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(30);
                client.DefaultRequestHeaders.Add("User-Agent", "ClimaFX/1.0");
            });

        services.AddHttpClient<IExchangeRateService, ExchangeRateService>()
            .ConfigureHttpClient(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(30);
                client.DefaultRequestHeaders.Add("User-Agent", "ClimaFX/1.0");
            });

        services.AddLogging(builder =>
        {
            builder.ClearProviders();
            builder.AddConsole();
        });

        services.AddSingleton<WeatherViewModel>();
        services.AddSingleton<CurrencyViewModel>();
        services.AddSingleton<MainWindowViewModel>();
        services.AddSingleton<MainWindow>();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        
        try
        {
            // GetRequiredService<MainWindow> ahora inyectará el ViewModel automáticamente
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error al iniciar la aplicación: {ex.Message}\n\n{ex.StackTrace}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            this.Shutdown(1);
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        base.OnExit(e);
        _serviceProvider?.Dispose();
    }
}

