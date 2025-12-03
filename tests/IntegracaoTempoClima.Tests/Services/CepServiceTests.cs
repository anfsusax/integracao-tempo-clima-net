using IntegracaoTempoClima.Api.Models;
using IntegracaoTempoClima.Api.Models.ExternalApis;
using IntegracaoTempoClima.Api.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using System.Net;
using System.Text.Json;
using Xunit;

namespace IntegracaoTempoClima.Tests.Services;

public class CepServiceTests
{
    private readonly Mock<ILogger<CepService>> _loggerMock;
    private readonly IConfiguration _configurationMock;
    private readonly HttpClient _httpClient;
    private readonly CepService _service;

    public CepServiceTests()
    {
        _loggerMock = new Mock<ILogger<CepService>>();
        
        var inMemorySettings = new Dictionary<string, string?> {
            {"ExternalApis:BrasilApi:BaseUrl", "https://brasilapi.com.br/api/cep/v2"},
            {"ExternalApis:ViaCep:BaseUrl", "https://viacep.com.br/ws"}
        };

        _configurationMock = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();

        var handler = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(handler.Object);
        _service = new CepService(_httpClient, _loggerMock.Object, _configurationMock);
    }

    [Theory]
    [InlineData("01001000")]
    [InlineData("01001-000")]
    [InlineData("01001.000")]
    public async Task GetCepAsync_ShouldNormalizeZipCode(string input)
    {
        var handler = new Mock<HttpMessageHandler>();
        var brasilApiResponse = new BrasilApiResponse
        {
            Cep = "01001000",
            Street = "Praça da Sé",
            Neighborhood = "Sé",
            City = "São Paulo",
            State = "SP"
        };

        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(JsonSerializer.Serialize(brasilApiResponse))
            });

        var httpClient = new HttpClient(handler.Object);
        var service = new CepService(httpClient, _loggerMock.Object, _configurationMock.Object);

        var result = await service.GetCepAsync(input);
        Assert.Equal("01001000", result.ZipCode);
    }

    [Fact]
    public async Task GetCepAsync_InvalidZipCode_ShouldThrowArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _service.GetCepAsync("123"));
    }

    [Fact]
    public async Task GetCepAsync_ValidZipCode_ShouldReturnCepResponse()
    {
        var handler = new Mock<HttpMessageHandler>();
        var brasilApiResponse = new BrasilApiResponse
        {
            Cep = "01001000",
            Street = "Praça da Sé",
            Neighborhood = "Sé",
            City = "São Paulo",
            State = "SP",
            Location = new BrasilApiLocation
            {
                Coordinates = new BrasilApiCoordinates
                {
                    Latitude = -23.5507,
                    Longitude = -46.6334
                }
            }
        };

        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(JsonSerializer.Serialize(brasilApiResponse))
            });

        var httpClient = new HttpClient(handler.Object);
        var service = new CepService(httpClient, _loggerMock.Object, _configurationMock.Object);

        var result = await service.GetCepAsync("01001000");

        Assert.NotNull(result);
        Assert.Equal("01001000", result.ZipCode);
        Assert.Equal("Praça da Sé", result.Street);
        Assert.Equal("brasilapi", result.Provider);
    }
}

