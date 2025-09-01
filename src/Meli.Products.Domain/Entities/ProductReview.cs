namespace Meli.Products.Domain.Entities;

/// <summary>
/// Entidad que representa una reseña/opinión de producto
/// Basada en el sistema de opiniones de MercadoLibre
/// </summary>
public class ProductReview : IEquatable<ProductReview>
{
    public Guid Id { get; private set; }
    public int Rating { get; private set; }
    public string? Comment { get; private set; }
    public string UserNickname { get; private set; }
    public DateTimeOffset DateCreated { get; private set; }
    public bool IsVerifiedPurchase { get; private set; }
    public int HelpfulVotes { get; private set; }
    public ReviewStatus Status { get; private set; }

    // Constructor privado para serialización
    private ProductReview()
    {
        Id = default;
        UserNickname = string.Empty;
    }

    private ProductReview(Guid id, int rating, string? comment, string userNickname, bool isVerifiedPurchase)
    {
        Id = id;
        Rating = rating;
        Comment = comment?.Trim();
        UserNickname = userNickname ?? throw new ArgumentNullException(nameof(userNickname));
        DateCreated = DateTimeOffset.UtcNow;
        IsVerifiedPurchase = isVerifiedPurchase;
        HelpfulVotes = 0;
        Status = ReviewStatus.Published;
    }

    /// <summary>
    /// Crea una nueva reseña de producto
    /// </summary>
    public static ProductReview Create(int rating, string? comment, string userNickname, bool isVerifiedPurchase = false)
    {
        if (rating < 1 || rating > 5)
            throw new ArgumentException("Rating must be between 1 and 5", nameof(rating));

        if (string.IsNullOrWhiteSpace(userNickname))
            throw new ArgumentException("User nickname cannot be null or empty", nameof(userNickname));

        if (!string.IsNullOrEmpty(comment) && comment.Length > 2000)
            throw new ArgumentException("Comment cannot exceed 2000 characters", nameof(comment));

        return new ProductReview(Guid.NewGuid(), rating, comment, userNickname.Trim(), isVerifiedPurchase);
    }

    /// <summary>
    /// Actualiza el comentario de la reseña
    /// </summary>
    public void UpdateComment(string newComment)
    {
        if (Status == ReviewStatus.Deleted)
            throw new InvalidOperationException("Cannot update a deleted review");

        if (!string.IsNullOrEmpty(newComment) && newComment.Length > 2000)
            throw new ArgumentException("Comment cannot exceed 2000 characters", nameof(newComment));

        Comment = newComment?.Trim();
    }

    /// <summary>
    /// Actualiza la calificación de la reseña
    /// </summary>
    public void UpdateRating(int newRating)
    {
        if (Status == ReviewStatus.Deleted)
            throw new InvalidOperationException("Cannot update a deleted review");

        if (newRating < 1 || newRating > 5)
            throw new ArgumentException("Rating must be between 1 and 5", nameof(newRating));

        Rating = newRating;
    }

    /// <summary>
    /// Incrementa los votos de utilidad
    /// </summary>
    public void AddHelpfulVote()
    {
        if (Status == ReviewStatus.Published)
            HelpfulVotes++;
    }

    /// <summary>
    /// Marca la reseña como eliminada
    /// </summary>
    public void Delete()
    {
        Status = ReviewStatus.Deleted;
    }

    /// <summary>
    /// Marca la reseña como moderada
    /// </summary>
    public void MarkAsModerated()
    {
        Status = ReviewStatus.Moderated;
    }

    /// <summary>
    /// Restaura una reseña moderada
    /// </summary>
    public void Restore()
    {
        if (Status == ReviewStatus.Moderated)
            Status = ReviewStatus.Published;
    }

    /// <summary>
    /// Verifica si es una reseña positiva (4-5 estrellas)
    /// </summary>
    public bool IsPositive => Rating >= 4;

    /// <summary>
    /// Verifica si es una reseña negativa (1-2 estrellas)
    /// </summary>
    public bool IsNegative => Rating <= 2;

    /// <summary>
    /// Verifica si es una reseña neutral (3 estrellas)
    /// </summary>
    public bool IsNeutral => Rating == 3;

    /// <summary>
    /// Verifica si tiene comentario
    /// </summary>
    public bool HasComment => !string.IsNullOrWhiteSpace(Comment);

    /// <summary>
    /// Verifica si es una reseña reciente (menos de 30 días)
    /// </summary>
    public bool IsRecent => (DateTimeOffset.UtcNow - DateCreated) < TimeSpan.FromDays(30);

    /// <summary>
    /// Verifica si es una reseña útil (más de 5 votos)
    /// </summary>
    public bool IsHelpful => HelpfulVotes > 5;

    /// <summary>
    /// Obtiene el tiempo transcurrido desde la reseña
    /// </summary>
    public TimeSpan TimeSinceCreated => DateTimeOffset.UtcNow - DateCreated;

    /// <summary>
    /// Obtiene la representación en estrellas del rating
    /// </summary>
    public string GetStarsDisplay()
    {
        return Rating switch
        {
            5 => "★★★★★",
            4 => "★★★★☆",
            3 => "★★★☆☆",
            2 => "★★☆☆☆",
            1 => "★☆☆☆☆",
            _ => "☆☆☆☆☆"
        };
    }

    /// <summary>
    /// Obtiene un resumen de la reseña para mostrar en listas
    /// </summary>
    public string GetSummary(int maxLength = 100)
    {
        if (string.IsNullOrWhiteSpace(Comment))
            return GetStarsDisplay();

        if (Comment.Length <= maxLength)
            return Comment;

        return Comment[..(maxLength - 3)] + "...";
    }

    public bool Equals(ProductReview? other)
        => other is not null && Id == other.Id;

    public override bool Equals(object? obj)
        => obj is ProductReview other && Equals(other);

    public override int GetHashCode()
        => Id.GetHashCode();

    public static bool operator ==(ProductReview? left, ProductReview? right)
        => left?.Equals(right) ?? right is null;

    public static bool operator !=(ProductReview? left, ProductReview? right)
        => !(left == right);
}

/// <summary>
/// Estado de una reseña
/// </summary>
public enum ReviewStatus
{
    /// <summary>
    /// Reseña publicada y visible
    /// </summary>
    Published,

    /// <summary>
    /// Reseña moderada (oculta temporalmente)
    /// </summary>
    Moderated,

    /// <summary>
    /// Reseña eliminada
    /// </summary>
    Deleted
}
