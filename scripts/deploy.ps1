# 🚀 Script de Deployment para Meli Products API (PowerShell)

param(
    [string]$Configuration = "Release",
    [string]$PublishPath = "./publish",
    [switch]$RunTests = $true,
    [switch]$BuildDocker = $false,
    [switch]$Help
)

# Mostrar ayuda
if ($Help) {
    Write-Host @"
🚀 Meli Products API - Deployment Script

USAGE:
    .\scripts\deploy.ps1 [OPTIONS]

OPTIONS:
    -Configuration    Build configuration (Debug/Release). Default: Release
    -PublishPath      Output directory for published files. Default: ./publish
    -RunTests         Run tests before deployment. Default: true
    -BuildDocker      Build Docker image after deployment. Default: false
    -Help             Show this help message

EXAMPLES:
    .\scripts\deploy.ps1
    .\scripts\deploy.ps1 -Configuration Debug -PublishPath "./dist"
    .\scripts\deploy.ps1 -BuildDocker
    .\scripts\deploy.ps1 -RunTests:$false
"@
    exit 0
}

# Configuración
$ProjectName = "Meli.Products.API"
$DockerImage = "meli-products-api"
$DockerTag = "latest"

# Funciones helper
function Write-Info {
    param([string]$Message)
    Write-Host "[INFO] $Message" -ForegroundColor Blue
}

function Write-Success {
    param([string]$Message)
    Write-Host "[SUCCESS] $Message" -ForegroundColor Green
}

function Write-Warning {
    param([string]$Message)
    Write-Host "[WARNING] $Message" -ForegroundColor Yellow
}

function Write-Error {
    param([string]$Message)
    Write-Host "[ERROR] $Message" -ForegroundColor Red
}

# Banner
Write-Host @"
==================================================
🚀 Meli Products API - Deployment Script
==================================================
"@ -ForegroundColor Blue

# Verificar prerrequisitos
Write-Info "Verificando prerrequisitos..."

# Verificar .NET 8
try {
    $dotnetVersion = dotnet --version
    Write-Success ".NET CLI encontrado: v$dotnetVersion"
} catch {
    Write-Error ".NET CLI no encontrado. Por favor instalar .NET 8 SDK"
    exit 1
}

# Verificar Docker (opcional)
$dockerAvailable = $false
try {
    $dockerVersion = docker --version
    Write-Success "Docker encontrado: $dockerVersion"
    $dockerAvailable = $true
} catch {
    Write-Warning "Docker no encontrado. Deployment solo con .NET"
}

# Limpiar directorio de publicación
Write-Info "Limpiando directorios anteriores..."
if (Test-Path $PublishPath) {
    Remove-Item -Path $PublishPath -Recurse -Force
}
New-Item -Path $PublishPath -ItemType Directory -Force | Out-Null

# Restaurar dependencias
Write-Info "Restaurando dependencias..."
dotnet restore
if ($LASTEXITCODE -ne 0) {
    Write-Error "Error restaurando dependencias"
    exit 1
}

# Ejecutar tests
if ($RunTests) {
    Write-Info "Ejecutando tests..."
    dotnet test --no-restore --verbosity minimal
    if ($LASTEXITCODE -ne 0) {
        Write-Error "Tests fallaron. Deployment cancelado."
        exit 1
    }
    Write-Success "Todos los tests pasaron"
}

# Build y publicar
Write-Info "Compilando proyecto en modo $Configuration..."
dotnet publish "src\$ProjectName\$ProjectName.csproj" `
    -c $Configuration `
    -o $PublishPath `
    --no-restore `
    --self-contained false `
    /p:PublishReadyToRun=true

if ($LASTEXITCODE -ne 0) {
    Write-Error "Build falló"
    exit 1
}

Write-Success "Build completado exitosamente"

# Copiar archivos de datos
Write-Info "Copiando archivos de datos..."
Copy-Item -Path "src\$ProjectName\Data" -Destination $PublishPath -Recurse -Force
Write-Success "Archivos de datos copiados"

# Crear archivo de configuración de producción
Write-Info "Creando configuración de producción..."
$productionConfig = @{
    Logging = @{
        LogLevel = @{
            Default = "Information"
            "Microsoft.AspNetCore" = "Warning"
            System = "Warning"
        }
    }
    FileStorage = @{
        ProductsFilePath = "Data/products.json"
        SellersFilePath = "Data/sellers.json"
    }
    Cache = @{
        DefaultExpirationMinutes = 60
    }
    AllowedHosts = "*"
}

$productionConfig | ConvertTo-Json -Depth 10 | Set-Content "$PublishPath\appsettings.Production.json"

# Crear script de inicio para Windows
Write-Info "Creando script de inicio..."
$startScript = @"
@echo off
echo 🚀 Iniciando Meli Products API...
set ASPNETCORE_ENVIRONMENT=Production
set ASPNETCORE_URLS=http://+:5000
dotnet $ProjectName.dll
pause
"@

$startScript | Set-Content "$PublishPath\start.bat"

# Crear script de inicio para PowerShell
$startPsScript = @"
# 🚀 Meli Products API - Start Script
Write-Host "🚀 Iniciando Meli Products API..." -ForegroundColor Green

`$env:ASPNETCORE_ENVIRONMENT = "Production"
`$env:ASPNETCORE_URLS = "http://+:5000"

Write-Host "Configuración:" -ForegroundColor Yellow
Write-Host "  Environment: `$env:ASPNETCORE_ENVIRONMENT" -ForegroundColor Cyan
Write-Host "  URLs: `$env:ASPNETCORE_URLS" -ForegroundColor Cyan
Write-Host ""

dotnet $ProjectName.dll
"@

$startPsScript | Set-Content "$PublishPath\start.ps1"

# Build Docker image si está disponible y solicitado
if ($dockerAvailable -and $BuildDocker) {
    Write-Info "Construyendo imagen Docker..."
    docker build -t "${DockerImage}:${DockerTag}" .
    
    if ($LASTEXITCODE -eq 0) {
        Write-Success "Imagen Docker construida: ${DockerImage}:${DockerTag}"
    } else {
        Write-Error "Error construyendo imagen Docker"
    }
}

# Crear archivo de información del deployment
Write-Info "Creando información del deployment..."
$deploymentInfo = @{
    DeploymentDate = (Get-Date).ToString("yyyy-MM-dd HH:mm:ss")
    Configuration = $Configuration
    DotNetVersion = $dotnetVersion
    PublishPath = (Resolve-Path $PublishPath).Path
    DockerImageBuilt = ($dockerAvailable -and $BuildDocker)
    TestsRun = $RunTests
}

$deploymentInfo | ConvertTo-Json -Depth 10 | Set-Content "$PublishPath\deployment-info.json"

# Resumen
Write-Host @"

==================================================
✅ Deployment Completado
==================================================
"@ -ForegroundColor Green

Write-Success "Archivos publicados en: $(Resolve-Path $PublishPath)"
Write-Success "Para ejecutar: cd $PublishPath && .\start.ps1"

if ($dockerAvailable) {
    Write-Info "Para ejecutar con Docker: docker run -p 5000:5000 ${DockerImage}:${DockerTag}"
    Write-Info "Para ejecutar con Docker Compose: docker-compose up -d"
}

Write-Host @"

📋 Próximos pasos:
1. Configurar reverse proxy (IIS/nginx)
2. Configurar SSL/TLS certificates
3. Configurar monitoring y logging
4. Setup backup de archivos de datos
5. Configurar Windows Service (opcional)
"@ -ForegroundColor Blue

Write-Success "¡Deployment listo! 🚀"

# Opcional: Abrir directorio de publicación
$openFolder = Read-Host "¿Abrir directorio de publicación? (y/N)"
if ($openFolder -match "^[Yy]$") {
    Invoke-Item (Resolve-Path $PublishPath)
}
