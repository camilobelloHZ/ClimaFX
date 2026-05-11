using ClimaFX.Desktop.Services;
using ClimaFX.Desktop.Models;

namespace ClimaFX.Tests;

public class ConverterTests
{
    [Fact]
    public void BoolToInvertedBoolConverter_WithTrue_ShouldReturnFalse()
    {
        var converter = new Desktop.Converters.BoolToInvertedBoolConverter();
        var result = converter.Convert(true, typeof(bool), null, System.Globalization.CultureInfo.CurrentCulture);

        Assert.False((bool)result);
    }

    [Fact]
    public void BoolToInvertedBoolConverter_WithFalse_ShouldReturnTrue()
    {
        var converter = new Desktop.Converters.BoolToInvertedBoolConverter();
        var result = converter.Convert(false, typeof(bool), null, System.Globalization.CultureInfo.CurrentCulture);

        Assert.True((bool)result);
    }

    [Fact]
    public void BoolToInvertedBoolConverter_WithNull_ShouldReturnTrue()
    {
        var converter = new Desktop.Converters.BoolToInvertedBoolConverter();
        var result = converter.Convert(null, typeof(bool), null, System.Globalization.CultureInfo.CurrentCulture);

        Assert.True((bool)result);
    }
}

