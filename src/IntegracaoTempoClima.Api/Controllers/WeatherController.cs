using IntegracaoTempoClima.Api.Models;
using IntegracaoTempoClima.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace IntegracaoTempoClima.Api.Controllers;

[ApiController]
[Route("weather")]
public class WeatherController : ControllerBase
{
    private readonly IWeatherService _weatherService;
    private readonly ILogger<WeatherController> _logger;

    public WeatherController(
        IWeatherService weatherService,
        ILogger<WeatherController> logger)
    {
        _weatherService = weatherService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<WeatherResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status504GatewayTimeout)]
    public async Task<ActionResult<List<WeatherResponse>>> GetWeather(
        [FromQuery] int days = 3,
        CancellationToken cancellationToken = default)
    {
        if (days < 1 || days > 7)
        {
            return Problem(
                detail: "O parâmetro 'days' deve estar entre 1 e 7.",
                statusCode: StatusCodes.Status400BadRequest,
                title: "Parâmetro inválido",
                type: "https://errors.integracaotempoclima/invalid-days"
            );
        }

        try
        {
            var result = await _weatherService.GetWeatherForSavedZipCodesAsync(days, cancellationToken);
            return Ok(result);
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("Nenhum CEP"))
        {
            _logger.LogWarning("Nenhum CEP salvo encontrado para consulta de clima");
            return Problem(
                detail: "Nenhum CEP salvo encontrado. Por favor, persista pelo menos um CEP antes de consultar o clima.",
                statusCode: StatusCodes.Status404NotFound,
                title: "Nenhum CEP salvo",
                type: "https://errors.integracaotempoclima/no-saved-cep"
            );
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "Timeout ao consultar clima");
            return Problem(
                detail: "Timeout ao consultar provedor de clima externo.",
                statusCode: StatusCodes.Status504GatewayTimeout,
                title: "Timeout",
                type: "https://errors.integracaotempoclima/timeout"
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao consultar clima");
            throw;
        }
    }
}

