using System.Collections.ObjectModel;
using System.Net.Http;
using Microsoft.Extensions.Logging;
using ClimaFX.Desktop.Models;
using ClimaFX.Desktop.Services;

namespace ClimaFX.Desktop.ViewModels;

public class CurrencyViewModel : ViewModelBase
{
    private readonly IExchangeRateService _exchangeRateService;
    private readonly ILogger<CurrencyViewModel> _logger;

    private static readonly string[] CommonCurrencies =
        ["EUR", "COP", "MXN", "GBP", "BRL", "CAD", "JPY", "ARS", "CLP", "PEN", "CHF"];

    // ── Inputs ──────────────────────────────────────────────────────────
    private string _fromCurrency = "USD";
    public string FromCurrency
    {
        get => _fromCurrency;
        set => SetProperty(ref _fromCurrency, value);
    }

    private string _toCurrency = "COP";
    public string ToCurrency
    {
        get => _toCurrency;
        set => SetProperty(ref _toCurrency, value);
    }

    private string _convertAmount = "100";
    public string ConvertAmount
    {
        get => _convertAmount;
        set => SetProperty(ref _convertAmount, value);
    }

    // ── Estado ──────────────────────────────────────────────────────────
    private bool _isLoading;
    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    private string _statusMessage = "Ingresa los datos y convierte tu moneda";
    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    private string _conversionResult = string.Empty;
    public string ConversionResult
    {
        get => _conversionResult;
        set => SetProperty(ref _conversionResult, value);
    }

    private bool _hasCommonRates;
    public bool HasCommonRates
    {
        get => _hasCommonRates;
        set => SetProperty(ref _hasCommonRates, value);
    }

    public ObservableCollection<CurrencyDisplayItem> CommonRates { get; } = new();

    // ── Comandos ─────────────────────────────────────────────────────────
    public AsyncRelayCommand ConvertCurrencyCommand { get; }
    public AsyncRelayCommand LoadCommonRatesCommand { get; }

    public CurrencyViewModel(IExchangeRateService exchangeRateService, ILogger<CurrencyViewModel> logger)
    {
        _exchangeRateService = exchangeRateService ?? throw new ArgumentNullException(nameof(exchangeRateService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        ConvertCurrencyCommand = new AsyncRelayCommand(ConvertCurrencyAsync);
        LoadCommonRatesCommand = new AsyncRelayCommand(LoadCommonRatesAsync);
    }

    internal async Task LoadCommonRatesAsync(object? parameter)
    {
        try
        {
            IsLoading = true;
            StatusMessage = "Cargando tasas principales...";
            _logger.LogInformation("Cargando tasas principales en base USD");

            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            var result = await _exchangeRateService.GetExchangeRatesAsync("USD", cts.Token);

            if (result?.Rates == null)
            {
                StatusMessage = "No se pudieron obtener las tasas de cambio";
                return;
            }

            CommonRates.Clear();
            foreach (var currency in CommonCurrencies)
            {
                if (result.Rates.TryGetValue(currency, out var rate))
                    CommonRates.Add(new CurrencyDisplayItem { Currency = currency, Rate = rate });
            }

            HasCommonRates = true;
            StatusMessage = $"✓ Tasas actualizadas — {DateTime.Now:HH:mm}";
            _logger.LogInformation("Tasas principales cargadas correctamente");
        }
        catch (OperationCanceledException)
        {
            StatusMessage = "La solicitud tardó demasiado. Verifica tu conexión.";
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = $"Error de red: {ex.Message}";
            _logger.LogError(ex, "Error de red al cargar tasas");
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error al cargar tasas: {ex.Message}";
            _logger.LogError(ex, "Error inesperado al cargar tasas");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task ConvertCurrencyAsync(object? parameter)
    {
        if (!double.TryParse(
                ConvertAmount.Replace(",", "."),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out var amount))
        {
            StatusMessage = "El monto ingresado no es válido";
            return;
        }

        if (string.IsNullOrWhiteSpace(FromCurrency) || string.IsNullOrWhiteSpace(ToCurrency))
        {
            StatusMessage = "Selecciona las monedas de origen y destino";
            return;
        }

        var from = FromCurrency.Trim().ToUpper();
        var to = ToCurrency.Trim().ToUpper();

        try
        {
            IsLoading = true;
            ConversionResult = string.Empty;
            StatusMessage = $"Convirtiendo {amount} {from} a {to}...";
            _logger.LogInformation("Convirtiendo {Amount} {From} → {To}", amount, from, to);

            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            var result = await _exchangeRateService.ConvertCurrencyAsync(from, to, amount, cts.Token);

            ConversionResult = $"{amount:N2} {from}  =  {result:N4} {to}";
            StatusMessage = "✓ Conversión completada";
            _logger.LogInformation("Conversión completada: {Result}", ConversionResult);
        }
        catch (OperationCanceledException)
        {
            StatusMessage = "La solicitud tardó demasiado. Verifica tu conexión.";
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = $"Error de red: {ex.Message}";
            _logger.LogError(ex, "Error de red en conversión");
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
            _logger.LogError(ex, "Error inesperado en conversión");
        }
        finally
        {
            IsLoading = false;
        }
    }
}

