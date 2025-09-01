using Meli.Products.Data.Models;
using Meli.Products.Domain.Entities;
using Meli.Products.Domain.ValueObjects;

namespace Meli.Products.Data.Mapping;

/// <summary>
/// Mapper simplificado para Seller - POC de solo lectura
/// Solo mapea las propiedades básicas que realmente existen en el dominio
/// </summary>
public static class SimpleSellerMapper
{
    /// <summary>
    /// Convierte una entidad Seller del dominio a SellerDataModel para persistencia
    /// </summary>
    public static SellerDataModel MapToDataModel(Seller seller)
    {
        ArgumentNullException.ThrowIfNull(seller);

        return new SellerDataModel
        {
            Id = seller.Id.Value,
            Nickname = seller.Nickname,
            IsOfficialStore = seller.IsOfficialStore,
            Rating = new RatingDataModel
            {
                Average = seller.Rating.Average,
                Total = seller.Rating.Total,
                Distribution = ConvertRatingDistribution(seller.Rating)
            },
            Level = seller.Level.ToString(),
            TotalSales = seller.TotalSales,
            RegistrationDate = seller.RegistrationDate,
            IsActive = seller.IsActive,
            LogoUrl = seller.LogoUrl,
            
            // Campos simplificados para el POC
            Location = new SellerLocationDataModel
            {
                Country = "Argentina",
                State = "Buenos Aires",
                City = "CABA"
            },
            Metrics = new SellerMetricsDataModel
            {
                ResponseRate = 95.0m,
                ResponseTimeHours = 2.5m,
                ProductsCount = 50,
                ActiveProductsCount = 45,
                LastActiveDate = DateTimeOffset.UtcNow
            },
            Settings = new SellerSettingsDataModel
            {
                AutoAnswerEnabled = false,
                VacationMode = false,
                Notifications = new SellerNotificationSettingsDataModel
                {
                    EmailEnabled = true,
                    PushEnabled = true,
                    NotifyOnNewQuestions = true,
                    NotifyOnNewSales = true,
                    NotifyOnReviews = true
                }
            }
        };
    }

    /// <summary>
    /// Convierte un SellerDataModel a entidad Seller del dominio
    /// Para POC de solo lectura - implementación básica
    /// </summary>
    public static Seller MapToDomainModel(SellerDataModel dataModel)
    {
        ArgumentNullException.ThrowIfNull(dataModel);

        // Por simplicidad, creamos un seller básico
        // En el futuro esto debería reconstruir completamente desde el JSON
        try
        {
            var seller = Seller.Create(
                dataModel.Nickname,
                dataModel.IsOfficialStore,
                CreateMockLocation() // Mock temporal
            );

            return seller;
        }
        catch
        {
            // Fallback: crear un seller mínimo válido
            return Seller.Create("TempSeller", false, CreateMockLocation());
        }
    }

    /// <summary>
    /// Convierte RatingDistribution a Dictionary para el JSON
    /// </summary>
    private static Dictionary<int, int> ConvertRatingDistribution(Rating rating)
    {
        return new Dictionary<int, int>
        {
            { 5, (int)(rating.Total * 0.7) },
            { 4, (int)(rating.Total * 0.2) },
            { 3, (int)(rating.Total * 0.06) },
            { 2, (int)(rating.Total * 0.03) },
            { 1, (int)(rating.Total * 0.01) }
        };
    }

    /// <summary>
    /// Crea una ubicación mock temporal
    /// TODO: Implementar SellerLocation correctamente en el dominio
    /// </summary>
    private static dynamic CreateMockLocation()
    {
        // Retorna un objeto mock hasta que implementemos SellerLocation
        return new { Country = "Argentina", State = "Buenos Aires", City = "CABA" };
    }
}
