namespace Meli.Products.Data.Models;

/// <summary>
/// Modelo de datos para atributos de productos
/// </summary>
public class ProductAttributeDataModel
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string? ValueName { get; set; }
    public string AttributeGroupId { get; set; } = string.Empty;
    public string AttributeGroupName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;  // text, number, boolean, list, etc.
    public bool IsRequired { get; set; }
    public bool IsVisible { get; set; } = true;
    public int SortOrder { get; set; }
    
    // Para atributos con opciones predefinidas
    public List<AttributeOptionDataModel>? Options { get; set; }
    
    // Metadatos adicionales
    public Dictionary<string, object>? Metadata { get; set; }
}

/// <summary>
/// Modelo de datos para opciones de atributos
/// </summary>
public class AttributeOptionDataModel
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
}
