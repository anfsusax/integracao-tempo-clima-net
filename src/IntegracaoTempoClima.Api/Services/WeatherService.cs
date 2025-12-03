using IntegracaoTempoClima.Api.Models;
using IntegracaoTempoClima.Api.Models.ExternalApis;
using IntegracaoTempoClima.Infrastructure.Data;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace IntegracaoTempoClima.Api.Services;

public class WeatherService : IWeatherService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<WeatherService> _logger;
    private readonly IZipCodeRepository _zipCodeRepository;
    private readonly IMemoryCache _cache;
    private readonly IConfiguration _configuration;

    public WeatherService(
        HttpClient httpClient,
        ILogger<WeatherService> logger,
        IZipCodeRepository zipCodeRepository,
        IMemoryCache cache,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _logger = logger;
        _zipCodeRepository = zipCodeRepository;
        _cache = cache;
        _configuration = configuration;
    }

    public async Task<List<WeatherResponse>> GetWeatherForSavedZipCodesAsync(int days, CancellationToken cancellationToken = default)
    {
        if (days < 1 || days > 7)
        {
            throw new ArgumentException("Days deve estar entre 1 e 7", nameof(days));
        }

        var savedZipCodes = await _zipCodeRepository.GetAllOrderedByCreatedAtDescAsync(cancellationToken);

        if (!savedZipCodes.Any())
        {
            throw new InvalidOperationException("Nenhum CEP salvo encontrado");
        }

        var results = new List<WeatherResponse>();

        foreach (var zipCode in savedZipCodes)
        {
            try
            {
                var weather = await GetWeatherForZipCodeAsync(zipCode, days, cancellationToken);
                results.Add(weather);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao buscar clima para CEP {ZipCode} (ID: {Id})", zipCode.ZipCode, zipCode.Id);
            }
        }

        return results;
    }

    private async Task<WeatherResponse> GetWeatherForZipCodeAsync(
        ZipCodeEntity zipCode,
        int days,
        CancellationToken cancellationToken)
    {
        double lat, lon;

        if (zipCode.Lat.HasValue && zipCode.Lon.HasValue)
        {
            lat = zipCode.Lat.Value;
            lon = zipCode.Lon.Value;
        }
        else
        {
            var coordinates = await GeocodeCityAsync(zipCode.City, zipCode.State, cancellationToken);
            lat = coordinates.Lat;
            lon = coordinates.Lon;
        }

        var cacheKey = $"weather:{lat}:{lon}:{days}";
        
        if (_cache.TryGetValue(cacheKey, out WeatherResponse? cached))
        {
            _logger.LogInformation("Retornando clima do cache para {Lat}, {Lon}", lat, lon);
            cached!.SourceZipCodeId = zipCode.Id;
            cached.Location.City = zipCode.City;
            cached.Location.State = zipCode.State;
            return cached;
        }

        var forecast = await GetForecastAsync(lat, lon, days, cancellationToken);

        var weatherResponse = new WeatherResponse
        {
            SourceZipCodeId = zipCode.Id,
            Location = new WeatherLocation
            {
                Lat = lat,
                Lon = lon,
                City = zipCode.City,
                State = zipCode.State
            },
            Current = new CurrentWeather
            {
                TemperatureC = forecast.Current?.Temperature2m ?? 0,
                Humidity = (forecast.Current?.RelativeHumidity2m ?? 0) / 100.0,
                ApparentTemperatureC = forecast.Current?.ApparentTemperature ?? 0,
                ObservedAt = DateTime.TryParse(forecast.Current?.Time, out var time) 
                    ? time.ToUniversalTime() 
                    : DateTime.UtcNow
            },
            Daily = forecast.Daily?.Time
                .Select((date, index) => new DailyWeather
                {
                    Date = date,
                    TempMinC = index < forecast.Daily.Temperature2mMin.Count 
                        ? forecast.Daily.Temperature2mMin[index] 
                        : 0,
                    TempMaxC = index < forecast.Daily.Temperature2mMax.Count 
                        ? forecast.Daily.Temperature2mMax[index] 
                        : 0
                })
                .ToList() ?? new List<DailyWeather>(),
            Provider = "open-meteo"
        };

        var ttlMinutes = _configuration.GetValue<int>("Cache:WeatherTtlMinutes", 10);
        _cache.Set(cacheKey, weatherResponse, TimeSpan.FromMinutes(ttlMinutes));

        return weatherResponse;
    }

    private async Task<OpenMeteoForecastResponse> GetForecastAsync(
        double lat,
        double lon,
        int days,
        CancellationToken cancellationToken)
    {
        var baseUrl = _configuration["ExternalApis:OpenMeteo:ForecastUrl"] 
            ?? "https://api.open-meteo.com/v1/forecast";
        
        var url = $"{baseUrl}?latitude={lat}&longitude={lon}&current=temperature_2m,relative_humidity_2m,apparent_temperature&daily=temperature_2m_max,temperature_2m_min&timezone=America/Sao_Paulo&forecast_days={days}";
        
        _logger.LogInformation("Consultando Open-Meteo Forecast: {Url}", url);

        var response = await _httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        var forecast = JsonSerializer.Deserialize<OpenMeteoForecastResponse>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (forecast == null)
        {
            throw new InvalidOperationException("Resposta inválida do Open-Meteo");
        }

        return forecast;
    }

    private async Task<(double Lat, double Lon)> GeocodeCityAsync(
        string city,
        string state,
        CancellationToken cancellationToken)
    {
        var baseUrl = _configuration["ExternalApis:OpenMeteo:GeocodingUrl"] 
            ?? "https://geocoding-api.open-meteo.com/v1/search";
        
        var query = $"{city}, {state}, Brazil";
        var url = $"{baseUrl}?name={Uri.EscapeDataString(query)}&count=1";
        
        _logger.LogInformation("Geocodificando: {Url}", url);

        var response = await _httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        var geocoding = JsonSerializer.Deserialize<OpenMeteoGeocodingResponse>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (geocoding?.Results == null || !geocoding.Results.Any())
        {
            throw new InvalidOperationException($"Não foi possível geocodificar {city}, {state}");
        }

        var result = geocoding.Results.First();
        return (result.Latitude, result.Longitude);
    }
}

