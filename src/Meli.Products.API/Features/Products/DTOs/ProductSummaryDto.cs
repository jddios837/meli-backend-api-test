namespace Meli.Products.API.Features.Products.DTOs;

/// <summary>
/// DTO para resumen de producto en listados
/// </summary>
public class ProductSummaryDto
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Currency { get; set; } = "ARS";
    public decimal? OriginalPrice { get; set; }
    public int? DiscountPercentage { get; set; }
    public string Condition { get; set; } = string.Empty;
    public string Thumbnail { get; set; } = string.Empty;
    public bool FreeShipping { get; set; }
    public string Permalink { get; set; } = string.Empty;
    public int SoldQuantity { get; set; }
    public SellerSummaryDto Seller { get; set; } = new();
}
