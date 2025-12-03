namespace IntegracaoTempoClima.Infrastructure.Data;

public class ZipCodeEntity
{
    public int Id { get; set; }
    public string ZipCode { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string? Ibge { get; set; }
    public double? Lat { get; set; }
    public double? Lon { get; set; }
    public string Provider { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

