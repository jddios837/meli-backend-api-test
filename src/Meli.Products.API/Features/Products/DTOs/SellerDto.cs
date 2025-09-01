namespace Meli.Products.API.Features.Products.DTOs;

/// <summary>
/// DTO completo para vendedor
/// </summary>
public class SellerDto
{
    public string Id { get; set; } = string.Empty;
    public string Nickname { get; set; } = string.Empty;
    public bool IsOfficialStore { get; set; }
    public RatingDto Rating { get; set; } = new();
    public string? Location { get; set; }
}

/// <summary>
/// DTO resumido para vendedor en listados
/// </summary>
public class SellerSummaryDto
{
    public string Id { get; set; } = string.Empty;
    public string Nickname { get; set; } = string.Empty;
    public bool IsOfficialStore { get; set; }
}

/// <summary>
/// DTO para rating de vendedor
/// </summary>
public class RatingDto
{
    public decimal Average { get; set; }
    public int Total { get; set; }
}
