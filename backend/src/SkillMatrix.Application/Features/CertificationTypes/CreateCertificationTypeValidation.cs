using FluentValidation;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Application.Features.CertificationTypes;

/// <summary>Validates the structure of a <see cref="CreateCertificationTypeCommand" />.</summary>
public sealed class CreateCertificationTypeValidation : AbstractValidator<CreateCertificationTypeCommand>
{
    /// <summary>Creates the structural rules for a new certification type.</summary>
    public CreateCertificationTypeValidation()
    {
        RuleFor(command => command.Code).NotEmpty().WithMessage("validation.certificationType.code.required").MaximumLength(32).WithMessage("validation.certificationType.code.maxLength");
        RuleFor(command => command.Name).NotEmpty().WithMessage("validation.certificationType.name.required").MaximumLength(200).WithMessage("validation.certificationType.name.maxLength");

        RuleFor(command => command.IssuerCategory)
            .Must(IssuerCategories.IsKnown)
            .WithMessage("validation.certificationType.issuerCategory.unknown");

        RuleFor(command => command.ValidityMonths)
            .GreaterThan(0)
            .When(command => command.ValidityMonths is not null)
            .WithMessage("validation.certificationType.validityMonths.mustBePositive");
    }
}
