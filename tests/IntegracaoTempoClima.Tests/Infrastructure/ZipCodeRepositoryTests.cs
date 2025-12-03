using IntegracaoTempoClima.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace IntegracaoTempoClima.Tests.Infrastructure;

public class ZipCodeRepositoryTests
{
    [Fact]
    public async Task AddAsync_ShouldSaveEntity()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using var context = new AppDbContext(options);
        var repository = new ZipCodeRepository(context);

        var entity = new ZipCodeEntity
        {
            ZipCode = "01001000",
            Street = "Praça da Sé",
            District = "Sé",
            City = "São Paulo",
            State = "SP",
            Provider = "brasilapi"
        };

        var result = await repository.AddAsync(entity);

        Assert.True(result.Id > 0);
        Assert.Equal("01001000", result.ZipCode);
    }

    [Fact]
    public async Task GetByZipCodeAsync_ExistingZipCode_ShouldReturnEntity()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using var context = new AppDbContext(options);
        var repository = new ZipCodeRepository(context);

        var entity = new ZipCodeEntity
        {
            ZipCode = "01001000",
            Street = "Praça da Sé",
            District = "Sé",
            City = "São Paulo",
            State = "SP",
            Provider = "brasilapi"
        };

        await repository.AddAsync(entity);

        var result = await repository.GetByZipCodeAsync("01001000");

        Assert.NotNull(result);
        Assert.Equal("01001000", result.ZipCode);
    }

    [Fact]
    public async Task GetAllOrderedByCreatedAtDescAsync_ShouldReturnOrderedList()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using var context = new AppDbContext(options);
        var repository = new ZipCodeRepository(context);

        var entity1 = new ZipCodeEntity
        {
            ZipCode = "01001000",
            Street = "Praça da Sé",
            District = "Sé",
            City = "São Paulo",
            State = "SP",
            Provider = "brasilapi",
            CreatedAtUtc = DateTime.UtcNow.AddMinutes(-10)
        };

        var entity2 = new ZipCodeEntity
        {
            ZipCode = "01310100",
            Street = "Avenida Paulista",
            District = "Bela Vista",
            City = "São Paulo",
            State = "SP",
            Provider = "viacep",
            CreatedAtUtc = DateTime.UtcNow
        };

        await repository.AddAsync(entity1);
        await repository.AddAsync(entity2);

        var result = await repository.GetAllOrderedByCreatedAtDescAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("01310100", result.First().ZipCode);
    }
}

