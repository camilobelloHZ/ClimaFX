using System.Net.Http;
using Microsoft.Extensions.Logging;
using ClimaFX.Desktop.Models;
using ClimaFX.Desktop.Services;

namespace ClimaFX.Desktop.ViewModels;

public class WeatherViewModel : ViewModelBase
{
    private readonly IWeatherService _weatherService;
    private readonly ILogger<WeatherViewModel> _logger;

    // ── Inputs ──────────────────────────────────────────────────────────
    private string _searchCity = string.Empty;
    public string SearchCity
    {
        get => _searchCity;
        set => SetProperty(ref _searchCity, value);
    }

    // ── Estado ──────────────────────────────────────────────────────────
    private bool _isLoading;
    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    private string _statusMessage = "Ingresa una ciudad y presiona Buscar";
    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    // ── Datos de display ─────────────────────────────────────────────────
    private string _weatherCity = string.Empty;
    public string WeatherCity
    {
        get => _weatherCity;
        set => SetProperty(ref _weatherCity, value);
    }

    private string _weatherCondition = string.Empty;
    public string WeatherCondition
    {
        get => _weatherCondition;
        set => SetProperty(ref _weatherCondition, value);
    }

    private string _weatherTemperature = string.Empty;
    public string WeatherTemperature
    {
        get => _weatherTemperature;
        set => SetProperty(ref _weatherTemperature, value);
    }

    private string _weatherFeelsLike = string.Empty;
    public string WeatherFeelsLike
    {
        get => _weatherFeelsLike;
        set => SetProperty(ref _weatherFeelsLike, value);
    }

    private string _weatherHumidity = string.Empty;
    public string WeatherHumidity
    {
        get => _weatherHumidity;
        set => SetProperty(ref _weatherHumidity, value);
    }

    private string _weatherWind = string.Empty;
    public string WeatherWind
    {
        get => _weatherWind;
        set => SetProperty(ref _weatherWind, value);
    }

    private string _weatherPressure = string.Empty;
    public string WeatherPressure
    {
        get => _weatherPressure;
        set => SetProperty(ref _weatherPressure, value);
    }

    private string _weatherTempMin = string.Empty;
    public string WeatherTempMin
    {
        get => _weatherTempMin;
        set => SetProperty(ref _weatherTempMin, value);
    }

    private string _weatherTempMax = string.Empty;
    public string WeatherTempMax
    {
        get => _weatherTempMax;
        set => SetProperty(ref _weatherTempMax, value);
    }

    private string _weatherIconUrl = string.Empty;
    public string WeatherIconUrl
    {
        get => _weatherIconUrl;
        set => SetProperty(ref _weatherIconUrl, value);
    }

    // ── Comandos ─────────────────────────────────────────────────────────
    public AsyncRelayCommand SearchWeatherCommand { get; }

    public WeatherViewModel(IWeatherService weatherService, ILogger<WeatherViewModel> logger)
    {
        _weatherService = weatherService ?? throw new ArgumentNullException(nameof(weatherService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        SearchWeatherCommand = new AsyncRelayCommand(SearchWeatherAsync);
    }

    private async Task SearchWeatherAsync(object? parameter)
    {
        if (string.IsNullOrWhiteSpace(SearchCity))
        {
            StatusMessage = "Por favor, ingresa el nombre de una ciudad";
            return;
        }

        try
        {
            IsLoading = true;
            WeatherCity = string.Empty;
            StatusMessage = $"Buscando clima para {SearchCity}...";
            _logger.LogInformation("Buscando clima para: {City}", SearchCity);

            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            var result = await _weatherService.GetWeatherByCityAsync(SearchCity, cts.Token);

            if (result == null)
            {
                StatusMessage = $"Ciudad '{SearchCity}' no encontrada. Verifica el nombre e intenta de nuevo.";
                return;
            }

            UpdateWeatherDisplay(result);
            StatusMessage = $"✓ Clima cargado para {result.Name}";
            _logger.LogInformation("Clima cargado para: {City}", result.Name);
        }
        catch (OperationCanceledException)
        {
            StatusMessage = "La solicitud tardó demasiado. Verifica tu conexión.";
            _logger.LogWarning("Búsqueda de clima agotó el tiempo de espera");
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = $"Error de red: {ex.Message}";
            _logger.LogError(ex, "Error de red al obtener clima");
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error inesperado: {ex.Message}";
            _logger.LogError(ex, "Error inesperado al obtener clima");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void UpdateWeatherDisplay(WeatherResponse weather)
    {
        WeatherCity = $"{weather.Name}{(weather.SystemInfo?.Country is { } c ? $", {c}" : "")}";
        WeatherCondition = TranslateCondition(weather.Weather?.FirstOrDefault()?.Description ?? "");
        WeatherTemperature = $"{weather.MainData?.Temperature:F0}°C";
        WeatherFeelsLike = $"Sensación {weather.MainData?.FeelsLike:F0}°C";
        WeatherHumidity = $"Humedad {weather.MainData?.Humidity}%";
        WeatherWind = $"Viento {weather.Wind?.Speed:F1} m/s";
        WeatherPressure = $"{weather.MainData?.Pressure} hPa";
        WeatherTempMin = $"{weather.MainData?.TemperatureMin:F0}°C";
        WeatherTempMax = $"{weather.MainData?.TemperatureMax:F0}°C";
        WeatherIconUrl = weather.Weather?.FirstOrDefault()?.Icon is { } icon
            ? $"https://openweathermap.org/img/wn/{icon}@2x.png"
            : string.Empty;
    }

    private static string TranslateCondition(string description) => description switch
    {
        "clear sky"            => "Cielo despejado",
        "few clouds"           => "Pocas nubes",
        "scattered clouds"     => "Nubes dispersas",
        "broken clouds"        => "Nublado",
        "overcast clouds"      => "Muy nublado",
        "light rain"           => "Lluvia ligera",
        "moderate rain"        => "Lluvia moderada",
        "heavy intensity rain" => "Lluvia intensa",
        "very heavy rain"      => "Lluvia muy intensa",
        "extreme rain"         => "Lluvia extrema",
        "freezing rain"        => "Lluvia helada",
        "light shower rain"    => "Llovizna ligera",
        "shower rain"          => "Lluvia con chubascos",
        "thunderstorm"         => "Tormenta eléctrica",
        "light thunderstorm"   => "Tormenta ligera",
        "heavy thunderstorm"   => "Tormenta intensa",
        "snow"                 => "Nieve",
        "light snow"           => "Nieve ligera",
        "heavy snow"           => "Nevada intensa",
        "sleet"                => "Aguanieve",
        "mist"                 => "Neblina",
        "smoke"                => "Humo",
        "haze"                 => "Calima",
        "sand"                 => "Arena",
        "dust"                 => "Polvo",
        "fog"                  => "Niebla",
        "tornado"              => "Tornado",
        _ when !string.IsNullOrEmpty(description)
            => char.ToUpper(description[0]) + description[1..],
        _ => "Sin información"
    };
}

