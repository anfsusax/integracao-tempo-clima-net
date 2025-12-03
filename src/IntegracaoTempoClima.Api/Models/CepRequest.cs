using System.ComponentModel.DataAnnotations;

namespace IntegracaoTempoClima.Api.Models;

public class CepRequest
{
    [Required(ErrorMessage = "CEP é obrigatório")]
    [RegularExpression(@"^\d{8}$", ErrorMessage = "CEP deve conter 8 dígitos")]
    public string ZipCode { get; set; } = string.Empty;
}

