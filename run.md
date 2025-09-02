# 🚀 Guía de Ejecución - Meli Products API

## 📋 Información General

Esta guía te ayudará a ejecutar la **Meli Products API** con los datos de desarrollo preconfigurados ubicados en `src/Meli.Products.API/Data/Development/`.

## 📊 Datos de Desarrollo Disponibles

### 🛍️ Productos (5 productos de ejemplo)
- **MLB123456789**: iPhone 15 Pro Max 256GB Titanio Natural - $1,299,999.99 ARS
- **MLB987654321**: Samsung Galaxy S24 Ultra 512GB Negro - $899,999.99 ARS  
- **MLB456789123**: MacBook Air M3 13" 16GB 512GB - $1,799,999.99 ARS
- **MLB789123456**: Sony WH-1000XM5 Auriculares Noise Cancelling - $299,999.99 ARS
- **MLB321654987**: Nintendo Switch OLED Modelo Blanco - $449,999.99 ARS

### 🏪 Vendedores (3 vendedores de ejemplo)
- **123456789**: APPLE_OFFICIAL (Tienda Oficial) - Rating: 4.8/5 ⭐
- **987654321**: SAMSUNG_STORE (Tienda Oficial) - Rating: 4.7/5 ⭐
- **456789123**: TechnoMax (Vendedor Premium) - Rating: 4.5/5 ⭐

---

## 📦 Obtener el Proyecto

### 1. Extraer el Archivo Comprimido
1. **Descargar** el archivo comprimido `Meli.Products.API.zip`
2. **Extraer** el contenido en tu directorio de trabajo preferido
3. **Navegar** al directorio extraído `Meli.Products.API`

### 2. Estructura del Proyecto
Una vez extraído, deberías ver la siguiente estructura:
```
Meli.Products.API/
├── src/                    # Código fuente
├── test/                   # Tests unitarios e integración
├── docs/                   # Documentación
├── scripts/                # Scripts de deployment
├── docker-compose.yml      # Configuración Docker
├── Dockerfile             # Imagen Docker
├── README.md              # Documentación principal
└── run.md                 # Esta guía de ejecución
```

---

## 🛠️ Prerrequisitos

### Opción 1: Desarrollo Local
- **.NET 8 SDK** instalado ([Descargar aquí](https://dotnet.microsoft.com/download/dotnet/8.0))
- **Visual Studio 2022** / **VS Code** / **JetBrains Rider**

### Opción 2: Docker
- **Docker** y **Docker Compose** instalados

---

## 🚀 Métodos de Ejecución

### 🔧 Opción 1: Desarrollo Local (.NET CLI)

#### 1. Extraer y Navegar al Proyecto
```bash
# Extraer el archivo comprimido y navegar al directorio
cd Meli.Products.API

# Navegar al proyecto principal
cd src/Meli.Products.API
```

#### 2. Restaurar Dependencias
```bash
# Restaurar paquetes NuGet
dotnet restore
```

#### 3. Ejecutar la Aplicación
```bash
# Ejecutar en modo Development (recomendado para testing)
dotnet run --environment Development

# O simplemente (usa Development por defecto)
dotnet run
```

#### 4. Acceder a la Aplicación
- **🌐 API Base**: http://localhost:5281
- **📖 Swagger UI**: http://localhost:5281/swagger/index.html
- **💚 Health Check**: http://localhost:5281/health

### 🔧 Opción 2: Visual Studio / Rider

#### 1. Abrir la Solución
```bash
# Extraer el archivo comprimido y abrir el archivo de solución
Meli.Products.API.sln
```

#### 2. Configurar Proyecto de Inicio
- Establecer **Meli.Products.API** como proyecto de inicio
- Seleccionar perfil **"Meli.Products.API: https"** o **"Meli.Products.API: http"**

#### 3. Ejecutar (F5 o Ctrl+F5)
- **🌐 API Base**: https://localhost:7145 o http://localhost:5281
- **📖 Swagger UI**: https://localhost:7145/swagger/index.html o http://localhost:5281/swagger/index.html

### 🐳 Opción 3: Docker Compose

#### 1. Ejecutar con Docker Compose
```bash
# Extraer el archivo comprimido y navegar a la raíz del proyecto
cd Meli.Products.API

# Ejecutar con Docker Compose
docker-compose up -d

# Ver logs (opcional)
docker-compose logs -f meli-products-api
```

#### 2. Acceder a la Aplicación
- **🌐 API Base**: http://localhost:8080
- **📖 Swagger UI**: http://localhost:8080/swagger/index.html
- **💚 Health Check**: http://localhost:8080/health

#### 3. Detener los Servicios
```bash
docker-compose down
```

#### 4. Datos Persistentes
Los datos se almacenan en `./data-volume/` y persisten entre reinicios:
```bash
# Ver datos actuales
ls -la data-volume/
# products.json (5 productos de desarrollo)
# sellers.json (3 vendedores de desarrollo)
# Backups/ (respaldos automáticos)
```

> **💡 Tip**: Puedes modificar los archivos en `data-volume/` y reiniciar el contenedor para ver los cambios.

---

## 🧪 Probar la API

### 📖 Swagger UI (Recomendado)
1. Navegar a la URL de Swagger según tu método de ejecución:
   - **Desarrollo Local**: http://localhost:5281/swagger/index.html
   - **Visual Studio/Rider**: https://localhost:7145/swagger/index.html o http://localhost:5281/swagger/index.html
   - **Docker**: http://localhost:8080/swagger/index.html
2. Explorar todos los endpoints disponibles
3. Probar directamente desde la interfaz web

> **✅ Nota**: Swagger UI está disponible en `/swagger/index.html` o simplemente `/swagger`.

### 🔧 Ejemplos con cURL

#### Obtener Producto por ID
```bash
# Obtener iPhone 15 Pro Max
curl -X GET "http://localhost:5281/api/products/MLB123456789" \
     -H "accept: application/json"

# Obtener Samsung Galaxy S24 Ultra
curl -X GET "http://localhost:5281/api/products/MLB987654321" \
     -H "accept: application/json"
```

#### Listar Todos los Productos
```bash
curl -X GET "http://localhost:5281/api/products?pageNumber=1&pageSize=10" \
     -H "accept: application/json"
```

#### Obtener Imágenes de un Producto
```bash
curl -X GET "http://localhost:5281/api/products/MLB123456789/images" \
     -H "accept: application/json"
```

#### Obtener Preguntas de un Producto
```bash
curl -X GET "http://localhost:5281/api/products/MLB123456789/questions?pageNumber=1&pageSize=5" \
     -H "accept: application/json"
```

#### Registrar Vista de Producto (Analytics)
```bash
curl -X POST "http://localhost:5281/api/products/MLB123456789/view" \
     -H "accept: application/json" \
     -H "Content-Type: application/json" \
     -d "{}"
```

### 🧪 Ejemplos con PowerShell
```powershell
# Obtener producto
$response = Invoke-RestMethod -Uri "http://localhost:5281/api/products/MLB123456789" -Method Get
$response | ConvertTo-Json -Depth 10

# Listar productos
$products = Invoke-RestMethod -Uri "http://localhost:5281/api/products?pageSize=5" -Method Get
$products.data | Format-Table title, price, condition
```

---

## 🔍 Endpoints Disponibles

### 📱 Productos
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| `GET` | `/api/products/{id}` | Obtener producto por ID |
| `GET` | `/api/products` | Listar productos (paginado) |
| `GET` | `/api/products/{id}/images` | Obtener imágenes del producto |
| `GET` | `/api/products/{id}/questions` | Obtener preguntas del producto |
| `GET` | `/api/products/{id}/reviews` | Obtener reseñas del producto |
| `GET` | `/api/products/{id}/related` | Obtener productos relacionados |
| `POST` | `/api/products/{id}/view` | Registrar vista (analytics) |

### 🏥 Monitoreo
| Método | Endpoint | Descripción |
|--------|----------|-------------|
| `GET` | `/health` | Health check básico |
| `GET` | `/health/detailed` | Health check detallado |

---

## ⚙️ Configuración de Desarrollo

### 📁 Archivos de Datos

#### Para Desarrollo Local
Los datos se cargan automáticamente desde:
- **Productos**: `src/Meli.Products.API/Data/Development/products.json`
- **Vendedores**: `src/Meli.Products.API/Data/Development/sellers.json`

#### Para Docker
Los datos se almacenan en el directorio persistente `data-volume/`:
- **Productos**: `data-volume/products.json` (5 productos de desarrollo)
- **Vendedores**: `data-volume/sellers.json` (3 vendedores de desarrollo)
- **Respaldos**: `data-volume/Backups/` (copias de seguridad automáticas)

> **📝 Nota**: Docker monta `./data-volume:/app/Data` para persistir datos entre reinicios del contenedor.

### 🔧 Configuración (appsettings.Development.json)
```json
{
  "FileStorage": {
    "BasePath": "Data/Development",
    "ProductsFilePath": "products.json",
    "SellersFilePath": "sellers.json",
    "CacheExpirationMinutes": 5
  },
  "Cache": {
    "DefaultExpirationMinutes": 5,
    "MaxSize": 100
  }
}
```

### 📊 Características de Desarrollo
- **🔄 Cache corto**: 5 minutos para desarrollo rápido
- **📝 Logging detallado**: Debug level habilitado
- **🌐 CORS permisivo**: Para desarrollo frontend
- **🚫 Rate limiting deshabilitado**: Sin restricciones en desarrollo

---

## 🔧 Troubleshooting

### ❌ Problemas Comunes

#### "No se puede encontrar el archivo products.json"
**Solución**: Verificar que estés ejecutando desde el directorio correcto:
```bash
# Debe ejecutarse desde src/Meli.Products.API/
cd src/Meli.Products.API
dotnet run
```

#### "Swagger UI no carga en Docker (Error 404)"
**Problema**: Swagger UI solo estaba habilitado para el entorno Development, pero Docker ejecuta en Production.

**✅ Solución Aplicada**: Se modificó `Program.cs` para habilitar Swagger en ambos entornos:
```csharp
// Swagger habilitado en Development Y Production (para demo/testing)
if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => { ... });
}
```

**Resultado**: Swagger UI ahora funciona correctamente en Docker en http://localhost:8080/swagger

#### "Puerto ya en uso"
**Solución**: Cambiar el puerto en `launchSettings.json` o matar el proceso:
```bash
# Windows
netstat -ano | findstr :5281
taskkill /PID <PID> /F

# Linux/macOS
lsof -ti:5281 | xargs kill -9
```

#### "Error de deserialización JSON"
**Solución**: Los archivos JSON están validados, pero si hay problemas:
```bash
# Verificar formato JSON
cat src/Meli.Products.API/Data/Development/products.json | jq .
```

#### "Swagger UI no carga o muestra página en blanco"
**Solución**: Usar la URL correcta de Swagger:
```bash
# ✅ Funciona correctamente
http://localhost:5281/swagger
http://localhost:5281/swagger/index.html

# Para HTTPS (Visual Studio/Rider)
https://localhost:7145/swagger
https://localhost:7145/swagger/index.html
```
**Nota**: Swagger UI está configurado en la ruta estándar `/swagger`.

### 🔍 Verificación de Estado

#### Health Check Detallado
```bash
curl http://localhost:5281/health/detailed
```
Debería retornar:
```json
{
  "status": "Healthy",
  "totalDuration": "00:00:00.123",
  "entries": {
    "FileStorage": {
      "status": "Healthy",
      "description": "Products file accessible and valid",
      "data": {
        "productsCount": 5,
        "sellersCount": 3
      }
    }
  }
}
```

---

## 📊 Datos de Prueba Detallados

### 🛍️ Productos Disponibles

#### 1. iPhone 15 Pro Max (MLB123456789)
- **Precio**: $1,299,999.99 ARS
- **Condición**: Nuevo
- **Vendedor**: APPLE_OFFICIAL
- **Imágenes**: 4 imágenes HD
- **Preguntas**: 3 preguntas con respuestas
- **Reseñas**: 2 reseñas (4.5 ⭐ promedio)

#### 2. Samsung Galaxy S24 Ultra (MLB987654321)
- **Precio**: $899,999.99 ARS
- **Condición**: Nuevo
- **Vendedor**: SAMSUNG_STORE
- **Imágenes**: 5 imágenes HD
- **Preguntas**: 2 preguntas con respuestas

#### 3. MacBook Air M3 (MLB456789123)
- **Precio**: $1,799,999.99 ARS
- **Condición**: Nuevo
- **Vendedor**: APPLE_OFFICIAL
- **Imágenes**: 3 imágenes HD

#### 4. Sony WH-1000XM5 (MLB789123456)
- **Precio**: $299,999.99 ARS
- **Condición**: Nuevo
- **Vendedor**: TechnoMax
- **Imágenes**: 4 imágenes HD

#### 5. Nintendo Switch OLED (MLB321654987)
- **Precio**: $449,999.99 ARS
- **Condición**: Nuevo
- **Vendedor**: TechnoMax
- **Imágenes**: 3 imágenes HD

---

## 🎯 Próximos Pasos

1. **🧪 Explorar Swagger UI** - La forma más fácil de probar todos los endpoints
2. **📊 Revisar Health Checks** - Verificar el estado del sistema
3. **🔍 Analizar Logs** - Ver el comportamiento en tiempo real
4. **🚀 Probar Performance** - Verificar el cache y optimizaciones
5. **📱 Integrar Frontend** - Usar la API desde tu aplicación cliente

---

## 📞 Soporte

Si encuentras problemas:
1. **🔍 Revisar logs** en la consola de la aplicación
2. **💚 Verificar health checks** en `/health/detailed`
3. **📖 Consultar documentación** en `/swagger` (Swagger UI)
4. **🔧 Verificar configuración** en `appsettings.Development.json`
5. **📁 Verificar extracción** completa del archivo comprimido

---

**¡Listo! 🎉 Tu API de Productos MercadoLibre está ejecutándose con datos de desarrollo completos.**
