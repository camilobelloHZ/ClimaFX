using ClimaFX.Desktop.Models;

namespace ClimaFX.Desktop.Services;

public interface IWeatherService
{
    Task<WeatherResponse?> GetWeatherByCityAsync(string city, CancellationToken cancellationToken = default);
    Task<WeatherResponse?> GetWeatherByCoordinatesAsync(double latitude, double longitude, CancellationToken cancellationToken = default);
}

public interface IExchangeRateService
{
    Task<ExchangeRateResponse?> GetExchangeRatesAsync(string baseCurrency, CancellationToken cancellationToken = default);
    Task<double> ConvertCurrencyAsync(string fromCurrency, string toCurrency, double amount, CancellationToken cancellationToken = default);
}

public interface IApiKeyProvider
{
    string GetWeatherApiKey();
    string GetExchangeRateApiKey();
}

