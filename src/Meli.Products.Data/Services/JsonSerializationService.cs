using System.Text.Json;
using System.Text.Json.Serialization;

namespace Meli.Products.Data.Services;

/// <summary>
/// Implementación del servicio de serialización JSON usando System.Text.Json
/// Configurado para optimizar performance y compatibilidad con el dominio
/// </summary>
public class JsonSerializationService : IJsonSerializationService
{
    private readonly JsonSerializerOptions _options;

    public JsonSerializationService()
    {
        _options = CreateJsonSerializerOptions();
    }

    public JsonSerializationService(JsonSerializerOptions? options)
    {
        _options = options ?? CreateJsonSerializerOptions();
    }

    /// <summary>
    /// Crea las opciones de configuración para el serializador JSON
    /// </summary>
    private static JsonSerializerOptions CreateJsonSerializerOptions()
    {
        var options = new JsonSerializerOptions
        {
            // Configuración de nombres de propiedades
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DictionaryKeyPolicy = JsonNamingPolicy.CamelCase,
            
            // Configuración de indentación para legibilidad en desarrollo
            WriteIndented = true,
            
            // Configuración de valores por defecto
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            IgnoreReadOnlyProperties = false,
            
            // Configuración de números y fechas
            NumberHandling = JsonNumberHandling.AllowReadingFromString,
            
            // Configuración de enums
            Converters = { new JsonStringEnumConverter() },
            
            // Configuración de encoding
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            
            // Configuración de performance
            AllowTrailingCommas = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            
            // Configuración de tipos no definidos
            UnknownTypeHandling = JsonUnknownTypeHandling.JsonElement,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip
        };

        return options;
    }

    /// <inheritdoc />
    public string Serialize<T>(T obj)
    {
        try
        {
            if (obj == null)
                return "null";

            return JsonSerializer.Serialize(obj, _options);
        }
        catch (JsonException ex)
        {
            throw new JsonSerializationException($"Error al serializar objeto de tipo {typeof(T).Name}: {ex.Message}", ex);
        }
        catch (NotSupportedException ex)
        {
            throw new JsonSerializationException($"Tipo {typeof(T).Name} no soportado para serialización: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new JsonSerializationException($"Error inesperado al serializar objeto de tipo {typeof(T).Name}: {ex.Message}", ex);
        }
    }

    /// <inheritdoc />
    public async Task<string> SerializeAsync<T>(T obj, CancellationToken cancellationToken = default)
    {
        try
        {
            if (obj == null)
                return "null";

            using var stream = new MemoryStream();
            await JsonSerializer.SerializeAsync(stream, obj, _options, cancellationToken)
                .ConfigureAwait(false);
            
            stream.Position = 0;
            using var reader = new StreamReader(stream);
            return await reader.ReadToEndAsync(cancellationToken)
                .ConfigureAwait(false);
        }
        catch (JsonException ex)
        {
            throw new JsonSerializationException($"Error al serializar objeto de tipo {typeof(T).Name}: {ex.Message}", ex);
        }
        catch (NotSupportedException ex)
        {
            throw new JsonSerializationException($"Tipo {typeof(T).Name} no soportado para serialización: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new JsonSerializationException($"Error inesperado al serializar objeto de tipo {typeof(T).Name}: {ex.Message}", ex);
        }
    }

    /// <inheritdoc />
    public T? Deserialize<T>(string json)
    {
        if (string.IsNullOrWhiteSpace(json) || json == "null")
            return default;

        try
        {
            return JsonSerializer.Deserialize<T>(json, _options);
        }
        catch (JsonException ex)
        {
            throw new JsonSerializationException($"Error al deserializar JSON a tipo {typeof(T).Name}: {ex.Message}", ex);
        }
        catch (NotSupportedException ex)
        {
            throw new JsonSerializationException($"Tipo {typeof(T).Name} no soportado para deserialización: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new JsonSerializationException($"Error inesperado al deserializar JSON a tipo {typeof(T).Name}: {ex.Message}", ex);
        }
    }

    /// <inheritdoc />
    public async Task<T?> DeserializeAsync<T>(string json, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(json) || json == "null")
            return default;

        try
        {
            using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(json));
            return await JsonSerializer.DeserializeAsync<T>(stream, _options, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (JsonException ex)
        {
            throw new JsonSerializationException($"Error al deserializar JSON a tipo {typeof(T).Name}: {ex.Message}", ex);
        }
        catch (NotSupportedException ex)
        {
            throw new JsonSerializationException($"Tipo {typeof(T).Name} no soportado para deserialización: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new JsonSerializationException($"Error inesperado al deserializar JSON a tipo {typeof(T).Name}: {ex.Message}", ex);
        }
    }

    /// <inheritdoc />
    public async Task<T?> DeserializeFromStreamAsync<T>(Stream stream, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(stream);

        if (!stream.CanRead)
            throw new ArgumentException("El stream debe ser legible", nameof(stream));

        try
        {
            return await JsonSerializer.DeserializeAsync<T>(stream, _options, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (JsonException ex)
        {
            throw new JsonSerializationException($"Error al deserializar stream JSON a tipo {typeof(T).Name}: {ex.Message}", ex);
        }
        catch (NotSupportedException ex)
        {
            throw new JsonSerializationException($"Tipo {typeof(T).Name} no soportado para deserialización: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new JsonSerializationException($"Error inesperado al deserializar stream JSON a tipo {typeof(T).Name}: {ex.Message}", ex);
        }
    }

    /// <inheritdoc />
    public bool IsValidJson(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return false;

        try
        {
            using var document = JsonDocument.Parse(json);
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <inheritdoc />
    public bool TryDeserialize<T>(string json, out T? result)
    {
        result = default;

        if (string.IsNullOrWhiteSpace(json) || json == "null")
            return false;

        try
        {
            result = JsonSerializer.Deserialize<T>(json, _options);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
