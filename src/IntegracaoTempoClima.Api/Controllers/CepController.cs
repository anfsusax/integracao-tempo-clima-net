using IntegracaoTempoClima.Api.Models;
using IntegracaoTempoClima.Api.Services;
using IntegracaoTempoClima.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace IntegracaoTempoClima.Api.Controllers;

[ApiController]
[Route("cep")]
public class CepController : ControllerBase
{
    private readonly ICepService _cepService;
    private readonly IZipCodeRepository _zipCodeRepository;
    private readonly ILogger<CepController> _logger;

    public CepController(
        ICepService cepService,
        IZipCodeRepository zipCodeRepository,
        ILogger<CepController> logger)
    {
        _cepService = cepService;
        _zipCodeRepository = zipCodeRepository;
        _logger = logger;
    }

    [HttpGet("{zipCode}")]
    [ProducesResponseType(typeof(CepResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CepResponse>> GetCep(string zipCode, CancellationToken cancellationToken)
    {
        var normalizedZipCode = NormalizeZipCode(zipCode);

        if (!IsValidZipCode(normalizedZipCode))
        {
            return Problem(
                detail: "CEP deve conter 8 dígitos.",
                statusCode: StatusCodes.Status400BadRequest,
                title: "CEP inválido",
                type: "https://errors.integracaotempoclima/invalid-cep"
            );
        }

        try
        {
            var result = await _cepService.GetCepAsync(normalizedZipCode, cancellationToken);
            _logger.LogInformation("CEP {ZipCode} consultado com sucesso via {Provider}", normalizedZipCode, result.Provider);
            return Ok(result);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "CEP {ZipCode} não encontrado", normalizedZipCode);
            return Problem(
                detail: $"CEP {normalizedZipCode} não encontrado em nenhum provedor.",
                statusCode: StatusCodes.Status404NotFound,
                title: "CEP não encontrado",
                type: "https://errors.integracaotempoclima/cep-not-found"
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao consultar CEP {ZipCode}", normalizedZipCode);
            throw;
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(ZipCodeSavedResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ZipCodeSavedResponse>> SaveCep(
        [FromBody] CepRequest request,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var normalizedZipCode = NormalizeZipCode(request.ZipCode);

        if (!IsValidZipCode(normalizedZipCode))
        {
            return Problem(
                detail: "CEP deve conter 8 dígitos.",
                statusCode: StatusCodes.Status400BadRequest,
                title: "CEP inválido",
                type: "https://errors.integracaotempoclima/invalid-cep"
            );
        }

        var existing = await _zipCodeRepository.GetByZipCodeAsync(normalizedZipCode, cancellationToken);
        if (existing != null)
        {
            return Problem(
                detail: $"CEP {normalizedZipCode} já está persistido.",
                statusCode: StatusCodes.Status400BadRequest,
                title: "CEP duplicado",
                type: "https://errors.integracaotempoclima/duplicate-cep"
            );
        }

        try
        {
            var cepResponse = await _cepService.GetCepAsync(normalizedZipCode, cancellationToken);

            var entity = new ZipCodeEntity
            {
                ZipCode = normalizedZipCode,
                Street = cepResponse.Street,
                District = cepResponse.District,
                City = cepResponse.City,
                State = cepResponse.State,
                Ibge = cepResponse.Ibge,
                Lat = cepResponse.Location?.Lat,
                Lon = cepResponse.Location?.Lon,
                Provider = cepResponse.Provider,
                CreatedAtUtc = DateTime.UtcNow
            };

            var saved = await _zipCodeRepository.AddAsync(entity, cancellationToken);

            _logger.LogInformation("CEP {ZipCode} persistido com sucesso (ID: {Id})", normalizedZipCode, saved.Id);

            var response = new ZipCodeSavedResponse
            {
                Id = saved.Id,
                ZipCode = saved.ZipCode,
                Street = saved.Street,
                District = saved.District,
                City = saved.City,
                State = saved.State,
                Ibge = saved.Ibge,
                Location = saved.Lat.HasValue && saved.Lon.HasValue
                    ? new Location { Lat = saved.Lat.Value, Lon = saved.Lon.Value }
                    : null,
                Provider = saved.Provider,
                CreatedAtUtc = saved.CreatedAtUtc
            };

            return CreatedAtAction(nameof(GetCep), new { zipCode = saved.ZipCode }, response);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "CEP {ZipCode} não encontrado para persistência", normalizedZipCode);
            return Problem(
                detail: $"CEP {normalizedZipCode} não encontrado em nenhum provedor.",
                statusCode: StatusCodes.Status404NotFound,
                title: "CEP não encontrado",
                type: "https://errors.integracaotempoclima/cep-not-found"
            );
        }
    }

    private static string NormalizeZipCode(string zipCode)
    {
        return Regex.Replace(zipCode, @"[^\d]", "");
    }

    private static bool IsValidZipCode(string zipCode)
    {
        return zipCode.Length == 8 && zipCode.All(char.IsDigit);
    }
}

