# Guía de Inicio Rápido

## Configuración en 5 Minutos

### Paso 1: Instalar .NET 8.0

```bash
# Descargar e instalar desde: https://dotnet.microsoft.com/download/dotnet/8.0
# Verificar la instalación
dotnet --version  # Debe mostrar 8.0.x
```

### Paso 2: Obtener la Clave de API (Opcional)

La aplicación incluye una clave de API embebida por defecto. Si deseas usar tu propia clave:

1. Visitar [OpenWeatherMap](https://openweathermap.org/api)
2. Registrarse con una cuenta gratuita
3. Generar una clave de API desde el panel de usuario
4. Copiar la clave

### Paso 3: Configurar la Aplicación (Opcional)

Si quieres usar tu propia clave de API, crea el archivo `appsettings.json` en la misma carpeta que el ejecutable:

```json
{
  "ApiKeys": {
    "WeatherApiKey": "abc123def456ghi789jkl",
    "ExchangeRateApiKey": ""
  }
}
```

Si no creas este archivo, la aplicación usará la clave embebida por defecto.

### Paso 4: Ejecutar la Aplicación

#### Opción A: Ejecutable directo (distribución)

```bash
# Publicar como un único .exe autónomo
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -o ./release

# Ejecutar
.\release\ClimaFX.exe
```

#### Opción B: Modo desarrollo

```bash
# Restaurar paquetes
dotnet restore

# Ejecutar en modo debug
dotnet run --project ProcolService.Desktop

# O ejecutar las pruebas
dotnet test
```

## Primer Uso

### Pantalla Principal (Home)

Al abrir la aplicación verás la pantalla de inicio con dos tarjetas:
- **🌤 Clima** — para consultar el tiempo en cualquier ciudad
- **💱 Divisas** — para convertir entre diferentes monedas

Haz clic en la tarjeta deseada para acceder a cada funcionalidad. Usa el botón **← Inicio** en la cabecera para volver al menú principal.

### Vista del Clima

1. Escribe el nombre de una ciudad (ej. "Bogotá", "Madrid", "New York")
2. Presiona **Buscar** o la tecla **Enter**
3. Visualiza los datos del clima en tiempo real: temperatura, sensación térmica, humedad, viento y condición del cielo en español

### Vista de Divisas

1. Escribe el código de la moneda de origen (ej. `USD`, `EUR`, `COP`)
2. Escribe el código de la moneda de destino
3. Escribe el monto a convertir
4. Presiona **Convertir** o la tecla **Enter**
5. Visualiza el resultado de la conversión
6. Consulta las tasas comunes más usadas en la sección inferior

## Solución Rápida de Problemas

### Error: "Clave de API del clima no configurada"

```
Acción: Verificar que appsettings.json tiene una clave de API válida
Archivo: ProcolService.Desktop/appsettings.json
```

### Error: ".NET 8.0 no encontrado"

```bash
# Verificar versiones instaladas
dotnet --list-runtimes

# Descargar desde: https://dotnet.microsoft.com/download
```

### La aplicación no inicia

```bash
# Limpiar y recompilar
dotnet clean
dotnet restore
dotnet build
```

## Estructura del Proyecto (Archivos Clave)

```
ProcolService/
├── README.md                        <- Documentación principal
├── DEVELOPMENT.md                   <- Guía de desarrollo
├── SECURITY.md                      <- Prácticas de seguridad
├── ARCHITECTURE.md                  <- Diseño del sistema
│
├── ProcolService.sln                <- Archivo de solución (abrir en Visual Studio)
│
├── ProcolService.Desktop/           <- Aplicación principal
│   ├── appsettings.json             <- Configuración (opcional, anula valores embebidos)
│   ├── App.xaml / App.xaml.cs       <- Configuración de la app y DI
│   ├── MainWindow.xaml              <- Shell de navegación
│   ├── Views/                       <- HomeView, WeatherView, CurrencyView
│   ├── ViewModels/                  <- Lógica MVVM de cada vista
│   └── ProcolService.Desktop.csproj <- Archivo de proyecto
│
└── ProcolService.Tests/             <- Pruebas unitarias
    ├── WeatherServiceTests.cs
    ├── ExchangeRateServiceTests.cs
    └── ProcolService.Tests.csproj
```

## Comandos Esenciales

```bash
# Compilar
dotnet build

# Ejecutar en modo debug
dotnet run --project ProcolService.Desktop

# Probar
dotnet test

# Compilar para distribución
dotnet publish -c Release -o ./publish

# Ejecutable único autónomo
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -o ./release
```

## Próximos Pasos

1. **Familiarizarse con la App**
   - Ejecutar la aplicación
   - Probar la búsqueda del clima
   - Probar la conversión de divisas
   - Revisar la estructura del código

2. **Explorar las Funcionalidades**
   - Probar el manejo de errores con entradas inválidas
   - Verificar la responsividad de la UI
   - Revisar la salida del logging

3. **Entender la Arquitectura**
   - Leer ARCHITECTURE.md
   - Rastrear el flujo del código desde la UI hasta la API
   - Revisar las implementaciones de los servicios

4. **Ejecutar las Pruebas**

   ```bash
   dotnet test
   ```

5. **Estudiar el Código**
   - Comenzar con MainWindow.xaml (Interfaz de Usuario)
   - Pasar a MainWindowViewModel.cs (Navegación)
   - Ver WeatherViewModel.cs (Lógica del clima)
   - Revisar WeatherService.cs (Llamadas a la API)

## Funcionalidades Clave para Demostrar

1. **Arquitectura MVVM Profesional**
   - Separación limpia de responsabilidades
   - Arquitectura Vista ↔ ViewModel ↔ Servicio

2. **Manejo Robusto de Errores**
   - Manejo de errores de red
   - Validación de entradas
   - Mensajes de error amigables al usuario

3. **Pruebas Completas**
   - Pruebas unitarias con mocking
   - Cobertura de pruebas para servicios
   - Pruebas de ViewModels

4. **Buenas Prácticas de Seguridad**
   - Secretos basados en configuración
   - Validación de entradas
   - HTTPS para llamadas a APIs
   - Sin datos sensibles en los logs

5. **Funcionalidades Modernas de C#**
   - Patrones async/await
   - Tipos de referencia nulos
   - Coincidencia de patrones (pattern matching)
   - Records y tuplas

6. **Inyección de Dependencias**
   - Registro de servicios
   - Diseño basado en interfaces
   - Arquitectura testable

## Puntos de Conversación para Entrevista

- Explicar el patrón MVVM y por qué se usa
- Explicar cómo fluyen los datos desde la UI hasta la API
- Hablar sobre la estrategia de manejo de errores
- Explicar el enfoque de pruebas y la cobertura
- Discutir las consideraciones de seguridad
- Hablar sobre las opciones de escalabilidad
- Explicar el truco de DataContext en sub-vistas WPF (el problema de visibilidad en el shell de navegación)

## Ejemplos de Respuesta de las APIs

### Respuesta del Clima

```json
{
  "name": "Bogotá",
  "main": {
    "temp": 15.5,
    "feels_like": 14.2,
    "humidity": 72,
    "temp_min": 13.0,
    "temp_max": 17.0
  },
  "wind": {
    "speed": 3.5
  },
  "weather": [
    { "description": "cielo claro" }
  ]
}
```

### Respuesta de Tipos de Cambio

```json
{
  "base_code": "USD",
  "conversion_rates": {
    "EUR": 0.92,
    "GBP": 0.79,
    "COP": 4100.5
  }
}
```

## Notas de Rendimiento

- La aplicación responde inmediatamente a la entrada del usuario
- Las operaciones largas son asíncronas (no bloquea la UI)
- Las llamadas a la API tienen un tiempo de espera de 30 segundos
- Enlace de datos eficiente con WPF

## Obtener Ayuda

1. Revisar README.md para documentación detallada
2. Consultar DEVELOPMENT.md para problemas de configuración
3. Leer SECURITY.md para preguntas de seguridad
4. Revisar ARCHITECTURE.md para preguntas de diseño
5. Ver los archivos de prueba para ejemplos de uso

## Consejos para Visual Studio

Si usas Visual Studio 2022:

- Abrir ProcolService.sln
- Establecer ProcolService.Desktop como proyecto de inicio
- Presionar F5 para ejecutar con depuración
- Usar Depurar → Excepciones para interrumpir en excepciones
- Usar Depurar → Ventanas → Salida para ver los logs

## Preguntas Frecuentes

**P: ¿Dónde agrego mi clave de API?**  
R: Crea el archivo `appsettings.json` junto al ejecutable con tu clave. No es obligatorio si usas la clave embebida.

**P: ¿Cómo ejecuto las pruebas?**  
R: Comando: `dotnet test`

**P: ¿Puedo modificar la interfaz de usuario?**  
R: ¡Sí! Edita los archivos `.xaml` en la carpeta `Views/` para cambios en la UI.

**P: ¿Cómo agrego nuevos servicios?**  
R: Crea una nueva interfaz en `Services/`, impleméntala y regístrala en `App.xaml.cs`.

**P: ¿Está lista para producción?**  
R: Sí, incluye seguridad, manejo de errores, pruebas y logging.

**P: ¿Puedo distribuirla como un único archivo?**  
R: Sí. Usa `dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true` para obtener un único `ClimaFX.exe`.

---

**¿Listo para empezar?** Comienza con:

```bash
cd ProcolService
dotnet restore
dotnet run --project ProcolService.Desktop
```

¡Disfruta explorando la aplicación!
