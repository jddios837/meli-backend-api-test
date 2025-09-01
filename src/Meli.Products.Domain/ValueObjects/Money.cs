namespace Meli.Products.Domain.ValueObjects;

/// <summary>
/// Value Object que representa dinero con monto y moneda
/// Basado en las monedas soportadas por MercadoLibre
/// </summary>
public sealed class Money : IEquatable<Money>
{
    public decimal Amount { get; }
    public string Currency { get; }

    // Monedas comunes en MercadoLibre
    public static readonly Dictionary<string, string> SupportedCurrencies = new()
    {
        { "ARS", "Peso Argentino" },
        { "BRL", "Real Brasileño" },
        { "CLP", "Peso Chileno" },
        { "COP", "Peso Colombiano" },
        { "MXN", "Peso Mexicano" },
        { "PEN", "Sol Peruano" },
        { "USD", "Dólar Estadounidense" },
        { "UYU", "Peso Uruguayo" },
        { "VES", "Bolívar Venezolano" }
    };

    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency ?? throw new ArgumentNullException(nameof(currency));
    }

    /// <summary>
    /// Crea un objeto Money con validaciones
    /// </summary>
    public static Money Create(decimal amount, string currency)
    {
        if (amount < 0)
            throw new ArgumentException("Amount cannot be negative", nameof(amount));

        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency cannot be null or empty", nameof(currency));

        var normalizedCurrency = currency.ToUpperInvariant();
        if (!SupportedCurrencies.ContainsKey(normalizedCurrency))
            throw new ArgumentException($"Currency '{currency}' is not supported", nameof(currency));

        return new Money(amount, normalizedCurrency);
    }

    /// <summary>
    /// Factory methods para monedas comunes
    /// </summary>
    public static Money Pesos(decimal amount) => Create(amount, "ARS");
    public static Money Reales(decimal amount) => Create(amount, "BRL");
    public static Money Dollars(decimal amount) => Create(amount, "USD");

    /// <summary>
    /// Aplica un descuento porcentual
    /// </summary>
    public Money ApplyDiscount(decimal discountPercentage)
    {
        if (discountPercentage < 0 || discountPercentage > 100)
            throw new ArgumentException("Discount percentage must be between 0 and 100", nameof(discountPercentage));

        var discountAmount = Amount * (discountPercentage / 100);
        var newAmount = Amount - discountAmount;
        
        return new Money(newAmount, Currency);
    }

    /// <summary>
    /// Suma dinero de la misma moneda
    /// </summary>
    public Money Add(Money other)
    {
        if (other is null)
            throw new ArgumentNullException(nameof(other));

        if (Currency != other.Currency)
            throw new InvalidOperationException($"Cannot add different currencies: {Currency} and {other.Currency}");

        return new Money(Amount + other.Amount, Currency);
    }

    /// <summary>
    /// Resta dinero de la misma moneda
    /// </summary>
    public Money Subtract(Money other)
    {
        if (other is null)
            throw new ArgumentNullException(nameof(other));

        if (Currency != other.Currency)
            throw new InvalidOperationException($"Cannot subtract different currencies: {Currency} and {other.Currency}");

        var newAmount = Amount - other.Amount;
        if (newAmount < 0)
            throw new InvalidOperationException("Result cannot be negative");

        return new Money(newAmount, Currency);
    }

    /// <summary>
    /// Verifica si es dinero gratis
    /// </summary>
    public bool IsFree => Amount == 0;

    /// <summary>
    /// Formato de presentación para MercadoLibre
    /// </summary>
    public string FormatForDisplay()
    {
        return Currency switch
        {
            "ARS" => $"$ {Amount:N0}",
            "BRL" => $"R$ {Amount:N2}",
            "USD" => $"US$ {Amount:N2}",
            "CLP" => $"$ {Amount:N0}",
            "COP" => $"$ {Amount:N0}",
            "MXN" => $"$ {Amount:N2}",
            "PEN" => $"S/ {Amount:N2}",
            "UYU" => $"$ {Amount:N0}",
            "VES" => $"Bs. {Amount:N2}",
            _ => $"{Currency} {Amount:N2}"
        };
    }

    public bool Equals(Money? other)
        => other is not null 
        && Amount == other.Amount 
        && Currency.Equals(other.Currency, StringComparison.OrdinalIgnoreCase);

    public override bool Equals(object? obj)
        => obj is Money other && Equals(other);

    public override int GetHashCode()
        => HashCode.Combine(Amount, Currency.ToUpperInvariant());

    public override string ToString()
        => FormatForDisplay();

    public static bool operator ==(Money? left, Money? right)
        => left?.Equals(right) ?? right is null;

    public static bool operator !=(Money? left, Money? right)
        => !(left == right);

    public static Money operator +(Money left, Money right)
        => left.Add(right);

    public static Money operator -(Money left, Money right)
        => left.Subtract(right);
}
