using Meli.Products.Domain.Entities;
using Meli.Products.Domain.ValueObjects;

namespace Meli.Products.Domain.Interfaces;

/// <summary>
/// Contrato del repositorio de productos (Solo lectura para el POC)
/// Define las operaciones disponibles para acceder a productos
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Obtiene un producto por su ID
    /// </summary>
    /// <param name="productId">ID del producto a buscar</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>El producto si existe, null en caso contrario</returns>
    Task<Product?> GetByIdAsync(ProductId productId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene todos los productos disponibles con paginación
    /// </summary>
    /// <param name="pageNumber">Número de página (base 1)</param>
    /// <param name="pageSize">Tamaño de página</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Lista paginada de productos</returns>
    Task<IReadOnlyList<Product>> GetAllAsync(int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene productos por vendedor
    /// </summary>
    /// <param name="sellerId">ID del vendedor</param>
    /// <param name="pageNumber">Número de página (base 1)</param>
    /// <param name="pageSize">Tamaño de página</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Lista de productos del vendedor</returns>
    Task<IReadOnlyList<Product>> GetBySellerIdAsync(SellerId sellerId, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene productos relacionados a un producto específico
    /// </summary>
    /// <param name="productId">ID del producto de referencia</param>
    /// <param name="limit">Cantidad máxima de productos relacionados</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Lista de productos relacionados</returns>
    Task<IReadOnlyList<Product>> GetRelatedProductsAsync(ProductId productId, int limit = 10, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene las imágenes de un producto específico
    /// </summary>
    /// <param name="productId">ID del producto</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Lista de imágenes del producto</returns>
    Task<IReadOnlyList<ProductImage>> GetProductImagesAsync(ProductId productId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene las preguntas de un producto con paginación
    /// </summary>
    /// <param name="productId">ID del producto</param>
    /// <param name="pageNumber">Número de página (base 1)</param>
    /// <param name="pageSize">Tamaño de página</param>
    /// <param name="onlyAnswered">Si true, solo devuelve preguntas respondidas</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Lista paginada de preguntas</returns>
    Task<IReadOnlyList<ProductQuestion>> GetProductQuestionsAsync(ProductId productId, int pageNumber = 1, int pageSize = 10, 
                                                                  bool onlyAnswered = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene las reseñas de un producto con paginación
    /// </summary>
    /// <param name="productId">ID del producto</param>
    /// <param name="pageNumber">Número de página (base 1)</param>
    /// <param name="pageSize">Tamaño de página</param>
    /// <param name="sortBy">Criterio de ordenamiento (newest, helpful, rating)</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Lista paginada de reseñas</returns>
    Task<IReadOnlyList<ProductReview>> GetProductReviewsAsync(ProductId productId, int pageNumber = 1, int pageSize = 10, 
                                                              string sortBy = "newest", CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca productos por término de búsqueda
    /// </summary>
    /// <param name="searchTerm">Término a buscar en título, descripción, marca, etc.</param>
    /// <param name="pageNumber">Número de página (base 1)</param>
    /// <param name="pageSize">Tamaño de página</param>
    /// <param name="categoryId">ID de categoría para filtrar (opcional)</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Lista de productos que coinciden con la búsqueda</returns>
    Task<IReadOnlyList<Product>> SearchProductsAsync(string searchTerm, int pageNumber = 1, int pageSize = 20, 
                                                     string? categoryId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene productos por categoría
    /// </summary>
    /// <param name="categoryId">ID de la categoría</param>
    /// <param name="pageNumber">Número de página (base 1)</param>
    /// <param name="pageSize">Tamaño de página</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Lista de productos de la categoría</returns>
    Task<IReadOnlyList<Product>> GetByCategoryAsync(string categoryId, int pageNumber = 1, int pageSize = 20, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtiene el conteo total de productos (para paginación)
    /// </summary>
    /// <param name="searchTerm">Término de búsqueda (opcional)</param>
    /// <param name="categoryId">ID de categoría (opcional)</param>
    /// <param name="sellerId">ID de vendedor (opcional)</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>Número total de productos que coinciden con los filtros</returns>
    Task<int> GetTotalCountAsync(string? searchTerm = null, string? categoryId = null, SellerId? sellerId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifica si un producto existe
    /// </summary>
    /// <param name="productId">ID del producto</param>
    /// <param name="cancellationToken">Token de cancelación</param>
    /// <returns>True si el producto existe, false en caso contrario</returns>
    Task<bool> ExistsAsync(ProductId productId, CancellationToken cancellationToken = default);
}
