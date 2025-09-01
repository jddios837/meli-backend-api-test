using Meli.Products.Domain.ValueObjects;

namespace Meli.Products.Domain.Events;

/// <summary>
/// Evento que se levanta cuando se solicitan los detalles completos de un producto
/// Útil para analytics de engagement y optimización
/// </summary>
public class ProductDetailsRequestedEvent : DomainEvent
{
    /// <summary>
    /// ID del producto del cual se solicitaron detalles
    /// </summary>
    public ProductId ProductId { get; }

    /// <summary>
    /// ID del vendedor del producto
    /// </summary>
    public SellerId SellerId { get; }

    /// <summary>
    /// Identificador del usuario que solicitó los detalles (opcional)
    /// </summary>
    public string? UserIdentifier { get; }

    /// <summary>
    /// Tipo de detalle solicitado (completo, imágenes, preguntas, etc.)
    /// </summary>
    public ProductDetailType DetailType { get; }

    /// <summary>
    /// Origen de la solicitud (API, web, mobile, etc.)
    /// </summary>
    public string RequestSource { get; }

    /// <summary>
    /// Contexto adicional de la solicitud
    /// </summary>
    public ProductRequestContext Context { get; }

    /// <summary>
    /// Constructor para nuevo evento
    /// </summary>
    public ProductDetailsRequestedEvent(ProductId productId, SellerId sellerId, string? userIdentifier, 
                                       ProductDetailType detailType, string requestSource, ProductRequestContext context)
        : base()
    {
        ProductId = productId ?? throw new ArgumentNullException(nameof(productId));
        SellerId = sellerId ?? throw new ArgumentNullException(nameof(sellerId));
        UserIdentifier = userIdentifier;
        DetailType = detailType;
        RequestSource = requestSource ?? "unknown";
        Context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Constructor para reconstrucción desde persistencia
    /// </summary>
    public ProductDetailsRequestedEvent(Guid id, DateTimeOffset occurredOn, ProductId productId, SellerId sellerId,
                                       string? userIdentifier, ProductDetailType detailType, string requestSource, 
                                       ProductRequestContext context)
        : base(id, occurredOn)
    {
        ProductId = productId ?? throw new ArgumentNullException(nameof(productId));
        SellerId = sellerId ?? throw new ArgumentNullException(nameof(sellerId));
        UserIdentifier = userIdentifier;
        DetailType = detailType;
        RequestSource = requestSource ?? "unknown";
        Context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public override string ToString()
    {
        return $"Product {ProductId} details ({DetailType}) requested by {UserIdentifier ?? "anonymous"} from {RequestSource} at {OccurredOn:yyyy-MM-dd HH:mm:ss}";
    }
}

/// <summary>
/// Tipo de detalle de producto solicitado
/// </summary>
public enum ProductDetailType
{
    /// <summary>
    /// Información completa del producto
    /// </summary>
    FullProduct,

    /// <summary>
    /// Solo imágenes del producto
    /// </summary>
    Images,

    /// <summary>
    /// Solo preguntas y respuestas
    /// </summary>
    Questions,

    /// <summary>
    /// Solo reseñas y opiniones
    /// </summary>
    Reviews,

    /// <summary>
    /// Solo productos relacionados
    /// </summary>
    RelatedProducts,

    /// <summary>
    /// Solo atributos técnicos
    /// </summary>
    Attributes,

    /// <summary>
    /// Solo información del vendedor
    /// </summary>
    SellerInfo
}

/// <summary>
/// Contexto adicional de una solicitud de detalles de producto
/// </summary>
public class ProductRequestContext
{
    /// <summary>
    /// Dirección IP del solicitante
    /// </summary>
    public string? IpAddress { get; }

    /// <summary>
    /// User Agent del cliente
    /// </summary>
    public string? UserAgent { get; }

    /// <summary>
    /// Tiempo de respuesta del request en millisegundos
    /// </summary>
    public long? ResponseTimeMs { get; }

    /// <summary>
    /// Indica si el request fue servido desde cache
    /// </summary>
    public bool ServedFromCache { get; }

    /// <summary>
    /// ID de sesión del usuario (si aplica)
    /// </summary>
    public string? SessionId { get; }

    /// <summary>
    /// Parámetros adicionales del request
    /// </summary>
    public Dictionary<string, string> AdditionalParams { get; }

    public ProductRequestContext(string? ipAddress = null, string? userAgent = null, 
                                long? responseTimeMs = null, bool servedFromCache = false,
                                string? sessionId = null, Dictionary<string, string>? additionalParams = null)
    {
        IpAddress = ipAddress;
        UserAgent = userAgent;
        ResponseTimeMs = responseTimeMs;
        ServedFromCache = servedFromCache;
        SessionId = sessionId;
        AdditionalParams = additionalParams ?? new Dictionary<string, string>();
    }

    /// <summary>
    /// Contexto vacío para casos simples
    /// </summary>
    public static ProductRequestContext Empty => new();

    /// <summary>
    /// Verifica si el request fue rápido (menos de 200ms)
    /// </summary>
    public bool IsFastRequest => ResponseTimeMs.HasValue && ResponseTimeMs.Value < 200;

    /// <summary>
    /// Verifica si el request fue lento (más de 1000ms)
    /// </summary>
    public bool IsSlowRequest => ResponseTimeMs.HasValue && ResponseTimeMs.Value > 1000;

    /// <summary>
    /// Agrega un parámetro adicional
    /// </summary>
    public void AddParam(string key, string value)
    {
        if (!string.IsNullOrWhiteSpace(key) && !string.IsNullOrWhiteSpace(value))
        {
            AdditionalParams[key] = value;
        }
    }
}
