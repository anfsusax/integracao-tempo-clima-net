using Microsoft.EntityFrameworkCore;

namespace IntegracaoTempoClima.Infrastructure.Data;

public class ZipCodeRepository : IZipCodeRepository
{
    private readonly AppDbContext _context;

    public ZipCodeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ZipCodeEntity?> GetByZipCodeAsync(string zipCode, CancellationToken cancellationToken = default)
    {
        return await _context.ZipCodes
            .FirstOrDefaultAsync(z => z.ZipCode == zipCode, cancellationToken);
    }

    public async Task<ZipCodeEntity> AddAsync(ZipCodeEntity entity, CancellationToken cancellationToken = default)
    {
        _context.ZipCodes.Add(entity);
        await _context.SaveChangesAsync(cancellationToken);
        return entity;
    }

    public async Task<List<ZipCodeEntity>> GetAllOrderedByCreatedAtDescAsync(CancellationToken cancellationToken = default)
    {
        return await _context.ZipCodes
            .OrderByDescending(z => z.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }
}

