namespace Meli.Products.Data.Models;

/// <summary>
/// Modelo de datos para imágenes de productos
/// </summary>
public class ProductImageDataModel
{
    public string Id { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string? SecureUrl { get; set; }
    public string? Alt { get; set; }
    public bool IsPrimary { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public int SortOrder { get; set; }
    
    // Variaciones de tamaño para optimización
    public ProductImageVariationsDataModel? Variations { get; set; }
}

/// <summary>
/// Modelo de datos para variaciones de tamaño de imagen
/// </summary>
public class ProductImageVariationsDataModel
{
    public string? Thumbnail { get; set; }      // 90x90
    public string? Small { get; set; }          // 180x180
    public string? Medium { get; set; }         // 340x340
    public string? Large { get; set; }          // 680x680
    public string? ExtraLarge { get; set; }     // 1200x1200
}
