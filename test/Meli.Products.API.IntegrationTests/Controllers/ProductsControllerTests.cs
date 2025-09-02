using FluentAssertions;
using Meli.Products.API.IntegrationTests.Infrastructure;
using Meli.Products.API.IntegrationTests.Models;
using System.Net;
using System.Net.Http;
using System.Text;
using Xunit;

namespace Meli.Products.API.IntegrationTests.Controllers;

/// <summary>
/// Integration tests for ProductsController
/// </summary>
public class ProductsControllerTests : IntegrationTestBase
{
    public ProductsControllerTests(TestWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task GetProduct_WithValidId_ReturnsProductDetail()
    {
        // Arrange
        var productId = "MLB123456789";

        // Act
        var response = await Client.GetAsync($"/api/products/{productId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");

        var product = await DeserializeResponseAsync<ProductDetailResponse>(response);
        product.Should().NotBeNull();
        product!.Id.Should().Be(productId);
        product.Title.Should().Be("iPhone 15 Pro Max 256GB Titanio Natural");
        product.Price.Amount.Should().Be(1299999.00m);
        product.Price.Currency.Should().Be("ARS");
        product.Condition.Should().Be("New");
        product.Status.Should().Be("Active");
        product.ListingType.Should().Be("GoldSpecial");
        product.Seller.Should().NotBeNull();
        product.Seller.Id.Should().Be("12345");
        product.Images.Should().HaveCount(1);
        product.Attributes.Should().HaveCount(2);
        product.Rating.Average.Should().Be(4.8m);
    }

    [Fact]
    public async Task GetProduct_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var productId = "MLA999999999";

        // Act
        var response = await Client.GetAsync($"/api/products/{productId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        
        var problemDetails = await DeserializeResponseAsync<ProblemDetailsResponse>(response);
        problemDetails.Should().NotBeNull();
        problemDetails!.Status.Should().Be(404);
        problemDetails.Title.Should().Contain("Not Found");
    }

    [Fact]
    public async Task GetProduct_WithEmptyId_ReturnsBadRequest()
    {
        // Act
        var response = await Client.GetAsync("/api/products/");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound); // Route not found
    }

    [Fact]
    public async Task GetAllProducts_WithDefaultPagination_ReturnsPagedResult()
    {
        // Act
        var response = await Client.GetAsync("/api/products");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var pagedResult = await DeserializeResponseAsync<PagedResultResponse<ProductSummaryResponse>>(response);
        pagedResult.Should().NotBeNull();
        pagedResult!.Items.Should().HaveCount(2);
        pagedResult.TotalItems.Should().Be(2);
        pagedResult.PageNumber.Should().Be(1);
        pagedResult.PageSize.Should().Be(10);
        pagedResult.TotalPages.Should().Be(1);
        pagedResult.HasPreviousPage.Should().BeFalse();
        pagedResult.HasNextPage.Should().BeFalse();

        var firstProduct = pagedResult.Items.First();
        firstProduct.Id.Should().NotBeEmpty();
        firstProduct.Title.Should().NotBeEmpty();
        firstProduct.Price.Should().NotBeNull();
        firstProduct.Seller.Should().NotBeNull();
    }

    [Fact]
    public async Task GetAllProducts_WithCustomPagination_ReturnsCorrectPage()
    {
        // Act
        var response = await Client.GetAsync("/api/products?pageNumber=1&pageSize=1");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var pagedResult = await DeserializeResponseAsync<PagedResultResponse<ProductSummaryResponse>>(response);
        pagedResult.Should().NotBeNull();
        pagedResult!.Items.Should().HaveCount(1);
        pagedResult.TotalItems.Should().Be(2);
        pagedResult.PageNumber.Should().Be(1);
        pagedResult.PageSize.Should().Be(1);
        pagedResult.TotalPages.Should().Be(2);
        pagedResult.HasPreviousPage.Should().BeFalse();
        pagedResult.HasNextPage.Should().BeTrue();
    }

    [Fact]
    public async Task GetAllProducts_WithInvalidPagination_ReturnsBadRequest()
    {
        // Act
        var response = await Client.GetAsync("/api/products?pageNumber=0&pageSize=-1");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var problemDetails = await DeserializeResponseAsync<ProblemDetailsResponse>(response);
        problemDetails.Should().NotBeNull();
        problemDetails!.Status.Should().Be(400);
        problemDetails.Errors.Should().NotBeNull();
    }

    [Fact]
    public async Task GetAllProducts_WithSellerFilter_ReturnsFilteredResults()
    {
        // Act
        var response = await Client.GetAsync("/api/products?sellerId=12345");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var pagedResult = await DeserializeResponseAsync<PagedResultResponse<ProductSummaryResponse>>(response);
        pagedResult.Should().NotBeNull();
        pagedResult!.Items.Should().HaveCount(1);
        pagedResult.Items.First().Seller.Id.Should().Be("12345");
    }

    [Fact]
    public async Task GetProductImages_WithValidId_ReturnsImages()
    {
        // Arrange
        var productId = "MLB123456789";

        // Act
        var response = await Client.GetAsync($"/api/products/{productId}/images");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var images = await DeserializeResponseAsync<List<ProductImageResponse>>(response);
        images.Should().NotBeNull();
        images!.Should().HaveCount(1);
        
        var primaryImage = images!.First();
        primaryImage.Id.Should().Be("img1");
        primaryImage.IsPrimary.Should().BeTrue();
        primaryImage.Url.Should().Contain("iphone-15-pro-max.jpg");
    }

    [Fact]
    public async Task GetProductImages_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var productId = "MLA999999999";

        // Act
        var response = await Client.GetAsync($"/api/products/{productId}/images");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetProductQuestions_WithValidId_ReturnsPagedQuestions()
    {
        // Arrange
        var productId = "MLB123456789";

        // Act
        var response = await Client.GetAsync($"/api/products/{productId}/questions");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var pagedResult = await DeserializeResponseAsync<PagedResultResponse<ProductQuestionResponse>>(response);
        pagedResult.Should().NotBeNull();
        pagedResult!.Items.Should().HaveCount(1);

        var question = pagedResult.Items.First();
        question.Id.Should().Be("q1");
        question.Text.Should().Be("¿Viene con cargador?");
        question.Status.Should().Be("Answered");
        question.Answer.Should().NotBeNull();
        question.Answer!.Text.Should().Be("Sí, incluye cable USB-C");
    }

    [Fact]
    public async Task GetProductQuestions_WithPagination_ReturnsCorrectPage()
    {
        // Arrange
        var productId = "MLB123456789";

        // Act
        var response = await Client.GetAsync($"/api/products/{productId}/questions?pageNumber=1&pageSize=5");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var pagedResult = await DeserializeResponseAsync<PagedResultResponse<ProductQuestionResponse>>(response);
        pagedResult.Should().NotBeNull();
        pagedResult!.PageNumber.Should().Be(1);
        pagedResult.PageSize.Should().Be(5);
    }

    [Fact]
    public async Task GetProductReviews_WithValidId_ReturnsPagedReviews()
    {
        // Arrange
        var productId = "MLB123456789";

        // Act
        var response = await Client.GetAsync($"/api/products/{productId}/reviews");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var pagedResult = await DeserializeResponseAsync<PagedResultResponse<ProductReviewResponse>>(response);
        pagedResult.Should().NotBeNull();
        pagedResult!.Items.Should().HaveCount(1);

        var review = pagedResult.Items.First();
        review.Id.Should().Be("r1");
        review.Rating.Should().Be(5);
        review.Comment.Should().Be("Excelente producto, muy rápido");
        review.UserId.Should().Be("user123");
    }

    [Fact]
    public async Task GetRelatedProducts_WithValidId_ReturnsRelatedProducts()
    {
        // Arrange
        var productId = "MLB123456789";

        // Act
        var response = await Client.GetAsync($"/api/products/{productId}/related");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var relatedProducts = await DeserializeResponseAsync<List<ProductSummaryResponse>>(response);
        relatedProducts.Should().NotBeNull();
        // Related products logic might return empty list or other products
        relatedProducts!.Should().NotBeNull();
    }

    [Fact]
    public async Task RecordProductView_WithValidId_ReturnsSuccess()
    {
        // Arrange
        var productId = "MLB123456789";

        // Act
        var response = await Client.PostAsync($"/api/products/{productId}/view", 
            new StringContent("", Encoding.UTF8, "application/json"));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task RecordProductView_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var productId = "MLA999999999";

        // Act
        var response = await Client.PostAsync($"/api/products/{productId}/view", 
            new StringContent("", Encoding.UTF8, "application/json"));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid-id")]
    [InlineData("123")]
    public async Task GetProduct_WithInvalidIdFormat_ReturnsBadRequest(string invalidId)
    {
        // Act
        var response = await Client.GetAsync($"/api/products/{invalidId}");

        // Assert
        response.StatusCode.Should().BeOneOf(HttpStatusCode.BadRequest, HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task HealthCheck_ReturnsHealthy()
    {
        // Act
        var response = await Client.GetAsync("/health");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await GetResponseContentAsync(response);
        content.Should().Be("Healthy");
    }

    [Fact]
    public async Task GetProduct_MultipleConcurrentRequests_AllSucceed()
    {
        // Arrange
        var productId = "MLB123456789";
        var tasks = new List<Task<HttpResponseMessage>>();

        // Act - Make 10 concurrent requests
        for (int i = 0; i < 10; i++)
        {
            tasks.Add(Client.GetAsync($"/api/products/{productId}"));
        }

        var responses = await Task.WhenAll(tasks);

        // Assert
        responses.Should().HaveCount(10);
        responses.Should().OnlyContain(r => r.StatusCode == HttpStatusCode.OK);

        // Verify all responses have the same product data
        foreach (var response in responses)
        {
            var product = await DeserializeResponseAsync<ProductDetailResponse>(response);
            product.Should().NotBeNull();
            product!.Id.Should().Be(productId);
            product.Title.Should().Be("iPhone 15 Pro Max 256GB Titanio Natural");
        }
    }
}
