namespace Meli.Products.Data.Models;

/// <summary>
/// Modelo de datos para serialización JSON del producto principal
/// Representa la estructura exacta que se almacenará en el archivo JSON
/// </summary>
public class ProductDataModel
{
    // Información básica del producto
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public PriceDataModel Price { get; set; } = new();
    public PriceDataModel? OriginalPrice { get; set; }
    public string Condition { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string ListingType { get; set; } = string.Empty;

    // Información de inventario
    public int AvailableQuantity { get; set; }
    public int SoldQuantity { get; set; }

    // Información del vendedor
    public string SellerId { get; set; } = string.Empty;
    
    // Información completa del vendedor (estructura del JSON)
    public SellerInfoDataModel? Seller { get; set; }

    // Información de marca y modelo
    public string? Brand { get; set; }
    public string? Model { get; set; }

    // Categoría y clasificación
    public string CategoryId { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;

    // Fechas importantes
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset LastModified { get; set; }
    public DateTimeOffset? EndDate { get; set; }

    // Analytics y métricas
    public int ViewCount { get; set; }
    public RatingDataModel Rating { get; set; } = new();

    // Información adicional
    public string? WarrantyInfo { get; set; }
    public bool HasFreeShipping { get; set; }
    public ProductShippingInfoDataModel? ShippingInfo { get; set; }

    // Colecciones de entidades relacionadas
    public List<ProductImageDataModel> Images { get; set; } = new();
    public List<ProductAttributeDataModel> Attributes { get; set; } = new();
    public List<ProductQuestionDataModel> Questions { get; set; } = new();
    public List<ProductReviewDataModel> Reviews { get; set; } = new();

    // Campos calculados para optimizar consultas
    public bool IsAvailable { get; set; }
    public string? PrimaryImageUrl { get; set; }
    public decimal? DiscountPercentage { get; set; }
    public List<string> Tags { get; set; } = new();
}

/// <summary>
/// Modelo de datos para información de precio
/// </summary>
public class PriceDataModel
{
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "ARS";
}

/// <summary>
/// Modelo de datos para rating/calificación
/// </summary>
public class RatingDataModel
{
    public decimal Average { get; set; }
    public int Total { get; set; }
    public Dictionary<int, int> Distribution { get; set; } = new();
}

/// <summary>
/// Modelo de datos para información de envío
/// </summary>
public class ProductShippingInfoDataModel
{
    public bool FreeShipping { get; set; }
    public string Mode { get; set; } = string.Empty;
    public List<ShippingMethodDataModel> Methods { get; set; } = new();
    public SellerLocationDataModel? LocalPickup { get; set; }
}

/// <summary>
/// Modelo de datos para método de envío
/// </summary>
public class ShippingMethodDataModel
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public PriceDataModel Cost { get; set; } = new();
    public int EstimatedDeliveryDays { get; set; }
}

/// <summary>
/// Modelo de datos para ubicación del vendedor
/// </summary>
public class SellerLocationDataModel
{
    public string Country { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string? ZipCode { get; set; }
    public string? Address { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
}

/// <summary>
/// Modelo de datos para información del vendedor (estructura del JSON)
/// </summary>
public class SellerInfoDataModel
{
    public string Id { get; set; } = string.Empty;
    public string Nickname { get; set; } = string.Empty;
    public bool IsOfficialStore { get; set; }
    public RatingDataModel? Rating { get; set; }
    public SellerLocationDataModel? Location { get; set; }
}
