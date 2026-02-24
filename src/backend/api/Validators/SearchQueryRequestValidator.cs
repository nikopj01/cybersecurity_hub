using CyberPortal.Api.DTOs.Search;
using FluentValidation;

namespace CyberPortal.Api.Validators;

public class SearchQueryRequestValidator : AbstractValidator<SearchQueryRequest>
{
    public SearchQueryRequestValidator()
    {
        RuleFor(x => x.Query).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Take).InclusiveBetween(1, 100);
    }
}
