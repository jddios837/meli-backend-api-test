# 🛒 Meli Products API

## 📋 Descripción

**Meli Products API** es una implementación de referencia de un sistema de catálogo de productos estilo MercadoLibre, desarrollado con **.NET 8** siguiendo los principios de **Clean Architecture** y **CQRS**.

Este proyecto es un **POC (Proof of Concept)** enfocado **exclusivamente en operaciones de lectura** de productos, demostrando mejores prácticas de desarrollo, testing y arquitectura limpia.

## 🏗️ Arquitectura

### Principios Implementados
- **🔄 Clean Architecture**: Separación clara de responsabilidades
- **📨 CQRS (Command Query Responsibility Segregation)**: Separación de comandos y consultas
- **🎯 Domain-Driven Design**: Modelado rico del dominio
- **⚡ Repository Pattern**: Abstracción de acceso a datos
- **🧩 Dependency Injection**: Inversión de dependencias
- **📊 MediatR**: Implementación del patrón Mediator

### Estructura del Proyecto

```
src/
├── Meli.Products.API/          # 🌐 Capa de Presentación (Web API)
│   ├── Controllers/            # Controladores REST
│   ├── Features/               # Features organizadas por CQRS
│   │   └── Products/
│   │       ├── Commands/       # Comandos (escritura)
│   │       ├── Queries/        # Consultas (lectura)
│   │       ├── DTOs/          # Data Transfer Objects
│   │       └── Validators/     # Validaciones con FluentValidation
│   └── Infrastructure/         # Configuración de infraestructura
├── Meli.Products.Domain/       # 🎯 Capa de Dominio
│   ├── Entities/              # Entidades de dominio
│   ├── ValueObjects/          # Value Objects
│   ├── Events/                # Domain Events
│   └── Interfaces/            # Contratos del dominio
└── Meli.Products.Data/         # 💾 Capa de Datos
    ├── Repositories/          # Implementaciones de repositorios
    ├── Models/                # Modelos de datos
    └── Services/              # Servicios de infraestructura
```

## 🚀 Características Principales

### ✅ Funcionalidades Implementadas
- **📖 Consulta de productos** por ID
- **📋 Listado paginado** de productos con filtros
- **🖼️ Gestión de imágenes** de productos
- **❓ Sistema de preguntas** y respuestas
- **⭐ Sistema de reseñas** y calificaciones
- **🔗 Productos relacionados** por categoría
- **👁️ Analytics básico** de vistas de productos
- **⚡ Cache agresivo** para optimizar lecturas
- **🏥 Health Checks** para monitoreo
- **📚 Documentación Swagger/OpenAPI**

### 🎯 Enfoque del POC
**IMPORTANTE**: Este POC se enfoca **EXCLUSIVAMENTE** en funcionalidad de **LECTURA**:

- ✅ **GET** endpoints para obtener información de productos
- ✅ Analytics básico de vistas (solo logging)
- ✅ Cache agresivo para optimizar lecturas
- ❌ **NO** endpoints de escritura (POST, PUT, DELETE)
- ❌ **NO** creación/edición de productos
- ❌ **NO** persistencia de cambios en JSON

## 🛠️ Tecnologías Utilizadas

### Backend
- **.NET 8** - Framework principal
- **ASP.NET Core** - Web API
- **MediatR** - Patrón Mediator
- **AutoMapper** - Mapeo de objetos
- **FluentValidation** - Validaciones
- **Swashbuckle** - Documentación OpenAPI
- **System.Text.Json** - Serialización JSON

### Testing
- **xUnit** - Framework de testing
- **FluentAssertions** - Assertions fluidas
- **Microsoft.AspNetCore.Mvc.Testing** - Tests de integración
- **Moq** - Mocking framework

### Almacenamiento
- **JSON Files** - Persistencia simple para el POC
- **In-Memory Cache** - Cache de aplicación

## 🚦 Prerrequisitos

### Para Desarrollo Local
- **.NET 8 SDK** o superior
- **Visual Studio 2022** / **VS Code** / **Rider**
- **Git** para clonar el repositorio

### Para Docker
- **Docker** y **Docker Compose** instalados

## ⚡ Inicio Rápido

### 🔧 Opción 1: Desarrollo Local

#### 1. Clonar el Repositorio
```bash
git clone <repository-url>
cd Meli.Products.API
```

#### 2. Restaurar Dependencias
```bash
dotnet restore
```

#### 3. Ejecutar la Aplicación
```bash
# Desde la raíz del proyecto
dotnet run --project src/Meli.Products.API

# O navegar al directorio
cd src/Meli.Products.API
dotnet run
```

#### 4. Acceder a la API
- **API Base URL**: `https://localhost:7145` / `http://localhost:5281`
- **Swagger UI**: `https://localhost:7145/swagger`
- **Health Check**: `https://localhost:7145/health`

### 🐳 Opción 2: Docker

#### 1. Ejecutar con Docker Compose
```bash
# Desde la raíz del proyecto
docker-compose up -d

# Ver logs (opcional)
docker-compose logs -f meli-products-api
```

#### 2. Acceder a la API
- **API Base URL**: `http://localhost:8080`
- **Swagger UI**: `http://localhost:8080/swagger`
- **Health Check**: `http://localhost:8080/health`

#### 3. Detener los Servicios
```bash
docker-compose down
```

> **📝 Nota**: Los datos se persisten en `./data-volume/` y se mantienen entre reinicios del contenedor.

## 📡 Endpoints Disponibles

### 🛍️ Productos
```http
GET /api/products                    # Listar productos (paginado)
GET /api/products/{id}               # Obtener producto por ID
GET /api/products/{id}/images        # Obtener imágenes del producto
GET /api/products/{id}/questions     # Obtener preguntas del producto
GET /api/products/{id}/reviews       # Obtener reseñas del producto
GET /api/products/{id}/related       # Obtener productos relacionados
POST /api/products/{id}/view         # Registrar vista de producto
```

### 🏥 Sistema
```http
GET /health                          # Health check
GET /swagger                         # Documentación API
```

## 📊 Ejemplos de Uso

### Obtener un Producto
```bash
curl -X GET "https://localhost:7001/api/products/MLB123456789" \
     -H "accept: application/json"
```

### Listar Productos con Paginación
```bash
curl -X GET "https://localhost:7001/api/products?pageNumber=1&pageSize=10" \
     -H "accept: application/json"
```

### Filtrar por Categoría
```bash
curl -X GET "https://localhost:7001/api/products?categoryId=MLA1055&pageNumber=1&pageSize=5" \
     -H "accept: application/json"
```

## 🧪 Testing

### Ejecutar Todos los Tests
```bash
# Tests unitarios
dotnet test test/Meli.Products.API.UnitTests

# Tests de integración
dotnet test test/Meli.Products.API.IntegrationTests

# Todos los tests
dotnet test
```

### Cobertura de Tests
```bash
# Generar reporte de cobertura
dotnet test --collect:"XPlat Code Coverage"
```

### Tests Implementados
- **✅ 114 Tests Unitarios** - Dominio, Application, Data layers
- **✅ 52 Tests de Integración** - Controllers y casos edge
- **✅ Cobertura completa** de casos de uso principales

## 📁 Datos de Ejemplo

El proyecto incluye datos de ejemplo en formato JSON:

### Para Desarrollo Local
- **`src/Meli.Products.API/Data/Development/products.json`** - 5 productos de ejemplo
- **`src/Meli.Products.API/Data/Development/sellers.json`** - 3 vendedores de ejemplo

### Para Docker
- **`data-volume/products.json`** - 5 productos de desarrollo (persistente)
- **`data-volume/sellers.json`** - 3 vendedores de desarrollo (persistente)
- **`data-volume/Backups/`** - Respaldos automáticos

### Productos Disponibles
- **MLB123456789** - iPhone 15 Pro Max 256GB
- **MLB987654321** - Samsung Galaxy S24 Ultra 512GB
- **MLB456789123** - MacBook Pro 14" M3
- **MLB789123456** - PlayStation 5 Standard Edition
- **MLB321654987** - Sony WH-1000XM5 Headphones

## ⚙️ Configuración

### Configuración de Desarrollo (`appsettings.Development.json`)
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "FileStorage": {
    "ProductsFilePath": "Data/Development/products.json",
    "SellersFilePath": "Data/Development/sellers.json"
  },
  "Cache": {
    "DefaultExpirationMinutes": 30
  }
}
```

## 🔧 Troubleshooting

### Problemas Comunes

#### 1. Error de archivo no encontrado
```
FileNotFoundException: Could not find file 'products.json'
```
**Solución**: Verificar que los archivos JSON existan en `src/Meli.Products.API/Data/` (desarrollo local) o `data-volume/` (Docker)

#### 2. Puerto en uso
```
Unable to bind to https://localhost:7145
```
**Solución**: Cambiar el puerto en `launchSettings.json` o terminar el proceso que usa el puerto

#### 3. Error de deserialización JSON
```
JsonException: The JSON value could not be converted
```
**Solución**: Verificar formato del archivo JSON y modelos de datos

#### 4. Swagger UI no carga en Docker
```
Request reached the end of middleware pipeline: GET /swagger, Response: 404
```
**✅ Solución Aplicada**: Swagger ahora está habilitado tanto en Development como Production para facilitar testing del POC

### Logs y Debugging
- Los logs se escriben en la consola durante desarrollo
- Nivel de log configurable en `appsettings.json`
- Health checks disponibles en `/health`

## 🚀 Deployment

### Build para Producción
```bash
# Compilar para release
dotnet publish src/Meli.Products.API -c Release -o ./publish

# Ejecutar la aplicación publicada
cd publish
dotnet Meli.Products.API.dll
```

### Variables de Entorno
```bash
# Configurar para producción
export ASPNETCORE_ENVIRONMENT=Production
export ASPNETCORE_URLS=http://+:80
```

## 🤝 Contribución

Este es un proyecto de demostración/POC. Para contribuir:

1. Fork el repositorio
2. Crear una rama para tu feature (`git checkout -b feature/nueva-funcionalidad`)
3. Commit tus cambios (`git commit -am 'Agregar nueva funcionalidad'`)
4. Push a la rama (`git push origin feature/nueva-funcionalidad`)
5. Crear un Pull Request

## 📄 Licencia

Este proyecto es de código abierto y está disponible bajo la [MIT License](LICENSE).

## 📞 Contacto

- **Desarrollado con ❤️ usando .NET 8**
- **Arquitectura**: Clean Architecture + CQRS
- **Patrón**: Repository + Unit of Work
- **Testing**: xUnit + FluentAssertions + Moq

---

## 🎯 Objetivos del POC

Este proyecto demuestra:

1. **✅ Implementación de Clean Architecture** en .NET 8
2. **✅ Aplicación correcta de CQRS** para separar lecturas
3. **✅ Testing completo** con alta cobertura
4. **✅ Documentación API** con OpenAPI/Swagger
5. **✅ Manejo de errores** y validaciones robustas
6. **✅ Performance optimizado** con caching
7. **✅ Código mantenible** y escalable

**¡Listo para ser usado como base para proyectos de catálogo de productos!** 🚀