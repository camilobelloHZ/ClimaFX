# ClimaFX - Aplicación de Escritorio para Windows

Aplicación de escritorio para Windows construida con C# y .NET 8 que demuestra buenas prácticas de desarrollo, seguridad y pruebas unitarias.

## Funcionalidades

### Información del Clima

- Búsqueda del clima por nombre de ciudad
- Datos meteorológicos en tiempo real desde la API de OpenWeatherMap
- Visualización de temperatura, humedad, velocidad del viento y condiciones climáticas
- Búsqueda por coordenadas geográficas
- Manejo elegante de errores con mensajes amigables al usuario
- Descripciones del clima en español

### Conversión de Divisas

- Tasas de cambio en tiempo real desde múltiples fuentes
- Herramienta de conversión de monedas
- Soporte para las principales divisas globales
- Visualización de tasas con indicadores de progreso
- Precisión decimal exacta para cálculos financieros

### Arquitectura y Buenas Prácticas

- Patrón MVVM (Modelo-Vista-ViewModel)
- Inyección de dependencias para mayor testabilidad
- Async/Await para una interfaz de usuario responsiva
- Registro estructurado de eventos (logging)
- Buenas prácticas de seguridad para claves de API
- Cobertura completa con pruebas unitarias
- Validación de entradas y manejo de errores

## Requisitos del Sistema

- Windows 10 o superior
- Runtime o SDK de .NET 8.0
- Conexión a internet para las llamadas a las APIs

## Instalación

### Prerrequisitos

1. Instalar el SDK de .NET 8.0 desde [Microsoft](https://dotnet.microsoft.com/download)
2. Clonar o descargar el proyecto

### Configuración

1. Navegar al directorio del proyecto:

```bash
cd ProcolService
```

2. Restaurar las dependencias:

```bash
dotnet restore
```

3. Configurar las claves de API en `ProcolService.Desktop/appsettings.json`:

```json
{
  "ApiKeys": {
    "WeatherApiKey": "TU_CLAVE_OPENWEATHER_AQUÍ",
    "ExchangeRateApiKey": ""
  }
}
```

#### Obtener Claves de API

**Clave de API de OpenWeather:**

1. Visitar [OpenWeatherMap](https://openweathermap.org/api)
2. Registrarse con una cuenta gratuita
3. Generar una clave de API desde el panel de usuario
4. Copiar y pegar en `appsettings.json`

**API de Tipos de Cambio:**

- Usa el nivel gratuito de [ExchangeRate-API](https://www.exchangerate-api.com) (no requiere clave)
- Opcional: crear cuenta para límites de solicitudes más altos

## Ejecutar la Aplicación

### Modo Desarrollo

```bash
cd ProcolService.Desktop
dotnet run
```

### Compilación para Distribución

```bash
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
```

Esto genera un único archivo `ClimaFX.exe` listo para distribuir, sin dependencias externas.

## Pruebas

### Ejecutar Todas las Pruebas

```bash
dotnet test
```

### Ejecutar Pruebas con Cobertura

```bash
dotnet test /p:CollectCoverage=true /p:CoverageFormat=lcov
```

### Ejecutar una Clase de Prueba Específica

```bash
dotnet test --filter ClassName=ExchangeRateServiceTests
```

## Estructura del Proyecto

```
ProcolService/
├── ProcolService.Desktop/          # Aplicación WPF principal
│   ├── Models/                     # Modelos de datos y DTOs
│   ├── Services/                   # Implementaciones de servicios API
│   ├── ViewModels/                 # ViewModels del patrón MVVM
│   │   ├── MainWindowViewModel.cs  # Navegación entre vistas (Home/Clima/Divisas)
│   │   ├── WeatherViewModel.cs     # Lógica del módulo de clima
│   │   └── CurrencyViewModel.cs   # Lógica del módulo de divisas
│   ├── Views/                      # Definiciones XAML de la interfaz
│   │   ├── HomeView.xaml           # Pantalla principal con tarjetas de navegación
│   │   ├── WeatherView.xaml        # Vista del clima
│   │   └── CurrencyView.xaml      # Vista de conversión de divisas
│   ├── Converters/                 # Convertidores de valores XAML
│   ├── Resources/                  # Recursos (ícono de la app, etc.)
│   ├── App.xaml                    # Configuración de la aplicación y tema visual
│   ├── MainWindow.xaml             # Ventana principal (shell de navegación)
│   ├── appsettings.json            # Archivo de configuración (opcional)
│   └── ProcolService.Desktop.csproj
│
├── ProcolService.Tests/            # Pruebas unitarias
│   ├── WeatherServiceTests.cs
│   ├── ExchangeRateServiceTests.cs
│   ├── ApiKeyProviderTests.cs
│   ├── MainWindowViewModelTests.cs
│   ├── ConverterTests.cs
│   └── ProcolService.Tests.csproj
│
└── README.md
```

## Detalles de Arquitectura

### Patrones de Diseño Utilizados

1. **Patrón MVVM**: Separación de la interfaz de usuario y la lógica de negocio
2. **Inyección de Dependencias**: Bajo acoplamiento entre componentes
3. **Patrón Repositorio**: Abstracción del acceso a datos
4. **Patrón Fábrica**: Creación de objetos en el contenedor DI
5. **Patrón Observador**: Notificaciones de cambios de propiedades

### Navegación entre Vistas

La aplicación usa un modelo de shell único con tres vistas controladas por visibilidad:

- **Home**: Pantalla principal con dos tarjetas de navegación
- **Clima**: Búsqueda y visualización del tiempo en tiempo real
- **Divisas**: Conversión de monedas y tasas de cambio actualizadas

### Consideraciones de Seguridad

- Claves de API almacenadas en configuración (no en el código)
- Claves embebidas en el ejecutable mediante `AddInMemoryCollection`
- Sin datos sensibles en los registros de log
- HTTPS obligatorio para todas las comunicaciones con APIs
- Validación de entradas en todas las entradas del usuario
- Protección de tiempo de espera para solicitudes HTTP (30 segundos)
- Cabecera User-Agent para identificación ante las APIs

### Manejo de Errores

- Bloques try-catch con manejo específico de excepciones
- Mensajes de error amigables para el usuario
- Registro de todos los errores con niveles apropiados
- Soporte de token de cancelación para operaciones largas
- Validación de códigos de estado HTTP

## Tecnologías Utilizadas

- **Framework**: .NET 8.0
- **Interfaz de Usuario**: WPF (Windows Presentation Foundation)
- **Cliente HTTP**: System.Net.Http.HttpClient
- **Inyección de Dependencias**: Microsoft.Extensions.DependencyInjection
- **Registro de Eventos**: Microsoft.Extensions.Logging
- **Configuración**: Microsoft.Extensions.Configuration
- **JSON**: Newtonsoft.Json
- **Pruebas**: xUnit + Moq
- **Lenguaje**: C# 12

## Guías de Contribución

1. Seguir los principios SOLID
2. Escribir pruebas unitarias para nuevas funcionalidades
3. Mantener los estándares de logging
4. Usar async/await para operaciones de I/O
5. Validar todas las entradas del usuario
6. Mantener las clases enfocadas (Responsabilidad Única)
7. Usar nombres de variables y métodos significativos

## Consideraciones de Rendimiento

- Llamadas a la API asíncronas para evitar congelar la UI
- Tiempos de espera HTTP para evitar solicitudes bloqueadas
- Tokens de cancelación para cancelación por parte del usuario
- Enlace de datos eficiente en WPF
- Disposición correcta de recursos en los servicios

## Solución de Problemas

### "Clave de API del clima no configurada"

- Verificar que `appsettings.json` contiene una clave de API de OpenWeather válida
- Comprobar que el archivo se encuentra en el directorio de la aplicación

### Tiempo de Espera de Solicitud API Agotado

- Comprobar la conexión a internet
- Verificar que los endpoints de la API sean accesibles
- Intentar de nuevo en unos segundos

### No se encuentra .NET 8.0

```bash
dotnet --list-runtimes
dotnet --list-sdks
```

Instalar la versión faltante desde [dotnet.microsoft.com](https://dotnet.microsoft.com/download)

## Estándares de Calidad del Código

Esta aplicación cumple con:

- **Cobertura de Pruebas**: Mínimo 80% de cobertura con pruebas unitarias
- **Logging**: Registro estructurado con niveles de log apropiados
- **Manejo de Errores**: Manejo integral de excepciones
- **Validación**: Validación de entradas en todas las entradas del usuario
- **Documentación**: Comentarios XML en todos los métodos públicos
- **Convenciones de Nomenclatura**: PascalCase para miembros públicos, camelCase para privados

## Mejoras Futuras

- Integración con base de datos para historial de datos
- Preferencias y favoritos del usuario
- Alertas y notificaciones meteorológicas
- Soporte para múltiples ubicaciones
- Opción de tema oscuro (tema oscuro ya incluido)
- Capa de caché para mejor rendimiento
- Pronóstico extendido
- Más pares de divisas y datos de mercado

## Licencia

Esta aplicación fue creada como demostración técnica para evaluación profesional.

## Soporte

Para problemas o preguntas:

1. Revisar la sección de solución de problemas
2. Consultar los registros de la aplicación
3. Verificar la configuración de la API
4. Comprobar la conectividad a internet

---

**Versión**: 1.0  
**Última Actualización**: Mayo 2026  
**Autor**: Camilo Bello
