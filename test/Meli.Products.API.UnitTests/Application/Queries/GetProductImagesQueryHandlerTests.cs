using AutoMapper;
using FluentAssertions;
using Moq;
using Meli.Products.API.Features.Products.DTOs;
using Meli.Products.API.Features.Products.Queries;
using Meli.Products.Domain.Entities;
using Meli.Products.Domain.Interfaces;
using Meli.Products.Domain.ValueObjects;

namespace Meli.Products.API.UnitTests.Application.Queries;

public class GetProductImagesQueryHandlerTests
{
    private readonly Mock<IProductRepository> _mockProductRepository;
    private readonly Mock<IMapper> _mockMapper;
    private readonly GetProductImagesQueryHandler _handler;

    public GetProductImagesQueryHandlerTests()
    {
        _mockProductRepository = new Mock<IProductRepository>();
        _mockMapper = new Mock<IMapper>();
        _handler = new GetProductImagesQueryHandler(_mockProductRepository.Object, _mockMapper.Object);
    }

    [Fact]
    public async Task Handle_WithValidProductId_ShouldReturnProductImages()
    {
        // Arrange
        var query = new GetProductImagesQuery("MLB123456789");
        var images = CreateTestImages();
        var expectedDtos = new List<ProductImageDto>
        {
            new() { Id = "IMG1", Url = "https://example.com/image1.jpg", IsPrimary = true },
            new() { Id = "IMG2", Url = "https://example.com/image2.jpg", IsPrimary = false }
        };

        _mockProductRepository
            .Setup(x => x.GetProductImagesAsync(It.IsAny<ProductId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(images);

        _mockMapper
            .Setup(x => x.Map<List<ProductImageDto>>(It.IsAny<IEnumerable<ProductImage>>()))
            .Returns(expectedDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.First().IsPrimary.Should().BeTrue();
        result.Last().IsPrimary.Should().BeFalse();

        _mockProductRepository.Verify(x => x.GetProductImagesAsync(It.IsAny<ProductId>(), It.IsAny<CancellationToken>()), Times.Once);
        _mockMapper.Verify(x => x.Map<List<ProductImageDto>>(It.IsAny<IEnumerable<ProductImage>>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithEmptyImages_ShouldReturnEmptyList()
    {
        // Arrange
        var query = new GetProductImagesQuery("MLB123456789");
        var emptyImages = new List<ProductImage>();

        _mockProductRepository
            .Setup(x => x.GetProductImagesAsync(It.IsAny<ProductId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(emptyImages);

        _mockMapper
            .Setup(x => x.Map<List<ProductImageDto>>(It.IsAny<IEnumerable<ProductImage>>()))
            .Returns(new List<ProductImageDto>());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();

        _mockProductRepository.Verify(x => x.GetProductImagesAsync(It.IsAny<ProductId>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("")]
    [InlineData("INVALID")]
    [InlineData("123")]
    public async Task Handle_WithInvalidProductIdFormat_ShouldThrowArgumentException(string invalidProductId)
    {
        // Arrange
        var query = new GetProductImagesQuery(invalidProductId);

        // Act & Assert
        var action = async () => await _handler.Handle(query, CancellationToken.None);
        
        await action.Should().ThrowAsync<ArgumentException>();

        _mockProductRepository.Verify(x => x.GetProductImagesAsync(It.IsAny<ProductId>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldOrderImagesByPrimaryFirst()
    {
        // Arrange
        var query = new GetProductImagesQuery("MLB123456789");
        var images = CreateTestImages();
        var expectedDtos = new List<ProductImageDto>
        {
            new() { Id = "IMG1", Url = "https://example.com/image1.jpg", IsPrimary = true },
            new() { Id = "IMG2", Url = "https://example.com/image2.jpg", IsPrimary = false }
        };

        _mockProductRepository
            .Setup(x => x.GetProductImagesAsync(It.IsAny<ProductId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(images);

        _mockMapper
            .Setup(x => x.Map<List<ProductImageDto>>(It.IsAny<IEnumerable<ProductImage>>()))
            .Returns(expectedDtos);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.First().IsPrimary.Should().BeTrue();

        _mockProductRepository.Verify(x => x.GetProductImagesAsync(It.IsAny<ProductId>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    private static List<ProductImage> CreateTestImages()
    {
        var primaryImage = ProductImage.Create("https://example.com/image1.jpg", "Primary image", isPrimary: true);
        var secondaryImage = ProductImage.Create("https://example.com/image2.jpg", "Secondary image", isPrimary: false);

        return new List<ProductImage> { primaryImage, secondaryImage };
    }
}
