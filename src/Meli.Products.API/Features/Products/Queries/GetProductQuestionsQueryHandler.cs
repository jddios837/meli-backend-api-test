using AutoMapper;
using MediatR;
using Meli.Products.API.Features.Products.DTOs;
using Meli.Products.Domain.Interfaces;
using Meli.Products.Domain.ValueObjects;

namespace Meli.Products.API.Features.Products.Queries;

/// <summary>
/// Handler para obtener las preguntas de un producto
/// </summary>
public class GetProductQuestionsQueryHandler : IRequestHandler<GetProductQuestionsQuery, PagedResult<ProductQuestionDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public GetProductQuestionsQueryHandler(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<ProductQuestionDto>> Handle(GetProductQuestionsQuery request, CancellationToken cancellationToken)
    {
        var productId = ProductId.From(request.ProductId);
        
        // Delegar paginación y filtrado al repositorio
        var questions = await _productRepository.GetProductQuestionsAsync(
            productId, 
            request.PageNumber, 
            request.PageSize, 
            request.OnlyAnswered ?? false, 
            cancellationToken);

        var questionsDto = _mapper.Map<List<ProductQuestionDto>>(questions);

        // Para obtener el total, necesitamos hacer una consulta sin paginación
        // Esto es necesario para calcular totalPages correctamente
        var allQuestions = await _productRepository.GetProductQuestionsAsync(
            productId, 
            1, 
            int.MaxValue, 
            request.OnlyAnswered ?? false, 
            cancellationToken);

        var totalItems = allQuestions.Count;

        return new PagedResult<ProductQuestionDto>
        {
            Items = questionsDto,
            TotalItems = totalItems,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}
