using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Meli.Products.Data.Configuration;
using Meli.Products.Data.Services;
using Meli.Products.Data.Repositories;
using Meli.Products.Domain.Interfaces;
using Meli.Products.Domain.ValueObjects;

namespace Meli.Products.Data.Extensions;

/// <summary>
/// Extensiones para configurar servicios de la capa de datos
/// Facilita la configuración de DI en Program.cs
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Agrega todos los servicios de la capa de datos al contenedor de DI
    /// </summary>
    /// <param name="services">Colección de servicios</param>
    /// <param name="configuration">Configuración de la aplicación</param>
    /// <returns>Colección de servicios para encadenamiento</returns>
    public static IServiceCollection AddDataServices(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        // Configurar opciones
        services.Configure<FileStorageOptions>(configuration.GetSection(FileStorageOptions.SectionName));
        services.Configure<MemoryCacheServiceOptions>(configuration.GetSection("MemoryCache"));

        // Registrar servicios de infraestructura
        services.AddInfrastructureServices();

        // Registrar repositorios
        services.AddRepositories();

        return services;
    }

    /// <summary>
    /// Agrega servicios de infraestructura (archivos, JSON, cache)
    /// </summary>
    /// <param name="services">Colección de servicios</param>
    /// <returns>Colección de servicios para encadenamiento</returns>
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        // Servicios básicos de infraestructura
        services.AddSingleton<IFileService, FileService>();
        services.AddSingleton<IJsonSerializationService, JsonSerializationService>();
        
        // Configurar cache en memoria
        services.AddMemoryCache(options =>
        {
            options.SizeLimit = 1000; // Límite de 1000 entradas
            options.CompactionPercentage = 0.25; // Compactar el 25% cuando se alcance el límite
        });
        
        services.AddSingleton<ICacheService, MemoryCacheService>();

        return services;
    }

    /// <summary>
    /// Agrega repositorios al contenedor de DI
    /// </summary>
    /// <param name="services">Colección de servicios</param>
    /// <returns>Colección de servicios para encadenamiento</returns>
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        // Registrar repositorios como Scoped para mejor gestión de recursos
        services.AddScoped<IProductRepository, JsonProductRepository>();
        services.AddScoped<ISellerRepository, JsonSellerRepository>();

        return services;
    }

    /// <summary>
    /// Agrega solo servicios de cache (útil para testing)
    /// </summary>
    /// <param name="services">Colección de servicios</param>
    /// <returns>Colección de servicios para encadenamiento</returns>
    public static IServiceCollection AddCacheServices(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddMemoryCache();
        services.AddSingleton<ICacheService, MemoryCacheService>();

        return services;
    }

    /// <summary>
    /// Configura servicios con opciones específicas para testing
    /// </summary>
    /// <param name="services">Colección de servicios</param>
    /// <param name="testDataPath">Ruta personalizada para datos de test</param>
    /// <returns>Colección de servicios para encadenamiento</returns>
    public static IServiceCollection AddDataServicesForTesting(this IServiceCollection services, string? testDataPath = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        // Configurar opciones para testing
        services.Configure<FileStorageOptions>(options =>
        {
            options.BasePath = testDataPath ?? Path.Combine(Path.GetTempPath(), "MeliProductsTest");
            options.CreateSampleDataIfEmpty = true;
            options.ValidateDataIntegrity = false; // Desactivar para tests más rápidos
            options.CacheExpirationMinutes = 1; // Cache corto para testing
            options.CreateBackups = false; // No crear backups en tests
        });

        services.Configure<MemoryCacheServiceOptions>(options =>
        {
            options.DefaultExpirationMinutes = 1;
            options.MaxSlidingExpirationMinutes = 1;
        });

        // Servicios básicos
        services.AddInfrastructureServices();
        services.AddRepositories();

        return services;
    }

    /// <summary>
    /// Valida que todos los servicios necesarios estén registrados
    /// </summary>
    /// <param name="serviceProvider">Proveedor de servicios</param>
    /// <returns>True si todos los servicios están disponibles</returns>
    public static bool ValidateDataServices(this IServiceProvider serviceProvider)
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);

        try
        {
            // Verificar servicios críticos
            var fileService = serviceProvider.GetRequiredService<IFileService>();
            var jsonService = serviceProvider.GetRequiredService<IJsonSerializationService>();
            var cacheService = serviceProvider.GetRequiredService<ICacheService>();
            var productRepo = serviceProvider.GetRequiredService<IProductRepository>();
            var sellerRepo = serviceProvider.GetRequiredService<ISellerRepository>();

            // Verificar configuración
            var options = serviceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<FileStorageOptions>>();
            options.Value.Validate();

            return true;
        }
        catch (Exception ex)
        {
            var logger = serviceProvider.GetService<ILogger>();
            logger?.LogError(ex, "Error al validar servicios de datos");
            return false;
        }
    }

    /// <summary>
    /// Inicializa servicios de datos de forma asíncrona
    /// Debe llamarse durante el startup de la aplicación
    /// </summary>
    /// <param name="serviceProvider">Proveedor de servicios</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Task de inicialización</returns>
    public static async Task InitializeDataServicesAsync(this IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);

        var logger = serviceProvider.GetService<ILogger>();
        logger?.LogInformation("Inicializando servicios de datos...");

        try
        {
            // Obtener opciones de configuración
            var options = serviceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<FileStorageOptions>>();
            options.Value.EnsureDirectoriesExist();

            // Verificar que los repositorios pueden inicializarse
            var productRepo = serviceProvider.GetRequiredService<IProductRepository>();
            
            // Intentar una operación básica para forzar inicialización
            var testProductId = ProductId.From("TEST_INIT");
            await productRepo.ExistsAsync(testProductId, cancellationToken);

            logger?.LogInformation("Servicios de datos inicializados correctamente");
        }
        catch (Exception ex)
        {
            logger?.LogError(ex, "Error al inicializar servicios de datos");
            throw;
        }
    }

    /// <summary>
    /// Limpia recursos de cache y archivos temporales
    /// Útil para testing y cleanup de aplicación
    /// </summary>
    /// <param name="serviceProvider">Proveedor de servicios</param>
    /// <returns>Task de limpieza</returns>
    public static async Task CleanupDataServicesAsync(this IServiceProvider serviceProvider)
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);

        try
        {
            // Limpiar cache
            var cacheService = serviceProvider.GetService<ICacheService>();
            cacheService?.Clear();

            // Si estamos en testing, limpiar archivos temporales
            var options = serviceProvider.GetService<Microsoft.Extensions.Options.IOptions<FileStorageOptions>>();
            if (options?.Value != null && options.Value.BasePath.Contains("Test"))
            {
                if (Directory.Exists(options.Value.BasePath))
                {
                    Directory.Delete(options.Value.BasePath, true);
                }
            }
        }
        catch (Exception ex)
        {
            var logger = serviceProvider.GetService<ILogger>();
            logger?.LogWarning(ex, "Error durante limpieza de servicios de datos");
        }

        await Task.CompletedTask;
    }
}

/// <summary>
/// Extensiones adicionales para configuración avanzada
/// </summary>
public static class AdvancedDataServiceExtensions
{
    /// <summary>
    /// Configura políticas de retry para operaciones de archivos
    /// </summary>
    /// <param name="services">Colección de servicios</param>
    /// <param name="retryCount">Número de reintentos</param>
    /// <param name="retryDelay">Delay entre reintentos</param>
    /// <returns>Colección de servicios para encadenamiento</returns>
    public static IServiceCollection AddFileRetryPolicies(this IServiceCollection services, int retryCount = 3, TimeSpan? retryDelay = null)
    {
        // Para el POC no implementamos políticas de retry complejas
        // En una implementación completa esto usaría Polly
        return services;
    }

    /// <summary>
    /// Configura métricas y monitoring para servicios de datos
    /// </summary>
    /// <param name="services">Colección de servicios</param>
    /// <returns>Colección de servicios para encadenamiento</returns>
    public static IServiceCollection AddDataMetrics(this IServiceCollection services)
    {
        // Para el POC no implementamos métricas complejas
        // En una implementación completa esto incluiría Application Insights, Prometheus, etc.
        return services;
    }
}
