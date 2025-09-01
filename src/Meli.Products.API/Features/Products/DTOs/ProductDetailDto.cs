namespace Meli.Products.API.Features.Products.DTOs;

/// <summary>
/// DTO para la respuesta completa de un producto individual
/// </summary>
public class ProductDetailDto
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = "ARS";
    public decimal? OriginalPrice { get; set; }
    public int? DiscountPercentage { get; set; }
    public int AvailableQuantity { get; set; }
    public int SoldQuantity { get; set; }
    public string Condition { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string ListingType { get; set; } = string.Empty;
    public string Permalink { get; set; } = string.Empty;
    public string Thumbnail { get; set; } = string.Empty;
    public bool AcceptsMercadoPago { get; set; }
    public DateTime DateCreated { get; set; }
    public DateTime LastUpdated { get; set; }
    public string CategoryId { get; set; } = string.Empty;
    public string? VideoId { get; set; }
    public bool FreeShipping { get; set; }
    public bool IsOfficialStoreDirect { get; set; }
    public string? Warranty { get; set; }
    public int ViewCount { get; set; }
    
    // Nested objects
    public SellerDto Seller { get; set; } = new();
    public List<ProductImageDto> Images { get; set; } = new();
    public List<ProductAttributeDto> Attributes { get; set; } = new();
    public RatingDto Rating { get; set; } = new();
}
