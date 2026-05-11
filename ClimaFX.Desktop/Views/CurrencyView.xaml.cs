using System.Windows.Controls;
using System.Windows.Input;
using ClimaFX.Desktop.ViewModels;

namespace ClimaFX.Desktop.Views;

public partial class CurrencyView : UserControl
{
    public CurrencyView()
    {
        InitializeComponent();
    }

    private void CurrencyTextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && DataContext is CurrencyViewModel vm && vm.ConvertCurrencyCommand.CanExecute(null))
            vm.ConvertCurrencyCommand.Execute(null);
    }
}

