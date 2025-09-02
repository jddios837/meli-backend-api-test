using System.Text.Json.Serialization;

namespace Meli.Products.API.IntegrationTests.Models;

/// <summary>
/// Test models for API response deserialization
/// </summary>

public class ProductDetailResponse
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("price")]
    public PriceResponse Price { get; set; } = new();

    [JsonPropertyName("condition")]
    public string Condition { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("listingType")]
    public string ListingType { get; set; } = string.Empty;

    [JsonPropertyName("seller")]
    public SellerResponse Seller { get; set; } = new();

    [JsonPropertyName("categoryId")]
    public string CategoryId { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("availableQuantity")]
    public int AvailableQuantity { get; set; }

    [JsonPropertyName("soldQuantity")]
    public int SoldQuantity { get; set; }

    [JsonPropertyName("viewsCount")]
    public int ViewsCount { get; set; }

    [JsonPropertyName("images")]
    public List<ProductImageResponse> Images { get; set; } = new();

    [JsonPropertyName("attributes")]
    public List<ProductAttributeResponse> Attributes { get; set; } = new();

    [JsonPropertyName("rating")]
    public RatingResponse Rating { get; set; } = new();
}

public class PriceResponse
{
    [JsonPropertyName("amount")]
    public decimal Amount { get; set; }

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = string.Empty;

    [JsonPropertyName("originalAmount")]
    public decimal? OriginalAmount { get; set; }

    [JsonPropertyName("discount")]
    public decimal? Discount { get; set; }
}

public class SellerResponse
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("nickname")]
    public string Nickname { get; set; } = string.Empty;

    [JsonPropertyName("isOfficialStore")]
    public bool IsOfficialStore { get; set; }

    [JsonPropertyName("level")]
    public string Level { get; set; } = string.Empty;

    [JsonPropertyName("rating")]
    public RatingResponse Rating { get; set; } = new();
}

public class ProductImageResponse
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("alt")]
    public string Alt { get; set; } = string.Empty;

    [JsonPropertyName("isPrimary")]
    public bool IsPrimary { get; set; }
}

public class ProductAttributeResponse
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("value")]
    public string Value { get; set; } = string.Empty;
}

public class RatingResponse
{
    [JsonPropertyName("average")]
    public decimal Average { get; set; }

    [JsonPropertyName("total")]
    public int Total { get; set; }

    [JsonPropertyName("distribution")]
    public Dictionary<string, int> Distribution { get; set; } = new();
}

public class ProductQuestionResponse
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    [JsonPropertyName("dateCreated")]
    public DateTime DateCreated { get; set; }

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("answer")]
    public ProductAnswerResponse? Answer { get; set; }
}

public class ProductAnswerResponse
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;

    [JsonPropertyName("dateCreated")]
    public DateTime DateCreated { get; set; }
}

public class ProductReviewResponse
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("rating")]
    public int Rating { get; set; }

    [JsonPropertyName("comment")]
    public string Comment { get; set; } = string.Empty;

    [JsonPropertyName("dateCreated")]
    public DateTime DateCreated { get; set; }

    [JsonPropertyName("userId")]
    public string UserId { get; set; } = string.Empty;
}

public class ProductSummaryResponse
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("price")]
    public PriceResponse Price { get; set; } = new();

    [JsonPropertyName("condition")]
    public string Condition { get; set; } = string.Empty;

    [JsonPropertyName("primaryImage")]
    public string PrimaryImage { get; set; } = string.Empty;

    [JsonPropertyName("seller")]
    public SellerResponse Seller { get; set; } = new();

    [JsonPropertyName("rating")]
    public RatingResponse Rating { get; set; } = new();
}

public class PagedResultResponse<T>
{
    [JsonPropertyName("items")]
    public List<T> Items { get; set; } = new();

    [JsonPropertyName("totalItems")]
    public int TotalItems { get; set; }

    [JsonPropertyName("pageNumber")]
    public int PageNumber { get; set; }

    [JsonPropertyName("pageSize")]
    public int PageSize { get; set; }

    [JsonPropertyName("totalPages")]
    public int TotalPages { get; set; }

    [JsonPropertyName("hasPreviousPage")]
    public bool HasPreviousPage { get; set; }

    [JsonPropertyName("hasNextPage")]
    public bool HasNextPage { get; set; }
}

public class ProblemDetailsResponse
{
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("status")]
    public int? Status { get; set; }

    [JsonPropertyName("detail")]
    public string? Detail { get; set; }

    [JsonPropertyName("instance")]
    public string? Instance { get; set; }

    [JsonPropertyName("errors")]
    public Dictionary<string, string[]>? Errors { get; set; }
}

public class ValidationProblemDetailsResponse : ProblemDetailsResponse
{
    // Inherits all properties from ProblemDetailsResponse
}
