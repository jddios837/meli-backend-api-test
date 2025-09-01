using FluentAssertions;
using Meli.Products.Domain.Events;
using Meli.Products.Domain.ValueObjects;

namespace Meli.Products.API.UnitTests.Domain.Events;

public class ProductViewedEventTests
{
    private readonly ProductId _productId = ProductId.NewId();
    private readonly SellerId _sellerId = SellerId.From("123456789");

    [Fact]
    public void Constructor_WithValidParameters_ShouldCreateEvent()
    {
        // Arrange
        var userIdentifier = "user123";
        var viewSource = "search";
        var context = ProductViewContext.Empty;

        // Act
        var eventObj = new ProductViewedEvent(_productId, _sellerId, userIdentifier, viewSource, context);

        // Assert
        eventObj.Should().NotBeNull();
        eventObj.Id.Should().NotBeEmpty();
        eventObj.OccurredOn.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
        eventObj.ProductId.Should().Be(_productId);
        eventObj.SellerId.Should().Be(_sellerId);
        eventObj.UserIdentifier.Should().Be(userIdentifier);
        eventObj.ViewSource.Should().Be(viewSource);
        eventObj.Context.Should().Be(context);
    }

    [Fact]
    public void Constructor_WithNullProductId_ShouldThrowArgumentNullException()
    {
        // Act
        var action = () => new ProductViewedEvent(null!, _sellerId, "user123", "search", ProductViewContext.Empty);

        // Assert
        action.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Constructor_WithNullSellerId_ShouldThrowArgumentNullException()
    {
        // Act
        var action = () => new ProductViewedEvent(_productId, null!, "user123", "search", ProductViewContext.Empty);

        // Assert
        action.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Constructor_WithNullContext_ShouldThrowArgumentNullException()
    {
        // Act
        var action = () => new ProductViewedEvent(_productId, _sellerId, "user123", "search", null!);

        // Assert
        action.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Constructor_WithNullViewSource_ShouldDefaultToDirect()
    {
        // Act
        var eventObj = new ProductViewedEvent(_productId, _sellerId, "user123", null!, ProductViewContext.Empty);

        // Assert
        eventObj.ViewSource.Should().Be("direct");
    }

    [Fact]
    public void Constructor_WithNullUserIdentifier_ShouldAcceptNull()
    {
        // Act
        var eventObj = new ProductViewedEvent(_productId, _sellerId, null, "search", ProductViewContext.Empty);

        // Assert
        eventObj.UserIdentifier.Should().BeNull();
    }

    [Fact]
    public void ReconstructionConstructor_WithValidParameters_ShouldCreateEvent()
    {
        // Arrange
        var id = Guid.NewGuid();
        var occurredOn = DateTimeOffset.UtcNow.AddMinutes(-5);
        var userIdentifier = "user123";
        var viewSource = "category";
        var context = ProductViewContext.Empty;

        // Act
        var eventObj = new ProductViewedEvent(id, occurredOn, _productId, _sellerId, userIdentifier, viewSource, context);

        // Assert
        eventObj.Id.Should().Be(id);
        eventObj.OccurredOn.Should().Be(occurredOn);
        eventObj.ProductId.Should().Be(_productId);
        eventObj.SellerId.Should().Be(_sellerId);
        eventObj.UserIdentifier.Should().Be(userIdentifier);
        eventObj.ViewSource.Should().Be(viewSource);
        eventObj.Context.Should().Be(context);
    }

    [Fact]
    public void ToString_ShouldReturnFormattedString()
    {
        // Arrange
        var userIdentifier = "user123";
        var viewSource = "search";
        var eventObj = new ProductViewedEvent(_productId, _sellerId, userIdentifier, viewSource, ProductViewContext.Empty);

        // Act
        var result = eventObj.ToString();

        // Assert
        result.Should().Contain(_productId.Value);
        result.Should().Contain(userIdentifier);
        result.Should().Contain(viewSource);
        result.Should().Contain("viewed");
    }

    [Fact]
    public void ToString_WithNullUserIdentifier_ShouldShowAnonymous()
    {
        // Arrange
        var eventObj = new ProductViewedEvent(_productId, _sellerId, null, "search", ProductViewContext.Empty);

        // Act
        var result = eventObj.ToString();

        // Assert
        result.Should().Contain("anonymous");
    }
}

public class ProductDetailsRequestedEventTests
{
    private readonly ProductId _productId = ProductId.NewId();
    private readonly SellerId _sellerId = SellerId.From("123456789");

    [Fact]
    public void Constructor_WithValidParameters_ShouldCreateEvent()
    {
        // Arrange
        var userIdentifier = "user123";
        var detailType = ProductDetailType.Images;
        var requestSource = "api";
        var context = ProductRequestContext.Empty;

        // Act
        var eventObj = new ProductDetailsRequestedEvent(_productId, _sellerId, userIdentifier, detailType, requestSource, context);

        // Assert
        eventObj.Should().NotBeNull();
        eventObj.Id.Should().NotBeEmpty();
        eventObj.OccurredOn.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
        eventObj.ProductId.Should().Be(_productId);
        eventObj.SellerId.Should().Be(_sellerId);
        eventObj.UserIdentifier.Should().Be(userIdentifier);
        eventObj.DetailType.Should().Be(detailType);
        eventObj.RequestSource.Should().Be(requestSource);
        eventObj.Context.Should().Be(context);
    }

    [Fact]
    public void Constructor_WithNullProductId_ShouldThrowArgumentNullException()
    {
        // Act
        var action = () => new ProductDetailsRequestedEvent(null!, _sellerId, "user123", 
                                                           ProductDetailType.Images, "api", ProductRequestContext.Empty);

        // Assert
        action.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Constructor_WithNullSellerId_ShouldThrowArgumentNullException()
    {
        // Act
        var action = () => new ProductDetailsRequestedEvent(_productId, null!, "user123", 
                                                           ProductDetailType.Images, "api", ProductRequestContext.Empty);

        // Assert
        action.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void ToString_ShouldReturnFormattedString()
    {
        // Arrange
        var userIdentifier = "user123";
        var detailType = ProductDetailType.Images;
        var eventObj = new ProductDetailsRequestedEvent(_productId, _sellerId, userIdentifier, detailType, "api", ProductRequestContext.Empty);

        // Act
        var result = eventObj.ToString();

        // Assert
        result.Should().Contain(_productId.Value);
        result.Should().Contain(userIdentifier);
        result.Should().Contain("Images");
        result.Should().Contain("details").And.Contain("requested");
    }
}

public class ProductViewContextTests
{
    [Fact]
    public void Constructor_WithAllParameters_ShouldCreateContext()
    {
        // Arrange
        var userAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64)";
        var referrerUrl = "https://google.com";
        var searchTerm = "iPhone";
        var category = "Electronics";
        var device = "desktop";
        var country = "US";

        // Act
        var context = new ProductViewContext(userAgent, referrerUrl, searchTerm, category, device, country);

        // Assert
        context.UserAgent.Should().Be(userAgent);
        context.ReferrerUrl.Should().Be(referrerUrl);
        context.SearchTerm.Should().Be(searchTerm);
        context.Category.Should().Be(category);
        context.Device.Should().Be(device);
        context.Country.Should().Be(country);
    }

    [Fact]
    public void Empty_ShouldReturnContextWithNullValues()
    {
        // Act
        var context = ProductViewContext.Empty;

        // Assert
        context.UserAgent.Should().BeNull();
        context.ReferrerUrl.Should().BeNull();
        context.SearchTerm.Should().BeNull();
        context.Category.Should().BeNull();
        context.Device.Should().BeNull();
        context.Country.Should().BeNull();
    }

    [Theory]
    [InlineData("iPhone", true)]
    [InlineData("smartphone", true)]
    [InlineData("", false)]
    [InlineData(null, false)]
    [InlineData("   ", false)]
    public void IsFromSearch_ShouldReturnCorrectValue(string? searchTerm, bool expected)
    {
        // Arrange
        var context = new ProductViewContext(searchTerm: searchTerm);

        // Act & Assert
        context.IsFromSearch.Should().Be(expected);
    }

    [Theory]
    [InlineData("Electronics", true)]
    [InlineData("Phones", true)]
    [InlineData("", false)]
    [InlineData(null, false)]
    [InlineData("   ", false)]
    public void IsFromCategory_ShouldReturnCorrectValue(string? category, bool expected)
    {
        // Arrange
        var context = new ProductViewContext(category: category);

        // Act & Assert
        context.IsFromCategory.Should().Be(expected);
    }

    [Theory]
    [InlineData("mobile", true)]
    [InlineData("Mobile", true)]
    [InlineData("MOBILE", true)]
    [InlineData("desktop", false)]
    [InlineData("tablet", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsMobile_ShouldReturnCorrectValue(string? device, bool expected)
    {
        // Arrange
        var context = new ProductViewContext(device: device);

        // Act & Assert
        context.IsMobile.Should().Be(expected);
    }
}

public class ProductRequestContextTests
{
    [Fact]
    public void Empty_ShouldReturnContextWithDefaultValues()
    {
        // Act
        var context = ProductRequestContext.Empty;

        // Assert
        context.Should().NotBeNull();
        // Add more specific assertions based on ProductRequestContext implementation
    }
}
