using CyberPortal.Api.DTOs.TechStacks;
using FluentValidation;

namespace CyberPortal.Api.Validators;

public class CreateTechStackRequestValidator : AbstractValidator<CreateTechStackRequest>
{
    public CreateTechStackRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(128);
        RuleFor(x => x.Vendor).NotEmpty().MaximumLength(128);
        RuleFor(x => x.Product).NotEmpty().MaximumLength(128);
        RuleFor(x => x.Version).MaximumLength(64);
    }
}
