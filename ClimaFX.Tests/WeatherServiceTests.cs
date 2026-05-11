using Moq;
using ClimaFX.Desktop.Models;
using ClimaFX.Desktop.Services;
using Xunit;
using Microsoft.Extensions.Logging;

namespace ClimaFX.Tests;

public class WeatherServiceTests
{
    private readonly Mock<HttpClient> _mockHttpClient;
    private readonly Mock<IApiKeyProvider> _mockApiKeyProvider;
    private readonly Mock<ILogger<WeatherService>> _mockLogger;
    private readonly WeatherService _service;

    public WeatherServiceTests()
    {
        _mockHttpClient = new Mock<HttpClient>();
        _mockApiKeyProvider = new Mock<IApiKeyProvider>();
        _mockLogger = new Mock<ILogger<WeatherService>>();
        
        _mockApiKeyProvider.Setup(x => x.GetWeatherApiKey()).Returns("test_api_key");
        
        _service = new WeatherService(_mockHttpClient.Object, _mockApiKeyProvider.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GetWeatherByCityAsync_WithValidCity_ShouldReturnWeatherData()
    {
        var city = "London";
        var cancellationToken = CancellationToken.None;

        var weatherResponse = new WeatherResponse
        {
            Name = "London",
            MainData = new MainWeatherData { Temperature = 15.5 },
            Weather = new List<Weather> { new Weather { Main = "Cloudy" } }
        };

        var httpContent = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(weatherResponse));
        var httpResponseMessage = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
        {
            Content = httpContent
        };

        _mockHttpClient
            .Setup(x => x.GetAsync(It.IsAny<string>(), cancellationToken))
            .ReturnsAsync(httpResponseMessage);

        var result = await _service.GetWeatherByCityAsync(city, cancellationToken);

        Assert.NotNull(result);
        Assert.Equal("London", result.Name);
        Assert.Equal(15.5, result.MainData.Temperature);
    }

    [Fact]
    public async Task GetWeatherByCityAsync_WithEmptyCity_ShouldThrowArgumentException()
    {
        var cancellationToken = CancellationToken.None;

        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.GetWeatherByCityAsync(string.Empty, cancellationToken));
    }

    [Fact]
    public async Task GetWeatherByCityAsync_WithNullCity_ShouldThrowArgumentException()
    {
        var cancellationToken = CancellationToken.None;

        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.GetWeatherByCityAsync(null, cancellationToken));
    }

    [Fact]
    public async Task GetWeatherByCityAsync_WithoutApiKey_ShouldThrowInvalidOperationException()
    {
        _mockApiKeyProvider.Setup(x => x.GetWeatherApiKey()).Returns(string.Empty);
        
        var cancellationToken = CancellationToken.None;

        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _service.GetWeatherByCityAsync("London", cancellationToken));
    }

    [Theory]
    [InlineData(-95, 0)]
    [InlineData(95, 0)]
    [InlineData(0, -185)]
    [InlineData(0, 185)]
    public async Task GetWeatherByCoordinatesAsync_WithInvalidCoordinates_ShouldThrowArgumentException(
        double latitude, double longitude)
    {
        var cancellationToken = CancellationToken.None;

        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.GetWeatherByCoordinatesAsync(latitude, longitude, cancellationToken));
    }

    [Fact]
    public async Task GetWeatherByCoordinatesAsync_WithValidCoordinates_ShouldReturnWeatherData()
    {
        var cancellationToken = CancellationToken.None;
        double latitude = 51.5074;
        double longitude = -0.1278;

        var weatherResponse = new WeatherResponse
        {
            Name = "London",
            Coordinates = new Coordinates { Latitude = latitude, Longitude = longitude }
        };

        var httpContent = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(weatherResponse));
        var httpResponseMessage = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
        {
            Content = httpContent
        };

        _mockHttpClient
            .Setup(x => x.GetAsync(It.IsAny<string>(), cancellationToken))
            .ReturnsAsync(httpResponseMessage);

        var result = await _service.GetWeatherByCoordinatesAsync(latitude, longitude, cancellationToken);

        Assert.NotNull(result);
        Assert.Equal("London", result.Name);
    }
}

