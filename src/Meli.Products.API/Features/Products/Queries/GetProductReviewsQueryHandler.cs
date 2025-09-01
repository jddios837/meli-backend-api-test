using AutoMapper;
using MediatR;
using Meli.Products.API.Features.Products.DTOs;
using Meli.Products.Domain.Interfaces;
using Meli.Products.Domain.ValueObjects;

namespace Meli.Products.API.Features.Products.Queries;

/// <summary>
/// Handler para obtener las reseñas de un producto
/// </summary>
public class GetProductReviewsQueryHandler : IRequestHandler<GetProductReviewsQuery, PagedResult<ProductReviewDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public GetProductReviewsQueryHandler(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<ProductReviewDto>> Handle(GetProductReviewsQuery request, CancellationToken cancellationToken)
    {
        var productId = ProductId.From(request.ProductId);
        var reviews = await _productRepository.GetProductReviewsAsync(
            productId, 
            request.PageNumber, 
            request.PageSize, 
            request.SortBy, 
            cancellationToken);

        // Obtener total count para paginación
        var totalCount = await GetTotalReviewsCount(productId, cancellationToken);

        var reviewsDto = _mapper.Map<List<ProductReviewDto>>(reviews);

        return new PagedResult<ProductReviewDto>
        {
            Items = reviewsDto,
            TotalItems = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    private async Task<int> GetTotalReviewsCount(ProductId productId, CancellationToken cancellationToken)
    {
        // En un repositorio real esto sería una consulta específica para count
        // Por ahora simulamos obteniendo las primeras 1000 y contando
        var allReviews = await _productRepository.GetProductReviewsAsync(productId, 1, 1000, "newest", cancellationToken);
        return allReviews.Count;
    }
}
