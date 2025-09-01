using Meli.Products.Domain.ValueObjects;

namespace Meli.Products.Domain.Events;

/// <summary>
/// Evento que se levanta cuando un producto es visualizado
/// Útil para analytics y recomendaciones
/// </summary>
public class ProductViewedEvent : DomainEvent
{
    /// <summary>
    /// ID del producto que fue visualizado
    /// </summary>
    public ProductId ProductId { get; }

    /// <summary>
    /// ID del vendedor del producto
    /// </summary>
    public SellerId SellerId { get; }

    /// <summary>
    /// IP o identificador del usuario que vio el producto (opcional)
    /// </summary>
    public string? UserIdentifier { get; }

    /// <summary>
    /// Origen de la vista (búsqueda, categoría, producto relacionado, etc.)
    /// </summary>
    public string ViewSource { get; }

    /// <summary>
    /// Información adicional del contexto de visualización
    /// </summary>
    public ProductViewContext Context { get; }

    /// <summary>
    /// Constructor para nuevo evento
    /// </summary>
    public ProductViewedEvent(ProductId productId, SellerId sellerId, string? userIdentifier, string viewSource, ProductViewContext context)
        : base()
    {
        ProductId = productId ?? throw new ArgumentNullException(nameof(productId));
        SellerId = sellerId ?? throw new ArgumentNullException(nameof(sellerId));
        UserIdentifier = userIdentifier;
        ViewSource = viewSource ?? "direct";
        Context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Constructor para reconstrucción desde persistencia
    /// </summary>
    public ProductViewedEvent(Guid id, DateTimeOffset occurredOn, ProductId productId, SellerId sellerId, 
                             string? userIdentifier, string viewSource, ProductViewContext context)
        : base(id, occurredOn)
    {
        ProductId = productId ?? throw new ArgumentNullException(nameof(productId));
        SellerId = sellerId ?? throw new ArgumentNullException(nameof(sellerId));
        UserIdentifier = userIdentifier;
        ViewSource = viewSource ?? "direct";
        Context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public override string ToString()
    {
        return $"Product {ProductId} viewed by {UserIdentifier ?? "anonymous"} from {ViewSource} at {OccurredOn:yyyy-MM-dd HH:mm:ss}";
    }
}

/// <summary>
/// Contexto adicional de una visualización de producto
/// </summary>
public class ProductViewContext
{
    /// <summary>
    /// User Agent del navegador (opcional)
    /// </summary>
    public string? UserAgent { get; }

    /// <summary>
    /// URL de referencia de donde vino el usuario
    /// </summary>
    public string? ReferrerUrl { get; }

    /// <summary>
    /// Término de búsqueda que llevó al producto (si aplica)
    /// </summary>
    public string? SearchTerm { get; }

    /// <summary>
    /// Categoría desde donde se accedió al producto
    /// </summary>
    public string? Category { get; }

    /// <summary>
    /// Dispositivo usado (mobile, desktop, tablet)
    /// </summary>
    public string? Device { get; }

    /// <summary>
    /// País/región del usuario
    /// </summary>
    public string? Country { get; }

    public ProductViewContext(string? userAgent = null, string? referrerUrl = null, 
                             string? searchTerm = null, string? category = null, 
                             string? device = null, string? country = null)
    {
        UserAgent = userAgent;
        ReferrerUrl = referrerUrl;
        SearchTerm = searchTerm;
        Category = category;
        Device = device;
        Country = country;
    }

    /// <summary>
    /// Contexto vacío para casos simples
    /// </summary>
    public static ProductViewContext Empty => new();

    /// <summary>
    /// Verifica si la vista vino desde una búsqueda
    /// </summary>
    public bool IsFromSearch => !string.IsNullOrWhiteSpace(SearchTerm);

    /// <summary>
    /// Verifica si la vista vino desde una categoría
    /// </summary>
    public bool IsFromCategory => !string.IsNullOrWhiteSpace(Category);

    /// <summary>
    /// Verifica si es desde dispositivo móvil
    /// </summary>
    public bool IsMobile => Device?.ToLowerInvariant() == "mobile";
}
