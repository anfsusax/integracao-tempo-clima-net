using System.Diagnostics;
using System.Net;

namespace IntegracaoTempoClima.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro não tratado: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
        
        var statusCode = exception switch
        {
            ArgumentException => HttpStatusCode.BadRequest,
            HttpRequestException => HttpStatusCode.BadGateway,
            TaskCanceledException => HttpStatusCode.GatewayTimeout,
            _ => HttpStatusCode.InternalServerError
        };

        var problemDetails = new
        {
            type = "https://errors.integracaotempoclima/internal-error",
            title = "Erro interno do servidor",
            status = (int)statusCode,
            detail = exception.Message,
            traceId = traceId
        };

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;

        return context.Response.WriteAsJsonAsync(problemDetails);
    }
}

