namespace Meli.Products.Domain.Enums;

/// <summary>
/// Estado del producto en el sistema según MercadoLibre
/// </summary>
public enum ProductStatus
{
    /// <summary>
    /// Producto activo y disponible para compra
    /// </summary>
    Active,

    /// <summary>
    /// Producto pausado temporalmente por el vendedor
    /// </summary>
    Paused,

    /// <summary>
    /// Producto cerrado (no disponible para compra)
    /// </summary>
    Closed,

    /// <summary>
    /// Producto sin stock disponible
    /// </summary>
    OutOfStock,

    /// <summary>
    /// Producto en proceso de moderación
    /// </summary>
    UnderReview
}

/// <summary>
/// Extensiones para ProductStatus
/// </summary>
public static class ProductStatusExtensions
{
    /// <summary>
    /// Obtiene la descripción en español para mostrar en UI
    /// </summary>
    public static string GetDisplayName(this ProductStatus status)
    {
        return status switch
        {
            ProductStatus.Active => "Activo",
            ProductStatus.Paused => "Pausado",
            ProductStatus.Closed => "Cerrado",
            ProductStatus.OutOfStock => "Sin stock",
            ProductStatus.UnderReview => "En revisión",
            _ => status.ToString()
        };
    }

    /// <summary>
    /// Verifica si el producto está disponible para compra
    /// </summary>
    public static bool IsAvailableForPurchase(this ProductStatus status)
    {
        return status == ProductStatus.Active;
    }

    /// <summary>
    /// Verifica si el producto es visible en búsquedas
    /// </summary>
    public static bool IsVisibleInSearch(this ProductStatus status)
    {
        return status is ProductStatus.Active or ProductStatus.OutOfStock;
    }
}
