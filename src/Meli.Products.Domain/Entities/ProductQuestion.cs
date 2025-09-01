using Meli.Products.Domain.Enums;

namespace Meli.Products.Domain.Entities;

/// <summary>
/// Entidad que representa una pregunta sobre un producto
/// Basada en el sistema de preguntas y respuestas de MercadoLibre
/// </summary>
public class ProductQuestion : IEquatable<ProductQuestion>
{
    public Guid Id { get; private set; }
    public string Text { get; private set; }
    public string UserNickname { get; private set; }
    public DateTimeOffset DateCreated { get; private set; }
    public QuestionStatus Status { get; private set; }
    public ProductAnswer? Answer { get; private set; }
    public bool IsHighlighted { get; private set; }

    // Constructor privado para serialización
    private ProductQuestion()
    {
        Id = default;
        Text = string.Empty;
        UserNickname = string.Empty;
    }

    private ProductQuestion(Guid id, string text, string userNickname)
    {
        Id = id;
        Text = text ?? throw new ArgumentNullException(nameof(text));
        UserNickname = userNickname ?? throw new ArgumentNullException(nameof(userNickname));
        DateCreated = DateTimeOffset.UtcNow;
        Status = QuestionStatus.Pending;
    }

    /// <summary>
    /// Crea una nueva pregunta
    /// </summary>
    public static ProductQuestion Create(string text, string userNickname)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Question text cannot be null or empty", nameof(text));

        if (text.Length > 1000)
            throw new ArgumentException("Question text cannot exceed 1000 characters", nameof(text));

        if (string.IsNullOrWhiteSpace(userNickname))
            throw new ArgumentException("User nickname cannot be null or empty", nameof(userNickname));

        return new ProductQuestion(Guid.NewGuid(), text.Trim(), userNickname.Trim());
    }

    /// <summary>
    /// Responde la pregunta
    /// </summary>
    public void ProvideAnswer(string answerText, string sellerNickname)
    {
        if (Status == QuestionStatus.Answered)
            throw new InvalidOperationException("Question has already been answered");

        if (Status == QuestionStatus.Deleted)
            throw new InvalidOperationException("Cannot answer a deleted question");

        if (string.IsNullOrWhiteSpace(answerText))
            throw new ArgumentException("Answer text cannot be null or empty", nameof(answerText));

        if (answerText.Length > 1000)
            throw new ArgumentException("Answer text cannot exceed 1000 characters", nameof(answerText));

        if (string.IsNullOrWhiteSpace(sellerNickname))
            throw new ArgumentException("Seller nickname cannot be null or empty", nameof(sellerNickname));

        Answer = ProductAnswer.Create(answerText, sellerNickname);
        Status = QuestionStatus.Answered;
    }

    /// <summary>
    /// Marca la pregunta como destacada
    /// </summary>
    public void Highlight()
    {
        if (Status != QuestionStatus.Answered)
            throw new InvalidOperationException("Only answered questions can be highlighted");

        IsHighlighted = true;
    }

    /// <summary>
    /// Remueve el destacado de la pregunta
    /// </summary>
    public void RemoveHighlight()
    {
        IsHighlighted = false;
    }

    /// <summary>
    /// Marca la pregunta como eliminada
    /// </summary>
    public void Delete()
    {
        Status = QuestionStatus.Deleted;
    }

    /// <summary>
    /// Verifica si la pregunta fue respondida
    /// </summary>
    public bool IsAnswered => Status == QuestionStatus.Answered && Answer != null;

    /// <summary>
    /// Verifica si la pregunta está pendiente de respuesta
    /// </summary>
    public bool IsPending => Status == QuestionStatus.Pending;

    /// <summary>
    /// Obtiene el tiempo transcurrido desde la pregunta
    /// </summary>
    public TimeSpan TimeSinceCreated => DateTimeOffset.UtcNow - DateCreated;

    /// <summary>
    /// Verifica si es una pregunta reciente (menos de 24 horas)
    /// </summary>
    public bool IsRecent => TimeSinceCreated < TimeSpan.FromHours(24);

    public bool Equals(ProductQuestion? other)
        => other is not null && Id == other.Id;

    public override bool Equals(object? obj)
        => obj is ProductQuestion other && Equals(other);

    public override int GetHashCode()
        => Id.GetHashCode();

    public static bool operator ==(ProductQuestion? left, ProductQuestion? right)
        => left?.Equals(right) ?? right is null;

    public static bool operator !=(ProductQuestion? left, ProductQuestion? right)
        => !(left == right);
}

/// <summary>
/// Entidad que representa una respuesta a una pregunta
/// </summary>
public class ProductAnswer : IEquatable<ProductAnswer>
{
    public Guid Id { get; private set; }
    public string Text { get; private set; }
    public string SellerNickname { get; private set; }
    public DateTimeOffset DateCreated { get; private set; }

    // Constructor privado para serialización
    private ProductAnswer()
    {
        Id = default;
        Text = string.Empty;
        SellerNickname = string.Empty;
    }

    private ProductAnswer(Guid id, string text, string sellerNickname)
    {
        Id = id;
        Text = text ?? throw new ArgumentNullException(nameof(text));
        SellerNickname = sellerNickname ?? throw new ArgumentNullException(nameof(sellerNickname));
        DateCreated = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Crea una nueva respuesta
    /// </summary>
    internal static ProductAnswer Create(string text, string sellerNickname)
    {
        return new ProductAnswer(Guid.NewGuid(), text.Trim(), sellerNickname.Trim());
    }

    /// <summary>
    /// Obtiene el tiempo transcurrido desde la respuesta
    /// </summary>
    public TimeSpan TimeSinceCreated => DateTimeOffset.UtcNow - DateCreated;

    /// <summary>
    /// Verifica si es una respuesta reciente (menos de 24 horas)
    /// </summary>
    public bool IsRecent => TimeSinceCreated < TimeSpan.FromHours(24);

    public bool Equals(ProductAnswer? other)
        => other is not null && Id == other.Id;

    public override bool Equals(object? obj)
        => obj is ProductAnswer other && Equals(other);

    public override int GetHashCode()
        => Id.GetHashCode();

    public static bool operator ==(ProductAnswer? left, ProductAnswer? right)
        => left?.Equals(right) ?? right is null;

    public static bool operator !=(ProductAnswer? left, ProductAnswer? right)
        => !(left == right);
}

/// <summary>
/// Estado de una pregunta
/// </summary>
public enum QuestionStatus
{
    /// <summary>
    /// Pregunta pendiente de respuesta
    /// </summary>
    Pending,

    /// <summary>
    /// Pregunta respondida
    /// </summary>
    Answered,

    /// <summary>
    /// Pregunta eliminada
    /// </summary>
    Deleted
}
