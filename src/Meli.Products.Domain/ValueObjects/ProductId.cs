namespace Meli.Products.Domain.ValueObjects;

/// <summary>
/// Value Object que representa un identificador único de producto
/// Basado en el formato de IDs de MercadoLibre (ej: MLB123456789)
/// </summary>
public sealed class ProductId : IEquatable<ProductId>
{
    public string Value { get; }

    private ProductId(string value)
    {
        Value = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Crea un nuevo ProductId único
    /// </summary>
    public static ProductId NewId()
    {
        // Formato similar a MercadoLibre: MLB + timestamp + random
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var random = Random.Shared.Next(1000, 9999);
        return new ProductId($"MLB{timestamp}{random}");
    }

    /// <summary>
    /// Crea un ProductId desde un string existente
    /// </summary>
    public static ProductId From(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("ProductId cannot be null or empty", nameof(value));

        if (value.Length < 5)
            throw new ArgumentException("ProductId must be at least 5 characters long", nameof(value));

        if (!value.StartsWith("MLB"))
            throw new ArgumentException("ProductId must start with 'MLB'", nameof(value));

        return new ProductId(value);
    }

    /// <summary>
    /// Conversión implícita a string
    /// </summary>
    public static implicit operator string(ProductId productId)
        => productId?.Value ?? string.Empty;

    /// <summary>
    /// Conversión explícita desde string
    /// </summary>
    public static explicit operator ProductId(string value)
        => From(value);

    public bool Equals(ProductId? other)
        => other is not null && Value.Equals(other.Value, StringComparison.OrdinalIgnoreCase);

    public override bool Equals(object? obj)
        => obj is ProductId other && Equals(other);

    public override int GetHashCode()
        => Value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    public override string ToString()
        => Value;

    public static bool operator ==(ProductId? left, ProductId? right)
        => left?.Equals(right) ?? right is null;

    public static bool operator !=(ProductId? left, ProductId? right)
        => !(left == right);
}
