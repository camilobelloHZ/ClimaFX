# Guía de Seguridad y Despliegue

## Buenas Prácticas de Seguridad

### 1. Gestión de Claves de API

#### NO hacer:

```csharp
// MAL: Claves hardcodeadas visibles
const string API_KEY = "sk_live_1234567890abcdef";

// MAL: Claves en los logs
_logger.LogInformation($"Usando clave de API: {apiKey}");

// MAL: Claves en el control de versiones
"weatherApiKey": "pk.eyJ1IjoibWVzIiwiYSI6ImNsMGE..."
```

#### SÍ hacer:

```csharp
// BIEN: Basado en configuración
var apiKey = _configuration["ApiKeys:WeatherApiKey"];

// BIEN: Secretos de usuario para desarrollo
dotnet user-secrets set "ApiKeys:WeatherApiKey" "tu_clave"

// BIEN: Variables de entorno para producción
var apiKey = Environment.GetEnvironmentVariable("WEATHER_API_KEY");

// BIEN: Proveedores de configuración seguros
services.AddKeyVault(configuration);
```

#### Enfoque actual de ClimaFX:

La aplicación usa `AddInMemoryCollection` para embeber las claves por defecto directamente en el ejecutable, con soporte para sobrescribirlas mediante un `appsettings.json` opcional:

```csharp
var defaults = new Dictionary<string, string?>
{
    ["ApiKeys:WeatherApiKey"]      = "clave_por_defecto",
    ["ApiKeys:ExchangeRateApiKey"] = "",
};
var configuration = new ConfigurationBuilder()
    .AddInMemoryCollection(defaults)
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
    .Build();
```

### 2. Validación de Entradas

```csharp
// Validar la entrada del usuario
public async Task<WeatherResponse> GetWeatherAsync(string ciudad)
{
    if (string.IsNullOrWhiteSpace(ciudad))
        throw new ArgumentException("La ciudad no puede estar vacía");

    if (ciudad.Length > 100)
        throw new ArgumentException("El nombre de la ciudad es demasiado largo");

    // Eliminar caracteres potencialmente peligrosos
    var sanitized = Regex.Replace(ciudad, @"[^a-zA-ZáéíóúÁÉÍÓÚñÑüÜ\s-]", "");

    return await _service.GetWeatherAsync(sanitized);
}
```

### 3. HTTPS y SSL/TLS

```csharp
// Obligar el uso de HTTPS
public void ConfigureHttpClient(HttpClientBuilder builder)
{
    builder.ConfigureHttpClient(client =>
    {
        client.Timeout = TimeSpan.FromSeconds(30);
        // Solo permitir HTTPS
        if (client.BaseAddress?.Scheme != Uri.UriSchemeHttps)
            throw new InvalidOperationException("Se requiere HTTPS");
    });
}
```

### 4. Limitación de Tasa (Rate Limiting)

```csharp
public class RateLimitingService
{
    private readonly Dictionary<string, Queue<DateTime>> _requests = new();
    private const int MaxSolicitudes = 100;
    private const int VentanaSegundos = 60;

    public bool EstaPermitido(string userId)
    {
        if (!_requests.ContainsKey(userId))
            _requests[userId] = new Queue<DateTime>();

        var userRequests = _requests[userId];
        var ahora = DateTime.UtcNow;

        // Eliminar solicitudes antiguas fuera de la ventana
        while (userRequests.Count > 0 &&
               (ahora - userRequests.Peek()).TotalSeconds > VentanaSegundos)
            userRequests.Dequeue();

        if (userRequests.Count >= MaxSolicitudes)
            return false;

        userRequests.Enqueue(ahora);
        return true;
    }
}
```

### 5. Divulgación de Información de Errores

```csharp
// MAL: Expone detalles sensibles del error
catch (Exception ex)
{
    return BadRequest($"Error de base de datos: {ex.Message} en {ex.StackTrace}");
}

// BIEN: Mensajes de error amigables al usuario
catch (Exception ex)
{
    _logger.LogError(ex, "Error al procesar la solicitud");
    return BadRequest("Ocurrió un error. Por favor, intente de nuevo más tarde.");
}
```

### 6. Cifrado de Datos

```csharp
// Para almacenamiento de datos sensibles
public class EncryptionService
{
    public string Encrypt(string textoPlano)
    {
        using (var aes = Aes.Create())
        {
            // Inicializar con clave e IV apropiados
            var encryptor = aes.CreateEncryptor(key, iv);
            using (var ms = new MemoryStream())
            {
                using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                {
                    using (var sw = new StreamWriter(cs))
                    {
                        sw.Write(textoPlano);
                    }
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }
    }
}
```

### 7. Actualización de Dependencias

```bash
# Verificar paquetes desactualizados
dotnet outdated

# Actualizar un paquete específico
dotnet add package Newtonsoft.Json --version latest

# Actualizar todos los paquetes
dotnet upgrade --include-prerelease
```

### 8. Gestión de Secretos

#### Secretos de Usuario (Desarrollo)

```bash
# Inicializar los secretos del proyecto
dotnet user-secrets init

# Establecer un secreto
dotnet user-secrets set "ApiKeys:WeatherApiKey" "tu_clave_aquí"

# Listar secretos
dotnet user-secrets list

# Limpiar secretos
dotnet user-secrets clear
```

#### Azure Key Vault (Producción)

```csharp
var builder = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .AddAzureKeyVault(
        new Uri("https://tu-vault.vault.azure.net/"),
        new DefaultAzureCredential());

var configuration = builder.Build();
```

## Guía de Despliegue

### 1. Lista de Verificación Pre-Despliegue

- [ ] Todas las pruebas pasan: `dotnet test`
- [ ] Sin secretos o datos sensibles hardcodeados
- [ ] Todas las dependencias actualizadas
- [ ] Código revisado y documentado
- [ ] Análisis de seguridad completado
- [ ] Manejo de errores comprehensivo
- [ ] Logging configurado apropiadamente

### 2. Creación de Instalador para Windows

Instalar WiX Toolset:

```bash
choco install wixtoolset -y
```

Crear XML del instalador (`Setup.wxs`):

```xml
<Product Id="*" Name="ClimaFX" Language="3082" Version="1.0.0.0">
    <Package InstallerVersion="200" Compressed="yes" />
    <Media Id="1" Cabinet="ProgramFiles.cab" EmbedCab="yes" />

    <Feature Id="ProductFeature" Title="ClimaFX" Level="1">
        <ComponentRef Id="ApplicationBinary" />
    </Feature>
</Product>
```

### 3. Ejecutable de Archivo Único

```bash
# Crear ejecutable autónomo de archivo único
dotnet publish -c Release -r win-x64 `
    --self-contained `
    -p:PublishSingleFile=true `
    -p:SelfContained=true `
    -o ./release

# Resultado: ClimaFX.exe (único archivo, ~174 MB, sin dependencias)
```

### 4. Configuración para Producción

Crear `appsettings.json` junto al ejecutable (opcional):

```json
{
  "ApiKeys": {
    "WeatherApiKey": "TU_CLAVE_REAL_AQUÍ",
    "ExchangeRateApiKey": ""
  },
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft": "Error"
    }
  }
}
```

Si el archivo no existe, se usan los valores embebidos en el ejecutable.

### 5. Despliegue con Docker (Opcional)

Crear `Dockerfile`:

```dockerfile
FROM mcr.microsoft.com/windows/servercore:ltsc2022 AS runtime
RUN powershell -NoProfile -Command \
    wget https://aka.ms/dotnet/8.0.0-windowsdesktop-runtime.exe -OutFile dotnet-runtime.exe ; \
    .\dotnet-runtime.exe /install /quiet ; \
    Remove-Item dotnet-runtime.exe -Force

COPY ./release /app
WORKDIR /app
ENTRYPOINT ["ClimaFX.exe"]
```

```bash
# Compilar la imagen
docker build -t climafx:latest .

# Ejecutar el contenedor
docker run -e WEATHER_API_KEY="tu_clave" climafx:latest
```

### 6. Pruebas de Rendimiento

```bash
# Crear prueba de carga
dotnet add package NBomber
```

```csharp
// LoadTest.cs
var scenario = Scenario.Create("busqueda_clima", async context =>
{
    var response = await _weatherService.GetWeatherByCityAsync("Bogotá");
    return response != null
        ? Response.Ok()
        : Response.Fail();
});
```

### 7. Monitoreo y Logging

Configuración de logging para producción:

```csharp
services.AddLogging(builder =>
{
    builder.ClearProviders();
    builder.AddConsole();
    builder.AddFile("logs/app_{Date}.log");
    builder.AddApplicationInsights(instrumentationKey);
});
```

### 8. Gestión de Versiones

Usar versionado semántico en `.csproj`:

```xml
<PropertyGroup>
    <Version>1.0.0</Version>
    <AssemblyVersion>1.0.0.0</AssemblyVersion>
    <FileVersion>1.0.0.0</FileVersion>
</PropertyGroup>
```

### 9. Procedimientos de Reversión

```powershell
# Mantener respaldo de la versión anterior
Copy-Item -Path "C:\Archivos de Programa\ClimaFX" `
         -Destination "C:\Archivos de Programa\ClimaFX.backup" -Recurse

# Desplegar la nueva versión
Copy-Item -Path ".\release\*" -Destination "C:\Archivos de Programa\ClimaFX" -Recurse -Force

# Revertir si es necesario
Remove-Item -Path "C:\Archivos de Programa\ClimaFX" -Recurse
Rename-Item -Path "C:\Archivos de Programa\ClimaFX.backup" `
           -NewName "ClimaFX"
```

## Lista de Verificación de Auditoría de Seguridad

- [ ] Sin claves de API hardcodeadas
- [ ] Toda la entrada del usuario validada
- [ ] HTTPS obligatorio para llamadas a APIs
- [ ] Datos sensibles no registrados en logs
- [ ] Mensajes de error genéricos (sin stack traces)
- [ ] Dependencias actualizadas
- [ ] Pruebas unitarias cubriendo escenarios de seguridad
- [ ] Sin vulnerabilidades de inyección SQL (N/A para esta app)
- [ ] Sin vulnerabilidades XSS en XAML (N/A para esta app)
- [ ] Limitación de tasa implementada
- [ ] Protección de tiempo de espera en su lugar
- [ ] Cifrado de datos para campos sensibles
- [ ] Logging de auditoría para operaciones críticas

## Respuesta a Incidentes

### Si la Clave de API es Comprometida

1. Revocar inmediatamente la clave comprometida
2. Generar una nueva clave de API
3. Actualizar las instancias desplegadas
4. Monitorear actividad sospechosa
5. Revisar logs para detectar acceso no autorizado
6. Actualizar la documentación de seguridad

### Límite de Tasa de API Excedido

```csharp
public class ApiClientService
{
    private int _solicitudesRestantes = 100;
    private DateTime _tiempoReset = DateTime.UtcNow.AddHours(1);

    public async Task<T> MakeSolicitudAsync<T>(string endpoint)
    {
        if (_solicitudesRestantes <= 0 && DateTime.UtcNow < _tiempoReset)
        {
            throw new InvalidOperationException(
                $"Límite de tasa excedido. Reinicia a las {_tiempoReset}");
        }

        var response = await _httpClient.GetAsync(endpoint);

        if (response.Headers.Contains("X-RateLimit-Remaining"))
        {
            _solicitudesRestantes = int.Parse(
                response.Headers.GetValues("X-RateLimit-Remaining").First());
        }

        return JsonConvert.DeserializeObject<T>(
            await response.Content.ReadAsStringAsync());
    }
}
```

## Cumplimiento Normativo

- **GDPR**: No se almacenan ni procesan datos personales
- **CCPA**: Sin recopilación de datos de usuarios
- **PCI DSS**: Sin procesamiento de pagos
- **SOC 2**: Logging de auditoría implementado

---

**Última Actualización**: Mayo 2026  
**Nivel de Seguridad**: Listo para Producción
