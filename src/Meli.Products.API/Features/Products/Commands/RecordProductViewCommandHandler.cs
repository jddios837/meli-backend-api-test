using MediatR;
using Meli.Products.Domain.Interfaces;
using Meli.Products.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace Meli.Products.API.Features.Products.Commands;

/// <summary>
/// Handler para registrar vistas de producto (analytics básico)
/// </summary>
public class RecordProductViewCommandHandler : IRequestHandler<RecordProductViewCommand, bool>
{
    private readonly IProductRepository _productRepository;
    private readonly ILogger<RecordProductViewCommandHandler> _logger;

    public RecordProductViewCommandHandler(
        IProductRepository productRepository, 
        ILogger<RecordProductViewCommandHandler> logger)
    {
        _productRepository = productRepository;
        _logger = logger;
    }

    public async Task<bool> Handle(RecordProductViewCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var productId = ProductId.From(request.ProductId);
            var product = await _productRepository.GetByIdAsync(productId);
            
            if (product == null)
            {
                _logger.LogWarning("Attempted to record view for non-existent product: {ProductId}", request.ProductId);
                return false;
            }

            // Registrar vista (esto genera un domain event)
            product.RecordView();
            
            // Log para analytics (en un sistema real esto iría a un servicio de analytics)
            _logger.LogInformation("Product view recorded: {ProductId} at {Timestamp} with UserAgent: {UserAgent}",
                request.ProductId, DateTime.UtcNow, request.UserAgent ?? "Unknown");

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error recording product view for {ProductId}", request.ProductId);
            return false;
        }
    }
}
