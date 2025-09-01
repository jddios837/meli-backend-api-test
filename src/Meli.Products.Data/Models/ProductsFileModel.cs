namespace Meli.Products.Data.Models;

/// <summary>
/// Modelo raíz que representa el archivo JSON completo con todos los productos
/// Incluye metadatos para versionado y control de integridad
/// </summary>
public class ProductsFileModel
{
    /// <summary>
    /// Lista principal de productos
    /// </summary>
    public List<ProductDataModel> Products { get; set; } = new();
    
    /// <summary>
    /// Lista de vendedores
    /// </summary>
    public List<SellerDataModel> Sellers { get; set; } = new();
    
    /// <summary>
    /// Metadatos del archivo
    /// </summary>
    public FileMetadataModel Metadata { get; set; } = new();
    
    /// <summary>
    /// Información de índices para optimizar búsquedas
    /// </summary>
    public IndexingInfoModel? IndexingInfo { get; set; }
}

/// <summary>
/// Metadatos del archivo de datos
/// </summary>
public class FileMetadataModel
{
    /// <summary>
    /// Número total de productos en el archivo
    /// </summary>
    public int TotalProducts { get; set; }
    
    /// <summary>
    /// Número total de vendedores en el archivo
    /// </summary>
    public int TotalSellers { get; set; }
    
    /// <summary>
    /// Fecha de última actualización del archivo
    /// </summary>
    public DateTimeOffset LastUpdated { get; set; }
    
    /// <summary>
    /// Versión del esquema de datos
    /// </summary>
    public string SchemaVersion { get; set; } = "1.0.0";
    
    /// <summary>
    /// Versión de la aplicación que generó el archivo
    /// </summary>
    public string? AppVersion { get; set; }
    
    /// <summary>
    /// Hash de integridad del contenido
    /// </summary>
    public string? ContentHash { get; set; }
    
    /// <summary>
    /// Tamaño del archivo en bytes
    /// </summary>
    public long FileSizeBytes { get; set; }
    
    /// <summary>
    /// Información de categorías disponibles
    /// </summary>
    public List<CategoryInfoModel> Categories { get; set; } = new();
    
    /// <summary>
    /// Estadísticas generales
    /// </summary>
    public DataStatisticsModel Statistics { get; set; } = new();
}

/// <summary>
/// Información de categorías
/// </summary>
public class CategoryInfoModel
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? ParentId { get; set; }
    public int ProductCount { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// Estadísticas generales de los datos
/// </summary>
public class DataStatisticsModel
{
    public int ActiveProducts { get; set; }
    public int PausedProducts { get; set; }
    public int ClosedProducts { get; set; }
    public int ActiveSellers { get; set; }
    public int OfficialStores { get; set; }
    public decimal AverageProductRating { get; set; }
    public decimal AverageSellerRating { get; set; }
    public int TotalReviews { get; set; }
    public int TotalQuestions { get; set; }
    public int TotalImages { get; set; }
    
    /// <summary>
    /// Distribución por condición de producto
    /// </summary>
    public Dictionary<string, int> ConditionDistribution { get; set; } = new();
    
    /// <summary>
    /// Distribución por tipo de listing
    /// </summary>
    public Dictionary<string, int> ListingTypeDistribution { get; set; } = new();
    
    /// <summary>
    /// Rangos de precio más comunes
    /// </summary>
    public List<PriceRangeModel> PriceRanges { get; set; } = new();
}

/// <summary>
/// Información de rango de precios
/// </summary>
public class PriceRangeModel
{
    public decimal MinPrice { get; set; }
    public decimal MaxPrice { get; set; }
    public int ProductCount { get; set; }
    public decimal Percentage { get; set; }
}

/// <summary>
/// Información de indexación para optimizar búsquedas
/// </summary>
public class IndexingInfoModel
{
    /// <summary>
    /// Fecha de creación del índice
    /// </summary>
    public DateTimeOffset CreatedAt { get; set; }
    
    /// <summary>
    /// Palabras clave indexadas para búsqueda de texto
    /// </summary>
    public Dictionary<string, List<string>> KeywordIndex { get; set; } = new();
    
    /// <summary>
    /// Índice por categoría
    /// </summary>
    public Dictionary<string, List<string>> CategoryIndex { get; set; } = new();
    
    /// <summary>
    /// Índice por vendedor
    /// </summary>
    public Dictionary<string, List<string>> SellerIndex { get; set; } = new();
    
    /// <summary>
    /// Índice por marca
    /// </summary>
    public Dictionary<string, List<string>> BrandIndex { get; set; } = new();
    
    /// <summary>
    /// Índice por rango de precios
    /// </summary>
    public Dictionary<string, List<string>> PriceRangeIndex { get; set; } = new();
}
