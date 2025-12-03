using Microsoft.AspNetCore.Mvc;

namespace IntegracaoTempoClima.Api.Extensions;

public static class ProblemDetailsExtensions
{
    public static IActionResult Problem(
        this ControllerBase controller,
        string detail,
        int statusCode,
        string title,
        string type)
    {
        var traceId = System.Diagnostics.Activity.Current?.Id 
            ?? controller.HttpContext.TraceIdentifier;

        var problemDetails = new ProblemDetails
        {
            Type = type,
            Title = title,
            Status = statusCode,
            Detail = detail,
            Extensions = { ["traceId"] = traceId }
        };

        return new ObjectResult(problemDetails)
        {
            StatusCode = statusCode
        };
    }
}

