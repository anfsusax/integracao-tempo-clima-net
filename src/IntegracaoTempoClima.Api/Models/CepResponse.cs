namespace IntegracaoTempoClima.Api.Models;

public class CepResponse
{
    public string ZipCode { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string? Ibge { get; set; }
    public Location? Location { get; set; }
    public string Provider { get; set; } = string.Empty;
}

public class Location
{
    public double Lat { get; set; }
    public double Lon { get; set; }
}

