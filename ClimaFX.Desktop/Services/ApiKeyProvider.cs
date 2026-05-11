using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ClimaFX.Desktop.Services;

public class ApiKeyProvider : IApiKeyProvider
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<ApiKeyProvider> _logger;

    public ApiKeyProvider(IConfiguration configuration, ILogger<ApiKeyProvider> logger)
    {
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public string GetWeatherApiKey()
    {
        var apiKey = _configuration["ApiKeys:WeatherApiKey"];
        
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            _logger.LogError("Weather API key is not configured in appsettings.json");
            throw new InvalidOperationException("Weather API key is not configured");
        }

        return apiKey;
    }

    public string GetExchangeRateApiKey()
    {
        var apiKey = _configuration["ApiKeys:ExchangeRateApiKey"];
        
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            _logger.LogWarning("Exchange Rate API key is not configured, using free tier");
            return string.Empty;
        }

        return apiKey;
    }
}

