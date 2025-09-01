using AutoMapper;
using MediatR;
using Meli.Products.API.Features.Products.DTOs;
using Meli.Products.Domain.Interfaces;
using Meli.Products.Domain.ValueObjects;

namespace Meli.Products.API.Features.Products.Queries;

/// <summary>
/// Handler para obtener un producto específico
/// </summary>
public class GetProductQueryHandler : IRequestHandler<GetProductQuery, ProductDetailDto?>
{
    private readonly IProductRepository _productRepository;
    private readonly ISellerRepository _sellerRepository;
    private readonly IMapper _mapper;

    public GetProductQueryHandler(IProductRepository productRepository, ISellerRepository sellerRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _sellerRepository = sellerRepository;
        _mapper = mapper;
    }

    public async Task<ProductDetailDto?> Handle(GetProductQuery request, CancellationToken cancellationToken)
    {
        var productId = ProductId.From(request.ProductId);
        var product = await _productRepository.GetByIdAsync(productId);
        
        if (product == null)
            return null;

        // Registrar vista del producto (analytics básico)
        product.RecordView();

        // Mapear producto a DTO
        var productDto = _mapper.Map<ProductDetailDto>(product);
        
        // Obtener información del seller
        var seller = await _sellerRepository.GetByIdAsync(product.SellerId);
        if (seller != null)
        {
            productDto.Seller = _mapper.Map<SellerDto>(seller);
        }

        return productDto;
    }
}
