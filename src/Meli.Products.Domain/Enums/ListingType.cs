namespace Meli.Products.Domain.Enums;

/// <summary>
/// Tipo de publicación según categorías de MercadoLibre
/// </summary>
public enum ListingType
{
    /// <summary>
    /// Publicación gratuita básica
    /// </summary>
    FreeMarket,

    /// <summary>
    /// Publicación clásica con más visibilidad
    /// </summary>
    Gold,

    /// <summary>
    /// Publicación premium con máxima visibilidad
    /// </summary>
    GoldPro,

    /// <summary>
    /// Publicación especial con destacados
    /// </summary>
    GoldSpecial,

    /// <summary>
    /// Publicación para vendedores oficiales
    /// </summary>
    OfficialStore
}

/// <summary>
/// Extensiones para ListingType
/// </summary>
public static class ListingTypeExtensions
{
    /// <summary>
    /// Obtiene la descripción en español para mostrar en UI
    /// </summary>
    public static string GetDisplayName(this ListingType listingType)
    {
        return listingType switch
        {
            ListingType.FreeMarket => "Clásica",
            ListingType.Gold => "Oro",
            ListingType.GoldPro => "Oro Pro",
            ListingType.GoldSpecial => "Oro Especial",
            ListingType.OfficialStore => "Tienda Oficial",
            _ => listingType.ToString()
        };
    }

    /// <summary>
    /// Obtiene el nivel de visibilidad (mayor número = más visibilidad)
    /// </summary>
    public static int GetVisibilityLevel(this ListingType listingType)
    {
        return listingType switch
        {
            ListingType.FreeMarket => 1,
            ListingType.Gold => 2,
            ListingType.GoldPro => 3,
            ListingType.GoldSpecial => 4,
            ListingType.OfficialStore => 5,
            _ => 0
        };
    }

    /// <summary>
    /// Verifica si incluye envío gratis
    /// </summary>
    public static bool IncludesFreeShipping(this ListingType listingType)
    {
        return listingType is ListingType.GoldPro or ListingType.GoldSpecial or ListingType.OfficialStore;
    }

    /// <summary>
    /// Verifica si aparece en posiciones destacadas
    /// </summary>
    public static bool HasPremiumPlacement(this ListingType listingType)
    {
        return listingType is ListingType.GoldSpecial or ListingType.OfficialStore;
    }
}
