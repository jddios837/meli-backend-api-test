namespace Meli.Products.API.Features.Products.DTOs;

/// <summary>
/// DTO para imágenes de producto
/// </summary>
public class ProductImageDto
{
    public string Id { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string? Alt { get; set; }
    public bool IsPrimary { get; set; }
}
