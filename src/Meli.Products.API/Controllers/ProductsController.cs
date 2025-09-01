using MediatR;
using Microsoft.AspNetCore.Mvc;
using Meli.Products.API.Features.Products.DTOs;
using Meli.Products.API.Features.Products.Queries;
using Meli.Products.API.Features.Products.Commands;

namespace Meli.Products.API.Controllers;

/// <summary>
/// Controller para operaciones de productos (solo lectura)
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(IMediator mediator, ILogger<ProductsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene el detalle completo de un producto
    /// </summary>
    /// <param name="id">ID del producto</param>
    /// <returns>Detalle completo del producto</returns>
    /// <response code="200">Producto encontrado</response>
    /// <response code="404">Producto no encontrado</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ProductDetailDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ProductDetailDto>> GetProduct(string id)
    {
        var query = new GetProductQuery(id);
        var product = await _mediator.Send(query);
        
        if (product == null)
            return NotFound($"Product with ID '{id}' not found.");
            
        return Ok(product);
    }

    /// <summary>
    /// Obtiene las imágenes de un producto
    /// </summary>
    /// <param name="id">ID del producto</param>
    /// <returns>Lista de imágenes del producto</returns>
    /// <response code="200">Imágenes encontradas</response>
    /// <response code="404">Producto no encontrado</response>
    [HttpGet("{id}/images")]
    [ProducesResponseType(typeof(List<ProductImageDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<List<ProductImageDto>>> GetProductImages(string id)
    {
        var query = new GetProductImagesQuery(id);
        var images = await _mediator.Send(query);
        
        return Ok(images);
    }

    /// <summary>
    /// Obtiene las preguntas de un producto con paginación
    /// </summary>
    /// <param name="id">ID del producto</param>
    /// <param name="pageNumber">Número de página (default: 1)</param>
    /// <param name="pageSize">Tamaño de página (default: 10, max: 100)</param>
    /// <param name="onlyAnswered">Filtrar solo preguntas respondidas</param>
    /// <returns>Lista paginada de preguntas</returns>
    /// <response code="200">Preguntas encontradas</response>
    [HttpGet("{id}/questions")]
    [ProducesResponseType(typeof(PagedResult<ProductQuestionDto>), 200)]
    public async Task<ActionResult<PagedResult<ProductQuestionDto>>> GetProductQuestions(
        string id, 
        [FromQuery] int pageNumber = 1, 
        [FromQuery] int pageSize = 10,
        [FromQuery] bool? onlyAnswered = null)
    {
        // Validar parámetros
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var query = new GetProductQuestionsQuery(id, pageNumber, pageSize, onlyAnswered);
        var questions = await _mediator.Send(query);
        
        return Ok(questions);
    }

    /// <summary>
    /// Obtiene lista paginada de todos los productos
    /// </summary>
    /// <param name="pageNumber">Número de página (default: 1)</param>
    /// <param name="pageSize">Tamaño de página (default: 10, max: 100)</param>
    /// <param name="categoryId">Filtrar por categoría</param>
    /// <param name="sellerId">Filtrar por vendedor</param>
    /// <returns>Lista paginada de productos</returns>
    /// <response code="200">Productos encontrados</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ProductSummaryDto>), 200)]
    public async Task<ActionResult<PagedResult<ProductSummaryDto>>> GetAllProducts(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? categoryId = null,
        [FromQuery] string? sellerId = null)
    {
        // Validar parámetros
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var query = new GetAllProductsQuery(pageNumber, pageSize, categoryId, sellerId);
        var products = await _mediator.Send(query);
        
        return Ok(products);
    }

    /// <summary>
    /// Obtiene las reseñas de un producto con paginación
    /// </summary>
    /// <param name="id">ID del producto</param>
    /// <param name="pageNumber">Número de página (default: 1)</param>
    /// <param name="pageSize">Tamaño de página (default: 10, max: 100)</param>
    /// <param name="sortBy">Ordenamiento: newest, helpful, rating (default: newest)</param>
    /// <returns>Lista paginada de reseñas</returns>
    /// <response code="200">Reseñas encontradas</response>
    [HttpGet("{id}/reviews")]
    [ProducesResponseType(typeof(PagedResult<ProductReviewDto>), 200)]
    public async Task<ActionResult<PagedResult<ProductReviewDto>>> GetProductReviews(
        string id,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string sortBy = "newest")
    {
        // Validar parámetros
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var allowedSortBy = new[] { "newest", "helpful", "rating" };
        if (!allowedSortBy.Contains(sortBy.ToLower()))
            sortBy = "newest";

        var query = new GetProductReviewsQuery(id, pageNumber, pageSize, sortBy);
        var reviews = await _mediator.Send(query);
        
        return Ok(reviews);
    }

    /// <summary>
    /// Obtiene productos relacionados a un producto específico
    /// </summary>
    /// <param name="id">ID del producto</param>
    /// <param name="limit">Cantidad máxima de productos relacionados (default: 10, max: 20)</param>
    /// <returns>Lista de productos relacionados</returns>
    /// <response code="200">Productos relacionados encontrados</response>
    [HttpGet("{id}/related")]
    [ProducesResponseType(typeof(List<ProductSummaryDto>), 200)]
    public async Task<ActionResult<List<ProductSummaryDto>>> GetRelatedProducts(
        string id,
        [FromQuery] int limit = 10)
    {
        // Validar parámetros
        if (limit < 1) limit = 10;
        if (limit > 20) limit = 20;

        var query = new GetRelatedProductsQuery(id, limit);
        var relatedProducts = await _mediator.Send(query);
        
        return Ok(relatedProducts);
    }

    /// <summary>
    /// Registra una vista de producto (solo para analytics)
    /// </summary>
    /// <param name="id">ID del producto</param>
    /// <returns>Resultado de la operación</returns>
    /// <response code="200">Vista registrada exitosamente</response>
    /// <response code="404">Producto no encontrado</response>
    [HttpPost("{id}/view")]
    [ProducesResponseType(200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> RecordProductView(string id)
    {
        var userAgent = Request.Headers["User-Agent"].ToString();
        var command = new RecordProductViewCommand(id, userAgent);
        var result = await _mediator.Send(command);
        
        if (!result)
            return NotFound($"Product with ID '{id}' not found.");
            
        return Ok(new { message = "Product view recorded successfully", productId = id });
    }
}
