namespace Meli.Products.Domain.Entities;

/// <summary>
/// Entidad que representa una imagen de producto
/// Basada en el sistema de imágenes de MercadoLibre
/// </summary>
public class ProductImage : IEquatable<ProductImage>
{
    public Guid Id { get; private set; }
    public string Url { get; private set; }
    public string Alt { get; private set; }
    public bool IsPrimary { get; private set; }
    public int Order { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    // Constructor privado para serialización
    private ProductImage()
    {
        Id = default;
        Url = string.Empty;
        Alt = string.Empty;
    }

    private ProductImage(Guid id, string url, string alt, bool isPrimary, int order)
    {
        Id = id;
        Url = url ?? throw new ArgumentNullException(nameof(url));
        Alt = alt ?? throw new ArgumentNullException(nameof(alt));
        IsPrimary = isPrimary;
        Order = order;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Crea una nueva imagen de producto
    /// </summary>
    public static ProductImage Create(string url, string alt, bool isPrimary = false, int order = 0)
    {
        if (string.IsNullOrWhiteSpace(url))
            throw new ArgumentException("URL cannot be null or empty", nameof(url));

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            throw new ArgumentException("URL must be a valid absolute URI", nameof(url));

        if (!IsImageUrl(uri))
            throw new ArgumentException("URL must point to an image file", nameof(url));

        if (string.IsNullOrWhiteSpace(alt))
            alt = "Imagen del producto";

        if (order < 0)
            throw new ArgumentException("Order cannot be negative", nameof(order));

        return new ProductImage(Guid.NewGuid(), url, alt, isPrimary, order);
    }

    /// <summary>
    /// Marca esta imagen como primaria
    /// </summary>
    public void SetAsPrimary()
    {
        IsPrimary = true;
    }

    /// <summary>
    /// Remueve el estado de imagen primaria
    /// </summary>
    public void RemoveAsPrimary()
    {
        IsPrimary = false;
    }

    /// <summary>
    /// Actualiza el orden de la imagen
    /// </summary>
    public void UpdateOrder(int newOrder)
    {
        if (newOrder < 0)
            throw new ArgumentException("Order cannot be negative", nameof(newOrder));

        Order = newOrder;
    }

    /// <summary>
    /// Actualiza el texto alternativo
    /// </summary>
    public void UpdateAlt(string newAlt)
    {
        if (string.IsNullOrWhiteSpace(newAlt))
            throw new ArgumentException("Alt text cannot be null or empty", nameof(newAlt));

        Alt = newAlt;
    }

    /// <summary>
    /// Verifica si la URL apunta a un archivo de imagen
    /// </summary>
    private static bool IsImageUrl(Uri uri)
    {
        var path = uri.AbsolutePath.ToLowerInvariant();
        var imageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".bmp", ".svg" };
        
        return imageExtensions.Any(ext => path.EndsWith(ext)) || 
               uri.Host.Contains("mlstatic") || // Dominio de imágenes de MercadoLibre
               uri.Host.Contains("mlacdn") ||   // CDN de MercadoLibre
               path.Contains("/images/") ||
               path.Contains("/img/");
    }

    /// <summary>
    /// Obtiene el tamaño optimizado para thumbnail
    /// </summary>
    public string GetThumbnailUrl()
    {
        // Para URLs de MercadoLibre, podemos modificar el tamaño
        if (Url.Contains("mlstatic") || Url.Contains("mlacdn"))
        {
            return Url.Replace("-O.jpg", "-I.jpg") // Thumbnail size
                     .Replace("-F.jpg", "-I.jpg");
        }

        return Url; // Retorna URL original si no es de ML
    }

    /// <summary>
    /// Obtiene la URL optimizada para visualización completa
    /// </summary>
    public string GetFullSizeUrl()
    {
        // Para URLs de MercadoLibre, obtener el tamaño completo
        if (Url.Contains("mlstatic") || Url.Contains("mlacdn"))
        {
            return Url.Replace("-I.jpg", "-O.jpg") // Original size
                     .Replace("-T.jpg", "-O.jpg");
        }

        return Url; // Retorna URL original si no es de ML
    }

    public bool Equals(ProductImage? other)
        => other is not null && Id == other.Id;

    public override bool Equals(object? obj)
        => obj is ProductImage other && Equals(other);

    public override int GetHashCode()
        => Id.GetHashCode();

    public static bool operator ==(ProductImage? left, ProductImage? right)
        => left?.Equals(right) ?? right is null;

    public static bool operator !=(ProductImage? left, ProductImage? right)
        => !(left == right);
}
