using System.Diagnostics;

namespace Meli.Products.API.Infrastructure.Middleware;

/// <summary>
/// Middleware para logging de requests y responses
/// </summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestId = Guid.NewGuid().ToString("N")[..8];
        
        // Agregar request ID a los headers de respuesta
        context.Response.Headers["X-Request-ID"] = requestId;
        
        // Log del request entrante
        _logger.LogInformation(
            "Request {RequestId} started: {Method} {Path} from {UserAgent}",
            requestId,
            context.Request.Method,
            context.Request.Path + context.Request.QueryString,
            context.Request.Headers["User-Agent"].ToString()
        );

        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, 
                "Request {RequestId} failed: {Method} {Path} - {ErrorMessage}",
                requestId,
                context.Request.Method,
                context.Request.Path,
                ex.Message);
            throw;
        }
        finally
        {
            stopwatch.Stop();
            
            // Log del response
            var logLevel = context.Response.StatusCode >= 400 ? LogLevel.Warning : LogLevel.Information;
            
            _logger.Log(logLevel,
                "Request {RequestId} completed: {Method} {Path} responded {StatusCode} in {ElapsedMs}ms",
                requestId,
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds);
        }
    }
}
