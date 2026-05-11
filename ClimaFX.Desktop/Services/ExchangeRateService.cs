using System.Net.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ClimaFX.Desktop.Models;

namespace ClimaFX.Desktop.Services;

public class ExchangeRateService : IExchangeRateService
{
    private readonly HttpClient _httpClient;
    private readonly IApiKeyProvider _apiKeyProvider;
    private readonly ILogger<ExchangeRateService> _logger;
    private const string BaseUrl = "https://api.exchangerate-api.com/v4/latest";

    public ExchangeRateService(HttpClient httpClient, IApiKeyProvider apiKeyProvider, ILogger<ExchangeRateService> logger)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _apiKeyProvider = apiKeyProvider ?? throw new ArgumentNullException(nameof(apiKeyProvider));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<ExchangeRateResponse?> GetExchangeRatesAsync(string baseCurrency, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(baseCurrency))
        {
            _logger.LogWarning("GetExchangeRatesAsync called with empty currency");
            throw new ArgumentException("Currency code cannot be empty", nameof(baseCurrency));
        }

        if (baseCurrency.Length != 3)
        {
            _logger.LogWarning("Invalid currency code: {Currency}", baseCurrency);
            throw new ArgumentException("Currency code must be 3 characters long", nameof(baseCurrency));
        }

        try
        {
            var currency = baseCurrency.ToUpper();
            var url = $"{BaseUrl}/{currency}";
            _logger.LogInformation("Fetching exchange rates for currency: {Currency}", currency);

            using var response = await _httpClient.GetAsync(url, cancellationToken);
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Exchange Rate API returned status code: {StatusCode}", response.StatusCode);
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return null;
                }
                response.EnsureSuccessStatusCode();
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var rateData = JsonConvert.DeserializeObject<ExchangeRateResponse>(content);

            _logger.LogInformation("Successfully fetched exchange rates for currency: {Currency}", currency);
            return rateData;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error while fetching exchange rates for currency: {Currency}", baseCurrency);
            throw;
        }
        catch (OperationCanceledException ex)
        {
            _logger.LogWarning(ex, "Request cancelled for currency: {Currency}", baseCurrency);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while fetching exchange rates for currency: {Currency}", baseCurrency);
            throw;
        }
    }

    public async Task<double> ConvertCurrencyAsync(string fromCurrency, string toCurrency, double amount, CancellationToken cancellationToken = default)
    {
        if (amount < 0)
        {
            _logger.LogWarning("Invalid amount for conversion: {Amount}", amount);
            throw new ArgumentException("Amount cannot be negative", nameof(amount));
        }

        if (amount == 0)
        {
            return 0;
        }

        try
        {
            var rateData = await GetExchangeRatesAsync(fromCurrency, cancellationToken);
            
            if (rateData?.Rates == null || !rateData.Rates.ContainsKey(toCurrency.ToUpper()))
            {
                _logger.LogWarning("Target currency not found: {Currency}", toCurrency);
                throw new InvalidOperationException($"Currency {toCurrency} not found in exchange rates");
            }

            var rate = rateData.Rates[toCurrency.ToUpper()];
            var result = amount * rate;

            _logger.LogInformation("Converted {Amount} from {FromCurrency} to {ToCurrency}: {Result}", amount, fromCurrency, toCurrency, result);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error converting currency from {FromCurrency} to {ToCurrency}", fromCurrency, toCurrency);
            throw;
        }
    }
}

