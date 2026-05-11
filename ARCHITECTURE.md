# Documentación de Arquitectura

## Visión General de la Arquitectura del Sistema

```
Interfaz de Usuario (XAML/WPF)
        ↓
ViewModels (Patrón MVVM)
        ↓
Capa de Lógica de Negocio (Servicios)
        ↓
Capa de Acceso a Datos (Clientes HTTP)
        ↓
APIs Externas (OpenWeather, ExchangeRate)
```

## Diagrama de Componentes

```
ProcolService.Desktop/
├── Models/
│   ├── WeatherResponse
│   ├── ExchangeRateResponse
│   ├── CurrencyDisplayItem
│   └── Objetos de Dominio
├── Services/
│   ├── IWeatherService (Interfaz)
│   ├── WeatherService (Implementación)
│   ├── IExchangeRateService (Interfaz)
│   ├── ExchangeRateService (Implementación)
│   ├── IApiKeyProvider (Interfaz)
│   └── ApiKeyProvider (Implementación)
├── ViewModels/
│   ├── ViewModelBase (Clase Base)
│   ├── MainWindowViewModel (Navegación entre vistas)
│   ├── WeatherViewModel (Lógica del clima)
│   ├── CurrencyViewModel (Lógica de divisas)
│   ├── RelayCommand (ICommand síncrono)
│   └── AsyncRelayCommand (ICommand asíncrono)
├── Views/
│   ├── HomeView.xaml (Pantalla principal)
│   ├── WeatherView.xaml (Vista del clima)
│   └── CurrencyView.xaml (Vista de divisas)
├── Converters/
│   ├── BoolToVisibilityConverter
│   ├── EnumToVisibilityConverter
│   ├── EmptyStringToVisibilityConverter
│   ├── NotEmptyStringToVisibilityConverter
│   └── StringToImageSourceConverter
└── Configuración/
    └── Configuración del Contenedor DI
```

## Implementación del Patrón MVVM

### Modelo (Model)

- Estructuras de datos que representan las respuestas de las APIs
- Ubicados en la carpeta `Models/`
- Inmutables o con mínima mutabilidad
- Serializables para conversión JSON

```csharp
public class WeatherResponse
{
    public MainWeatherData? MainData { get; set; }
    public List<Weather>? Weather { get; set; }
    // Propiedades adicionales
}
```

### Vista (View)

- Definiciones de interfaz en XAML
- Enlace de datos con las propiedades del ViewModel
- Sin lógica de negocio
- Enlace de comandos con los comandos del ViewModel

```xml
<TextBox Text="{Binding SearchCity, UpdateSourceTrigger=PropertyChanged}"/>
<Button Command="{Binding SearchWeatherCommand}" Content="Buscar"/>
```

### ViewModel

- Lógica de negocio y gestión del estado
- Implementa INotifyPropertyChanged para el enlace de datos
- Comandos para las interacciones del usuario
- Lógica de transformación de datos

```csharp
public class WeatherViewModel : ViewModelBase
{
    public string SearchCity { get; set; }
    public AsyncRelayCommand SearchWeatherCommand { get; }
}
```

## Arquitectura de Inyección de Dependencias

```csharp
// Configuración en App.xaml.cs
services.AddSingleton<IConfiguration>(configuration);
services.AddSingleton<IApiKeyProvider, ApiKeyProvider>();

services.AddHttpClient<IWeatherService, WeatherService>()
    .ConfigureHttpClient(client =>
    {
        client.Timeout = TimeSpan.FromSeconds(30);
    });

services.AddLogging(builder =>
{
    builder.AddConsole();
});

services.AddSingleton<WeatherViewModel>();
services.AddSingleton<CurrencyViewModel>();
services.AddSingleton<MainWindowViewModel>();
services.AddSingleton<MainWindow>();
```

## Arquitectura de Navegación entre Vistas

La aplicación usa un patrón de shell único con visibilidad controlada por un enum:

```csharp
public enum AppPage { Home, Weather, Currency }

public class MainWindowViewModel : ViewModelBase
{
    public AppPage CurrentPage { get; set; }
    public bool IsOnSubView => CurrentPage != AppPage.Home;
    public string SubViewTitle => CurrentPage switch
    {
        AppPage.Weather  => "🌤 Clima",
        AppPage.Currency => "💱 Divisas",
        _                => ""
    };
}
```

El shell en `MainWindow.xaml` envuelve cada sub-vista en un `<Grid>` padre para que los enlaces de `Visibility` usen el DataContext del shell y no el DataContext propio de cada UserControl:

```xml
<!-- Sub-vista: el Grid externo controla la visibilidad con el DataContext del shell -->
<Grid Visibility="{Binding CurrentPage,
                   Converter={StaticResource EnumToVisibilityConverter},
                   ConverterParameter=Weather}">
    <views:WeatherView DataContext="{Binding WeatherViewModel}"/>
</Grid>
```

## Arquitectura de la Capa de Servicios

### IWeatherService

```
GetWeatherByCityAsync(ciudad)
    ├─ Validar entrada
    ├─ Obtener clave de API
    ├─ Realizar solicitud HTTP (con &lang=es)
    ├─ Parsear respuesta JSON
    ├─ Manejar errores
    └─ Retornar WeatherResponse

GetWeatherByCoordinatesAsync(lat, lon)
    └─ Flujo similar con validación de coordenadas
```

### IExchangeRateService

```
GetExchangeRatesAsync(moneda)
    ├─ Validar código de moneda
    ├─ Realizar solicitud HTTP
    ├─ Parsear respuesta JSON
    ├─ Manejar errores
    └─ Retornar ExchangeRateResponse

ConvertCurrencyAsync(origen, destino, monto)
    ├─ Validar monto
    ├─ Obtener tasas de cambio
    ├─ Calcular conversión
    └─ Retornar monto convertido
```

## Diagrama de Flujo de Datos

### Flujo de Búsqueda del Clima

```
Entrada del Usuario
    ↓
SearchWeatherCommand.Execute()
    ↓
WeatherViewModel.SearchWeatherAsync()
    ├─ Validar nombre de ciudad
    ├─ Establecer IsLoading = true
    ├─ Llamar WeatherService.GetWeatherByCityAsync()
    │   ├─ Obtener clave de API
    │   ├─ Construir solicitud
    │   ├─ Enviar HTTP GET
    │   ├─ Deserializar JSON
    │   └─ Retornar WeatherResponse
    ├─ Actualizar propiedades del clima (temperatura, humedad, etc.)
    ├─ Actualizar StatusMessage
    └─ Establecer IsLoading = false
    ↓
Los enlaces de datos de la Vista se actualizan
    ↓
La UI se refresca
```

### Flujo de Conversión de Divisas

```
Entrada del Usuario (Monto, Origen, Destino)
    ↓
ConvertCurrencyCommand.Execute()
    ↓
CurrencyViewModel.ConvertCurrencyAsync()
    ├─ Validar entrada
    ├─ Establecer IsLoading = true
    ├─ Llamar ExchangeRateService.ConvertCurrencyAsync()
    │   ├─ Obtener tasas de cambio
    │   ├─ Obtener tasas desde la API
    │   ├─ Calcular: monto × tasa
    │   └─ Retornar resultado
    ├─ Formatear resultado
    ├─ Actualizar propiedad ConversionResult
    └─ Establecer IsLoading = false
    ↓
Los enlaces de datos de la Vista se actualizan
    ↓
La UI muestra el resultado
```

## Estrategia de Manejo de Errores

```
┌─────────────────────────────────────────┐
│ Acción del Usuario / Llamada a API      │
└─────────────────────────────────────────┘
             ↓
┌─────────────────────────────────────────┐
│ Bloque Try                              │
│ Ejecutar operación                      │
└─────────────────────────────────────────┘
             ↓
     ┌───────┴────────┐
     ↓                ↓
  Éxito           Excepción
     ↓                ↓
  Retornar       ┌─────────┐
  Resultado  ┌───┤ ¿Tipo?  ├───┐
             │   └─────────┘   │
             ↓                 ↓
       ArgumentException  OperationCancelled
             ↓                 ↓
       Registrar y        Registrar y
       Relanzar           Retornar
             ↓
    StatusMessage = "Error..."
```

## Arquitectura de Logging

```
Código de la Aplicación
    ↓
ILogger<T> (Microsoft.Extensions.Logging)
    ↓
┌─────────────────────────┐
│ Filtrado por LogLevel   │
├─────────────────────────┤
│ Critical: Siempre       │
│ Error: Fallos           │
│ Warning: Problemas      │
│ Information: Flujo      │
│ Debug: Detalles dev     │
│ Trace: Detalles finos   │
└─────────────────────────┘
    ↓
┌─────────────────────────┐
│ Proveedores             │
├─────────────────────────┤
│ Consola                 │
│ Archivo (Futuro)        │
│ Application Insights    │
└─────────────────────────┘
```

## Arquitectura de Configuración

```
AddInMemoryCollection (Claves embebidas en el ejecutable)
    ├─ ApiKeys:WeatherApiKey      = "clave_por_defecto"
    ├─ ApiKeys:ExchangeRateApiKey = ""
    └─ Logging:LogLevel:Default   = "Warning"

↓ (Sobrescrito si existe el archivo)

appsettings.json (Opcional, junto al ejecutable)
    ├─ ApiKeys
    │  ├─ WeatherApiKey
    │  └─ ExchangeRateApiKey
    └─ Logging
       └─ LogLevel

↓

Interfaz IConfiguration (Aplicación)
```

## Implementación del Patrón Comando

### RelayCommand (Síncrono)

```
RelayCommand(acción, puedeEjecutar)
    ├─ CanExecute() → llama al predicado puedeEjecutar
    └─ Execute() → llama al delegado acción

Uso: Para operaciones inmediatas (navegación, limpiar campos)
```

### AsyncRelayCommand (Asíncrono)

```
AsyncRelayCommand(acciónAsync, puedeEjecutar)
    ├─ CanExecute() → verifica si está en ejecución
    ├─ Execute() → llama a acciónAsync
    │   ├─ Establece _isExecuting = true
    │   ├─ Espera acciónAsync
    │   └─ Establece _isExecuting = false
    └─ InvalidateRequerySuggested() → actualiza la UI

Uso: Para operaciones largas (llamadas a APIs)
```

## Consideraciones de Seguridad entre Hilos

1. **Hilo de UI**
   - Los enlaces XAML se ejecutan en el hilo de UI
   - Los cambios de propiedades disparan actualizaciones de UI
   - Se debe usar Dispatcher para actualizaciones entre hilos

2. **Hilos en Segundo Plano**
   - Las solicitudes HTTP se ejecutan en el pool de hilos
   - Las llamadas a servicios son async/await
   - Marshalling automático al hilo de UI al completar

```csharp
// Seguro: se ejecuta en el hilo de UI
public async void ExecuteCommand(object parameter)
{
    var result = await _service.GetDataAsync(); // Pool de hilos
    Data = result; // Regresa al hilo de UI via SynchronizationContext
}
```

## Gestión de Memoria

### Recursos Desechables

- HttpClient: Reutilizado (no se debe desechar después de cada solicitud)
- HttpResponseMessage: Desechado en bloques using
- Streams: Desechados mediante bloques using

```csharp
using var response = await _httpClient.GetAsync(url);
using var stream = await response.Content.ReadAsStreamAsync();
// Auto-desechado
```

### Suscripciones a Eventos

- PropertyChanged: Gestionado por el framework MVVM
- CommandManager.RequerySuggested: Evento estático (vida larga)
- Eventos de temporizador: Desuscribir en el destructor

## Arquitectura de Pruebas

```
Proyecto de Pruebas (xUnit)
    ├─ Pruebas Unitarias
    │  ├─ Pruebas de Servicios
    │  ├─ Pruebas de ViewModels
    │  └─ Pruebas de Helpers
    ├─ Objetos Mock (Moq)
    │  ├─ Mock de IWeatherService
    │  ├─ Mock de IExchangeRateService
    │  └─ Mock de IConfiguration
    └─ Fixtures y Helpers de Prueba
```

### Objetivos de Cobertura de Pruebas

- Servicios: 90%+ de cobertura
- ViewModels: 85%+ de cobertura
- Convertidores: 100% de cobertura
- Utilidades: 100% de cobertura

## Optimización de Rendimiento

### Estrategia de Caché (Futuro)

```csharp
private MemoryCache _climaCache = new();

public async Task<Weather> GetWeatherAsync(string ciudad)
{
    if (_climaCache.TryGetValue(ciudad, out var cached))
        return cached;

    var result = await _service.GetWeatherAsync(ciudad);
    _climaCache.Set(ciudad, result, TimeSpan.FromMinutes(30));
    return result;
}
```

### Ventajas de Async/Await

- UI no bloqueante
- Uso eficiente de recursos
- Pool de hilos automático
- Propagación de excepciones

## Consideraciones de Escalabilidad

### El Diseño Actual Soporta

- Aplicación de escritorio de un solo usuario
- Acceso a API con límite de tasa
- Configuración local

### Escalabilidad Futura

- Soporte para múltiples ventanas
- Backend con base de datos
- Cuentas de usuario
- Analíticas

## Métricas de Calidad del Código

```
Índice de Mantenibilidad: 70+
Complejidad Ciclomática: <10 por método
Líneas de Código: <200 por clase
Cobertura de Pruebas: 80%+
Documentación: 100% para la API pública
```

---

**Versión de Arquitectura**: 1.0  
**Última Actualización**: Mayo 2026  
**Diseñada Para**: Aplicación de Escritorio WPF con APIs Externas
