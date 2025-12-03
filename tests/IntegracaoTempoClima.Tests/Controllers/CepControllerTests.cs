using IntegracaoTempoClima.Api.Controllers;
using IntegracaoTempoClima.Api.Models;
using IntegracaoTempoClima.Api.Services;
using IntegracaoTempoClima.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace IntegracaoTempoClima.Tests.Controllers;

public class CepControllerTests
{
    private readonly Mock<ICepService> _cepServiceMock;
    private readonly Mock<IZipCodeRepository> _repositoryMock;
    private readonly Mock<ILogger<CepController>> _loggerMock;
    private readonly CepController _controller;

    public CepControllerTests()
    {
        _cepServiceMock = new Mock<ICepService>();
        _repositoryMock = new Mock<IZipCodeRepository>();
        _loggerMock = new Mock<ILogger<CepController>>();
        _controller = new CepController(_cepServiceMock.Object, _repositoryMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task GetCep_ValidZipCode_ShouldReturnOk()
    {
        var expectedResponse = new CepResponse
        {
            ZipCode = "01001000",
            Street = "Praça da Sé",
            District = "Sé",
            City = "São Paulo",
            State = "SP",
            Provider = "brasilapi"
        };

        _cepServiceMock.Setup(x => x.GetCepAsync("01001000", It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        var result = await _controller.GetCep("01001000");

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<CepResponse>(okResult.Value);
        Assert.Equal("01001000", response.ZipCode);
    }

    [Fact]
    public async Task GetCep_InvalidZipCode_ShouldReturnBadRequest()
    {
        var result = await _controller.GetCep("123");

        var problemResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(400, problemResult.StatusCode);
    }

    [Fact]
    public async Task SaveCep_ValidRequest_ShouldReturnCreated()
    {
        var request = new CepRequest { ZipCode = "01001000" };
        var cepResponse = new CepResponse
        {
            ZipCode = "01001000",
            Street = "Praça da Sé",
            District = "Sé",
            City = "São Paulo",
            State = "SP",
            Provider = "brasilapi"
        };

        _repositoryMock.Setup(x => x.GetByZipCodeAsync("01001000", It.IsAny<CancellationToken>()))
            .ReturnsAsync((ZipCodeEntity?)null);

        _cepServiceMock.Setup(x => x.GetCepAsync("01001000", It.IsAny<CancellationToken>()))
            .ReturnsAsync(cepResponse);

        _repositoryMock.Setup(x => x.AddAsync(It.IsAny<ZipCodeEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ZipCodeEntity entity, CancellationToken _) => entity);

        var result = await _controller.SaveCep(request);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(201, createdResult.StatusCode);
    }
}

