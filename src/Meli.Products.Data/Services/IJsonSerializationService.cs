namespace Meli.Products.Data.Services;

/// <summary>
/// Contrato para operaciones de serialización JSON
/// Abstrae la serialización/deserialización para facilitar testing y configuración centralizada
/// </summary>
public interface IJsonSerializationService
{
    /// <summary>
    /// Serializa un objeto a JSON string
    /// </summary>
    /// <typeparam name="T">Tipo del objeto a serializar</typeparam>
    /// <param name="obj">Objeto a serializar</param>
    /// <returns>JSON string del objeto</returns>
    /// <exception cref="JsonSerializationException">Si ocurre un error durante la serialización</exception>
    string Serialize<T>(T obj);

    /// <summary>
    /// Serializa un objeto a JSON string de forma asíncrona
    /// </summary>
    /// <typeparam name="T">Tipo del objeto a serializar</typeparam>
    /// <param name="obj">Objeto a serializar</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>JSON string del objeto</returns>
    /// <exception cref="JsonSerializationException">Si ocurre un error durante la serialización</exception>
    Task<string> SerializeAsync<T>(T obj, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deserializa un JSON string a un objeto del tipo especificado
    /// </summary>
    /// <typeparam name="T">Tipo del objeto destino</typeparam>
    /// <param name="json">JSON string a deserializar</param>
    /// <returns>Objeto deserializado o null si el JSON es null/vacío</returns>
    /// <exception cref="JsonSerializationException">Si ocurre un error durante la deserialización</exception>
    T? Deserialize<T>(string json);

    /// <summary>
    /// Deserializa un JSON string a un objeto del tipo especificado de forma asíncrona
    /// </summary>
    /// <typeparam name="T">Tipo del objeto destino</typeparam>
    /// <param name="json">JSON string a deserializar</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Objeto deserializado o null si el JSON es null/vacío</returns>
    /// <exception cref="JsonSerializationException">Si ocurre un error durante la deserialización</exception>
    Task<T?> DeserializeAsync<T>(string json, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deserializa un stream JSON a un objeto del tipo especificado de forma asíncrona
    /// </summary>
    /// <typeparam name="T">Tipo del objeto destino</typeparam>
    /// <param name="stream">Stream con contenido JSON</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Objeto deserializado o null si el stream está vacío</returns>
    /// <exception cref="JsonSerializationException">Si ocurre un error durante la deserialización</exception>
    Task<T?> DeserializeFromStreamAsync<T>(Stream stream, CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifica si un string es un JSON válido
    /// </summary>
    /// <param name="json">JSON string a validar</param>
    /// <returns>True si es JSON válido, false en caso contrario</returns>
    bool IsValidJson(string json);

    /// <summary>
    /// Intenta deserializar un JSON string sin lanzar excepciones
    /// </summary>
    /// <typeparam name="T">Tipo del objeto destino</typeparam>
    /// <param name="json">JSON string a deserializar</param>
    /// <param name="result">Objeto deserializado si es exitoso</param>
    /// <returns>True si la deserialización fue exitosa, false en caso contrario</returns>
    bool TryDeserialize<T>(string json, out T? result);
}

/// <summary>
/// Excepción personalizada para errores de serialización JSON
/// </summary>
public class JsonSerializationException : Exception
{
    public JsonSerializationException(string message) : base(message)
    {
    }

    public JsonSerializationException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
