using Meli.Products.Domain.Events;

namespace Meli.Products.Domain.Entities;

/// <summary>
/// Clase base para Aggregate Roots en Domain-Driven Design
/// Maneja domain events y proporciona identidad fuertemente tipada
/// </summary>
/// <typeparam name="TId">Tipo del identificador del agregado</typeparam>
public abstract class AggregateRoot<TId> where TId : IEquatable<TId>
{
    private readonly List<IDomainEvent> _domainEvents = new();

    /// <summary>
    /// Identificador único del agregado
    /// </summary>
    public TId Id { get; protected set; } = default!;

    /// <summary>
    /// Eventos del dominio pendientes de ser procesados
    /// </summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Levanta un evento del dominio
    /// </summary>
    /// <param name="domainEvent">Evento a levantar</param>
    protected void RaiseDomainEvent(IDomainEvent domainEvent)
    {
        if (domainEvent == null)
            throw new ArgumentNullException(nameof(domainEvent));

        _domainEvents.Add(domainEvent);
    }

    /// <summary>
    /// Limpia todos los eventos del dominio pendientes
    /// Típicamente llamado después de persistir los cambios
    /// </summary>
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    /// <summary>
    /// Verifica si el agregado tiene eventos pendientes
    /// </summary>
    public bool HasDomainEvents => _domainEvents.Count > 0;

    /// <summary>
    /// Equality basada en el ID del agregado
    /// </summary>
    public override bool Equals(object? obj)
    {
        if (obj is not AggregateRoot<TId> other)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        if (GetType() != other.GetType())
            return false;

        if (Id == null || other.Id == null)
            return false;

        return Id.Equals(other.Id);
    }

    /// <summary>
    /// GetHashCode basado en el ID del agregado
    /// </summary>
    public override int GetHashCode()
    {
        return Id?.GetHashCode() ?? 0;
    }

    /// <summary>
    /// Operador de igualdad
    /// </summary>
    public static bool operator ==(AggregateRoot<TId>? left, AggregateRoot<TId>? right)
    {
        if (left is null && right is null)
            return true;

        if (left is null || right is null)
            return false;

        return left.Equals(right);
    }

    /// <summary>
    /// Operador de desigualdad
    /// </summary>
    public static bool operator !=(AggregateRoot<TId>? left, AggregateRoot<TId>? right)
    {
        return !(left == right);
    }
}
