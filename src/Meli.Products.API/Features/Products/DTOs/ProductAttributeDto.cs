namespace Meli.Products.API.Features.Products.DTOs;

/// <summary>
/// DTO para atributos de producto
/// </summary>
public class ProductAttributeDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}
