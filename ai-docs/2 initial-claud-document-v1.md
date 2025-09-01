# .NET Clean Architecture with CQRS: MercadoLibre Product Catalog Guide

## Visión General del Proyecto

Este documento proporciona una guía completa para implementar una API de catálogo de productos inspirada en MercadoLibre, utilizando **Clean Architecture** con patrones **CQRS** en .NET 9. El proyecto simula la funcionalidad principal de detalle de producto de MercadoLibre con almacenamiento basado en archivos JSON.

### Principios Arquitectónicos

**Clean Architecture** organiza el código en capas concéntricas donde las dependencias fluyen hacia adentro, hacia la lógica de negocio. Combinado con **CQRS**, separa las operaciones de lectura y escritura para un rendimiento y mantenibilidad óptimos.

```mermaid
graph TD
    A[API Layer] --> B[Domain Layer]
    A --> C[Data Layer]
    C --> B
    
    subgraph "Clean Architecture Simplificada"
        B["🏛️ Domain<br/>Entidades, Agregados<br/>Reglas de Negocio"]
        C["💾 Data<br/>Repositorios JSON<br/>Servicios de Archivo"]
        A["🌐 API<br/>Controllers, CQRS<br/>DTOs, Validaciones"]
    end
```

## Estructura del Proyecto Simplificada

### Solución de 3 Capas + Tests

```
📁 Meli.Products.API.sln
├── 📁 src/
│   ├── 📁 Meli.Products.API/              # API Layer + Application Logic
│   ├── 📁 Meli.Products.Data/             # Data Access & Infrastructure  
│   └── 📁 Meli.Products.Domain/           # Core Domain Logic
└── 📁 test/
    ├── 📁 Meli.Products.API.UnitTests/
    └── 📁 Meli.Products.API.IntegrationTests/
```

## Modelo de Datos Basado en MercadoLibre

### Estructura JSON del Producto

Basado en la estructura real de MercadoLibre, nuestro modelo incluye:

```json
{
  "products": [
    {
      "id": "MELI-123456789",
      "title": "Apple Mac Mini M4 16GB RAM 10CPU 256GB SSD 2024",
      "description": "Potente computadora compacta con chip M4 de Apple, ideal para profesionales y creativos.",
      "price": {
        "amount": 2899000,
        "currency": "COP",
        "originalAmount": 3299000
      },
      "condition": "new",
      "categoryId": "MLA1652",
      "categoryName": "Computación > Computadoras de Escritorio",
      "brand": "Apple",
      "model": "Mac Mini M4",
      "sku": "MACMINI-M4-16GB-256GB",
      "availableQuantity": 15,
      "soldQuantity": 127,
      "buyingMode": "buy_it_now",
      "listingTypeId": "gold_special",
      "status": "active",
      "tags": ["brand_verified", "immediate_payment", "cart_eligible"],
      "freeShipping": true,
      "logisticType": "fulfillment",
      "warranty": "12 meses de garantía oficial Apple",
      "images": [
        {
          "id": "img-001",
          "url": "https://http2.mlstatic.com/D_NQ_NP_123456-MLA.jpg",
          "alt": "Apple Mac Mini M4 vista frontal",
          "isPrimary": true
        },
        {
          "id": "img-002", 
          "url": "https://http2.mlstatic.com/D_NQ_NP_789012-MLA.jpg",
          "alt": "Apple Mac Mini M4 conectores",
          "isPrimary": false
        }
      ],
      "attributes": [
        {
          "id": "PROCESSOR",
          "name": "Procesador",
          "value": "Apple M4 10-core CPU"
        },
        {
          "id": "RAM",
          "name": "Memoria RAM", 
          "value": "16 GB"
        },
        {
          "id": "STORAGE",
          "name": "Almacenamiento",
          "value": "256 GB SSD"
        }
      ],
      "seller": {
        "id": "SELLER123456",
        "nickname": "APPLE_OFICIAL",
        "isOfficialStore": true,
        "rating": {
          "average": 4.8,
          "total": 15847,
          "period": "12 months"
        },
        "transactions": {
          "completed": 98547,
          "canceled": 127
        },
        "location": {
          "city": "Bogotá",
          "state": "Cundinamarca"
        }
      },
      "reviews": {
        "average": 4.6,
        "total": 89,
        "distribution": {
          "5": 67,
          "4": 15,
          "3": 5,
          "2": 1,
          "1": 1
        }
      },
      "questions": [
        {
          "id": "Q123456789",
          "text": "¿Incluye teclado y mouse?",
          "dateCreated": "2024-01-15T10:30:00Z",
          "status": "ANSWERED",
          "answer": {
            "text": "No incluye teclado ni mouse, se venden por separado",
            "dateCreated": "2024-01-15T11:45:00Z"
          }
        }
      ],
      "relatedProducts": [
        "MELI-987654321",
        "MELI-456789123", 
        "MELI-789123456"
      ],
      "sellerOtherProducts": [
        "MELI-111222333",
        "MELI-444555666"
      ],
      "viewedAlsoBought": [
        "MELI-777888999",
        "MELI-101112131"
      ],
      "visits": {
        "total": 2847,
        "lastWeek": 234
      },
      "dateCreated": "2024-01-10T08:00:00Z",
      "lastUpdated": "2024-01-20T14:30:00Z"
    }
  ],
  "metadata": {
    "totalProducts": 1,
    "lastUpdate": "2024-01-20T14:30:00Z",
    "version": "1.0"
  }
}
```

## Implementación de las Capas

### 1. Domain Layer (Meli.Products.Domain)

```
📁 Meli.Products.Domain/
├── 📁 Entities/
│   ├── Product.cs
│   ├── ProductImage.cs
│   ├── ProductReview.cs
│   ├── ProductQuestion.cs
│   └── Seller.cs
├── 📁 ValueObjects/
│   ├── Money.cs
│   ├── Rating.cs
│   ├── ProductId.cs
│   └── SellerId.cs
├── 📁 Aggregates/
│   └── ProductAggregate.cs
├── 📁 Repositories/
│   ├── IProductRepository.cs
│   └── ISellerRepository.cs
├── 📁 DomainEvents/
│   ├── ProductCreatedEvent.cs
│   └── ProductViewedEvent.cs
└── 📁 Common/
    ├── BaseEntity.cs
    ├── IAggregateRoot.cs
    └── DomainEvent.cs
```

**Implementación de Entidades Principales:**

```csharp
// Domain/Entities/Product.cs
public class Product : AggregateRoot<ProductId>
{
    public string Title { get; private set; }
    public string Description { get; private set; }
    public Money Price { get; private set; }
    public ProductCondition Condition { get; private set; }
    public string CategoryId { get; private set; }
    public string CategoryName { get; private set; }
    public string Brand { get; private set; }
    public string Model { get; private set; }
    public string Sku { get; private set; }
    public int AvailableQuantity { get; private set; }
    public int SoldQuantity { get; private set; }
    public ProductStatus Status { get; private set; }
    public bool FreeShipping { get; private set; }
    public string Warranty { get; private set; }
    public SellerId SellerId { get; private set; }
    
    public List<ProductImage> Images { get; private set; } = new();
    public List<ProductAttribute> Attributes { get; private set; } = new();
    public List<ProductQuestion> Questions { get; private set; } = new();
    public ProductReviews Reviews { get; private set; } = new();
    public List<ProductId> RelatedProducts { get; private set; } = new();
    public List<ProductId> ViewedAlsoBought { get; private set; } = new();
    
    public DateTime DateCreated { get; private set; }
    public DateTime LastUpdated { get; private set; }
    
    private Product() : base() { } // Para serialización
    
    public static Product Create(
        string title,
        string description, 
        Money price,
        ProductCondition condition,
        string categoryId,
        string brand,
        SellerId sellerId)
    {
        var productId = ProductId.NewId();
        var product = new Product
        {
            Id = productId,
            Title = title,
            Description = description,
            Price = price,
            Condition = condition,
            CategoryId = categoryId,
            Brand = brand,
            SellerId = sellerId,
            Status = ProductStatus.Active,
            DateCreated = DateTime.UtcNow,
            LastUpdated = DateTime.UtcNow
        };
        
        product.RaiseDomainEvent(new ProductCreatedEvent(productId, title));
        return product;
    }
    
    public void UpdatePrice(Money newPrice)
    {
        if (newPrice.Amount <= 0)
            throw new InvalidOperationException("El precio debe ser mayor a cero");
            
        var oldPrice = Price;
        Price = newPrice;
        LastUpdated = DateTime.UtcNow;
        
        RaiseDomainEvent(new ProductPriceChangedEvent(Id, oldPrice, newPrice));
    }
    
    public void AddQuestion(ProductQuestion question)
    {
        Questions.Add(question);
        LastUpdated = DateTime.UtcNow;
        RaiseDomainEvent(new ProductQuestionAddedEvent(Id, question.Id));
    }
    
    public void RecordView()
    {
        RaiseDomainEvent(new ProductViewedEvent(Id, DateTime.UtcNow));
    }
}

// Domain/ValueObjects/Money.cs
public record Money(decimal Amount, string Currency = "COP")
{
    public static Money Zero => new(0);
    
    public Money Add(Money other)
    {
        if (Currency != other.Currency)
            throw new InvalidOperationException("No se pueden sumar monedas de diferentes divisas");
        
        return new Money(Amount + other.Amount, Currency);
    }
    
    public Money ApplyDiscount(decimal discountPercentage)
    {
        if (discountPercentage < 0 || discountPercentage > 100)
            throw new ArgumentException("El descuento debe estar entre 0 y 100");
            
        var discountAmount = Amount * (discountPercentage / 100);
        return new Money(Amount - discountAmount, Currency);
    }
}

// Domain/ValueObjects/Rating.cs
public record Rating
{
    public decimal Average { get; }
    public int Total { get; }
    public Dictionary<int, int> Distribution { get; }
    
    public Rating(decimal average, int total, Dictionary<int, int> distribution)
    {
        if (average < 0 || average > 5)
            throw new ArgumentException("La calificación promedio debe estar entre 0 y 5");
            
        if (total < 0)
            throw new ArgumentException("El total de calificaciones no puede ser negativo");
            
        Average = Math.Round(average, 1);
        Total = total;
        Distribution = distribution ?? new Dictionary<int, int>();
    }
    
    public static Rating Empty => new(0, 0, new Dictionary<int, int>());
}
```

### 2. Data Layer (Meli.Products.Data)

```
📁 Meli.Products.Data/
├── 📁 Repositories/
│   ├── JsonProductRepository.cs
│   ├── JsonSellerRepository.cs
│   └── UnitOfWork.cs
├── 📁 Services/
│   ├── FileService.cs
│   ├── JsonSerializationService.cs
│   └── CacheService.cs
├── 📁 Configuration/
│   ├── FileStorageOptions.cs
│   └── SerializationSettings.cs
├── 📁 Models/
│   ├── ProductDataModel.cs
│   └── ProductsFileModel.cs
└── Extensions/
    └── ServiceCollectionExtensions.cs
```

**Repositorio JSON Implementation:**

```csharp
// Data/Repositories/JsonProductRepository.cs
public class JsonProductRepository : IProductRepository
{
    private readonly IFileService _fileService;
    private readonly IJsonSerializationService _serializer;
    private readonly ICacheService _cache;
    private readonly FileStorageOptions _options;
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public JsonProductRepository(
        IFileService fileService,
        IJsonSerializationService serializer,
        ICacheService cache,
        IOptions<FileStorageOptions> options)
    {
        _fileService = fileService;
        _serializer = serializer;
        _cache = cache;
        _options = options.Value;
    }

    public async Task<Product?> GetByIdAsync(ProductId id, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"product_{id.Value}";
        
        if (_cache.TryGetValue(cacheKey, out Product? cachedProduct))
            return cachedProduct;

        var products = await GetAllProductsFromFileAsync(cancellationToken);
        var product = products.FirstOrDefault(p => p.Id == id);

        if (product != null)
        {
            _cache.Set(cacheKey, product, TimeSpan.FromMinutes(_options.CacheExpirationMinutes));
        }

        return product;
    }

    public async Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await GetAllProductsFromFileAsync(cancellationToken);
    }

    public async Task<IEnumerable<Product>> GetBySellerIdAsync(SellerId sellerId, CancellationToken cancellationToken = default)
    {
        var products = await GetAllProductsFromFileAsync(cancellationToken);
        return products.Where(p => p.SellerId == sellerId);
    }

    public async Task<IEnumerable<Product>> GetRelatedProductsAsync(ProductId productId, CancellationToken cancellationToken = default)
    {
        var product = await GetByIdAsync(productId, cancellationToken);
        if (product?.RelatedProducts == null || !product.RelatedProducts.Any())
            return Enumerable.Empty<Product>();

        var allProducts = await GetAllProductsFromFileAsync(cancellationToken);
        return allProducts.Where(p => product.RelatedProducts.Contains(p.Id));
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            var fileModel = await GetProductsFileModelAsync(cancellationToken);
            var productModel = MapToDataModel(product);
            
            fileModel.Products.Add(productModel);
            fileModel.Metadata.TotalProducts = fileModel.Products.Count;
            fileModel.Metadata.LastUpdate = DateTime.UtcNow;

            await SaveProductsFileAsync(fileModel, cancellationToken);
            
            _cache.InvalidateByPrefix("product_");
            _cache.InvalidateByPrefix("products_");
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        await _semaphore.WaitAsync(cancellationToken);
        try
        {
            var fileModel = await GetProductsFileModelAsync(cancellationToken);
            var existingIndex = fileModel.Products.FindIndex(p => p.Id == product.Id.Value);
            
            if (existingIndex == -1)
                throw new NotFoundException($"Producto con ID {product.Id.Value} no encontrado");

            fileModel.Products[existingIndex] = MapToDataModel(product);
            fileModel.Metadata.LastUpdate = DateTime.UtcNow;

            await SaveProductsFileAsync(fileModel, cancellationToken);
            
            _cache.Remove($"product_{product.Id.Value}");
            _cache.InvalidateByPrefix("products_");
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private async Task<List<Product>> GetAllProductsFromFileAsync(CancellationToken cancellationToken)
    {
        const string cacheKey = "products_all";
        
        if (_cache.TryGetValue(cacheKey, out List<Product>? cached))
            return cached!;

        if (!await _fileService.ExistsAsync(_options.ProductsFilePath))
        {
            // Crear archivo inicial si no existe
            await InitializeDefaultDataAsync(cancellationToken);
        }

        var fileModel = await GetProductsFileModelAsync(cancellationToken);
        var products = fileModel.Products.Select(MapToDomainModel).ToList();

        _cache.Set(cacheKey, products, TimeSpan.FromMinutes(_options.CacheExpirationMinutes));
        return products;
    }

    private async Task<ProductsFileModel> GetProductsFileModelAsync(CancellationToken cancellationToken)
    {
        var json = await _fileService.ReadAllTextAsync(_options.ProductsFilePath, cancellationToken);
        return _serializer.Deserialize<ProductsFileModel>(json) ?? new ProductsFileModel();
    }

    private async Task SaveProductsFileAsync(ProductsFileModel fileModel, CancellationToken cancellationToken)
    {
        var json = _serializer.Serialize(fileModel);
        await _fileService.WriteAllTextAsync(_options.ProductsFilePath, json, cancellationToken);
    }

    private async Task InitializeDefaultDataAsync(CancellationToken cancellationToken)
    {
        var defaultData = CreateDefaultProductsData();
        await SaveProductsFileAsync(defaultData, cancellationToken);
    }

    private static ProductsFileModel CreateDefaultProductsData()
    {
        // Crear datos de ejemplo basados en MercadoLibre
        var macMini = new ProductDataModel
        {
            Id = "MELI-123456789",
            Title = "Apple Mac Mini M4 16GB RAM 10CPU 256GB SSD 2024",
            Description = "Potente computadora compacta con chip M4 de Apple...",
            // ... más propiedades
        };

        return new ProductsFileModel
        {
            Products = new List<ProductDataModel> { macMini },
            Metadata = new FileMetadata
            {
                TotalProducts = 1,
                LastUpdate = DateTime.UtcNow,
                Version = "1.0"
            }
        };
    }

    private static ProductDataModel MapToDataModel(Product product) 
    {
        return new ProductDataModel
        {
            Id = product.Id.Value,
            Title = product.Title,
            Description = product.Description,
            Price = new PriceDataModel
            {
                Amount = product.Price.Amount,
                Currency = product.Price.Currency
            },
            // ... mapeo completo
        };
    }

    private static Product MapToDomainModel(ProductDataModel model)
    {
        // Mapeo inverso de modelo de datos a entidad de dominio
        // Usar factory method o constructor para crear la entidad
        return Product.Restore(
            ProductId.From(model.Id),
            model.Title,
            model.Description,
            new Money(model.Price.Amount, model.Price.Currency),
            // ... más propiedades
        );
    }
}
```

### 3. API Layer (Meli.Products.API)

```
📁 Meli.Products.API/
├── 📁 Controllers/
│   ├── ProductsController.cs
│   └── SellersController.cs
├── 📁 Features/
│   ├── 📁 Products/
│   │   ├── 📁 Commands/
│   │   │   ├── CreateProductCommand.cs
│   │   │   ├── UpdateProductCommand.cs
│   │   │   └── AddProductQuestionCommand.cs
│   │   └── 📁 Queries/
│   │       ├── GetProductQuery.cs
│   │       ├── GetProductImagesQuery.cs
│   │       ├── GetProductQuestionsQuery.cs
│   │       ├── GetProductReviewsQuery.cs
│   │       └── GetRelatedProductsQuery.cs
├── 📁 DTOs/
│   ├── ProductDto.cs
│   ├── ProductImageDto.cs
│   ├── ProductQuestionDto.cs
│   └── ProductReviewDto.cs
├── 📁 Mappings/
│   └── ProductMappingProfile.cs
├── 📁 Middleware/
│   ├── GlobalExceptionHandler.cs
│   └── RequestLoggingMiddleware.cs
├── 📁 Validators/
│   ├── CreateProductValidator.cs
│   └── UpdateProductValidator.cs
└── Program.cs
```

**Controller Implementation:**

```csharp
// Controllers/ProductsController.cs
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Obtiene los detalles completos de un producto
    /// </summary>
    /// <param name="id">Identificador único del producto</param>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ProductDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDetailDto>> GetProduct(string id)
    {
        var query = new GetProductQuery(id);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene todas las imágenes de un producto
    /// </summary>
    /// <param name="id">Identificador único del producto</param>
    [HttpGet("{id}/images")]
    [ResponseCache(Duration = 3600)]
    [ProducesResponseType(typeof(IEnumerable<ProductImageDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ProductImageDto>>> GetProductImages(string id)
    {
        var query = new GetProductImagesQuery(id);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene las preguntas y respuestas de un producto
    /// </summary>
    /// <param name="id">Identificador único del producto</param>
    /// <param name="page">Número de página</param>
    /// <param name="pageSize">Tamaño de página</param>
    [HttpGet("{id}/questions")]
    [ProducesResponseType(typeof(PagedResult<ProductQuestionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<ProductQuestionDto>>> GetProductQuestions(
        string id, 
        [FromQuery] int page = 1, 
        [FromQuery] int pageSize = 10)
    {
        var query = new GetProductQuestionsQuery(id, page, pageSize);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene las reseñas/opiniones de un producto
    /// </summary>
    /// <param name="id">Identificador único del producto</param>
    /// <param name="page">Número de página</param>
    /// <param name="pageSize">Tamaño de página</param>
    [HttpGet("{id}/reviews")]
    [ProducesResponseType(typeof(PagedResult<ProductReviewDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<ProductReviewDto>>> GetProductReviews(
        string id,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 5)
    {
        var query = new GetProductReviewsQuery(id, page, pageSize);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene productos relacionados
    /// </summary>
    /// <param name="id">Identificador único del producto</param>
    [HttpGet("{id}/related")]
    [ProducesResponseType(typeof(IEnumerable<ProductSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ProductSummaryDto>>> GetRelatedProducts(string id)
    {
        var query = new GetRelatedProductsQuery(id);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Registra una vista del producto
    /// </summary>
    /// <param name="id">Identificador único del producto</param>
    [HttpPost("{id}/view")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> RecordProductView(string id)
    {
        var command = new RecordProductViewCommand(id);
        await _mediator.Send(command);
        return Ok();
    }
}
```

**CQRS Query Implementation:**

```csharp
// Features/Products/Queries/GetProductQuery.cs
public record GetProductQuery(string Id) : IRequest<ProductDetailDto>;

public class GetProductQueryHandler : IRequestHandler<GetProductQuery, ProductDetailDto>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public GetProductQueryHandler(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<ProductDetailDto> Handle(GetProductQuery request, CancellationToken cancellationToken)
    {
        var productId = ProductId.From(request.Id);
        var product = await _productRepository.GetByIdAsync(productId, cancellationToken);

        if (product == null)
            throw new NotFoundException($"Producto con ID {request.Id} no encontrado");

        // Registrar la vista del producto
        product.RecordView();

        return _mapper.Map<ProductDetailDto>(product);
    }
}

// Features/Products/Queries/GetProductImagesQuery.cs
public record GetProductImagesQuery(string ProductId) : IRequest<IEnumerable<ProductImageDto>>;

public class GetProductImagesQueryHandler : IRequestHandler<GetProductImagesQuery, IEnumerable<ProductImageDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public GetProductImagesQueryHandler(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<ProductImageDto>> Handle(GetProductImagesQuery request, CancellationToken cancellationToken)
    {
        var productId = ProductId.From(request.ProductId);
        var product = await _productRepository.GetByIdAsync(productId, cancellationToken);

        if (product == null)
            throw new NotFoundException($"Producto con ID {request.ProductId} no encontrado");

        return _mapper.Map<IEnumerable<ProductImageDto>>(product.Images);
    }
}
```

## Flujo de API Secuencia

```mermaid
sequenceDiagram
    participant C as Cliente
    participant API as ProductsController
    participant M as MediatR
    participant QH as QueryHandler
    participant R as Repository
    participant FS as FileService
    participant Cache as CacheService

    Note over C,Cache: Flujo GetProduct con Cache
    C->>API: GET /api/products/{id}
    API->>M: Send GetProductQuery
    M->>QH: Handle GetProductQuery
    QH->>R: GetByIdAsync(productId)
    
    R->>Cache: TryGetValue(cacheKey)
    alt Cache Hit
        Cache-->>R: Product (cached)
        R-->>QH: Product
    else Cache Miss
        R->>FS: ReadAllTextAsync(filePath)
        FS-->>R: JSON string
        R->>R: Deserialize & Filter
        R->>Cache: Set(cacheKey, product)
        R-->>QH: Product
    end
    
    QH->>QH: product.RecordView()
    QH-->>M: ProductDetailDto
    M-->>API: ProductDetailDto
    API-->>C: 200 OK + ProductDetailDto

    Note over C,Cache: Flujo AddQuestion
    C->>API: POST /api/products/{id}/questions
    API->>M: Send AddProductQuestionCommand
    M->>QH: Handle AddProductQuestionCommand
    QH->>R: GetByIdAsync(productId)
    QH->>QH: product.AddQuestion()
    QH->>R: UpdateAsync(product)
    R->>FS: WriteAllTextAsync(JSON)
    R->>Cache: InvalidateByPrefix("product_")
    QH-->>M: Success
    M-->>API: Success
    API-->>C: 201 Created
```

## Manejo de Errores

```csharp
// Middleware/GlobalExceptionHandler.cs
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Excepción no controlada: {Message}", exception.Message);

        var problemDetails = exception switch
        {
            ValidationException validationException => CreateValidationProblem(validationException),
            NotFoundException notFoundException => CreateNotFoundProblem(notFoundException),
            InvalidOperationException invalidOpException => CreateBadRequestProblem(invalidOpException),
            FileNotFoundException fileException => CreateServiceUnavailableProblem(fileException),
            JsonException jsonException => CreateBadRequestProblem("Error en formato de datos", jsonException),
            _ => CreateInternalServerErrorProblem()
        };

        problemDetails.Instance = httpContext.Request.Path;
        problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;
        problemDetails.Extensions["timestamp"] = DateTime.UtcNow;

        httpContext.Response.StatusCode = problemDetails.Status ?? 500;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }

    private static ValidationProblemDetails CreateValidationProblem(ValidationException exception)
    {
        var problemDetails = new ValidationProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Error de Validación",
            Detail = "Se encontraron uno o más errores de validación"
        };

        foreach (var error in exception.Errors)
        {
            problemDetails.Errors.TryAdd(error.PropertyName, new[] { error.ErrorMessage });
        }

        return problemDetails;
    }

    private static ProblemDetails CreateNotFoundProblem(NotFoundException exception)
    {
        return new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Recurso No Encontrado",
            Detail = exception.Message
        };
    }
    
    // Más métodos helper...
}
```

## Estrategia de Testing

### Tests de Unidad con XUnit

```csharp
// test/Meli.Products.API.UnitTests/Domain/Entities/ProductTests.cs
public class ProductTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateProduct()
    {
        // Arrange
        var title = "iPhone 15 Pro Max";
        var description = "El iPhone más avanzado";
        var price = new Money(4500000, "COP");
        var sellerId = SellerId.NewId();

        // Act
        var product = Product.Create(
            title, 
            description, 
            price, 
            ProductCondition.New, 
            "MLA1055",
            "Apple",
            sellerId);

        // Assert
        product.Should().NotBeNull();
        product.Title.Should().Be(title);
        product.Price.Should().Be(price);
        product.Status.Should().Be(ProductStatus.Active);
        product.DomainEvents.Should().HaveCount(1);
        product.DomainEvents.First().Should().BeOfType<ProductCreatedEvent>();
    }

    [Fact]
    public void UpdatePrice_WithValidPrice_ShouldUpdateAndRaiseEvent()
    {
        // Arrange
        var product = CreateTestProduct();
        var newPrice = new Money(5000000, "COP");

        // Act
        product.UpdatePrice(newPrice);

        // Assert
        product.Price.Should().Be(newPrice);
        product.LastUpdated.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        product.DomainEvents.Should().Contain(e => e is ProductPriceChangedEvent);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1000)]
    public void UpdatePrice_WithInvalidPrice_ShouldThrowException(decimal amount)
    {
        // Arrange
        var product = CreateTestProduct();
        var invalidPrice = new Money(amount, "COP");

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => product.UpdatePrice(invalidPrice));
    }

    private static Product CreateTestProduct()
    {
        return Product.Create(
            "Test Product",
            "Test Description", 
            new Money(1000000, "COP"),
            ProductCondition.New,
            "MLA1055",
            "TestBrand",
            SellerId.NewId());
    }
}

// test/Meli.Products.API.UnitTests/Features/Products/GetProductQueryHandlerTests.cs
public class GetProductQueryHandlerTests
{
    private readonly Mock<IProductRepository> _repositoryMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly GetProductQueryHandler _handler;

    public GetProductQueryHandlerTests()
    {
        _repositoryMock = new Mock<IProductRepository>();
        _mapperMock = new Mock<IMapper>();
        _handler = new GetProductQueryHandler(_repositoryMock.Object, _mapperMock.Object);
    }

    [Fact]
    public async Task Handle_WhenProductExists_ReturnsProductDetailDto()
    {
        // Arrange
        var productId = "MELI-123456";
        var query = new GetProductQuery(productId);
        var product = CreateTestProduct(productId);
        var expectedDto = new ProductDetailDto { Id = productId, Title = product.Title };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(It.IsAny<ProductId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        _mapperMock
            .Setup(m => m.Map<ProductDetailDto>(product))
            .Returns(expectedDto);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(productId);
        result.Title.Should().Be(product.Title);

        _repositoryMock.Verify(r => r.GetByIdAsync(
            It.Is<ProductId>(id => id.Value == productId), 
            It.IsAny<CancellationToken>()), Times.Once);

        product.DomainEvents.Should().Contain(e => e is ProductViewedEvent);
    }

    [Fact]
    public async Task Handle_WhenProductNotExists_ThrowsNotFoundException()
    {
        // Arrange
        var productId = "NONEXISTENT";
        var query = new GetProductQuery(productId);

        _repositoryMock
            .Setup(r => r.GetByIdAsync(It.IsAny<ProductId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => 
            _handler.Handle(query, CancellationToken.None));
    }
}
```

### Tests de Integración

```csharp
// test/Meli.Products.API.IntegrationTests/Controllers/ProductsControllerTests.cs
[Collection("IntegrationTests")]
public class ProductsControllerTests : IClassFixture<WebApplicationFactory<Program>>, IAsyncDisposable
{
    private readonly HttpClient _client;
    private readonly string _testDataPath;

    public ProductsControllerTests(WebApplicationFactory<Program> factory)
    {
        _testDataPath = Path.Combine(Path.GetTempPath(), $"meli_test_{Guid.NewGuid()}");
        Directory.CreateDirectory(_testDataPath);

        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((context, config) =>
            {
                config.AddInMemoryCollection(new[]
                {
                    new KeyValuePair<string, string>("FileStorage:BasePath", _testDataPath),
                    new KeyValuePair<string, string>("FileStorage:ProductsFilePath", 
                        Path.Combine(_testDataPath, "products.json"))
                });
            });
        }).CreateClient();
    }

    [Fact]
    public async Task GetProduct_WhenProductExists_ReturnsProductWithMercadoLibreStructure()
    {
        // Arrange
        await SeedTestData();
        var productId = "MELI-123456789";

        // Act
        var response = await _client.GetAsync($"/api/products/{productId}");

        // Assert
        response.EnsureSuccessStatusCode();
        response.Content.Headers.ContentType?.MediaType.Should().Be("application/json");

        var product = await response.Content.ReadFromJsonAsync<ProductDetailDto>();
        
        product.Should().NotBeNull();
        product!.Id.Should().Be(productId);
        product.Title.Should().Contain("Mac Mini M4");
        product.Price.Should().NotBeNull();
        product.Price.Currency.Should().Be("COP");
        product.Images.Should().NotBeEmpty();
        product.Seller.Should().NotBeNull();
        product.Reviews.Should().NotBeNull();
        product.Attributes.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetProductImages_WhenProductExists_ReturnsImagesCollection()
    {
        // Arrange
        await SeedTestData();
        var productId = "MELI-123456789";

        // Act
        var response = await _client.GetAsync($"/api/products/{productId}/images");

        // Assert
        response.EnsureSuccessStatusCode();
        
        var images = await response.Content.ReadFromJsonAsync<List<ProductImageDto>>();
        images.Should().NotBeEmpty();
        images!.Should().HaveCountGreaterThan(0);
        images.First().Url.Should().NotBeNullOrEmpty();
        images.Should().Contain(img => img.IsPrimary == true);
    }

    [Fact]
    public async Task GetProductQuestions_ReturnsPagedResults()
    {
        // Arrange
        await SeedTestData();
        var productId = "MELI-123456789";

        // Act
        var response = await _client.GetAsync($"/api/products/{productId}/questions?page=1&pageSize=5");

        // Assert
        response.EnsureSuccessStatusCode();
        
        var pagedResult = await response.Content.ReadFromJsonAsync<PagedResult<ProductQuestionDto>>();
        pagedResult.Should().NotBeNull();
        pagedResult!.Items.Should().NotBeEmpty();
        pagedResult.PageSize.Should().Be(5);
        pagedResult.Page.Should().Be(1);
    }

    [Fact]
    public async Task GetProduct_WhenProductNotExists_ReturnsNotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/products/NONEXISTENT");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        
        var problemDetails = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        problemDetails.Should().NotBeNull();
        problemDetails!.Title.Should().Be("Recurso No Encontrado");
        problemDetails.Status.Should().Be(404);
    }

    private async Task SeedTestData()
    {
        var testData = CreateMercadoLibreTestData();
        var json = JsonSerializer.Serialize(testData, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        });

        var filePath = Path.Combine(_testDataPath, "products.json");
        await File.WriteAllTextAsync(filePath, json);
    }

    private static ProductsFileModel CreateMercadoLibreTestData()
    {
        return new ProductsFileModel
        {
            Products = new List<ProductDataModel>
            {
                new()
                {
                    Id = "MELI-123456789",
                    Title = "Apple Mac Mini M4 16GB RAM 10CPU 256GB SSD 2024",
                    Description = "Potente computadora compacta...",
                    Price = new PriceDataModel { Amount = 2899000, Currency = "COP" },
                    Brand = "Apple",
                    Model = "Mac Mini M4",
                    CategoryId = "MLA1652",
                    AvailableQuantity = 15,
                    SoldQuantity = 127,
                    FreeShipping = true,
                    Images = new List<ProductImageDataModel>
                    {
                        new() { Id = "img-001", Url = "https://example.com/img1.jpg", IsPrimary = true },
                        new() { Id = "img-002", Url = "https://example.com/img2.jpg", IsPrimary = false }
                    },
                    Seller = new SellerDataModel
                    {
                        Id = "SELLER123",
                        Nickname = "APPLE_OFICIAL",
                        IsOfficialStore = true,
                        Rating = new RatingDataModel { Average = 4.8m, Total = 15847 }
                    },
                    Questions = new List<ProductQuestionDataModel>
                    {
                        new()
                        {
                            Id = "Q123456",
                            Text = "¿Incluye teclado y mouse?",
                            DateCreated = DateTime.UtcNow.AddDays(-2),
                            Status = "ANSWERED",
                            Answer = new ProductAnswerDataModel
                            {
                                Text = "No incluye, se venden por separado",
                                DateCreated = DateTime.UtcNow.AddDays(-2).AddHours(1)
                            }
                        }
                    }
                }
            },
            Metadata = new FileMetadata
            {
                TotalProducts = 1,
                LastUpdate = DateTime.UtcNow,
                Version = "1.0"
            }
        };
    }

    public async ValueTask DisposeAsync()
    {
        if (Directory.Exists(_testDataPath))
        {
            Directory.Delete(_testDataPath, recursive: true);
        }
    }
}
```

## Configuración de Servicios

```csharp
// Program.cs
var builder = WebApplication.CreateBuilder(args);

// Configuración de servicios básicos
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// MediatR para CQRS
builder.Services.AddMediatR(cfg => 
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

// AutoMapper para DTOs
builder.Services.AddAutoMapper(typeof(Program).Assembly);

// Configuración de almacenamiento en archivos
builder.Services.Configure<FileStorageOptions>(
    builder.Configuration.GetSection(FileStorageOptions.SectionName));

// Servicios de dominio y datos
builder.Services.AddScoped<IProductRepository, JsonProductRepository>();
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IJsonSerializationService, JsonSerializationService>();
builder.Services.AddSingleton<ICacheService, MemoryCacheService>();

// Validación con FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();

// Manejo de errores
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Documentación con Swagger
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "Meli Products API", 
        Version = "v1",
        Description = "API de catálogo de productos inspirada en MercadoLibre con Clean Architecture y CQRS"
    });

    c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, 
        $"{Assembly.GetExecutingAssembly().GetName().Name}.xml"));

    // Ejemplos de respuesta para Swagger
    c.SchemaFilter<SwaggerExamplesSchemaFilter>();
});

// Cache en memoria
builder.Services.AddMemoryCache();

// Logging estructurado
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

// Pipeline de middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => 
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Meli Products API V1");
        c.RoutePrefix = string.Empty; // Swagger en la raíz
    });
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseAuthorization();

// Middleware personalizado para logging de requests
app.UseMiddleware<RequestLoggingMiddleware>();

app.MapControllers();

// Health check básico
app.MapGet("/health", () => Results.Ok(new { Status = "Healthy", Timestamp = DateTime.UtcNow }));

app.Run();
```

## Beneficios de Esta Arquitectura

### ✅ Ventajas Técnicas

1. **Mantenibilidad**: Separación clara de responsabilidades en 3 capas lógicas
2. **Testabilidad**: Fácil creación de pruebas unitarias y de integración
3. **Escalabilidad**: CQRS permite optimizar lecturas y escrituras independientemente
4. **Flexibilidad**: Almacenamiento en archivos JSON facilita despliegue sin bases de datos
5. **Demostración de Patrones**: Muestra conocimiento sólido de arquitecturas modernas

### 🎯 Casos de Uso Ideales

**Perfecto para:**
- Demostraciones técnicas y entrevistas de desarrollo
- Proyectos que requieren rápida configuración sin infraestructura compleja
- Aplicaciones con lógica de negocio rica que necesita modelado de dominio
- Sistemas que priorizan la separación de responsabilidades
- Equipos que quieren adoptar patrones de arquitectura limpia

**Considerar alternativas para:**
- Aplicaciones CRUD simples sin lógica de negocio compleja
- Sistemas con requerimientos de alta concurrencia extrema
- Aplicaciones que necesitan transacciones ACID complejas

### 📋 Lista de Verificación para Implementación

- [x] Estructura de proyecto de 3 capas + tests
- [x] Modelo de dominio rico inspirado en MercadoLibre
- [x] Implementación CQRS con MediatR
- [x] Repositorio JSON con cache y concurrencia
- [x] API REST completa con documentación Swagger
- [x] Manejo robusto de errores
- [x] Pruebas unitarias e integración con XUnit
- [x] Configuración de servicios con DI nativo de .NET
- [x] Logging y monitoreo básico

## Conclusión

Esta arquitectura proporciona una base sólida para construir aplicaciones .NET modernas y mantenibles. La combinación de Clean Architecture simplificada, patrones CQRS y almacenamiento basado en archivos ofrece un excelente balance entre la integridad arquitectónica y la simplicidad de implementación práctica.

El diseño demuestra principios clave de ingeniería de software mientras proporciona un sistema funcional que puede ser fácilmente extendido y mantenido por equipos de desarrollo, perfecto para defenderse ante otros desarrolladores en procesos de evaluación técnica.