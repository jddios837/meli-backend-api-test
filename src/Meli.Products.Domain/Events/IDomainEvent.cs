namespace Meli.Products.Domain.Events;

/// <summary>
/// Interface que marca un evento del dominio
/// </summary>
public interface IDomainEvent
{
    /// <summary>
    /// Identificador único del evento
    /// </summary>
    Guid Id { get; }

    /// <summary>
    /// Momento en que ocurrió el evento
    /// </summary>
    DateTimeOffset OccurredOn { get; }
}
