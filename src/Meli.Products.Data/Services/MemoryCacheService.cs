using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Collections.Concurrent;

namespace Meli.Products.Data.Services;

/// <summary>
/// Implementación del servicio de cache usando IMemoryCache
/// Proporciona operaciones thread-safe con estadísticas y configuración flexible
/// </summary>
public class MemoryCacheService : ICacheService, IDisposable
{
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<MemoryCacheService> _logger;
    private readonly MemoryCacheServiceOptions _options;
    private readonly ConcurrentDictionary<string, bool> _keys;
    private readonly CacheStatistics _statistics;
    private readonly object _statsLock = new();
    private bool _disposed;

    public MemoryCacheService(
        IMemoryCache memoryCache,
        ILogger<MemoryCacheService> logger,
        IOptions<MemoryCacheServiceOptions> options)
    {
        _memoryCache = memoryCache ?? throw new ArgumentNullException(nameof(memoryCache));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _options = options?.Value ?? new MemoryCacheServiceOptions();
        _keys = new ConcurrentDictionary<string, bool>();
        _statistics = new CacheStatistics { LastAccess = DateTime.UtcNow };

        _logger.LogInformation("MemoryCacheService inicializado con expiración por defecto de {DefaultExpirationMinutes} minutos",
            _options.DefaultExpirationMinutes);
    }

    /// <inheritdoc />
    public bool TryGetValue<T>(string key, out T? value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ThrowIfDisposed();

        value = default;

        try
        {
            if (_memoryCache.TryGetValue(key, out var cachedValue))
            {
                value = (T?)cachedValue;
                RecordHit();
                _logger.LogDebug("Cache HIT para clave: {Key}", key);
                return true;
            }

            RecordMiss();
            _logger.LogDebug("Cache MISS para clave: {Key}", key);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener valor del cache para clave: {Key}", key);
            RecordMiss();
            return false;
        }
    }

    /// <inheritdoc />
    public T? GetValue<T>(string key)
    {
        TryGetValue<T>(key, out var value);
        return value;
    }

    /// <inheritdoc />
    public T GetOrSet<T>(string key, Func<T> factory, int? expirationMinutes = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(factory);
        ThrowIfDisposed();

        if (TryGetValue<T>(key, out var existingValue) && existingValue != null)
        {
            return existingValue;
        }

        try
        {
            var newValue = factory();
            var expiration = expirationMinutes ?? _options.DefaultExpirationMinutes;
            Set(key, newValue, expiration);
            
            _logger.LogDebug("Valor generado y almacenado en cache para clave: {Key}, expiración: {Expiration} minutos", 
                key, expiration);
            
            return newValue;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar y almacenar valor en cache para clave: {Key}", key);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<T> GetOrSetAsync<T>(string key, Func<CancellationToken, Task<T>> factory, int? expirationMinutes = null, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(factory);
        ThrowIfDisposed();

        if (TryGetValue<T>(key, out var existingValue) && existingValue != null)
        {
            return existingValue;
        }

        try
        {
            var newValue = await factory(cancellationToken).ConfigureAwait(false);
            var expiration = expirationMinutes ?? _options.DefaultExpirationMinutes;
            Set(key, newValue, expiration);
            
            _logger.LogDebug("Valor generado asincrónicamente y almacenado en cache para clave: {Key}, expiración: {Expiration} minutos", 
                key, expiration);
            
            return newValue;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al generar asincrónicamente y almacenar valor en cache para clave: {Key}", key);
            throw;
        }
    }

    /// <inheritdoc />
    public void Set<T>(string key, T value)
    {
        Set(key, value, _options.DefaultExpirationMinutes);
    }

    /// <inheritdoc />
    public void Set<T>(string key, T value, int expirationMinutes)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ThrowIfDisposed();

        if (expirationMinutes <= 0)
            throw new ArgumentException("El tiempo de expiración debe ser mayor a cero", nameof(expirationMinutes));

        try
        {
            var options = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(expirationMinutes),
                SlidingExpiration = TimeSpan.FromMinutes(Math.Min(expirationMinutes / 2, _options.MaxSlidingExpirationMinutes)),
                Priority = CacheItemPriority.Normal,
                Size = 1 // Especificar tamaño para cada entrada cuando SizeLimit está configurado
            };

            // Callback para limpiar la clave cuando expire
            options.RegisterPostEvictionCallback((key, value, reason, state) =>
            {
                _keys.TryRemove(key.ToString()!, out _);
                _logger.LogDebug("Entrada de cache removida: {Key}, razón: {Reason}", key, reason);
            });

            _memoryCache.Set(key, value, options);
            _keys.TryAdd(key, true);

            _logger.LogDebug("Valor almacenado en cache para clave: {Key}, expiración: {Expiration} minutos", 
                key, expirationMinutes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al almacenar valor en cache para clave: {Key}", key);
            throw;
        }
    }

    /// <inheritdoc />
    public void Set<T>(string key, T value, DateTimeOffset absoluteExpiration)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ThrowIfDisposed();

        if (absoluteExpiration <= DateTimeOffset.UtcNow)
            throw new ArgumentException("La fecha de expiración debe ser en el futuro", nameof(absoluteExpiration));

        try
        {
            var options = new MemoryCacheEntryOptions
            {
                AbsoluteExpiration = absoluteExpiration,
                Priority = CacheItemPriority.Normal,
                Size = 1 // Especificar tamaño para cada entrada cuando SizeLimit está configurado
            };

            // Callback para limpiar la clave cuando expire
            options.RegisterPostEvictionCallback((key, value, reason, state) =>
            {
                _keys.TryRemove(key.ToString()!, out _);
                _logger.LogDebug("Entrada de cache removida: {Key}, razón: {Reason}", key, reason);
            });

            _memoryCache.Set(key, value, options);
            _keys.TryAdd(key, true);

            _logger.LogDebug("Valor almacenado en cache para clave: {Key}, expiración absoluta: {Expiration}", 
                key, absoluteExpiration);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al almacenar valor en cache para clave: {Key}", key);
            throw;
        }
    }

    /// <inheritdoc />
    public bool Remove(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ThrowIfDisposed();

        try
        {
            var existed = _keys.ContainsKey(key);
            _memoryCache.Remove(key);
            _keys.TryRemove(key, out _);

            if (existed)
            {
                _logger.LogDebug("Valor removido del cache para clave: {Key}", key);
            }

            return existed;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al remover valor del cache para clave: {Key}", key);
            return false;
        }
    }

    /// <inheritdoc />
    public int RemoveByPrefix(string prefix)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(prefix);
        ThrowIfDisposed();

        try
        {
            var keysToRemove = _keys.Keys.Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).ToList();
            var removedCount = 0;

            foreach (var key in keysToRemove)
            {
                if (Remove(key))
                {
                    removedCount++;
                }
            }

            _logger.LogDebug("Removidas {Count} entradas del cache con prefijo: {Prefix}", removedCount, prefix);
            return removedCount;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al remover valores del cache por prefijo: {Prefix}", prefix);
            return 0;
        }
    }

    /// <inheritdoc />
    public void Clear()
    {
        ThrowIfDisposed();

        try
        {
            var keyCount = _keys.Count;
            
            // IMemoryCache no tiene método Clear(), así que removemos todas las claves conocidas
            var allKeys = _keys.Keys.ToList();
            foreach (var key in allKeys)
            {
                _memoryCache.Remove(key);
            }
            
            _keys.Clear();
            
            lock (_statsLock)
            {
                _statistics.HitCount = 0;
                _statistics.MissCount = 0;
            }

            _logger.LogInformation("Cache limpiado completamente. {KeyCount} entradas removidas", keyCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al limpiar el cache");
            throw;
        }
    }

    /// <inheritdoc />
    public bool ContainsKey(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ThrowIfDisposed();

        return _keys.ContainsKey(key) && _memoryCache.TryGetValue(key, out _);
    }

    /// <inheritdoc />
    public CacheStatistics GetStatistics()
    {
        ThrowIfDisposed();

        lock (_statsLock)
        {
            return new CacheStatistics
            {
                TotalKeys = _keys.Count,
                HitCount = _statistics.HitCount,
                MissCount = _statistics.MissCount,
                LastAccess = _statistics.LastAccess,
                EstimatedMemoryUsage = EstimateMemoryUsage()
            };
        }
    }

    /// <inheritdoc />
    public IEnumerable<string> GetKeys()
    {
        ThrowIfDisposed();
        return _keys.Keys.ToList();
    }

    private void RecordHit()
    {
        lock (_statsLock)
        {
            _statistics.HitCount++;
            _statistics.LastAccess = DateTime.UtcNow;
        }
    }

    private void RecordMiss()
    {
        lock (_statsLock)
        {
            _statistics.MissCount++;
            _statistics.LastAccess = DateTime.UtcNow;
        }
    }

    private long EstimateMemoryUsage()
    {
        // Estimación aproximada basada en el número de claves
        // En un caso real, esto sería más sofisticado
        return _keys.Count * 1024; // Asumimos ~1KB promedio por entrada
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(MemoryCacheService));
        }
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            Clear();
            _disposed = true;
            _logger.LogInformation("MemoryCacheService dispuesto");
        }
    }
}

/// <summary>
/// Opciones de configuración para MemoryCacheService
/// </summary>
public class MemoryCacheServiceOptions
{
    /// <summary>
    /// Tiempo de expiración por defecto en minutos
    /// </summary>
    public int DefaultExpirationMinutes { get; set; } = 30;

    /// <summary>
    /// Tiempo máximo de expiración deslizante en minutos
    /// </summary>
    public int MaxSlidingExpirationMinutes { get; set; } = 15;

    /// <summary>
    /// Límite de memoria en MB (0 = sin límite)
    /// </summary>
    public int MemoryLimitMB { get; set; } = 0;
}
