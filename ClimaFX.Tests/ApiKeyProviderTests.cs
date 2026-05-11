using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using ClimaFX.Desktop.Services;
using Xunit;

namespace ClimaFX.Tests;

public class ApiKeyProviderTests
{
    private readonly Mock<IConfiguration> _mockConfiguration;
    private readonly Mock<ILogger<ApiKeyProvider>> _mockLogger;
    private readonly ApiKeyProvider _provider;

    public ApiKeyProviderTests()
    {
        _mockConfiguration = new Mock<IConfiguration>();
        _mockLogger = new Mock<ILogger<ApiKeyProvider>>();
        _provider = new ApiKeyProvider(_mockConfiguration.Object, _mockLogger.Object);
    }

    [Fact]
    public void GetWeatherApiKey_WithValidKey_ShouldReturnKey()
    {
        var expectedKey = "weather_api_key_12345";
        
        _mockConfiguration
            .Setup(x => x["ApiKeys:WeatherApiKey"])
            .Returns(expectedKey);

        var result = _provider.GetWeatherApiKey();

        Assert.Equal(expectedKey, result);
    }

    [Fact]
    public void GetWeatherApiKey_WithNullKey_ShouldThrowInvalidOperationException()
    {
        _mockConfiguration
            .Setup(x => x["ApiKeys:WeatherApiKey"])
            .Returns((string)null);

        Assert.Throws<InvalidOperationException>(() => _provider.GetWeatherApiKey());
    }

    [Fact]
    public void GetWeatherApiKey_WithEmptyKey_ShouldThrowInvalidOperationException()
    {
        _mockConfiguration
            .Setup(x => x["ApiKeys:WeatherApiKey"])
            .Returns(string.Empty);

        Assert.Throws<InvalidOperationException>(() => _provider.GetWeatherApiKey());
    }

    [Fact]
    public void GetExchangeRateApiKey_WithValidKey_ShouldReturnKey()
    {
        var expectedKey = "exchange_rate_api_key_12345";
        
        _mockConfiguration
            .Setup(x => x["ApiKeys:ExchangeRateApiKey"])
            .Returns(expectedKey);

        var result = _provider.GetExchangeRateApiKey();

        Assert.Equal(expectedKey, result);
    }

    [Fact]
    public void GetExchangeRateApiKey_WithNullKey_ShouldReturnEmptyString()
    {
        _mockConfiguration
            .Setup(x => x["ApiKeys:ExchangeRateApiKey"])
            .Returns((string)null);

        var result = _provider.GetExchangeRateApiKey();

        Assert.Empty(result);
    }

    [Fact]
    public void GetExchangeRateApiKey_WithEmptyKey_ShouldReturnEmptyString()
    {
        _mockConfiguration
            .Setup(x => x["ApiKeys:ExchangeRateApiKey"])
            .Returns(string.Empty);

        var result = _provider.GetExchangeRateApiKey();

        Assert.Empty(result);
    }

    [Fact]
    public void Constructor_WithNullConfiguration_ShouldThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => 
            new ApiKeyProvider(null, _mockLogger.Object));
    }

    [Fact]
    public void Constructor_WithNullLogger_ShouldThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => 
            new ApiKeyProvider(_mockConfiguration.Object, null));
    }
}

