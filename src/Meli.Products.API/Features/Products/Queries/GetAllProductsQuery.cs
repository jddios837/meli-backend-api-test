using MediatR;
using Meli.Products.API.Features.Products.DTOs;

namespace Meli.Products.API.Features.Products.Queries;

/// <summary>
/// Query para obtener todos los productos con paginación y filtros
/// </summary>
public record GetAllProductsQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? CategoryId = null,
    string? SellerId = null
) : IRequest<PagedResult<ProductSummaryDto>>;
