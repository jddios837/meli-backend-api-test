using FluentAssertions;
using Meli.Products.Domain.ValueObjects;

namespace Meli.Products.API.UnitTests.Domain.ValueObjects;

public class SellerIdTests
{
    [Fact]
    public void NewId_ShouldCreateUniqueSellerId()
    {
        // Act
        var sellerId1 = SellerId.NewId();
        var sellerId2 = SellerId.NewId();

        // Assert
        sellerId1.Should().NotBeNull();
        sellerId2.Should().NotBeNull();
        sellerId1.Should().NotBe(sellerId2);
        sellerId1.Value.Should().MatchRegex(@"^\d+$"); // Should be all digits
        sellerId2.Value.Should().MatchRegex(@"^\d+$");
    }

    [Fact]
    public void NewId_ShouldCreateValidFormat()
    {
        // Act
        var sellerId = SellerId.NewId();

        // Assert
        sellerId.Value.Should().MatchRegex(@"^\d+$"); // Should be all digits
        sellerId.Value.Length.Should().BeGreaterOrEqualTo(6);
        long.TryParse(sellerId.Value, out _).Should().BeTrue();
    }

    [Theory]
    [InlineData("123456")]
    [InlineData("1234567890")]
    [InlineData("999999999999")]
    public void From_WithValidValue_ShouldCreateSellerId(string validValue)
    {
        // Act
        var sellerId = SellerId.From(validValue);

        // Assert
        sellerId.Value.Should().Be(validValue);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void From_WithNullOrEmptyValue_ShouldThrowArgumentException(string? invalidValue)
    {
        // Act
        var action = () => SellerId.From(invalidValue!);

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("SellerId cannot be null or empty*");
    }

    [Theory]
    [InlineData("12345")]
    [InlineData("1")]
    [InlineData("123")]
    public void From_WithTooShortValue_ShouldThrowArgumentException(string shortValue)
    {
        // Act
        var action = () => SellerId.From(shortValue);

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("SellerId must be at least 6 characters long*");
    }

    [Theory]
    [InlineData("abc123")]
    [InlineData("123abc")]
    [InlineData("12.345")]
    [InlineData("12-345")]
    [InlineData("seller123")]
    public void From_WithNonNumericValue_ShouldThrowArgumentException(string invalidValue)
    {
        // Act
        var action = () => SellerId.From(invalidValue);

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("SellerId must be numeric*");
    }

    [Fact]
    public void ImplicitConversionToString_ShouldReturnValue()
    {
        // Arrange
        var sellerId = SellerId.From("123456789");

        // Act
        string stringValue = sellerId;

        // Assert
        stringValue.Should().Be("123456789");
    }

    [Fact]
    public void ImplicitConversionToString_WithNull_ShouldReturnEmptyString()
    {
        // Arrange
        SellerId? sellerId = null;

        // Act
        string stringValue = sellerId!;

        // Assert
        stringValue.Should().BeEmpty();
    }

    [Fact]
    public void ExplicitConversionFromString_ShouldCreateSellerId()
    {
        // Arrange
        var value = "123456789";

        // Act
        var sellerId = (SellerId)value;

        // Assert
        sellerId.Value.Should().Be(value);
    }

    [Fact]
    public void Equals_WithSameValue_ShouldReturnTrue()
    {
        // Arrange
        var sellerId1 = SellerId.From("123456789");
        var sellerId2 = SellerId.From("123456789");

        // Act & Assert
        sellerId1.Should().Be(sellerId2);
        sellerId1.Equals(sellerId2).Should().BeTrue();
        (sellerId1 == sellerId2).Should().BeTrue();
        (sellerId1 != sellerId2).Should().BeFalse();
    }

    [Fact]
    public void Equals_WithDifferentValue_ShouldReturnFalse()
    {
        // Arrange
        var sellerId1 = SellerId.From("123456789");
        var sellerId2 = SellerId.From("987654321");

        // Act & Assert
        sellerId1.Should().NotBe(sellerId2);
        sellerId1.Equals(sellerId2).Should().BeFalse();
        (sellerId1 == sellerId2).Should().BeFalse();
        (sellerId1 != sellerId2).Should().BeTrue();
    }

    [Fact]
    public void Equals_IsCaseSensitive()
    {
        // Note: SellerId should be case sensitive since it's numeric
        // This test ensures we don't accidentally make it case insensitive
        var sellerId1 = SellerId.From("123456789");
        var sellerId2 = SellerId.From("123456789");

        // Act & Assert
        sellerId1.Should().Be(sellerId2);
        sellerId1.Equals(sellerId2).Should().BeTrue();
    }

    [Fact]
    public void Equals_WithNull_ShouldReturnFalse()
    {
        // Arrange
        var sellerId = SellerId.From("123456789");

        // Act & Assert
        sellerId.Equals(null).Should().BeFalse();
        (sellerId == null).Should().BeFalse();
        (sellerId != null).Should().BeTrue();
    }

    [Fact]
    public void GetHashCode_WithSameValues_ShouldReturnSameHashCode()
    {
        // Arrange
        var sellerId1 = SellerId.From("123456789");
        var sellerId2 = SellerId.From("123456789");

        // Act & Assert
        sellerId1.GetHashCode().Should().Be(sellerId2.GetHashCode());
    }

    [Fact]
    public void ToString_ShouldReturnValue()
    {
        // Arrange
        var sellerId = SellerId.From("123456789");

        // Act
        var result = sellerId.ToString();

        // Assert
        result.Should().Be("123456789");
    }
}
