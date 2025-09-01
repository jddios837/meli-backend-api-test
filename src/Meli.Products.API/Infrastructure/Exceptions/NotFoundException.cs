namespace Meli.Products.API.Infrastructure.Exceptions;

/// <summary>
/// Excepción para recursos no encontrados
/// </summary>
public class NotFoundException : Exception
{
    public string ResourceName { get; }
    public string ResourceId { get; }

    public NotFoundException(string resourceName, string resourceId)
        : base($"{resourceName} with ID '{resourceId}' was not found.")
    {
        ResourceName = resourceName;
        ResourceId = resourceId;
    }

    public NotFoundException(string resourceName, string resourceId, Exception innerException)
        : base($"{resourceName} with ID '{resourceId}' was not found.", innerException)
    {
        ResourceName = resourceName;
        ResourceId = resourceId;
    }
}
