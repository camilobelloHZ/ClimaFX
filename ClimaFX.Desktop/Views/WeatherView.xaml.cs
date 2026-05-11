using System.Windows.Controls;
using System.Windows.Input;
using ClimaFX.Desktop.ViewModels;

namespace ClimaFX.Desktop.Views;

public partial class WeatherView : UserControl
{
    public WeatherView()
    {
        InitializeComponent();
    }

    private void CityTextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && DataContext is WeatherViewModel vm && vm.SearchWeatherCommand.CanExecute(null))
            vm.SearchWeatherCommand.Execute(null);
    }
}

