using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Meli.Products.Data.Configuration;
using Meli.Products.Data.Services;
using Meli.Products.Data.Models;
using Meli.Products.Data.Mapping;
using Meli.Products.Domain.Entities;
using Meli.Products.Domain.Interfaces;
using Meli.Products.Domain.ValueObjects;

namespace Meli.Products.Data.Repositories;

/// <summary>
/// Implementación del repositorio de vendedores usando archivos JSON
/// Versión simplificada para POC de solo lectura
/// </summary>
public class JsonSellerRepository : ISellerRepository
{
    private readonly IFileService _fileService;
    private readonly IJsonSerializationService _jsonService;
    private readonly ICacheService _cacheService;
    private readonly ILogger<JsonSellerRepository> _logger;
    private readonly FileStorageOptions _options;

    // Cache keys
    private const string CACHE_KEY_ALL_SELLERS = "sellers:all";
    private const string CACHE_KEY_SELLER_PREFIX = "seller:";

    public JsonSellerRepository(
        IFileService fileService,
        IJsonSerializationService jsonService,
        ICacheService cacheService,
        ILogger<JsonSellerRepository> logger,
        IOptions<FileStorageOptions> options)
    {
        _fileService = fileService ?? throw new ArgumentNullException(nameof(fileService));
        _jsonService = jsonService ?? throw new ArgumentNullException(nameof(jsonService));
        _cacheService = cacheService ?? throw new ArgumentNullException(nameof(cacheService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
    }

    #region Data Loading

    /// <summary>
    /// Carga todos los vendedores desde el archivo JSON
    /// </summary>
    private async Task<List<SellerDataModel>> LoadAllSellersAsync(CancellationToken cancellationToken = default)
    {
        return await _cacheService.GetOrSetAsync(
            CACHE_KEY_ALL_SELLERS,
            async ct =>
            {
                if (!_fileService.Exists(_options.ProductsFilePath))
                    return new List<SellerDataModel>();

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

    #region ISellerRepository Implementation

    /// <inheritdoc />
    public async Task<Seller?> GetByIdAsync(SellerId sellerId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(sellerId);

        var cacheKey = $"{CACHE_KEY_SELLER_PREFIX}{sellerId.Value}";
        
        return await _cacheService.GetOrSetAsync(
            cacheKey,
            async ct =>
            {
                var sellers = await LoadAllSellersAsync(ct);
                var sellerData = sellers.FirstOrDefault(s => s.Id == sellerId.Value);
                
                if (sellerData == null)
                {
                    _logger.LogDebug("Vendedor no encontrado: {SellerId}", sellerId.Value);
                    return null;
                }

                var seller = SimpleSellerMapper.MapToDomainModel(sellerData);
                _logger.LogDebug("Vendedor encontrado: {SellerId} - {Nickname}", sellerId.Value, seller.Nickname);
                return seller;
            },
            _options.CacheExpirationMinutes,
            cancellationToken
        );
    }

    /// <inheritdoc />
    public async Task<Seller?> GetByNicknameAsync(string nickname, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nickname);

        var sellers = await LoadAllSellersAsync(cancellationToken);
        var sellerData = sellers.FirstOrDefault(s => 
            s.Nickname.Equals(nickname, StringComparison.OrdinalIgnoreCase));
        
        if (sellerData == null)
        {
            _logger.LogDebug("Vendedor no encontrado por nickname: {Nickname}", nickname);
            return null;
        }

        var seller = SimpleSellerMapper.MapToDomainModel(sellerData);
        _logger.LogDebug("Vendedor encontrado por nickname: {Nickname} - ID: {SellerId}", nickname, seller.Id.Value);
        return seller;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Product>> GetSellerProductsAsync(SellerId sellerId, int pageNumber = 1, int pageSize = 20, bool onlyActive = true, CancellationToken cancellationToken = default)
    {
        // Esta implementación requiere acceso al repositorio de productos
        // Por simplicidad del POC, retornamos una lista vacía
        // En una implementación completa, esto requeriría inyección del IProductRepository
        _logger.LogWarning("GetSellerProductsAsync no implementado en esta versión del POC");
        return new List<Product>().AsReadOnly();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Seller>> GetByLocationAsync(string country, string? state = null, string? city = null, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(country);

        var sellers = await LoadAllSellersAsync(cancellationToken);
        
        var filteredSellers = sellers
            .Where(s => s.IsActive && 
                       s.Location.Country.Equals(country, StringComparison.OrdinalIgnoreCase))
            .Where(s => state == null || s.Location.State.Equals(state, StringComparison.OrdinalIgnoreCase))
            .Where(s => city == null || s.Location.City.Equals(city, StringComparison.OrdinalIgnoreCase))
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(SimpleSellerMapper.MapToDomainModel)
            .ToList();

        _logger.LogDebug("Obtenidos {Count} vendedores por ubicación: {Country}/{State}/{City}", 
            filteredSellers.Count, country, state, city);

        return filteredSellers.AsReadOnly();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Seller>> GetByLevelAsync(SellerLevel level, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var sellers = await LoadAllSellersAsync(cancellationToken);
        
        var levelString = level.ToString();
        var filteredSellers = sellers
            .Where(s => s.IsActive && s.Level == levelString)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(SimpleSellerMapper.MapToDomainModel)
            .ToList();

        _logger.LogDebug("Obtenidos {Count} vendedores de nivel {Level}", filteredSellers.Count, level);
        return filteredSellers.AsReadOnly();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Seller>> GetOfficialStoresAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var sellers = await LoadAllSellersAsync(cancellationToken);
        
        var officialStores = sellers
            .Where(s => s.IsActive && s.IsOfficialStore)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(SimpleSellerMapper.MapToDomainModel)
            .ToList();

        _logger.LogDebug("Obtenidas {Count} tiendas oficiales", officialStores.Count);
        return officialStores.AsReadOnly();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Seller>> SearchSellersAsync(string searchTerm, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(searchTerm);

        var sellers = await LoadAllSellersAsync(cancellationToken);
        var searchTermLower = searchTerm.ToLower();
        
        var filteredSellers = sellers
            .Where(s => s.IsActive && 
                       s.Nickname.ToLower().Contains(searchTermLower))
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(SimpleSellerMapper.MapToDomainModel)
            .ToList();

        _logger.LogDebug("Búsqueda de vendedores '{SearchTerm}' devolvió {Count} resultados", searchTerm, filteredSellers.Count);
        return filteredSellers.AsReadOnly();
    }

    /// <inheritdoc />
    public async Task<SellerStatistics?> GetSellerStatisticsAsync(SellerId sellerId, CancellationToken cancellationToken = default)
    {
        var seller = await GetByIdAsync(sellerId, cancellationToken);
        if (seller == null) return null;

        // Para el POC, generamos estadísticas mock
        return new SellerStatistics(
            sellerId,
            totalProducts: 50,
            activeProducts: 45,
            totalSales: seller.TotalSales,
            totalQuestions: 120,
            answeredQuestions: 115,
            averageResponseTimeHours: 2.5m,
            overallRating: seller.Rating,
            lastActiveDate: DateTimeOffset.UtcNow.AddDays(-1),
            timeAsSeller: DateTimeOffset.UtcNow - seller.RegistrationDate
        );
    }

    /// <inheritdoc />
    public async Task<int> GetTotalCountAsync(string? searchTerm = null, string? country = null, SellerLevel? level = null, bool? isOfficialStore = null, CancellationToken cancellationToken = default)
    {
        var sellers = await LoadAllSellersAsync(cancellationToken);
        
        var query = sellers.Where(s => s.IsActive);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchTermLower = searchTerm.ToLower();
            query = query.Where(s => s.Nickname.ToLower().Contains(searchTermLower));
        }

        if (!string.IsNullOrWhiteSpace(country))
            query = query.Where(s => s.Location.Country.Equals(country, StringComparison.OrdinalIgnoreCase));

        if (level.HasValue)
            query = query.Where(s => s.Level == level.Value.ToString());

        if (isOfficialStore.HasValue)
            query = query.Where(s => s.IsOfficialStore == isOfficialStore.Value);

        return query.Count();
    }

    /// <inheritdoc />
    public async Task<bool> ExistsAsync(SellerId sellerId, CancellationToken cancellationToken = default)
    {
        var seller = await GetByIdAsync(sellerId, cancellationToken);
        return seller != null;
    }

    #endregion
}
