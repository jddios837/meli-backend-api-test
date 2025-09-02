# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Common Development Commands

### Building and Running
```bash
# Restore dependencies
dotnet restore

# Run the application (from root directory)
dotnet run --project src/Meli.Products.API

# Run with specific profile
dotnet run --project src/Meli.Products.API --launch-profile "Meli.Products.API: https"

# Build for release
dotnet publish src/Meli.Products.API -c Release -o ./publish
```

### Testing
```bash
# Run all tests
dotnet test

# Run unit tests only
dotnet test test/Meli.Products.API.UnitTests

# Run integration tests only  
dotnet test test/Meli.Products.API.IntegrationTests

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test class
dotnet test --filter "ClassName=ProductsControllerTests"

# Run specific test method
dotnet test --filter "MethodName=GetProduct_WithValidId_ReturnsProduct"
```

### Build and Validation
```bash
# Clean build
dotnet clean && dotnet build

# Build solution
dotnet build Meli.Products.API.sln
```

### Docker and Deployment
```bash
# Build Docker image
docker build -t meli-products-api .

# Run with docker-compose
docker-compose up -d

# Deploy using scripts
./scripts/deploy.ps1  # Windows
./scripts/deploy.sh   # Linux/macOS
```

## Architecture Overview

This is a **Clean Architecture** implementation of a MercadoLibre-style product catalog API built with .NET 8, following **CQRS** patterns.

### Core Architectural Principles
- **Clean Architecture**: Dependency rule enforced, domain doesn't depend on infrastructure
- **CQRS**: Command Query Responsibility Segregation for optimized read operations
- **Domain-Driven Design**: Rich domain model with entities, value objects, and domain events
- **Repository Pattern**: Data access abstraction in domain layer
- **Feature-based Organization**: Code organized by business feature, not technical layer

### Project Structure
- **src/Meli.Products.API**: Web API layer (Controllers, Features, Infrastructure)
  - `Features/Products/`: CQRS queries/commands organized by feature
  - `Infrastructure/`: Cross-cutting concerns (middleware, exception handling, health checks)
- **src/Meli.Products.Domain**: Domain layer (Entities, Value Objects, Domain Events)
  - Core business logic and domain rules
  - No dependencies on external layers
- **src/Meli.Products.Data**: Data access layer (Repositories, Models, Services)
  - JSON file-based storage for POC
  - Caching and serialization services
- **test/Meli.Products.API.UnitTests**: Unit tests (114 tests covering domain, application, data)
- **test/Meli.Products.API.IntegrationTests**: Integration tests (52 tests for controllers and endpoints)

### Technology Stack
- **.NET 8** with ASP.NET Core
- **MediatR** for CQRS implementation and pipeline behaviors
- **AutoMapper** for object mapping between layers
- **FluentValidation** for request validation in pipeline
- **System.Text.Json** for JSON serialization (optimized)
- **xUnit + FluentAssertions + Moq + AutoFixture** for comprehensive testing
- **JSON file storage** (not database - this is a POC demonstrating architecture)

### Key Patterns Implemented

#### CQRS Pattern
- **Queries**: Read operations in `Features/Products/Queries/`
- **Commands**: Write operations in `Features/Products/Commands/` (limited to analytics)
- **Handlers**: Each query/command has dedicated handler
- **Pipeline Behaviors**: Validation and logging via MediatR

#### Domain-Driven Design
- **Aggregate Root**: `Product` entity as main aggregate
- **Value Objects**: `Money`, `ProductId`, `SellerId`, `Rating` with business rules
- **Domain Events**: `ProductViewedEvent`, `ProductDetailsRequestedEvent`
- **Entities**: Rich domain models with business behavior

#### Repository Pattern
```csharp
public interface IProductRepository
{
    Task<Product?> GetByIdAsync(ProductId productId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Product>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Product>> GetByCategoryAsync(string categoryId, CancellationToken cancellationToken = default);
}
```

### Data Storage and Caching
- **Primary Storage**: JSON files (`src/Meli.Products.API/Data/products.json`, `sellers.json`)
- **Caching Strategy**: Aggressive in-memory caching with 30-minute expiration
- **Cache Keys**: Structured keys with invalidation patterns
- **Thread Safety**: All repository operations are thread-safe for concurrent reads
- **Sample Data**: 5 realistic products with complete data (MLB123456789, MLB987654321, MLB456789123, MLB789123456, MLB321654987)

### API Design
- **REST Endpoints**: Following RESTful conventions
- **Read-Only Operations**: Only GET endpoints implemented (POC focus)
- **Swagger Documentation**: Complete OpenAPI documentation with examples
- **Response Formats**: Consistent JSON responses with proper HTTP status codes
- **Error Handling**: Global exception handler with ProblemDetails format

### Important Implementation Details

#### Available Endpoints
```http
GET /api/products                    # List products with pagination and filters
GET /api/products/{id}               # Get product details  
GET /api/products/{id}/images        # Get product images
GET /api/products/{id}/questions     # Get product questions (paginated)
GET /api/products/{id}/reviews       # Get product reviews (paginated)  
GET /api/products/{id}/related       # Get related products
POST /api/products/{id}/view         # Record product view (analytics only)
GET /health                          # Health checks with detailed metrics
```

#### Sample Product IDs for Testing
- **MLB123456789**: iPhone 15 Pro Max 256GB - Nuevo
- **MLB987654321**: Samsung Galaxy S24 Ultra 512GB - Nuevo  
- **MLB456789123**: MacBook Pro 14" M3 - Nuevo
- **MLB789123456**: PlayStation 5 Standard Edition - Nuevo
- **MLB321654987**: Sony WH-1000XM5 Headphones - Nuevo

#### Configuration
- **Development URLs**: https://localhost:7145, http://localhost:5281
- **Swagger UI**: Available at root URL (`/`) in development
- **Health Checks**: Available at `/health` with detailed system metrics
- **CORS**: Permissive policy for development environment

### Testing Strategy

#### Unit Tests (114 tests)
- **Domain Tests**: Value objects, entities, domain events
- **Application Tests**: Query/command handlers with mocked dependencies  
- **Data Tests**: Repository operations, caching, file services

#### Integration Tests (52 tests)
- **Controller Tests**: Full HTTP pipeline testing
- **End-to-End Tests**: Complete request/response validation
- **Edge Cases**: Error scenarios, validation failures

#### Testing Tools and Patterns
- **Test Data**: AutoFixture for generating test objects
- **Mocking**: Moq for isolating dependencies
- **Assertions**: FluentAssertions for readable test assertions
- **Test Server**: ASP.NET Core TestServer for integration tests

### Development Guidelines

#### When Adding New Features
1. **Start with Domain**: Define entities, value objects, business rules
2. **Add Repository Interface**: Define contract in domain layer
3. **Implement Repository**: Create JSON-based implementation in data layer
4. **Create Query/Command**: Add CQRS handlers in application layer
5. **Add Validation**: FluentValidation rules for input validation
6. **Create Controller**: REST endpoint in API layer
7. **Add Tests**: Unit and integration tests for all layers
8. **Update Documentation**: Swagger documentation and examples

#### Code Organization
- **Feature Folders**: Group related queries, commands, DTOs, validators by feature
- **Dependency Direction**: Always point inward toward domain
- **Interface Segregation**: Small, focused interfaces
- **Single Responsibility**: Each class/method has one clear purpose

#### Performance Considerations
- **Caching**: All read operations are cached with TTL
- **JSON Optimization**: Optimized serialization settings for production
- **Async/Await**: All I/O operations are asynchronous with cancellation tokens
- **Memory Management**: Efficient object allocation and disposal

### Production Considerations

#### Deployment
- **Docker Support**: Multi-stage Dockerfile for production builds
- **Health Checks**: Comprehensive health monitoring for orchestrators
- **Configuration**: Environment-specific settings via appsettings files
- **Logging**: Structured logging with performance metrics

#### Scalability Path
1. **Database Migration**: Replace JSON with PostgreSQL/SQL Server
2. **Distributed Cache**: Replace MemoryCache with Redis
3. **Event Sourcing**: Add for complete audit trails
4. **Microservices**: Split by bounded contexts

#### Security Notes
- **HTTPS Only**: Enforced in production configuration
- **Input Validation**: FluentValidation at API boundary
- **Error Handling**: No sensitive information leaked in responses
- **CORS**: Restrictive policy for production

### Behavioral Notes
- **Read-Only Focus**: This POC demonstrates read-optimized architecture
- **No Write Operations**: POST/PUT/DELETE endpoints not implemented
- **JSON Storage**: Suitable for POC, not production scale
- **Aggressive Caching**: Optimized for read-heavy workloads
- **Domain Events**: Generated but not persisted (logging only)

This architecture provides a solid foundation for scalable product catalog systems while demonstrating Clean Architecture and CQRS patterns in .NET 8.