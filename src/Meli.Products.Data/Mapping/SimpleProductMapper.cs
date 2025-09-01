using Meli.Products.Data.Models;
using Meli.Products.Domain.Entities;
using Meli.Products.Domain.ValueObjects;
using Meli.Products.Domain.Enums;

namespace Meli.Products.Data.Mapping;

/// <summary>
/// Mapper simplificado para el POC de solo lectura
/// Solo mapea las propiedades básicas que realmente existen en el dominio
/// </summary>
public static class SimpleProductMapper
{
    /// <summary>
    /// Convierte una entidad Product del dominio a ProductDataModel para persistencia
    /// </summary>
    public static ProductDataModel MapToDataModel(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        return new ProductDataModel
        {
            // Información básica
            Id = product.Id.Value,
            Title = product.Title,
            Description = product.Description,
            Price = new PriceDataModel { Amount = product.Price.Amount, Currency = product.Price.Currency },
            OriginalPrice = product.OriginalPrice != null ? 
                new PriceDataModel { Amount = product.OriginalPrice.Amount, Currency = product.OriginalPrice.Currency } : null,
            Condition = product.Condition.ToString(),
            Status = product.Status.ToString(),
            ListingType = product.ListingType.ToString(),

            // Inventario
            AvailableQuantity = product.AvailableQuantity,
            SoldQuantity = product.SoldQuantity,

            // Vendedor
            SellerId = product.SellerId.Value,

            // Marca y modelo
            Brand = product.Brand,
            Model = product.Model,

            // Categoría
            CategoryId = product.CategoryId,
            CategoryName = product.CategoryName,

            // Fechas
            CreatedAt = product.CreatedAt,
            LastModified = product.LastModified,
            EndDate = product.EndDate,

            // Analytics
            ViewCount = product.ViewCount,
            Rating = new RatingDataModel
            {
                Average = product.Rating.Average,
                Total = product.Rating.Total,
                Distribution = ConvertRatingDistribution(product.Rating)
            },

            // Información adicional
            WarrantyInfo = product.WarrantyInfo,
            HasFreeShipping = product.HasFreeShipping,

            // Campos calculados
            IsAvailable = product.IsAvailable,
            DiscountPercentage = product.OriginalPrice != null && product.OriginalPrice.Amount > product.Price.Amount
                ? Math.Round((1 - product.Price.Amount / product.OriginalPrice.Amount) * 100, 2)
                : null,
            
            // Colecciones simplificadas - solo información básica
            Images = product.Images.Select(img => new ProductImageDataModel
            {
                Id = img.Id.ToString(),
                Url = img.Url,
                Alt = img.Alt,
                IsPrimary = img.IsPrimary,
                SortOrder = img.Order,
                Width = 800, // Valor por defecto
                Height = 800 // Valor por defecto
            }).ToList(),

            Attributes = product.Attributes.Select(attr => new ProductAttributeDataModel
            {
                Id = attr.Id.ToString(),
                Name = attr.Name,
                Value = attr.Value,
                Type = "text",
                IsVisible = true,
                SortOrder = 1
            }).ToList(),

            Questions = product.Questions.Select(q => new ProductQuestionDataModel
            {
                Id = q.Id.ToString(),
                Text = q.Text,
                DateCreated = q.DateCreated,
                UserId = "USER_" + q.Id.ToString()[..8], // Mock UserId
                UserNickname = q.UserNickname,
                Status = q.Status.ToString(),
                IsFromBuyer = true, // Asumimos que todas las preguntas son de compradores
                Answer = q.Answer != null ? new ProductAnswerDataModel
                {
                    Text = q.Answer.Text,
                    DateCreated = q.Answer.DateCreated,
                    AnsweredBy = "SELLER", // Mock AnsweredBy
                    IsFromSeller = true
                } : null
            }).ToList(),

            Reviews = product.Reviews.Select(r => new ProductReviewDataModel
            {
                Id = r.Id.ToString(),
                Rating = r.Rating,
                Comment = r.Comment,
                Title = "Opinión del producto", // Mock Title
                DateCreated = r.DateCreated,
                UserId = "USER_" + r.Id.ToString()[..8], // Mock UserId
                UserNickname = r.UserNickname,
                IsVerifiedPurchase = r.IsVerifiedPurchase,
                OrderId = "ORDER_" + r.Id.ToString()[..8], // Mock OrderId
                HelpfulCount = 0, // Mock HelpfulCount
                NotHelpfulCount = 0 // Mock NotHelpfulCount
            }).ToList(),

            Tags = GenerateBasicTags(product.Title, product.Brand, product.CategoryName)
        };
    }

    /// <summary>
    /// Convierte un ProductDataModel a entidad Product del dominio
    /// Versión simplificada para POC de solo lectura
    /// </summary>
    public static Product MapToDomainModel(ProductDataModel dataModel)
    {
        ArgumentNullException.ThrowIfNull(dataModel);

        var productId = ProductId.From(dataModel.Id);
        var sellerId = SellerId.From(dataModel.SellerId);
        var price = Money.Create(dataModel.Price.Amount, dataModel.Price.Currency);
        var condition = Enum.Parse<ProductCondition>(dataModel.Condition);
        var listingType = Enum.Parse<ListingType>(dataModel.ListingType);

        // Crear el producto usando el factory method disponible
        var product = Product.Create(
            dataModel.Title,
            dataModel.Description,
            price,
            condition,
            sellerId,
            dataModel.CategoryId,
            dataModel.CategoryName,
            listingType
        );

        return product;
    }

    /// <summary>
    /// Convierte RatingDistribution a Dictionary para el JSON
    /// </summary>
    private static Dictionary<int, int> ConvertRatingDistribution(Rating rating)
    {
        // Por ahora retornamos un diccionario básico
        // En el futuro esto debería usar la implementación real de RatingDistribution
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
    /// Genera tags básicos para un producto
    /// </summary>
    private static List<string> GenerateBasicTags(string title, string? brand, string categoryName)
    {
        var tags = new List<string>();
        
        if (!string.IsNullOrEmpty(brand))
            tags.Add(brand.ToLower());

        var titleWords = title.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(w => w.Length > 3)
            .Take(3)
            .Select(w => w.ToLower().Trim(',', '.', '-'))
            .ToList();
        
        tags.AddRange(titleWords);
        tags.Add(categoryName.ToLower());

        return tags.Distinct().ToList();
    }
}
