using Meli.Products.Domain.ValueObjects;
using Meli.Products.Domain.Enums;
using Meli.Products.Domain.Events;

namespace Meli.Products.Domain.Entities;

/// <summary>
/// Agregado principal que representa un producto en el sistema
/// Basado en el modelo de productos de MercadoLibre
/// </summary>
public class Product : AggregateRoot<ProductId>
{
    // Información básica del producto
    public string Title { get; private set; }
    public string Description { get; private set; }
    public Money Price { get; private set; }
    public Money? OriginalPrice { get; private set; }
    public ProductCondition Condition { get; private set; }
    public ProductStatus Status { get; private set; }
    public ListingType ListingType { get; private set; }

    // Información de inventario
    public int AvailableQuantity { get; private set; }
    public int SoldQuantity { get; private set; }

    // Información del vendedor
    public SellerId SellerId { get; private set; } = default!;

    // Información de marca y modelo
    public string? Brand { get; private set; }
    public string? Model { get; private set; }

    // Categoría y clasificación
    public string CategoryId { get; private set; }
    public string CategoryName { get; private set; }

    // Fechas importantes
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset LastModified { get; private set; }
    public DateTimeOffset? EndDate { get; private set; }

    // Analytics y métricas
    public int ViewCount { get; private set; }
    public Rating Rating { get; private set; }

    // Información adicional
    public string? WarrantyInfo { get; private set; }
    public bool HasFreeShipping { get; private set; }
    public ProductShippingInfo? ShippingInfo { get; private set; }

    // Colecciones de entidades relacionadas
    private readonly List<ProductImage> _images = new();
    private readonly List<ProductAttribute> _attributes = new();
    private readonly List<ProductQuestion> _questions = new();
    private readonly List<ProductReview> _reviews = new();

    public IReadOnlyCollection<ProductImage> Images => _images.AsReadOnly();
    public IReadOnlyCollection<ProductAttribute> Attributes => _attributes.AsReadOnly();
    public IReadOnlyCollection<ProductQuestion> Questions => _questions.AsReadOnly();
    public IReadOnlyCollection<ProductReview> Reviews => _reviews.AsReadOnly();

    // Constructor privado para serialización y Entity Framework
    private Product()
    {
        Title = string.Empty;
        Description = string.Empty;
        Price = Money.Pesos(0);
        CategoryId = string.Empty;
        CategoryName = string.Empty;
        Rating = Rating.Empty;
    }

    private Product(ProductId id, string title, string description, Money price, 
                   ProductCondition condition, SellerId sellerId, string categoryId, 
                   string categoryName, ListingType listingType)
    {
        Id = id;
        Title = title ?? throw new ArgumentNullException(nameof(title));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        Price = price ?? throw new ArgumentNullException(nameof(price));
        Condition = condition;
        Status = ProductStatus.Active;
        ListingType = listingType;
        AvailableQuantity = 1;
        SoldQuantity = 0;
        SellerId = sellerId ?? throw new ArgumentNullException(nameof(sellerId));
        CategoryId = categoryId ?? throw new ArgumentNullException(nameof(categoryId));
        CategoryName = categoryName ?? throw new ArgumentNullException(nameof(categoryName));
        CreatedAt = DateTimeOffset.UtcNow;
        LastModified = DateTimeOffset.UtcNow;
        ViewCount = 0;
        Rating = Rating.Empty;
        HasFreeShipping = listingType.IncludesFreeShipping();
    }

    /// <summary>
    /// Factory method para crear un nuevo producto
    /// </summary>
    public static Product Create(string title, string description, Money price, 
                                ProductCondition condition, SellerId sellerId, 
                                string categoryId, string categoryName, 
                                ListingType listingType = ListingType.FreeMarket)
    {
        // Validaciones
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be null or empty", nameof(title));

        if (title.Length > 200)
            throw new ArgumentException("Title cannot exceed 200 characters", nameof(title));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description cannot be null or empty", nameof(description));

        if (description.Length > 50000)
            throw new ArgumentException("Description cannot exceed 50000 characters", nameof(description));

        if (string.IsNullOrWhiteSpace(categoryId))
            throw new ArgumentException("Category ID cannot be null or empty", nameof(categoryId));

        if (string.IsNullOrWhiteSpace(categoryName))
            throw new ArgumentException("Category name cannot be null or empty", nameof(categoryName));

        var product = new Product(
            ProductId.NewId(),
            title.Trim(),
            description.Trim(),
            price,
            condition,
            sellerId,
            categoryId.Trim(),
            categoryName.Trim(),
            listingType
        );

        return product;
    }

    /// <summary>
    /// Registra una vista del producto para analytics
    /// </summary>
    public void RecordView(string? userIdentifier = null, string viewSource = "direct", 
                          ProductViewContext? context = null)
    {
        ViewCount++;
        LastModified = DateTimeOffset.UtcNow;

        // Levantar evento de dominio
        var viewEvent = new ProductViewedEvent(
            Id, 
            SellerId, 
            userIdentifier, 
            viewSource, 
            context ?? ProductViewContext.Empty
        );

        RaiseDomainEvent(viewEvent);
    }

    /// <summary>
    /// Registra solicitud de detalles del producto
    /// </summary>
    public void RecordDetailsRequest(ProductDetailType detailType, string? userIdentifier = null, 
                                   string requestSource = "api", ProductRequestContext? context = null)
    {
        var detailsEvent = new ProductDetailsRequestedEvent(
            Id,
            SellerId,
            userIdentifier,
            detailType,
            requestSource,
            context ?? ProductRequestContext.Empty
        );

        RaiseDomainEvent(detailsEvent);
    }

    /// <summary>
    /// Agrega una imagen al producto
    /// </summary>
    public void AddImage(string url, string alt, bool isPrimary = false)
    {
        if (_images.Count >= 10) // Límite de ML
            throw new InvalidOperationException("Cannot add more than 10 images");

        var image = ProductImage.Create(url, alt, isPrimary);
        
        // Si es primaria, quitar primary de las demás
        if (isPrimary)
        {
            foreach (var existingImage in _images)
            {
                existingImage.RemoveAsPrimary();
            }
        }

        _images.Add(image);
        LastModified = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Agrega un atributo al producto
    /// </summary>
    public void AddAttribute(string name, string value, string? unit = null, bool isHighlight = false)
    {
        var attribute = ProductAttribute.Create(name, value, unit, isHighlight);
        
        // Evitar atributos duplicados por nombre
        var existing = _attributes.FirstOrDefault(a => 
            a.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        
        if (existing != null)
        {
            existing.UpdateValue(value);
            if (!string.IsNullOrEmpty(unit))
                existing.UpdateUnit(unit);
            existing.SetHighlight(isHighlight);
        }
        else
        {
            _attributes.Add(attribute);
        }

        LastModified = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Establece información de marca y modelo
    /// </summary>
    public void SetBrandAndModel(string? brand, string? model)
    {
        Brand = brand?.Trim();
        Model = model?.Trim();

        // Agregar como atributos si no existen
        if (!string.IsNullOrEmpty(Brand))
            AddAttribute("Marca", Brand, isHighlight: true);
        
        if (!string.IsNullOrEmpty(Model))
            AddAttribute("Modelo", Model, isHighlight: true);

        LastModified = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Actualiza el precio del producto
    /// </summary>
    public void UpdatePrice(Money newPrice, Money? newOriginalPrice = null)
    {
        if (newPrice == null)
            throw new ArgumentNullException(nameof(newPrice));

        if (newPrice.Currency != Price.Currency)
            throw new ArgumentException("Currency must match current price currency");

        Price = newPrice;
        OriginalPrice = newOriginalPrice;
        LastModified = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Actualiza la cantidad disponible
    /// </summary>
    public void UpdateQuantity(int newQuantity)
    {
        if (newQuantity < 0)
            throw new ArgumentException("Quantity cannot be negative", nameof(newQuantity));

        AvailableQuantity = newQuantity;
        
        // Actualizar estado si no hay stock
        if (newQuantity == 0 && Status == ProductStatus.Active)
        {
            Status = ProductStatus.OutOfStock;
        }
        else if (newQuantity > 0 && Status == ProductStatus.OutOfStock)
        {
            Status = ProductStatus.Active;
        }

        LastModified = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Actualiza el rating del producto
    /// </summary>
    public void UpdateRating(Rating newRating)
    {
        Rating = newRating ?? throw new ArgumentNullException(nameof(newRating));
        LastModified = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Establece el status del producto (para mapeo desde JSON)
    /// </summary>
    public void SetStatus(ProductStatus status)
    {
        Status = status;
        LastModified = DateTimeOffset.UtcNow;
    }

    /// <summary>
    /// Agrega una pregunta al producto (para mapeo desde JSON)
    /// </summary>
    public void AddQuestionFromMapping(ProductQuestion question)
    {
        if (question == null)
            throw new ArgumentNullException(nameof(question));
            
        _questions.Add(question);
    }

    /// <summary>
    /// Agrega una reseña al producto (para mapeo desde JSON)
    /// </summary>
    public void AddReviewFromMapping(ProductReview review)
    {
        if (review == null)
            throw new ArgumentNullException(nameof(review));
            
        _reviews.Add(review);
    }

    // Propiedades calculadas útiles
    public bool IsAvailable => Status.IsAvailableForPurchase() && AvailableQuantity > 0;
    public bool IsVisible => Status.IsVisibleInSearch();
    public bool HasDiscount => OriginalPrice != null && OriginalPrice.Amount > Price.Amount;
    public decimal? DiscountPercentage => HasDiscount ? 
        Math.Round((1 - Price.Amount / OriginalPrice!.Amount) * 100, 2) : null;
    
    public ProductImage? PrimaryImage => _images.FirstOrDefault(i => i.IsPrimary) ?? _images.FirstOrDefault();
    public bool HasImages => _images.Count > 0;
    public bool HasQuestions => _questions.Count > 0;
    public bool HasReviews => _reviews.Count > 0;
    public bool IsNew => Condition == ProductCondition.New;
    public bool IsPremiumListing => ListingType.HasPremiumPlacement();

    /// <summary>
    /// Métodos de negocio adicionales para funcionalidad solo lectura
    /// </summary>
    
    /// <summary>
    /// Obtiene las imágenes ordenadas (primaria primero)
    /// </summary>
    public IEnumerable<ProductImage> GetOrderedImages()
    {
        return _images.OrderByDescending(i => i.IsPrimary).ThenBy(i => i.Order);
    }

    /// <summary>
    /// Obtiene las preguntas pendientes de respuesta
    /// </summary>
    public IEnumerable<ProductQuestion> GetPendingQuestions()
    {
        return _questions.Where(q => q.IsPending).OrderBy(q => q.DateCreated);
    }

    /// <summary>
    /// Obtiene las preguntas respondidas ordenadas por relevancia
    /// </summary>
    public IEnumerable<ProductQuestion> GetAnsweredQuestions(int limit = 10)
    {
        return _questions
            .Where(q => q.IsAnswered)
            .OrderByDescending(q => q.IsHighlighted)
            .ThenByDescending(q => q.DateCreated)
            .Take(limit);
    }

    /// <summary>
    /// Obtiene las reseñas más útiles
    /// </summary>
    public IEnumerable<ProductReview> GetTopReviews(int limit = 5)
    {
        return _reviews
            .Where(r => r.Status == ReviewStatus.Published)
            .OrderByDescending(r => r.HelpfulVotes)
            .ThenByDescending(r => r.IsVerifiedPurchase)
            .ThenByDescending(r => r.DateCreated)
            .Take(limit);
    }

    /// <summary>
    /// Obtiene atributos destacados para mostrar en resumen
    /// </summary>
    public IEnumerable<ProductAttribute> GetHighlightedAttributes()
    {
        return _attributes
            .Where(a => a.IsHighlight)
            .OrderBy(a => a.Order)
            .ThenBy(a => a.Name);
    }

    /// <summary>
    /// Obtiene todos los atributos ordenados
    /// </summary>
    public IEnumerable<ProductAttribute> GetAllAttributes()
    {
        return _attributes
            .OrderBy(a => a.Order)
            .ThenBy(a => a.Name);
    }

    /// <summary>
    /// Verifica si el producto es popular basado en vistas y rating
    /// </summary>
    public bool IsPopular()
    {
        return ViewCount > 1000 && Rating.Average >= 4.0m;
    }

    /// <summary>
    /// Verifica si el producto es una oferta (tiene descuento significativo)
    /// </summary>
    public bool IsOnSale()
    {
        return HasDiscount && DiscountPercentage >= 20;
    }

    /// <summary>
    /// Obtiene un resumen de las características principales
    /// </summary>
    public ProductSummary GetSummary()
    {
        return new ProductSummary(
            Id,
            Title,
            Price,
            OriginalPrice,
            PrimaryImage?.GetThumbnailUrl(),
            Condition,
            HasFreeShipping,
            Rating,
            SoldQuantity,
            IsAvailable
        );
    }

    /// <summary>
    /// Verifica si cumple con criterios de búsqueda básicos
    /// </summary>
    public bool MatchesSearchCriteria(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return true;

        var lowerSearchTerm = searchTerm.ToLowerInvariant();
        
        return Title.ToLowerInvariant().Contains(lowerSearchTerm) ||
               Description.ToLowerInvariant().Contains(lowerSearchTerm) ||
               (Brand?.ToLowerInvariant().Contains(lowerSearchTerm) ?? false) ||
               (Model?.ToLowerInvariant().Contains(lowerSearchTerm) ?? false) ||
               _attributes.Any(a => 
                   a.Name.ToLowerInvariant().Contains(lowerSearchTerm) ||
                   a.Value.ToLowerInvariant().Contains(lowerSearchTerm));
    }
}

/// <summary>
/// Value Object para información de envío del producto
/// </summary>
public class ProductShippingInfo : IEquatable<ProductShippingInfo>
{
    public bool IsFree { get; }
    public Money? Cost { get; }
    public string? EstimatedDelivery { get; }
    public List<string> AvailableMethods { get; }

    public ProductShippingInfo(bool isFree, Money? cost = null, string? estimatedDelivery = null, 
                              List<string>? availableMethods = null)
    {
        IsFree = isFree;
        Cost = cost;
        EstimatedDelivery = estimatedDelivery;
        AvailableMethods = availableMethods ?? new List<string>();
    }

    public static ProductShippingInfo Free(string? estimatedDelivery = null) 
        => new(true, null, estimatedDelivery);

    public static ProductShippingInfo Paid(Money cost, string? estimatedDelivery = null) 
        => new(false, cost, estimatedDelivery);

    public bool Equals(ProductShippingInfo? other)
        => other is not null 
        && IsFree == other.IsFree 
        && Cost == other.Cost 
        && EstimatedDelivery == other.EstimatedDelivery;

    public override bool Equals(object? obj)
        => obj is ProductShippingInfo other && Equals(other);

    public override int GetHashCode()
        => HashCode.Combine(IsFree, Cost, EstimatedDelivery);

    public static bool operator ==(ProductShippingInfo? left, ProductShippingInfo? right)
        => left?.Equals(right) ?? right is null;

    public static bool operator !=(ProductShippingInfo? left, ProductShippingInfo? right)
        => !(left == right);
}
