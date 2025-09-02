#!/bin/bash
# 🚀 Script de Deployment para Meli Products API

set -e  # Exit on any error

# Colores para output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Configuración
PROJECT_NAME="Meli.Products.API"
BUILD_CONFIG="Release"
PUBLISH_DIR="./publish"
DOCKER_IMAGE="meli-products-api"
DOCKER_TAG="latest"

# Funciones helper
log_info() {
    echo -e "${BLUE}[INFO]${NC} $1"
}

log_success() {
    echo -e "${GREEN}[SUCCESS]${NC} $1"
}

log_warning() {
    echo -e "${YELLOW}[WARNING]${NC} $1"
}

log_error() {
    echo -e "${RED}[ERROR]${NC} $1"
}

# Banner
echo -e "${BLUE}"
echo "=================================================="
echo "🚀 Meli Products API - Deployment Script"
echo "=================================================="
echo -e "${NC}"

# Verificar prerrequisitos
log_info "Verificando prerrequisitos..."

# Verificar .NET 8
if ! command -v dotnet &> /dev/null; then
    log_error ".NET CLI no encontrado. Por favor instalar .NET 8 SDK"
    exit 1
fi

DOTNET_VERSION=$(dotnet --version)
log_success ".NET CLI encontrado: v$DOTNET_VERSION"

# Verificar Docker (opcional)
if command -v docker &> /dev/null; then
    DOCKER_VERSION=$(docker --version)
    log_success "Docker encontrado: $DOCKER_VERSION"
    DOCKER_AVAILABLE=true
else
    log_warning "Docker no encontrado. Deployment solo con .NET"
    DOCKER_AVAILABLE=false
fi

# Limpiar directorio de publicación
log_info "Limpiando directorios anteriores..."
if [ -d "$PUBLISH_DIR" ]; then
    rm -rf "$PUBLISH_DIR"
fi
mkdir -p "$PUBLISH_DIR"

# Restaurar dependencias
log_info "Restaurando dependencias..."
dotnet restore

# Ejecutar tests
log_info "Ejecutando tests..."
dotnet test --no-restore --verbosity minimal

if [ $? -ne 0 ]; then
    log_error "Tests fallaron. Deployment cancelado."
    exit 1
fi

log_success "Todos los tests pasaron"

# Build y publicar
log_info "Compilando proyecto en modo $BUILD_CONFIG..."
dotnet publish "src/$PROJECT_NAME/$PROJECT_NAME.csproj" \
    -c "$BUILD_CONFIG" \
    -o "$PUBLISH_DIR" \
    --no-restore \
    --self-contained false \
    /p:PublishReadyToRun=true

if [ $? -ne 0 ]; then
    log_error "Build falló"
    exit 1
fi

log_success "Build completado exitosamente"

# Copiar archivos de datos
log_info "Copiando archivos de datos..."
cp -r "src/$PROJECT_NAME/Data" "$PUBLISH_DIR/"
log_success "Archivos de datos copiados"

# Crear archivo de configuración de producción
log_info "Creando configuración de producción..."
cat > "$PUBLISH_DIR/appsettings.Production.json" << EOF
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "System": "Warning"
    }
  },
  "FileStorage": {
    "ProductsFilePath": "Data/products.json",
    "SellersFilePath": "Data/sellers.json"
  },
  "Cache": {
    "DefaultExpirationMinutes": 60
  },
  "AllowedHosts": "*"
}
EOF

# Crear script de inicio
log_info "Creando script de inicio..."
cat > "$PUBLISH_DIR/start.sh" << EOF
#!/bin/bash
echo "🚀 Iniciando Meli Products API..."
export ASPNETCORE_ENVIRONMENT=Production
export ASPNETCORE_URLS=http://+:5000
dotnet $PROJECT_NAME.dll
EOF

chmod +x "$PUBLISH_DIR/start.sh"

# Crear systemd service file (Linux)
if [[ "$OSTYPE" == "linux-gnu"* ]]; then
    log_info "Creando archivo de servicio systemd..."
    cat > "$PUBLISH_DIR/meli-products-api.service" << EOF
[Unit]
Description=Meli Products API
After=network.target

[Service]
Type=notify
ExecStart=$PWD/$PUBLISH_DIR/start.sh
Restart=always
RestartSec=5
KillSignal=SIGINT
SyslogIdentifier=meli-products-api
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=ASPNETCORE_URLS=http://+:5000

[Install]
WantedBy=multi-user.target
EOF
    log_success "Archivo de servicio systemd creado"
fi

# Build Docker image si está disponible
if [ "$DOCKER_AVAILABLE" = true ]; then
    read -p "¿Construir imagen Docker? (y/N): " build_docker
    if [[ $build_docker =~ ^[Yy]$ ]]; then
        log_info "Construyendo imagen Docker..."
        docker build -t "$DOCKER_IMAGE:$DOCKER_TAG" .
        
        if [ $? -eq 0 ]; then
            log_success "Imagen Docker construida: $DOCKER_IMAGE:$DOCKER_TAG"
            
            # Opcional: subir a registry
            read -p "¿Subir imagen a Docker registry? (y/N): " push_docker
            if [[ $push_docker =~ ^[Yy]$ ]]; then
                read -p "Registry URL (ej: docker.io/username): " registry_url
                if [ ! -z "$registry_url" ]; then
                    docker tag "$DOCKER_IMAGE:$DOCKER_TAG" "$registry_url/$DOCKER_IMAGE:$DOCKER_TAG"
                    docker push "$registry_url/$DOCKER_IMAGE:$DOCKER_TAG"
                    log_success "Imagen subida a $registry_url"
                fi
            fi
        else
            log_error "Error construyendo imagen Docker"
        fi
    fi
fi

# Resumen
echo -e "${GREEN}"
echo "=================================================="
echo "✅ Deployment Completado"
echo "=================================================="
echo -e "${NC}"

log_success "Archivos publicados en: $PUBLISH_DIR"
log_success "Para ejecutar: cd $PUBLISH_DIR && ./start.sh"

if [ "$DOCKER_AVAILABLE" = true ]; then
    log_info "Para ejecutar con Docker: docker run -p 5000:5000 $DOCKER_IMAGE:$DOCKER_TAG"
    log_info "Para ejecutar con Docker Compose: docker-compose up -d"
fi

echo -e "${BLUE}"
echo "📋 Próximos pasos:"
echo "1. Configurar reverse proxy (nginx/apache)"
echo "2. Configurar SSL/TLS certificates"
echo "3. Configurar monitoring y logging"
echo "4. Setup backup de archivos de datos"
echo -e "${NC}"

log_success "¡Deployment listo! 🚀"
