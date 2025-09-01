using FluentValidation;
using Meli.Products.API.Features.Products.Queries;

namespace Meli.Products.API.Features.Products.Validators;

/// <summary>
/// Validador para GetProductQuery
/// </summary>
public class GetProductQueryValidator : AbstractValidator<GetProductQuery>
{
    public GetProductQueryValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty()
            .WithMessage("Product ID is required")
            .Matches(@"^[A-Za-z0-9\-_]+$")
            .WithMessage("Product ID must contain only alphanumeric characters, hyphens, and underscores")
            .Length(1, 50)
            .WithMessage("Product ID must be between 1 and 50 characters");
    }
}
