using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Meli.Products.Data.Configuration;
using System.IO;

namespace Meli.Products.API.IntegrationTests.Infrastructure;

/// <summary>
/// Custom WebApplicationFactory for integration tests with isolated file storage
/// </summary>
public class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _testDataDirectory;
    
    public TestWebApplicationFactory()
    {
        // Create unique test directory for this test run
        _testDataDirectory = Path.Combine(Path.GetTempPath(), "MeliProductsTests", Guid.NewGuid().ToString());
        Directory.CreateDirectory(_testDataDirectory);
        
        // Create test data subdirectories
        Directory.CreateDirectory(Path.Combine(_testDataDirectory, "Development"));
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, config) =>
        {
            // Use test-specific configuration
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["FileStorage:BasePath"] = _testDataDirectory,
                ["FileStorage:ProductsFilePath"] = Path.Combine(_testDataDirectory, "products.json"),
                ["FileStorage:SellersFilePath"] = Path.Combine(_testDataDirectory, "sellers.json"),
                ["FileStorage:CacheExpirationMinutes"] = "1", // Short cache for testing
                ["Logging:LogLevel:Default"] = "Warning", // Reduce log noise in tests
                ["Logging:LogLevel:Meli.Products.API"] = "Information"
            });
        });

        builder.ConfigureServices(services =>
        {
            // Override any services if needed for testing
            // For now, we'll use the same services as production but with test configuration
        });

        builder.UseEnvironment("Testing");
    }

    /// <summary>
    /// Initialize test data files
    /// </summary>
    public async Task InitializeTestDataAsync()
    {
        // Create test products.json
        var testProductsJson = """
        {
          "products": [
            {
              "id": "MLA123456789",
              "title": "iPhone 15 Pro Max 256GB Titanio Natural",
              "price": {
                "amount": 1299999.00,
                "currency": "ARS",
                "originalAmount": 1399999.00,
                "discount": 100000.00
              },
              "condition": "New",
              "status": "Active",
              "listingType": "GoldSpecial",
              "sellerId": "12345",
              "categoryId": "MLA1055",
              "description": "iPhone 15 Pro Max con chip A17 Pro",
              "availableQuantity": 50,
              "soldQuantity": 125,
              "viewsCount": 15420,
              "images": [
                {
                  "id": "img1",
                  "url": "https://http2.mlstatic.com/iphone-15-pro-max.jpg",
                  "alt": "iPhone 15 Pro Max frontal",
                  "isPrimary": true
                }
              ],
              "attributes": [
                {
                  "id": "attr1",
                  "name": "Marca",
                  "value": "Apple"
                },
                {
                  "id": "attr2",
                  "name": "Capacidad",
                  "value": "256 GB"
                }
              ],
              "questions": [
                {
                  "id": "q1",
                  "text": "¿Viene con cargador?",
                  "dateCreated": "2024-01-15T10:30:00Z",
                  "status": "Answered",
                  "answer": {
                    "text": "Sí, incluye cable USB-C",
                    "dateCreated": "2024-01-15T14:20:00Z"
                  }
                }
              ],
              "reviews": [
                {
                  "id": "r1",
                  "rating": 5,
                  "comment": "Excelente producto, muy rápido",
                  "dateCreated": "2024-01-20T16:45:00Z",
                  "userId": "user123"
                }
              ],
              "rating": {
                "average": 4.8,
                "total": 89,
                "distribution": {
                  "1": 2,
                  "2": 1,
                  "3": 5,
                  "4": 15,
                  "5": 66
                }
              },
              "createdAt": "2024-01-01T00:00:00Z",
              "updatedAt": "2024-01-20T10:30:00Z"
            },
            {
              "id": "MLA987654321",
              "title": "Samsung Galaxy S24 Ultra 512GB",
              "price": {
                "amount": 899999.00,
                "currency": "ARS"
              },
              "condition": "New",
              "status": "Active",
              "listingType": "FreeMarket",
              "sellerId": "67890",
              "categoryId": "MLA1055",
              "description": "Galaxy S24 Ultra con S Pen incluido",
              "availableQuantity": 25,
              "soldQuantity": 45,
              "viewsCount": 8920,
              "images": [
                {
                  "id": "img2",
                  "url": "https://http2.mlstatic.com/galaxy-s24-ultra.jpg",
                  "alt": "Samsung Galaxy S24 Ultra",
                  "isPrimary": true
                }
              ],
              "attributes": [
                {
                  "id": "attr3",
                  "name": "Marca",
                  "value": "Samsung"
                }
              ],
              "questions": [],
              "reviews": [],
              "rating": {
                "average": 4.5,
                "total": 23,
                "distribution": {
                  "1": 0,
                  "2": 1,
                  "3": 2,
                  "4": 8,
                  "5": 12
                }
              },
              "createdAt": "2024-01-05T00:00:00Z",
              "updatedAt": "2024-01-15T10:30:00Z"
            }
          ],
          "metadata": {
            "totalProducts": 2,
            "lastUpdate": "2024-01-20T10:30:00Z",
            "version": "1.0"
          }
        }
        """;

        var testSellersJson = """
        {
          "sellers": [
            {
              "id": "12345",
              "nickname": "APPLE_STORE_OFICIAL",
              "isOfficialStore": true,
              "level": "Platinum",
              "location": {
                "city": "Buenos Aires",
                "state": "Capital Federal",
                "country": "Argentina"
              },
              "rating": {
                "average": 4.9,
                "total": 15420,
                "distribution": {
                  "1": 50,
                  "2": 100,
                  "3": 300,
                  "4": 2000,
                  "5": 12970
                }
              },
              "registrationDate": "2018-03-15T00:00:00Z"
            },
            {
              "id": "67890",
              "nickname": "TechWorld_BA",
              "isOfficialStore": false,
              "level": "Gold",
              "location": {
                "city": "Buenos Aires",
                "state": "Capital Federal",
                "country": "Argentina"
              },
              "rating": {
                "average": 4.6,
                "total": 892,
                "distribution": {
                  "1": 5,
                  "2": 12,
                  "3": 45,
                  "4": 200,
                  "5": 630
                }
              },
              "registrationDate": "2020-07-22T00:00:00Z"
            }
          ],
          "metadata": {
            "totalSellers": 2,
            "lastUpdate": "2024-01-20T10:30:00Z",
            "version": "1.0"
          }
        }
        """;

        // Write test data files
        var productsPath = Path.Combine(_testDataDirectory, "products.json");
        var sellersPath = Path.Combine(_testDataDirectory, "sellers.json");
        
        await File.WriteAllTextAsync(productsPath, testProductsJson);
        await File.WriteAllTextAsync(sellersPath, testSellersJson);
    }

    /// <summary>
    /// Get the test data directory path
    /// </summary>
    public string TestDataDirectory => _testDataDirectory;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            // Clean up test directory
            try
            {
                if (Directory.Exists(_testDataDirectory))
                {
                    Directory.Delete(_testDataDirectory, true);
                }
            }
            catch
            {
                // Ignore cleanup errors
            }
        }

        base.Dispose(disposing);
    }
}
