namespace ClimaFX.Desktop.ViewModels;

public enum AppPage { Home, Weather, Currency }

public class MainWindowViewModel : ViewModelBase
{
    public WeatherViewModel WeatherViewModel { get; }
    public CurrencyViewModel CurrencyViewModel { get; }

    // ── Navegación ───────────────────────────────────────────────────────
    private AppPage _currentPage = AppPage.Home;
    public AppPage CurrentPage
    {
        get => _currentPage;
        set
        {
            if (SetProperty(ref _currentPage, value))
                OnPropertyChanged(nameof(IsOnSubView));
        }
    }

    public bool IsOnSubView => CurrentPage != AppPage.Home;

    public string SubViewTitle => CurrentPage switch
    {
        AppPage.Weather  => "🌤  Clima",
        AppPage.Currency => "💱  Divisas",
        _                => string.Empty
    };

    // ── Comandos ─────────────────────────────────────────────────────────
    public RelayCommand GoHomeCommand { get; }
    public RelayCommand GoToWeatherCommand { get; }
    public RelayCommand GoToCurrencyCommand { get; }
    public AsyncRelayCommand InitializeCommand { get; }

    public MainWindowViewModel(WeatherViewModel weatherViewModel, CurrencyViewModel currencyViewModel)
    {
        WeatherViewModel = weatherViewModel ?? throw new ArgumentNullException(nameof(weatherViewModel));
        CurrencyViewModel = currencyViewModel ?? throw new ArgumentNullException(nameof(currencyViewModel));

        GoHomeCommand = new RelayCommand(_ =>
        {
            CurrentPage = AppPage.Home;
            OnPropertyChanged(nameof(SubViewTitle));
        });

        GoToWeatherCommand = new RelayCommand(_ =>
        {
            CurrentPage = AppPage.Weather;
            OnPropertyChanged(nameof(SubViewTitle));
        });

        GoToCurrencyCommand = new RelayCommand(_ =>
        {
            CurrentPage = AppPage.Currency;
            OnPropertyChanged(nameof(SubViewTitle));
        });

        InitializeCommand = new AsyncRelayCommand(InitializeAsync);
    }

    private async Task InitializeAsync(object? _)
    {
        await CurrencyViewModel.LoadCommonRatesAsync(null);
    }
}

