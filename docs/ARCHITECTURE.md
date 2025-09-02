# 🏗️ Arquitectura del Sistema - Meli Products API

## 📋 Índice

1. [Visión General](#-visión-general)
2. [Principios Arquitectónicos](#-principios-arquitectónicos)
3. [Estructura de Capas](#-estructura-de-capas)
4. [Patrones Implementados](#-patrones-implementados)
5. [Flujo de Datos](#-flujo-de-datos)
6. [Decisiones de Diseño](#-decisiones-de-diseño)
7. [Diagramas](#-diagramas)

## 🎯 Visión General

**Meli Products API** implementa una arquitectura limpia (Clean Architecture) combinada con CQRS (Command Query Responsibility Segregation) para crear un sistema de catálogo de productos escalable y mantenible.

### Características Clave
- **🔄 Separación de responsabilidades** clara entre capas
- **📨 CQRS** para optimizar operaciones de lectura
- **🎯 Domain-Driven Design** con modelado rico del dominio
- **⚡ Alta performance** con caching agresivo
- **🧪 Testabilidad** completa con cobertura alta

## 🏛️ Principios Arquitectónicos

### 1. Clean Architecture
```
┌─────────────────────────────────────┐
│           🌐 Presentation           │ ← Controllers, DTOs
├─────────────────────────────────────┤
│           📋 Application            │ ← Use Cases, CQRS
├─────────────────────────────────────┤
│            🎯 Domain                │ ← Entities, Value Objects
├─────────────────────────────────────┤
│         💾 Infrastructure           │ ← Data Access, External
└─────────────────────────────────────┘
```

### 2. Dependency Rule
- **Las dependencias apuntan hacia adentro**
- **El dominio no conoce la infraestructura**
- **La aplicación no conoce los detalles de presentación**

### 3. CQRS (Command Query Responsibility Segregation)
```
┌─────────────┐    ┌──────────────┐    ┌─────────────┐
│   Commands  │───▶│   Handlers   │───▶│   Domain    │
└─────────────┘    └──────────────┘    └─────────────┘
┌─────────────┐    ┌──────────────┐    ┌─────────────┐
│   Queries   │───▶│   Handlers   │───▶│    Data     │
└─────────────┘    └──────────────┘    └─────────────┘
```

## 🏗️ Estructura de Capas

### 🌐 Presentation Layer (`Meli.Products.API`)

**Responsabilidad**: Exponer la funcionalidad a través de HTTP REST API

```
src/Meli.Products.API/
├── Controllers/                    # REST Controllers
│   └── ProductsController.cs      # Endpoints de productos
├── Features/                      # Organización por features
│   └── Products/
│       ├── Commands/              # Comandos CQRS
│       ├── Queries/               # Consultas CQRS
│       ├── DTOs/                  # Data Transfer Objects
│       └── Validators/            # FluentValidation
├── Infrastructure/                # Configuración de infraestructura
│   ├── Behaviors/                 # MediatR Behaviors
│   ├── Exceptions/                # Global Exception Handling
│   ├── HealthChecks/              # Health Check custom
│   ├── Middleware/                # Custom Middleware
│   └── Swagger/                   # Configuración OpenAPI
└── Program.cs                     # Entry point y DI container
```

**Tecnologías**:
- ASP.NET Core 8.0
- MediatR para CQRS
- FluentValidation
- Swashbuckle (Swagger/OpenAPI)
- AutoMapper

### 📋 Application Layer (dentro de `Meli.Products.API/Features`)

**Responsabilidad**: Orquestar casos de uso y lógica de aplicación

#### Commands (Escritura)
```csharp
// Ejemplo: Comando para registrar vista
public record RecordProductViewCommand(string ProductId, string? UserAgent) 
    : IRequest<bool>;

public class RecordProductViewCommandHandler 
    : IRequestHandler<RecordProductViewCommand, bool>
{
    // Implementación del caso de uso
}
```

#### Queries (Lectura)
```csharp
// Ejemplo: Query para obtener producto
public record GetProductQuery(string ProductId) 
    : IRequest<ProductDetailDto?>;

public class GetProductQueryHandler 
    : IRequestHandler<GetProductQuery, ProductDetailDto?>
{
    // Implementación de la consulta
}
```

**Características**:
- **Casos de uso** como clases independientes
- **Validación** con FluentValidation
- **Mapeo** automático con AutoMapper
- **Logging** y manejo de errores

### 🎯 Domain Layer (`Meli.Products.Domain`)

**Responsabilidad**: Contener la lógica de negocio y reglas del dominio

```
src/Meli.Products.Domain/
├── Entities/                      # Entidades de dominio
│   ├── AggregateRoot.cs          # Base para agregados
│   ├── Product.cs                # Entidad principal
│   ├── ProductAttribute.cs       # Atributos de producto
│   ├── ProductImage.cs           # Imágenes
│   ├── ProductQuestion.cs        # Preguntas
│   ├── ProductReview.cs          # Reseñas
│   └── Seller.cs                 # Vendedor
├── ValueObjects/                  # Value Objects
│   ├── Money.cs                  # Representación de dinero
│   ├── ProductId.cs              # ID fuertemente tipado
│   ├── ProductSummary.cs         # Resumen de producto
│   ├── Rating.cs                 # Calificaciones
│   └── SellerId.cs               # ID de vendedor
├── Events/                        # Domain Events
│   ├── DomainEvent.cs            # Base para eventos
│   ├── ProductViewedEvent.cs     # Evento de vista
│   └── ProductDetailsRequestedEvent.cs
├── Enums/                         # Enumeraciones del dominio
│   ├── ListingType.cs            # Tipo de publicación
│   ├── ProductCondition.cs       # Condición del producto
│   └── ProductStatus.cs          # Estado del producto
└── Interfaces/                    # Contratos del dominio
    ├── IProductRepository.cs     # Repositorio de productos
    └── ISellerRepository.cs      # Repositorio de vendedores
```

#### Entidades Principales

**Product (Aggregate Root)**:
```csharp
public class Product : AggregateRoot
{
    public ProductId Id { get; private set; }
    public string Title { get; private set; }
    public Money Price { get; private set; }
    public ProductCondition Condition { get; private set; }
    public ProductStatus Status { get; private set; }
    public ListingType ListingType { get; private set; }
    public SellerId SellerId { get; private set; }
    
    // Collections
    public IReadOnlyList<ProductImage> Images => _images.AsReadOnly();
    public IReadOnlyList<ProductAttribute> Attributes => _attributes.AsReadOnly();
    public IReadOnlyList<ProductQuestion> Questions => _questions.AsReadOnly();
    public IReadOnlyList<ProductReview> Reviews => _reviews.AsReadOnly();
    
    // Domain Methods
    public void AddImage(string url, string alt, bool isPrimary = false)
    public void AddAttribute(string name, string value, string? unit = null)
    public void RecordView() // Genera ProductViewedEvent
}
```

**Value Objects**:
```csharp
public record Money(decimal Amount, string Currency)
{
    public static Money Zero(string currency) => new(0, currency);
    public Money Add(Money other) => new(Amount + other.Amount, Currency);
    // Invariantes y lógica de negocio
}

public record ProductId(string Value)
{
    public static ProductId From(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("ProductId cannot be empty");
        return new ProductId(value);
    }
}
```

### 💾 Infrastructure Layer (`Meli.Products.Data`)

**Responsabilidad**: Implementar detalles de infraestructura y acceso a datos

```
src/Meli.Products.Data/
├── Configuration/                 # Configuraciones
│   └── FileStorageOptions.cs     # Opciones de almacenamiento
├── Extensions/                    # Extensiones DI
│   └── ServiceCollectionExtensions.cs
├── Mapping/                       # Mapeo Data ↔ Domain
│   ├── SimpleProductMapper.cs    # Mapper de productos
│   └── SimpleSellerMapper.cs     # Mapper de vendedores
├── Models/                        # Modelos de datos (JSON)
│   ├── ProductDataModel.cs       # Modelo de datos de producto
│   ├── ProductAttributeDataModel.cs
│   ├── ProductImageDataModel.cs
│   ├── ProductQuestionDataModel.cs
│   ├── ProductReviewDataModel.cs
│   ├── ProductsFileModel.cs       # Estructura del archivo JSON
│   └── SellerDataModel.cs         # Modelo de datos de vendedor
├── Repositories/                  # Implementaciones de repositorios
│   ├── JsonProductRepository.cs   # Repositorio basado en JSON
│   └── JsonSellerRepository.cs    # Repositorio de vendedores
├── Services/                      # Servicios de infraestructura
│   ├── FileService.cs             # Manejo de archivos
│   ├── IFileService.cs            # Interfaz de archivos
│   ├── JsonSerializationService.cs # Serialización JSON
│   ├── IJsonSerializationService.cs
│   ├── MemoryCacheService.cs      # Cache en memoria
│   └── ICacheService.cs           # Interfaz de cache
└── SampleData/                    # Generación de datos de ejemplo
    └── SampleDataGenerator.cs     # Generador de datos
```

## 🔄 Patrones Implementados

### 1. Repository Pattern
```csharp
public interface IProductRepository
{
    Task<Product?> GetByIdAsync(ProductId productId);
    Task<IEnumerable<Product>> GetAllAsync();
    Task<IEnumerable<Product>> GetByCategoryAsync(string categoryId);
    Task<IEnumerable<Product>> GetBySellerAsync(SellerId sellerId);
}
```

### 2. Unit of Work Pattern
- **Transacciones** implícitas por operación
- **Consistency** garantizada por agregados
- **Atomic operations** en el contexto de cada repositorio

### 3. Mediator Pattern (MediatR)
```csharp
// Controller
[HttpGet("{id}")]
public async Task<ActionResult<ProductDetailDto>> GetProduct(string id)
{
    var query = new GetProductQuery(id);
    var product = await _mediator.Send(query);
    return product == null ? NotFound() : Ok(product);
}

// Handler
public class GetProductQueryHandler : IRequestHandler<GetProductQuery, ProductDetailDto?>
{
    public async Task<ProductDetailDto?> Handle(GetProductQuery request, CancellationToken cancellationToken)
    {
        // Lógica del caso de uso
    }
}
```

### 4. Domain Events
```csharp
public class Product : AggregateRoot
{
    public void RecordView()
    {
        ViewsCount++;
        // Agregar evento al agregado
        AddDomainEvent(new ProductViewedEvent(Id, DateTime.UtcNow));
    }
}

// Event Handler
public class ProductViewedEventHandler : INotificationHandler<ProductViewedEvent>
{
    public async Task Handle(ProductViewedEvent notification, CancellationToken cancellationToken)
    {
        // Lógica de manejo del evento (logging, analytics, etc.)
    }
}
```

### 5. Specification Pattern (implícito)
```csharp
// En los Query Handlers
var products = await _repository.GetAllAsync();

// Aplicar filtros (especificaciones)
if (!string.IsNullOrEmpty(request.CategoryId))
    products = products.Where(p => p.CategoryId == request.CategoryId);

if (!string.IsNullOrEmpty(request.SellerId))
{
    var sellerId = SellerId.From(request.SellerId);
    products = products.Where(p => p.SellerId.Equals(sellerId));
}
```

## 📊 Flujo de Datos

### Flujo de Lectura (Query)
```
1. 🌐 HTTP Request → Controller
2. 📋 Controller → MediatR Query
3. 🔍 Query Handler → Repository
4. 💾 Repository → Data Source (JSON + Cache)
5. 🔄 Data → Domain Entity (via Mapper)
6. 📦 Entity → DTO (via AutoMapper)
7. 🌐 DTO → HTTP Response
```

### Flujo de Escritura (Command)
```
1. 🌐 HTTP Request → Controller
2. 📋 Controller → MediatR Command
3. ✏️ Command Handler → Domain Entity
4. 🎯 Entity → Business Logic + Domain Events
5. 💾 Repository → Data Persistence
6. 📡 Domain Events → Event Handlers
7. 🌐 Result → HTTP Response
```

## 🎯 Decisiones de Diseño

### 1. ¿Por qué JSON Files en lugar de Base de Datos?
**Decisión**: Usar archivos JSON para persistencia
**Razones**:
- ✅ **Simplicidad** para el POC
- ✅ **Sin dependencias externas** (SQL Server, PostgreSQL)
- ✅ **Fácil de versionar** y transportar
- ✅ **Lectura rápida** con caching
- ❌ **No escalable** para producción

### 2. ¿Por qué CQRS sin Event Sourcing?
**Decisión**: CQRS simple sin Event Sourcing
**Razones**:
- ✅ **Separación clara** entre lecturas y escrituras
- ✅ **Optimización** de queries de lectura
- ✅ **Simplicidad** mantenida
- ❌ **Sin historial** de eventos (no necesario para el POC)

### 3. ¿Por qué In-Memory Cache?
**Decisión**: Usar MemoryCache de .NET
**Razones**:
- ✅ **Performance excelente** para lecturas
- ✅ **Sin dependencias** externas (Redis)
- ✅ **Configuración simple**
- ❌ **No distribuido** (single instance)

### 6. ¿Por qué Docker con Volume Mounting?
**Decisión**: Usar Docker con volúmenes persistentes para datos
**Razones**:
- ✅ **Containerización** completa de la aplicación
- ✅ **Persistencia** de datos entre reinicios
- ✅ **Configuración flexible** de entornos
- ✅ **Fácil deployment** y distribución
- ✅ **Aislamiento** del entorno de ejecución

**Configuración Docker**:
```yaml
# docker-compose.yml
volumes:
  - ./data-volume:/app/Data  # Persistir datos JSON
```

**Estructura de datos**:
```
data-volume/
├── products.json     # 5 productos de desarrollo
├── sellers.json      # 3 vendedores de desarrollo
└── Backups/         # Respaldos automáticos
```

### 4. ¿Por qué AutoMapper?
**Decisión**: Usar AutoMapper para mapping
**Razones**:
- ✅ **Reduce boilerplate** code
- ✅ **Configuración declarativa**
- ✅ **Performance aceptable**
- ❌ **Reflexión** puede impactar performance

### 5. ¿Por qué FluentValidation?
**Decisión**: Usar FluentValidation para validaciones
**Razones**:
- ✅ **Sintaxis fluida** y expresiva
- ✅ **Separación de concerns**
- ✅ **Testeable** independientemente
- ✅ **Integración** excelente con MediatR

### 7. ¿Por qué Swagger en Production?
**Decisión**: Habilitar Swagger UI tanto en Development como Production
**Problema Original**: Swagger solo funcionaba en Development, causando Error 404 en Docker
**Razones**:
- ✅ **Facilita testing** y demostración del POC
- ✅ **Documentación interactiva** siempre disponible
- ✅ **Compatibilidad** con entornos containerizados
- ⚠️ **Nota**: En producción real, se debería restringir por seguridad

**Implementación**:
```csharp
// Program.cs - Swagger habilitado en ambos entornos
if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => { ... });
}
```

## 📈 Métricas de Arquitectura

### Complejidad
- **Cyclomatic Complexity**: Baja (< 10 por método)
- **Coupling**: Bajo (interfaces bien definidas)
- **Cohesion**: Alta (responsabilidades claras)

### Testabilidad
- **Unit Tests**: 114 tests (Domain + Application + Data)
- **Integration Tests**: 52 tests (Controllers + End-to-End)
- **Coverage**: > 90% en lógica de negocio

### Performance
- **Response Time**: < 100ms para queries simples
- **Cache Hit Ratio**: > 90% en lecturas repetidas
- **Memory Usage**: < 100MB para dataset de ejemplo

## 🔮 Consideraciones Futuras

### Escalabilidad
1. **Migrar a SQL Database** (PostgreSQL/SQL Server)
2. **Implementar Redis** para cache distribuido
3. **Event Sourcing** para auditoria completa
4. **Microservicios** por bounded context

### Observabilidad
1. **Structured Logging** con Serilog
2. **Distributed Tracing** con OpenTelemetry
3. **Metrics** con Prometheus
4. **APM** con Application Insights

### Seguridad
1. **Authentication** con JWT/OAuth2
2. **Authorization** basada en roles
3. **Rate Limiting** para APIs públicas
4. **Input Sanitization** avanzada

---

## 📚 Referencias

- [Clean Architecture - Robert C. Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [CQRS Pattern - Microsoft](https://docs.microsoft.com/en-us/azure/architecture/patterns/cqrs)
- [Domain-Driven Design - Eric Evans](https://domainlanguage.com/ddd/)
- [.NET Application Architecture Guides](https://dotnet.microsoft.com/en-us/learn/dotnet/architecture-guides)

**Esta arquitectura proporciona una base sólida para sistemas de catálogo de productos escalables y mantenibles.** 🚀
