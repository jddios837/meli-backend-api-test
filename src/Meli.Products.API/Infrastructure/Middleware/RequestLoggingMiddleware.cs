using System.Diagnostics;
using System.Text;

namespace Meli.Products.API.Infrastructure.Middleware;

/// <summary>
/// Middleware para logging detallado de requests y performance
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
        
        // Agregar request ID al context
        context.Items["RequestId"] = requestId;
        context.Response.Headers["X-Request-ID"] = requestId;

        // Log del request entrante
        LogRequest(context, requestId);

        // Capturar response
        var originalResponseBody = context.Response.Body;
        using var responseBodyStream = new MemoryStream();
        context.Response.Body = responseBodyStream;

        Exception? exception = null;
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            exception = ex;
            throw;
        }
        finally
        {
            stopwatch.Stop();
            
            // Restaurar response body
            responseBodyStream.Seek(0, SeekOrigin.Begin);
            await responseBodyStream.CopyToAsync(originalResponseBody);
            context.Response.Body = originalResponseBody;

            // Log del response
            await LogResponse(context, requestId, stopwatch.ElapsedMilliseconds, exception);
        }
    }

    private Task LogRequest(HttpContext context, string requestId)
    {
        var request = context.Request;
        var logData = new
        {
            RequestId = requestId,
            Method = request.Method,
            Path = request.Path.Value,
            QueryString = request.QueryString.Value,
            UserAgent = request.Headers["User-Agent"].FirstOrDefault(),
            RemoteIP = context.Connection.RemoteIpAddress?.ToString(),
            ContentType = request.ContentType,
            ContentLength = request.ContentLength,
            Headers = request.Headers.Where(h => !IsSecuritySensitiveHeader(h.Key))
                .ToDictionary(h => h.Key, h => h.Value.ToString())
        };

        _logger.LogInformation("HTTP Request: {@RequestData}", logData);

        // Log request body para POST/PUT (solo si es pequeño y no sensible)
        if (ShouldLogRequestBody(request))
        {
            request.EnableBuffering();
            // Note: En un escenario real, esto se haría de forma asíncrona
            // Para simplificar, omitimos el logging del body en este caso
            _logger.LogDebug("Request Body logging available for [{RequestId}]", requestId);
        }
        
        return Task.CompletedTask;
    }

    private async Task LogResponse(HttpContext context, string requestId, long elapsedMs, Exception? exception)
    {
        var response = context.Response;
        
        var logData = new
        {
            RequestId = requestId,
            StatusCode = response.StatusCode,
            ElapsedMs = elapsedMs,
            ContentType = response.ContentType,
            ContentLength = response.ContentLength,
            Headers = response.Headers.ToDictionary(h => h.Key, h => h.Value.ToString())
        };

        var logLevel = DetermineLogLevel(response.StatusCode, elapsedMs, exception);
        
        if (exception != null)
        {
            _logger.Log(logLevel, exception, "HTTP Response (with exception): {@ResponseData}", logData);
        }
        else
        {
            _logger.Log(logLevel, "HTTP Response: {@ResponseData}", logData);
        }

        // Métricas de performance
        if (elapsedMs > 1000) // Más de 1 segundo
        {
            _logger.LogWarning("Slow request detected: {Method} {Path} took {ElapsedMs}ms [RequestId: {RequestId}]", 
                context.Request.Method, context.Request.Path, elapsedMs, requestId);
        }
    }

    private static LogLevel DetermineLogLevel(int statusCode, long elapsedMs, Exception? exception)
    {
        if (exception != null)
            return LogLevel.Error;
        
        if (statusCode >= 500)
            return LogLevel.Error;
        
        if (statusCode >= 400)
            return LogLevel.Warning;
        
        if (elapsedMs > 5000) // Más de 5 segundos
            return LogLevel.Warning;
        
        if (elapsedMs > 1000) // Más de 1 segundo
            return LogLevel.Information;
        
        return LogLevel.Debug;
    }

    private static bool ShouldLogRequestBody(HttpRequest request)
    {
        // Solo log bodies para métodos que típicamente tienen body
        if (!new[] { "POST", "PUT", "PATCH" }.Contains(request.Method))
            return false;

        // No log si es muy grande
        if (request.ContentLength > 10240) // 10KB
            return false;

        // No log tipos de contenido sensibles o binarios
        var contentType = request.ContentType?.ToLowerInvariant();
        if (contentType == null)
            return false;

        var sensitivetypes = new[]
        {
            "multipart/form-data",
            "application/octet-stream",
            "image/",
            "video/",
            "audio/"
        };

        return !sensitivetypes.Any(t => contentType.Contains(t));
    }

    private static async Task<string> ReadRequestBody(HttpRequest request)
    {
        try
        {
            request.Body.Position = 0;
            using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            request.Body.Position = 0;
            return body;
        }
        catch
        {
            return string.Empty;
        }
    }

    private static bool IsSecuritySensitiveHeader(string headerName)
    {
        var sensitiveHeaders = new[]
        {
            "authorization",
            "cookie",
            "x-api-key",
            "x-auth-token"
        };

        return sensitiveHeaders.Contains(headerName.ToLowerInvariant());
    }
}