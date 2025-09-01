namespace Meli.Products.API.Features.Products.DTOs;

/// <summary>
/// DTO para reseñas de producto
/// </summary>
public class ProductReviewDto
{
    public string Id { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserNickname { get; set; } = string.Empty;
    public bool IsVerifiedPurchase { get; set; }
    public int HelpfulVotes { get; set; }
    public string Status { get; set; } = string.Empty;
}
