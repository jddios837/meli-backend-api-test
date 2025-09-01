using MediatR;
using Meli.Products.API.Features.Products.DTOs;

namespace Meli.Products.API.Features.Products.Queries;

/// <summary>
/// Query para obtener productos relacionados a un producto específico
/// </summary>
public record GetRelatedProductsQuery(
    string ProductId,
    int Limit = 10
) : IRequest<List<ProductSummaryDto>>;
