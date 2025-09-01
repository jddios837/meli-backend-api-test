using Meli.Products.Domain.ValueObjects;

namespace Meli.Products.Domain.Entities;

/// <summary>
/// Entidad que representa un vendedor en el sistema
/// Basada en el sistema de vendedores de MercadoLibre
/// </summary>
public class Seller : AggregateRoot<SellerId>
{
    public string Nickname { get; private set; }
    public bool IsOfficialStore { get; private set; }
    public Rating Rating { get; private set; }
    public SellerLocation Location { get; private set; }
    public SellerLevel Level { get; private set; }
    public int TotalSales { get; private set; }
    public DateTimeOffset RegistrationDate { get; private set; }
    public bool IsActive { get; private set; }
    public string? LogoUrl { get; private set; }
    public SellerMetrics Metrics { get; private set; }

    // Constructor privado para serialización
    private Seller()
    {
        Nickname = string.Empty;
        Rating = Rating.Empty;
        Location = default!;
        Metrics = default!;
    }

    private Seller(SellerId id, string nickname, bool isOfficialStore, SellerLocation location)
    {
        Id = id;
        Nickname = nickname ?? throw new ArgumentNullException(nameof(nickname));
        IsOfficialStore = isOfficialStore;
        Rating = Rating.Empty;
        Location = location ?? throw new ArgumentNullException(nameof(location));
        Level = SellerLevel.Bronze;
        TotalSales = 0;
        RegistrationDate = DateTimeOffset.UtcNow;
        IsActive = true;
        Metrics = SellerMetrics.Empty;
    }

    /// <summary>
    /// Crea un nuevo vendedor
    /// </summary>
    public static Seller Create(string nickname, bool isOfficialStore, SellerLocation location)
    {
        if (string.IsNullOrWhiteSpace(nickname))
            throw new ArgumentException("Nickname cannot be null or empty", nameof(nickname));

        if (nickname.Length < 3 || nickname.Length > 50)
            throw new ArgumentException("Nickname must be between 3 and 50 characters", nameof(nickname));

        return new Seller(SellerId.NewId(), nickname.Trim(), isOfficialStore, location);
    }

    /// <summary>
    /// Actualiza el rating del vendedor
    /// </summary>
    public void UpdateRating(Rating newRating)
    {
        if (newRating == null)
            throw new ArgumentNullException(nameof(newRating));

        Rating = newRating;
        UpdateLevel();
    }

    /// <summary>
    /// Incrementa el total de ventas
    /// </summary>
    public void IncrementSales(int salesCount = 1)
    {
        if (salesCount <= 0)
            throw new ArgumentException("Sales count must be positive", nameof(salesCount));

        TotalSales += salesCount;
        UpdateLevel();
    }

    /// <summary>
    /// Establece el logo del vendedor
    /// </summary>
    public void SetLogo(string logoUrl)
    {
        if (!string.IsNullOrWhiteSpace(logoUrl) && !Uri.TryCreate(logoUrl, UriKind.Absolute, out _))
            throw new ArgumentException("Logo URL must be a valid absolute URI", nameof(logoUrl));

        LogoUrl = logoUrl;
    }

    /// <summary>
    /// Actualiza las métricas del vendedor
    /// </summary>
    public void UpdateMetrics(SellerMetrics newMetrics)
    {
        Metrics = newMetrics ?? throw new ArgumentNullException(nameof(newMetrics));
    }

    /// <summary>
    /// Desactiva el vendedor
    /// </summary>
    public void Deactivate()
    {
        IsActive = false;
    }

    /// <summary>
    /// Reactiva el vendedor
    /// </summary>
    public void Activate()
    {
        IsActive = true;
    }

    /// <summary>
    /// Actualiza el nivel del vendedor basado en ventas y rating
    /// </summary>
    private void UpdateLevel()
    {
        Level = (TotalSales, Rating.Average, IsOfficialStore) switch
        {
            (_, _, true) => SellerLevel.OfficialStore,
            (>= 10000, >= 4.8m, _) => SellerLevel.MercadoLiderPlatinum,
            (>= 5000, >= 4.5m, _) => SellerLevel.MercadoLider,
            (>= 1000, >= 4.0m, _) => SellerLevel.Gold,
            (>= 100, >= 3.5m, _) => SellerLevel.Silver,
            _ => SellerLevel.Bronze
        };
    }

    /// <summary>
    /// Verifica si es un vendedor confiable
    /// </summary>
    public bool IsTrusted => Level >= SellerLevel.Silver && Rating.HasGoodReputation;

    /// <summary>
    /// Verifica si es un vendedor premium
    /// </summary>
    public bool IsPremium => Level >= SellerLevel.MercadoLider || IsOfficialStore;

    /// <summary>
    /// Obtiene el tiempo como vendedor
    /// </summary>
    public TimeSpan TimeAsSeller => DateTimeOffset.UtcNow - RegistrationDate;

    /// <summary>
    /// Verifica si es un vendedor experimentado (más de 1 año)
    /// </summary>
    public bool IsExperienced => TimeAsSeller > TimeSpan.FromDays(365);
}

/// <summary>
/// Value Object que representa la ubicación del vendedor
/// </summary>
public class SellerLocation : IEquatable<SellerLocation>
{
    public string Country { get; }
    public string State { get; }
    public string City { get; }

    public SellerLocation(string country, string state, string city)
    {
        Country = country ?? throw new ArgumentNullException(nameof(country));
        State = state ?? throw new ArgumentNullException(nameof(state));
        City = city ?? throw new ArgumentNullException(nameof(city));
    }

    public string GetFullLocation() => $"{City}, {State}, {Country}";

    public bool Equals(SellerLocation? other)
        => other is not null
        && Country.Equals(other.Country, StringComparison.OrdinalIgnoreCase)
        && State.Equals(other.State, StringComparison.OrdinalIgnoreCase)
        && City.Equals(other.City, StringComparison.OrdinalIgnoreCase);

    public override bool Equals(object? obj)
        => obj is SellerLocation other && Equals(other);

    public override int GetHashCode()
        => HashCode.Combine(
            Country.ToLowerInvariant(), 
            State.ToLowerInvariant(), 
            City.ToLowerInvariant());

    public override string ToString() => GetFullLocation();

    public static bool operator ==(SellerLocation? left, SellerLocation? right)
        => left?.Equals(right) ?? right is null;

    public static bool operator !=(SellerLocation? left, SellerLocation? right)
        => !(left == right);
}

/// <summary>
/// Value Object que representa métricas del vendedor
/// </summary>
public class SellerMetrics : IEquatable<SellerMetrics>
{
    public decimal ResponseRate { get; }
    public TimeSpan AverageResponseTime { get; }
    public decimal CancellationRate { get; }
    public decimal OnTimeDeliveryRate { get; }

    public SellerMetrics(decimal responseRate, TimeSpan averageResponseTime, 
                        decimal cancellationRate, decimal onTimeDeliveryRate)
    {
        if (responseRate < 0 || responseRate > 100)
            throw new ArgumentException("Response rate must be between 0 and 100", nameof(responseRate));
        
        if (cancellationRate < 0 || cancellationRate > 100)
            throw new ArgumentException("Cancellation rate must be between 0 and 100", nameof(cancellationRate));
        
        if (onTimeDeliveryRate < 0 || onTimeDeliveryRate > 100)
            throw new ArgumentException("On time delivery rate must be between 0 and 100", nameof(onTimeDeliveryRate));

        ResponseRate = responseRate;
        AverageResponseTime = averageResponseTime;
        CancellationRate = cancellationRate;
        OnTimeDeliveryRate = onTimeDeliveryRate;
    }

    public static SellerMetrics Empty => new(0, TimeSpan.Zero, 0, 0);

    public bool HasGoodMetrics => ResponseRate >= 90 && CancellationRate <= 5 && OnTimeDeliveryRate >= 90;

    public bool Equals(SellerMetrics? other)
        => other is not null
        && ResponseRate == other.ResponseRate
        && AverageResponseTime == other.AverageResponseTime
        && CancellationRate == other.CancellationRate
        && OnTimeDeliveryRate == other.OnTimeDeliveryRate;

    public override bool Equals(object? obj)
        => obj is SellerMetrics other && Equals(other);

    public override int GetHashCode()
        => HashCode.Combine(ResponseRate, AverageResponseTime, CancellationRate, OnTimeDeliveryRate);

    public static bool operator ==(SellerMetrics? left, SellerMetrics? right)
        => left?.Equals(right) ?? right is null;

    public static bool operator !=(SellerMetrics? left, SellerMetrics? right)
        => !(left == right);
}

/// <summary>
/// Nivel del vendedor en el sistema
/// </summary>
public enum SellerLevel
{
    Bronze,
    Silver,
    Gold,
    MercadoLider,
    MercadoLiderPlatinum,
    OfficialStore
}

/// <summary>
/// Extensiones para SellerLevel
/// </summary>
public static class SellerLevelExtensions
{
    public static string GetDisplayName(this SellerLevel level)
    {
        return level switch
        {
            SellerLevel.Bronze => "Bronce",
            SellerLevel.Silver => "Plata",
            SellerLevel.Gold => "Oro",
            SellerLevel.MercadoLider => "MercadoLíder",
            SellerLevel.MercadoLiderPlatinum => "MercadoLíder Platinum",
            SellerLevel.OfficialStore => "Tienda Oficial",
            _ => level.ToString()
        };
    }

    public static string GetBadgeColor(this SellerLevel level)
    {
        return level switch
        {
            SellerLevel.Bronze => "#CD7F32",
            SellerLevel.Silver => "#C0C0C0",
            SellerLevel.Gold => "#FFD700",
            SellerLevel.MercadoLider => "#00A650",
            SellerLevel.MercadoLiderPlatinum => "#E5E4E2",
            SellerLevel.OfficialStore => "#3483FA",
            _ => "#808080"
        };
    }
}
