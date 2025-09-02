# 🐳 Dockerfile para Meli Products API

# Usar la imagen base de .NET 8 runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Usar la imagen SDK para build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copiar archivos de proyecto y restaurar dependencias
COPY ["src/Meli.Products.API/Meli.Products.API.csproj", "src/Meli.Products.API/"]
COPY ["src/Meli.Products.Data/Meli.Products.Data.csproj", "src/Meli.Products.Data/"]
COPY ["src/Meli.Products.Domain/Meli.Products.Domain.csproj", "src/Meli.Products.Domain/"]
RUN dotnet restore "src/Meli.Products.API/Meli.Products.API.csproj"

# Copiar el código fuente
COPY . .

# Build de la aplicación
WORKDIR "/src/src/Meli.Products.API"
RUN dotnet build "Meli.Products.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publicar la aplicación
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Meli.Products.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Imagen final
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Crear directorio para datos
RUN mkdir -p /app/Data

# Copiar archivos de datos
COPY --from=build /src/src/Meli.Products.API/Data/ /app/Data/

# Configurar variables de entorno
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080

# Configurar usuario no-root para seguridad
RUN addgroup --system --gid 1001 appgroup
RUN adduser --system --uid 1001 --gid 1001 appuser
RUN chown -R appuser:appgroup /app
USER appuser

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
    CMD curl -f http://localhost:8080/health || exit 1

# Entry point
ENTRYPOINT ["dotnet", "Meli.Products.API.dll"]
