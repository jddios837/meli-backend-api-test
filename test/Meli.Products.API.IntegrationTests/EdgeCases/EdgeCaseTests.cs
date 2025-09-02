using FluentAssertions;
using Meli.Products.API.IntegrationTests.Infrastructure;
using Meli.Products.API.IntegrationTests.Models;
using System.Net;
using System.Text;
using Xunit;

namespace Meli.Products.API.IntegrationTests.EdgeCases;

/// <summary>
/// Integration tests for edge cases, error scenarios, and validation failures
/// </summary>
public class EdgeCaseTests : IntegrationTestBase
{
    public EdgeCaseTests(TestWebApplicationFactory factory) : base(factory)
    {
    }

    #region Product Not Found Tests

    [Theory]
    [InlineData("MLB000000000")]
    [InlineData("MLB111111111")]
    [InlineData("MLB999999999")]
    public async Task GetProduct_WithNonExistentValidId_ReturnsNotFound(string nonExistentId)
    {
        // Act
        var response = await Client.GetAsync($"/api/products/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        
        var problemDetails = await DeserializeResponseAsync<ProblemDetailsResponse>(response);
        problemDetails.Should().NotBeNull();
        problemDetails!.Status.Should().Be(404);
    }

    [Theory]
    [InlineData("MLB000000000")]
    [InlineData("MLB999999999")]
    public async Task GetProductImages_WithNonExistentValidId_ReturnsNotFound(string nonExistentId)
    {
        // Act
        var response = await Client.GetAsync($"/api/products/{nonExistentId}/images");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Theory]
    [InlineData("MLB000000000")]
    [InlineData("MLB999999999")]
    public async Task GetProductQuestions_WithNonExistentValidId_ReturnsNotFound(string nonExistentId)
    {
        // Act
        var response = await Client.GetAsync($"/api/products/{nonExistentId}/questions");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Theory]
    [InlineData("MLB000000000")]
    [InlineData("MLB999999999")]
    public async Task GetProductReviews_WithNonExistentValidId_ReturnsNotFound(string nonExistentId)
    {
        // Act
        var response = await Client.GetAsync($"/api/products/{nonExistentId}/reviews");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Theory]
    [InlineData("MLB000000000")]
    [InlineData("MLB999999999")]
    public async Task GetRelatedProducts_WithNonExistentValidId_ReturnsNotFound(string nonExistentId)
    {
        // Act
        var response = await Client.GetAsync($"/api/products/{nonExistentId}/related");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    #endregion

    #region Invalid Product ID Tests

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("invalid@id")]
    [InlineData("id with spaces")]
    public async Task GetProduct_WithInvalidId_ReturnsBadRequest(string invalidId)
    {
        // Act
        var response = await Client.GetAsync($"/api/products/{Uri.EscapeDataString(invalidId)}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    #endregion

    #region Pagination Validation Tests

    [Theory]
    [InlineData(-1, 10)]
    [InlineData(0, 10)]
    [InlineData(1, -1)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public async Task GetAllProducts_WithInvalidPagination_ReturnsBadRequest(int pageNumber, int pageSize)
    {
        // Act
        var response = await Client.GetAsync($"/api/products?pageNumber={pageNumber}&pageSize={pageSize}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
        var problemDetails = await DeserializeResponseAsync<ValidationProblemDetailsResponse>(response);
        problemDetails.Should().NotBeNull();
        problemDetails!.Status.Should().Be(400);
        problemDetails.Errors.Should().NotBeNull();
        
        var hasPageNumberError = problemDetails.Errors!.ContainsKey("PageNumber");
        var hasPageSizeError = problemDetails.Errors.ContainsKey("PageSize");
        (hasPageNumberError || hasPageSizeError).Should().BeTrue();
    }

    [Theory]
    [InlineData(-1, 10)]
    [InlineData(0, 10)]
    [InlineData(1, -1)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public async Task GetProductQuestions_WithInvalidPagination_ReturnsBadRequest(int pageNumber, int pageSize)
    {
        // Use a valid product ID
        var productId = "MLB123456789";

        // Act
        var response = await Client.GetAsync($"/api/products/{productId}/questions?pageNumber={pageNumber}&pageSize={pageSize}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    #endregion

    #region Large Pagination Tests

    [Fact]
    public async Task GetAllProducts_WithVeryLargePagination_ReturnsEmptyResult()
    {
        // Act - Request a page that's beyond available data
        var response = await Client.GetAsync("/api/products?pageNumber=9999&pageSize=10");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var result = await DeserializeResponseAsync<PagedResultResponse<ProductSummaryResponse>>(response);
        result.Should().NotBeNull();
        result!.Items.Should().BeEmpty();
        result.PageNumber.Should().Be(9999);
        result.TotalItems.Should().BeGreaterThanOrEqualTo(0);
    }

    #endregion

    #region Concurrent Access Tests

    [Fact]
    public async Task ConcurrentRequests_ToSameProduct_AllSucceed()
    {
        var productId = "MLB123456789";
        var tasks = new List<Task<HttpResponseMessage>>();

        // Create 20 concurrent requests
        for (int i = 0; i < 20; i++)
        {
            tasks.Add(Client.GetAsync($"/api/products/{productId}"));
        }

        // Act
        var responses = await Task.WhenAll(tasks);

        // Assert
        responses.Should().OnlyContain(r => r.StatusCode == HttpStatusCode.OK);

        // Cleanup
        foreach (var response in responses)
        {
            response.Dispose();
        }
    }

    [Fact]
    public async Task ConcurrentRequests_ToDifferentEndpoints_AllSucceed()
    {
        var productId = "MLB123456789";
        var tasks = new List<Task<HttpResponseMessage>>
        {
            Client.GetAsync($"/api/products/{productId}"),
            Client.GetAsync($"/api/products/{productId}/images"),
            Client.GetAsync($"/api/products/{productId}/questions"),
            Client.GetAsync($"/api/products/{productId}/reviews"),
            Client.GetAsync($"/api/products/{productId}/related"),
            Client.GetAsync("/api/products?pageNumber=1&pageSize=5")
        };

        // Act
        var responses = await Task.WhenAll(tasks);

        // Assert
        responses.Should().OnlyContain(r => r.StatusCode == HttpStatusCode.OK);

        // Cleanup
        foreach (var response in responses)
        {
            response.Dispose();
        }
    }

    #endregion

    #region HTTP Method Tests

    [Fact]
    public async Task RecordProductView_WithGetMethod_ReturnsMethodNotAllowed()
    {
        var productId = "MLB123456789";

        // Act
        var response = await Client.GetAsync($"/api/products/{productId}/view");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.MethodNotAllowed);
    }

    [Fact]
    public async Task RecordProductView_WithValidPost_ReturnsOk()
    {
        var productId = "MLB123456789";

        // Act
        var response = await Client.PostAsync($"/api/products/{productId}/view", new StringContent("", Encoding.UTF8, "application/json"));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    #endregion

    #region Content Type Tests

    [Fact]
    public async Task AllEndpoints_ReturnJsonContentType()
    {
        var productId = "MLB123456789";

        // Act
        var response = await Client.GetAsync($"/api/products/{productId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");
    }

    #endregion

    #region Error Response Format Tests

    [Fact]
    public async Task ErrorResponses_ReturnProblemDetailsFormat()
    {
        var nonExistentId = "MLB000000000";

        // Act
        var response = await Client.GetAsync($"/api/products/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/problem+json");

        var problemDetails = await DeserializeResponseAsync<ProblemDetailsResponse>(response);
        problemDetails.Should().NotBeNull();
        problemDetails!.Type.Should().NotBeNullOrEmpty();
        problemDetails.Title.Should().NotBeNullOrEmpty();
        problemDetails.Status.Should().Be(404);
    }

    #endregion

    #region Helper Methods

    // DeserializeResponseAsync is inherited from IntegrationTestBase

    #endregion
}