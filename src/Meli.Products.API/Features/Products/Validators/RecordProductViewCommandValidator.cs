using FluentValidation;
using Meli.Products.API.Features.Products.Commands;

namespace Meli.Products.API.Features.Products.Validators;

/// <summary>
/// Validador para RecordProductViewCommand
/// </summary>
public class RecordProductViewCommandValidator : AbstractValidator<RecordProductViewCommand>
{
    public RecordProductViewCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty()
            .WithMessage("Product ID is required")
            .Matches(@"^[A-Za-z0-9\-_]+$")
            .WithMessage("Product ID must contain only alphanumeric characters, hyphens, and underscores")
            .Length(1, 50)
            .WithMessage("Product ID must be between 1 and 50 characters");

        RuleFor(x => x.UserAgent)
            .MaximumLength(500)
            .WithMessage("User Agent cannot exceed 500 characters")
            .When(x => !string.IsNullOrEmpty(x.UserAgent));
    }
}
