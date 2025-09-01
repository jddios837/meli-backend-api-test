using Meli.Products.Domain.Entities;
using Meli.Products.Domain.ValueObjects;

namespace Meli.Products.Domain.Interfaces;

/// <summary>
/// Contrato del repositorio de vendedores (Solo lectura para el POC)
/// Define las operaciones disponibles para acceder a información de vendedores
/// </summary>
public interface ISellerRepository
{
    /// <summary>
    /// Obtiene un vendedor por su ID
    /// </summary>
    /// <param name="sellerId">ID del vendedor a buscar</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>El vendedor si existe, null en caso contrario</returns>
    Task<Seller?> GetByIdAsync(SellerId sellerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene un vendedor por su nickname
    /// </summary>
    /// <param name="nickname">Nickname del vendedor</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>El vendedor si existe, null en caso contrario</returns>
    Task<Seller?> GetByNicknameAsync(string nickname, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene todos los productos de un vendedor
    /// </summary>
    /// <param name="sellerId">ID del vendedor</param>
    /// <param name="pageNumber">Número de página (base 1)</param>
    /// <param name="pageSize">Tamaño de página</param>
    /// <param name="onlyActive">Si true, solo devuelve productos activos</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Lista de productos del vendedor</returns>
    Task<IReadOnlyList<Product>> GetSellerProductsAsync(SellerId sellerId, int pageNumber = 1, int pageSize = 20, 
                                                        bool onlyActive = true, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene vendedores por ubicación
    /// </summary>
    /// <param name="country">País del vendedor</param>
    /// <param name="state">Estado/provincia del vendedor (opcional)</param>
    /// <param name="city">Ciudad del vendedor (opcional)</param>
    /// <param name="pageNumber">Número de página (base 1)</param>
    /// <param name="pageSize">Tamaño de página</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Lista de vendedores en la ubicación especificada</returns>
    Task<IReadOnlyList<Seller>> GetByLocationAsync(string country, string? state = null, string? city = null,
                                                   int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene vendedores por nivel
    /// </summary>
    /// <param name="level">Nivel del vendedor</param>
    /// <param name="pageNumber">Número de página (base 1)</param>
    /// <param name="pageSize">Tamaño de página</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Lista de vendedores del nivel especificado</returns>
    Task<IReadOnlyList<Seller>> GetByLevelAsync(SellerLevel level, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene vendedores oficiales (tiendas oficiales)
    /// </summary>
    /// <param name="pageNumber">Número de página (base 1)</param>
    /// <param name="pageSize">Tamaño de página</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Lista de tiendas oficiales</returns>
    Task<IReadOnlyList<Seller>> GetOfficialStoresAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca vendedores por nombre/nickname
    /// </summary>
    /// <param name="searchTerm">Término a buscar en el nickname</param>
    /// <param name="pageNumber">Número de página (base 1)</param>
    /// <param name="pageSize">Tamaño de página</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Lista de vendedores que coinciden con la búsqueda</returns>
    Task<IReadOnlyList<Seller>> SearchSellersAsync(string searchTerm, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene las estadísticas de un vendedor
    /// </summary>
    /// <param name="sellerId">ID del vendedor</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Estadísticas del vendedor (total productos, ventas, etc.)</returns>
    Task<SellerStatistics?> GetSellerStatisticsAsync(SellerId sellerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene el conteo total de vendedores (para paginación)
    /// </summary>
    /// <param name="searchTerm">Término de búsqueda (opcional)</param>
    /// <param name="country">País (opcional)</param>
    /// <param name="level">Nivel (opcional)</param>
    /// <param name="isOfficialStore">Si es tienda oficial (opcional)</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Número total de vendedores que coinciden con los filtros</returns>
    Task<int> GetTotalCountAsync(string? searchTerm = null, string? country = null, SellerLevel? level = null, 
                                bool? isOfficialStore = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifica si un vendedor existe
    /// </summary>
    /// <param name="sellerId">ID del vendedor</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>True si el vendedor existe, false en caso contrario</returns>
    Task<bool> ExistsAsync(SellerId sellerId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Value Object que representa estadísticas de un vendedor
/// </summary>
public class SellerStatistics
{
    public SellerId SellerId { get; }
    public int TotalProducts { get; }
    public int ActiveProducts { get; }
    public int TotalSales { get; }
    public int TotalQuestions { get; }
    public int AnsweredQuestions { get; }
    public decimal AverageResponseTimeHours { get; }
    public Rating OverallRating { get; }
    public DateTimeOffset LastActiveDate { get; }
    public TimeSpan TimeAsSeller { get; }

    public SellerStatistics(SellerId sellerId, int totalProducts, int activeProducts, int totalSales,
                           int totalQuestions, int answeredQuestions, decimal averageResponseTimeHours,
                           Rating overallRating, DateTimeOffset lastActiveDate, TimeSpan timeAsSeller)
    {
        SellerId = sellerId ?? throw new ArgumentNullException(nameof(sellerId));
        TotalProducts = Math.Max(0, totalProducts);
        ActiveProducts = Math.Max(0, activeProducts);
        TotalSales = Math.Max(0, totalSales);
        TotalQuestions = Math.Max(0, totalQuestions);
        AnsweredQuestions = Math.Max(0, answeredQuestions);
        AverageResponseTimeHours = Math.Max(0, averageResponseTimeHours);
        OverallRating = overallRating ?? throw new ArgumentNullException(nameof(overallRating));
        LastActiveDate = lastActiveDate;
        TimeAsSeller = timeAsSeller;
    }

    /// <summary>
    /// Porcentaje de preguntas respondidas
    /// </summary>
    public decimal ResponseRate => TotalQuestions > 0 ? 
        Math.Round((decimal)AnsweredQuestions / TotalQuestions * 100, 1) : 0;

    /// <summary>
    /// Porcentaje de productos activos
    /// </summary>
    public decimal ActiveProductsRate => TotalProducts > 0 ? 
        Math.Round((decimal)ActiveProducts / TotalProducts * 100, 1) : 0;

    /// <summary>
    /// Verifica si es un vendedor activo (actividad reciente)
    /// </summary>
    public bool IsActiveSeller => (DateTimeOffset.UtcNow - LastActiveDate) < TimeSpan.FromDays(30);

    /// <summary>
    /// Verifica si tiene buenas métricas generales
    /// </summary>
    public bool HasGoodMetrics => ResponseRate >= 90 && OverallRating.Average >= 4.0m && ActiveProductsRate >= 50;
}
