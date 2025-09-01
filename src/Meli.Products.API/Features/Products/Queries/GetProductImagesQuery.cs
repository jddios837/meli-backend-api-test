using MediatR;
using Meli.Products.API.Features.Products.DTOs;

namespace Meli.Products.API.Features.Products.Queries;

/// <summary>
/// Query para obtener las imágenes de un producto
/// </summary>
public record GetProductImagesQuery(string ProductId) : IRequest<List<ProductImageDto>>;
