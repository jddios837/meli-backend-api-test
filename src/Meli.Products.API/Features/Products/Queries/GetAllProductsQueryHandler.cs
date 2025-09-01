using AutoMapper;
using MediatR;
using Meli.Products.API.Features.Products.DTOs;
using Meli.Products.Domain.Interfaces;
using Meli.Products.Domain.ValueObjects;

namespace Meli.Products.API.Features.Products.Queries;

/// <summary>
/// Handler para obtener todos los productos con filtros y paginación
/// </summary>
public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, PagedResult<ProductSummaryDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly ISellerRepository _sellerRepository;
    private readonly IMapper _mapper;

    public GetAllProductsQueryHandler(IProductRepository productRepository, ISellerRepository sellerRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _sellerRepository = sellerRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<ProductSummaryDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var allProducts = await _productRepository.GetAllAsync();
        
        // Aplicar filtros
        var filteredProducts = allProducts.AsEnumerable();

        if (!string.IsNullOrEmpty(request.CategoryId))
        {
            filteredProducts = filteredProducts.Where(p => p.CategoryId == request.CategoryId);
        }

        if (!string.IsNullOrEmpty(request.SellerId))
        {
            var sellerId = SellerId.From(request.SellerId);
            filteredProducts = filteredProducts.Where(p => p.SellerId.Equals(sellerId));
        }

        // Ordenar por fecha de creación (más recientes primero)
        var orderedProducts = filteredProducts.OrderByDescending(p => p.CreatedAt).ToList();
        
        // Aplicar paginación
        var totalItems = orderedProducts.Count;
        var pagedProducts = orderedProducts
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        var productsDto = _mapper.Map<List<ProductSummaryDto>>(pagedProducts);

        // Obtener información de sellers de manera eficiente
        var sellerIds = pagedProducts.Select(p => p.SellerId).Distinct().ToList();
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

        return new PagedResult<ProductSummaryDto>
        {
            Items = productsDto,
            TotalItems = totalItems,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}
