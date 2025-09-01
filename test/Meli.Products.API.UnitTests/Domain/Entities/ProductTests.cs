using FluentAssertions;
using Meli.Products.Domain.Entities;
using Meli.Products.Domain.ValueObjects;
using Meli.Products.Domain.Enums;
using Meli.Products.Domain.Events;

namespace Meli.Products.API.UnitTests.Domain.Entities;

public class ProductTests
{
    private readonly SellerId _validSellerId = SellerId.From("123456789");
    private readonly Money _validPrice = Money.Create(100m, "USD");

    [Fact]
    public void Create_WithValidParameters_ShouldCreateProduct()
    {
        // Arrange
        var title = "iPhone 15 Pro Max";
        var description = "Latest iPhone with advanced features";
        var categoryId = "MLB1055";
        var categoryName = "Celulares y Smartphones";

        // Act
        var product = Product.Create(title, description, _validPrice, ProductCondition.New, 
                                   _validSellerId, categoryId, categoryName);

        // Assert
        product.Should().NotBeNull();
        product.Id.Should().NotBeNull();
        product.Title.Should().Be(title);
        product.Description.Should().Be(description);
        product.Price.Should().Be(_validPrice);
        product.Condition.Should().Be(ProductCondition.New);
        product.Status.Should().Be(ProductStatus.Active);
        product.SellerId.Should().Be(_validSellerId);
        product.CategoryId.Should().Be(categoryId);
        product.CategoryName.Should().Be(categoryName);
        product.ListingType.Should().Be(ListingType.FreeMarket);
        product.AvailableQuantity.Should().Be(1);
        product.SoldQuantity.Should().Be(0);
        product.ViewCount.Should().Be(0);
        product.Rating.Should().Be(Rating.Empty);
        product.CreatedAt.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
        product.LastModified.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidTitle_ShouldThrowArgumentException(string? invalidTitle)
    {
        // Act
        var action = () => Product.Create(invalidTitle!, "Description", _validPrice, 
                                        ProductCondition.New, _validSellerId, "CAT1", "Category");

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("Title cannot be null or empty*");
    }

    [Fact]
    public void Create_WithTitleTooLong_ShouldThrowArgumentException()
    {
        // Arrange
        var longTitle = new string('A', 201); // 201 characters

        // Act
        var action = () => Product.Create(longTitle, "Description", _validPrice, 
                                        ProductCondition.New, _validSellerId, "CAT1", "Category");

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("Title cannot exceed 200 characters*");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidDescription_ShouldThrowArgumentException(string? invalidDescription)
    {
        // Act
        var action = () => Product.Create("Title", invalidDescription!, _validPrice, 
                                        ProductCondition.New, _validSellerId, "CAT1", "Category");

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("Description cannot be null or empty*");
    }

    [Fact]
    public void Create_WithDescriptionTooLong_ShouldThrowArgumentException()
    {
        // Arrange
        var longDescription = new string('A', 50001); // 50001 characters

        // Act
        var action = () => Product.Create("Title", longDescription, _validPrice, 
                                        ProductCondition.New, _validSellerId, "CAT1", "Category");

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("Description cannot exceed 50000 characters*");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidCategoryId_ShouldThrowArgumentException(string? invalidCategoryId)
    {
        // Act
        var action = () => Product.Create("Title", "Description", _validPrice, 
                                        ProductCondition.New, _validSellerId, invalidCategoryId!, "Category");

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("Category ID cannot be null or empty*");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidCategoryName_ShouldThrowArgumentException(string? invalidCategoryName)
    {
        // Act
        var action = () => Product.Create("Title", "Description", _validPrice, 
                                        ProductCondition.New, _validSellerId, "CAT1", invalidCategoryName!);

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("Category name cannot be null or empty*");
    }

    [Fact]
    public void Create_ShouldTrimWhitespaceFromStrings()
    {
        // Arrange
        var title = "  iPhone 15  ";
        var description = "  Great phone  ";
        var categoryId = "  MLB1055  ";
        var categoryName = "  Smartphones  ";

        // Act
        var product = Product.Create(title, description, _validPrice, ProductCondition.New, 
                                   _validSellerId, categoryId, categoryName);

        // Assert
        product.Title.Should().Be("iPhone 15");
        product.Description.Should().Be("Great phone");
        product.CategoryId.Should().Be("MLB1055");
        product.CategoryName.Should().Be("Smartphones");
    }

    [Fact]
    public void RecordView_ShouldIncrementViewCountAndRaiseDomainEvent()
    {
        // Arrange
        var product = CreateValidProduct();
        var initialViewCount = product.ViewCount;
        var userIdentifier = "user123";
        var viewSource = "search";

        // Act
        product.RecordView(userIdentifier, viewSource);

        // Assert
        product.ViewCount.Should().Be(initialViewCount + 1);
        product.LastModified.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
        product.DomainEvents.Should().HaveCount(1);
        
        var domainEvent = product.DomainEvents.First();
        domainEvent.Should().BeOfType<ProductViewedEvent>();
        
        var viewEvent = (ProductViewedEvent)domainEvent;
        viewEvent.ProductId.Should().Be(product.Id);
        viewEvent.SellerId.Should().Be(product.SellerId);
        viewEvent.UserIdentifier.Should().Be(userIdentifier);
        viewEvent.ViewSource.Should().Be(viewSource);
    }

    [Fact]
    public void RecordView_WithMultipleCalls_ShouldIncrementCorrectly()
    {
        // Arrange
        var product = CreateValidProduct();

        // Act
        product.RecordView();
        product.RecordView();
        product.RecordView();

        // Assert
        product.ViewCount.Should().Be(3);
        product.DomainEvents.Should().HaveCount(3);
    }

    [Fact]
    public void RecordDetailsRequest_ShouldRaiseDomainEvent()
    {
        // Arrange
        var product = CreateValidProduct();
        var userIdentifier = "user123";
        var detailType = ProductDetailType.Images;
        var requestSource = "mobile";

        // Act
        product.RecordDetailsRequest(detailType, userIdentifier, requestSource);

        // Assert
        product.DomainEvents.Should().HaveCount(1);
        
        var domainEvent = product.DomainEvents.First();
        domainEvent.Should().BeOfType<ProductDetailsRequestedEvent>();
        
        var detailsEvent = (ProductDetailsRequestedEvent)domainEvent;
        detailsEvent.ProductId.Should().Be(product.Id);
        detailsEvent.SellerId.Should().Be(product.SellerId);
        detailsEvent.UserIdentifier.Should().Be(userIdentifier);
        detailsEvent.DetailType.Should().Be(detailType);
        detailsEvent.RequestSource.Should().Be(requestSource);
    }

    [Fact]
    public void UpdatePrice_WithValidPrice_ShouldUpdatePrice()
    {
        // Arrange
        var product = CreateValidProduct();
        var newPrice = Money.Create(150m, "USD");
        var originalPrice = Money.Create(200m, "USD");

        // Act
        product.UpdatePrice(newPrice, originalPrice);

        // Assert
        product.Price.Should().Be(newPrice);
        product.OriginalPrice.Should().Be(originalPrice);
        product.HasDiscount.Should().BeTrue();
        product.DiscountPercentage.Should().Be(25m); // (200-150)/200 * 100 = 25%
        product.LastModified.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void UpdatePrice_WithNullPrice_ShouldThrowArgumentNullException()
    {
        // Arrange
        var product = CreateValidProduct();

        // Act
        var action = () => product.UpdatePrice(null!);

        // Assert
        action.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void UpdatePrice_WithDifferentCurrency_ShouldThrowArgumentException()
    {
        // Arrange
        var product = CreateValidProduct(); // USD price
        var newPrice = Money.Create(150m, "ARS");

        // Act
        var action = () => product.UpdatePrice(newPrice);

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("Currency must match current price currency*");
    }

    [Fact]
    public void UpdateQuantity_WithValidQuantity_ShouldUpdateQuantity()
    {
        // Arrange
        var product = CreateValidProduct();
        var newQuantity = 5;

        // Act
        product.UpdateQuantity(newQuantity);

        // Assert
        product.AvailableQuantity.Should().Be(newQuantity);
        product.Status.Should().Be(ProductStatus.Active);
        product.IsAvailable.Should().BeTrue();
        product.LastModified.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void UpdateQuantity_WithZeroQuantity_ShouldUpdateStatusToOutOfStock()
    {
        // Arrange
        var product = CreateValidProduct();

        // Act
        product.UpdateQuantity(0);

        // Assert
        product.AvailableQuantity.Should().Be(0);
        product.Status.Should().Be(ProductStatus.OutOfStock);
        product.IsAvailable.Should().BeFalse();
    }

    [Fact]
    public void UpdateQuantity_FromOutOfStockToAvailable_ShouldUpdateStatusToActive()
    {
        // Arrange
        var product = CreateValidProduct();
        product.UpdateQuantity(0); // Set to out of stock first

        // Act
        product.UpdateQuantity(5);

        // Assert
        product.AvailableQuantity.Should().Be(5);
        product.Status.Should().Be(ProductStatus.Active);
        product.IsAvailable.Should().BeTrue();
    }

    [Fact]
    public void UpdateQuantity_WithNegativeQuantity_ShouldThrowArgumentException()
    {
        // Arrange
        var product = CreateValidProduct();

        // Act
        var action = () => product.UpdateQuantity(-1);

        // Assert
        action.Should().Throw<ArgumentException>()
            .WithMessage("Quantity cannot be negative*");
    }

    [Fact]
    public void UpdateRating_WithValidRating_ShouldUpdateRating()
    {
        // Arrange
        var product = CreateValidProduct();
        var newRating = Rating.FromReviews(new[] { 5, 4, 5, 3, 4 });

        // Act
        product.UpdateRating(newRating);

        // Assert
        product.Rating.Should().Be(newRating);
        product.LastModified.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void UpdateRating_WithNullRating_ShouldThrowArgumentNullException()
    {
        // Arrange
        var product = CreateValidProduct();

        // Act
        var action = () => product.UpdateRating(null!);

        // Assert
        action.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void SetBrandAndModel_ShouldUpdateBrandAndModel()
    {
        // Arrange
        var product = CreateValidProduct();
        var brand = "Apple";
        var model = "iPhone 15 Pro";

        // Act
        product.SetBrandAndModel(brand, model);

        // Assert
        product.Brand.Should().Be(brand);
        product.Model.Should().Be(model);
        product.LastModified.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void AddImage_WithValidImage_ShouldAddImage()
    {
        // Arrange
        var product = CreateValidProduct();
        var url = "https://example.com/image.jpg";
        var alt = "Product image";

        // Act
        product.AddImage(url, alt, isPrimary: true);

        // Assert
        product.Images.Should().HaveCount(1);
        product.HasImages.Should().BeTrue();
        
        var image = product.Images.First();
        image.Url.Should().Be(url);
        image.Alt.Should().Be(alt);
        image.IsPrimary.Should().BeTrue();
        
        product.PrimaryImage.Should().Be(image);
    }

    [Fact]
    public void AddImage_MoreThan10Images_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var product = CreateValidProduct();
        
        // Add 10 images first
        for (int i = 0; i < 10; i++)
        {
            product.AddImage($"https://example.com/image{i}.jpg", $"Image {i}");
        }

        // Act
        var action = () => product.AddImage("https://example.com/image11.jpg", "Image 11");

        // Assert
        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot add more than 10 images*");
    }

    [Fact]
    public void AddAttribute_WithNewAttribute_ShouldAddAttribute()
    {
        // Arrange
        var product = CreateValidProduct();
        var name = "Color";
        var value = "Red";

        // Act
        product.AddAttribute(name, value, isHighlight: true);

        // Assert
        product.Attributes.Should().HaveCount(1);
        
        var attribute = product.Attributes.First();
        attribute.Name.Should().Be(name);
        attribute.Value.Should().Be(value);
        attribute.IsHighlight.Should().BeTrue();
    }

    [Fact]
    public void AddAttribute_WithDuplicateName_ShouldUpdateExistingAttribute()
    {
        // Arrange
        var product = CreateValidProduct();
        var name = "Color";
        
        product.AddAttribute(name, "Red");

        // Act
        product.AddAttribute(name, "Blue", isHighlight: true);

        // Assert
        product.Attributes.Should().HaveCount(1);
        
        var attribute = product.Attributes.First();
        attribute.Name.Should().Be(name);
        attribute.Value.Should().Be("Blue");
        attribute.IsHighlight.Should().BeTrue();
    }

    [Theory]
    [InlineData(false, 1000, 4.0, true)]
    [InlineData(true, 1500, 4.5, true)]
    [InlineData(false, 500, 4.0, false)]
    [InlineData(false, 1000, 3.9, false)]
    public void IsPopular_ShouldReturnCorrectValue(bool expectedResult, int viewCount, decimal ratingAverage, bool setupRating)
    {
        // Arrange
        var product = CreateValidProduct();
        
        // Set view count manually by calling RecordView
        for (int i = 0; i < viewCount; i++)
        {
            product.RecordView();
        }
        
        if (setupRating)
        {
            var rating = Rating.Create(ratingAverage, 10, new RatingDistribution(5, 3, 2, 0, 0));
            product.UpdateRating(rating);
        }

        // Act
        var result = product.IsPopular();

        // Assert
        result.Should().Be(expectedResult);
    }

    [Fact]
    public void IsOnSale_WithSignificantDiscount_ShouldReturnTrue()
    {
        // Arrange
        var product = CreateValidProduct();
        var salePrice = Money.Create(80m, "USD");
        var originalPrice = Money.Create(100m, "USD");

        // Act
        product.UpdatePrice(salePrice, originalPrice);

        // Assert
        product.IsOnSale().Should().BeTrue();
        product.HasDiscount.Should().BeTrue();
        product.DiscountPercentage.Should().Be(20m);
    }

    [Fact]
    public void IsOnSale_WithSmallDiscount_ShouldReturnFalse()
    {
        // Arrange
        var product = CreateValidProduct();
        var salePrice = Money.Create(90m, "USD");
        var originalPrice = Money.Create(100m, "USD");

        // Act
        product.UpdatePrice(salePrice, originalPrice);

        // Assert
        product.IsOnSale().Should().BeFalse();
        product.HasDiscount.Should().BeTrue();
        product.DiscountPercentage.Should().Be(10m);
    }

    [Fact]
    public void MatchesSearchCriteria_WithMatchingTitle_ShouldReturnTrue()
    {
        // Arrange
        var product = CreateValidProduct("iPhone 15 Pro Max");

        // Act
        var result = product.MatchesSearchCriteria("iPhone");

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void MatchesSearchCriteria_WithMatchingBrand_ShouldReturnTrue()
    {
        // Arrange
        var product = CreateValidProduct();
        product.SetBrandAndModel("Apple", "iPhone 15");

        // Act
        var result = product.MatchesSearchCriteria("apple");

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void MatchesSearchCriteria_WithEmptySearchTerm_ShouldReturnTrue()
    {
        // Arrange
        var product = CreateValidProduct();

        // Act
        var result = product.MatchesSearchCriteria("");

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void GetSummary_ShouldReturnValidSummary()
    {
        // Arrange
        var product = CreateValidProduct();
        product.AddImage("https://example.com/image.jpg", "Product image", isPrimary: true);

        // Act
        var summary = product.GetSummary();

        // Assert
        summary.Should().NotBeNull();
        summary.Id.Should().Be(product.Id);
        summary.Title.Should().Be(product.Title);
        summary.Price.Should().Be(product.Price);
        summary.Condition.Should().Be(product.Condition);
        summary.Rating.Should().Be(product.Rating);
        summary.IsAvailable.Should().Be(product.IsAvailable);
    }

    [Fact]
    public void ClearDomainEvents_ShouldRemoveAllEvents()
    {
        // Arrange
        var product = CreateValidProduct();
        product.RecordView();
        product.RecordDetailsRequest(ProductDetailType.Images);

        // Act
        product.ClearDomainEvents();

        // Assert
        product.DomainEvents.Should().BeEmpty();
        product.HasDomainEvents.Should().BeFalse();
    }

    private Product CreateValidProduct(string title = "Test Product")
    {
        return Product.Create(
            title,
            "Test Description",
            _validPrice,
            ProductCondition.New,
            _validSellerId,
            "CAT1",
            "Test Category"
        );
    }
}
