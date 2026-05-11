using Microsoft.Extensions.Logging;
using Moq;
using ClimaFX.Desktop.Models;
using ClimaFX.Desktop.Services;
using ClimaFX.Desktop.ViewModels;
using Xunit;

namespace ClimaFX.Tests;

public class MainWindowViewModelTests
{
    private readonly Mock<IWeatherService> _mockWeatherService;
    private readonly Mock<IExchangeRateService> _mockExchangeRateService;
    private readonly Mock<ILogger<MainWindowViewModel>> _mockLogger;
    private readonly MainWindowViewModel _viewModel;

    public MainWindowViewModelTests()
    {
        _mockWeatherService = new Mock<IWeatherService>();
        _mockExchangeRateService = new Mock<IExchangeRateService>();
        _mockLogger = new Mock<ILogger<MainWindowViewModel>>();
        
        _viewModel = new MainWindowViewModel(
            _mockWeatherService.Object,
            _mockExchangeRateService.Object,
            _mockLogger.Object);
    }

    [Fact]
    public void Constructor_ShouldInitializeCommands()
    {
        Assert.NotNull(_viewModel.SearchWeatherCommand);
        Assert.NotNull(_viewModel.GetExchangeRatesCommand);
        Assert.NotNull(_viewModel.ConvertCurrencyCommand);
    }

    [Fact]
    public void Constructor_ShouldSetDefaultValues()
    {
        Assert.Equal("USD", _viewModel.FromCurrency);
        Assert.Equal("EUR", _viewModel.ToCurrency);
        Assert.Equal("100", _viewModel.ConvertAmount);
        Assert.Equal("Welcome to Procol Service", _viewModel.StatusMessage);
    }

    [Fact]
    public void SearchCity_ShouldUpdatePropertyWhenSet()
    {
        var city = "London";
        _viewModel.SearchCity = city;

        Assert.Equal(city, _viewModel.SearchCity);
    }

    [Fact]
    public void IsLoading_ShouldUpdatePropertyWhenSet()
    {
        _viewModel.IsLoading = true;
        Assert.True(_viewModel.IsLoading);

        _viewModel.IsLoading = false;
        Assert.False(_viewModel.IsLoading);
    }

    [Fact]
    public async Task SearchWeatherCommand_CanExecuteWhenNotLoading()
    {
        _viewModel.IsLoading = false;
        bool canExecute = _viewModel.SearchWeatherCommand.CanExecute(null);
        
        Assert.True(canExecute);
    }

    [Fact]
    public async Task SearchWeatherCommand_CannotExecuteWhenLoading()
    {
        _viewModel.IsLoading = true;
        bool canExecute = _viewModel.SearchWeatherCommand.CanExecute(null);
        
        Assert.False(canExecute);
    }

    [Fact]
    public async Task GetExchangeRatesCommand_CanExecuteWhenNotLoading()
    {
        _viewModel.IsLoading = false;
        bool canExecute = _viewModel.GetExchangeRatesCommand.CanExecute(null);
        
        Assert.True(canExecute);
    }

    [Fact]
    public async Task ConvertCurrencyCommand_CanExecuteWhenNotLoading()
    {
        _viewModel.IsLoading = false;
        bool canExecute = _viewModel.ConvertCurrencyCommand.CanExecute(null);
        
        Assert.True(canExecute);
    }

    [Fact]
    public void FromCurrency_ShouldUpdatePropertyWhenSet()
    {
        var currency = "EUR";
        _viewModel.FromCurrency = currency;

        Assert.Equal(currency, _viewModel.FromCurrency);
    }

    [Fact]
    public void ToCurrency_ShouldUpdatePropertyWhenSet()
    {
        var currency = "GBP";
        _viewModel.ToCurrency = currency;

        Assert.Equal(currency, _viewModel.ToCurrency);
    }

    [Fact]
    public void ConvertAmount_ShouldUpdatePropertyWhenSet()
    {
        var amount = "250";
        _viewModel.ConvertAmount = amount;

        Assert.Equal(amount, _viewModel.ConvertAmount);
    }

    [Fact]
    public void StatusMessage_ShouldUpdatePropertyWhenSet()
    {
        var message = "Test message";
        _viewModel.StatusMessage = message;

        Assert.Equal(message, _viewModel.StatusMessage);
    }

    [Fact]
    public void Constructor_WithNullWeatherService_ShouldThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new MainWindowViewModel(
                null,
                _mockExchangeRateService.Object,
                _mockLogger.Object));
    }

    [Fact]
    public void Constructor_WithNullExchangeRateService_ShouldThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new MainWindowViewModel(
                _mockWeatherService.Object,
                null,
                _mockLogger.Object));
    }

    [Fact]
    public void Constructor_WithNullLogger_ShouldThrowArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new MainWindowViewModel(
                _mockWeatherService.Object,
                _mockExchangeRateService.Object,
                null));
    }
}

