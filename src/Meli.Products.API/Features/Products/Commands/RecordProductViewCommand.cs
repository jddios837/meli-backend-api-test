using MediatR;

namespace Meli.Products.API.Features.Products.Commands;

/// <summary>
/// Command para registrar una vista de producto (solo analytics)
/// </summary>
public record RecordProductViewCommand(string ProductId, string? UserAgent = null) : IRequest<bool>;
