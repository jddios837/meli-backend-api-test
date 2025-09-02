using Microsoft.Extensions.DependencyInjection;
using System.Net.Http;
using Xunit;

namespace Meli.Products.API.IntegrationTests.Infrastructure;

/// <summary>
/// Base class for integration tests providing common setup and utilities
/// </summary>
public abstract class IntegrationTestBase : IClassFixture<TestWebApplicationFactory>, IAsyncLifetime
{
    protected readonly TestWebApplicationFactory Factory;
    protected readonly HttpClient Client;

    protected IntegrationTestBase(TestWebApplicationFactory factory)
    {
        Factory = factory;
        Client = factory.CreateClient();
    }

    /// <summary>
    /// Initialize test data before each test
    /// </summary>
    public virtual async Task InitializeAsync()
    {
        await Factory.InitializeTestDataAsync();
    }

    /// <summary>
    /// Cleanup after each test
    /// </summary>
    public virtual Task DisposeAsync()
    {
        return Task.CompletedTask;
    }

    /// <summary>
    /// Get a service from the test container
    /// </summary>
    protected T GetService<T>() where T : notnull
    {
        return Factory.Services.GetRequiredService<T>();
    }

    /// <summary>
    /// Helper method to deserialize JSON response content
    /// </summary>
    protected static async Task<T?> DeserializeResponseAsync<T>(HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();
        return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(content);
    }

    /// <summary>
    /// Helper method to get JSON content as string
    /// </summary>
    protected static async Task<string> GetResponseContentAsync(HttpResponseMessage response)
    {
        return await response.Content.ReadAsStringAsync();
    }
}
