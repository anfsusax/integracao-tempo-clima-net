using IntegracaoTempoClima.Api.Models;

namespace IntegracaoTempoClima.Api.Services;

public interface IWeatherService
{
    Task<List<WeatherResponse>> GetWeatherForSavedZipCodesAsync(int days, CancellationToken cancellationToken = default);
}

