using FluentValidation;

namespace SkillMatrix.Application.Features.CertificationTypes;

/// <summary>Validates the structure of a <see cref="DeactivateCertificationTypeCommand" />.</summary>
public sealed class DeactivateCertificationTypeValidation : AbstractValidator<DeactivateCertificationTypeCommand>
{
    /// <summary>Creates the structural rules for deactivating a certification type.</summary>
    public DeactivateCertificationTypeValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
