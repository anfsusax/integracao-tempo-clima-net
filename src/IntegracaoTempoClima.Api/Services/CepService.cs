using IntegracaoTempoClima.Api.Models;
using IntegracaoTempoClima.Api.Models.ExternalApis;
using Microsoft.Extensions.Options;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace IntegracaoTempoClima.Api.Services;

public class CepService : ICepService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<CepService> _logger;
    private readonly ExternalApisConfig _config;

    public CepService(
        HttpClient httpClient,
        ILogger<CepService> logger,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _logger = logger;
        _config = configuration.GetSection("ExternalApis").Get<ExternalApisConfig>() ?? new();
    }

    public async Task<CepResponse> GetCepAsync(string zipCode, CancellationToken cancellationToken = default)
    {
        var normalizedZipCode = NormalizeZipCode(zipCode);
        
        if (!IsValidZipCode(normalizedZipCode))
        {
            throw new ArgumentException("CEP deve conter 8 dígitos.", nameof(zipCode));
        }

        try
        {
            return await TryBrasilApiAsync(normalizedZipCode, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Falha ao consultar BrasilAPI para CEP {ZipCode}, tentando ViaCEP", normalizedZipCode);
            
            try
            {
                return await TryViaCepAsync(normalizedZipCode, cancellationToken);
            }
            catch (Exception fallbackEx)
            {
                _logger.LogError(fallbackEx, "Falha ao consultar ViaCEP para CEP {ZipCode}", normalizedZipCode);
                throw new HttpRequestException($"CEP {normalizedZipCode} não encontrado em nenhum provedor.", fallbackEx);
            }
        }
    }

    private async Task<CepResponse> TryBrasilApiAsync(string zipCode, CancellationToken cancellationToken)
    {
        var url = $"{_config.BrasilApi?.BaseUrl}/{zipCode}";
        _logger.LogInformation("Consultando BrasilAPI: {Url}", url);

        var response = await _httpClient.GetAsync(url, cancellationToken);
        
        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"BrasilAPI retornou {response.StatusCode}");
        }

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        var brasilApiResponse = JsonSerializer.Deserialize<BrasilApiResponse>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (brasilApiResponse == null)
        {
            throw new InvalidOperationException("Resposta inválida da BrasilAPI");
        }

        _logger.LogInformation("CEP {ZipCode} encontrado via BrasilAPI", zipCode);

        return MapBrasilApiToResponse(brasilApiResponse, zipCode);
    }

    private async Task<CepResponse> TryViaCepAsync(string zipCode, CancellationToken cancellationToken)
    {
        var url = $"{_config.ViaCep?.BaseUrl}/{zipCode}/json";
        _logger.LogInformation("Consultando ViaCEP: {Url}", url);

        var response = await _httpClient.GetAsync(url, cancellationToken);
        
        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"ViaCEP retornou {response.StatusCode}");
        }

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        var viaCepResponse = JsonSerializer.Deserialize<ViaCepResponse>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (viaCepResponse == null || viaCepResponse.Erro == true)
        {
            throw new HttpRequestException("CEP não encontrado no ViaCEP");
        }

        _logger.LogInformation("CEP {ZipCode} encontrado via ViaCEP", zipCode);

        return MapViaCepToResponse(viaCepResponse, zipCode);
    }

    private static CepResponse MapBrasilApiToResponse(BrasilApiResponse source, string zipCode)
    {
        return new CepResponse
        {
            ZipCode = zipCode,
            Street = source.Street,
            District = source.Neighborhood,
            City = source.City,
            State = source.State,
            Location = source.Location?.Coordinates != null
                ? new Location
                {
                    Lat = source.Location.Coordinates.Latitude,
                    Lon = source.Location.Coordinates.Longitude
                }
                : null,
            Provider = "brasilapi"
        };
    }

    private static CepResponse MapViaCepToResponse(ViaCepResponse source, string zipCode)
    {
        return new CepResponse
        {
            ZipCode = zipCode,
            Street = source.Logradouro,
            District = source.Bairro,
            City = source.Localidade,
            State = source.Uf,
            Ibge = source.Ibge,
            Provider = "viacep"
        };
    }

    private static string NormalizeZipCode(string zipCode)
    {
        return Regex.Replace(zipCode, @"[^\d]", "");
    }

    private static bool IsValidZipCode(string zipCode)
    {
        return zipCode.Length == 8 && zipCode.All(char.IsDigit);
    }

    private class ExternalApisConfig
    {
        public BrasilApiConfig? BrasilApi { get; set; }
        public ViaCepConfig? ViaCep { get; set; }
    }

    private class BrasilApiConfig
    {
        public string? BaseUrl { get; set; }
    }

    private class ViaCepConfig
    {
        public string? BaseUrl { get; set; }
    }
}

