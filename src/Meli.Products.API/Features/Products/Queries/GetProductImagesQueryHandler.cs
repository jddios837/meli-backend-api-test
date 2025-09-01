using AutoMapper;
using MediatR;
using Meli.Products.API.Features.Products.DTOs;
using Meli.Products.Domain.Interfaces;
using Meli.Products.Domain.ValueObjects;

namespace Meli.Products.API.Features.Products.Queries;

/// <summary>
/// Handler para obtener las imágenes de un producto
/// </summary>
public class GetProductImagesQueryHandler : IRequestHandler<GetProductImagesQuery, List<ProductImageDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public GetProductImagesQueryHandler(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<List<ProductImageDto>> Handle(GetProductImagesQuery request, CancellationToken cancellationToken)
    {
        var productId = ProductId.From(request.ProductId);
        var images = await _productRepository.GetProductImagesAsync(productId);
        
        // Ordenar con imagen primaria primero
        var orderedImages = images.OrderByDescending(img => img.IsPrimary).ToList();
        
        return _mapper.Map<List<ProductImageDto>>(orderedImages);
    }
}
