namespace Meli.Products.Domain.ValueObjects;

/// <summary>
/// Value Object que representa un rating con promedio, total y distribución
/// Basado en el sistema de calificaciones de MercadoLibre (0-5 estrellas)
/// </summary>
public sealed class Rating : IEquatable<Rating>
{
    public decimal Average { get; }
    public int Total { get; }
    public RatingDistribution Distribution { get; }

    private Rating(decimal average, int total, RatingDistribution distribution)
    {
        Average = average;
        Total = total;
        Distribution = distribution ?? throw new ArgumentNullException(nameof(distribution));
    }

    /// <summary>
    /// Crea un Rating con validaciones
    /// </summary>
    public static Rating Create(decimal average, int total, RatingDistribution distribution)
    {
        if (average < 0 || average > 5)
            throw new ArgumentException("Average must be between 0 and 5", nameof(average));

        if (total < 0)
            throw new ArgumentException("Total cannot be negative", nameof(total));

        if (distribution == null)
            throw new ArgumentNullException(nameof(distribution));

        if (total > 0 && average == 0)
            throw new ArgumentException("Average cannot be 0 when total reviews exist", nameof(average));

        if (total == 0 && average > 0)
            throw new ArgumentException("Average cannot exist without reviews", nameof(average));

        // Validar que la distribución coincida con el total
        var distributionTotal = distribution.FiveStars + distribution.FourStars + 
                              distribution.ThreeStars + distribution.TwoStars + distribution.OneStar;
        
        if (distributionTotal != total)
            throw new ArgumentException("Distribution total must match total reviews", nameof(distribution));

        return new Rating(average, total, distribution);
    }

    /// <summary>
    /// Crea un Rating vacío (sin calificaciones)
    /// </summary>
    public static Rating Empty => new(0, 0, RatingDistribution.Empty);

    /// <summary>
    /// Calcula un rating a partir de calificaciones individuales
    /// </summary>
    public static Rating FromReviews(IEnumerable<int> individualRatings)
    {
        if (individualRatings == null)
            throw new ArgumentNullException(nameof(individualRatings));

        var ratings = individualRatings.ToList();
        
        if (ratings.Count == 0)
            return Empty;

        // Validar que todas las calificaciones estén en rango
        if (ratings.Any(r => r < 1 || r > 5))
            throw new ArgumentException("All ratings must be between 1 and 5", nameof(individualRatings));

        var total = ratings.Count;
        var average = ratings.Average();

        var distribution = new RatingDistribution(
            fiveStars: ratings.Count(r => r == 5),
            fourStars: ratings.Count(r => r == 4),
            threeStars: ratings.Count(r => r == 3),
            twoStars: ratings.Count(r => r == 2),
            oneStar: ratings.Count(r => r == 1)
        );

        return new Rating(Math.Round((decimal)average, 1), total, distribution);
    }

    /// <summary>
    /// Verifica si tiene buena reputación (4+ estrellas con al menos 10 reseñas)
    /// </summary>
    public bool HasGoodReputation => Average >= 4.0m && Total >= 10;

    /// <summary>
    /// Verifica si tiene excelente reputación (4.5+ estrellas con al menos 50 reseñas)
    /// </summary>
    public bool HasExcellentReputation => Average >= 4.5m && Total >= 50;

    /// <summary>
    /// Obtiene el porcentaje de calificaciones positivas (4-5 estrellas)
    /// </summary>
    public decimal PositivePercentage
    {
        get
        {
            if (Total == 0) return 0;
            var positive = Distribution.FiveStars + Distribution.FourStars;
            return Math.Round((decimal)positive / Total * 100, 1);
        }
    }

    /// <summary>
    /// Formato de presentación para mostrar en UI
    /// </summary>
    public string FormatForDisplay()
    {
        if (Total == 0)
            return "Sin calificaciones";

        var stars = Average switch
        {
            >= 4.5m => "★★★★★",
            >= 3.5m => "★★★★☆",
            >= 2.5m => "★★★☆☆",
            >= 1.5m => "★★☆☆☆",
            _ => "★☆☆☆☆"
        };

        return $"{stars} {Average:F1} ({Total:N0} {(Total == 1 ? "opinión" : "opiniones")})";
    }

    public bool Equals(Rating? other)
        => other is not null 
        && Average == other.Average 
        && Total == other.Total 
        && Distribution.Equals(other.Distribution);

    public override bool Equals(object? obj)
        => obj is Rating other && Equals(other);

    public override int GetHashCode()
        => HashCode.Combine(Average, Total, Distribution);

    public override string ToString()
        => FormatForDisplay();

    public static bool operator ==(Rating? left, Rating? right)
        => left?.Equals(right) ?? right is null;

    public static bool operator !=(Rating? left, Rating? right)
        => !(left == right);
}

/// <summary>
/// Distribución de calificaciones por estrellas
/// </summary>
public sealed class RatingDistribution : IEquatable<RatingDistribution>
{
    public int FiveStars { get; }
    public int FourStars { get; }
    public int ThreeStars { get; }
    public int TwoStars { get; }
    public int OneStar { get; }

    public RatingDistribution(int fiveStars, int fourStars, int threeStars, int twoStars, int oneStar)
    {
        if (fiveStars < 0 || fourStars < 0 || threeStars < 0 || twoStars < 0 || oneStar < 0)
            throw new ArgumentException("All star counts must be non-negative");

        FiveStars = fiveStars;
        FourStars = fourStars;
        ThreeStars = threeStars;
        TwoStars = twoStars;
        OneStar = oneStar;
    }

    public static RatingDistribution Empty => new(0, 0, 0, 0, 0);

    public int Total => FiveStars + FourStars + ThreeStars + TwoStars + OneStar;

    public bool Equals(RatingDistribution? other)
        => other is not null
        && FiveStars == other.FiveStars
        && FourStars == other.FourStars
        && ThreeStars == other.ThreeStars
        && TwoStars == other.TwoStars
        && OneStar == other.OneStar;

    public override bool Equals(object? obj)
        => obj is RatingDistribution other && Equals(other);

    public override int GetHashCode()
        => HashCode.Combine(FiveStars, FourStars, ThreeStars, TwoStars, OneStar);

    public static bool operator ==(RatingDistribution? left, RatingDistribution? right)
        => left?.Equals(right) ?? right is null;

    public static bool operator !=(RatingDistribution? left, RatingDistribution? right)
        => !(left == right);
}
