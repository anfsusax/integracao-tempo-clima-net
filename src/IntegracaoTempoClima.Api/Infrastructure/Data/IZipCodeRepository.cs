namespace IntegracaoTempoClima.Infrastructure.Data;

public interface IZipCodeRepository
{
    Task<ZipCodeEntity?> GetByZipCodeAsync(string zipCode, CancellationToken cancellationToken = default);
    Task<ZipCodeEntity> AddAsync(ZipCodeEntity entity, CancellationToken cancellationToken = default);
    Task<List<ZipCodeEntity>> GetAllOrderedByCreatedAtDescAsync(CancellationToken cancellationToken = default);
}

