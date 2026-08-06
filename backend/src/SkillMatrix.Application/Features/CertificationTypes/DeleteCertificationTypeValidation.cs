using FluentValidation;

namespace SkillMatrix.Application.Features.CertificationTypes;

/// <summary>Validates the structure of a <see cref="DeleteCertificationTypeCommand" />.</summary>
public sealed class DeleteCertificationTypeValidation : AbstractValidator<DeleteCertificationTypeCommand>
{
    /// <summary>Creates the structural rules for hard-deleting a certification type.</summary>
    public DeleteCertificationTypeValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
