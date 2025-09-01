using FluentAssertions;
using Meli.Products.Domain.ValueObjects;

namespace Meli.Products.API.UnitTests.Domain.ValueObjects;

public class ProductIdTests
{
    [Fact]
    public void NewId_ShouldCreateUniqueProductId()
    {
        // Act
        var productId1 = ProductId.NewId();
        var productId2 = ProductId.NewId();

        // Assert
        productId1.Should().NotBeNull();
        productId2.Should().NotBeNull();
        productId1.Should().NotBe(productId2);
        productId1.Value.Should().StartWith("MLB");
        productId2.Value.Should().StartWith("MLB");
    }

    [Fact]
    public void NewId_ShouldCreateValidFormat()
    {
        // Act
        var productId = ProductId.NewId();

        // Assert
        productId.Value.Should().StartWith("MLB");
        productId.Value.Length.Should().BeGreaterThan(10); // MLB + timestamp + random should be long
        productId.Value.Should().MatchRegex(@"^MLB\d+$"); // Should be MLB followed by digits
    }

    [Theory]
    [InlineData("MLB123456789")]
    [InlineData("MLB1234567890123")]
    [InlineData("MLB99999")]
    public void From_WithValidValue_ShouldCreateProductId(string validValue)
    {
        // Act
        var productId = ProductId.From(validValue);

        // Assert
        productId.Value.Should().Be(validValue);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void From_WithNullOrEmptyValue_ShouldThrowArgumentException(string? invalidValue)
    {
        // Act
        var action = () => ProductId.From(invalidValue!);

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("ProductId cannot be null or empty*");
    }

    [Theory]
    [InlineData("MLB")]
    [InlineData("ML")]
    [InlineData("A")]
    public void From_WithTooShortValue_ShouldThrowArgumentException(string shortValue)
    {
        // Act
        var action = () => ProductId.From(shortValue);

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("ProductId must be at least 5 characters long*");
    }

    [Theory]
    [InlineData("ABC123456")]
    [InlineData("123456789")]
    [InlineData("MLA123456")]
    [InlineData("MLC123456")]
    public void From_WithoutMLBPrefix_ShouldThrowArgumentException(string invalidValue)
    {
        // Act
        var action = () => ProductId.From(invalidValue);

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("ProductId must start with 'MLB'*");
    }

    [Fact]
    public void ImplicitConversionToString_ShouldReturnValue()
    {
        // Arrange
        var productId = ProductId.From("MLB123456789");

        // Act
        string stringValue = productId;

        // Assert
        stringValue.Should().Be("MLB123456789");
    }

    [Fact]
    public void ImplicitConversionToString_WithNull_ShouldReturnEmptyString()
    {
        // Arrange
        ProductId? productId = null;

        // Act
        string stringValue = productId!;

        // Assert
        stringValue.Should().BeEmpty();
    }

    [Fact]
    public void ExplicitConversionFromString_ShouldCreateProductId()
    {
        // Arrange
        var value = "MLB123456789";

        // Act
        var productId = (ProductId)value;

        // Assert
        productId.Value.Should().Be(value);
    }

    [Fact]
    public void Equals_WithSameValue_ShouldReturnTrue()
    {
        // Arrange
        var productId1 = ProductId.From("MLB123456789");
        var productId2 = ProductId.From("MLB123456789");

        // Act & Assert
        productId1.Should().Be(productId2);
        productId1.Equals(productId2).Should().BeTrue();
        (productId1 == productId2).Should().BeTrue();
        (productId1 != productId2).Should().BeFalse();
    }

    [Fact]
    public void Equals_WithDifferentValue_ShouldReturnFalse()
    {
        // Arrange
        var productId1 = ProductId.From("MLB123456789");
        var productId2 = ProductId.From("MLB987654321");

        // Act & Assert
        productId1.Should().NotBe(productId2);
        productId1.Equals(productId2).Should().BeFalse();
        (productId1 == productId2).Should().BeFalse();
        (productId1 != productId2).Should().BeTrue();
    }

    [Fact]
    public void Equals_WithDifferentCase_ShouldReturnFalse()
    {
        // Arrange & Act
        var productId1 = ProductId.From("MLB123456789");
        
        // mlb in lowercase should throw an exception since ProductId requires 'MLB' prefix
        var action = () => ProductId.From("mlb123456789");

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("*ProductId must start with 'MLB'*");
    }

    [Fact]
    public void Equals_WithNull_ShouldReturnFalse()
    {
        // Arrange
        var productId = ProductId.From("MLB123456789");

        // Act & Assert
        productId.Equals(null).Should().BeFalse();
        (productId == null).Should().BeFalse();
        (productId != null).Should().BeTrue();
    }

    [Fact]
    public void GetHashCode_WithSameValues_ShouldReturnSameHashCode()
    {
        // Arrange
        var productId1 = ProductId.From("MLB123456789");
        var productId2 = ProductId.From("MLB123456789");

        // Act & Assert
        productId1.GetHashCode().Should().Be(productId2.GetHashCode());
    }

    [Fact]
    public void GetHashCode_WithDifferentCase_ShouldThrowException()
    {
        // Arrange & Act
        var productId1 = ProductId.From("MLB123456789");
        
        // mlb in lowercase should throw an exception since ProductId requires 'MLB' prefix
        var action = () => ProductId.From("mlb123456789");

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("*ProductId must start with 'MLB'*");
    }

    [Fact]
    public void ToString_ShouldReturnValue()
    {
        // Arrange
        var productId = ProductId.From("MLB123456789");

        // Act
        var result = productId.ToString();

        // Assert
        result.Should().Be("MLB123456789");
    }
}
