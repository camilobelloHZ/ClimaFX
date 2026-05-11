# Guía de Desarrollo

## Instrucciones de Configuración

### 1. Instalación de Prerrequisitos

#### Windows 10/11

```bash
# Instalar el SDK de .NET 8.0
# Descargar desde: https://dotnet.microsoft.com/download/dotnet/8.0

# Verificar la instalación
dotnet --version
```

#### Visual Studio (Opcional pero Recomendado)

- Descargar Visual Studio 2022 Community Edition
- Incluir la carga de trabajo "Desarrollo de escritorio .NET"
- Instalar el kit de desarrollo de C#

### 2. Configuración del Proyecto

```bash
# Clonar/Extraer el proyecto
cd ProcolService

# Restaurar los paquetes NuGet
dotnet restore

# Compilar la solución
dotnet build
```

### 3. Configuración de Claves de API

La aplicación tiene las claves de API embebidas por defecto para poder ejecutarse como un `.exe` independiente. Si deseas usar tus propias claves, crea o edita `ProcolService.Desktop/appsettings.json` junto al ejecutable:

```json
{
  "ApiKeys": {
    "WeatherApiKey": "TU_CLAVE_OPENWEATHER_AQUÍ",
    "ExchangeRateApiKey": ""
  }
}
```

Los valores de `appsettings.json` sobreescriben los valores embebidos en el ejecutable.

## Flujo de Trabajo de Desarrollo

### Ejecutar en Modo Debug

#### Opción 1: Línea de Comandos

```bash
cd ProcolService.Desktop
dotnet run
```

#### Opción 2: Visual Studio

1. Abrir `ProcolService.sln`
2. Establecer `ProcolService.Desktop` como proyecto de inicio
3. Presionar F5 para ejecutar

### Ejecutar Pruebas

```bash
# Ejecutar todas las pruebas
dotnet test

# Ejecutar una clase de prueba específica
dotnet test --filter ClassName=WeatherServiceTests

# Ejecutar con salida detallada
dotnet test -v detailed

# Generar reporte de cobertura
dotnet test /p:CollectCoverage=true
```

## Guías de Estilo de Código

### Convenciones de Nomenclatura

- Clases: `PascalCase`
- Métodos: `PascalCase`
- Propiedades: `PascalCase`
- Campos privados: `_camelCase`
- Variables locales: `camelCase`
- Constantes: `UPPER_CASE`

### Ejemplo

```csharp
public class WeatherService
{
    private readonly HttpClient _httpClient;

    public async Task<WeatherResponse> GetWeatherAsync(string ciudad)
    {
        var result = await _httpClient.GetAsync(...);
        return result;
    }
}
```

### Nomenclatura Async

- Los métodos asíncronos terminan con `Async`
- Usar `Task` o `Task<T>` como tipo de retorno
- Esperar correctamente todas las llamadas async

```csharp
public async Task<string> ObtenerDatosAsync()
{
    return await _service.GetDataAsync();
}
```

## Flujo de Trabajo con Git

```bash
# Crear rama de funcionalidad
git checkout -b feature/mejoras-clima

# Realizar cambios y hacer commit
git add .
git commit -m "Agregar caché de clima"

# Crear pull request
git push origin feature/mejoras-clima
```

## Depuración

### Habilitar Logging Detallado

En `App.xaml.cs`, modificar la configuración del logging:

```csharp
builder.AddConsole();
builder.SetMinimumLevel(LogLevel.Debug);
```

### Puntos de Interrupción Comunes

- Entrada/salida de métodos de servicio
- Manejo de respuestas de la API
- Ejecución de comandos en el ViewModel
- Notificaciones de cambios de propiedades

### Perfilado de Rendimiento

```bash
# Ejecutar con herramientas de diagnóstico
dotnet run --diagnostic-debug
```

## Compilación para Distribución

```bash
# Limpiar compilación anterior
dotnet clean

# Compilar en modo Release
dotnet build -c Release

# Crear paquete publicable
dotnet publish -c Release -o ./publish

# Ejecutable autónomo (archivo único)
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -o ./release
```

El último comando genera `ClimaFX.exe` en la carpeta `./release`, listo para distribuirse sin dependencias externas.

## Solución de Problemas

### Problemas de Compilación

```bash
# Limpiar todos los archivos generados
dotnet clean

# Forzar restauración de paquetes
dotnet restore --force
```

### Problemas en Tiempo de Ejecución

```bash
# Verificar la versión de .NET
dotnet --list-runtimes

# Reinstalar dependencias
dotnet tool restore
```

### Problemas de Conexión a la API

1. Verificar la conexión a internet
2. Comprobar la validez de la clave de API
3. Verificar la configuración del firewall
4. Probar con curl:
   ```bash
   curl "https://api.openweathermap.org/data/2.5/weather?q=Bogota&appid=TU_CLAVE&lang=es"
   ```

### El Ejecutable está Bloqueado

Si la compilación falla porque `ClimaFX.exe` está en uso:

```powershell
# Detener el proceso antes de compilar
Stop-Process -Name "ClimaFX" -Force -ErrorAction SilentlyContinue
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -o ./release
```

## Monitoreo y Logging

### Niveles de Log

- **Debug**: Información detallada para depuración
- **Information**: Flujo general de la aplicación
- **Warning**: Situación potencialmente problemática
- **Error**: Ocurrió un error
- **Critical**: Error crítico ocurrido

### Ejemplo de Logging

```csharp
_logger.LogInformation("Usuario buscó la ciudad: {Ciudad}", ciudad);
_logger.LogWarning("Tiempo de espera agotado para {Ciudad}", ciudad);
_logger.LogError(ex, "Error al obtener datos del clima");
```

## Integración con Base de Datos (Futuro)

Para una futura integración con base de datos:

1. Instalar Entity Framework Core:

```bash
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
```

2. Agregar DbContext:

```csharp
public class ApplicationDbContext : DbContext
{
    public DbSet<WeatherCache> WeatherCache { get; set; }
}
```

3. Registrar en DI:

```csharp
services.AddDbContext<ApplicationDbContext>();
```

## Optimización de Rendimiento

### Estrategia de Caché

```csharp
private static readonly MemoryCache _cache = new();

public async Task<Weather> GetWeatherAsync(string ciudad)
{
    if (_cache.TryGetValue(ciudad, out var cached))
        return cached;

    var result = await _service.GetWeatherAsync(ciudad);
    _cache.Set(ciudad, result, TimeSpan.FromMinutes(10));
    return result;
}
```

### Carga Perezosa (Lazy Loading)

```csharp
private Lazy<IExchangeRateService> _exchangeService =
    new(() => new ExchangeRateService(...));
```

## Buenas Prácticas de Seguridad

1. Nunca hacer commit de claves de API en el repositorio
2. Usar secretos de usuario para desarrollo local:

```bash
dotnet user-secrets init
dotnet user-secrets set "ApiKeys:WeatherApiKey" "tu_clave"
```

3. Validar todas las entradas del usuario
4. Usar HTTPS para todas las llamadas a APIs
5. Implementar límite de tasa (rate limiting)
6. Mantener las dependencias actualizadas:

```bash
dotnet outdated
dotnet add package [paquete] --version latest
```

## Documentación

### Comentarios XML

```csharp
/// <summary>
/// Obtiene información del clima para una ciudad dada.
/// </summary>
/// <param name="ciudad">El nombre de la ciudad</param>
/// <returns>Datos del clima o null si no se encuentra</returns>
/// <exception cref="ArgumentException">Lanzado cuando la ciudad está vacía</exception>
public async Task<WeatherResponse?> GetWeatherByCityAsync(string ciudad)
{
    // implementación
}
```

## Recursos

- [Documentación de .NET](https://learn.microsoft.com/dotnet/)
- [Documentación de WPF](https://learn.microsoft.com/dotnet/desktop/wpf/)
- [Documentación de xUnit](https://xunit.net/)
- [API de OpenWeatherMap](https://openweathermap.org/api)
- [ExchangeRate-API](https://www.exchangerate-api.com)

## Integración Continua

### Ejemplo con GitHub Actions

```yaml
name: Compilar y Probar

on: [push, pull_request]

jobs:
  build:
    runs-on: windows-latest
    steps:
      - uses: actions/checkout@v3
      - uses: actions/setup-dotnet@v3
        with:
          dotnet-version: "8.0"
      - run: dotnet restore
      - run: dotnet build
      - run: dotnet test
```

---

Para preguntas adicionales o problemas, consultar el archivo principal README.md.
