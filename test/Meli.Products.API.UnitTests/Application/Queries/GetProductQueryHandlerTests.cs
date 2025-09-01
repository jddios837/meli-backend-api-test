using AutoMapper;
using FluentAssertions;
using Moq;
using Meli.Products.API.Features.Products.DTOs;
using Meli.Products.API.Features.Products.Queries;
using Meli.Products.Domain.Entities;
using Meli.Products.Domain.Interfaces;
using Meli.Products.Domain.ValueObjects;
using Meli.Products.Domain.Enums;

namespace Meli.Products.API.UnitTests.Application.Queries;

public class GetProductQueryHandlerTests
{
    private readonly Mock<IProductRepository> _mockProductRepository;
    private readonly Mock<ISellerRepository> _mockSellerRepository;
    private readonly Mock<IMapper> _mockMapper;
    private readonly GetProductQueryHandler _handler;

    public GetProductQueryHandlerTests()
    {
        _mockProductRepository = new Mock<IProductRepository>();
        _mockSellerRepository = new Mock<ISellerRepository>();
        _mockMapper = new Mock<IMapper>();
        _handler = new GetProductQueryHandler(_mockProductRepository.Object, _mockSellerRepository.Object, _mockMapper.Object);
    }

    [Fact]
    public async Task Handle_WithValidProductId_ShouldReturnProductDetailDto()
    {
        // Arrange
        var productId = ProductId.From("MLB123456789");
        var sellerId = SellerId.From("123456789");
        var query = new GetProductQuery("MLB123456789");

        var product = Product.Create(
            "iPhone 15 Pro",
            "Latest iPhone",
            Money.Create(1000m, "USD"),
            ProductCondition.New,
            sellerId,
            "CAT1",
            "Electronics"
        );

        var location = new SellerLocation("Argentina", "Buenos Aires", "CABA");
        var seller = Seller.Create("TechStore", true, location);

        var expectedProductDto = new ProductDetailDto
        {
            Id = "MLB123456789",
            Title = "iPhone 15 Pro",
            Price = 1000m,
            Currency = "USD"
        };

        var expectedSellerDto = new SellerDto
        {
            Id = "123456789",
            Nickname = "TechStore"
        };

        _mockProductRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<ProductId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        _mockSellerRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<SellerId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(seller);

        _mockMapper
            .Setup(x => x.Map<ProductDetailDto>(It.IsAny<Product>()))
            .Returns(expectedProductDto);

        _mockMapper
            .Setup(x => x.Map<SellerDto>(It.IsAny<Seller>()))
            .Returns(expectedSellerDto);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be("MLB123456789");
        result.Title.Should().Be("iPhone 15 Pro");
        result.Seller.Should().NotBeNull();
        result.Seller.Nickname.Should().Be("TechStore");

        // Verify that RecordView was called on the product
        product.ViewCount.Should().Be(1);
        product.DomainEvents.Should().HaveCount(1);

        _mockProductRepository.Verify(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()), Times.Once);
        _mockSellerRepository.Verify(x => x.GetByIdAsync(sellerId, It.IsAny<CancellationToken>()), Times.Once);
        _mockMapper.Verify(x => x.Map<ProductDetailDto>(product), Times.Once);
        _mockMapper.Verify(x => x.Map<SellerDto>(seller), Times.Once);
    }

    [Fact]
    public async Task Handle_WithNonExistentProductId_ShouldReturnNull()
    {
        // Arrange
        var query = new GetProductQuery("MLB999999999");

        _mockProductRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<ProductId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();

        _mockProductRepository.Verify(x => x.GetByIdAsync(It.IsAny<ProductId>(), It.IsAny<CancellationToken>()), Times.Once);
        _mockSellerRepository.Verify(x => x.GetByIdAsync(It.IsAny<SellerId>(), It.IsAny<CancellationToken>()), Times.Never);
        _mockMapper.Verify(x => x.Map<ProductDetailDto>(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WithValidProductButNonExistentSeller_ShouldReturnProductWithoutSeller()
    {
        // Arrange
        var productId = ProductId.From("MLB123456789");
        var sellerId = SellerId.From("123456789");
        var query = new GetProductQuery("MLB123456789");

        var product = Product.Create(
            "iPhone 15 Pro",
            "Latest iPhone",
            Money.Create(1000m, "USD"),
            ProductCondition.New,
            sellerId,
            "CAT1",
            "Electronics"
        );

        var expectedProductDto = new ProductDetailDto
        {
            Id = "MLB123456789",
            Title = "iPhone 15 Pro",
            Price = 1000m,
            Currency = "USD"
        };

        _mockProductRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<ProductId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        _mockSellerRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<SellerId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Seller?)null);

        _mockMapper
            .Setup(x => x.Map<ProductDetailDto>(It.IsAny<Product>()))
            .Returns(expectedProductDto);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be("MLB123456789");
        result.Title.Should().Be("iPhone 15 Pro");
        
        // Verify that RecordView was called
        product.ViewCount.Should().Be(1);

        _mockProductRepository.Verify(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()), Times.Once);
        _mockSellerRepository.Verify(x => x.GetByIdAsync(sellerId, It.IsAny<CancellationToken>()), Times.Once);
        _mockMapper.Verify(x => x.Map<ProductDetailDto>(product), Times.Once);
        _mockMapper.Verify(x => x.Map<SellerDto>(It.IsAny<Seller>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldRecordProductView()
    {
        // Arrange
        var productId = ProductId.From("MLB123456789");
        var sellerId = SellerId.From("123456789");
        var query = new GetProductQuery("MLB123456789");

        var product = Product.Create(
            "iPhone 15 Pro",
            "Latest iPhone",
            Money.Create(1000m, "USD"),
            ProductCondition.New,
            sellerId,
            "CAT1",
            "Electronics"
        );

        var initialViewCount = product.ViewCount;

        _mockProductRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<ProductId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        _mockMapper
            .Setup(x => x.Map<ProductDetailDto>(It.IsAny<Product>()))
            .Returns(new ProductDetailDto());

        // Act
        await _handler.Handle(query, CancellationToken.None);

        // Assert
        product.ViewCount.Should().Be(initialViewCount + 1);
        product.DomainEvents.Should().HaveCount(1);
        product.DomainEvents.First().Should().BeOfType<Meli.Products.Domain.Events.ProductViewedEvent>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("INVALID")]
    [InlineData("123")]
    public async Task Handle_WithInvalidProductIdFormat_ShouldThrowArgumentException(string invalidProductId)
    {
        // Arrange
        var query = new GetProductQuery(invalidProductId);

        // Act & Assert
        var action = async () => await _handler.Handle(query, CancellationToken.None);
        
        await action.Should().ThrowAsync<ArgumentException>();

        _mockProductRepository.Verify(x => x.GetByIdAsync(It.IsAny<ProductId>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
