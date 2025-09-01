using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Meli.Products.Data.Configuration;
using Meli.Products.Data.Services;
using Meli.Products.Data.Models;
using Meli.Products.Data.Mapping;
using Meli.Products.Data.SampleData;
using Meli.Products.Domain.Entities;
using Meli.Products.Domain.Interfaces;
using Meli.Products.Domain.ValueObjects;
using System.Collections.Concurrent;

namespace Meli.Products.Data.Repositories;

/// <summary>
/// Implementación del repositorio de productos usando archivos JSON
/// Con cache en memoria y operaciones thread-safe para el POC de solo lectura
/// </summary>
public class JsonProductRepository : IProductRepository
{
    private readonly IFileService _fileService;
    private readonly IJsonSerializationService _jsonService;
    private readonly ICacheService _cacheService;
    private readonly ILogger<JsonProductRepository> _logger;
    private readonly FileStorageOptions _options;
    private readonly SemaphoreSlim _initSemaphore;
    private readonly object _lockObject = new();
    private volatile bool _isInitialized = false;

    // Cache keys
    private const string CACHE_KEY_ALL_PRODUCTS = "products:all";
    private const string CACHE_KEY_METADATA = "products:metadata";
    private const string CACHE_KEY_SELLERS = "sellers:all";
    private const string CACHE_KEY_PRODUCT_PREFIX = "product:";
    private const string CACHE_KEY_SELLER_PRODUCTS_PREFIX = "seller:products:";
    private const string CACHE_KEY_CATEGORY_PRODUCTS_PREFIX = "category:products:";

    public JsonProductRepository(
        IFileService fileService,
        IJsonSerializationService jsonService,
        ICacheService cacheService,
        ILogger<JsonProductRepository> logger,
        IOptions<FileStorageOptions> options)
    {
        _fileService = fileService ?? throw new ArgumentNullException(nameof(fileService));
        _jsonService = jsonService ?? throw new ArgumentNullException(nameof(jsonService));
        _cacheService = cacheService ?? throw new ArgumentNullException(nameof(cacheService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        _initSemaphore = new SemaphoreSlim(1, 1);

        _options.Validate();
        _options.EnsureDirectoriesExist();
    }

    #region Initialization

    /// <summary>
    /// Inicializa el repositorio y carga datos si es necesario
    /// </summary>
    private async Task EnsureInitializedAsync(CancellationToken cancellationToken = default)
    {
        if (_isInitialized) return;

        await _initSemaphore.WaitAsync(cancellationToken);
        try
        {
            if (_isInitialized) return;

            _logger.LogInformation("Inicializando JsonProductRepository...");

            // Verificar si existe el archivo de productos
            if (!_fileService.Exists(_options.ProductsFilePath))
            {
                if (_options.CreateSampleDataIfEmpty)
                {
                    await CreateSampleDataAsync(cancellationToken);
                }
                else
                {
                    throw new FileNotFoundException($"Archivo de productos no encontrado: {_options.ProductsFilePath}");
                }
            }

            // Validar integridad de datos si está habilitado
            if (_options.ValidateDataIntegrity)
            {
                await ValidateDataIntegrityAsync(cancellationToken);
            }

            _isInitialized = true;
            _logger.LogInformation("JsonProductRepository inicializado correctamente");
        }
        finally
        {
            _initSemaphore.Release();
        }
    }

    /// <summary>
    /// Crea datos de ejemplo si no existen
    /// </summary>
    private async Task CreateSampleDataAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creando datos de ejemplo...");

        var sampleData = SampleDataGenerator.GenerateSampleData();
        var json = await _jsonService.SerializeAsync(sampleData, cancellationToken);
        
        await _fileService.WriteAllTextAsync(_options.ProductsFilePath, json, cancellationToken);
        
        _logger.LogInformation("Datos de ejemplo creados correctamente en {FilePath}", _options.ProductsFilePath);
    }

    /// <summary>
    /// Valida la integridad de los datos JSON
    /// </summary>
    private async Task ValidateDataIntegrityAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var json = await _fileService.ReadAllTextAsync(_options.ProductsFilePath, cancellationToken);
            var data = await _jsonService.DeserializeAsync<ProductsFileModel>(json, cancellationToken);
            
            if (data == null)
                throw new InvalidDataException("No se pudieron deserializar los datos del archivo JSON");

            if (data.Products == null || data.Sellers == null)
                throw new InvalidDataException("El archivo JSON no contiene las secciones requeridas");

            _logger.LogDebug("Validación de integridad completada. Productos: {ProductCount}, Vendedores: {SellerCount}", 
                data.Products.Count, data.Sellers.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al validar la integridad de los datos");
            throw new InvalidDataException("Los datos JSON están corruptos o no son válidos", ex);
        }
    }

    #endregion

    #region Data Loading

    /// <summary>
    /// Carga todos los productos desde el archivo JSON
    /// </summary>
    private async Task<List<ProductDataModel>> LoadAllProductsAsync(CancellationToken cancellationToken = default)
    {
        return await _cacheService.GetOrSetAsync(
            CACHE_KEY_ALL_PRODUCTS,
            async ct =>
            {
                await EnsureInitializedAsync(ct);
                
                var json = await _fileService.ReadAllTextAsync(_options.ProductsFilePath, ct);
                var fileData = await _jsonService.DeserializeAsync<ProductsFileModel>(json, ct);
                
                if (fileData?.Products == null)
                    return new List<ProductDataModel>();

                _logger.LogDebug("Cargados {Count} productos desde archivo JSON", fileData.Products.Count);
                return fileData.Products;
            },
            _options.CacheExpirationMinutes,
            cancellationToken
        );
    }

    /// <summary>
    /// Carga todos los vendedores desde el archivo JSON
    /// </summary>
    private async Task<List<SellerDataModel>> LoadAllSellersAsync(CancellationToken cancellationToken = default)
    {
        return await _cacheService.GetOrSetAsync(
            CACHE_KEY_SELLERS,
            async ct =>
            {
                await EnsureInitializedAsync(ct);
                
                var json = await _fileService.ReadAllTextAsync(_options.ProductsFilePath, ct);
                var fileData = await _jsonService.DeserializeAsync<ProductsFileModel>(json, ct);
                
                if (fileData?.Sellers == null)
                    return new List<SellerDataModel>();

                _logger.LogDebug("Cargados {Count} vendedores desde archivo JSON", fileData.Sellers.Count);
                return fileData.Sellers;
            },
            _options.CacheExpirationMinutes,
            cancellationToken
        );
    }

    #endregion

    #region IProductRepository Implementation

    /// <inheritdoc />
    public async Task<Product?> GetByIdAsync(ProductId productId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(productId);

        var cacheKey = $"{CACHE_KEY_PRODUCT_PREFIX}{productId.Value}";
        
        return await _cacheService.GetOrSetAsync(
            cacheKey,
            async ct =>
            {
                var products = await LoadAllProductsAsync(ct);
                
                // Log detallado para debugging
                _logger.LogDebug("Buscando producto {ProductId} en {ProductCount} productos cargados", productId.Value, products.Count);
                _logger.LogDebug("IDs de productos disponibles: {ProductIds}", string.Join(", ", products.Select(p => p.Id)));
                
                // Log detallado del primer producto para debugging
                if (products.Any())
                {
                    var firstProduct = products.First();
                    _logger.LogDebug("Primer producto - ID: {Id}, Title: {Title}, Status: {Status}, Condition: {Condition}, ListingType: {ListingType}", 
                        firstProduct.Id, firstProduct.Title, firstProduct.Status, firstProduct.Condition, firstProduct.ListingType);
                }
                
                var productData = products.FirstOrDefault(p => p.Id == productId.Value);
                
                if (productData == null)
                {
                    _logger.LogDebug("Producto no encontrado: {ProductId}", productId.Value);
                    return null;
                }

                _logger.LogDebug("Producto encontrado en datos: {ProductId} - {Title} - Status: {Status}", 
                    productData.Id, productData.Title, productData.Status);

                try
                {
                    var product = SimpleProductMapper.MapToDomainModel(productData);
                    _logger.LogDebug("Producto mapeado exitosamente: {ProductId} - {Title} - Status: {Status}", 
                        productId.Value, product.Title, product.Status);
                    return product;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al mapear producto {ProductId}: {Message}", productId.Value, ex.Message);
                    return null;
                }
            },
            _options.CacheExpirationMinutes,
            cancellationToken
        ) ?? null; // Handle nullable warning
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Product>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 20;

        var products = await LoadAllProductsAsync(cancellationToken);
        
        var pagedProducts = products
            .Where(p => p.Status == "active")
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(SimpleProductMapper.MapToDomainModel)
            .ToList();

        _logger.LogDebug("Obtenidos {Count} productos para página {Page} (tamaño: {PageSize})", 
            pagedProducts.Count, pageNumber, pageSize);

        return pagedProducts.AsReadOnly();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Product>> GetBySellerIdAsync(SellerId sellerId, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sellerId);
        
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 20;

        var cacheKey = $"{CACHE_KEY_SELLER_PRODUCTS_PREFIX}{sellerId.Value}:{pageNumber}:{pageSize}";

        return await _cacheService.GetOrSetAsync(
            cacheKey,
            async ct =>
            {
                var products = await LoadAllProductsAsync(ct);
                
                var sellerProducts = products
                    .Where(p => p.SellerId == sellerId.Value && p.Status == "active")
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(SimpleProductMapper.MapToDomainModel)
                    .ToList();

                _logger.LogDebug("Obtenidos {Count} productos del vendedor {SellerId}", sellerProducts.Count, sellerId.Value);
                return sellerProducts.AsReadOnly();
            },
            _options.SearchCacheExpirationMinutes,
            cancellationToken
        );
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Product>> GetRelatedProductsAsync(ProductId productId, int limit = 10, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(productId);
        
        if (limit < 1 || limit > 50) limit = 10;

        var products = await LoadAllProductsAsync(cancellationToken);
        var sourceProduct = products.FirstOrDefault(p => p.Id == productId.Value);
        
        if (sourceProduct == null)
            return new List<Product>().AsReadOnly();

        // Obtener productos relacionados por categoría, excluyendo el producto actual
        var relatedProducts = products
            .Where(p => p.Id != productId.Value && 
                       p.CategoryId == sourceProduct.CategoryId && 
                       p.Status == "active")
            .Take(limit)
            .Select(SimpleProductMapper.MapToDomainModel)
            .ToList();

        _logger.LogDebug("Obtenidos {Count} productos relacionados para {ProductId}", relatedProducts.Count, productId.Value);
        return relatedProducts.AsReadOnly();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ProductImage>> GetProductImagesAsync(ProductId productId, CancellationToken cancellationToken = default)
    {
        var product = await GetByIdAsync(productId, cancellationToken);
        return product?.Images.ToList().AsReadOnly() ?? new List<ProductImage>().AsReadOnly();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ProductQuestion>> GetProductQuestionsAsync(ProductId productId, int pageNumber = 1, int pageSize = 10, bool onlyAnswered = false, CancellationToken cancellationToken = default)
    {
        var product = await GetByIdAsync(productId, cancellationToken);
        if (product == null) return new List<ProductQuestion>().AsReadOnly();

        var questions = product.Questions.AsEnumerable();
        
        if (onlyAnswered)
            questions = questions.Where(q => q.Answer != null);

        var pagedQuestions = questions
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return pagedQuestions.AsReadOnly();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ProductReview>> GetProductReviewsAsync(ProductId productId, int pageNumber = 1, int pageSize = 10, string sortBy = "newest", CancellationToken cancellationToken = default)
    {
        var product = await GetByIdAsync(productId, cancellationToken);
        if (product == null) return new List<ProductReview>().AsReadOnly();

        var reviews = product.Reviews.AsEnumerable();

        // Aplicar ordenamiento
        reviews = sortBy.ToLower() switch
        {
            "oldest" => reviews.OrderBy(r => r.DateCreated),
            "rating" => reviews.OrderByDescending(r => r.Rating),
            _ => reviews.OrderByDescending(r => r.DateCreated) // "newest" por defecto
        };

        var pagedReviews = reviews
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return pagedReviews.AsReadOnly();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Product>> SearchProductsAsync(string searchTerm, int pageNumber = 1, int pageSize = 20, string? categoryId = null, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return await GetAllAsync(pageNumber, pageSize, cancellationToken);

        var products = await LoadAllProductsAsync(cancellationToken);
        var searchTermLower = searchTerm.ToLower();

        var filteredProducts = products
            .Where(p => p.Status == "active" &&
                       (p.Title.ToLower().Contains(searchTermLower) ||
                        p.Description.ToLower().Contains(searchTermLower) ||
                        (p.Brand?.ToLower().Contains(searchTermLower) == true) ||
                        p.Tags.Any(tag => tag.Contains(searchTermLower))))
            .Where(p => categoryId == null || p.CategoryId == categoryId)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(SimpleProductMapper.MapToDomainModel)
            .ToList();

        _logger.LogDebug("Búsqueda '{SearchTerm}' devolvió {Count} productos", searchTerm, filteredProducts.Count);
        return filteredProducts.AsReadOnly();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Product>> GetByCategoryAsync(string categoryId, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(categoryId);

        var cacheKey = $"{CACHE_KEY_CATEGORY_PRODUCTS_PREFIX}{categoryId}:{pageNumber}:{pageSize}";

        return await _cacheService.GetOrSetAsync(
            cacheKey,
            async ct =>
            {
                var products = await LoadAllProductsAsync(ct);
                
                var categoryProducts = products
                    .Where(p => p.CategoryId == categoryId && p.Status == "active")
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(SimpleProductMapper.MapToDomainModel)
                    .ToList();

                return categoryProducts.AsReadOnly();
            },
            _options.SearchCacheExpirationMinutes,
            cancellationToken
        );
    }

    /// <inheritdoc />
    public async Task<int> GetTotalCountAsync(string? searchTerm = null, string? categoryId = null, SellerId? sellerId = null, CancellationToken cancellationToken = default)
    {
        var products = await LoadAllProductsAsync(cancellationToken);
        
        var query = products.Where(p => p.Status == "active");

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchTermLower = searchTerm.ToLower();
            query = query.Where(p => 
                p.Title.ToLower().Contains(searchTermLower) ||
                p.Description.ToLower().Contains(searchTermLower) ||
                (p.Brand?.ToLower().Contains(searchTermLower) == true) ||
                p.Tags.Any(tag => tag.Contains(searchTermLower)));
        }

        if (!string.IsNullOrWhiteSpace(categoryId))
            query = query.Where(p => p.CategoryId == categoryId);

        if (sellerId != null)
            query = query.Where(p => p.SellerId == sellerId.Value);

        return query.Count();
    }

    /// <inheritdoc />
    public async Task<bool> ExistsAsync(ProductId productId, CancellationToken cancellationToken = default)
    {
        var product = await GetByIdAsync(productId, cancellationToken);
        return product != null;
    }

    #endregion

    #region IDisposable

    public void Dispose()
    {
        _initSemaphore?.Dispose();
    }

    #endregion
}
