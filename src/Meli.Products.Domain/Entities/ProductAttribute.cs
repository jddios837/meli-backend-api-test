namespace Meli.Products.Domain.Entities;

/// <summary>
/// Entidad que representa un atributo técnico de producto
/// Basada en el sistema de atributos de MercadoLibre (marca, modelo, color, etc.)
/// </summary>
public class ProductAttribute : IEquatable<ProductAttribute>
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Value { get; private set; }
    public string? Unit { get; private set; }
    public bool IsHighlight { get; private set; }
    public int Order { get; private set; }

    // Constructor privado para serialización
    private ProductAttribute()
    {
        Id = default;
        Name = string.Empty;
        Value = string.Empty;
    }

    private ProductAttribute(Guid id, string name, string value, string? unit, bool isHighlight, int order)
    {
        Id = id;
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Value = value ?? throw new ArgumentNullException(nameof(value));
        Unit = unit;
        IsHighlight = isHighlight;
        Order = order;
    }

    /// <summary>
    /// Crea un nuevo atributo de producto
    /// </summary>
    public static ProductAttribute Create(string name, string value, string? unit = null, bool isHighlight = false, int order = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty", nameof(name));

        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Value cannot be null or empty", nameof(value));

        if (order < 0)
            throw new ArgumentException("Order cannot be negative", nameof(order));

        // Normalizar nombre
        var normalizedName = NormalizeName(name);
        
        return new ProductAttribute(Guid.NewGuid(), normalizedName, value.Trim(), unit?.Trim(), isHighlight, order);
    }

    /// <summary>
    /// Factory methods para atributos estándar de MercadoLibre
    /// </summary>
    public static ProductAttribute Brand(string value) 
        => Create("Marca", value, isHighlight: true, order: 1);

    public static ProductAttribute Model(string value) 
        => Create("Modelo", value, isHighlight: true, order: 2);

    public static ProductAttribute Color(string value) 
        => Create("Color", value, isHighlight: true, order: 3);

    public static ProductAttribute Size(string value) 
        => Create("Talle", value, isHighlight: true, order: 4);

    public static ProductAttribute Weight(decimal value, string unit = "kg") 
        => Create("Peso", value.ToString("F2"), unit, order: 10);

    public static ProductAttribute Dimensions(string value, string unit = "cm") 
        => Create("Dimensiones", value, unit, order: 11);

    public static ProductAttribute Material(string value) 
        => Create("Material", value, order: 15);

    public static ProductAttribute Origin(string value) 
        => Create("Origen", value, order: 20);

    public static ProductAttribute Warranty(string value) 
        => Create("Garantía", value, order: 25);

    /// <summary>
    /// Actualiza el valor del atributo
    /// </summary>
    public void UpdateValue(string newValue)
    {
        if (string.IsNullOrWhiteSpace(newValue))
            throw new ArgumentException("Value cannot be null or empty", nameof(newValue));

        Value = newValue.Trim();
    }

    /// <summary>
    /// Actualiza la unidad del atributo
    /// </summary>
    public void UpdateUnit(string? newUnit)
    {
        Unit = newUnit?.Trim();
    }

    /// <summary>
    /// Marca o desmarca como atributo destacado
    /// </summary>
    public void SetHighlight(bool highlight)
    {
        IsHighlight = highlight;
    }

    /// <summary>
    /// Actualiza el orden del atributo
    /// </summary>
    public void UpdateOrder(int newOrder)
    {
        if (newOrder < 0)
            throw new ArgumentException("Order cannot be negative", nameof(newOrder));

        Order = newOrder;
    }

    /// <summary>
    /// Obtiene el valor formateado para mostrar en UI
    /// </summary>
    public string GetFormattedValue()
    {
        if (string.IsNullOrEmpty(Unit))
            return Value;

        return $"{Value} {Unit}";
    }

    /// <summary>
    /// Verifica si es un atributo técnico importante
    /// </summary>
    public bool IsTechnicalSpec => IsStandardTechnicalAttribute(Name);

    /// <summary>
    /// Normaliza el nombre del atributo
    /// </summary>
    private static string NormalizeName(string name)
    {
        // Capitalizar primera letra de cada palabra
        return System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(name.Trim().ToLower());
    }

    /// <summary>
    /// Verifica si es un atributo técnico estándar
    /// </summary>
    private static bool IsStandardTechnicalAttribute(string name)
    {
        var technicalAttributes = new[]
        {
            "Marca", "Modelo", "Color", "Talle", "Peso", "Dimensiones", 
            "Material", "Origen", "Garantía", "Voltaje", "Potencia", 
            "Capacidad", "Resolución", "Memoria", "Procesador"
        };

        return technicalAttributes.Contains(name, StringComparer.OrdinalIgnoreCase);
    }

    public bool Equals(ProductAttribute? other)
        => other is not null && Id == other.Id;

    public override bool Equals(object? obj)
        => obj is ProductAttribute other && Equals(other);

    public override int GetHashCode()
        => Id.GetHashCode();

    public override string ToString()
        => $"{Name}: {GetFormattedValue()}";

    public static bool operator ==(ProductAttribute? left, ProductAttribute? right)
        => left?.Equals(right) ?? right is null;

    public static bool operator !=(ProductAttribute? left, ProductAttribute? right)
        => !(left == right);
}
