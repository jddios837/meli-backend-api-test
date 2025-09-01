namespace Meli.Products.Data.Models;

/// <summary>
/// Modelo de datos para preguntas de productos
/// </summary>
public class ProductQuestionDataModel
{
    public string Id { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public DateTimeOffset DateCreated { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string UserNickname { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;  // pending, answered, deleted
    public ProductAnswerDataModel? Answer { get; set; }
    public bool IsFromBuyer { get; set; }
    public string? ProductVariantId { get; set; }  // Para productos con variaciones
    
    // Información adicional
    public int LikesCount { get; set; }
    public bool IsDeleted { get; set; }
    public string? ModerationReason { get; set; }
}

/// <summary>
/// Modelo de datos para respuestas a preguntas
/// </summary>
public class ProductAnswerDataModel
{
    public string Text { get; set; } = string.Empty;
    public DateTimeOffset DateCreated { get; set; }
    public string AnsweredBy { get; set; } = string.Empty;  // Normalmente el vendedor
    public bool IsFromSeller { get; set; } = true;
    
    // Información adicional
    public int LikesCount { get; set; }
    public bool IsDeleted { get; set; }
    public string? ModerationReason { get; set; }
}
