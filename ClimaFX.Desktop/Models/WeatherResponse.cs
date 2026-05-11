using Newtonsoft.Json;

namespace ClimaFX.Desktop.Models;

public class WeatherResponse
{
    [JsonProperty("coord")]
    public Coordinates? Coordinates { get; set; }

    [JsonProperty("weather")]
    public List<Weather>? Weather { get; set; }

    [JsonProperty("main")]
    public MainWeatherData? MainData { get; set; }

    public int Visibility { get; set; }

    [JsonProperty("wind")]
    public Wind? Wind { get; set; }

    public Clouds? Clouds { get; set; }

    [JsonProperty("dt")]
    public long Timestamp { get; set; }

    [JsonProperty("sys")]
    public SystemInfo? SystemInfo { get; set; }

    public int Timezone { get; set; }

    [JsonProperty("id")]
    public int Id { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("cod")]
    public int CodResponse { get; set; }
}

public class Coordinates
{
    [JsonProperty("lon")]
    public double Longitude { get; set; }

    [JsonProperty("lat")]
    public double Latitude { get; set; }
}

public class Weather
{
    public int Id { get; set; }
    public string? Main { get; set; }
    public string? Description { get; set; }
    public string? Icon { get; set; }
}

public class MainWeatherData
{
    [JsonProperty("temp")]
    public double Temperature { get; set; }

    [JsonProperty("feels_like")]
    public double FeelsLike { get; set; }

    [JsonProperty("temp_min")]
    public double TemperatureMin { get; set; }

    [JsonProperty("temp_max")]
    public double TemperatureMax { get; set; }

    public int Pressure { get; set; }
    public int Humidity { get; set; }
}

public class Wind
{
    public double Speed { get; set; }

    [JsonProperty("deg")]
    public int Degree { get; set; }

    public double? Gust { get; set; }
}

public class Clouds
{
    public int Cloudiness { get; set; }
}

public class SystemInfo
{
    public int Type { get; set; }
    public int Id { get; set; }
    public string? Country { get; set; }
    public long Sunrise { get; set; }
    public long Sunset { get; set; }
}

