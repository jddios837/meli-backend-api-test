namespace Meli.Products.Domain.ValueObjects;

/// <summary>
/// Value Object que representa un identificador único de vendedor
/// Basado en el formato de IDs de vendedores de MercadoLibre
/// </summary>
public sealed class SellerId : IEquatable<SellerId>
{
    public string Value { get; }

    private SellerId(string value)
    {
        Value = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Crea un nuevo SellerId único
    /// </summary>
    public static SellerId NewId()
    {
        // Formato similar a MercadoLibre: timestamp + random
        var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var random = Random.Shared.Next(100000, 999999);
        return new SellerId($"{timestamp}{random}");
    }

    /// <summary>
    /// Crea un SellerId desde un string existente
    /// </summary>
    public static SellerId From(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("SellerId cannot be null or empty", nameof(value));

        if (value.Length < 6)
            throw new ArgumentException("SellerId must be at least 6 characters long", nameof(value));

        if (!long.TryParse(value, out _))
            throw new ArgumentException("SellerId must be numeric", nameof(value));

        return new SellerId(value);
    }

    /// <summary>
    /// Conversión implícita a string
    /// </summary>
    public static implicit operator string(SellerId sellerId)
        => sellerId?.Value ?? string.Empty;

    /// <summary>
    /// Conversión explícita desde string
    /// </summary>
    public static explicit operator SellerId(string value)
        => From(value);

    public bool Equals(SellerId? other)
        => other is not null && Value.Equals(other.Value, StringComparison.Ordinal);

    public override bool Equals(object? obj)
        => obj is SellerId other && Equals(other);

    public override int GetHashCode()
        => Value.GetHashCode(StringComparison.Ordinal);

    public override string ToString()
        => Value;

    public static bool operator ==(SellerId? left, SellerId? right)
        => left?.Equals(right) ?? right is null;

    public static bool operator !=(SellerId? left, SellerId? right)
        => !(left == right);
}
