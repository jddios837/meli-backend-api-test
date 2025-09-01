using Meli.Products.Domain.Enums;

namespace Meli.Products.Domain.ValueObjects;

/// <summary>
/// Value Object que representa un resumen de producto para listados
/// Útil para mostrar en resultados de búsqueda y listas
/// </summary>
public sealed class ProductSummary : IEquatable<ProductSummary>
{
    public ProductId Id { get; }
    public string Title { get; }
    public Money Price { get; }
    public Money? OriginalPrice { get; }
    public string? ThumbnailUrl { get; }
    public ProductCondition Condition { get; }
    public bool HasFreeShipping { get; }
    public Rating Rating { get; }
    public int SoldQuantity { get; }
    public bool IsAvailable { get; }

    public ProductSummary(ProductId id, string title, Money price, Money? originalPrice,
                         string? thumbnailUrl, ProductCondition condition, bool hasFreeShipping,
                         Rating rating, int soldQuantity, bool isAvailable)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Title = title ?? throw new ArgumentNullException(nameof(title));
        Price = price ?? throw new ArgumentNullException(nameof(price));
        OriginalPrice = originalPrice;
        ThumbnailUrl = thumbnailUrl;
        Condition = condition;
        HasFreeShipping = hasFreeShipping;
        Rating = rating ?? throw new ArgumentNullException(nameof(rating));
        SoldQuantity = soldQuantity;
        IsAvailable = isAvailable;
    }

    /// <summary>
    /// Verifica si tiene descuento
    /// </summary>
    public bool HasDiscount => OriginalPrice != null && OriginalPrice.Amount > Price.Amount;

    /// <summary>
    /// Obtiene el porcentaje de descuento
    /// </summary>
    public decimal? DiscountPercentage => HasDiscount ? 
        Math.Round((1 - Price.Amount / OriginalPrice!.Amount) * 100, 2) : null;

    /// <summary>
    /// Verifica si es un producto nuevo
    /// </summary>
    public bool IsNew => Condition == ProductCondition.New;

    /// <summary>
    /// Verifica si tiene buena reputación
    /// </summary>
    public bool HasGoodReputation => Rating.HasGoodReputation;

    /// <summary>
    /// Obtiene el precio formateado para mostrar
    /// </summary>
    public string GetFormattedPrice()
    {
        if (HasDiscount)
        {
            return $"{Price.FormatForDisplay()} {DiscountPercentage:0}% OFF";
        }
        return Price.FormatForDisplay();
    }

    /// <summary>
    /// Obtiene una descripción corta del producto
    /// </summary>
    public string GetShortDescription()
    {
        var parts = new List<string>();
        
        if (Condition != ProductCondition.New)
            parts.Add(Condition.GetDisplayName());
        
        if (HasFreeShipping)
            parts.Add("Envío gratis");
        
        if (SoldQuantity > 0)
            parts.Add($"{SoldQuantity} vendidos");

        return string.Join(" · ", parts);
    }

    public bool Equals(ProductSummary? other)
        => other is not null && Id.Equals(other.Id);

    public override bool Equals(object? obj)
        => obj is ProductSummary other && Equals(other);

    public override int GetHashCode()
        => Id.GetHashCode();

    public static bool operator ==(ProductSummary? left, ProductSummary? right)
        => left?.Equals(right) ?? right is null;

    public static bool operator !=(ProductSummary? left, ProductSummary? right)
        => !(left == right);

    public override string ToString()
        => $"{Title} - {GetFormattedPrice()}";
}
