using MediatR;
using Meli.Products.API.Features.Products.DTOs;

namespace Meli.Products.API.Features.Products.Queries;

/// <summary>
/// Query para obtener las reseñas de un producto con paginación
/// </summary>
public record GetProductReviewsQuery(
    string ProductId,
    int PageNumber = 1,
    int PageSize = 10,
    string SortBy = "newest"
) : IRequest<PagedResult<ProductReviewDto>>;
