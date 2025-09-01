using AutoMapper;
using Meli.Products.API.Features.Products.DTOs;
using Meli.Products.Domain.Entities;

namespace Meli.Products.API.Features.Products.Mappings;

/// <summary>
/// Perfil de mapeo de AutoMapper para entidades de producto
/// </summary>
public class ProductMappingProfile : Profile
{
    public ProductMappingProfile()
    {
        // Product -> ProductDetailDto
        CreateMap<Product, ProductDetailDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.Value))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price.Amount))
            .ForMember(dest => dest.Currency, opt => opt.MapFrom(src => src.Price.Currency))
            .ForMember(dest => dest.OriginalPrice, opt => opt.MapFrom(src => src.OriginalPrice != null ? src.OriginalPrice.Amount : (decimal?)null))
            .ForMember(dest => dest.Condition, opt => opt.MapFrom(src => src.Condition.ToString()))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.ListingType, opt => opt.MapFrom(src => src.ListingType.ToString()))
            .ForMember(dest => dest.DateCreated, opt => opt.MapFrom(src => src.CreatedAt.DateTime))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(src => src.LastModified.DateTime))
            .ForMember(dest => dest.FreeShipping, opt => opt.MapFrom(src => src.HasFreeShipping))
            .ForMember(dest => dest.Thumbnail, opt => opt.MapFrom(src => src.PrimaryImage != null ? src.PrimaryImage.Url : string.Empty))
            .ForMember(dest => dest.Permalink, opt => opt.MapFrom(src => $"/products/{src.Id.Value}"))
            .ForMember(dest => dest.IsOfficialStoreDirect, opt => opt.MapFrom(src => false)) // Por ahora false
            .ForMember(dest => dest.Warranty, opt => opt.MapFrom(src => src.WarrantyInfo))
            .ForMember(dest => dest.DiscountPercentage, opt => opt.MapFrom(src => src.DiscountPercentage != null ? (int?)Math.Round(src.DiscountPercentage.Value) : null))
            .ForMember(dest => dest.AcceptsMercadoPago, opt => opt.MapFrom(src => true)) // Por ahora siempre true
            .ForMember(dest => dest.Seller, opt => opt.Ignore()) // Se mapea por separado
            .ForMember(dest => dest.Subtitle, opt => opt.MapFrom(src => string.Empty)) // Por ahora vacío
            .ForMember(dest => dest.CategoryId, opt => opt.MapFrom(src => src.CategoryId))
            .ForMember(dest => dest.VideoId, opt => opt.MapFrom(src => (string?)null));

        // Product -> ProductSummaryDto  
        CreateMap<Product, ProductSummaryDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.Value))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price.Amount))
            .ForMember(dest => dest.Currency, opt => opt.MapFrom(src => src.Price.Currency))
            .ForMember(dest => dest.OriginalPrice, opt => opt.MapFrom(src => src.OriginalPrice != null ? src.OriginalPrice.Amount : (decimal?)null))
            .ForMember(dest => dest.Condition, opt => opt.MapFrom(src => src.Condition.ToString()))
            .ForMember(dest => dest.FreeShipping, opt => opt.MapFrom(src => src.HasFreeShipping))
            .ForMember(dest => dest.Thumbnail, opt => opt.MapFrom(src => src.PrimaryImage != null ? src.PrimaryImage.Url : string.Empty))
            .ForMember(dest => dest.Permalink, opt => opt.MapFrom(src => $"/products/{src.Id.Value}"))
            .ForMember(dest => dest.DiscountPercentage, opt => opt.MapFrom(src => src.DiscountPercentage != null ? (int?)Math.Round(src.DiscountPercentage.Value) : null))
            .ForMember(dest => dest.Seller, opt => opt.Ignore()); // Se mapea por separado

        // ProductImage -> ProductImageDto
        CreateMap<ProductImage, ProductImageDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id));

        // ProductAttribute -> ProductAttributeDto
        CreateMap<ProductAttribute, ProductAttributeDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id));

        // ProductQuestion -> ProductQuestionDto
        CreateMap<ProductQuestion, ProductQuestionDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.ToString()))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.DateCreated, opt => opt.MapFrom(src => src.DateCreated.DateTime))
            .ForMember(dest => dest.Answer, opt => opt.MapFrom(src => src.Answer != null ? 
                new ProductAnswerDto { Text = src.Answer.Text, DateCreated = src.Answer.DateCreated.DateTime } : null));

        // Seller -> SellerDto
        CreateMap<Seller, SellerDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.Value));

        // Seller -> SellerSummaryDto
        CreateMap<Seller, SellerSummaryDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.Value));

        // Rating -> RatingDto
        CreateMap<Domain.ValueObjects.Rating, RatingDto>();

        // ProductReview -> ProductReviewDto
        CreateMap<ProductReview, ProductReviewDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.ToString()))
            .ForMember(dest => dest.DateCreated, opt => opt.MapFrom(src => src.DateCreated.DateTime))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
    }
}
