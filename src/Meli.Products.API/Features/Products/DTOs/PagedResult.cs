namespace Meli.Products.API.Features.Products.DTOs;

/// <summary>
/// Resultado paginado genérico
/// </summary>
/// <typeparam name="T">Tipo de los elementos</typeparam>
public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalItems { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}

/// <summary>
/// Request base para consultas paginadas
/// </summary>
public class PagedRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    
    public PagedRequest()
    {
        // Validar y corregir valores por defecto
        if (PageNumber < 1) PageNumber = 1;
        if (PageSize < 1) PageSize = 10;
        if (PageSize > 100) PageSize = 100; // Límite máximo
    }
}
