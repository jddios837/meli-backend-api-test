namespace Meli.Products.Domain.Enums;

/// <summary>
/// Condición del producto según estándares de MercadoLibre
/// </summary>
public enum ProductCondition
{
    /// <summary>
    /// Producto nuevo, sin uso
    /// </summary>
    New,

    /// <summary>
    /// Producto usado en buen estado
    /// </summary>
    Used,

    /// <summary>
    /// Producto reacondicionado o refabricado
    /// </summary>
    Refurbished
}

/// <summary>
/// Extensiones para ProductCondition
/// </summary>
public static class ProductConditionExtensions
{
    /// <summary>
    /// Obtiene la descripción en español para mostrar en UI
    /// </summary>
    public static string GetDisplayName(this ProductCondition condition)
    {
        return condition switch
        {
            ProductCondition.New => "Nuevo",
            ProductCondition.Used => "Usado",
            ProductCondition.Refurbished => "Reacondicionado",
            _ => condition.ToString()
        };
    }

    /// <summary>
    /// Verifica si la condición permite garantía
    /// </summary>
    public static bool AllowsWarranty(this ProductCondition condition)
    {
        return condition is ProductCondition.New or ProductCondition.Refurbished;
    }
}
