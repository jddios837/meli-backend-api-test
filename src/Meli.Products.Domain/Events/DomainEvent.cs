namespace Meli.Products.Domain.Events;

/// <summary>
/// Clase base abstracta para todos los eventos del dominio
/// </summary>
public abstract class DomainEvent : IDomainEvent
{
    /// <summary>
    /// Identificador único del evento
    /// </summary>
    public Guid Id { get; }

    /// <summary>
    /// Momento en que ocurrió el evento
    /// </summary>
    public DateTimeOffset OccurredOn { get; }

    /// <summary>
    /// Constructor protegido para eventos del dominio
    /// </summary>
    protected DomainEvent()
    {
        Id = Guid.NewGuid();
        OccurredOn = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Constructor con ID específico (para reconstrucción desde persistencia)
    /// </summary>
    protected DomainEvent(Guid id, DateTimeOffset occurredOn)
    {
        Id = id;
        OccurredOn = occurredOn;
    }

    /// <summary>
    /// Obtiene el nombre del tipo de evento
    /// </summary>
    public virtual string EventType => GetType().Name;

    /// <summary>
    /// Verifica si es un evento reciente (menos de 1 hora)
    /// </summary>
    public bool IsRecent => (DateTimeOffset.UtcNow - OccurredOn) < TimeSpan.FromHours(1);

    /// <summary>
    /// Obtiene el tiempo transcurrido desde que ocurrió el evento
    /// </summary>
    public TimeSpan TimeSinceOccurred => DateTimeOffset.UtcNow - OccurredOn;

    public override bool Equals(object? obj)
    {
        if (obj is not DomainEvent other)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        if (GetType() != other.GetType())
            return false;

        return Id == other.Id;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(GetType(), Id);
    }

    public static bool operator ==(DomainEvent? left, DomainEvent? right)
    {
        if (left is null && right is null)
            return true;

        if (left is null || right is null)
            return false;

        return left.Equals(right);
    }

    public static bool operator !=(DomainEvent? left, DomainEvent? right)
    {
        return !(left == right);
    }

    public override string ToString()
    {
        return $"{EventType} ({Id}) at {OccurredOn:yyyy-MM-dd HH:mm:ss}";
    }
}
