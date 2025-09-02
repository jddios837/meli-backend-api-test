using Microsoft.Extensions.Diagnostics.HealthChecks;
using Meli.Products.Data.Services;
using System.Diagnostics;

namespace Meli.Products.API.Infrastructure.HealthChecks;

/// <summary>
/// Health check detallado con métricas del sistema
/// </summary>
public class DetailedHealthCheck : IHealthCheck
{
    private readonly ICacheService _cacheService;
    private readonly ILogger<DetailedHealthCheck> _logger;

    public DetailedHealthCheck(ICacheService cacheService, ILogger<DetailedHealthCheck> logger)
    {
        _cacheService = cacheService;
        _logger = logger;
    }

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var healthData = new Dictionary<string, object>();
            var stopwatch = Stopwatch.StartNew();

            // Información del sistema
            var process = Process.GetCurrentProcess();
            healthData["timestamp"] = DateTime.UtcNow;
            healthData["uptime"] = DateTime.UtcNow - process.StartTime;
            healthData["environment"] = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Unknown";
            
            // Memoria
            healthData["memoryUsage"] = new
            {
                workingSet = process.WorkingSet64,
                privateMemory = process.PrivateMemorySize64,
                gcMemory = GC.GetTotalMemory(false),
                gen0Collections = GC.CollectionCount(0),
                gen1Collections = GC.CollectionCount(1),
                gen2Collections = GC.CollectionCount(2)
            };

            // Threads
            healthData["threadInfo"] = new
            {
                threadCount = process.Threads.Count,
                threadPoolWorkerThreads = ThreadPool.ThreadCount,
                threadPoolCompletionPortThreads = ThreadPool.CompletedWorkItemCount
            };

            // Cache statistics
            var cacheStats = _cacheService.GetStatistics();
            healthData["cache"] = new
            {
                totalKeys = cacheStats.TotalKeys,
                hitCount = cacheStats.HitCount,
                missCount = cacheStats.MissCount,
                hitRatio = cacheStats.TotalRequests > 0 ? (double)cacheStats.HitCount / cacheStats.TotalRequests : 0,
                estimatedMemoryUsage = cacheStats.EstimatedMemoryUsage,
                lastAccess = cacheStats.LastAccess
            };

            // Disk space (si es posible)
            try
            {
                var currentDirectory = Directory.GetCurrentDirectory();
                var drive = new DriveInfo(Path.GetPathRoot(currentDirectory) ?? "C:");
                healthData["diskSpace"] = new
                {
                    totalSize = drive.TotalSize,
                    freeSpace = drive.TotalFreeSpace,
                    usedSpace = drive.TotalSize - drive.TotalFreeSpace,
                    percentUsed = (double)(drive.TotalSize - drive.TotalFreeSpace) / drive.TotalSize * 100
                };
            }
            catch (Exception ex)
            {
                healthData["diskSpace"] = new { error = ex.Message };
            }

            stopwatch.Stop();
            healthData["checkDuration"] = stopwatch.ElapsedMilliseconds;

            // Determinar estado de salud
            var status = DetermineHealthStatus(healthData);
            var description = $"System check completed in {stopwatch.ElapsedMilliseconds}ms";

            return Task.FromResult(new HealthCheckResult(status, description, data: healthData));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error durante health check detallado");
            return Task.FromResult(HealthCheckResult.Unhealthy("Error during detailed health check", ex));
        }
    }

    private static HealthStatus DetermineHealthStatus(Dictionary<string, object> healthData)
    {
        // Lógica para determinar el estado basado en métricas
        var process = Process.GetCurrentProcess();
        
        // Check memory usage (unhealthy if using more than 1GB)
        if (process.WorkingSet64 > 1024 * 1024 * 1024)
        {
            return HealthStatus.Degraded;
        }

        // Check if cache hit ratio is too low (less than 50%)
        if (healthData.TryGetValue("cache", out var cacheObj) && cacheObj is object cache)
        {
            var cacheData = cache.GetType().GetProperty("hitRatio")?.GetValue(cache);
            if (cacheData is double hitRatio && hitRatio < 0.5)
            {
                return HealthStatus.Degraded;
            }
        }

        return HealthStatus.Healthy;
    }
}
