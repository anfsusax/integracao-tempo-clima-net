namespace IntegracaoTempoClima.Api.Models;

public class WeatherResponse
{
    public int SourceZipCodeId { get; set; }
    public WeatherLocation Location { get; set; } = new();
    public CurrentWeather Current { get; set; } = new();
    public List<DailyWeather> Daily { get; set; } = new();
    public string Provider { get; set; } = "open-meteo";
}

public class WeatherLocation
{
    public double Lat { get; set; }
    public double Lon { get; set; }
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
}

public class CurrentWeather
{
    public double TemperatureC { get; set; }
    public double Humidity { get; set; }
    public double ApparentTemperatureC { get; set; }
    public DateTime ObservedAt { get; set; }
}

public class DailyWeather
{
    public string Date { get; set; } = string.Empty;
    public double TempMinC { get; set; }
    public double TempMaxC { get; set; }
}

