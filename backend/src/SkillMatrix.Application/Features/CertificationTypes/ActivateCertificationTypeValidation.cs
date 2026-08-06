using FluentValidation;

namespace SkillMatrix.Application.Features.CertificationTypes;

/// <summary>Validates the structure of an <see cref="ActivateCertificationTypeCommand" />.</summary>
public sealed class ActivateCertificationTypeValidation : AbstractValidator<ActivateCertificationTypeCommand>
{
    /// <summary>Creates the structural rules for reactivating a certification type.</summary>
    public ActivateCertificationTypeValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
