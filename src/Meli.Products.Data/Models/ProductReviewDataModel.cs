namespace Meli.Products.Data.Models;

/// <summary>
/// Modelo de datos para reseñas/opiniones de productos
/// </summary>
public class ProductReviewDataModel
{
    public string Id { get; set; } = string.Empty;
    public int Rating { get; set; }  // 1-5 estrellas
    public string? Comment { get; set; }
    public string? Title { get; set; }
    public DateTimeOffset DateCreated { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserNickname { get; set; } = string.Empty;
    public bool IsVerifiedPurchase { get; set; }
    public string? OrderId { get; set; }
    
    // Valoraciones detalladas
    public ProductReviewDetailsDataModel? Details { get; set; }
    
    // Reacciones de otros usuarios
    public int HelpfulCount { get; set; }
    public int NotHelpfulCount { get; set; }
    
    // Información de moderación
    public bool IsDeleted { get; set; }
    public bool IsApproved { get; set; } = true;
    public string? ModerationReason { get; set; }
    
    // Respuesta del vendedor
    public SellerResponseDataModel? SellerResponse { get; set; }
    
    // Medios adjuntos
    public List<ReviewMediaDataModel>? Media { get; set; }
}

/// <summary>
/// Modelo de datos para valoraciones detalladas de la reseña
/// </summary>
public class ProductReviewDetailsDataModel
{
    public int? QualityRating { get; set; }         // Calidad del producto
    public int? ValueRating { get; set; }           // Relación precio-calidad
    public int? ShippingRating { get; set; }        // Velocidad/calidad del envío
    public int? PackagingRating { get; set; }       // Calidad del empaque
    public int? SellerServiceRating { get; set; }   // Atención del vendedor
}

/// <summary>
/// Modelo de datos para respuesta del vendedor a una reseña
/// </summary>
public class SellerResponseDataModel
{
    public string Text { get; set; } = string.Empty;
    public DateTimeOffset DateCreated { get; set; }
    public string SellerNickname { get; set; } = string.Empty;
    public bool IsDeleted { get; set; }
}

/// <summary>
/// Modelo de datos para medios adjuntos en reseñas (fotos/videos)
/// </summary>
public class ReviewMediaDataModel
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;  // image, video
    public string Url { get; set; } = string.Empty;
    public string? ThumbnailUrl { get; set; }
    public int? Width { get; set; }
    public int? Height { get; set; }
    public long? SizeBytes { get; set; }
    public string? Caption { get; set; }
}
