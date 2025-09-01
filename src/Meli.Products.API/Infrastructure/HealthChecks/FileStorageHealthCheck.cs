using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Meli.Products.Data.Configuration;

namespace Meli.Products.API.Infrastructure.HealthChecks;

/// <summary>
/// Health check para verificar el acceso al almacenamiento de archivos
/// </summary>
public class FileStorageHealthCheck : IHealthCheck
{
    private readonly FileStorageOptions _options;

    public FileStorageHealthCheck(IOptions<FileStorageOptions> options)
    {
        _options = options.Value;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var fullPath = Path.Combine(_options.BasePath, _options.ProductsFilePath);
            
            if (!File.Exists(fullPath))
            {
                return HealthCheckResult.Degraded(
                    $"Products file not found at {fullPath}. Data will be auto-generated on first access.");
            }

            // Verificar que se puede leer el archivo
            var content = await File.ReadAllTextAsync(fullPath, cancellationToken);
            
            if (string.IsNullOrEmpty(content))
            {
                return HealthCheckResult.Degraded("Products file is empty");
            }

            // Verificar estructura JSON básica
            if (!content.TrimStart().StartsWith("{") && !content.TrimStart().StartsWith("["))
            {
                return HealthCheckResult.Unhealthy("Products file does not contain valid JSON");
            }

            var data = new Dictionary<string, object>
            {
                ["file_path"] = fullPath,
                ["file_size"] = new FileInfo(fullPath).Length,
                ["last_modified"] = File.GetLastWriteTime(fullPath)
            };

            return HealthCheckResult.Healthy("File storage is accessible", data);
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy(
                $"Failed to access file storage: {ex.Message}",
                ex);
        }
    }
}
