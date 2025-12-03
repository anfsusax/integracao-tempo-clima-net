using Microsoft.EntityFrameworkCore;

namespace IntegracaoTempoClima.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<ZipCodeEntity> ZipCodes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ZipCodeEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ZipCode).IsUnique();
            entity.Property(e => e.ZipCode).IsRequired().HasMaxLength(8);
            entity.Property(e => e.Street).IsRequired();
            entity.Property(e => e.District).IsRequired();
            entity.Property(e => e.City).IsRequired();
            entity.Property(e => e.State).IsRequired().HasMaxLength(2);
            entity.Property(e => e.Provider).IsRequired();
            entity.Property(e => e.CreatedAtUtc).IsRequired();
        });
    }
}

