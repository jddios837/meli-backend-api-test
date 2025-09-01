using FluentValidation;
using Meli.Products.API.Features.Products.Queries;

namespace Meli.Products.API.Features.Products.Validators;

/// <summary>
/// Validador para GetAllProductsQuery
/// </summary>
public class GetAllProductsQueryValidator : AbstractValidator<GetAllProductsQuery>
{
    public GetAllProductsQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThan(0)
            .WithMessage("Page number must be greater than 0")
            .LessThanOrEqualTo(1000)
            .WithMessage("Page number cannot exceed 1000");

        RuleFor(x => x.PageSize)
            .GreaterThan(0)
            .WithMessage("Page size must be greater than 0")
            .LessThanOrEqualTo(100)
            .WithMessage("Page size cannot exceed 100");

        RuleFor(x => x.CategoryId)
            .Matches(@"^[A-Za-z0-9\-_]+$")
            .WithMessage("Category ID must contain only alphanumeric characters, hyphens, and underscores")
            .Length(1, 50)
            .WithMessage("Category ID must be between 1 and 50 characters")
            .When(x => !string.IsNullOrEmpty(x.CategoryId));

        RuleFor(x => x.SellerId)
            .Matches(@"^[A-Za-z0-9\-_]+$")
            .WithMessage("Seller ID must contain only alphanumeric characters, hyphens, and underscores")
            .Length(1, 50)
            .WithMessage("Seller ID must be between 1 and 50 characters")
            .When(x => !string.IsNullOrEmpty(x.SellerId));
    }
}
