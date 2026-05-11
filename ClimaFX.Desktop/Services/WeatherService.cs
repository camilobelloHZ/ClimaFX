using System.Net.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ClimaFX.Desktop.Models;

namespace ClimaFX.Desktop.Services;

public class WeatherService : IWeatherService
{
    private readonly HttpClient _httpClient;
    private readonly IApiKeyProvider _apiKeyProvider;
    private readonly ILogger<WeatherService> _logger;
    private const string BaseUrl = "https://api.openweathermap.org/data/2.5/weather";

    public WeatherService(HttpClient httpClient, IApiKeyProvider apiKeyProvider, ILogger<WeatherService> logger)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _apiKeyProvider = apiKeyProvider ?? throw new ArgumentNullException(nameof(apiKeyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<WeatherResponse?> GetWeatherByCityAsync(string city, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            _logger.LogWarning("GetWeatherByCityAsync called with empty city");
            throw new ArgumentException("City cannot be empty", nameof(city));
        }

        try
        {
            var apiKey = _apiKeyProvider.GetWeatherApiKey();
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                _logger.LogError("Weather API key not configured");
                throw new InvalidOperationException("Weather API key is not configured");
            }

            var url = $"{BaseUrl}?q={Uri.EscapeDataString(city)}&appid={apiKey}&units=metric&lang=es";
            _logger.LogInformation("Fetching weather for city: {City}", city);

            using var response = await _httpClient.GetAsync(url, cancellationToken);
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Weather API returned status code: {StatusCode}", response.StatusCode);
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return null;
                }
                response.EnsureSuccessStatusCode();
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var weatherData = JsonConvert.DeserializeObject<WeatherResponse>(content);

            _logger.LogInformation("Successfully fetched weather for city: {City}", city);
            return weatherData;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error while fetching weather for city: {City}", city);
            throw;
        }
        catch (OperationCanceledException ex)
        {
            _logger.LogWarning(ex, "Request cancelled for city: {City}", city);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while fetching weather for city: {City}", city);
            throw;
        }
    }

    public async Task<WeatherResponse?> GetWeatherByCoordinatesAsync(double latitude, double longitude, CancellationToken cancellationToken = default)
    {
        if (latitude < -90 || latitude > 90 || longitude < -180 || longitude > 180)
        {
            _logger.LogWarning("Invalid coordinates: lat={Latitude}, lon={Longitude}", latitude, longitude);
            throw new ArgumentException("Invalid latitude/longitude coordinates");
        }

        try
        {
            var apiKey = _apiKeyProvider.GetWeatherApiKey();
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                _logger.LogError("Weather API key not configured");
                throw new InvalidOperationException("Weather API key is not configured");
            }

            var url = $"{BaseUrl}?lat={latitude}&lon={longitude}&appid={apiKey}&units=metric&lang=es";
            _logger.LogInformation("Fetching weather for coordinates: lat={Latitude}, lon={Longitude}", latitude, longitude);

            using var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var weatherData = JsonConvert.DeserializeObject<WeatherResponse>(content);

            _logger.LogInformation("Successfully fetched weather for coordinates");
            return weatherData;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error while fetching weather by coordinates");
            throw;
        }
        catch (OperationCanceledException ex)
        {
            _logger.LogWarning(ex, "Request cancelled for coordinates");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while fetching weather by coordinates");
            throw;
        }
    }
}

