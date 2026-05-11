namespace ClimaFX.Desktop.Models;

public class ExchangeRateResponse
{
    public bool Success { get; set; }
    public long Timestamp { get; set; }
    public string? Base { get; set; }
    public string? Date { get; set; }
    public Dictionary<string, double>? Rates { get; set; }
    public string? Error { get; set; }
}

public class CurrencyPair
{
    public string? FromCurrency { get; set; }
    public string? ToCurrency { get; set; }
    public double Amount { get; set; }
    public double Rate { get; set; }
    public double Result { get; set; }
}

public class CurrencyDisplayItem
{
    public string Currency { get; set; } = string.Empty;
    public double Rate { get; set; }
    public string RateFormatted => Rate >= 1000 ? $"{Rate:N0}" : Rate >= 1 ? $"{Rate:N4}" : $"{Rate:N6}";
}

