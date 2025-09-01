# Meli Products API

## Descripción General

API de catálogo de productos inspirada en MercadoLibre, implementada con **Clean Architecture** y patrones **CQRS** en .NET 8. Este proyecto simula la funcionalidad principal de consulta y detalle de productos de MercadoLibre con almacenamiento basado en archivos JSON. **ENFOQUE SOLO LECTURA** para demostrar arquitectura limpia.

## Características Principales

- **Clean Architecture** con separación clara de responsabilidades
- **CQRS** (Command Query Responsibility Segregation) para optimizar lecturas y escrituras
- **Almacenamiento JSON** sin necesidad de base de datos
- **API REST** completa con documentación Swagger
- **Cache en memoria** para optimización de rendimiento
- **Manejo robusto de errores** con middleware personalizado
- **Pruebas unitarias e integración** con XUnit

## Estructura del Proyecto

```
📁 Meli.Products.API.sln
├── 📁 src/
│   ├── 📁 Meli.Products.API/              # API Layer + Application Logic (CQRS)
│   │   ├── Controllers/                   # REST Controllers
│   │   ├── Features/                      # CQRS Queries & Commands
│   │   ├── DTOs/                          # Data Transfer Objects
│   │   └── Middleware/                    # Cross-cutting concerns
│   ├── 📁 Meli.Products.Data/             # Data Access & Infrastructure  
│   │   ├── Repositories/                  # Repository implementations
│   │   ├── Services/                      # File & Cache services
│   │   └── Models/                        # Data models for JSON
│   └── 📁 Meli.Products.Domain/           # Core Domain Logic
│       ├── Entities/                      # Domain entities & aggregates
│       ├── ValueObjects/                  # Value objects (Money, Rating)
│       ├── Events/                        # Domain events
│       └── Interfaces/                    # Repository contracts
└── 📁 test/
    ├── 📁 Meli.Products.API.UnitTests/     # Unit tests
    └── 📁 Meli.Products.API.IntegrationTests/ # Integration tests
```

### Dependencias entre Proyectos (Clean Architecture)
- **API** → Data + Domain (presenta datos y maneja requests)
- **Data** → Domain (implementa interfaces del dominio)
- **Domain** → ∅ (sin dependencias externas, core puro)

## Tecnologías Utilizadas

- **.NET 8**
- **ASP.NET Core Web API**
- **MediatR** (CQRS pattern)
- **AutoMapper** (DTOs mapping)
- **FluentValidation** (Validaciones)
- **XUnit** (Testing)
- **Swagger/OpenAPI** (Documentación)
- **Memory Cache** (Caching)

## Endpoints Principales

### Productos

- `GET /api/products/{id}` - Obtener detalles completos de un producto
- `GET /api/products/{id}/images` - Obtener imágenes del producto
- `GET /api/products/{id}/questions` - Obtener preguntas y respuestas (paginado)
- `GET /api/products/{id}/reviews` - Obtener reseñas del producto (paginado)
- `GET /api/products/{id}/related` - Obtener productos relacionados
- `POST /api/products/{id}/view` - Registrar vista del producto

### Health Check

- `GET /health` - Estado de la aplicación

## Configuración y Ejecución

### Prerrequisitos

- .NET 8 SDK
- Visual Studio 2022 / VS Code / Rider

### Instalación

1. Clonar el repositorio:
```bash
git clone <repository-url>
cd Meli.Products.API
```

2. Restaurar dependencias:
```bash
dotnet restore
```

3. Ejecutar la aplicación:
```bash
dotnet run --project src/Meli.Products.API
```

4. Acceder a la documentación Swagger:
```
https://localhost:5001
```

### Configuración

La aplicación utiliza archivos JSON para almacenamiento. La configuración se encuentra en `appsettings.json`:

```json
{
  "FileStorage": {
    "BasePath": "Data",
    "ProductsFilePath": "Data/products.json",
    "CacheExpirationMinutes": 30
  }
}
```

## Pruebas

### Ejecutar Pruebas Unitarias
```bash
dotnet test test/Meli.Products.API.UnitTests
```

### Ejecutar Pruebas de Integración
```bash
dotnet test test/Meli.Products.API.IntegrationTests
```

### Ejecutar Todas las Pruebas
```bash
dotnet test
```

## Modelo de Datos

El proyecto simula la estructura real de productos de MercadoLibre incluyendo:

- **Información básica**: título, descripción, precio, marca, modelo
- **Inventario**: cantidad disponible, vendidos
- **Multimedia**: imágenes principales y secundarias
- **Vendedor**: información, calificaciones, ubicación
- **Interacción**: preguntas/respuestas, reseñas
- **Relaciones**: productos relacionados, también compraron
- **Metadatos**: fechas, visitas, atributos técnicos

## Arquitectura

### Principios Aplicados

- **Separation of Concerns**: Cada capa tiene responsabilidades específicas
- **Dependency Inversion**: Las dependencias fluyen hacia el dominio
- **CQRS**: Separación entre comandos y consultas
- **Domain-Driven Design**: Modelado rico del dominio de negocio

### Capas de la Aplicación

1. **Domain**: Entidades, value objects, agregados y eventos de dominio
2. **Data**: Repositorios, servicios de archivo y cache
3. **API**: Controllers, DTOs, validaciones y middleware

## Contribución

1. Fork el proyecto
2. Crear una rama para la funcionalidad (`git checkout -b feature/AmazingFeature`)
3. Commit los cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abrir un Pull Request

## Licencia

Este proyecto está bajo la Licencia MIT - ver el archivo [LICENSE](LICENSE) para más detalles.

## Autor

Desarrollado como demostración de arquitectura limpia y patrones modernos en .NET.
