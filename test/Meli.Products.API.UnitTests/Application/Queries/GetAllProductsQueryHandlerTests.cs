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

public class GetAllProductsQueryHandlerTests
{
    private readonly Mock<IProductRepository> _mockProductRepository;
    private readonly Mock<ISellerRepository> _mockSellerRepository;
    private readonly Mock<IMapper> _mockMapper;
    private readonly GetAllProductsQueryHandler _handler;

    public GetAllProductsQueryHandlerTests()
    {
        _mockProductRepository = new Mock<IProductRepository>();
        _mockSellerRepository = new Mock<ISellerRepository>();
        _mockMapper = new Mock<IMapper>();
        _handler = new GetAllProductsQueryHandler(_mockProductRepository.Object, _mockSellerRepository.Object, _mockMapper.Object);
    }

    [Fact]
    public async Task Handle_WithNoFilters_ShouldReturnAllProductsPaged()
    {
        // Arrange
        var query = new GetAllProductsQuery(PageNumber: 1, PageSize: 2);
        var products = CreateTestProducts();
        
        var expectedDtos = new List<ProductSummaryDto>
        {
            new() { Id = "MLB123456789", Title = "iPhone 15 Pro", Seller = new SellerSummaryDto { Id = "123456789", Nickname = "TechStore" } },
            new() { Id = "MLB123456790", Title = "Samsung Galaxy S24", Seller = new SellerSummaryDto { Id = "987654321", Nickname = "ElectroShop" } }
        };

        _mockProductRepository
            .Setup(x => x.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        _mockMapper
            .Setup(x => x.Map<List<ProductSummaryDto>>(It.IsAny<IEnumerable<Product>>()))
            .Returns(expectedDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.TotalItems.Should().Be(3); // Total products
        result.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(2);
        result.TotalPages.Should().Be(2); // 3 items / 2 per page = 2 pages

        _mockProductRepository.Verify(x => x.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithCategoryFilter_ShouldReturnFilteredProducts()
    {
        // Arrange
        var query = new GetAllProductsQuery(CategoryId: "CAT1");
        var products = CreateTestProducts();
        
        // Only products with CAT1 should be returned
        var expectedDtos = new List<ProductSummaryDto>
        {
            new() { Id = "MLB123456789", Title = "iPhone 15 Pro", Seller = new SellerSummaryDto { Id = "123456789", Nickname = "TechStore" } },
            new() { Id = "MLB123456790", Title = "Samsung Galaxy S24", Seller = new SellerSummaryDto { Id = "987654321", Nickname = "ElectroShop" } }
        };

        _mockProductRepository
            .Setup(x => x.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        _mockMapper
            .Setup(x => x.Map<List<ProductSummaryDto>>(It.IsAny<IEnumerable<Product>>()))
            .Returns(expectedDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.TotalItems.Should().Be(2); // Only filtered products

        _mockProductRepository.Verify(x => x.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithSellerFilter_ShouldReturnFilteredProducts()
    {
        // Arrange
        var sellerId = "123456789";
        var query = new GetAllProductsQuery(SellerId: sellerId);
        var products = CreateTestProducts();
        
        var expectedDtos = new List<ProductSummaryDto>
        {
            new() { Id = "MLB123456789", Title = "iPhone 15 Pro", Seller = new SellerSummaryDto { Id = "123456789", Nickname = "TechStore" } },
            new() { Id = "MLB123456791", Title = "MacBook Pro", Seller = new SellerSummaryDto { Id = "123456789", Nickname = "TechStore" } }
        };

        _mockProductRepository
            .Setup(x => x.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        _mockMapper
            .Setup(x => x.Map<List<ProductSummaryDto>>(It.IsAny<IEnumerable<Product>>()))
            .Returns(expectedDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.TotalItems.Should().Be(2); // Only products from the specified seller

        _mockProductRepository.Verify(x => x.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithBothFilters_ShouldReturnFilteredProducts()
    {
        // Arrange
        var query = new GetAllProductsQuery(CategoryId: "CAT1", SellerId: "123456789");
        var products = CreateTestProducts();
        
        var expectedDtos = new List<ProductSummaryDto>
        {
            new() { Id = "MLB123456789", Title = "iPhone 15 Pro", Seller = new SellerSummaryDto { Id = "123456789", Nickname = "TechStore" } }
        };

        _mockProductRepository
            .Setup(x => x.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        _mockMapper
            .Setup(x => x.Map<List<ProductSummaryDto>>(It.IsAny<IEnumerable<Product>>()))
            .Returns(expectedDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(1);
        result.TotalItems.Should().Be(1); // Only one product matches both filters

        _mockProductRepository.Verify(x => x.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithPagination_ShouldReturnCorrectPage()
    {
        // Arrange
        var query = new GetAllProductsQuery(PageNumber: 2, PageSize: 1);
        var products = CreateTestProducts();
        
        var expectedDtos = new List<ProductSummaryDto>
        {
            new() { Id = "MLB123456790", Title = "Samsung Galaxy S24", Seller = new SellerSummaryDto { Id = "987654321", Nickname = "ElectroShop" } }
        };

        _mockProductRepository
            .Setup(x => x.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        _mockMapper
            .Setup(x => x.Map<List<ProductSummaryDto>>(It.IsAny<IEnumerable<Product>>()))
            .Returns(expectedDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(1);
        result.PageNumber.Should().Be(2);
        result.PageSize.Should().Be(1);
        result.TotalItems.Should().Be(3);
        result.TotalPages.Should().Be(3);

        _mockProductRepository.Verify(x => x.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithEmptyRepository_ShouldReturnEmptyResult()
    {
        // Arrange
        var query = new GetAllProductsQuery();
        var emptyProducts = new List<Product>();

        _mockProductRepository
            .Setup(x => x.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(emptyProducts);

        _mockMapper
            .Setup(x => x.Map<List<ProductSummaryDto>>(It.IsAny<IEnumerable<Product>>()))
            .Returns(new List<ProductSummaryDto>());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().BeEmpty();
        result.TotalItems.Should().Be(0);
        result.PageNumber.Should().Be(1);
        result.TotalPages.Should().Be(0);

        _mockProductRepository.Verify(x => x.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithNonExistentCategory_ShouldReturnEmptyResult()
    {
        // Arrange
        var query = new GetAllProductsQuery(CategoryId: "NON_EXISTENT");
        var products = CreateTestProducts();

        _mockProductRepository
            .Setup(x => x.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        _mockMapper
            .Setup(x => x.Map<List<ProductSummaryDto>>(It.IsAny<IEnumerable<Product>>()))
            .Returns(new List<ProductSummaryDto>());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().BeEmpty();
        result.TotalItems.Should().Be(0);

        _mockProductRepository.Verify(x => x.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("INVALID")]
    [InlineData("123")]
    public async Task Handle_WithInvalidSellerIdFormat_ShouldThrowArgumentException(string invalidSellerId)
    {
        // Arrange
        var query = new GetAllProductsQuery(SellerId: invalidSellerId);
        var products = CreateTestProducts();

        _mockProductRepository
            .Setup(x => x.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        // Act & Assert
        var action = async () => await _handler.Handle(query, CancellationToken.None);
        
        await action.Should().ThrowAsync<ArgumentException>();

        _mockProductRepository.Verify(x => x.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithEmptySellerIdFilter_ShouldNotApplyFilter()
    {
        // Arrange
        var query = new GetAllProductsQuery(SellerId: "");
        var products = CreateTestProducts();
        
        var expectedDtos = new List<ProductSummaryDto>
        {
            new() { Id = "MLB123456789", Title = "iPhone 15 Pro", Seller = new SellerSummaryDto { Id = "123456789", Nickname = "TechStore" } },
            new() { Id = "MLB123456790", Title = "Samsung Galaxy S24", Seller = new SellerSummaryDto { Id = "987654321", Nickname = "ElectroShop" } }
        };

        _mockProductRepository
            .Setup(x => x.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(products);

        _mockMapper
            .Setup(x => x.Map<List<ProductSummaryDto>>(It.IsAny<IEnumerable<Product>>()))
            .Returns(expectedDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        
        _mockProductRepository.Verify(x => x.GetAllAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    private static List<Product> CreateTestProducts()
    {
        var seller1 = SellerId.From("123456789");
        var seller2 = SellerId.From("987654321");

        return new List<Product>
        {
            Product.Create(
                "iPhone 15 Pro",
                "Latest iPhone",
                Money.Create(1000m, "USD"),
                ProductCondition.New,
                seller1,
                "CAT1",
                "Electronics"
            ),
            Product.Create(
                "Samsung Galaxy S24",
                "Latest Samsung",
                Money.Create(900m, "USD"),
                ProductCondition.New,
                seller2,
                "CAT1",
                "Electronics"
            ),
            Product.Create(
                "MacBook Pro",
                "Latest MacBook",
                Money.Create(2000m, "USD"),
                ProductCondition.New,
                seller1,
                "CAT2",
                "Computers"
            )
        };
    }
}
