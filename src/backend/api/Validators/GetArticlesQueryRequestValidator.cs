using CyberPortal.Api.DTOs.Articles;
using FluentValidation;

namespace CyberPortal.Api.Validators;

public class GetArticlesQueryRequestValidator : AbstractValidator<GetArticlesQueryRequest>
{
    public GetArticlesQueryRequestValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        RuleFor(x => x.Title).MaximumLength(200);
        RuleFor(x => x.SourceName).MaximumLength(100);
    }
}
