namespace Meli.Products.API.Features.Products.DTOs;

/// <summary>
/// DTO para preguntas de producto
/// </summary>
public class ProductQuestionDto
{
    public string Id { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; }
    public string Status { get; set; } = string.Empty;
    public ProductAnswerDto? Answer { get; set; }
}

/// <summary>
/// DTO para respuestas a preguntas
/// </summary>
public class ProductAnswerDto
{
    public string Text { get; set; } = string.Empty;
    public DateTime DateCreated { get; set; }
}
