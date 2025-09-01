using MediatR;
using Meli.Products.API.Features.Products.DTOs;

namespace Meli.Products.API.Features.Products.Queries;

/// <summary>
/// Query para obtener un producto específico por ID
/// </summary>
public record GetProductQuery(string ProductId) : IRequest<ProductDetailDto?>;
