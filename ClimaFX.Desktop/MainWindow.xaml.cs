using System.Windows;
using ClimaFX.Desktop.ViewModels;

namespace ClimaFX.Desktop;

public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _viewModel;

    public MainWindow(MainWindowViewModel viewModel)
    {
        _viewModel = viewModel;
        DataContext = viewModel;
        InitializeComponent();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        if (_viewModel.InitializeCommand.CanExecute(null))
            _viewModel.InitializeCommand.Execute(null);
    }
}

