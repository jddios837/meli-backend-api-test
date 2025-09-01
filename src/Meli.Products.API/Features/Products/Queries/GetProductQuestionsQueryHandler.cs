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
        var questions = await _productRepository.GetProductQuestionsAsync(productId);
        
        // Filtrar si se especifica solo respondidas o no respondidas
        if (request.OnlyAnswered.HasValue)
        {
            questions = request.OnlyAnswered.Value 
                ? questions.Where(q => q.Answer != null).ToList()
                : questions.Where(q => q.Answer == null).ToList();
        }

        // Ordenar por fecha de creación (más recientes primero)
        var orderedQuestions = questions.OrderByDescending(q => q.DateCreated).ToList();
        
        // Aplicar paginación
        var totalItems = orderedQuestions.Count;
        var pagedQuestions = orderedQuestions
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        var questionsDto = _mapper.Map<List<ProductQuestionDto>>(pagedQuestions);

        return new PagedResult<ProductQuestionDto>
        {
            Items = questionsDto,
            TotalItems = totalItems,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}
