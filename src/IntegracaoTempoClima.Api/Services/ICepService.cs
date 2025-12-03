using IntegracaoTempoClima.Api.Models;

namespace IntegracaoTempoClima.Api.Services;

public interface ICepService
{
    Task<CepResponse> GetCepAsync(string zipCode, CancellationToken cancellationToken = default);
}

