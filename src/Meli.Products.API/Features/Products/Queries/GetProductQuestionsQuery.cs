using MediatR;
using Meli.Products.API.Features.Products.DTOs;

namespace Meli.Products.API.Features.Products.Queries;

/// <summary>
/// Query para obtener las preguntas de un producto con paginación
/// </summary>
public record GetProductQuestionsQuery(
    string ProductId, 
    int PageNumber = 1, 
    int PageSize = 10,
    bool? OnlyAnswered = null
) : IRequest<PagedResult<ProductQuestionDto>>;
