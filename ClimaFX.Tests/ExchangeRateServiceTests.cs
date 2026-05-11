using Moq;
using ClimaFX.Desktop.Models;
using ClimaFX.Desktop.Services;
using Xunit;
using Microsoft.Extensions.Logging;

namespace ClimaFX.Tests;

public class ExchangeRateServiceTests
{
    private readonly Mock<HttpClient> _mockHttpClient;
    private readonly Mock<IApiKeyProvider> _mockApiKeyProvider;
    private readonly Mock<ILogger<ExchangeRateService>> _mockLogger;
    private readonly ExchangeRateService _service;

    public ExchangeRateServiceTests()
    {
        _mockHttpClient = new Mock<HttpClient>();
        _mockApiKeyProvider = new Mock<IApiKeyProvider>();
        _mockLogger = new Mock<ILogger<ExchangeRateService>>();
        
        _service = new ExchangeRateService(_mockHttpClient.Object, _mockApiKeyProvider.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GetExchangeRatesAsync_WithValidCurrency_ShouldReturnExchangeRateData()
    {
        var currency = "USD";
        var cancellationToken = CancellationToken.None;

        var exchangeRateResponse = new ExchangeRateResponse
        {
            Success = true,
            Base = "USD",
            Rates = new Dictionary<string, double>
            {
                { "EUR", 0.92 },
                { "GBP", 0.79 },
                { "JPY", 149.50 }
            }
        };

        var httpContent = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(exchangeRateResponse));
        var httpResponseMessage = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
        {
            Content = httpContent
        };

        _mockHttpClient
            .Setup(x => x.GetAsync(It.IsAny<string>(), cancellationToken))
            .ReturnsAsync(httpResponseMessage);

        var result = await _service.GetExchangeRatesAsync(currency, cancellationToken);

        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.Equal("USD", result.Base);
        Assert.Equal(3, result.Rates.Count);
    }

    [Fact]
    public async Task GetExchangeRatesAsync_WithEmptyCurrency_ShouldThrowArgumentException()
    {
        var cancellationToken = CancellationToken.None;

        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.GetExchangeRatesAsync(string.Empty, cancellationToken));
    }

    [Fact]
    public async Task GetExchangeRatesAsync_WithInvalidCurrencyLength_ShouldThrowArgumentException()
    {
        var cancellationToken = CancellationToken.None;

        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.GetExchangeRatesAsync("US", cancellationToken));
    }

    [Fact]
    public async Task ConvertCurrencyAsync_WithValidParameters_ShouldReturnConvertedAmount()
    {
        var fromCurrency = "USD";
        var toCurrency = "EUR";
        double amount = 100;
        var cancellationToken = CancellationToken.None;

        var exchangeRateResponse = new ExchangeRateResponse
        {
            Success = true,
            Base = "USD",
            Rates = new Dictionary<string, double>
            {
                { "EUR", 0.92 }
            }
        };

        var httpContent = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(exchangeRateResponse));
        var httpResponseMessage = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
        {
            Content = httpContent
        };

        _mockHttpClient
            .Setup(x => x.GetAsync(It.IsAny<string>(), cancellationToken))
            .ReturnsAsync(httpResponseMessage);

        var result = await _service.ConvertCurrencyAsync(fromCurrency, toCurrency, amount, cancellationToken);

        Assert.Equal(92, result);
    }

    [Fact]
    public async Task ConvertCurrencyAsync_WithNegativeAmount_ShouldThrowArgumentException()
    {
        var cancellationToken = CancellationToken.None;

        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.ConvertCurrencyAsync("USD", "EUR", -50, cancellationToken));
    }

    [Fact]
    public async Task ConvertCurrencyAsync_WithZeroAmount_ShouldReturnZero()
    {
        var cancellationToken = CancellationToken.None;

        var result = await _service.ConvertCurrencyAsync("USD", "EUR", 0, cancellationToken);

        Assert.Equal(0, result);
    }

    [Fact]
    public async Task ConvertCurrencyAsync_WithInvalidTargetCurrency_ShouldThrowInvalidOperationException()
    {
        var fromCurrency = "USD";
        var toCurrency = "INVALID";
        double amount = 100;
        var cancellationToken = CancellationToken.None;

        var exchangeRateResponse = new ExchangeRateResponse
        {
            Success = true,
            Base = "USD",
            Rates = new Dictionary<string, double>
            {
                { "EUR", 0.92 }
            }
        };

        var httpContent = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(exchangeRateResponse));
        var httpResponseMessage = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
        {
            Content = httpContent
        };

        _mockHttpClient
            .Setup(x => x.GetAsync(It.IsAny<string>(), cancellationToken))
            .ReturnsAsync(httpResponseMessage);

        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _service.ConvertCurrencyAsync(fromCurrency, toCurrency, amount, cancellationToken));
    }
}

