namespace Meli.Products.Data.Services;

/// <summary>
/// Contrato para servicio de cache en memoria
/// Proporciona operaciones thread-safe para almacenamiento temporal de datos
/// </summary>
public interface ICacheService
{
    /// <summary>
    /// Intenta obtener un valor del cache
    /// </summary>
    /// <typeparam name="T">Tipo del valor a obtener</typeparam>
    /// <param name="key">Clave del valor en el cache</param>
    /// <param name="value">Valor obtenido del cache si existe</param>
    /// <returns>True si la clave existe en el cache, false en caso contrario</returns>
    bool TryGetValue<T>(string key, out T? value);

    /// <summary>
    /// Obtiene un valor del cache o null si no existe
    /// </summary>
    /// <typeparam name="T">Tipo del valor a obtener</typeparam>
    /// <param name="key">Clave del valor en el cache</param>
    /// <returns>Valor del cache o null si no existe</returns>
    T? GetValue<T>(string key);

    /// <summary>
    /// Obtiene un valor del cache o ejecuta una función para obtenerlo y almacenarlo
    /// </summary>
    /// <typeparam name="T">Tipo del valor a obtener</typeparam>
    /// <param name="key">Clave del valor en el cache</param>
    /// <param name="factory">Función para obtener el valor si no está en cache</param>
    /// <param name="expirationMinutes">Tiempo de expiración en minutos (opcional)</param>
    /// <returns>Valor del cache o resultado de la función factory</returns>
    T GetOrSet<T>(string key, Func<T> factory, int? expirationMinutes = null);

    /// <summary>
    /// Obtiene un valor del cache o ejecuta una función asíncrona para obtenerlo y almacenarlo
    /// </summary>
    /// <typeparam name="T">Tipo del valor a obtener</typeparam>
    /// <param name="key">Clave del valor en el cache</param>
    /// <param name="factory">Función asíncrona para obtener el valor si no está en cache</param>
    /// <param name="expirationMinutes">Tiempo de expiración en minutos (opcional)</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Valor del cache o resultado de la función factory</returns>
    Task<T> GetOrSetAsync<T>(string key, Func<CancellationToken, Task<T>> factory, int? expirationMinutes = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Almacena un valor en el cache con expiración por defecto
    /// </summary>
    /// <typeparam name="T">Tipo del valor a almacenar</typeparam>
    /// <param name="key">Clave para el valor</param>
    /// <param name="value">Valor a almacenar</param>
    void Set<T>(string key, T value);

    /// <summary>
    /// Almacena un valor en el cache con tiempo de expiración específico
    /// </summary>
    /// <typeparam name="T">Tipo del valor a almacenar</typeparam>
    /// <param name="key">Clave para el valor</param>
    /// <param name="value">Valor a almacenar</param>
    /// <param name="expirationMinutes">Tiempo de expiración en minutos</param>
    void Set<T>(string key, T value, int expirationMinutes);

    /// <summary>
    /// Almacena un valor en el cache con tiempo de expiración absoluto
    /// </summary>
    /// <typeparam name="T">Tipo del valor a almacenar</typeparam>
    /// <param name="key">Clave para el valor</param>
    /// <param name="value">Valor a almacenar</param>
    /// <param name="absoluteExpiration">Fecha y hora de expiración absoluta</param>
    void Set<T>(string key, T value, DateTimeOffset absoluteExpiration);

    /// <summary>
    /// Remueve un valor específico del cache
    /// </summary>
    /// <param name="key">Clave del valor a remover</param>
    /// <returns>True si el valor fue removido, false si no existía</returns>
    bool Remove(string key);

    /// <summary>
    /// Remueve múltiples valores del cache que coincidan con un prefijo
    /// </summary>
    /// <param name="prefix">Prefijo de las claves a remover</param>
    /// <returns>Número de elementos removidos</returns>
    int RemoveByPrefix(string prefix);

    /// <summary>
    /// Limpia todo el contenido del cache
    /// </summary>
    void Clear();

    /// <summary>
    /// Verifica si una clave existe en el cache
    /// </summary>
    /// <param name="key">Clave a verificar</param>
    /// <returns>True si la clave existe, false en caso contrario</returns>
    bool ContainsKey(string key);

    /// <summary>
    /// Obtiene información estadística del cache
    /// </summary>
    /// <returns>Estadísticas del cache</returns>
    CacheStatistics GetStatistics();

    /// <summary>
    /// Obtiene todas las claves actualmente en el cache
    /// </summary>
    /// <returns>Colección de claves en el cache</returns>
    IEnumerable<string> GetKeys();
}

/// <summary>
/// Información estadística del cache
/// </summary>
public class CacheStatistics
{
    public int TotalKeys { get; set; }
    public int HitCount { get; set; }
    public int MissCount { get; set; }
    public decimal HitRatio => TotalRequests > 0 ? (decimal)HitCount / TotalRequests * 100 : 0;
    public int TotalRequests => HitCount + MissCount;
    public DateTime LastAccess { get; set; }
    public long EstimatedMemoryUsage { get; set; }
}
