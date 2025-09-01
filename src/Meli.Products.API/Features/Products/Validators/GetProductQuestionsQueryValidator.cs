using FluentValidation;
using Meli.Products.API.Features.Products.Queries;

namespace Meli.Products.API.Features.Products.Validators;

/// <summary>
/// Validador para GetProductQuestionsQuery
/// </summary>
public class GetProductQuestionsQueryValidator : AbstractValidator<GetProductQuestionsQuery>
{
    public GetProductQuestionsQueryValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty()
            .WithMessage("Product ID is required")
            .Matches(@"^[A-Za-z0-9\-_]+$")
            .WithMessage("Product ID must contain only alphanumeric characters, hyphens, and underscores")
            .Length(1, 50)
            .WithMessage("Product ID must be between 1 and 50 characters");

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
    }
}
