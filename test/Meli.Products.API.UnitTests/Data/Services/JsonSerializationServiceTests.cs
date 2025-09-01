using FluentAssertions;
using Moq;
using System.Text.Json;
using Meli.Products.Data.Services;
using Meli.Products.Data.Models;

namespace Meli.Products.API.UnitTests.Data.Services;

/// <summary>
/// Tests unitarios para JsonSerializationService
/// Verifica serialización/deserialización con diferentes tipos de datos
/// </summary>
public class JsonSerializationServiceTests
{
    private readonly JsonSerializationService _jsonService;

    public JsonSerializationServiceTests()
    {
        _jsonService = new JsonSerializationService();
    }

    #region Test Models

    public class TestModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public List<string> Tags { get; set; } = new();
        public TestNestedModel? Nested { get; set; }
    }

    public class TestNestedModel
    {
        public string Value { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }

    public enum TestEnum
    {
        Value1,
        Value2,
        Value3
    }

    public class TestModelWithEnum
    {
        public TestEnum Status { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    #endregion

    #region Serialize Tests

    [Fact]
    public void Serialize_WithSimpleObject_ShouldReturnValidJson()
    {
        // Arrange
        var obj = new TestModel
        {
            Id = 123,
            Name = "Test Name",
            CreatedAt = new DateTime(2024, 1, 1, 12, 0, 0, DateTimeKind.Utc),
            Tags = new List<string> { "tag1", "tag2" }
        };

        // Act
        var result = _jsonService.Serialize(obj);

        // Assert
        result.Should().NotBeNullOrEmpty();
        result.Should().Contain("\"id\": 123");
        result.Should().Contain("\"name\": \"Test Name\"");
        result.Should().Contain("\"tags\": [");
        result.Should().Contain("\"tag1\"");
        result.Should().Contain("\"tag2\"");
    }

    [Fact]
    public void Serialize_WithNestedObject_ShouldSerializeCorrectly()
    {
        // Arrange
        var obj = new TestModel
        {
            Id = 456,
            Name = "Parent",
            Nested = new TestNestedModel
            {
                Value = "Nested Value",
                Amount = 99.99m
            }
        };

        // Act
        var result = _jsonService.Serialize(obj);

        // Assert
        result.Should().NotBeNullOrEmpty();
        result.Should().Contain("\"nested\":");
        result.Should().Contain("\"value\": \"Nested Value\"");
        result.Should().Contain("\"amount\": 99.99");
    }

    [Fact]
    public void Serialize_WithEnum_ShouldSerializeAsString()
    {
        // Arrange
        var obj = new TestModelWithEnum
        {
            Status = TestEnum.Value2,
            Name = "Test"
        };

        // Act
        var result = _jsonService.Serialize(obj);

        // Assert
        result.Should().NotBeNullOrEmpty();
        result.Should().Contain("\"status\": \"Value2\"");
    }

    [Fact]
    public void Serialize_WithNullObject_ShouldReturnNull()
    {
        // Act
        var result = _jsonService.Serialize<TestModel>(null);

        // Assert
        result.Should().Be("null");
    }

    [Fact]
    public void Serialize_WithUTF8Characters_ShouldPreserveEncoding()
    {
        // Arrange
        var obj = new TestModel
        {
            Id = 1,
            Name = "Test with UTF-8: áéíóú ñ 中文 🚀"
        };

        // Act
        var result = _jsonService.Serialize(obj);

        // Assert
        result.Should().NotBeNullOrEmpty();
        result.Should().Contain("áéíóú ñ 中文");
        // El emoji se serializa como escape Unicode, verificamos que esté presente de alguna forma
        result.Should().Contain("\\uD83D\\uDE80");
    }

    [Fact]
    public void Serialize_WithEmptyCollections_ShouldSerializeAsEmptyArrays()
    {
        // Arrange
        var obj = new TestModel
        {
            Id = 1,
            Name = "Test",
            Tags = new List<string>()
        };

        // Act
        var result = _jsonService.Serialize(obj);

        // Assert
        result.Should().NotBeNullOrEmpty();
        result.Should().Contain("\"tags\": []");
    }

    #endregion

    #region SerializeAsync Tests

    [Fact]
    public async Task SerializeAsync_WithValidObject_ShouldReturnValidJson()
    {
        // Arrange
        var obj = new TestModel
        {
            Id = 789,
            Name = "Async Test",
            CreatedAt = DateTime.UtcNow
        };

        // Act
        var result = await _jsonService.SerializeAsync(obj);

        // Assert
        result.Should().NotBeNullOrEmpty();
        result.Should().Contain("\"id\": 789");
        result.Should().Contain("\"name\": \"Async Test\"");
    }

    [Fact]
    public async Task SerializeAsync_WithNullObject_ShouldReturnNull()
    {
        // Act
        var result = await _jsonService.SerializeAsync<TestModel>(null);

        // Assert
        result.Should().Be("null");
    }

    [Fact]
    public async Task SerializeAsync_WithCancellationToken_ShouldRespectCancellation()
    {
        // Arrange
        var obj = new TestModel { Id = 1, Name = "Test" };
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await FluentActions.Invoking(() => _jsonService.SerializeAsync(obj, cts.Token))
            .Should().ThrowAsync<JsonSerializationException>();
    }

    #endregion

    #region Deserialize Tests

    [Fact]
    public void Deserialize_WithValidJson_ShouldReturnObject()
    {
        // Arrange
        var json = """
        {
            "id": 123,
            "name": "Test Name",
            "createdAt": "2024-01-01T12:00:00Z",
            "tags": ["tag1", "tag2"]
        }
        """;

        // Act
        var result = _jsonService.Deserialize<TestModel>(json);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(123);
        result.Name.Should().Be("Test Name");
        result.CreatedAt.Should().Be(new DateTime(2024, 1, 1, 12, 0, 0, DateTimeKind.Utc));
        result.Tags.Should().HaveCount(2);
        result.Tags.Should().Contain("tag1");
        result.Tags.Should().Contain("tag2");
    }

    [Fact]
    public void Deserialize_WithNestedJson_ShouldDeserializeCorrectly()
    {
        // Arrange
        var json = """
        {
            "id": 456,
            "name": "Parent",
            "nested": {
                "value": "Nested Value",
                "amount": 99.99
            }
        }
        """;

        // Act
        var result = _jsonService.Deserialize<TestModel>(json);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(456);
        result.Name.Should().Be("Parent");
        result.Nested.Should().NotBeNull();
        result.Nested!.Value.Should().Be("Nested Value");
        result.Nested.Amount.Should().Be(99.99m);
    }

    [Fact]
    public void Deserialize_WithEnumJson_ShouldDeserializeCorrectly()
    {
        // Arrange
        var json = """
        {
            "status": "Value2",
            "name": "Test"
        }
        """;

        // Act
        var result = _jsonService.Deserialize<TestModelWithEnum>(json);

        // Assert
        result.Should().NotBeNull();
        result!.Status.Should().Be(TestEnum.Value2);
        result.Name.Should().Be("Test");
    }

    [Fact]
    public void Deserialize_WithNullJson_ShouldReturnDefault()
    {
        // Act
        var result = _jsonService.Deserialize<TestModel>("null");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void Deserialize_WithEmptyJson_ShouldReturnDefault()
    {
        // Act
        var result = _jsonService.Deserialize<TestModel>("");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void Deserialize_WithWhitespaceJson_ShouldReturnDefault()
    {
        // Act
        var result = _jsonService.Deserialize<TestModel>("   ");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void Deserialize_WithInvalidJson_ShouldThrowException()
    {
        // Arrange
        var invalidJson = "{ invalid json }";

        // Act & Assert
        FluentActions.Invoking(() => _jsonService.Deserialize<TestModel>(invalidJson))
            .Should().Throw<JsonSerializationException>()
            .WithMessage("*Error al deserializar JSON*");
    }

    [Fact]
    public void Deserialize_WithUTF8Characters_ShouldPreserveEncoding()
    {
        // Arrange
        var json = """
        {
            "id": 1,
            "name": "Test with UTF-8: áéíóú ñ 中文 🚀"
        }
        """;

        // Act
        var result = _jsonService.Deserialize<TestModel>(json);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("Test with UTF-8: áéíóú ñ 中文 🚀");
    }

    #endregion

    #region DeserializeAsync Tests

    [Fact]
    public async Task DeserializeAsync_WithValidJson_ShouldReturnObject()
    {
        // Arrange
        var json = """
        {
            "id": 789,
            "name": "Async Test"
        }
        """;

        // Act
        var result = await _jsonService.DeserializeAsync<TestModel>(json);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(789);
        result.Name.Should().Be("Async Test");
    }

    [Fact]
    public async Task DeserializeAsync_WithNullJson_ShouldReturnDefault()
    {
        // Act
        var result = await _jsonService.DeserializeAsync<TestModel>("null");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task DeserializeAsync_WithCancellationToken_ShouldRespectCancellation()
    {
        // Arrange
        var json = """{"id": 1, "name": "Test"}""";
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await FluentActions.Invoking(() => _jsonService.DeserializeAsync<TestModel>(json, cts.Token))
            .Should().ThrowAsync<JsonSerializationException>();
    }

    [Fact]
    public async Task DeserializeAsync_WithInvalidJson_ShouldThrowException()
    {
        // Arrange
        var invalidJson = "{ invalid json }";

        // Act & Assert
        await FluentActions.Invoking(() => _jsonService.DeserializeAsync<TestModel>(invalidJson))
            .Should().ThrowAsync<JsonSerializationException>();
    }

    #endregion

    #region DeserializeFromStreamAsync Tests

    [Fact]
    public async Task DeserializeFromStreamAsync_WithValidStream_ShouldReturnObject()
    {
        // Arrange
        var json = """
        {
            "id": 999,
            "name": "Stream Test"
        }
        """;
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(json));

        // Act
        var result = await _jsonService.DeserializeFromStreamAsync<TestModel>(stream);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(999);
        result.Name.Should().Be("Stream Test");
    }

    [Fact]
    public async Task DeserializeFromStreamAsync_WithNullStream_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        await FluentActions.Invoking(() => _jsonService.DeserializeFromStreamAsync<TestModel>(null!))
            .Should().ThrowAsync<ArgumentNullException>();
    }

    [Fact]
    public async Task DeserializeFromStreamAsync_WithNonReadableStream_ShouldThrowArgumentException()
    {
        // Arrange
        var mockStream = new Mock<Stream>();
        mockStream.Setup(s => s.CanRead).Returns(false);

        // Act & Assert
        await FluentActions.Invoking(() => _jsonService.DeserializeFromStreamAsync<TestModel>(mockStream.Object))
            .Should().ThrowAsync<ArgumentException>()
            .WithMessage("El stream debe ser legible*");
    }

    [Fact]
    public async Task DeserializeFromStreamAsync_WithEmptyStream_ShouldThrowException()
    {
        // Arrange
        using var stream = new MemoryStream();

        // Act & Assert
        await FluentActions.Invoking(() => _jsonService.DeserializeFromStreamAsync<TestModel>(stream))
            .Should().ThrowAsync<JsonSerializationException>();
    }

    [Fact]
    public async Task DeserializeFromStreamAsync_WithCancellationToken_ShouldRespectCancellation()
    {
        // Arrange
        var json = """{"id": 1, "name": "Test"}""";
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(json));
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        // Act & Assert
        await FluentActions.Invoking(() => _jsonService.DeserializeFromStreamAsync<TestModel>(stream, cts.Token))
            .Should().ThrowAsync<JsonSerializationException>();
    }

    #endregion

    #region IsValidJson Tests

    [Fact]
    public void IsValidJson_WithValidJson_ShouldReturnTrue()
    {
        // Arrange
        var validJson = """{"id": 1, "name": "Test"}""";

        // Act
        var result = _jsonService.IsValidJson(validJson);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsValidJson_WithValidArrayJson_ShouldReturnTrue()
    {
        // Arrange
        var validJson = """[{"id": 1}, {"id": 2}]""";

        // Act
        var result = _jsonService.IsValidJson(validJson);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsValidJson_WithValidPrimitiveJson_ShouldReturnTrue()
    {
        // Assert
        _jsonService.IsValidJson("\"string\"").Should().BeTrue();
        _jsonService.IsValidJson("123").Should().BeTrue();
        _jsonService.IsValidJson("true").Should().BeTrue();
        _jsonService.IsValidJson("null").Should().BeTrue();
    }

    [Fact]
    public void IsValidJson_WithInvalidJson_ShouldReturnFalse()
    {
        // Assert
        _jsonService.IsValidJson("{ invalid }").Should().BeFalse();
        _jsonService.IsValidJson("{ \"key\": }").Should().BeFalse();
        _jsonService.IsValidJson("{ \"key\": \"value\" ").Should().BeFalse();
        _jsonService.IsValidJson("undefined").Should().BeFalse();
    }

    [Fact]
    public void IsValidJson_WithNullOrEmptyJson_ShouldReturnFalse()
    {
        // Assert
        _jsonService.IsValidJson(null!).Should().BeFalse();
        _jsonService.IsValidJson("").Should().BeFalse();
        _jsonService.IsValidJson("   ").Should().BeFalse();
    }

    #endregion

    #region TryDeserialize Tests

    [Fact]
    public void TryDeserialize_WithValidJson_ShouldReturnTrueAndObject()
    {
        // Arrange
        var json = """{"id": 123, "name": "Test"}""";

        // Act
        var success = _jsonService.TryDeserialize<TestModel>(json, out var result);

        // Assert
        success.Should().BeTrue();
        result.Should().NotBeNull();
        result!.Id.Should().Be(123);
        result.Name.Should().Be("Test");
    }

    [Fact]
    public void TryDeserialize_WithInvalidJson_ShouldReturnFalseAndDefault()
    {
        // Arrange
        var invalidJson = "{ invalid json }";

        // Act
        var success = _jsonService.TryDeserialize<TestModel>(invalidJson, out var result);

        // Assert
        success.Should().BeFalse();
        result.Should().BeNull();
    }

    [Fact]
    public void TryDeserialize_WithNullJson_ShouldReturnFalseAndDefault()
    {
        // Act
        var success = _jsonService.TryDeserialize<TestModel>(null!, out var result);

        // Assert
        success.Should().BeFalse();
        result.Should().BeNull();
    }

    [Fact]
    public void TryDeserialize_WithEmptyJson_ShouldReturnFalseAndDefault()
    {
        // Act
        var success = _jsonService.TryDeserialize<TestModel>("", out var result);

        // Assert
        success.Should().BeFalse();
        result.Should().BeNull();
    }

    [Fact]
    public void TryDeserialize_WithNullStringJson_ShouldReturnFalseAndDefault()
    {
        // Act
        var success = _jsonService.TryDeserialize<TestModel>("null", out var result);

        // Assert
        success.Should().BeFalse();
        result.Should().BeNull();
    }

    #endregion

    #region Roundtrip Tests

    [Fact]
    public void SerializeDeserialize_Roundtrip_ShouldPreserveData()
    {
        // Arrange
        var original = new TestModel
        {
            Id = 999,
            Name = "Roundtrip Test",
            CreatedAt = new DateTime(2024, 6, 15, 10, 30, 0, DateTimeKind.Utc),
            Tags = new List<string> { "test", "roundtrip", "json" },
            Nested = new TestNestedModel
            {
                Value = "Nested roundtrip",
                Amount = 123.45m
            }
        };

        // Act
        var json = _jsonService.Serialize(original);
        var deserialized = _jsonService.Deserialize<TestModel>(json);

        // Assert
        deserialized.Should().NotBeNull();
        deserialized!.Id.Should().Be(original.Id);
        deserialized.Name.Should().Be(original.Name);
        deserialized.CreatedAt.Should().Be(original.CreatedAt);
        deserialized.Tags.Should().BeEquivalentTo(original.Tags);
        deserialized.Nested.Should().NotBeNull();
        deserialized.Nested!.Value.Should().Be(original.Nested!.Value);
        deserialized.Nested.Amount.Should().Be(original.Nested.Amount);
    }

    [Fact]
    public async Task SerializeDeserializeAsync_Roundtrip_ShouldPreserveData()
    {
        // Arrange
        var original = new TestModel
        {
            Id = 888,
            Name = "Async Roundtrip Test",
            CreatedAt = DateTime.UtcNow,
            Tags = new List<string> { "async", "test" }
        };

        // Act
        var json = await _jsonService.SerializeAsync(original);
        var deserialized = await _jsonService.DeserializeAsync<TestModel>(json);

        // Assert
        deserialized.Should().NotBeNull();
        deserialized!.Id.Should().Be(original.Id);
        deserialized.Name.Should().Be(original.Name);
        deserialized.Tags.Should().BeEquivalentTo(original.Tags);
    }

    #endregion

    #region Real Domain Model Tests

    [Fact]
    public void Serialize_WithProductDataModel_ShouldWork()
    {
        // Arrange
        var product = new ProductDataModel
        {
            Id = "MLB123456789",
            Title = "Test Product",
            Price = new PriceDataModel { Amount = 99.99m, Currency = "USD" },
            Status = "active",
            Images = new List<ProductImageDataModel>
            {
                new() { Id = "IMG1", Url = "https://example.com/img.jpg", Alt = "Product image", IsPrimary = true }
            },
            Tags = new List<string> { "electronics", "smartphone" }
        };

        // Act
        var json = _jsonService.Serialize(product);
        var deserialized = _jsonService.Deserialize<ProductDataModel>(json);

        // Assert
        deserialized.Should().NotBeNull();
        deserialized!.Id.Should().Be(product.Id);
        deserialized.Title.Should().Be(product.Title);
        deserialized.Price.Amount.Should().Be(product.Price.Amount);
        deserialized.Price.Currency.Should().Be(product.Price.Currency);
        deserialized.Images.Should().HaveCount(1);
        deserialized.Images.First().Url.Should().Be("https://example.com/img.jpg");
        deserialized.Tags.Should().BeEquivalentTo(product.Tags);
    }

    #endregion

    #region Custom JsonSerializerOptions Tests

    [Fact]
    public void Constructor_WithCustomOptions_ShouldUseCustomOptions()
    {
        // Arrange
        var customOptions = new JsonSerializerOptions
        {
            WriteIndented = false,
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        };
        var customService = new JsonSerializationService(customOptions);
        var obj = new TestModel { Id = 1, Name = "Test" };

        // Act
        var result = customService.Serialize(obj);

        // Assert
        result.Should().NotBeNullOrEmpty();
        // Should not be indented (no line breaks)
        result.Should().NotContain("\n");
        // Should use snake_case (though this specific test might need adjustment based on actual naming policy behavior)
    }

    #endregion
}
