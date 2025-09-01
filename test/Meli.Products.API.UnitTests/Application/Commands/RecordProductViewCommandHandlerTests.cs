using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Meli.Products.API.Features.Products.Commands;
using Meli.Products.Domain.Entities;
using Meli.Products.Domain.Interfaces;
using Meli.Products.Domain.ValueObjects;
using Meli.Products.Domain.Enums;

namespace Meli.Products.API.UnitTests.Application.Commands;

public class RecordProductViewCommandHandlerTests
{
    private readonly Mock<IProductRepository> _mockProductRepository;
    private readonly Mock<ILogger<RecordProductViewCommandHandler>> _mockLogger;
    private readonly RecordProductViewCommandHandler _handler;

    public RecordProductViewCommandHandlerTests()
    {
        _mockProductRepository = new Mock<IProductRepository>();
        _mockLogger = new Mock<ILogger<RecordProductViewCommandHandler>>();
        _handler = new RecordProductViewCommandHandler(_mockProductRepository.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task Handle_WithValidProductId_ShouldReturnTrueAndRecordView()
    {
        // Arrange
        var productId = ProductId.From("MLB123456789");
        var sellerId = SellerId.From("123456789");
        var command = new RecordProductViewCommand("MLB123456789", "Mozilla/5.0");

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

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeTrue();
        product.ViewCount.Should().Be(initialViewCount + 1);
        product.DomainEvents.Should().HaveCount(1);
        product.DomainEvents.First().Should().BeOfType<Meli.Products.Domain.Events.ProductViewedEvent>();

        _mockProductRepository.Verify(x => x.GetByIdAsync(productId, It.IsAny<CancellationToken>()), Times.Once);
        
        // Verify logging
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Product view recorded")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WithNonExistentProductId_ShouldReturnFalseAndLogWarning()
    {
        // Arrange
        var command = new RecordProductViewCommand("MLB999999999", "Mozilla/5.0");

        _mockProductRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<ProductId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeFalse();

        _mockProductRepository.Verify(x => x.GetByIdAsync(It.IsAny<ProductId>(), It.IsAny<CancellationToken>()), Times.Once);
        
        // Verify warning log
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Attempted to record view for non-existent product")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WithNullUserAgent_ShouldStillRecordView()
    {
        // Arrange
        var productId = ProductId.From("MLB123456789");
        var sellerId = SellerId.From("123456789");
        var command = new RecordProductViewCommand("MLB123456789", null);

        var product = Product.Create(
            "iPhone 15 Pro",
            "Latest iPhone",
            Money.Create(1000m, "USD"),
            ProductCondition.New,
            sellerId,
            "CAT1",
            "Electronics"
        );

        _mockProductRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<ProductId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeTrue();
        product.ViewCount.Should().Be(1);

        // Verify logging with "Unknown" user agent
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Unknown")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WhenRepositoryThrowsException_ShouldReturnFalseAndLogError()
    {
        // Arrange
        var command = new RecordProductViewCommand("MLB123456789", "Mozilla/5.0");
        var exception = new InvalidOperationException("Database connection failed");

        _mockProductRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<ProductId>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(exception);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeFalse();

        _mockProductRepository.Verify(x => x.GetByIdAsync(It.IsAny<ProductId>(), It.IsAny<CancellationToken>()), Times.Once);
        
        // Verify error log
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Error recording product view")),
                exception,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Theory]
    [InlineData("")]
    [InlineData("INVALID")]
    [InlineData("123")]
    public async Task Handle_WithInvalidProductIdFormat_ShouldReturnFalseAndLogError(string invalidProductId)
    {
        // Arrange
        var command = new RecordProductViewCommand(invalidProductId, "Mozilla/5.0");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeFalse();

        _mockProductRepository.Verify(x => x.GetByIdAsync(It.IsAny<ProductId>(), It.IsAny<CancellationToken>()), Times.Never);
        
        // Verify error log
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Error recording product view")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldGenerateCorrectDomainEvent()
    {
        // Arrange
        var productId = ProductId.From("MLB123456789");
        var sellerId = SellerId.From("123456789");
        var command = new RecordProductViewCommand("MLB123456789", "Chrome/91.0");

        var product = Product.Create(
            "iPhone 15 Pro",
            "Latest iPhone",
            Money.Create(1000m, "USD"),
            ProductCondition.New,
            sellerId,
            "CAT1",
            "Electronics"
        );

        _mockProductRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<ProductId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeTrue();
        
        var domainEvent = product.DomainEvents.First() as Meli.Products.Domain.Events.ProductViewedEvent;
        domainEvent.Should().NotBeNull();
        domainEvent!.ProductId.Should().Be(product.Id);
        domainEvent.SellerId.Should().Be(sellerId);
        domainEvent.ViewSource.Should().Be("direct"); // Default value
        domainEvent.OccurredOn.Should().BeCloseTo(DateTimeOffset.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task Handle_MultipleViews_ShouldIncrementViewCountCorrectly()
    {
        // Arrange
        var productId = ProductId.From("MLB123456789");
        var sellerId = SellerId.From("123456789");
        var command = new RecordProductViewCommand("MLB123456789", "Mozilla/5.0");

        var product = Product.Create(
            "iPhone 15 Pro",
            "Latest iPhone",
            Money.Create(1000m, "USD"),
            ProductCondition.New,
            sellerId,
            "CAT1",
            "Electronics"
        );

        // Simulate existing views
        product.RecordView();
        product.RecordView();
        var initialViewCount = product.ViewCount; // Should be 2

        _mockProductRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<ProductId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeTrue();
        product.ViewCount.Should().Be(initialViewCount + 1);
        product.DomainEvents.Should().HaveCount(3); // 2 existing + 1 new
    }
}
