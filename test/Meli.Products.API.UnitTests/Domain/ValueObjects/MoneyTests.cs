using FluentAssertions;
using Meli.Products.Domain.ValueObjects;

namespace Meli.Products.API.UnitTests.Domain.ValueObjects;

public class MoneyTests
{
    [Fact]
    public void Create_WithValidAmountAndCurrency_ShouldCreateMoney()
    {
        // Arrange
        var amount = 100.50m;
        var currency = "USD";

        // Act
        var money = Money.Create(amount, currency);

        // Assert
        money.Amount.Should().Be(amount);
        money.Currency.Should().Be(currency);
    }

    [Theory]
    [InlineData("USD")]
    [InlineData("ARS")]
    [InlineData("BRL")]
    [InlineData("CLP")]
    [InlineData("COP")]
    [InlineData("MXN")]
    [InlineData("PEN")]
    [InlineData("UYU")]
    [InlineData("VES")]
    public void Create_WithSupportedCurrency_ShouldSucceed(string currency)
    {
        // Arrange
        var amount = 100m;

        // Act
        var action = () => Money.Create(amount, currency);

        // Assert
        action.Should().NotThrow();
    }

    [Theory]
    [InlineData("usd")]
    [InlineData("ars")]
    [InlineData("brl")]
    public void Create_WithLowercaseCurrency_ShouldNormalizeCurrency(string lowercaseCurrency)
    {
        // Arrange
        var amount = 100m;
        var expectedCurrency = lowercaseCurrency.ToUpperInvariant();

        // Act
        var money = Money.Create(amount, lowercaseCurrency);

        // Assert
        money.Currency.Should().Be(expectedCurrency);
    }

    [Fact]
    public void Create_WithNegativeAmount_ShouldThrowArgumentException()
    {
        // Arrange
        var amount = -10m;
        var currency = "USD";

        // Act
        var action = () => Money.Create(amount, currency);

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("Amount cannot be negative*");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidCurrency_ShouldThrowArgumentException(string? currency)
    {
        // Arrange
        var amount = 100m;

        // Act
        var action = () => Money.Create(amount, currency!);

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("Currency cannot be null or empty*");
    }

    [Theory]
    [InlineData("EUR")]
    [InlineData("JPY")]
    [InlineData("GBP")]
    [InlineData("INVALID")]
    public void Create_WithUnsupportedCurrency_ShouldThrowArgumentException(string currency)
    {
        // Arrange
        var amount = 100m;

        // Act
        var action = () => Money.Create(amount, currency);

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage($"Currency '{currency}' is not supported*");
    }

    [Fact]
    public void Create_WithZeroAmount_ShouldSucceed()
    {
        // Arrange
        var amount = 0m;
        var currency = "USD";

        // Act
        var money = Money.Create(amount, currency);

        // Assert
        money.Amount.Should().Be(0m);
        money.Currency.Should().Be(currency);
    }

    [Fact]
    public void Equals_WithSameAmountAndCurrency_ShouldReturnTrue()
    {
        // Arrange
        var money1 = Money.Create(100m, "USD");
        var money2 = Money.Create(100m, "USD");

        // Act & Assert
        money1.Should().Be(money2);
        money1.Equals(money2).Should().BeTrue();
        (money1 == money2).Should().BeTrue();
        (money1 != money2).Should().BeFalse();
    }

    [Fact]
    public void Equals_WithDifferentAmount_ShouldReturnFalse()
    {
        // Arrange
        var money1 = Money.Create(100m, "USD");
        var money2 = Money.Create(200m, "USD");

        // Act & Assert
        money1.Should().NotBe(money2);
        money1.Equals(money2).Should().BeFalse();
        (money1 == money2).Should().BeFalse();
        (money1 != money2).Should().BeTrue();
    }

    [Fact]
    public void Equals_WithDifferentCurrency_ShouldReturnFalse()
    {
        // Arrange
        var money1 = Money.Create(100m, "USD");
        var money2 = Money.Create(100m, "ARS");

        // Act & Assert
        money1.Should().NotBe(money2);
        money1.Equals(money2).Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_WithSameValues_ShouldReturnSameHashCode()
    {
        // Arrange
        var money1 = Money.Create(100m, "USD");
        var money2 = Money.Create(100m, "USD");

        // Act & Assert
        money1.GetHashCode().Should().Be(money2.GetHashCode());
    }

    [Fact]
    public void ToString_ShouldReturnFormattedString()
    {
        // Arrange
        var money = Money.Create(100.50m, "USD");

        // Act
        var result = money.ToString();

        // Assert
        result.Should().Be("US$ 100,50");
    }

    [Fact]
    public void SupportedCurrencies_ShouldContainExpectedCurrencies()
    {
        // Act & Assert
        Money.SupportedCurrencies.Should().ContainKeys(
            "ARS", "BRL", "CLP", "COP", "MXN", "PEN", "USD", "UYU", "VES");
    }
}
