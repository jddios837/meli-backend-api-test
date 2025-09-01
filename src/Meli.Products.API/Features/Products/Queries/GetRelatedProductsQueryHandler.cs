using AutoMapper;
using MediatR;
using Meli.Products.API.Features.Products.DTOs;
using Meli.Products.Domain.Interfaces;
using Meli.Products.Domain.ValueObjects;

namespace Meli.Products.API.Features.Products.Queries;

/// <summary>
/// Handler para obtener productos relacionados
/// </summary>
public class GetRelatedProductsQueryHandler : IRequestHandler<GetRelatedProductsQuery, List<ProductSummaryDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly ISellerRepository _sellerRepository;
    private readonly IMapper _mapper;

    public GetRelatedProductsQueryHandler(
        IProductRepository productRepository, 
        ISellerRepository sellerRepository,
        IMapper mapper)
    {
        _productRepository = productRepository;
        _sellerRepository = sellerRepository;
        _mapper = mapper;
    }

    public async Task<List<ProductSummaryDto>> Handle(GetRelatedProductsQuery request, CancellationToken cancellationToken)
    {
        var productId = ProductId.From(request.ProductId);
        var relatedProducts = await _productRepository.GetRelatedProductsAsync(productId, request.Limit, cancellationToken);

        var productsDto = _mapper.Map<List<ProductSummaryDto>>(relatedProducts);

        // Obtener información de sellers de manera eficiente
        var sellerIds = relatedProducts.Select(p => p.SellerId).Distinct().ToList();
        var sellers = new Dictionary<SellerId, SellerSummaryDto>();
        
        foreach (var sellerId in sellerIds)
        {
            var seller = await _sellerRepository.GetByIdAsync(sellerId);
            if (seller != null)
            {
                sellers[sellerId] = _mapper.Map<SellerSummaryDto>(seller);
            }
        }

        // Asignar sellers a productos
        foreach (var productDto in productsDto)
        {
            var sellerId = SellerId.From(productDto.Seller.Id);
            if (sellers.TryGetValue(sellerId, out var sellerDto))
            {
                productDto.Seller = sellerDto;
            }
        }

        return productsDto;
    }
}
