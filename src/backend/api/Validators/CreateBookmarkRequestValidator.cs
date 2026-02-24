using CyberPortal.Api.DTOs.Bookmarks;
using FluentValidation;

namespace CyberPortal.Api.Validators;

public class CreateBookmarkRequestValidator : AbstractValidator<CreateBookmarkRequest>
{
    public CreateBookmarkRequestValidator()
    {
        RuleFor(x => x.ItemType)
            .NotEmpty()
            .Must(x => string.Equals(x, "Article", StringComparison.OrdinalIgnoreCase) || string.Equals(x, "Cve", StringComparison.OrdinalIgnoreCase))
            .WithMessage("ItemType must be either 'Article' or 'Cve'.");
        RuleFor(x => x.ItemId).NotEmpty();
    }
}
