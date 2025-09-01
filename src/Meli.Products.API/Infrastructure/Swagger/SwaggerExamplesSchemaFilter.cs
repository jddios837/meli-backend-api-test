using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using Meli.Products.API.Features.Products.DTOs;

namespace Meli.Products.API.Infrastructure.Swagger;

/// <summary>
/// Filtro de Swagger para proporcionar ejemplos realistas de MercadoLibre
/// </summary>
public class SwaggerExamplesSchemaFilter : ISchemaFilter
{
    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        if (context.Type == typeof(ProductDetailDto))
        {
            schema.Example = new OpenApiObject
            {
                ["id"] = new OpenApiString("MLB123456789"),
                ["title"] = new OpenApiString("iPhone 15 Pro Max 256GB Titanio Natural"),
                ["price"] = new OpenApiObject
                {
                    ["amount"] = new OpenApiDouble(1299999.99),
                    ["currency"] = new OpenApiString("ARS")
                },
                ["condition"] = new OpenApiString("new"),
                ["status"] = new OpenApiString("active"),
                ["listingType"] = new OpenApiString("gold_special"),
                ["categoryId"] = new OpenApiString("MLA1055"),
                ["thumbnail"] = new OpenApiString("http://http2.mlstatic.com/D_123456789-O.jpg"),
                ["permalink"] = new OpenApiString("https://articulo.mercadolibre.com.ar/MLA-123456789-iphone-15-pro-max-256gb-titanio-natural-_JM"),
                ["seller"] = new OpenApiObject
                {
                    ["id"] = new OpenApiString("123456789"),
                    ["nickname"] = new OpenApiString("APPLE_OFFICIAL"),
                    ["isOfficialStore"] = new OpenApiBoolean(true),
                    ["rating"] = new OpenApiObject
                    {
                        ["average"] = new OpenApiDouble(4.8),
                        ["total"] = new OpenApiInteger(15420)
                    }
                },
                ["availableQuantity"] = new OpenApiInteger(25),
                ["soldQuantity"] = new OpenApiInteger(1250),
                ["freeShipping"] = new OpenApiBoolean(true),
                ["acceptsMercadopago"] = new OpenApiBoolean(true),
                ["tags"] = new OpenApiArray
                {
                    new OpenApiString("good_quality_picture"),
                    new OpenApiString("immediate_payment"),
                    new OpenApiString("cart_eligible")
                }
            };
        }
        else if (context.Type == typeof(ProductSummaryDto))
        {
            schema.Example = new OpenApiObject
            {
                ["id"] = new OpenApiString("MLB123456789"),
                ["title"] = new OpenApiString("iPhone 15 Pro Max 256GB Titanio Natural"),
                ["price"] = new OpenApiObject
                {
                    ["amount"] = new OpenApiDouble(1299999.99),
                    ["currency"] = new OpenApiString("ARS")
                },
                ["condition"] = new OpenApiString("new"),
                ["thumbnail"] = new OpenApiString("http://http2.mlstatic.com/D_123456789-O.jpg"),
                ["freeShipping"] = new OpenApiBoolean(true),
                ["acceptsMercadopago"] = new OpenApiBoolean(true)
            };
        }
        else if (context.Type == typeof(ProductImageDto))
        {
            schema.Example = new OpenApiObject
            {
                ["id"] = new OpenApiString("123456789"),
                ["url"] = new OpenApiString("http://http2.mlstatic.com/D_123456789-O.jpg"),
                ["alt"] = new OpenApiString("iPhone 15 Pro Max - Vista frontal"),
                ["isPrimary"] = new OpenApiBoolean(true)
            };
        }
        else if (context.Type == typeof(ProductQuestionDto))
        {
            schema.Example = new OpenApiObject
            {
                ["id"] = new OpenApiString("123456789"),
                ["text"] = new OpenApiString("¿El producto incluye cargador y auriculares?"),
                ["dateCreated"] = new OpenApiString("2024-01-15T10:30:00Z"),
                ["status"] = new OpenApiString("answered"),
                ["answer"] = new OpenApiObject
                {
                    ["text"] = new OpenApiString("Sí, incluye cargador USB-C y auriculares Lightning."),
                    ["dateCreated"] = new OpenApiString("2024-01-15T14:20:00Z")
                }
            };
        }
        else if (context.Type == typeof(ProductReviewDto))
        {
            schema.Example = new OpenApiObject
            {
                ["id"] = new OpenApiString("123456789"),
                ["rating"] = new OpenApiInteger(5),
                ["comment"] = new OpenApiString("Excelente producto, llegó en perfecto estado y muy rápido."),
                ["dateCreated"] = new OpenApiString("2024-01-10T16:45:00Z"),
                ["userId"] = new OpenApiString("user_12345")
            };
        }
        else if (context.Type == typeof(SellerDto))
        {
            schema.Example = new OpenApiObject
            {
                ["id"] = new OpenApiString("123456789"),
                ["nickname"] = new OpenApiString("APPLE_OFFICIAL"),
                ["isOfficialStore"] = new OpenApiBoolean(true),
                ["rating"] = new OpenApiObject
                {
                    ["average"] = new OpenApiDouble(4.8),
                    ["total"] = new OpenApiInteger(15420)
                },
                ["location"] = new OpenApiObject
                {
                    ["city"] = new OpenApiString("Buenos Aires"),
                    ["state"] = new OpenApiString("Capital Federal"),
                    ["country"] = new OpenApiString("Argentina")
                }
            };
        }
        else if (context.Type == typeof(PagedResult<ProductSummaryDto>))
        {
            schema.Example = new OpenApiObject
            {
                ["data"] = new OpenApiArray
                {
                    new OpenApiObject
                    {
                        ["id"] = new OpenApiString("MLB123456789"),
                        ["title"] = new OpenApiString("iPhone 15 Pro Max 256GB"),
                        ["price"] = new OpenApiObject
                        {
                            ["amount"] = new OpenApiDouble(1299999.99),
                            ["currency"] = new OpenApiString("ARS")
                        },
                        ["condition"] = new OpenApiString("new"),
                        ["thumbnail"] = new OpenApiString("http://http2.mlstatic.com/D_123456789-O.jpg"),
                        ["freeShipping"] = new OpenApiBoolean(true),
                        ["acceptsMercadopago"] = new OpenApiBoolean(true)
                    }
                },
                ["totalCount"] = new OpenApiInteger(150),
                ["pageNumber"] = new OpenApiInteger(1),
                ["pageSize"] = new OpenApiInteger(20),
                ["totalPages"] = new OpenApiInteger(8),
                ["hasPreviousPage"] = new OpenApiBoolean(false),
                ["hasNextPage"] = new OpenApiBoolean(true)
            };
        }
    }
}
